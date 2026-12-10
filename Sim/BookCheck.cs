using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// Kiểm Design/merge_book.md bằng HÌNH HỌC THẬT (merge_book chỉ so tổng ô):
///   1. Trạng thái cuối mà merge_book đưa ra có xếp được lên bảng không (món chữ nhật WxH theo tên, không xoay).
///   2. Nếu không: duyệt các chuỗi ghép khác (công cụ dùng N lần / giữ lại, rác, món KHÓA) tìm trạng thái xếp được.
/// Không đủ dữ liệu để kết luận chắc: món không chữ nhật ([n] &lt; WxH, dùng khung bao), lưới khuyết ô "(N ô)",
/// cơ chế "trả lại" (lineage), món KHÓA đặt sẵn trên bảng (vị trí không rõ) -> đánh dấu.
///   dotnet run --project Sim -- --book [Design/merge_book.md] [report.md]
/// </summary>
static class BookCheck
{
    class Item
    {
        public string Id; public int W, H, N; public string Tag; public int Uses = -1; public bool Locked, Preplaced;
        /// <summary>Các hình có thể (ô x,y; y lên). Chữ nhật: 1 hình. Không chữ nhật: mọi hình liền khối N ô phủ đủ khung WxH,
        /// hoặc đúng hình trong level JSON của game nếu đã có.</summary>
        public List<(int x, int y)[]> Shapes;
        public bool ShapeKnown = true;
    }

    /// <summary>Hình thật của món lấy từ Assets/_Game/Levels/*.json (defs có cells).</summary>
    public static Dictionary<string, (int x, int y)[]> KnownShapes = new Dictionary<string, (int x, int y)[]>();
    class Out { public string Id; public bool Kept, Trash; }
    class Rule { public string A, B; public bool Bi, Dead; public List<Out> Outs = new List<Out>(); public int No; }
    class GridDef { public string Id; public int W, H; public int? Active; public string Tag; public bool Slot; }

    class Level
    {
        public int No; public string Stage, Title;
        public List<GridDef> Grids = new List<GridDef>();
        public List<Item> Tray = new List<Item>();
        public List<Rule> Rules = new List<Rule>();
        public Dictionary<string, Item> Info = new Dictionary<string, Item>();   // thuộc tính theo id
        public List<string> End = new List<string>();
        public string EndNote = "";
        public int ClaimedCombines = -1;
        public bool Lineage;
        public List<string> Notes = new List<string>();
    }

    static readonly Regex ItemRe = new Regex(@"`([^`]+)`\[(\d+)\]((?:\s*\([^)]*\))*)");
    static readonly Regex DimRe = new Regex(@"_(\d+)x(\d+)$");

