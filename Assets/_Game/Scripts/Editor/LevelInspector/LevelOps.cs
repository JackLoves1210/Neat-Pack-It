using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;

/// <summary>
/// Các thao tác sửa LevelModel (C# thuần, không đụng UI). Mọi hàm sửa thẳng model đưa vào;
/// cửa sổ gọi chúng trong LevelDraft.Edit để có Undo và biết "chưa lưu".
/// </summary>
public static class LevelOps
{
    public const string Inventory = "inventory";

    // ------------------------------------------------------------------ Mảng

    public static T[] Append<T>(T[] a, T item)
    {
        int n = a == null ? 0 : a.Length;
        var r = new T[n + 1];
        if (n > 0) Array.Copy(a, r, n);
        r[n] = item;
        return r;
    }

    public static T[] RemoveAt<T>(T[] a, int index)
    {
        if (a == null || index < 0 || index >= a.Length) return a;
        var r = new T[a.Length - 1];
        for (int i = 0, k = 0; i < a.Length; i++) if (i != index) r[k++] = a[i];
        return r;
    }

    public static T[] InsertAt<T>(T[] a, int index, T item)
    {
        int n = a == null ? 0 : a.Length;
        index = Math.Max(0, Math.Min(index, n));
        var r = new T[n + 1];
        for (int i = 0, k = 0; i < r.Length; i++) r[i] = i == index ? item : a[k++];
        return r;
    }

    /// <summary>Đổi chỗ phần tử với hàng xóm (delta = -1 lên, +1 xuống). Trả false nếu ra ngoài mảng.</summary>
    public static bool Move<T>(T[] a, int index, int delta)
    {
        int j = index + delta;
        if (a == null || index < 0 || index >= a.Length || j < 0 || j >= a.Length) return false;
        T t = a[index]; a[index] = a[j]; a[j] = t;
        return true;
    }

    public static string[] Strs(string[] a) { return a ?? new string[0]; }

    // ------------------------------------------------------------------ Món (defs)

    public static BlockDefModel FindDef(LevelModel m, string id)
    {
        if (id == null) return null;
        foreach (var d in m.defs ?? new BlockDefModel[0]) if (d.id == id) return d;
        return null;
    }

    public static bool IsValidName(string name) { return !string.IsNullOrEmpty(name) && Regex.IsMatch(name, @"^[A-Za-z0-9][A-Za-z0-9_\-]*$"); }

    public static string MakeId(string name, int w, int h) { return name + "_" + w + "x" + h; }

    /// <summary>Phần tên bỏ đuôi _WxH.</summary>
    public static string NameOf(string id) { return Regex.Replace(id ?? "", @"_\d+x\d+$", ""); }

    public static BlockDefModel NewDef(string name, int w, int h)
    {
        return new BlockDefModel { id = MakeId(name, w, h), width = w, height = h, cells = new string[0] };
    }

    /// <summary>Ô món chiếm. Cells sai định dạng thì ném FormatException (nơi gọi tự bắt).</summary>
    public static Cell[] CellsOf(BlockDefModel d) { return BlockDef.From(d).Cells; }

    public static Cell[] CellsOfSafe(BlockDefModel d)
    {
        try { return CellsOf(d); } catch (Exception) { return new Cell[0]; }
    }

    static string CellStr(int x, int y) { return x + "," + y; }

    /// <summary>Bật/tắt một ô trong khung WxH của món. Cells đủ khung thì lưu rỗng (như file gốc). Luôn giữ ít nhất 1 ô.</summary>
    public static bool ToggleDefCell(BlockDefModel d, int x, int y)
    {
        if (x < 0 || y < 0 || x >= d.width || y >= d.height) return false;
        var set = new HashSet<Cell>(CellsOfSafe(d));
        if (set.Count == 0) for (int yy = 0; yy < d.height; yy++) for (int xx = 0; xx < d.width; xx++) set.Add(new Cell(xx, yy));
        var c = new Cell(x, y);
        if (!set.Remove(c)) set.Add(c);
        if (set.Count == 0) return false;
        SetDefCells(d, set);
        return true;
    }

    static void SetDefCells(BlockDefModel d, HashSet<Cell> set)
    {
        if (set.Count == d.width * d.height) { d.cells = new string[0]; return; }
        d.cells = set.OrderBy(c => c.y).ThenBy(c => c.x).Select(c => CellStr(c.x, c.y)).ToArray();
    }

