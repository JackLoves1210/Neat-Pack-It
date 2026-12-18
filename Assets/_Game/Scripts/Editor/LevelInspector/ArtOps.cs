using System;
using System.IO;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Thao tác file ảnh và asset cấu hình của level: đọc cỡ PNG, backup, thay ảnh, cài ảnh món mới, đổi tên, scale/offset.
/// Backup dùng cùng quy ước Tools/art/install.py: _art_backup/Ingame_&lt;ngày&gt;/&lt;đường dẫn tương đối&gt;, chỉ sao lưu MỘT lần.
/// </summary>
public static class ArtOps
{
    public static string ProjectRoot
    {
        get { return Directory.GetParent(Application.dataPath).FullName.Replace('\\', '/'); }
    }

    public static string AbsPath(string assetPath) { return ProjectRoot + "/" + assetPath; }

    /// <summary>Đọc rộng x cao từ header PNG (không cần tạo texture). false nếu không phải PNG.</summary>
    public static bool TryReadPngSize(string file, out int w, out int h)
    {
        w = h = 0;
        try
        {
            using (var fs = File.OpenRead(file))
            {
                var b = new byte[24];
                int got = 0;
                while (got < 24)
                {
                    int n = fs.Read(b, got, 24 - got);
                    if (n <= 0) return false;
                    got += n;
                }
                byte[] sig = { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A };
                for (int i = 0; i < 8; i++) if (b[i] != sig[i]) return false;
                w = (b[16] << 24) | (b[17] << 16) | (b[18] << 8) | b[19];
                h = (b[20] << 24) | (b[21] << 16) | (b[22] << 8) | b[23];
                return w > 0 && h > 0;
            }
        }
        catch (Exception) { return false; }
    }

    /// <summary>Sao lưu bản gốc nếu chưa có bản nào trong _art_backup/Ingame_*. Trả đường dẫn backup mới (null nếu đã có hoặc không áp dụng).</summary>
    public static string BackupOnce(string assetPath)
    {
        string prefix = LevelDetails.IngameArtDir + "/";
        if (!assetPath.StartsWith(prefix, StringComparison.Ordinal)) return null;
        string rel = assetPath.Substring(prefix.Length);
        string root = ProjectRoot + "/_art_backup";
        if (Directory.Exists(root))
            foreach (var dir in Directory.GetDirectories(root, "Ingame_*"))
                if (File.Exists(dir + "/" + rel)) return null;
        string dst = root + "/Ingame_" + DateTime.Now.ToString("yyyy-MM-dd") + "/" + rel;
        Directory.CreateDirectory(Path.GetDirectoryName(dst));
        File.Copy(AbsPath(assetPath), dst, false);
        return dst;
    }

    /// <summary>Ghi đè PNG có sẵn bằng ảnh mới. File .meta (GUID, import settings) giữ nguyên.</summary>
    public static bool Replace(string assetPath, string srcFile, out string error)
    {
        error = null;
        string abs = AbsPath(assetPath);
        int w, h;
        if (!File.Exists(abs)) { error = "Không thấy " + assetPath; return false; }
        if (!TryReadPngSize(srcFile, out w, out h)) { error = "Không phải file PNG hợp lệ: " + Path.GetFileName(srcFile); return false; }
        try
        {
            BackupOnce(assetPath);
            File.Copy(srcFile, abs, true);
        }
        catch (Exception e) { error = e.Message; return false; }
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate);
        return true;
    }

    /// <summary>Cài ảnh cho món chưa có ảnh: chép vào &lt;artDir&gt;/&lt;folder&gt;/&lt;defId&gt;.png. Import Sprite do ArtImportPostprocessor lo.</summary>
    public static bool InstallNew(string artDir, string folder, string defId, string srcFile, out string error)
    {
        error = null;
        int w, h;
        if (string.IsNullOrEmpty(artDir)) { error = "Level này chưa có thư mục art (L###_<stageId>)"; return false; }
        if (!TryReadPngSize(srcFile, out w, out h)) { error = "Không phải file PNG hợp lệ: " + Path.GetFileName(srcFile); return false; }
        string assetPath = artDir + "/" + folder + "/" + defId + ".png";
        string abs = AbsPath(assetPath);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(abs));
            File.Copy(srcFile, abs, true);
        }
        catch (Exception e) { error = e.Message; return false; }
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
        if (AssetDatabase.LoadAssetAtPath<Sprite>(assetPath) == null) AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        return true;
    }

    /// <summary>Đổi tên file ảnh sang &lt;newId&gt;.png cùng thư mục (giữ GUID và .meta). Trả lỗi hoặc null.</summary>
    public static string RenameSprite(string assetPath, string newId)
    {
        string dir = Path.GetDirectoryName(assetPath).Replace('\\', '/');
        string err = AssetDatabase.MoveAsset(assetPath, dir + "/" + newId + ".png");
        return string.IsNullOrEmpty(err) ? null : err;
    }

    // ------------------------------------------------------------------ LevelItemConfigSO

    public static void RenameConfigItem(LevelItemConfigSO cfg, string oldId, string newId)
    {
        if (cfg == null) return;
        var it = cfg.Get(oldId);
        if (it == null) return;
        Undo.RecordObject(cfg, "Rename item");
        it.defId = newId;
        EditorUtility.SetDirty(cfg);
        AssetDatabase.SaveAssets();
    }

    /// <summary>Ghi thẳng vào asset (không qua bản nháp JSON).</summary>
    public static void SetTweak(LevelItemConfigSO cfg, LevelItemConfigSO.Item it, float scale, float scaleY, Vector2 offset)
    {
        Undo.RecordObject(cfg, "Edit item art");
        it.scale = scale; it.scaleY = scaleY; it.offset = offset;
        EditorUtility.SetDirty(cfg);
        AssetDatabase.SaveAssets();
    }

    public static void SetTime(LevelItemConfigSO cfg, float seconds)
    {
        Undo.RecordObject(cfg, "Edit level time");
        cfg.timeToWin = Mathf.Max(0f, seconds);
        EditorUtility.SetDirty(cfg);
        AssetDatabase.SaveAssets();
    }
}
