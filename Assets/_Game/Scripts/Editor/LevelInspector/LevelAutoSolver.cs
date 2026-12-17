using System;
using System.Collections.Generic;
using System.Diagnostics;

public enum AutoSolveStatus { Solved, NoSolution, Timeout, Cancelled }

public class AutoSolveResult
{
    public AutoSolveStatus Status;
    public List<string> Steps = new List<string>();   // cùng định dạng LevelModel.solution
    public bool Replayable;                            // game đi lại được theo đúng các dòng này
    public int States;
    public double Seconds;
}

/// <summary>
/// Tự giải level ngay trong tool (C# thuần, dùng đúng luật PuzzleRules, không đụng Unity nên chạy được ở thread nền).
///   1. Duyệt theo chiều sâu các chuỗi ghép; ở mỗi trạng thái thử xếp hết khay lên bảng (bitmask, quay lui).
///   2. Không ra thì duyệt xen kẽ ghép và đặt (cho level phải đặt bớt rồi mới ghép được).
/// Dừng ở lời giải đầu tiên, không tìm lời giải ngắn nhất.
/// </summary>
public class LevelAutoSolver
{
    class Stop : Exception { }

    struct Spot
    {
        public string Grid;
        public Cell Pos;
        public ulong[] Mask;
    }

    class Piece
    {
        public int Uid, Size;
        public string Shape;       // tag + các ô: hai món cùng Shape đổi chỗ cho nhau được khi xếp
        public List<Spot> Spots;
    }

    readonly Stopwatch watch = new Stopwatch();
    readonly double limit;
    readonly Func<bool> cancelled;
    readonly List<string> path = new List<string>();
    HashSet<string> seen = new HashSet<string>();
    readonly HashSet<string> deadPacks = new HashSet<string>();
    long packBudget, packLeft;
    bool packCut;              // có lần xếp bảng bị cắt vì hết ngân sách (chưa chắc là không xếp được)
    int states;

    LevelAutoSolver(double seconds, Func<bool> cancel)
    {
        limit = seconds;
        cancelled = cancel;
    }

    public static AutoSolveResult Solve(PuzzleRules start, double seconds, Func<bool> cancel = null)
    {
        return new LevelAutoSolver(seconds, cancel).Run(start);
    }

    AutoSolveResult Run(PuzzleRules start)
    {
        var result = new AutoSolveResult { Status = AutoSolveStatus.NoSolution };
        watch.Start();
        try
        {
            bool win = false;
            // Ngân sách xếp bảng tăng dần: một trạng thái khó xếp không được ăn hết thời gian của các trạng thái khác.
            foreach (long budget in new[] { 20000L, 1000000L, long.MaxValue })
            {
                packBudget = budget;
                packCut = false;
                seen = new HashSet<string>();
                path.Clear();
                win = MergeFirst(start.Clone());
                if (win || !packCut) break;
            }
            if (!win)
            {
                seen = new HashSet<string>();
                path.Clear();
                win = Mixed(start.Clone(), new HashSet<string>());
            }
            if (win)
            {
                result.Status = AutoSolveStatus.Solved;
                result.Steps = new List<string>(path);
                result.Replayable = start.IsWin || PuzzleSolver.FollowSolution(start, result.Steps.ToArray()) != null;
            }
        }
        catch (Stop)
        {
            result.Status = cancelled != null && cancelled() ? AutoSolveStatus.Cancelled : AutoSolveStatus.Timeout;
        }
        result.States = states;
        result.Seconds = watch.Elapsed.TotalSeconds;
        return result;
    }

    void CheckTime()
    {
        if (watch.Elapsed.TotalSeconds > limit || (cancelled != null && cancelled())) throw new Stop();
    }

    static string Key(PuzzleRules r)
    {
        var parts = new List<string>(r.Blocks.Count);
        foreach (var b in r.Blocks.Values)
            parts.Add(b.Def.Id + "#" + b.Uses + b.CarriedKey + (b.Locked ? "L" : "") + "@" + b.GridId
                      + (b.GridId == PuzzleRules.InventoryId ? "" : b.Pos.ToString()));
        parts.Sort(StringComparer.Ordinal);
        return string.Join(";", parts);
    }

    // ------------------------------------------------------------------ Nước đi

    /// <summary>Bỏ rác luôn có lợi (chỉ giải phóng chỗ) nên làm ngay. Trả false nếu không còn rác.</summary>
    static bool DiscardOne(PuzzleRules r, out string step)
    {
        step = null;
        foreach (var b in r.Blocks.Values)
        {
            if (!b.Def.Trash) continue;
            step = "discard:" + b.Def.Id;
            return r.TryDiscard(b.Uid, null);
        }
        return false;
    }

