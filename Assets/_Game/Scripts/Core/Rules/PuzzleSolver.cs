using System;
using System.Collections.Generic;

/// <summary>
/// Tìm các nước còn lại để thắng từ trạng thái hiện tại (dùng cho Hint và Complete Level; Sim dùng chung).
/// C# thuần, không UnityEngine.
///
/// Cách tìm, theo thứ tự (dừng ở cách đầu tiên thắng được, mọi thử nghiệm chạy trên bản sao luật):
///   1. Đi theo lời giải mẫu bake sẵn trong level (LevelModel.solution), bỏ qua bước người chơi đã tự làm.
///   2. Tìm kiếm BFS từ trạng thái hiện tại (giới hạn số trạng thái).
///   3. Trả mọi món đã đặt (không khoá) về khay rồi làm lại 1 và 2.
///
/// Bước lời giải mẫu (chuỗi):  "combine:A>B" (kéo A lên B) | "place:X@grid:x,y" | "discard:X".
/// </summary>
public static class PuzzleSolver
{
    public enum MoveKind { Combine, Place, Return, Discard }

    public struct Move
    {
        public MoveKind Kind;
        public int Uid;          // món được kéo / đặt / trả / bỏ
        public int TargetUid;    // Combine: món đứng yên
        public string GridId;    // Place
        public Cell Pos;         // Place

        public override string ToString() => Kind switch
        {
            MoveKind.Combine => $"combine #{Uid} > #{TargetUid}",
            MoveKind.Place => $"place #{Uid} @{GridId}{Pos}",
            MoveKind.Return => $"return #{Uid}",
            _ => $"discard #{Uid}",
        };
    }

    /// <summary>Làm một nước trên luật (không animation). false nếu luật không cho.</summary>
    public static bool Apply(PuzzleRules r, Move m, List<PuzzleRules.RuleEvent> events = null)
    {
        switch (m.Kind)
        {
            case MoveKind.Combine: return r.TryCombine(m.Uid, m.TargetUid, events) == PuzzleRules.CombineResult.Combined;
            case MoveKind.Place: return r.TryPlace(m.Uid, m.GridId, m.Pos, events);
            case MoveKind.Return: return r.ReturnToInventory(m.Uid, events);
            default: return r.TryDiscard(m.Uid, events);
        }
    }

    /// <summary>Kế hoạch thắng từ trạng thái hiện tại (không đổi <paramref name="current"/>). null nếu không tìm được.</summary>
    public static List<Move> Plan(PuzzleRules current, string[] solution, int maxStates = 3000)
    {
        if (current.IsWin) return new List<Move>();
        var plan = FollowSolution(current, solution) ?? Search(current, maxStates);
        if (plan != null) return plan;

        // Trả các món đã đặt về khay rồi thử lại (người chơi đặt sai chỗ / ghép theo hướng khác).
        var cleared = current.Clone();
        var returns = new List<Move>();
        foreach (var b in new List<PuzzleRules.Block>(cleared.Blocks.Values))
        {
            if (b.GridId == PuzzleRules.InventoryId || b.Locked) continue;
            var m = new Move { Kind = MoveKind.Return, Uid = b.Uid };
            if (Apply(cleared, m)) returns.Add(m);
        }
        if (returns.Count == 0) return null;
        var rest = FollowSolution(cleared, solution) ?? Search(cleared, maxStates);
        if (rest == null) return null;
        returns.AddRange(rest);
        return returns;
    }

    #region 1. Theo lời giải mẫu