    public static int Run(string bookPath, string reportPath)
    {
        LoadKnownShapes(Path.Combine(Path.GetDirectoryName(Path.GetDirectoryName(Path.GetFullPath(bookPath))), "Assets/_Game/Levels"));
        var levels = Parse(File.ReadAllLines(bookPath));
        var sb = new StringBuilder();
        var rows = new List<(Level L, string status, string detail)>();
        foreach (var L in levels)
        {
            var (status, detail) = Check(L);
            rows.Add((L, status, detail));
            Console.WriteLine($"L{L.No,3} {L.Stage,-22} {status,-8} {detail.Split('\n')[0]}");
        }

        var counts = rows.GroupBy(r => r.status).ToDictionary(g => g.Key, g => g.Count());
        sb.AppendLine("# Kiểm tra merge_book bằng hình học (bot Sim)");
        sb.AppendLine();
        sb.AppendLine($"Sinh bởi `dotnet run --project Sim -- --book`. merge_book tính lời giải theo TỔNG Ô; ở đây xếp thật từng món WxH (không xoay) lên từng lưới.");
        sb.AppendLine();
        sb.AppendLine("| Kết quả | Số level | Ý nghĩa |");
        sb.AppendLine("|---|---|---|");
        foreach (var (k, m) in new[] {
            ("OK", "Trạng thái cuối của merge_book xếp được."),
            ("OK*", "Xếp được, nhưng nhờ giả định (hình món tự đoán / lưới khuyết ô coi như đủ / không mô phỏng \"trả lại\") — cần dữ liệu gốc để chắc."),
            ("KHAC", "Trạng thái cuối của merge_book KHÔNG xếp được, nhưng có chuỗi ghép khác xếp được."),
            ("LOI", "Không tìm được trạng thái nào xếp được — level hỏng theo dữ liệu merge_book."),
            ("CHUACHAC", "Không xếp được nhưng dữ liệu thiếu (hình không chữ nhật / lưới khuyết ô / trả lại / hết giới hạn duyệt).") })
            sb.AppendLine($"| {k} | {(counts.TryGetValue(k, out var c) ? c : 0)} | {m} |");
        sb.AppendLine();
        sb.AppendLine("## Các level cần xem");
        sb.AppendLine();
        foreach (var r in rows.Where(r => r.status != "OK").OrderBy(r => r.status == "OK*" ? 1 : 0).ThenBy(r => r.L.No))
        {
            sb.AppendLine($"### L{r.L.No} · {r.L.Stage} — \"{r.L.Title}\" → **{r.status}**");
            sb.AppendLine();
            foreach (var line in r.detail.Split('\n')) sb.AppendLine("- " + line);
            sb.AppendLine();
        }
        sb.AppendLine("## Ghi chú dữ liệu (cả level OK)");
        sb.AppendLine();
        foreach (var r in rows.Where(r => r.L.Notes.Count > 0))
            sb.AppendLine($"- L{r.L.No} {r.L.Stage}: {string.Join("; ", r.L.Notes.Distinct())}");
        File.WriteAllText(reportPath, sb.ToString());
        Console.WriteLine($"\n{string.Join(", ", counts.Select(kv => kv.Key + "=" + kv.Value))}\nBáo cáo: {reportPath}");
        return 0;
    }

    static void LoadKnownShapes(string dir)
    {
        if (!Directory.Exists(dir)) return;
        var opt = new System.Text.Json.JsonSerializerOptions { IncludeFields = true, PropertyNameCaseInsensitive = true };
        foreach (var f in Directory.GetFiles(dir, "*.json"))
        {
            var lv = System.Text.Json.JsonSerializer.Deserialize<LevelModel>(File.ReadAllText(f), opt);
            foreach (var d in lv.defs)
            {
                if (d.cells == null || d.cells.Length == 0) continue;
                KnownShapes[d.id] = d.cells.Select(Cell.Parse).Select(c => (c.x, c.y)).ToArray();
            }
        }
    }

    #region Đọc merge_book