    IEnumerable<KeyValuePair<PuzzleRules, string>> Combines(PuzzleRules r)
    {
        var uids = new List<int>(r.Blocks.Keys);
        var tried = new HashSet<string>();
        foreach (int a in uids)
        foreach (int b in uids)
        {
            CombineRuleModel rule;
            if (a == b || r.ProbeCombine(a, b, out rule) != PuzzleRules.CombineResult.Combined) continue;
            var x = r.Blocks[a];
            var y = r.Blocks[b];
            if (!tried.Add(Sign(x) + ">" + Sign(y))) continue;
            var next = r.Clone();
            next.TryCombine(a, b, null);
            yield return new KeyValuePair<PuzzleRules, string>(next, "combine:" + x.Def.Id + ">" + y.Def.Id);
        }
    }

    static string Sign(PuzzleRules.Block b)
    {
        return b.Def.Id + "#" + b.Uses + b.CarriedKey + (b.GridId == PuzzleRules.InventoryId ? "" : b.GridId + b.Pos);
    }

    // ------------------------------------------------------------------ 1. Ghép trước, xếp sau

    bool MergeFirst(PuzzleRules r)
    {
        CheckTime();
        if (r.IsWin) return true;
        if (!seen.Add(Key(r))) return false;
        states++;

        string step;
        if (DiscardOne(r, out step))
        {
            path.Add(step);
            if (MergeFirst(r)) return true;
            path.RemoveAt(path.Count - 1);
            return false;
        }
        foreach (var next in Combines(r))
        {
            path.Add(next.Value);
            if (MergeFirst(next.Key)) return true;
            path.RemoveAt(path.Count - 1);
        }
        return Pack(r);
    }

    /// <summary>Xếp mọi món trong khay lên các ô còn trống. Được thì ghi các bước place vào path.</summary>
    bool Pack(PuzzleRules r)
    {
        // Đánh số ô trống của mọi lưới bảng
        var index = new Dictionary<string, int>();
        foreach (var g in r.Grids.Values)
        {
            if (g.IsInventory) continue;
            for (int y = 0; y < g.Height; y++)
            for (int x = 0; x < g.Width; x++)
            {
                var c = new Cell(x, y);
                if (g.IsActive(c) && r.BlockAt(g.Id, c) < 0) index[g.Id + c] = index.Count;
            }
        }

        var pieces = new List<Piece>();
        int area = 0;
        foreach (var b in r.Blocks.Values)
        {
            if (b.GridId != PuzzleRules.InventoryId) continue;
            if (b.Locked || b.Def.Trash) return false;
            area += b.Def.Cells.Length;
            if (area > index.Count) return false;
            var cells = new List<string>();
            foreach (var c in b.Def.Cells) cells.Add(c.ToString());
            cells.Sort(StringComparer.Ordinal);
            pieces.Add(new Piece { Uid = b.Uid, Size = b.Def.Cells.Length, Shape = b.Def.Tag + "|" + string.Join("", cells) });
        }

        pieces.Sort((p, q) => q.Size != p.Size ? q.Size - p.Size : string.CompareOrdinal(p.Shape, q.Shape));
        var keyParts = new List<string>();
        foreach (var p in pieces) keyParts.Add(p.Shape);
        var free = new List<string>(index.Keys);
        free.Sort(StringComparer.Ordinal);
        string key = string.Join(";", keyParts) + "/" + string.Join(";", free);
        if (deadPacks.Contains(key)) return false;

        int words = (index.Count + 63) / 64;
        var spotsByShape = new Dictionary<string, List<Spot>>();
        foreach (var p in pieces)
        {
            if (!spotsByShape.TryGetValue(p.Shape, out p.Spots))
            {
                p.Spots = SpotsFor(r, r.Blocks[p.Uid].Def, index, words);
                spotsByShape[p.Shape] = p.Spots;
            }
            if (p.Spots.Count == 0) { deadPacks.Add(key); return false; }
        }

        var chosen = new int[pieces.Count];
        packLeft = packBudget;
        bool cutBefore = packCut;
        packCut = false;
        bool ok = PlaceFrom(pieces, 0, new ulong[words], chosen);
        if (!ok && !packCut) deadPacks.Add(key);
        packCut |= cutBefore;
        if (!ok) return false;

        for (int i = 0; i < pieces.Count; i++)
        {
            var spot = pieces[i].Spots[chosen[i]];
            string id = r.Blocks[pieces[i].Uid].Def.Id;
            if (!r.TryPlace(pieces[i].Uid, spot.Grid, spot.Pos, null)) return false;
            path.Add("place:" + id + "@" + spot.Grid + ":" + spot.Pos.x + "," + spot.Pos.y);
        }
        return r.IsWin;
    }

