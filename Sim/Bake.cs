using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Text.RegularExpressions;

/// <summary>
/// dotnet run -- --bake [level json ...]: ghi lời giải mẫu (LevelModel.solution) vào từng level JSON cho Hint / Complete Level.
///   Nguồn: Tools/solutions/sol_###.txt (bot / packsol); thiếu hoặc không còn đúng thì chạy bot BFS.
/// dotnet run -- --solvertest [level json ...]: đi ngẫu nhiên vài nước rồi gọi PuzzleSolver.Plan, kiểm kế hoạch có thắng.
/// </summary>
static class Bake
{
    static readonly JsonSerializerOptions Opt = new JsonSerializerOptions { IncludeFields = true, PropertyNameCaseInsensitive = true };

    public static LevelModel Load(string f) => JsonSerializer.Deserialize<LevelModel>(File.ReadAllText(f), Opt);

    /// <summary>Dòng lời giải dạng chữ (bot) -> bước dạng máy. null nếu không hiểu.</summary>
    public static string Convert(string line)
    {
        line = line.Trim();
        var m = Regex.Match(line, @"^ghép: kéo (\S+) lên (\S+)$");
        if (m.Success) return $"combine:{m.Groups[1].Value}>{m.Groups[2].Value}";
        m = Regex.Match(line, @"^đặt (\S+) vào (\S+)\((-?\d+),(-?\d+)\)$");
        if (m.Success) return $"place:{m.Groups[1].Value}@{m.Groups[2].Value}:{m.Groups[3].Value},{m.Groups[4].Value}";
        m = Regex.Match(line, @"^rác: bỏ (\S+)$");
        if (m.Success) return $"discard:{m.Groups[1].Value}";
        return null;
    }

    static bool Valid(LevelModel level, string[] steps)
    {
        var r = new PuzzleRules();
        r.Reset(level);
        return PuzzleSolver.FollowSolution(r, steps) != null;
    }

    public static int Run(string[] files, string root)
    {
        int fail = 0;
        foreach (var f in files)
        {
            var level = Load(f);
            string num = Regex.Match(Path.GetFileName(f), @"\d+").Value;
            string sol = Path.Combine(root, "Tools/solutions", $"sol_{num}.txt");
            string[] steps = null; string src = "";
            if (File.Exists(sol))
            {
                var lines = File.ReadAllLines(sol).Skip(1).Where(l => l.Trim().Length > 0).Select(Convert).ToArray();
                if (lines.All(l => l != null) && Valid(level, lines)) { steps = lines; src = "sol"; }
            }
            if (steps == null)
            {
                var path = Program.SolveLevel(level, out int visited);
                if (path != null)
                {
                    var conv = path.Select(Convert).ToArray();
                    if (conv.All(l => l != null) && Valid(level, conv)) { steps = conv; src = $"bot({visited})"; }
                }
            }
            if (steps == null) { Console.WriteLine($"{Path.GetFileName(f)}: KHÔNG có lời giải"); fail++; continue; }
            Write(f, steps);
            Console.WriteLine($"{Path.GetFileName(f)}: {steps.Length} bước ({src})");
        }
        return fail == 0 ? 0 : 1;
    }

    /// <summary>Ghi / thay mảng "solution" ở cuối JSON, giữ nguyên phần còn lại của file.</summary>
    static void Write(string f, string[] steps)
    {
        string text = File.ReadAllText(f);
        text = Regex.Replace(text, @",\s*""solution""\s*:\s*\[[^\]]*\]", "");
        int end = text.LastIndexOf('}');
        string body = text.Substring(0, end).TrimEnd();
        string arr = string.Join(",\n", steps.Select(s => "    " + JsonSerializer.Serialize(s, new JsonSerializerOptions { Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping })));
        File.WriteAllText(f, body + ",\n  \"solution\": [\n" + arr + "\n  ]\n}\n");
    }

    public static int Test(string[] files)
    {
        int fail = 0;
        var rnd = new Random(12345);
        foreach (var f in files)
        {
            var level = Load(f);
            int ok = 0, n = 0; long ms = 0, worst = 0;
            for (int trial = 0; trial < 12; trial++)
            {
                var r = new PuzzleRules();
                r.Reset(level);
                // Nước ngẫu nhiên: đặt món khay vào chỗ hợp lệ bất kỳ / ghép bất kỳ / trả về khay.
                int steps = trial == 0 ? 0 : rnd.Next(1, 10);
                for (int i = 0; i < steps; i++) RandomMove(r, rnd);
                if (r.IsWin) continue;
                n++;
                var sw = System.Diagnostics.Stopwatch.StartNew();
                var plan = PuzzleSolver.Plan(r, level.solution);
                sw.Stop(); ms += sw.ElapsedMilliseconds; worst = Math.Max(worst, sw.ElapsedMilliseconds);
                if (plan == null)
                {
                    var deep = PuzzleSolver.Search(r, 300000);
                    var cl = r.Clone();
                    foreach (var bb in new List<PuzzleRules.Block>(cl.Blocks.Values)) if (bb.GridId != PuzzleRules.InventoryId && !bb.Locked) cl.ReturnToInventory(bb.Uid, null);
                    var deep2 = PuzzleSolver.Search(cl, 300000);
                    Console.WriteLine($"   fail trial {trial}: deep={(deep != null)} deepCleared={(deep2 != null)} blocks=" + string.Join(" ", r.Blocks.Values.Select(x => x.Def.Id + "@" + x.GridId)));
                    continue;
                }
                var c = r.Clone();
                bool good = plan.All(m => PuzzleSolver.Apply(c, m)) && c.IsWin;
                if (good) ok++;
            }
            Console.WriteLine($"{Path.GetFileName(f)}: {ok}/{n} thắng, trung bình {(n > 0 ? ms / n : 0)} ms, chậm nhất {worst} ms");
            if (ok < n) fail++;
        }
        return fail == 0 ? 0 : 1;
    }

    static void RandomMove(PuzzleRules r, Random rnd)
    {
        var uids = r.Blocks.Keys.ToList();
        int kind = rnd.Next(3);
        if (kind == 0)
        {
            var pairs = (from a in uids from b in uids where a != b && r.ProbeCombine(a, b, out _) == PuzzleRules.CombineResult.Combined select (a, b)).ToList();
            if (pairs.Count > 0) { var p = pairs[rnd.Next(pairs.Count)]; r.TryCombine(p.a, p.b, null); return; }
        }
        if (kind == 2)
        {
            var onBoard = uids.Where(u => r.Blocks[u].GridId != PuzzleRules.InventoryId && !r.Blocks[u].Locked).ToList();
            if (onBoard.Count > 0) { r.ReturnToInventory(onBoard[rnd.Next(onBoard.Count)], null); return; }
        }
        var tray = uids.Where(u => r.Blocks[u].GridId == PuzzleRules.InventoryId && !r.Blocks[u].Locked && !r.Blocks[u].Def.Trash).ToList();
        if (tray.Count == 0) return;
        int uid = tray[rnd.Next(tray.Count)];
        var spots = new List<(string, Cell)>();
        foreach (var g in r.Grids.Values)
        {
            if (g.IsInventory) continue;
            for (int x = 0; x < g.Width; x++) for (int y = 0; y < g.Height; y++)
                if (r.IsFree(r.Blocks[uid].Def, g.Id, new Cell(x, y), uid)) spots.Add((g.Id, new Cell(x, y)));
        }
        if (spots.Count > 0) { var s = spots[rnd.Next(spots.Count)]; r.TryPlace(uid, s.Item1, s.Item2, null); }
    }
}
