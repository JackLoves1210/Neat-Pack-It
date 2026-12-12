using System;
using UnityEngine;

/// <summary>
/// Luồng level + màn: Home -> LevelInfo -> GamePlay -> Win / Lose -> level tiếp / chơi lại / về Home.
/// Nằm trong prefab MANAGER (DontDestroyOnLoad). Không chứa luật chơi: luật ở Core/Rules, ván chơi ở GameController.
///
/// Hai chỉ số khác nhau:
///   ProgressIndex  : level cao nhất đã mở (lưu trong PlayerData.currentLevelIndex).
///   PlayingIndex   : level đang chơi (có thể là level cũ chơi lại từ Home).
///
/// Hợp đồng với GameController:
///   LevelManager.PlayLevel(i) -> (đổi scene nếu cần) -> GameController.StartLevel(i, info, json)
///   GameController gọi LevelManager.Win(stars) / Lose(reason) SAU KHI animation kết thúc.
/// </summary>
public class LevelManager : Singleton<LevelManager>
{
    public GameConfigSO config;

    /// <summary>(levelIndex) — bắn sau khi level đã dựng xong.</summary>
    public static event Action<int> LevelStarted;
    /// <summary>(levelIndex, isWin)</summary>
    public static event Action<int, bool> LevelEnded;

    public bool IsPlaying { get; private set; }
    public int PlayingIndex { get; private set; }

    /// <summary>BaseProject tắt Domain Reload: mọi static phải reset ở đây.</summary>
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics()
    {
        LevelStarted = null;
        LevelEnded = null;
    }

    #region Dữ liệu level

    public int ProgressIndex => DataManager.Ins != null && DataManager.Ins.playerData != null
        ? DataManager.Ins.playerData.currentLevelIndex
        : 0;

    /// <summary>Số level có nội dung: theo danh sách LevelInfo; chưa có thì theo số file JSON.</summary>
    public int LevelCount
    {
        get
        {
            if (config == null) return 0;
            if (config.levelInfos != null && config.levelInfos.Length > 0) return config.levelInfos.Length;
            return config.levels != null ? config.levels.Length : 0;
        }
    }

    public int LevelsPerChapter => config != null ? Mathf.Max(1, config.levelsPerChapter) : 6;
    public int ChapterCount => Mathf.Max(1, (LevelCount + LevelsPerChapter - 1) / LevelsPerChapter);
    public int ChapterOf(int levelIndex) => levelIndex / LevelsPerChapter;

    /// <summary>Hết nội dung (GDD 2.6 ContentEndFeature): đã thắng level cuối.</summary>
    public bool IsEndOfContent => LevelCount > 0 && ProgressIndex >= LevelCount;

    public bool IsUnlocked(int levelIndex) => levelIndex >= 0 && levelIndex <= ProgressIndex && levelIndex < Mathf.Max(LevelCount, 1);

    public LevelInfo GetInfo(int levelIndex)
    {
        if (config != null && config.levelInfos != null && levelIndex >= 0 && levelIndex < config.levelInfos.Length)
            return config.levelInfos[levelIndex];
        return new LevelInfo { stageId = "level-" + (levelIndex + 1), title = "Level " + (levelIndex + 1), theme = "" };
    }

    /// <summary>Ảnh thẻ level ở Home; null nếu level chưa có ảnh riêng.</summary>
    public Sprite GetThumbnail(int levelIndex)
    {
        if (config == null || config.levelThumbs == null || levelIndex < 0 || levelIndex >= config.levelThumbs.Length) return null;
        return config.levelThumbs[levelIndex];
    }

    public LevelArtSO GetLevelArt(int levelIndex)
    {
        if (config == null || config.levelArts == null || levelIndex < 0 || levelIndex >= config.levelArts.Length) return null;
        return config.levelArts[levelIndex];
    }

    public TextAsset GetLevelJson(int levelIndex)
    {
        if (config == null || config.levels == null || levelIndex < 0 || levelIndex >= config.levels.Length) return null;
        return config.levels[levelIndex];
    }

    #endregion

