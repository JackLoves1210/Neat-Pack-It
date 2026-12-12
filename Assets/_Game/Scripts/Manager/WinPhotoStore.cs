using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// Kho ảnh người chơi chụp lúc thắng: mỗi stage một file persistentDataPath/StageWins/&lt;stageId&gt;.png (thắng lại thì ghi đè).
/// WinSequence lưu vào; thẻ level ở Home (và Sticker Book sau này) đọc ra dưới dạng Sprite, có cache trong phiên chơi.
/// </summary>
public static class WinPhotoStore
{
    const string Folder = "StageWins";

    class Entry { public Texture2D tex; public Sprite sprite; public float aspect; }
    static readonly Dictionary<string, Entry> cache = new Dictionary<string, Entry>();

    // Domain reload đang tắt: static sống qua các lần Play, texture cũ đã bị Unity huỷ nên phải bỏ cache.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => cache.Clear();

    static string PathOf(string stageId) => Path.Combine(Application.persistentDataPath, Folder, stageId + ".png");

    /// <summary>Lưu ảnh thắng của stage. Lỗi ghi file thì bỏ qua (chỉ cảnh báo).</summary>
    public static void Save(Texture2D tex, string stageId)
    {
        if (tex == null || string.IsNullOrEmpty(stageId)) return;
        try
        {
            string path = PathOf(stageId);
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Forget(stageId);   // lần đọc sau nạp ảnh mới
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[{GameInfo.Name}] Không lưu được ảnh thắng: {e.Message}");
        }
    }

    /// <summary>
    /// Ảnh thắng đã lưu của stage, cắt giữa theo tỉ lệ rộng/cao mong muốn (aspect &lt;= 0: giữ nguyên). Chưa có ảnh thì null.
    /// </summary>
    public static Sprite GetSprite(string stageId, float aspect)
    {
        if (string.IsNullOrEmpty(stageId)) return null;
        if (cache.TryGetValue(stageId, out var e))
        {
            if (e.tex == null) return null;                                   // đã biết là chưa có ảnh
            if (e.sprite != null && Mathf.Approximately(e.aspect, aspect)) return e.sprite;
        }
        else
        {
            e = new Entry { tex = Load(stageId) };
            cache[stageId] = e;
            if (e.tex == null) return null;
        }

        if (e.sprite != null) UnityEngine.Object.Destroy(e.sprite);
        float w = e.tex.width, h = e.tex.height;
        var rect = new Rect(0, 0, w, h);
        if (aspect > 0f)
        {
            if (w / h > aspect) { float cw = h * aspect; rect = new Rect((w - cw) * 0.5f, 0, cw, h); }
            else { float ch = w / aspect; rect = new Rect(0, (h - ch) * 0.5f, w, ch); }
        }
        e.sprite = Sprite.Create(e.tex, rect, new Vector2(0.5f, 0.5f), 100f);
        e.sprite.name = "WinPhoto_" + stageId;
        e.aspect = aspect;
        return e.sprite;
    }

    static Texture2D Load(string stageId)
    {
        try
        {
            string path = PathOf(stageId);
            if (!File.Exists(path)) return null;
            var tex = new Texture2D(2, 2, TextureFormat.RGB24, false) { name = "WinPhoto_" + stageId, wrapMode = TextureWrapMode.Clamp };
            if (tex.LoadImage(File.ReadAllBytes(path), true)) return tex;
            UnityEngine.Object.Destroy(tex);
        }
        catch (Exception e)
        {
            Debug.LogWarning($"[{GameInfo.Name}] Không đọc được ảnh thắng {stageId}: {e.Message}");
        }
        return null;
    }

    static void Forget(string stageId)
    {
        if (!cache.TryGetValue(stageId, out var e)) return;
        if (e.sprite != null) UnityEngine.Object.Destroy(e.sprite);
        if (e.tex != null) UnityEngine.Object.Destroy(e.tex);
        cache.Remove(stageId);
    }
}
