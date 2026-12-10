using System;
using UnityEngine;

/// <summary>
/// Vòng level: nạp level hiện tại -> GameController chơi -> Win / Lose -> popup -> level tiếp / chơi lại.
/// Nằm trong prefab MANAGER (DontDestroyOnLoad). Không chứa luật chơi: luật ở Core/Rules, ván chơi ở GameController.
///
/// Hợp đồng với GameController:
///   LevelManager.LoadCurrentLevel()  -> GameController.StartLevel(index, levelJson)
///   GameController gọi LevelManager.Win() / Lose(reason) SAU KHI animation kết thúc.
/// </summary>
public class LevelManager : Singleton<LevelManager>
{
    public GameConfigSO config;

    /// <summary>(levelIndex) — bắn sau khi level đã dựng xong.</summary>
    public static event Action<int> LevelStarted;
    /// <summary>(levelIndex, isWin)</summary>
    public static event Action<int, bool> LevelEnded;

    public bool IsPlaying { get; private set; }

    /// <summary>
    /// BaseProject tắt Domain Reload khi vào Play (Enter Play Mode Options) nên static giữ giá trị của lần Play
    /// trước — mọi static event/field phải reset ở đây, nếu không handler của object đã huỷ vẫn bị gọi.
    /// </summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        LevelStarted = null;
        LevelEnded = null;
    }

    /// <summary>Index đang chơi (tăng mãi, dùng để hiển thị). Tính từ 0.</summary>
    public int CurrentLevelIndex => DataManager.Ins != null && DataManager.Ins.playerData != null
        ? DataManager.Ins.playerData.currentLevelIndex
        : 0;

    public int LevelNumber => CurrentLevelIndex + 1;
    public int LevelCount => config != null && config.levels != null ? config.levels.Length : 0;

    /// <summary>Đổi index hiển thị sang index dữ liệu: hết level thì loop từ config.loopFromLevelIndex.</summary>
    public int ToDataIndex(int levelIndex)
    {
        int count = LevelCount;
        if (count == 0) return 0;
        if (levelIndex < count) return levelIndex;
        int loopStart = Mathf.Clamp(config.loopFromLevelIndex, 0, count - 1);
        return (levelIndex - loopStart) % (count - loopStart) + loopStart;
    }

    public TextAsset GetLevelJson(int levelIndex)
    {
        if (LevelCount == 0) return null;
        return config.levels[ToDataIndex(levelIndex)];
    }

    public void LoadCurrentLevel()
    {
        if (GameController.Ins == null)
        {
            Debug.LogError($"[{GameInfo.Name}] Không có GameController trong scene GamePlay.");
            return;
        }

        int index = CurrentLevelIndex;
        IsPlaying = true;
        GameController.Ins.StartLevel(index, GetLevelJson(index));
        LevelStarted?.Invoke(index);
    }

    public void Win()
    {
        if (!IsPlaying) return;
        IsPlaying = false;

        int index = CurrentLevelIndex;
        int coin = config != null ? config.winCoin : 0;
        // Lưu ngay: tắt app ở màn Win vẫn không mất thưởng / tiến trình.
        DataManager.Ins.SetCurrentLevelIndex(index + 1);
        if (coin > 0) DataManager.Ins.ChangeCoins(coin, "win_level");

        SoundManager.Play(SFXType.Win);
        LevelEnded?.Invoke(index, true);
        UIManager.Ins.OpenUI<PopupWin>().OnInitt(index, coin);
    }

    public void Lose(string reason = null)
    {
        if (!IsPlaying) return;
        IsPlaying = false;

        int index = CurrentLevelIndex;
        SoundManager.Play(SFXType.Lose);
        LevelEnded?.Invoke(index, false);
        UIManager.Ins.OpenUI<PopupLose>().OnInitt(index, reason);
    }

    /// <summary>Sau Win: level index đã +1 nên chỉ cần nạp level hiện tại.</summary>
    public void LoadNextLevel() => LoadCurrentLevel();

    public void RetryLevel() => LoadCurrentLevel();

    #region Cheat (chỉ Editor / Development build)

    public void CheatJumpToLevel(int levelIndex)
    {
        if (!CheatEnabled) return;
        DataManager.Ins.SetCurrentLevelIndex(levelIndex);
        UIManager.Ins.CloseAll();
        UIManager.Ins.OpenUI<GamePlay>();
        LoadCurrentLevel();
    }

    public static bool CheatEnabled => Application.isEditor || Debug.isDebugBuild;

    #endregion
}
