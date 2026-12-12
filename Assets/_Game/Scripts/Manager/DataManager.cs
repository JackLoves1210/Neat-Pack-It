using System;
using UnityEngine.Events;

/// <summary>
/// Dữ liệu người chơi. Cơ chế lưu/đọc nằm ở core (SaveDataManagerBase); ở đây chỉ có key, dữ liệu mới
/// và các hàm đổi dữ liệu. Mọi thay đổi coin đi qua ChangeCoins để HUD và save luôn đúng.
/// </summary>
public class DataManager : SaveDataManagerBase<DataManager, PlayerData>
{
    /// <summary>(tổng mới) — HUD đăng ký để cập nhật số coin.</summary>
    public UnityAction<int> OnCoinChanged;

    protected override string SaveKey => GameInfo.SaveKey;

    protected override PlayerData CreateNewData() => new PlayerData
    {
        firstOpenDateTimeStr = DateTime.UtcNow.ToString("o"),
        saveVersion = PlayerData.CurrentSaveVersion,
    };

    protected override bool IsFreshData(PlayerData data) => data.isNew;
    protected override void MarkDataInitialized(PlayerData data) => data.isNew = false;

    public int Coin => playerData != null ? playerData.coinAmount : 0;

    /// <summary>Cộng/trừ coin rồi lưu ngay. Trả false nếu không đủ coin để trừ.</summary>
    public bool ChangeCoins(int amount, string place)
    {
        if (playerData == null) return false;
        if (amount < 0 && playerData.coinAmount + amount < 0) return false;
        playerData.coinAmount += amount;
        SaveData();
        OnCoinChanged?.Invoke(playerData.coinAmount);
        return true;
    }

    /// <summary>Đặt tiến trình. Gọi qua LevelManager.SetProgress để stageId luôn khớp với index.</summary>
    public void SetProgress(int index, string stageId)
    {
        if (playerData == null) return;
        playerData.currentLevelIndex = Math.Max(0, index);
        playerData.progressStageId = stageId ?? "";
        SaveData();
    }

    /// <summary>Sao tốt nhất của level theo stageId (0 = chưa thắng).</summary>
    public int GetStars(string stageId)
    {
        var entry = FindStar(stageId);
        return entry != null ? entry.stars : 0;
    }

    /// <summary>Ghi sao nếu tốt hơn kỷ lục cũ, rồi lưu (save = false: gộp nhiều lần ghi, tự gọi SaveData sau).</summary>
    public void SetStars(string stageId, int stars, bool save = true)
    {
        if (playerData == null || string.IsNullOrEmpty(stageId)) return;
        if (playerData.stageStars == null) playerData.stageStars = new System.Collections.Generic.List<StageStar>();
        var entry = FindStar(stageId);
        if (entry == null) playerData.stageStars.Add(new StageStar { stageId = stageId, stars = stars });
        else if (stars > entry.stars) entry.stars = stars;
        if (save) SaveData();
    }

    public int TotalStars()
    {
        int sum = 0;
        if (playerData != null && playerData.stageStars != null)
        {
            foreach (var s in playerData.stageStars) sum += s.stars;
        }
        return sum;
    }

    StageStar FindStar(string stageId)
    {
        if (playerData == null || playerData.stageStars == null || string.IsNullOrEmpty(stageId)) return null;
        foreach (var s in playerData.stageStars)
        {
            if (s.stageId == stageId) return s;
        }
        return null;
    }

    /// <summary>Xoá tiến trình (cheat / nút chơi lại). Giữ cài đặt âm thanh và rung.</summary>
    public void ResetAll()
    {
        var old = playerData;
        playerData = CreateNewData();
        MarkDataInitialized(playerData);
        if (old != null)
        {
            playerData.isMusicOn = old.isMusicOn;
            playerData.isSoundOn = old.isSoundOn;
            playerData.isVibrateOn = old.isVibrateOn;
        }
        SaveData();
        OnCoinChanged?.Invoke(playerData.coinAmount);
    }
}