    static List<Level> Parse(string[] lines)
    {
        var levels = new List<Level>();
        Level L = null;
        string section = "";
        foreach (var raw in lines)
        {
            string line = raw.TrimEnd();
            var h = Regex.Match(line, @"^## L(\d+) · (\S+) — ""(.*)""");
            if (line.StartsWith("## ")) { L = null; section = ""; }
            if (h.Success)
            {
                L = new Level { No = int.Parse(h.Groups[1].Value), Stage = h.Groups[2].Value, Title = h.Groups[3].Value };
                levels.Add(L);
                continue;
            }
            if (L == null) continue;

            if (line.StartsWith("- **Bảng:**"))
            {
                section = "board";
                string body = line.Substring(line.IndexOf('—') + 1).Trim();
                foreach (var part in body.Split(';'))
                {
                    var m = Regex.Match(part.Trim(), @"^(\S+) (\d+)x(\d+)(?: \((\d+) ô\))?(?: tag (\w+))?( \[slot\])?");
                    if (!m.Success) { L.Notes.Add("không đọc được lưới: " + part.Trim()); continue; }
                    var g = new GridDef { Id = m.Groups[1].Value, W = int.Parse(m.Groups[2].Value), H = int.Parse(m.Groups[3].Value) };
                    if (m.Groups[4].Success) g.Active = int.Parse(m.Groups[4].Value);
                    if (m.Groups[5].Success) g.Tag = m.Groups[5].Value;
                    g.Slot = m.Groups[6].Success;
                    L.Grids.Add(g);
                }
            }
            else if (line.StartsWith("- **Khay"))
            {
                section = "tray";
                foreach (Match m in ItemRe.Matches(line)) L.Tray.Add(ReadItem(L, m));
            }
            else if (line.StartsWith("- **Công thức")) section = "rules";
            else if (line.StartsWith("- **Lời giải"))
            {
                section = "solution";
                var m = Regex.Match(line, @"\((\d+) lần ghép");
                if (m.Success) L.ClaimedCombines = int.Parse(m.Groups[1].Value);
            }
            else if (line.StartsWith("- **")) section = "other";
            else if (section == "rules")
            {
                var m = Regex.Match(line, @"^\s*(\d+)\.\s*(✗\s*)?(.*?)\s*(→|⇄)\s*(.*?)\s*⇒\s*(.*)$");
                if (!m.Success) continue;
                var a = ItemRe.Match(m.Groups[3].Value);
                var b = ItemRe.Match(m.Groups[5].Value);
                if (!a.Success || !b.Success) continue;
                ReadItem(L, a); ReadItem(L, b);
                var r = new Rule
                {
                    No = int.Parse(m.Groups[1].Value), Dead = m.Groups[2].Success,
                    A = a.Groups[1].Value, B = b.Groups[1].Value, Bi = m.Groups[4].Value == "⇄",
                };
                string outs = Regex.Replace(m.Groups[6].Value, @"_\[.*?\]_", "");
                foreach (var part in outs.Split(new[] { " + " }, StringSplitOptions.None))
                {
                    var om = ItemRe.Match(part);
                    if (!om.Success) continue;
                    ReadItem(L, om);
                    r.Outs.Add(new Out { Id = om.Groups[1].Value, Kept = part.Contains("giữ lại"), Trash = part.Contains("(rác)") });
                }
                L.Rules.Add(r);
            }
            else if (section == "solution")
            {
                if (line.Contains("trả lại")) L.Lineage = true;
                var m = Regex.Match(line, @"→ còn \d+ món lên bảng: (.*) — (.*)$");
                if (m.Success)
                {
                    foreach (Match im in ItemRe.Matches(m.Groups[1].Value)) { ReadItem(L, im); L.End.Add(im.Groups[1].Value); }
                    L.EndNote = m.Groups[2].Value;
                }
            }
        }
        return levels;
    }

    static Item ReadItem(Level L, Match m)
    {
        string id = m.Groups[1].Value;
        if (!L.Info.TryGetValue(id, out var it))
        {
            it = new Item { Id = id, N = int.Parse(m.Groups[2].Value) };
            var d = DimRe.Match(id);
            if (d.Success) { it.W = int.Parse(d.Groups[1].Value); it.H = int.Parse(d.Groups[2].Value); }
            else { it.W = it.N; it.H = 1; L.Notes.Add($"{id}: tên không có WxH"); }
            if (it.N > it.W * it.H) L.Notes.Add($"{id}: [{it.N}] lớn hơn {it.W}x{it.H}");
            it.Shapes = ShapesFor(it);
            L.Info[id] = it;
        }
        string extra = m.Groups[3].Value;
        var tag = Regex.Match(extra, @"tag (\w+)");
        if (tag.Success) it.Tag = tag.Groups[1].Value;
        var uses = Regex.Match(extra, @"dùng (\d+) lần");
        var copy = new Item { Id = id, W = it.W, H = it.H, N = it.N, Tag = it.Tag, Shapes = it.Shapes, ShapeKnown = it.ShapeKnown };
        if (uses.Success) { copy.Uses = int.Parse(uses.Groups[1].Value); it.Uses = copy.Uses; }
        if (extra.Contains("KHÓA")) { copy.Locked = true; it.Locked = true; }
        if (extra.Contains("đặt sẵn")) { copy.Preplaced = true; it.Preplaced = true; }
        return copy;
    }

