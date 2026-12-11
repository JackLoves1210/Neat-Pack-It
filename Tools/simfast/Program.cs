using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

/// <summary>
/// Bot nhanh cho level khay lớn (Sim/ BFS không kịp): ghép trước, xếp sau.
///   1) BFS theo các lần ghép (trạng thái = tập loại món), ít lần ghép trước.
///   2) Với mỗi tập món, DFS lấp ô bảng trống đầu tiên (được bỏ trống ô khi bảng dư chỗ).
///   3) Chạy lại toàn bộ lời giải bằng PuzzleRules để chắc chắn THẮNG.
/// Output cùng định dạng Sim/ (dùng được cho Tools/playsol.py):
///   dotnet run --project Tools/simfast -- Assets/_Game/Levels/level_###.json > Tools/solutions/sol_###.txt
/// </summary>
static class Program
{
    static int Main(string[] args)
    {
        Console.OutputEncoding = new UTF8Encoding(false);
        var opt = new JsonSerializerOptions { IncludeFields = true, PropertyNameCaseInsensitive = true };
        int fail = 0;
        // Kiểm lời giải đã lưu: SimFast --check level_###.json sol_###.txt  (chạy lại từng bước bằng PuzzleRules)
        if (args.Length == 3 && args[0] == "--check")
        {
            var lv = JsonSerializer.Deserialize<LevelModel>(File.ReadAllText(args[1]), opt);
            var steps = File.ReadAllLines(args[2]).Skip(1).Select(l => l.Trim()).Where(l => l.Length > 0).ToList();
            bool good = Verify(lv, steps);
            Console.WriteLine($"{Path.GetFileName(args[2])}: " + (good ? "OK" : "HỎNG"));
            return good ? 0 : 1;
        }
        foreach (var f in args)
        {
            var level = JsonSerializer.Deserialize<LevelModel>(File.ReadAllText(f), opt);
            var start = new PuzzleRules(); start.Reset(level);
            var plan = Solve(start, out int merges);
            bool ok = plan != null && Verify(level, plan);
            Console.WriteLine($"{Path.GetFileName(f)} ({level.stageId}): " + (ok
                ? $"THẮNG sau {plan.Count} bước ({merges} lần ghép), bot nhanh\n    " + string.Join("\n    ", plan)
                : "KHÔNG thắng được"));
            if (!ok) fail++;
        }
        return fail == 0 ? 0 : 1;
    }

    static string MKey(PuzzleRules r) => string.Join(";", r.Blocks.Values.Select(b => b.Def.Id + "#" + b.Uses + b.CarriedKey + (b.Locked ? "L" : "")).OrderBy(s => s));

    static List<string> Solve(PuzzleRules start, out int mergeCount)
    {
        var board = start.Grids.Values.Where(g => !g.IsInventory).OrderBy(g => g.Id, StringComparer.Ordinal).ToList();
        int boardCells = board.Sum(g => Enumerable.Range(0, g.Width).Sum(x => Enumerable.Range(0, g.Height).Count(y => g.Active[x, y])));
        var q = new Queue<(PuzzleRules r, List<string> path)>();
        var seen = new HashSet<string> { MKey(start) };
        q.Enqueue((start, new List<string>()));
        while (q.Count > 0)
        {
            var (r, path) = q.Dequeue();
            // Thắng = khay trống: món khoá (thiết bị) còn trong khay thì phải ghép tiếp, chưa xếp được.
            bool lockedInTray = r.Blocks.Values.Any(b => b.Locked && b.GridId == PuzzleRules.InventoryId);
            if (!lockedInTray && r.Blocks.Values.Where(b => !b.Locked && !b.Def.Trash).Sum(b => b.Def.Size) <= boardCells)
            {
                // Rác không lên bảng được: bỏ hết vào thùng rác trước khi xếp.
                var rc = r.Clone(); var trash = new List<string>();
                foreach (var t in rc.Blocks.Values.Where(b => b.Def.Trash && b.GridId == PuzzleRules.InventoryId).ToList())
                    if (rc.TryDiscard(t.Uid, null)) trash.Add($"rác: bỏ {t.Def.Id}");
                var place = Place(rc, board);
                if (place != null) { mergeCount = path.Count; return path.Concat(trash).Concat(place).ToList(); }
            }
            var uids = r.Blocks.Keys.ToList();
            foreach (int a in uids)
            foreach (int b in uids)
            {
                if (a == b || r.ProbeCombine(a, b, out _) != PuzzleRules.CombineResult.Combined) continue;
                var n = r.Clone();
                n.TryCombine(a, b, null);
                if (!seen.Add(MKey(n))) continue;
                q.Enqueue((n, new List<string>(path) { $"ghép: kéo {r.Blocks[a].Def.Id} lên {r.Blocks[b].Def.Id}" }));
            }
        }
        mergeCount = -1;
        return null;
    }

