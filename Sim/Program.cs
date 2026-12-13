using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;

/// <summary>
/// Bot kiểm level: BFS trên trạng thái luật (ghép + đặt block lên bảng) tới khi khay trống.
///   dotnet run --project Sim -- [đường dẫn level json ...]   (mặc định: mọi file Assets/_Game/Levels/*.json)
/// </summary>
static class Program
{
    static int Main(string[] args)
    {
        if (args.Length > 0 && args[0] == "--book")
        {
            string root = FindRoot();
            return BookCheck.Run(args.Length > 1 ? args[1] : Path.Combine(root, "Design/merge_book.md"),
                args.Length > 2 ? args[2] : Path.Combine(root, "Design/merge_book_check.md"));
        }
        if (args.Length > 0 && (args[0] == "--bake" || args[0] == "--solvertest"))
        {
            var list = args.Length > 1 ? args.Skip(1).ToArray()
                : Directory.GetFiles(Path.Combine(FindRoot(), "Assets/_Game/Levels"), "*.json").OrderBy(f => f).ToArray();
            return args[0] == "--bake" ? Bake.Run(list, FindRoot()) : Bake.Test(list);
        }
        var files = args.Length > 0 ? args : Directory.GetFiles(Path.Combine(FindRoot(), "Assets/_Game/Levels"), "*.json").OrderBy(f => f).ToArray();
        int fail = 0;
        var opt = new JsonSerializerOptions { IncludeFields = true, PropertyNameCaseInsensitive = true };
        foreach (var f in files)
        {
            var level = JsonSerializer.Deserialize<LevelModel>(File.ReadAllText(f), opt);
            ruleIds = new HashSet<string>(level.rules.SelectMany(r => r.inputs.Concat(r.outputs)));
            var rules = new PuzzleRules();
            rules.Reset(level);
            var plan = Solve(rules, out int visited);
            Console.WriteLine($"{Path.GetFileName(f)} ({level.stageId}): " + (plan != null
                ? $"THẮNG sau {plan.Count} bước, duyệt {visited} trạng thái\n    " + string.Join("\n    ", plan)
                : $"KHÔNG thắng được (duyệt {visited} trạng thái)"));
            if (plan == null) fail++;
        }
        return fail == 0 ? 0 : 1;
    }

    // Trạng thái tìm kiếm = luật + các ô bảng đã quyết định BỎ TRỐNG (level không bắt buộc lấp kín bảng).
    // Đặt block theo kiểu "exact cover": luôn lấp ô bảng trống đầu tiên (thứ tự cố định) — tránh duyệt mọi hoán vị thứ tự đặt.
    sealed class Node
    {
        public PuzzleRules R;
        public HashSet<string> Skipped;
        public List<string> Path;
    }

    // Món không nằm trong công thức nào và cùng hình thì đổi chỗ cho nhau được -> gộp thành một loại khi tìm kiếm.
    static HashSet<string> ruleIds = new HashSet<string>();
    static string Kind(BlockDef d) => ruleIds.Contains(d.Id) ? d.Id : "shape:" + d.Tag + ":" + string.Join(" ", d.Cells.Select(c => c.ToString()));

    static string Key(Node n) => string.Join(";", n.R.Blocks.Values
        .Select(b => Kind(b.Def) + (b.Uses > 0 ? "#" + b.Uses : "") + b.CarriedKey + "@" + b.GridId + (b.GridId == PuzzleRules.InventoryId ? "" : b.Pos.ToString()))
        .OrderBy(s => s)) + "|" + string.Join(",", n.Skipped.OrderBy(s => s));

    static readonly int MaxStates = int.TryParse(Environment.GetEnvironmentVariable("SIM_MAX_STATES"), out var m) ? m : 500000;

    /// <summary>Bot BFS cho một level (Bake dùng khi thiếu lời giải mẫu).</summary>
    public static List<string> SolveLevel(LevelModel level, out int visited)
    {
        ruleIds = new HashSet<string>(level.rules.SelectMany(r => r.inputs.Concat(r.outputs)));
        var rules = new PuzzleRules();
        rules.Reset(level);
        return Solve(rules, out visited);
    }