    static List<(int x, int y)[]> ShapesFor(Item it)
    {
        if (KnownShapes.TryGetValue(it.Id, out var known)) return new List<(int, int)[]> { known };
        var all = new List<(int, int)>();
        for (int y = 0; y < it.H; y++) for (int x = 0; x < it.W; x++) all.Add((x, y));
        if (it.N == it.W * it.H) return new List<(int, int)[]> { all.ToArray() };
        it.ShapeKnown = false;
        bool bigger = it.N > it.W * it.H;   // tên ghi WxH nhưng chiếm nhiều ô hơn -> thử khung rộng thêm 1
        if (bigger)
        {
            all.Clear();
            for (int y = 0; y < it.H + 1; y++) for (int x = 0; x < it.W + 1; x++) all.Add((x, y));
        }
        var res = new List<(int x, int y)[]>();
        int n = all.Count;
        if (n > 20) return new List<(int, int)[]> { all.ToArray() };
        for (int mask = 0; mask < (1 << n); mask++)
        {
            if (CountBits(mask) != it.N) continue;
            var cells = Enumerable.Range(0, n).Where(i => (mask >> i & 1) == 1).Select(i => all[i]).ToArray();
            if (!bigger && (cells.Select(c => c.Item1).Distinct().Count() != it.W || cells.Select(c => c.Item2).Distinct().Count() != it.H)) continue;
            if (bigger && (cells.Min(c => c.Item1) != 0 || cells.Min(c => c.Item2) != 0)) continue;   // bỏ hình trùng do tịnh tiến
            if (!Connected(cells)) continue;
            res.Add(cells);
        }
        if (res.Count == 0 && !bigger)
        {
            // Không hình nào phủ đủ khung (VD [1] trong khung 2x2): thử mọi hình liền khối N ô trong khung
            for (int mask = 0; mask < (1 << n); mask++)
            {
                if (CountBits(mask) != it.N) continue;
                var cells = Enumerable.Range(0, n).Where(i => (mask >> i & 1) == 1).Select(i => all[i]).ToArray();
                if (cells.Min(c => c.Item1) != 0 || cells.Min(c => c.Item2) != 0 || !Connected(cells)) continue;
                res.Add(cells);
            }
        }
        return res.Count > 0 ? res : new List<(int, int)[]> { all.ToArray() };
    }

    static int CountBits(int v) { int c = 0; while (v != 0) { c += v & 1; v >>= 1; } return c; }