    /// <summary>Đổi khung WxH của món; ô nằm ngoài khung bị cắt.</summary>
    public static void SetDefSize(BlockDefModel d, int w, int h)
    {
        w = Math.Max(1, w); h = Math.Max(1, h);
        var old = CellsOfSafe(d);
        var set = new HashSet<Cell>(old.Where(c => c.x < w && c.y < h));
        bool wasRect = d.cells == null || d.cells.Length == 0;
        d.width = w; d.height = h;
        if (wasRect || set.Count == 0) { d.cells = new string[0]; return; }
        SetDefCells(d, set);
    }

    /// <summary>Chỗ nào đang dùng món này (để hỏi trước khi xoá / đổi tên).</summary>
    public static List<string> UsagesOf(LevelModel m, string id)
    {
        var r = new List<string>();
        int nb = (m.blocks ?? new BlockModel[0]).Count(b => b.def == id);
        if (nb > 0) r.Add(nb + " món đặt sẵn (blocks)");
        var rules = m.rules ?? new CombineRuleModel[0];
        for (int i = 0; i < rules.Length; i++)
            if (Strs(rules[i].inputs).Contains(id) || Strs(rules[i].outputs).Contains(id)) r.Add("công thức #" + (i + 1));
        var sol = Strs(m.solution);
        for (int i = 0; i < sol.Length; i++)
            if (StepDefs(sol[i]).Contains(id)) r.Add("bước lời giải " + (i + 1));
        return r;
    }

    public static void RemoveDef(LevelModel m, string id)
    {
        m.defs = (m.defs ?? new BlockDefModel[0]).Where(d => d.id != id).ToArray();
    }

    /// <summary>Xoá món và mọi chỗ dùng nó: block đặt sẵn, công thức nhắc tới nó, bước lời giải nhắc tới nó.</summary>
    public static void RemoveDefCascade(LevelModel m, string id)
    {
        m.blocks = (m.blocks ?? new BlockModel[0]).Where(b => b.def != id).ToArray();
        m.rules = (m.rules ?? new CombineRuleModel[0]).Where(r => !Strs(r.inputs).Contains(id) && !Strs(r.outputs).Contains(id)).ToArray();
        m.solution = Strs(m.solution).Where(st => !StepDefs(st).Contains(id)).ToArray();
        RemoveDef(m, id);
    }

    /// <summary>Xoá mọi món, kéo theo món đặt sẵn, công thức và lời giải. Lưới giữ nguyên.</summary>
    public static void ClearDefs(LevelModel m)
    {
        m.defs = new BlockDefModel[0];
        m.blocks = new BlockModel[0];
        m.rules = new CombineRuleModel[0];
        m.solution = new string[0];
    }

    /// <summary>Xoá mọi công thức. Lời giải dựa trên công thức nên xoá theo; món giữ nguyên.</summary>
    public static void ClearRules(LevelModel m)
    {
        m.rules = new CombineRuleModel[0];
        m.solution = new string[0];
    }

    /// <summary>Đổi id món ở mọi nơi: defs, blocks, rules, solution (so khớp nguyên token, không thay chuỗi con).</summary>
    public static void RenameDef(LevelModel m, string oldId, string newId)
    {
        foreach (var d in m.defs ?? new BlockDefModel[0]) if (d.id == oldId) d.id = newId;
        foreach (var b in m.blocks ?? new BlockModel[0]) if (b.def == oldId) b.def = newId;
        foreach (var r in m.rules ?? new CombineRuleModel[0])
        {
            if (r.inputs != null) for (int i = 0; i < r.inputs.Length; i++) if (r.inputs[i] == oldId) r.inputs[i] = newId;
            if (r.outputs != null) for (int i = 0; i < r.outputs.Length; i++) if (r.outputs[i] == oldId) r.outputs[i] = newId;
        }
        if (m.solution != null) for (int i = 0; i < m.solution.Length; i++) m.solution[i] = RenameInStep(m.solution[i], oldId, newId);
    }

    // ------------------------------------------------------------------ Lời giải: combine:A>B | place:A@grid:x,y | discard:A

    public static string MakeCombine(string a, string b) { return "combine:" + a + ">" + b; }
    public static string MakePlace(string a, string grid, int x, int y) { return "place:" + a + "@" + grid + ":" + x + "," + y; }
    public static string MakeDiscard(string a) { return "discard:" + a; }

    public static string RenameInStep(string step, string oldId, string newId)
    {
        int colon = (step ?? "").IndexOf(':');
        if (colon <= 0) return step;
        string kind = step.Substring(0, colon), body = step.Substring(colon + 1);
        if (kind == "combine")
        {
            var p = body.Split('>');
            if (p.Length != 2) return step;
            if (p[0] == oldId) p[0] = newId;
            if (p[1] == oldId) p[1] = newId;
            return kind + ":" + p[0] + ">" + p[1];
        }
        if (kind == "place")
        {
            int at = body.IndexOf('@');
            if (at > 0 && body.Substring(0, at) == oldId) return kind + ":" + newId + body.Substring(at);
        }
        else if (kind == "discard" && body == oldId) return kind + ":" + newId;
        return step;
    }