    static List<string> Solve(PuzzleRules start, out int visited)
    {
        var root = new Node { R = start, Skipped = new HashSet<string>(), Path = new List<string>() };
        var seen = new HashSet<string> { Key(root) };
        var queue = new Queue<Node>();
        queue.Enqueue(root);
        visited = 0;
        while (queue.Count > 0 && visited < MaxStates)
        {
            var s = queue.Dequeue();
            visited++;
            if (s.R.IsWin) return s.Path;
            foreach (var next in Moves(s))
            {
                if (seen.Add(Key(next))) queue.Enqueue(next);
            }
        }
        return null;
    }

    static bool FirstOpenCell(Node n, out string gridId, out Cell cell, out int openCount)
    {
        gridId = null; cell = default; openCount = 0;
        foreach (var g in n.R.Grids.Values.OrderBy(g => g.Id, StringComparer.Ordinal))
        {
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

    static IEnumerable<Node> Moves(Node s)
    {
        var r = s.R;
        var uids = r.Blocks.Keys.ToList();
        // Ghép (ở bất kỳ đâu)
        foreach (int a in uids)
        foreach (int b in uids)
        {
            if (a == b || r.ProbeCombine(a, b, out _) != PuzzleRules.CombineResult.Combined) continue;
            var n = r.Clone();
            n.TryCombine(a, b, null);
            yield return new Node { R = n, Skipped = s.Skipped, Path = new List<string>(s.Path) { $"ghép: kéo {r.Blocks[a].Def.Id} lên {r.Blocks[b].Def.Id}" } };
        }

        // Bỏ rác vào thùng (luôn làm được, thử 1 món rác là đủ vì thứ tự không quan trọng)
        foreach (int u in uids)
        {
            if (!r.Blocks[u].Def.Trash) continue;
            var n = r.Clone();
            n.TryDiscard(u, null);
            yield return new Node { R = n, Skipped = s.Skipped, Path = new List<string>(s.Path) { $"rác: bỏ {r.Blocks[u].Def.Id}" } };
            yield break;
        }

        if (!FirstOpenCell(s, out var gid, out var target, out int open)) yield break;

        // Lấp ô trống đầu tiên bằng một block trong khay (mọi ô của hình có thể là ô phủ lên target)
        int trayCells = 0;
        var tried = new HashSet<string>();
        foreach (int u in uids)
        {
            var blk = r.Blocks[u];
            if (blk.GridId != PuzzleRules.InventoryId || blk.Locked || blk.Def.Trash) continue;
            trayCells += blk.Def.Cells.Count();
            if (!tried.Add(Kind(blk.Def) + "#" + blk.Uses + blk.CarriedKey)) continue;   // cùng loại: thử 1 cái là đủ
            foreach (var c in blk.Def.Cells)
            {
                var p = new Cell(target.x - c.x, target.y - c.y);
                if (!r.IsFree(blk.Def, gid, p, u)) continue;
                var n = r.Clone();
                n.TryPlace(u, gid, p, null);
                yield return new Node { R = n, Skipped = s.Skipped, Path = new List<string>(s.Path) { $"đặt {blk.Def.Id} vào {gid}{p}" } };
            }
        }

        // Bỏ trống ô này (chỉ khi bảng còn dư chỗ so với khay)
        if (open > trayCells)
        {
            var sk = new HashSet<string>(s.Skipped) { gid + target };
            yield return new Node { R = r, Skipped = sk, Path = s.Path };
        }
    }

    static string FindRoot()
    {
        var d = new DirectoryInfo(AppContext.BaseDirectory);
        while (d != null && !Directory.Exists(Path.Combine(d.FullName, "Assets"))) d = d.Parent;
        return d?.FullName ?? Directory.GetCurrentDirectory();
    }
}