    public static List<Move> FollowSolution(PuzzleRules current, string[] solution)
    {
        if (solution == null || solution.Length == 0) return null;
        var r = current.Clone();
        var moves = new List<Move>();
        var settled = new HashSet<int>();   // món đã khớp một bước "place" (không nhấc lên lại)
        foreach (var raw in solution)
        {
            var step = raw.Trim();
            if (step.Length == 0) continue;
            int colon = step.IndexOf(':');
            if (colon < 0) return null;
            string kind = step.Substring(0, colon), arg = step.Substring(colon + 1);
            if (kind == "combine")
            {
                var parts = arg.Split('>');
                if (parts.Length != 2) return null;
                if (!FindCombine(r, parts[0], parts[1], settled, out int a, out int b)) continue;   // đã ghép rồi
                var m = new Move { Kind = MoveKind.Combine, Uid = a, TargetUid = b };
                if (!Apply(r, m)) return null;
                moves.Add(m);
            }
            else if (kind == "place")
            {
                int at = arg.IndexOf('@');
                if (at < 0) return null;
                string defId = arg.Substring(0, at);
                string where = arg.Substring(at + 1);
                int c2 = where.LastIndexOf(':');
                if (c2 < 0) return null;
                string gridId = where.Substring(0, c2);
                var pos = Cell.Parse(where.Substring(c2 + 1));
                // Đã có đúng món ở đúng chỗ: bỏ qua.
                int done = FindAt(r, defId, gridId, pos, settled);
                if (done >= 0) { settled.Add(done); continue; }
                int uid = FindBlock(r, defId, settled);
                if (uid < 0) return null;
                var m = new Move { Kind = MoveKind.Place, Uid = uid, GridId = gridId, Pos = pos };
                if (!Apply(r, m)) return null;
                settled.Add(uid);
                moves.Add(m);
            }
            else if (kind == "discard")
            {
                int uid = FindBlock(r, arg, settled);
                if (uid < 0 || !r.Blocks[uid].Def.Trash) continue;   // đã bỏ rồi
                var m = new Move { Kind = MoveKind.Discard, Uid = uid };
                if (!Apply(r, m)) return null;
                moves.Add(m);
            }
            else return null;
        }
        return r.IsWin ? moves : null;
    }

    static bool FindCombine(PuzzleRules r, string dragDef, string targetDef, HashSet<int> settled, out int a, out int b)
    {
        a = b = -1;
        // Ưu tiên món kéo đang ở khay (đỡ nhấc món đã đặt).
        for (int pass = 0; pass < 2; pass++)
        foreach (var x in r.Blocks.Values)
        {
            if (x.Def.Id != dragDef || x.Locked) continue;
            if ((pass == 0) != (x.GridId == PuzzleRules.InventoryId)) continue;
            foreach (var y in r.Blocks.Values)
            {
                if (y.Uid == x.Uid || y.Def.Id != targetDef) continue;
                if (r.ProbeCombine(x.Uid, y.Uid, out _) != PuzzleRules.CombineResult.Combined) continue;
                a = x.Uid; b = y.Uid;
                return true;
            }
        }
        return false;
    }

    static int FindAt(PuzzleRules r, string defId, string gridId, Cell pos, HashSet<int> settled)
    {
        foreach (var b in r.Blocks.Values)
            if (b.Def.Id == defId && b.GridId == gridId && b.Pos.Equals(pos) && !settled.Contains(b.Uid)) return b.Uid;
        return -1;
    }

    /// <summary>Món theo def: ưu tiên ở khay, rồi món trên bảng chưa khớp bước nào.</summary>
    static int FindBlock(PuzzleRules r, string defId, HashSet<int> settled)
    {
        int onBoard = -1;
        foreach (var b in r.Blocks.Values)
        {
            if (b.Def.Id != defId || b.Locked || settled.Contains(b.Uid)) continue;
            if (b.GridId == PuzzleRules.InventoryId) return b.Uid;
            if (onBoard < 0) onBoard = b.Uid;
        }
        return onBoard;
    }

    #endregion

    #region 2. Tìm kiếm BFS (cùng cách với bot Sim: lấp ô trống đầu tiên)

    sealed class Node
    {
        public PuzzleRules R;
        public HashSet<string> Skipped;
        public Node Parent;
        public Move Move;
        public bool HasMove;
    }