    static bool Connected((int x, int y)[] cells)
    {
        var set = new HashSet<(int, int)>(cells);
        var seen = new HashSet<(int, int)> { cells[0] };
        var st = new Stack<(int x, int y)>(); st.Push(cells[0]);
        while (st.Count > 0)
        {
            var c = st.Pop();
            foreach (var d in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
            {
                var nb = (c.x + d.Item1, c.y + d.Item2);
                if (set.Contains(nb) && seen.Add(nb)) st.Push(nb);
            }
        }
        return seen.Count == cells.Length;
    }

    #endregion

    #region Kiểm 1 level

    static (string, string) Check(Level L)
    {
        bool irregular = L.Info.Values.Any(i => !i.ShapeKnown);
        bool masked = L.Grids.Any(g => g.Active.HasValue && g.Active < g.W * g.H);
        bool preplaced = L.Tray.Any(i => i.Preplaced);
        var why = new List<string>();
        if (irregular) why.Add("món không chữ nhật chưa rõ hình: " + string.Join(", ", L.Info.Values.Where(i => !i.ShapeKnown).Select(i => $"{i.Id}[{i.N}]")) + " (bot thử mọi hình liền khối vừa khung)");
        if (masked) why.Add("lưới khuyết ô không rõ vị trí: " + string.Join(", ", L.Grids.Where(g => g.Active < g.W * g.H).Select(g => $"{g.Id} {g.W}x{g.H} ({g.Active} ô)")) + " (coi như đủ ô)");
        if (L.Lineage) why.Add("có \"trả lại\" (lineage) — bot không mô phỏng");
        if (preplaced) why.Add("món KHÓA đặt sẵn trên bảng (vị trí không rõ, cho bot tự đặt)");
        foreach (var w in why) L.Notes.Add(w);

        if (L.End.Count == 0) return ("CHUACHAC", "merge_book không có trạng thái cuối");

        var endPack = Pack(L, L.End, out bool endTimeout);
        if (endPack != null)
            return why.Count == 0 ? ("OK", "Xếp được: " + endPack)
                : ("OK*", "Xếp được nhờ giả định: " + string.Join("; ", why) + "\nXếp: " + endPack);

        var lines = new List<string>
        {
            $"Trạng thái cuối của merge_book ({L.ClaimedCombines} lần ghép, {L.EndNote}) KHÔNG xếp được lên bảng"
                + (endTimeout ? " (hết giới hạn duyệt)" : "") + ".",
            "Bảng: " + string.Join("; ", L.Grids.Select(g => $"{g.Id} {g.W}x{g.H}" + (g.Tag != null ? " tag " + g.Tag : "") + (g.Slot ? " slot" : ""))),
            "Món cuối: " + string.Join(", ", L.End.Select(e => $"{e}[{L.Info[e].N}]" + (L.Info[e].Tag != null ? "(tag " + L.Info[e].Tag + ")" : ""))),
        };

        var alt = SearchAlternatives(L, out int states, out bool capped, out int packTimeouts);
        if (alt != null)
        {
            lines.Add($"Có lời giải khác ({alt.Value.path.Count} lần ghép): " + (alt.Value.path.Count == 0 ? "không ghép" : string.Join(" → ", alt.Value.path)));
            lines.Add("Xếp: " + alt.Value.layout);
            foreach (var w in why) lines.Add("Lưu ý: " + w);
            return ("KHAC", string.Join("\n", lines));
        }
        lines.Add($"Duyệt {states} trạng thái ghép" + (capped ? " (chạm giới hạn)" : "") + ": không trạng thái nào xếp được" + (packTimeouts > 0 ? $" ({packTimeouts} lần xếp hết giới hạn)" : "") + ".");
        foreach (var w in why) lines.Add("Lưu ý: " + w);
        bool unsure = why.Count > 0 || capped || endTimeout || packTimeouts > 0;
        return (unsure ? "CHUACHAC" : "LOI", string.Join("\n", lines));
    }

    /// <summary>BFS trên tập món (id + số lượt còn) qua các công thức; tìm trạng thái xếp được, ít lần ghép nhất.</summary>
    static (List<string> path, string layout)? SearchAlternatives(Level L, out int states, out bool capped, out int packTimeouts)
    {
        var start = L.Tray.Select(i => (i.Id, i.Uses)).ToList();
        var seen = new HashSet<string> { Key(start) };
        var q = new Queue<(List<(string id, int uses)> s, List<string> path)>();
        q.Enqueue((start, new List<string>()));
        var packed = new HashSet<string>();
        int capacity = L.Grids.Sum(g => g.Slot ? 1000 : (g.Active ?? g.W * g.H));
        states = 0; capped = false; packTimeouts = 0;
        while (q.Count > 0)
        {
            if (++states > 60000) { capped = true; break; }
            var (s, path) = q.Dequeue();

            bool lockedLeft = s.Any(t => L.Info[t.id].Locked && !L.Info[t.id].Preplaced);
            if (!lockedLeft && s.Sum(t => L.Info[t.id].N) <= capacity)
            {
                var ids = s.Select(t => t.id).OrderBy(x => x, StringComparer.Ordinal).ToList();
                if (packed.Add(string.Join(",", ids)))
                {
                    var layout = Pack(L, ids, out bool to);
                    if (to) packTimeouts++;
                    if (layout != null) return (path, layout);
                }
            }

            for (int i = 0; i < s.Count; i++)
            for (int j = 0; j < s.Count; j++)
            {
                if (i == j) continue;
                var a = s[i]; var b = s[j];
                if (L.Info[a.id].Locked) continue;   // món khóa không kéo được
                foreach (var r in L.Rules)
                {
                    if (!((r.A == a.id && r.B == b.id) || (r.Bi && r.A == b.id && r.B == a.id))) continue;
                    var n = new List<(string, int)>(s);
                    n.RemoveAt(Math.Max(i, j)); n.RemoveAt(Math.Min(i, j));
                    foreach (var o in r.Outs)
                    {
                        if (o.Trash) continue;
                        if (o.Kept && (o.Id == a.id || o.Id == b.id))
                        {
                            var src = o.Id == a.id ? a : b;
                            if (src.uses == 1) continue;   // hết lượt
                            n.Add((src.id, src.uses > 1 ? src.uses - 1 : -1));
                        }
                        else n.Add((o.Id, L.Info[o.Id].Uses));   // món mới: số lượt ghi ở công thức "(dùng N lần)"
                    }
                    if (seen.Add(Key(n))) q.Enqueue((n, new List<string>(path) { $"#{r.No} {a.id}→{b.id}" }));
                }
            }
        }
        return null;
    }

    static string Key(List<(string id, int uses)> s) => string.Join(",", s.Select(t => t.id + ":" + t.uses).OrderBy(x => x, StringComparer.Ordinal));

    #endregion

    #region Xếp hình

    class Kind { public List<string> Names = new List<string>(); public Item It; public int Count; }

    class PackCtx
    {
        public List<GridDef> Normal;
        public bool[][,] Used, Skip;
        public int Open, Nodes;
        public bool Timeout;
        public List<Kind> Kinds;
        public List<string> Placed = new List<string>();
    }

    /// <summary>Xếp danh sách món lên bảng. Trả mô tả vị trí, null nếu không xếp được.</summary>
    static string Pack(Level L, List<string> ids, out bool timeout)
    {
        timeout = false;
        var items = ids.Select(id => L.Info[id]).ToList();
        if (items.Any(i => i.Locked && !i.Preplaced)) return null;
        var slots = L.Grids.Where(g => g.Slot).ToList();
        var normal = L.Grids.Where(g => !g.Slot).ToList();

        string result = null;
        bool to = false;
        AssignSlots(0, slots, items, new List<string>(), rest =>
        {
            var r = PackCells(normal, rest, out bool t);
            to |= t;
            if (r == null) return false;
            result = r;
            return true;
        }, out string slotDesc);
        timeout = to;
        return result == null ? null : (slotDesc.Length > 0 ? slotDesc + " | " : "") + result;
    }

    static bool AssignSlots(int si, List<GridDef> slots, List<Item> rest, List<string> desc, Func<List<Item>, bool> then, out string slotDesc)
    {
        slotDesc = "";
        if (si == slots.Count)
        {
            bool ok = then(rest);
            if (ok) slotDesc = string.Join(", ", desc);
            return ok;
        }
        var s = slots[si];
        var tried = new HashSet<string>();
        for (int k = 0; k < rest.Count; k++)
        {
            var it = rest[k];
            if (s.Tag != null && it.Tag != s.Tag) continue;
            if (!tried.Add(it.Id)) continue;
            var next = new List<Item>(rest); next.RemoveAt(k);
            desc.Add($"{s.Id}={it.Id}");
            if (AssignSlots(si + 1, slots, next, desc, then, out slotDesc)) return true;
            desc.RemoveAt(desc.Count - 1);
        }
        return AssignSlots(si + 1, slots, rest, desc, then, out slotDesc);   // slot để trống
    }

    static string ShapeSig(Item it) => string.Join("/", it.Shapes.Select(sh => string.Join(" ", sh.OrderBy(c => c.y).ThenBy(c => c.x))));

    static string PackCells(List<GridDef> grids, List<Item> items, out bool timeout)
    {
        timeout = false;
        if (items.Count == 0) return "(không còn món ngoài slot)";
        var c = new PackCtx
        {
            Normal = grids,
            Used = grids.Select(g => new bool[g.W, g.H]).ToArray(),
            Skip = grids.Select(g => new bool[g.W, g.H]).ToArray(),
            Open = grids.Sum(g => g.W * g.H),
        };
        // Món cùng hình + cùng tag đổi chỗ cho nhau được -> một loại
        c.Kinds = items.GroupBy(i => ShapeSig(i) + ":" + i.Tag)
            .Select(g => new Kind { It = g.First(), Count = g.Count(), Names = g.Select(i => i.Id).ToList() }).ToList();
        int need = items.Sum(i => i.N);
        if (need > c.Open) return null;
        bool ok = Dfs(c, need);
        timeout = c.Timeout;
        return ok ? string.Join(", ", c.Placed) : null;
    }

    static bool Dfs(PackCtx c, int need)
    {
        if (need == 0) return true;
        if (++c.Nodes > 3_000_000) { c.Timeout = true; return false; }
        if (c.Open < need) return false;

        // Ô trống đầu tiên (lưới theo thứ tự, hàng trên xuống, trái sang phải): món phủ nó phải nhận nó làm ô "đầu" của hình
        int gi = -1, tx = 0, ty = 0;
        for (int g = 0; g < c.Normal.Count && gi < 0; g++)
        {
            var G = c.Normal[g];
            for (int y = G.H - 1; y >= 0 && gi < 0; y--)
            for (int x = 0; x < G.W; x++)
                if (!c.Used[g][x, y] && !c.Skip[g][x, y]) { gi = g; tx = x; ty = y; break; }
        }
        if (gi < 0) return false;
        var grid = c.Normal[gi];

        foreach (var k in c.Kinds)
        {
            if (k.Count == 0) continue;
            if (grid.Tag != null && k.It.Tag != grid.Tag) continue;   // ô có tag chỉ nhận món cùng tag
            foreach (var shape in k.It.Shapes)
            {
                var head = shape.OrderByDescending(p => p.y).ThenBy(p => p.x).First();
                int ox = tx - head.x, oy = ty - head.y;
                if (!Fits(c, gi, grid, shape, ox, oy)) continue;
                Set(c, gi, shape, ox, oy, true);
                k.Count--;
                c.Placed.Add($"{k.Names[k.Count]}@{grid.Id}({ox},{oy})" + (k.It.Shapes.Count > 1 ? "[hình " + string.Join(" ", shape) + "]" : ""));
                if (Dfs(c, need - shape.Length)) return true;
                c.Placed.RemoveAt(c.Placed.Count - 1);
                k.Count++;
                Set(c, gi, shape, ox, oy, false);
            }
        }

        // Bỏ trống ô này nếu còn dư chỗ
        if (c.Open - 1 >= need)
        {
            c.Skip[gi][tx, ty] = true; c.Open--;
            bool ok = Dfs(c, need);
            c.Skip[gi][tx, ty] = false; c.Open++;
            if (ok) return true;
        }
        return false;
    }

    static bool Fits(PackCtx c, int gi, GridDef g, (int x, int y)[] shape, int ox, int oy)
    {
        foreach (var p in shape)
        {
            int x = ox + p.x, y = oy + p.y;
            if (x < 0 || y < 0 || x >= g.W || y >= g.H) return false;
            if (c.Used[gi][x, y] || c.Skip[gi][x, y]) return false;
        }
        return true;
    }

    static void Set(PackCtx c, int gi, (int x, int y)[] shape, int ox, int oy, bool v)
    {
        foreach (var p in shape) c.Used[gi][ox + p.x, oy + p.y] = v;
        c.Open += v ? -shape.Length : shape.Length;
    }

    #endregion
}
