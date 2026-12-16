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
}
