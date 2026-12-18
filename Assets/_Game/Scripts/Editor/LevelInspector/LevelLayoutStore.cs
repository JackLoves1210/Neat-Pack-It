using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Bố cục world do Level Inspector lưu (tab Lưới > Bố cục): vị trí từng lưới trên khung, tâm khung, cỡ ô, x của khay, lệch y của khay.
/// Mỗi level một file Assets/_Game/LevelLayouts/&lt;stageId&gt;.json (CỐ Ý nằm ngoài Assets/_Game/Levels để GameBuilder không coi là level).
/// GameBuilder.LayoutLevel đọc file này và ĐÈ lên LayoutOverrides trong code. Xoá file = quay về bố cục trong code / ước lượng.
/// Toạ độ là WORLD (đơn vị Unity, gốc giữa màn, y lên, khung thiết kế 10.8 x 19.2).
/// </summary>
[Serializable]
public class LevelLayoutData
{
    public bool hasContainer;
    public Vector2 containerCenter;
    [Tooltip("0 = giữ cỡ ô mặc định / theo LayoutOverrides")]
    public float cellSize;
    [Tooltip("x của khay (world). y do PuzzleBoardView.TightenTray tự kéo lên sát dưới khung, rồi cộng thêm trayOffsetY")]
    public bool hasTrayX;
    public float trayX;
    [Tooltip("Lệch y của khay so với vị trí TightenTray tự tính (world, + = lên, - = xuống). 0 = như cũ. File cũ không có field này thì đọc ra 0")]
    public float trayOffsetY;
    public List<LayoutGridPos> grids = new List<LayoutGridPos>();

    public bool TryGetGrid(string id, out Vector2 center)
    {
        foreach (var g in grids)
        {
            if (g.id == id) { center = g.center; return true; }
        }
        center = default;
        return false;
    }

    public void SetGrid(string id, Vector2 center)
    {
        foreach (var g in grids)
        {
            if (g.id == id) { g.center = center; return; }
        }
        grids.Add(new LayoutGridPos { id = id, center = center });
    }
}

[Serializable]
public class LayoutGridPos
{
    public string id;
    public Vector2 center;
}

public static class LevelLayoutStore
{
    public const string Dir = "Assets/_Game/LevelLayouts";

    public static string PathFor(string stageId) { return Dir + "/" + stageId + ".json"; }

    /// <summary>null nếu level chưa có bố cục lưu (hoặc file hỏng).</summary>
    public static LevelLayoutData Load(string stageId)
    {
        if (string.IsNullOrEmpty(stageId)) return null;
        string path = PathFor(stageId);
        if (!File.Exists(path)) return null;
        try
        {
            var d = JsonUtility.FromJson<LevelLayoutData>(File.ReadAllText(path));
            if (d != null && d.grids == null) d.grids = new List<LayoutGridPos>();
            return d;
        }
        catch (Exception ex)
        {
            Debug.LogWarning("[Level Inspector] Không đọc được " + path + ": " + ex.Message);
            return null;
        }
    }

    public static void Save(string stageId, LevelLayoutData data)
    {
        Directory.CreateDirectory(Dir);
        string path = PathFor(stageId);
        File.WriteAllText(path, JsonUtility.ToJson(data, true), new UTF8Encoding(false));
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);   // thư mục có thể mới tạo
    }

    /// <summary>Xoá bố cục đã lưu. Trả false nếu vốn không có.</summary>
    public static bool Delete(string stageId)
    {
        string path = PathFor(stageId);
        if (!File.Exists(path)) return false;
        AssetDatabase.DeleteAsset(path);
        return true;
    }
}