    // Xếp mọi món còn trong khay (trừ món khoá) lên bảng. Món khoá / món đã trên bảng giữ nguyên.
    static List<string> Place(PuzzleRules r0, List<PuzzleRules.Grid> board)
    {
        var cells = new List<(string g, Cell c)>();
        foreach (var g in board)
            for (int y = g.Height - 1; y >= 0; y--)
            for (int x = 0; x < g.Width; x++)
                if (g.Active[x, y]) cells.Add((g.Id, new Cell(x, y)));
        var items = r0.Blocks.Values.Where(b => b.GridId == PuzzleRules.InventoryId && !b.Locked).Select(b => b.Uid).ToList();
        var occ = new HashSet<(string, Cell)>();
        foreach (var b in r0.Blocks.Values) if (b.GridId != PuzzleRules.InventoryId) foreach (var c in b.Cells()) occ.Add((b.GridId, c));
        var placed = new Dictionary<int, (string g, Cell p)>();
        var failed = new HashSet<string>();
        int need = items.Sum(u => r0.Blocks[u].Def.Size);
        int free = cells.Count(c => !occ.Contains(c));

        bool Rec(int i, int slack)
        {
            if (placed.Count == items.Count) return true;
            while (i < cells.Count && occ.Contains(cells[i])) i++;
            if (i >= cells.Count) return false;
            string key = i + "|" + slack + "|" + string.Join(",", items.Where(u => !placed.ContainsKey(u)).Select(u => r0.Blocks[u].Def.Id).OrderBy(s => s)) + "|" + string.Join(",", occ.Where(o => cells.IndexOf(o) > i).Select(o => o.Item1 + o.Item2).OrderBy(s => s));
            if (failed.Contains(key)) return false;
            var (gid, target) = cells[i];
            var grid = r0.Grids[gid];
            var tried = new HashSet<string>();
            foreach (int u in items)
            {
                if (placed.ContainsKey(u)) continue;
                var def = r0.Blocks[u].Def;
                if (!tried.Add(def.Id)) continue;
                foreach (var c in def.Cells)
                {
                    var p = new Cell(target.x - c.x, target.y - c.y);
                    if (!r0.FitsShape(def, grid, p)) continue;
                    if (def.Cells.Any(d => occ.Contains((gid, p + d)))) continue;
                    // ô target phải là ô trống đầu tiên: các ô của hình không được nằm trước i
                    if (def.Cells.Any(d => cells.IndexOf((gid, p + d)) < i)) continue;
                    foreach (var d in def.Cells) occ.Add((gid, p + d));
                    placed[u] = (gid, p);
                    if (Rec(i + 1, slack)) return true;
                    placed.Remove(u);
                    foreach (var d in def.Cells) occ.Remove((gid, p + d));
                }
            }
            if (slack > 0)
            {
                occ.Add(cells[i]);
                bool ok = Rec(i + 1, slack - 1);
                occ.Remove(cells[i]);
                if (ok) return true;
            }
            failed.Add(key);
            return false;
        }
        if (need > free || !Rec(0, free - need)) return null;
        return items.Select(u => $"đặt {r0.Blocks[u].Def.Id} vào {placed[u].g}{placed[u].p}").ToList();
    }

    // Chạy lại lời giải bằng PuzzleRules (giống playsol: kéo theo tên món, ghép món đầu tiên khớp).
    static bool Verify(LevelModel level, List<string> plan)
    {
        var r = new PuzzleRules(); r.Reset(level);
        foreach (var step in plan)
        {
            var w = step.Split(' ');
            if (step.StartsWith("ghép"))
            {
                bool done = false;
                foreach (var a in r.Blocks.Values.Where(b => b.Def.Id == w[2]).ToList())
                {
                    foreach (var b in r.Blocks.Values.Where(b => b.Def.Id == w[4] && b.Uid != a.Uid).ToList())
                        if (r.TryCombine(a.Uid, b.Uid, null) == PuzzleRules.CombineResult.Combined) { done = true; break; }
                    if (done) break;
                }
                if (!done) { Console.Error.WriteLine("Verify lỗi: " + step); return false; }
            }
            else if (step.StartsWith("rác"))
            {
                var blk = r.Blocks.Values.FirstOrDefault(b => b.Def.Id == w[2] && b.GridId == PuzzleRules.InventoryId);
                if (blk == null || !r.TryDiscard(blk.Uid, null)) { Console.Error.WriteLine("Verify lỗi: " + step); return false; }
            }
            else
            {
                string id = w[1]; string rest = w[3];
                string gid = rest.Substring(0, rest.IndexOf('('));
                var c = Cell.Parse(rest.Substring(rest.IndexOf('(') + 1).TrimEnd(')'));
                var blk = r.Blocks.Values.FirstOrDefault(b => b.Def.Id == id && b.GridId == PuzzleRules.InventoryId);
                if (blk == null || r.Overlaps(blk.Uid, gid, c).Count > 0 || !r.TryPlace(blk.Uid, gid, c, null)) { Console.Error.WriteLine("Verify lỗi: " + step); return false; }
            }
        }
        if (!r.IsWin) Console.Error.WriteLine("Chưa thắng, còn: " + string.Join(", ", r.Blocks.Values.Select(b => b.Def.Id + "@" + b.GridId + "(" + b.Pos.x + "," + b.Pos.y + ")" + (b.Locked ? "(khoá)" : "") + "#" + b.Uses)));
        return r.IsWin;
    }
}
