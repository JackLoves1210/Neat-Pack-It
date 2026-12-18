using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;

/// <summary>
/// Ghi LevelModel ra JSON đúng khuôn các file level đang có (git diff chỉ hiện phần thật sự đổi).
/// Không dùng JsonUtility.ToJson vì nó ghi cả field mặc định và thụt 4 dấu cách.
/// Repo có 2 kiểu file: "mở rộng" (kiểu json.dumps indent=2, 164 file) và "gọn" (mỗi món/công thức một dòng, 7 file).
/// Kiểu được nhận ra từ nội dung file gốc và giữ nguyên khi ghi lại.
/// </summary>
public static class LevelWriter
{
    public struct Style
    {
        public bool Compact;          // mỗi phần tử của grids/defs/blocks/rules nằm trên một dòng
        public bool DefsUsableTimes;  // file gốc ghi "usableTimes": 0 cho mọi def
        public bool FinalNewline;     // file gốc có xuống dòng cuối
    }

    public static Style Default => new Style { Compact = false, DefsUsableTimes = true, FinalNewline = true };

    public static Style Detect(string text)
    {
        var s = new Style();
        s.Compact = Regex.IsMatch(text, @"^    \{ """, RegexOptions.Multiline);
        int di = text.IndexOf("\"defs\"", StringComparison.Ordinal);
        int bi = di < 0 ? -1 : text.IndexOf("\"blocks\"", di, StringComparison.Ordinal);
        s.DefsUsableTimes = di >= 0 && bi > di && text.IndexOf("\"usableTimes\"", di, bi - di, StringComparison.Ordinal) >= 0;
        s.FinalNewline = text.EndsWith("\n", StringComparison.Ordinal);
        return s;
    }

    public static string Write(LevelModel m, Style style)
    {
        var root = Build(m, style);
        var sb = new StringBuilder();
        Render(root, 0, style.Compact, sb);
        if (style.FinalNewline) sb.Append('\n');
        return sb.ToString();
    }

    // ------------------------------------------------------------------ Dựng cây theo thứ tự key của file gốc

    sealed class JObj : List<KeyValuePair<string, object>>
    {
        public void Put(string key, object value) { Add(new KeyValuePair<string, object>(key, value)); }
    }

    sealed class JArr : List<object> { }

    static JArr Strings(string[] a)
    {
        var r = new JArr();
        if (a != null) foreach (var s in a) r.Add(s ?? "");
        return r;
    }

    static JObj Build(LevelModel m, Style st)
    {
        var root = new JObj();
        root.Put("stageId", m.stageId ?? "");

        var grids = new JArr();
        foreach (var g in m.grids ?? new GridModel[0])
        {
            var o = new JObj();
            o.Put("id", g.id ?? "");
            o.Put("width", g.width);
            o.Put("height", g.height);
            o.Put("inactive", Strings(g.inactive));
            if (!string.IsNullOrEmpty(g.tag)) o.Put("tag", g.tag);
            grids.Add(o);
        }
        root.Put("grids", grids);

        var defs = new JArr();
        foreach (var d in m.defs ?? new BlockDefModel[0])
        {
            var o = new JObj();
            o.Put("id", d.id ?? "");
            o.Put("width", d.width);
            o.Put("height", d.height);
            o.Put("cells", Strings(d.cells));
            if (st.DefsUsableTimes || d.usableTimes != 0) o.Put("usableTimes", d.usableTimes);
            if (!string.IsNullOrEmpty(d.tag)) o.Put("tag", d.tag);
            if (d.trash) o.Put("trash", true);
            if (d.locked) o.Put("locked", true);
            defs.Add(o);
        }
        root.Put("defs", defs);

        var blocks = new JArr();
        foreach (var b in m.blocks ?? new BlockModel[0])
        {
            var o = new JObj();
            o.Put("def", b.def ?? "");
            o.Put("grid", b.grid ?? "");
            o.Put("x", b.x);
            o.Put("y", b.y);
            if (b.usableTimes != 0) o.Put("usableTimes", b.usableTimes);
            if (b.locked) o.Put("locked", true);
            blocks.Add(o);
        }
        root.Put("blocks", blocks);

        var rules = new JArr();
        foreach (var r in m.rules ?? new CombineRuleModel[0])
        {
            var o = new JObj();
            o.Put("inputs", Strings(r.inputs));
            o.Put("outputs", Strings(r.outputs));
            o.Put("isBidirectional", r.isBidirectional);
            rules.Add(o);
        }
        root.Put("rules", rules);

        root.Put("solution", Strings(m.solution));
        return root;
    }

    // ------------------------------------------------------------------ Vẽ chữ

    static void Indent(StringBuilder sb, int level) { sb.Append(' ', level * 2); }

    static void Render(object v, int depth, bool compact, StringBuilder sb)
    {
        if (v is JArr a)
        {
            if (a.Count == 0) { sb.Append("[]"); return; }
            sb.Append("[\n");
            for (int i = 0; i < a.Count; i++)
            {
                Indent(sb, depth + 1);
                Render(a[i], depth + 1, compact, sb);
                if (i < a.Count - 1) sb.Append(',');
                sb.Append('\n');
            }
            Indent(sb, depth);
            sb.Append(']');
        }
        else if (v is JObj o)
        {
            // depth 2 = phần tử của grids/defs/blocks/rules
            if (compact && depth == 2) { Inline(o, sb); return; }
            sb.Append("{\n");
            for (int i = 0; i < o.Count; i++)
            {
                Indent(sb, depth + 1);
                sb.Append(Q(o[i].Key)).Append(": ");
                Render(o[i].Value, depth + 1, compact, sb);
                if (i < o.Count - 1) sb.Append(',');
                sb.Append('\n');
            }
            Indent(sb, depth);
            sb.Append('}');
        }
        else Scalar(v, sb);
    }

    static void Inline(object v, StringBuilder sb)
    {
        if (v is JArr a)
        {
            sb.Append('[');
            for (int i = 0; i < a.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                Inline(a[i], sb);
            }
            sb.Append(']');
        }
        else if (v is JObj o)
        {
            sb.Append("{ ");
            for (int i = 0; i < o.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(Q(o[i].Key)).Append(": ");
                Inline(o[i].Value, sb);
            }
            sb.Append(" }");
        }
        else Scalar(v, sb);
    }

    static void Scalar(object v, StringBuilder sb)
    {
        if (v is string s) sb.Append(Q(s));
        else if (v is int i) sb.Append(i.ToString(CultureInfo.InvariantCulture));
        else if (v is bool b) sb.Append(b ? "true" : "false");
        else sb.Append("null");
    }

    public static string Q(string s)
    {
        var sb = new StringBuilder(s.Length + 2);
        sb.Append('"');
        foreach (char c in s)
        {
            switch (c)
            {
                case '"': sb.Append("\\\""); break;
                case '\\': sb.Append("\\\\"); break;
                case '\n': sb.Append("\\n"); break;
                case '\r': sb.Append("\\r"); break;
                case '\t': sb.Append("\\t"); break;
                default:
                    if (c < 0x20) sb.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
                    else sb.Append(c);
                    break;
            }
        }
        sb.Append('"');
        return sb.ToString();
    }
}