    static string Key(Node n)
    {
        var parts = new List<string>();
        foreach (var b in n.R.Blocks.Values)
            parts.Add(b.Def.Id + (b.Uses > 0 ? "#" + b.Uses : "") + b.CarriedKey + "@" + b.GridId
                      + (b.GridId == PuzzleRules.InventoryId ? "" : b.Pos.ToString()));
        parts.Sort(StringComparer.Ordinal);
        var sk = new List<string>(n.Skipped);
        sk.Sort(StringComparer.Ordinal);
        return string.Join(";", parts) + "|" + string.Join(",", sk);
    }

    public static List<Move> Search(PuzzleRules start, int maxStates)
    {
        var root = new Node { R = start.Clone(), Skipped = new HashSet<string>() };
        var seen = new HashSet<string> { Key(root) };
        var queue = new Queue<Node>();
        queue.Enqueue(root);
        int visited = 0;
        while (queue.Count > 0 && visited < maxStates)
        {
            var s = queue.Dequeue();
            visited++;
            if (s.R.IsWin)
            {
                var path = new List<Move>();
                for (var n = s; n != null; n = n.Parent) if (n.HasMove) path.Add(n.Move);
                path.Reverse();
                return path;
            }
            foreach (var next in Expand(s))
                if (seen.Add(Key(next))) queue.Enqueue(next);
        }
        return null;
    }

    static Node Child(Node s, PuzzleRules r, Move m) => new Node { R = r, Skipped = s.Skipped, Parent = s, Move = m, HasMove = true };

    static IEnumerable<Node> Expand(Node s)
    {
        var r = s.R;
        var uids = new List<int>(r.Blocks.Keys);
        foreach (int a in uids)
        foreach (int b in uids)
        {
            if (a == b || r.ProbeCombine(a, b, out _) != PuzzleRules.CombineResult.Combined) continue;
            var n = r.Clone();
            var m = new Move { Kind = MoveKind.Combine, Uid = a, TargetUid = b };
            Apply(n, m);
            yield return Child(s, n, m);
        }
        foreach (int u in uids)
        {
            if (!r.Blocks[u].Def.Trash) continue;
            var n = r.Clone();
            var m = new Move { Kind = MoveKind.Discard, Uid = u };
            Apply(n, m);
            yield return Child(s, n, m);
            yield break;
        }

        if (!FirstOpenCell(s, out var gid, out var target, out int open)) yield break;
        int trayCells = 0;
        var tried = new HashSet<string>();
        foreach (int u in uids)
        {
            var blk = r.Blocks[u];
            if (blk.GridId != PuzzleRules.InventoryId || blk.Locked || blk.Def.Trash) continue;
            trayCells += blk.Def.Cells.Length;
            if (!tried.Add(blk.Def.Id + "#" + blk.Uses + blk.CarriedKey)) continue;
            foreach (var c in blk.Def.Cells)
            {
                var p = new Cell(target.x - c.x, target.y - c.y);
                if (!r.IsFree(blk.Def, gid, p, u)) continue;
                var n = r.Clone();
                var m = new Move { Kind = MoveKind.Place, Uid = u, GridId = gid, Pos = p };
                Apply(n, m);
                yield return Child(s, n, m);
            }
        }
        if (open > trayCells)
        {
            var sk = new HashSet<string>(s.Skipped) { gid + target };
            yield return new Node { R = r, Skipped = sk, Parent = s.Parent, Move = s.Move, HasMove = s.HasMove };
        }
    }

    static bool FirstOpenCell(Node n, out string gridId, out Cell cell, out int openCount)
    {
        gridId = null; cell = default; openCount = 0;
        var ids = new List<string>(n.R.Grids.Keys);
        ids.Sort(StringComparer.Ordinal);
        foreach (var id in ids)
        {
            var g = n.R.Grids[id];
            if (g.IsInventory) continue;
            for (int y = g.Height - 1; y >= 0; y--)
            for (int x = 0; x < g.Width; x++)
            {
                var c = new Cell(x, y);
                if (!g.IsActive(c) || n.R.BlockAt(g.Id, c) >= 0 || n.Skipped.Contains(g.Id + c)) continue;
                openCount++;
                if (gridId == null) { gridId = g.Id; cell = c; }
            }
        }
        return gridId != null;
    }

    #endregion
}
