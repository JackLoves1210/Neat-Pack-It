using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Level mở khoá sớm bằng xem quảng cáo (PopupLevelInfo ở trạng thái khoá). Lưu theo stageId nên đổi thứ tự level không lệch.
/// Lưu riêng ở PlayerPrefs để không đụng cấu trúc PlayerData.
/// </summary>
public static class EarlyUnlock
{
    const string PrefKey = "NeatPack.EarlyUnlock";
    static HashSet<string> ids;

    /// <summary>BaseProject tắt Domain Reload: reset cache static mỗi lần Play.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => ids = null;

    static HashSet<string> Ids
    {
        get
        {
            if (ids != null) return ids;
            ids = new HashSet<string>();
            string raw = PlayerPrefs.GetString(PrefKey, "");
            foreach (string id in raw.Split('|'))
            {
                if (!string.IsNullOrEmpty(id)) ids.Add(id);
            }
            return ids;
        }
    }

    static string IdOf(int levelIndex) => LevelManager.Ins.GetInfo(levelIndex).stageId;

    public static bool Has(int levelIndex) => Ids.Contains(IdOf(levelIndex));

    /// <summary>Mở theo tiến trình bình thường hoặc đã mở sớm.</summary>
    public static bool IsOpen(int levelIndex) => LevelManager.Ins.IsUnlocked(levelIndex) || Has(levelIndex);

    public static void Add(int levelIndex)
    {
        if (!Ids.Add(IdOf(levelIndex))) return;
        PlayerPrefs.SetString(PrefKey, string.Join("|", Ids));
        PlayerPrefs.Save();
    }
}