    static List<Spot> SpotsFor(PuzzleRules r, BlockDef def, Dictionary<string, int> index, int words)
    {
        var spots = new List<Spot>();
        foreach (var g in r.Grids.Values)
        {
            if (g.IsInventory) continue;
            for (int y = g.Height - 1; y >= 0; y--)
            for (int x = 0; x < g.Width; x++)
            {
                var pos = new Cell(x, y);
                if (!r.FitsShape(def, g, pos)) continue;
                var mask = new ulong[words];
                bool ok = true;
                foreach (var c in def.Cells)
                {
                    int i;
                    if (!index.TryGetValue(g.Id + (pos + c), out i)) { ok = false; break; }
                    mask[i / 64] |= 1UL << (i % 64);
                }
                if (ok) spots.Add(new Spot { Grid = g.Id, Pos = pos, Mask = mask });
            }
        }
        return spots;
    }

    static bool Overlaps(ulong[] a, ulong[] b)
    {
        for (int i = 0; i < a.Length; i++) if ((a[i] & b[i]) != 0) return true;
        return false;
    }

    static void Flip(ulong[] used, ulong[] mask)
    {
        for (int i = 0; i < used.Length; i++) used[i] ^= mask[i];
    }

    bool PlaceFrom(List<Piece> pieces, int i, ulong[] used, int[] chosen)
    {
        if (i == pieces.Count) return true;
        if (--packLeft < 0) { packCut = true; return false; }
        if ((packLeft & 1023) == 0) CheckTime();

        var p = pieces[i];
        // Món cùng hình với món trước chỉ thử chỗ đứng sau, khỏi duyệt lại các hoán vị.
        int from = i > 0 && pieces[i - 1].Shape == p.Shape ? chosen[i - 1] + 1 : 0;
        for (int s = from; s < p.Spots.Count; s++)
        {
            if (Overlaps(used, p.Spots[s].Mask)) continue;
            chosen[i] = s;
            Flip(used, p.Spots[s].Mask);
            if (RestCanFit(pieces, i + 1, used) && PlaceFrom(pieces, i + 1, used, chosen)) return true;
            Flip(used, p.Spots[s].Mask);
            if (packCut) return false;
        }
        return false;
    }

    /// <summary>Cắt sớm: mỗi món còn lại phải còn ít nhất một chỗ đặt.</summary>
    static bool RestCanFit(List<Piece> pieces, int i, ulong[] used)
    {
        for (; i < pieces.Count; i++)
        {
            if (i > 0 && pieces[i - 1].Shape == pieces[i].Shape) continue;
            bool any = false;
            foreach (var spot in pieces[i].Spots)
                if (!Overlaps(used, spot.Mask)) { any = true; break; }
            if (!any) return false;
        }
        return true;
    }

    // ------------------------------------------------------------------ 2. Xen kẽ ghép và đặt

    bool Mixed(PuzzleRules r, HashSet<string> skipped)
    {
        CheckTime();
        if (r.IsWin) return true;
        var sk = new List<string>(skipped);
        sk.Sort(StringComparer.Ordinal);
        if (!seen.Add(Key(r) + "|" + string.Join(",", sk))) return false;
        states++;

        string step;
        if (DiscardOne(r, out step)) return Try(r, step, skipped);
        foreach (var next in Combines(r))
            if (Try(next.Key, next.Value, skipped)) return true;

        // Ô trống đầu tiên: hoặc đặt một món phủ lên nó, hoặc bỏ trống nó.
        PuzzleRules.Grid grid = null;
        var target = default(Cell);
        foreach (var g in r.Grids.Values)
        {
            if (g.IsInventory || grid != null) continue;
            for (int y = g.Height - 1; y >= 0 && grid == null; y--)
            for (int x = 0; x < g.Width; x++)
            {
                var c = new Cell(x, y);
                if (!g.IsActive(c) || skipped.Contains(g.Id + c) || r.BlockAt(g.Id, c) >= 0) continue;
                grid = g;
                target = c;
                break;
            }
        }
        if (grid == null) return false;

        var tried = new HashSet<string>();
        foreach (int uid in new List<int>(r.Blocks.Keys))
        {
            var b = r.Blocks[uid];
            if (b.GridId != PuzzleRules.InventoryId || b.Locked || !tried.Add(Sign(b))) continue;
            foreach (var c in b.Def.Cells)
            {
                var pos = new Cell(target.x - c.x, target.y - c.y);
                if (!r.IsFree(b.Def, grid.Id, pos, uid)) continue;
                var next = r.Clone();
                if (!next.TryPlace(uid, grid.Id, pos, null)) continue;
                if (Try(next, "place:" + b.Def.Id + "@" + grid.Id + ":" + pos.x + "," + pos.y, skipped)) return true;
            }
        }
        return Mixed(r, new HashSet<string>(skipped) { grid.Id + target });
    }

    bool Try(PuzzleRules next, string step, HashSet<string> skipped)
    {
        path.Add(step);
        if (Mixed(next, skipped)) return true;
        path.RemoveAt(path.Count - 1);
        return false;
    }
}
