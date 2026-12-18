using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEngine;

/// <summary>
/// Bản nháp của một level đang sửa: model trong RAM, Undo/Redo (ảnh chụp JSON), Lưu có backup.
/// UI chỉ sửa qua Edit(...), không bao giờ ghi file trực tiếp.
/// </summary>
public class LevelDraft
{
    public const int MaxUndo = 60;
    public const string BackupDir = "Library/LevelInspectorBackup";

    public LevelModel Model;
    public LevelWriter.Style Style;
    public string Path;

    string savedSnapshot;   // chữ writer sinh ra từ model lúc nạp/lưu gần nhất (để biết "chưa lưu")
    string lastDiskText;    // chữ đang nằm trên đĩa lúc nạp/lưu gần nhất (để biết file bị sửa từ ngoài)
    readonly List<string> undo = new List<string>();
    readonly List<string> redo = new List<string>();

    public bool Dirty { get { return Snapshot() != savedSnapshot; } }
    public bool CanUndo { get { return undo.Count > 0; } }
    public bool CanRedo { get { return redo.Count > 0; } }

    public static LevelDraft Load(string path)
    {
        string text = File.ReadAllText(path);
        var d = new LevelDraft { Path = path, Style = LevelWriter.Detect(text), lastDiskText = text };
        d.Model = Parse(text);
        d.savedSnapshot = d.Snapshot();
        return d;
    }

    /// <summary>File trên đĩa còn đúng như lúc nạp/lưu không (false = có ai sửa từ ngoài tool).</summary>
    public bool DiskUnchanged()
    {
        try { return File.Exists(Path) && File.ReadAllText(Path) == lastDiskText; }
        catch (Exception) { return false; }
    }

    static LevelModel Parse(string text)
    {
        var m = JsonUtility.FromJson<LevelModel>(text);
        if (m == null) throw new InvalidDataException("JSON rỗng hoặc sai");
        Normalize(m);
        return m;
    }

    /// <summary>JsonUtility có thể trả mảng null; mọi nơi sau đó giả định mảng không null.</summary>
    static void Normalize(LevelModel m)
    {
        if (m.stageId == null) m.stageId = "";
        if (m.grids == null) m.grids = new GridModel[0];
        if (m.defs == null) m.defs = new BlockDefModel[0];
        if (m.blocks == null) m.blocks = new BlockModel[0];
        if (m.rules == null) m.rules = new CombineRuleModel[0];
        if (m.solution == null) m.solution = new string[0];
        foreach (var g in m.grids) if (g.inactive == null) g.inactive = new string[0];
        foreach (var d in m.defs) if (d.cells == null) d.cells = new string[0];
        foreach (var r in m.rules)
        {
            if (r.inputs == null) r.inputs = new string[0];
            if (r.outputs == null) r.outputs = new string[0];
        }
    }

    public string Snapshot() { return LevelWriter.Write(Model, Style); }

    /// <summary>Mọi thay đổi model đi qua đây: chụp trạng thái cũ cho Undo rồi áp thay đổi.</summary>
    public void Edit(Action change)
    {
        undo.Add(Snapshot());
        if (undo.Count > MaxUndo) undo.RemoveAt(0);
        redo.Clear();
        change();
        Normalize(Model);
    }

    public bool Undo()
    {
        if (undo.Count == 0) return false;
        redo.Add(Snapshot());
        string s = undo[undo.Count - 1];
        undo.RemoveAt(undo.Count - 1);
        Model = Parse(s);
        return true;
    }

    public bool Redo()
    {
        if (redo.Count == 0) return false;
        undo.Add(Snapshot());
        string s = redo[redo.Count - 1];
        redo.RemoveAt(redo.Count - 1);
        Model = Parse(s);
        return true;
    }

    /// <summary>Nhận lại bản nháp đã cất qua lần compile (SessionState). Vẫn tính là chưa lưu nếu khác đĩa.</summary>
    public void Adopt(string snapshotText)
    {
        Model = Parse(snapshotText);
    }

    /// <summary>Bỏ mọi thay đổi chưa lưu, nạp lại từ đĩa.</summary>
    public void Revert()
    {
        string text = File.ReadAllText(Path);
        Style = LevelWriter.Detect(text);
        lastDiskText = text;
        Model = Parse(text);
        savedSnapshot = Snapshot();
        undo.Clear();
        redo.Clear();
    }

    /// <summary>Ghi ra đĩa (backup file cũ trước). Trả đường dẫn backup, null nếu file cũ chưa có.</summary>
    public string Save()
    {
        string backup = null;
        if (File.Exists(Path))
        {
            Directory.CreateDirectory(BackupDir);
            string name = System.IO.Path.GetFileNameWithoutExtension(Path);
            backup = BackupDir + "/" + name + "_" + DateTime.Now.ToString("yyyyMMdd-HHmmss") + ".json";
            File.Copy(Path, backup, true);
            Prune(name);
        }
        string text = Snapshot();
        File.WriteAllText(Path, text, new UTF8Encoding(false));
        lastDiskText = text;
        savedSnapshot = text;
        return backup;
    }

    static void Prune(string levelName)
    {
        try
        {
            var old = Directory.GetFiles(BackupDir, levelName + "_*.json").OrderBy(f => f, StringComparer.Ordinal).ToList();
            for (int i = 0; i < old.Count - 30; i++) File.Delete(old[i]);
        }
        catch (Exception) { /* dọn backup lỗi thì bỏ qua */ }
    }
}