    #region Luồng màn

    /// <summary>Vào chơi một level (từ Home, Next, Retry). Đang ở GamePlay thì nạp luôn, không đổi scene.</summary>
    public void PlayLevel(int levelIndex)
    {
        if (LevelCount > 0) levelIndex = Mathf.Clamp(levelIndex, 0, LevelCount - 1);
        PlayingIndex = Mathf.Max(0, levelIndex);

        if (GameSceneLoader.Ins.currentSceneType == SceneType.GamePlay && GameController.Ins != null)
        {
            UIManager.Ins.CloseAll();
            UIManager.Ins.OpenUI<GamePlay>();
            StartPlaying();
            return;
        }

        GameSceneLoader.Ins.ChangeScene(SceneType.GamePlay, () =>
        {
            UIManager.Ins.OpenUI<GamePlay>();
            StartPlaying();
        });
    }

    public void GoHome()
    {
        IsPlaying = false;
        GameSceneLoader.Ins.ChangeScene(SceneType.Home, () => UIManager.Ins.OpenUI<HomeScreen>());
    }

    /// <summary>Nút Play ở Home / Next ở popup Win: level đang mở cao nhất (hoặc báo hết nội dung).</summary>
    public void PlayProgressOrNotify()
    {
        if (IsEndOfContent)
        {
            PopupNotice.Show("Coming soon", "End of contents...\nNew levels are coming soon!");
            return;
        }
        PlayLevel(ProgressIndex);
    }

    void StartPlaying()
    {
        if (GameController.Ins == null)
        {
            Debug.LogError($"[{GameInfo.Name}] Không có GameController trong scene GamePlay.");
            return;
        }
        IsPlaying = true;
        GameController.Ins.StartLevel(PlayingIndex, GetInfo(PlayingIndex), GetLevelJson(PlayingIndex));
        LevelStarted?.Invoke(PlayingIndex);
    }

    /// <param name="photo">Ảnh chụp bàn lúc thắng (WinSequence); null thì popup dùng ảnh thắng vẽ sẵn.</param>
    public void Win(int stars, Texture2D photo = null)
    {
        if (!IsPlaying) return;
        IsPlaying = false;

        int index = PlayingIndex;
        stars = Mathf.Clamp(stars, 1, LevelClock.MaxStars);
        int coin = config != null ? config.winCoin : 0;

        // Lưu ngay: tắt app ở màn Win vẫn không mất thưởng / tiến trình.
        DataManager.Ins.SetStars(index, stars);
        if (index >= ProgressIndex) DataManager.Ins.SetCurrentLevelIndex(index + 1);
        if (coin > 0) DataManager.Ins.ChangeCoins(coin, "win_level");

        SoundManager.Play(SFXType.Win);
        LevelEnded?.Invoke(index, true);
        UIManager.Ins.OpenUI<PopupWin>().OnInitt(index, GetInfo(index), stars, coin, photo);
    }

    public void Lose(string reason = null)
    {
        if (!IsPlaying) return;
        IsPlaying = false;

        int index = PlayingIndex;
        SoundManager.Play(SFXType.Lose);
        LevelEnded?.Invoke(index, false);
        UIManager.Ins.OpenUI<PopupLose>().OnInitt(index, reason);
    }

    /// <summary>Sau Win: level kế của level vừa chơi (chơi lại level cũ thì đi tiếp từ đó).</summary>
    public void LoadNextLevel()
    {
        int next = PlayingIndex + 1;
        if (LevelCount > 0 && next >= LevelCount)
        {
            GoHome();
            return;
        }
        PlayLevel(next);
    }

    public void RetryLevel() => PlayLevel(PlayingIndex);

    #endregion

    #region Cheat (chỉ Editor / Development build)

    public static bool CheatEnabled => Application.isEditor || Debug.isDebugBuild;

    public void CheatJumpToLevel(int levelIndex)
    {
        if (!CheatEnabled) return;
        DataManager.Ins.SetCurrentLevelIndex(levelIndex);
        PlayLevel(levelIndex);
    }

    #endregion
}
