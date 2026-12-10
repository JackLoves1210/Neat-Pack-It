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

    public void SetCurrentLevelIndex(int index)
    {
        if (playerData == null) return;
        playerData.currentLevelIndex = Math.Max(0, index);
        SaveData();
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