    /// <summary>Các id món mà một bước lời giải nhắc tới.</summary>
    public static List<string> StepDefs(string step)
    {
        var r = new List<string>();
        int colon = (step ?? "").IndexOf(':');
        if (colon <= 0) return r;
        string kind = step.Substring(0, colon), body = step.Substring(colon + 1);
        if (kind == "combine") { foreach (var s in body.Split('>')) r.Add(s); }
        else if (kind == "place") { int at = body.IndexOf('@'); if (at > 0) r.Add(body.Substring(0, at)); }
        else if (kind == "discard") r.Add(body);
        return r;
    }

    /// <summary>Lưới mà một bước "place" nhắc tới (null nếu không phải place).</summary>
    public static string StepGrid(string step)
    {
        var mt = Regex.Match(step ?? "", @"^place:(.+)@(.+):(-?\d+),(-?\d+)$");
        return mt.Success ? mt.Groups[2].Value : null;
    }

    // ------------------------------------------------------------------ Lưới

    public static GridModel FindGrid(LevelModel m, string id)
    {
        foreach (var g in m.grids ?? new GridModel[0]) if (g.id == id) return g;
        return null;
    }

    static string Norm(string s) { return (s ?? "").Replace(" ", ""); }

    public static bool IsInactive(GridModel g, int x, int y)
    {
        string key = CellStr(x, y);
        foreach (var s in Strs(g.inactive)) if (Norm(s) == key) return true;
        return false;
    }

    public static void ToggleInactive(GridModel g, int x, int y)
    {
        if (x < 0 || y < 0 || x >= g.width || y >= g.height) return;
        string key = CellStr(x, y);
        var list = Strs(g.inactive).ToList();
        int idx = list.FindIndex(s => Norm(s) == key);
        if (idx >= 0) list.RemoveAt(idx); else list.Add(key);
        g.inactive = list.OrderBy(s => ParseY(s)).ThenBy(s => ParseX(s)).ToArray();
    }

    static int ParseX(string s) { var p = Norm(s).Split(','); int v; return p.Length == 2 && int.TryParse(p[0], out v) ? v : 0; }
    static int ParseY(string s) { var p = Norm(s).Split(','); int v; return p.Length == 2 && int.TryParse(p[1], out v) ? v : 0; }

    public static string NewGridId(LevelModel m)
    {
        int n = 1;
        while (FindGrid(m, "Grid_" + n) != null) n++;
        return "Grid_" + n;
    }

    public static GridModel AddGrid(LevelModel m, int w, int h)
    {
        var g = new GridModel { id = NewGridId(m), width = Math.Max(1, w), height = Math.Max(1, h), inactive = new string[0] };
        // đặt trước khay cho giống các file hiện có (khay là lưới cuối)
        var list = (m.grids ?? new GridModel[0]).ToList();
        int inv = list.FindIndex(x => x.id == Inventory);
        if (inv < 0) list.Add(g); else list.Insert(inv, g);
        m.grids = list.ToArray();
        return g;
    }

    /// <summary>Xoá lưới cùng các món đặt trên nó. Không cho xoá khay.</summary>
    public static void RemoveGrid(LevelModel m, string gridId)
    {
        if (gridId == Inventory) return;
        m.grids = (m.grids ?? new GridModel[0]).Where(g => g.id != gridId).ToArray();
        m.blocks = (m.blocks ?? new BlockModel[0]).Where(b => b.grid != gridId).ToArray();
    }

    /// <summary>Chỉ số các block sẽ rơi ra ngoài (hoặc đè ô tắt) nếu lưới đổi sang w x h.</summary>
    public static List<int> BlocksOutside(LevelModel m, string gridId, int w, int h)
    {
        var r = new List<int>();
        var g = FindGrid(m, gridId);
        var blocks = m.blocks ?? new BlockModel[0];
        for (int i = 0; i < blocks.Length; i++)
        {
            if (blocks[i].grid != gridId) continue;
            var def = FindDef(m, blocks[i].def);
            if (def == null) continue;
            foreach (var c in CellsOfSafe(def))
            {
                int x = blocks[i].x + c.x, y = blocks[i].y + c.y;
                if (x < 0 || y < 0 || x >= w || y >= h || (g != null && IsInactive(g, x, y))) { r.Add(i); break; }
            }
        }
        return r;
    }

