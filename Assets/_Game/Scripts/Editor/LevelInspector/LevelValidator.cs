using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

public class LevelIssue
{
    public bool Error;      // true = lỗi (nên sửa trước khi lưu), false = cảnh báo
    public string Message;
    public int Tab;         // 0 Lưới, 1 Món, 2 Công thức, 3 Lời giải
}

/// <summary>Kiểm data level (C# thuần). Không kiểm ảnh, việc đó cần AssetDatabase nên cửa sổ tự làm.</summary>
public static class LevelValidator
{
    public static List<LevelIssue> Validate(LevelModel m)
    {
        var r = new List<LevelIssue>();
        Action<bool, int, string> add = (err, tab, msg) => r.Add(new LevelIssue { Error = err, Tab = tab, Message = msg });

        var grids = m.grids ?? new GridModel[0];
        var defs = m.defs ?? new BlockDefModel[0];
        var blocks = m.blocks ?? new BlockModel[0];
        var rules = m.rules ?? new CombineRuleModel[0];
        var sol = m.solution ?? new string[0];

        // --- Lưới
        if (!grids.Any(g => g.id == LevelOps.Inventory)) add(true, 0, "Thiếu khay (lưới id \"inventory\")");
        foreach (var grp in grids.GroupBy(g => g.id).Where(x => x.Count() > 1))
            add(true, 0, "Lưới '" + grp.Key + "' khai báo " + grp.Count() + " lần");
        foreach (var g in grids)
        {
            if (g.width <= 0 || g.height <= 0) add(true, 0, "Lưới '" + g.id + "' có kích thước " + g.width + "x" + g.height);
            foreach (var s in g.inactive ?? new string[0])
            {
                var p = (s ?? "").Replace(" ", "").Split(',');
                int x, y;
                if (p.Length != 2 || !int.TryParse(p[0], out x) || !int.TryParse(p[1], out y)) add(true, 0, "Lưới '" + g.id + "': ô tắt \"" + s + "\" sai định dạng x,y");
                else if (x < 0 || y < 0 || x >= g.width || y >= g.height) add(false, 0, "Lưới '" + g.id + "': ô tắt (" + x + "," + y + ") nằm ngoài lưới");
            }
        }

        // --- Món
        var defIds = new HashSet<string>();
        foreach (var d in defs)
        {
            if (string.IsNullOrEmpty(d.id)) { add(true, 1, "Có món không có id"); continue; }
            if (!defIds.Add(d.id)) add(true, 1, "Món '" + d.id + "' khai báo 2 lần trong defs");
            if (d.width <= 0 || d.height <= 0) add(true, 1, "Món '" + d.id + "' có kích thước " + d.width + "x" + d.height);
            var mt = Regex.Match(d.id, @"_(\d+)x(\d+)$");
            if (!mt.Success) add(false, 1, "Món '" + d.id + "': id nên kết thúc bằng _" + d.width + "x" + d.height);
            else if (int.Parse(mt.Groups[1].Value) != d.width || int.Parse(mt.Groups[2].Value) != d.height)
                add(false, 1, "Món '" + d.id + "': đuôi id không khớp kích thước " + d.width + "x" + d.height);
            foreach (var s in d.cells ?? new string[0])
            {
                try
                {
                    var c = Cell.Parse(s);
                    if (c.x < 0 || c.y < 0 || c.x >= d.width || c.y >= d.height) add(true, 1, "Món '" + d.id + "': ô (" + c.x + "," + c.y + ") nằm ngoài khung " + d.width + "x" + d.height);
                }
                catch (Exception) { add(true, 1, "Món '" + d.id + "': ô \"" + s + "\" sai định dạng x,y"); }
            }
        }

        // --- Món đặt sẵn
        var gridById = new Dictionary<string, GridModel>();
        foreach (var g in grids) if (!string.IsNullOrEmpty(g.id) && !gridById.ContainsKey(g.id)) gridById[g.id] = g;
        var occupied = new Dictionary<string, int>();
        for (int i = 0; i < blocks.Length; i++)
        {
            var b = blocks[i];
            var def = LevelOps.FindDef(m, b.def);
            GridModel g;
            if (def == null) { add(true, 0, "Món đặt sẵn #" + (i + 1) + ": '" + b.def + "' chưa khai báo trong defs"); continue; }
            if (!gridById.TryGetValue(b.grid ?? "", out g)) { add(true, 0, "Món '" + b.def + "' đặt vào lưới '" + b.grid + "' không tồn tại"); continue; }
            bool reportedOut = false, reportedOff = false;
            foreach (var c in LevelOps.CellsOfSafe(def))
            {
                int x = b.x + c.x, y = b.y + c.y;
                if (x < 0 || y < 0 || x >= g.width || y >= g.height)
                {
                    if (!reportedOut) add(true, 0, "Món '" + b.def + "' tại (" + b.x + "," + b.y + ") trong '" + g.id + "' nằm ngoài lưới " + g.width + "x" + g.height);
                    reportedOut = true; continue;
                }
                if (LevelOps.IsInactive(g, x, y) && !reportedOff)
                {
                    add(true, 0, "Món '" + b.def + "' tại (" + b.x + "," + b.y + ") trong '" + g.id + "' đè ô tắt (" + x + "," + y + ")");
                    reportedOff = true;
                }
                string key = g.id + "@" + x + "," + y;
                int other;
                if (occupied.TryGetValue(key, out other))
                {
                    if (other != i) add(true, 0, "Món '" + b.def + "' và '" + blocks[other].def + "' chồng nhau ở '" + g.id + "' (" + x + "," + y + ")");
                }
                else occupied[key] = i;
            }
        }

        // --- Công thức
        var seenRules = new HashSet<string>();
        for (int i = 0; i < rules.Length; i++)
        {
            var rule = rules[i];
            var ins = rule.inputs ?? new string[0];
            var outs = rule.outputs ?? new string[0];
            if (ins.Length != 2) add(false, 2, "Công thức #" + (i + 1) + " có " + ins.Length + " nguyên liệu (cần 2)");
            foreach (var id in ins.Concat(outs))
                if (!defIds.Contains(id)) add(true, 2, "Công thức #" + (i + 1) + ": món '" + id + "' chưa khai báo trong defs");
            string sig = string.Join(",", ins) + (rule.isBidirectional ? "<->" : "->") + string.Join(",", outs);
            if (!seenRules.Add(sig)) add(false, 2, "Công thức #" + (i + 1) + " trùng hệt một công thức khác");
        }

        // --- Món khai báo mà không dùng
        var used = new HashSet<string>(blocks.Select(b => b.def));
        foreach (var rule in rules) { foreach (var id in rule.inputs ?? new string[0]) used.Add(id); foreach (var id in rule.outputs ?? new string[0]) used.Add(id); }
        foreach (var d in defs) if (!string.IsNullOrEmpty(d.id) && !used.Contains(d.id)) add(false, 1, "Món '" + d.id + "' khai báo nhưng không dùng ở đâu");

        // --- Lời giải
        if (sol.Length == 0) add(false, 3, "Chưa có lời giải (solution trống). Game sẽ tự tìm khi cần gợi ý");
        for (int i = 0; i < sol.Length; i++)
        {
            string step = sol[i] ?? "";
            if (!Regex.IsMatch(step, @"^(combine:[^>]+>[^>]+|place:.+@.+:-?\d+,-?\d+|discard:.+)$"))
            {
                add(false, 3, "Bước " + (i + 1) + " không đúng định dạng: " + step);
                continue;
            }
            foreach (var id in LevelOps.StepDefs(step))
                if (!defIds.Contains(id)) add(true, 3, "Bước " + (i + 1) + ": món '" + id + "' chưa khai báo trong defs");
            string grid = LevelOps.StepGrid(step);
            if (grid != null && !gridById.ContainsKey(grid)) add(true, 3, "Bước " + (i + 1) + ": lưới '" + grid + "' không tồn tại");
        }
        return r;
    }
}
