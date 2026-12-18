using System;
using System.Globalization;
using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using UnityEngine;

/// <summary>
/// Sửa tên / độ khó của một level trong Design/chapters.json bằng cách vá văn bản đúng dòng của level đó.
/// Không parse rồi ghi lại, vì file có nhiều field mà tool không biết (id, missing, levelsPerChapter...).
/// </summary>
public static class ChaptersEditor
{
    [Serializable] class Probe { public ProbeChapter[] chapters; }
    [Serializable] class ProbeChapter { public int chapter; }

    public static bool TrySet(string path, string fileName, string name, float difficulty, out string error)
    {
        error = null;
        if (!File.Exists(path)) { error = "Không thấy " + path; return false; }
        string text = File.ReadAllText(path);
        var obj = new Regex(@"\{[^{}]*""file""\s*:\s*""" + Regex.Escape(fileName) + @"""[^{}]*\}");
        var m = obj.Match(text);
        if (!m.Success) { error = "Không thấy " + fileName + " trong " + path; return false; }

        string o = m.Value;
        var nameRx = new Regex(@"(""name""\s*:\s*)""(?:[^""\\]|\\.)*""");
        var diffRx = new Regex(@"(""difficulty""\s*:\s*)-?[0-9]+(?:\.[0-9]+)?");
        if (!nameRx.IsMatch(o) || !diffRx.IsMatch(o)) { error = "Dòng của " + fileName + " thiếu field name hoặc difficulty, sửa tay trong chapters.json"; return false; }
        o = nameRx.Replace(o, mm => mm.Groups[1].Value + LevelWriter.Q(name ?? ""), 1);
        o = diffRx.Replace(o, mm => mm.Groups[1].Value + difficulty.ToString("0.##", CultureInfo.InvariantCulture), 1);

        string result = text.Substring(0, m.Index) + o + text.Substring(m.Index + m.Length);
        var probe = JsonUtility.FromJson<Probe>(result);
        if (probe == null || probe.chapters == null || probe.chapters.Length == 0) { error = "Sau khi vá, chapters.json không đọc được. Không ghi."; return false; }
        File.WriteAllText(path, result, new UTF8Encoding(false));
        return true;
    }

    // ------------------------------------------------------------------ Thêm level mới vào chapters.json

    [Serializable] class InsProbe { public InsChapter[] chapters; }
    [Serializable] class InsChapter { public string id; public InsLevel[] levels; }
    [Serializable] class InsLevel { public string file; }

    /// <summary>
    /// Tính nội dung chapters.json sau khi chèn level mới (chưa ghi). Chèn ngay SAU level afterFile, hoặc TRƯỚC level beforeFile
    /// (khi level mới đứng đầu chương); cả hai null = chương đang rỗng. Dòng mới sao theo khuôn dòng bên cạnh để git diff gọn.
    /// </summary>
    public static bool PlanInsert(string path, string chapterId, string afterFile, string beforeFile,
        string stageId, string file, string name, float difficulty, out string newText, out string error)
    {
        newText = null;
        error = null;
        if (!File.Exists(path)) { error = "Không thấy " + path; return false; }
        string text = File.ReadAllText(path);
        if (Regex.IsMatch(text, @"""file""\s*:\s*""" + Regex.Escape(file) + @""""))
        { error = file + " đã có trong " + path; return false; }

        string anchor = afterFile ?? beforeFile;
        string result;
        if (anchor != null)
        {
            var m = new Regex(@"\{[^{}]*""file""\s*:\s*""" + Regex.Escape(anchor) + @"""[^{}]*\}").Match(text);
            if (!m.Success) { error = "Không thấy " + anchor + " trong " + path; return false; }
            string obj = BuildLike(m.Value, stageId, file, name, difficulty, out error);
            if (obj == null) return false;
            int ws = m.Index;
            while (ws > 0 && char.IsWhiteSpace(text[ws - 1])) ws--;
            string sep = text.Substring(ws, m.Index - ws);   // khoảng trắng/xuống dòng/thụt lề trước dòng neo
            result = afterFile != null
                ? text.Substring(0, m.Index + m.Length) + "," + sep + obj + text.Substring(m.Index + m.Length)
                : text.Substring(0, m.Index) + obj + "," + sep + text.Substring(m.Index);
        }
        else
        {
            var c = Regex.Match(text, @"""id""\s*:\s*""" + Regex.Escape(chapterId ?? "") + @"""");
            if (!c.Success) { error = "Không thấy chương \"" + chapterId + "\" trong " + path; return false; }
            var l = Regex.Match(text.Substring(c.Index), @"""levels""\s*:\s*\[\s*\]");
            if (!l.Success) { error = "Chương \"" + chapterId + "\" không rỗng mà cũng không có level neo, sửa tay chapters.json"; return false; }
            string obj = "{ \"stageId\": " + LevelWriter.Q(stageId) + ", \"file\": " + LevelWriter.Q(file) + ", \"name\": " + LevelWriter.Q(name ?? "")
                + ", \"difficulty\": " + Num(difficulty) + " }";
            int open = c.Index + l.Index + l.Value.IndexOf('[') + 1;
            int close = c.Index + l.Index + l.Length - 1;
            result = text.Substring(0, open) + " " + obj + " " + text.Substring(close);
        }

        var probe = JsonUtility.FromJson<InsProbe>(result);
        bool found = false;
        if (probe != null && probe.chapters != null)
            foreach (var ch in probe.chapters)
                if (ch.id == chapterId && ch.levels != null)
                    foreach (var lv in ch.levels) if (lv.file == file) found = true;
        if (!found) { error = "Sau khi chèn, " + file + " không nằm trong chương \"" + chapterId + "\" (chapters.json sai khuôn?). Không ghi."; return false; }
        newText = result;
        return true;
    }

    static string Num(float v) { return v.ToString("0.##", CultureInfo.InvariantCulture); }

    /// <summary>Sao dòng level mẫu rồi thay 4 field stageId, file, name, difficulty (giữ nguyên cách trình bày).</summary>
    static string BuildLike(string template, string stageId, string file, string name, float difficulty, out string error)
    {
        error = null;
        var stageRx = new Regex(@"(""stageId""\s*:\s*)""(?:[^""\\]|\\.)*""");
        var fileRx = new Regex(@"(""file""\s*:\s*)""(?:[^""\\]|\\.)*""");
        var nameRx = new Regex(@"(""name""\s*:\s*)""(?:[^""\\]|\\.)*""");
        var diffRx = new Regex(@"(""difficulty""\s*:\s*)-?[0-9]+(?:\.[0-9]+)?");
        if (!stageRx.IsMatch(template) || !fileRx.IsMatch(template) || !nameRx.IsMatch(template) || !diffRx.IsMatch(template))
        { error = "Dòng level bên cạnh thiếu field stageId/file/name/difficulty, không sao khuôn được"; return null; }
        string o = stageRx.Replace(template, mm => mm.Groups[1].Value + LevelWriter.Q(stageId), 1);
        o = fileRx.Replace(o, mm => mm.Groups[1].Value + LevelWriter.Q(file), 1);
        o = nameRx.Replace(o, mm => mm.Groups[1].Value + LevelWriter.Q(name ?? ""), 1);
        o = diffRx.Replace(o, mm => mm.Groups[1].Value + Num(difficulty), 1);
        return o;
    }
}