    /// <summary>Đổi kích thước lưới; ô tắt nằm ngoài bị bỏ. Block ra ngoài do nơi gọi xử lý (BlocksOutside).</summary>
    public static void ResizeGrid(GridModel g, int w, int h)
    {
        g.width = Math.Max(1, w); g.height = Math.Max(1, h);
        g.inactive = Strs(g.inactive).Where(s => ParseX(s) < g.width && ParseY(s) < g.height).ToArray();
    }

    public static void RemoveBlocks(LevelModel m, IEnumerable<int> indices)
    {
        var drop = new HashSet<int>(indices);
        var list = new List<BlockModel>();
        var blocks = m.blocks ?? new BlockModel[0];
        for (int i = 0; i < blocks.Length; i++) if (!drop.Contains(i)) list.Add(blocks[i]);
        m.blocks = list.ToArray();
    }

    /// <summary>Chỉ số block đang chiếm ô (x,y) của lưới, -1 nếu trống. ignore = chỉ số bỏ qua (khi dời chính nó).</summary>
    public static int BlockAt(LevelModel m, string gridId, int x, int y, int ignore = -1)
    {
        var blocks = m.blocks ?? new BlockModel[0];
        for (int i = 0; i < blocks.Length; i++)
        {
            if (i == ignore || blocks[i].grid != gridId) continue;
            var def = FindDef(m, blocks[i].def);
            if (def == null) continue;
            foreach (var c in CellsOfSafe(def))
                if (blocks[i].x + c.x == x && blocks[i].y + c.y == y) return i;
        }
        return -1;
    }

    /// <summary>Đặt món có vừa không: trong lưới, không ô tắt, không đè món khác. why = lý do nếu không vừa.</summary>
    public static bool CanPlace(LevelModel m, string defId, string gridId, int x, int y, int ignore, out string why)
    {
        why = null;
        var def = FindDef(m, defId);
        var g = FindGrid(m, gridId);
        if (def == null) { why = "Món '" + defId + "' chưa khai báo"; return false; }
        if (g == null) { why = "Không có lưới '" + gridId + "'"; return false; }
        foreach (var c in CellsOfSafe(def))
        {
            int cx = x + c.x, cy = y + c.y;
            if (cx < 0 || cy < 0 || cx >= g.width || cy >= g.height) { why = "Ô (" + cx + "," + cy + ") nằm ngoài lưới " + g.width + "x" + g.height; return false; }
            if (IsInactive(g, cx, cy)) { why = "Ô (" + cx + "," + cy + ") đã tắt"; return false; }
            int other = BlockAt(m, gridId, cx, cy, ignore);
            if (other >= 0) { why = "Ô (" + cx + "," + cy + ") đã có món '" + m.blocks[other].def + "'"; return false; }
        }
        return true;
    }

    /// <summary>Tìm chỗ trống đầu tiên (từ dưới lên, trái sang phải) cho món.</summary>
    public static bool FindFreeSpot(LevelModel m, string defId, string gridId, out int fx, out int fy)
    {
        fx = fy = 0;
        var g = FindGrid(m, gridId);
        if (g == null) return false;
        string why;
        for (int y = 0; y < g.height; y++)
        for (int x = 0; x < g.width; x++)
            if (CanPlace(m, defId, gridId, x, y, -1, out why)) { fx = x; fy = y; return true; }
        return false;
    }

    public static int AddBlock(LevelModel m, string defId, string gridId, int x, int y)
    {
        m.blocks = Append(m.blocks, new BlockModel { def = defId, grid = gridId, x = x, y = y });
        return m.blocks.Length - 1;
    }

    // ------------------------------------------------------------------ Công thức

    public static CombineRuleModel NewRule(string a, string b)
    {
        return new CombineRuleModel { inputs = new[] { a, b }, outputs = new string[0], isBidirectional = false };
    }

    public static CombineRuleModel CloneRule(CombineRuleModel r)
    {
        return new CombineRuleModel { inputs = (string[])Strs(r.inputs).Clone(), outputs = (string[])Strs(r.outputs).Clone(), isBidirectional = r.isBidirectional };
    }

    /// <summary>Công thức dạng chữ như bảng levels_info.md / merge_book: "A → B = C" hoặc "A ↔ B = C + D".</summary>
    public static string FormulaText(CombineRuleModel r)
    {
        string arrow = r.isBidirectional ? " ↔ " : " → ";
        string left = string.Join(arrow, Strs(r.inputs).Select(NameOf).ToArray());
        string right = Strs(r.outputs).Length == 0 ? "(không ra món)" : string.Join(" + ", Strs(r.outputs).Select(NameOf).ToArray());
        return left + " = " + right;
    }
}
