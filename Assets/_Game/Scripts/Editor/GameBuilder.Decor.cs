using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Nạp decor ending (4b_trang_tri_gan_hop/decor_layout.json) vào LevelArt.winDecorFixed mà không chạy Build Game:
/// sửa json xong (tay, Art, hay Ending Decor Editor) thì chạy lệnh này là game dùng ngay.
/// </summary>
public static partial class GameBuilder
{
    [MenuItem(GameInfo.MenuRoot + "/Import Decor JSON -> LevelArt", priority = 31)]
    static void ImportDecorJsonMenu()
    {
        int n = ImportAllDecorJson();
        EditorUtility.DisplayDialog(GameInfo.Name, $"Đã nạp decor_layout.json vào {n} LevelArt.", "OK");
    }

    [MenuItem("Assets/" + GameInfo.Name + "/Import Decor JSON", priority = 2000)]
    static void ImportDecorJsonSelected()
    {
        int n = 0;
        foreach (var o in Selection.GetFiltered<LevelArtSO>(SelectionMode.Assets)) if (ImportDecorJson(o)) n++;
        Debug.Log($"[{GameInfo.Name}] Nạp decor_layout.json vào {n} LevelArt đã chọn.");
    }

    [MenuItem("Assets/" + GameInfo.Name + "/Import Decor JSON", true)]
    static bool ImportDecorJsonSelectedValid() => Selection.GetFiltered<LevelArtSO>(SelectionMode.Assets).Length > 0;

    /// <summary>Nạp json cho mọi LevelArt. Trả về số LevelArt đã nạp.</summary>
    public static int ImportAllDecorJson()
    {
        int n = 0;
        foreach (var guid in AssetDatabase.FindAssets("t:LevelArtSO", new[] { LevelArtDir }))
        {
            var art = AssetDatabase.LoadAssetAtPath<LevelArtSO>(AssetDatabase.GUIDToAssetPath(guid));
            if (art != null && ImportDecorJson(art)) n++;
        }
        AssetDatabase.SaveAssets();
        Debug.Log($"[{GameInfo.Name}] Nạp decor_layout.json vào {n} LevelArt.");
        return n;
    }

    const string LevelItemDir = ConfigDir + "/LevelItems";

    /// <summary>
    /// Cấu hình đồ của level (ScriptableObjects/LevelItems/level_###.asset): tạo nếu chưa có, thêm món mới (scale 1, offset 0),
    /// cập nhật ảnh xem trước. Số đã chỉnh (scale / offset) giữ nguyên; món không còn trong level vẫn giữ (để đổi công thức không mất).
    /// </summary>
    static LevelItemConfigSO SyncItemConfig(int number, LevelArtSO.BlockArt[] blocks)
    {
        Directory.CreateDirectory(LevelItemDir);
        string path = $"{LevelItemDir}/level_{number:000}.asset";
        var cfg = AssetDatabase.LoadAssetAtPath<LevelItemConfigSO>(path);
        if (cfg == null)
        {
            cfg = ScriptableObject.CreateInstance<LevelItemConfigSO>();
            AssetDatabase.CreateAsset(cfg, path);
        }
        var list = new System.Collections.Generic.List<LevelItemConfigSO.Item>(cfg.items ?? new LevelItemConfigSO.Item[0]);
        foreach (var b in blocks)
        {
            var it = cfg.Get(b.defId);
            if (it == null) list.Add(it = new LevelItemConfigSO.Item { defId = b.defId });
            it.sprite = b.sprite;
            if (it.scale <= 0f) it.scale = 1f;
        }
        cfg.items = list.ToArray();
        EditorUtility.SetDirty(cfg);
        return cfg;
    }

    /// <summary>Nạp json của một LevelArt (tìm thư mục art theo tên file level_### + stageId, như Build). false = level không có json.</summary>
    public static bool ImportDecorJson(LevelArtSO art)
    {
        var m = Regex.Match(Path.GetFileNameWithoutExtension(AssetDatabase.GetAssetPath(art)), @"level_(\d+)$");
        if (!m.Success) return false;
        string dir = FindLevelArtDir(int.Parse(m.Groups[1].Value), art.stageId);
        if (dir == null || !File.Exists($"{dir}/{FixedDecorDir}/decor_layout.json")) return false;
        Undo.RecordObject(art, "Import decor json");
        art.winDecorFixed = LoadFixedDecor(dir);
        EditorUtility.SetDirty(art);
        AssetDatabase.SaveAssetIfDirty(art);
        return true;
    }
}
