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
/// Mọi levelIndex ở API công khai là VỊ TRÍ CHƠI (0 = level đầu tiên người chơi gặp). Thứ tự chơi và chapter lấy từ
/// GameConfig.playOrder / chapters (builder đồng bộ từ Design/chapters.json); dữ liệu level trong GameConfig vẫn xếp
/// theo số file (level_###), đổi qua FileIndex(). Sao và tiến trình lưu theo stageId nên đổi thứ tự / chèn level mới
/// không làm hỏng save.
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

    public int ProgressIndex
    {
        get
        {
            if (DataManager.Ins == null || DataManager.Ins.playerData == null) return 0;
            EnsureSave();
            return DataManager.Ins.playerData.currentLevelIndex;
        }
    }

    /// <summary>Có thứ tự chơi + chapter từ Design/chapters.json; không có thì chơi theo số file, chia đều chapter.</summary>
    bool HasChapters => config != null && config.chapters != null && config.chapters.Length > 0
        && config.playOrder != null && config.playOrder.Length > 0;

    /// <summary>Số level chơi được: theo thứ tự chơi; chưa có thì theo danh sách LevelInfo / số file JSON.</summary>
    public int LevelCount
    {
        get
        {
            if (config == null) return 0;
            if (HasChapters) return config.playOrder.Length;
            if (config.levelInfos != null && config.levelInfos.Length > 0) return config.levelInfos.Length;
            return config.levels != null ? config.levels.Length : 0;
        }
    }

    /// <summary>Vị trí chơi -> index file (level_001 -> 0); -1 nếu ngoài danh sách.</summary>
    public int FileIndex(int levelIndex)
    {
        if (!HasChapters) return levelIndex;
        return levelIndex >= 0 && levelIndex < config.playOrder.Length ? config.playOrder[levelIndex] : -1;
    }

    public string StageIdAt(int levelIndex) => GetInfo(levelIndex).stageId;

    /// <summary>Vị trí chơi của stage; -1 nếu không có trong thứ tự chơi.</summary>
    public int IndexOfStage(string stageId)
    {
        if (string.IsNullOrEmpty(stageId)) return -1;
        for (int i = 0, n = LevelCount; i < n; i++)
        {
            if (StageIdAt(i) == stageId) return i;
        }
        return -1;
    }

    /// <summary>Sao tốt nhất của level (0 = chưa thắng).</summary>
    public int GetStars(int levelIndex) => DataManager.Ins != null ? DataManager.Ins.GetStars(StageIdAt(levelIndex)) : 0;

    #region Chapter

    /// <summary>Số thẻ tối đa trên một trang Home.</summary>
    public int LevelsPerChapter => config != null ? Mathf.Max(1, config.levelsPerChapter) : 6;

    public int ChapterCount => HasChapters
        ? config.chapters.Length
        : Mathf.Max(1, (LevelCount + LevelsPerChapter - 1) / LevelsPerChapter);

    public int ChapterOf(int levelIndex)
    {
        if (!HasChapters) return Mathf.Max(0, levelIndex) / LevelsPerChapter;
        for (int c = config.chapters.Length - 1; c >= 0; c--)
        {
            if (levelIndex >= config.chapters[c].firstIndex) return c;
        }
        return 0;
    }

    public int ChapterFirstIndex(int chapter)
    {
        if (!HasChapters) return chapter * LevelsPerChapter;
        return config.chapters[Mathf.Clamp(chapter, 0, config.chapters.Length - 1)].firstIndex;
    }

    /// <summary>Số level chapter đang có (có thể ít hơn LevelsPerChapter khi theme chưa làm đủ level).</summary>
    public int ChapterLevelCount(int chapter)
    {
        if (!HasChapters) return Mathf.Clamp(LevelCount - chapter * LevelsPerChapter, 0, LevelsPerChapter);
        return config.chapters[Mathf.Clamp(chapter, 0, config.chapters.Length - 1)].count;
    }

    public string ChapterTitle(int chapter)
    {
        if (!HasChapters) return GetInfo(ChapterFirstIndex(chapter)).theme;
        return config.chapters[Mathf.Clamp(chapter, 0, config.chapters.Length - 1)].title;
    }

    #endregion

    /// <summary>Hết nội dung (GDD 2.6 ContentEndFeature): đã thắng level cuối.</summary>
    public bool IsEndOfContent => LevelCount > 0 && ProgressIndex >= LevelCount;

    /// <summary>Đã mở: tới lượt theo tiến trình, hoặc đã từng thắng (save cũ sau khi đổi thứ tự chơi có thể thắng level nằm sau tiến trình).</summary>
    public bool IsUnlocked(int levelIndex) => levelIndex >= 0 && levelIndex < Mathf.Max(LevelCount, 1)
        && (levelIndex <= ProgressIndex || GetStars(levelIndex) > 0);

    public LevelInfo GetInfo(int levelIndex)
    {
        int file = FileIndex(levelIndex);
        if (config != null && config.levelInfos != null && file >= 0 && file < config.levelInfos.Length && config.levelInfos[file] != null)
            return config.levelInfos[file];
        int number = (file >= 0 ? file : levelIndex) + 1;
        return new LevelInfo { stageId = "level-" + number, title = "Level " + (levelIndex + 1), theme = "" };
    }

    /// <summary>Ảnh thẻ level ở Home; null nếu level chưa có ảnh riêng.</summary>
    public Sprite GetThumbnail(int levelIndex)
    {
        int file = FileIndex(levelIndex);
        if (config == null || config.levelThumbs == null || file < 0 || file >= config.levelThumbs.Length) return null;
        return config.levelThumbs[file];
    }

    public LevelArtSO GetLevelArt(int levelIndex)
    {
        int file = FileIndex(levelIndex);
        if (config == null || config.levelArts == null || file < 0 || file >= config.levelArts.Length) return null;
        return config.levelArts[file];
    }

    public TextAsset GetLevelJson(int levelIndex)
    {
        int file = FileIndex(levelIndex);
        if (config == null || config.levels == null || file < 0 || file >= config.levels.Length) return null;
        return config.levels[file];
    }

    #endregion

    #region Save theo stageId

    bool saveChecked;

    /// <summary>Đặt level đang mở cao nhất (lưu cả stageId để thứ tự chơi đổi vẫn tìm lại được).</summary>
    public void SetProgress(int levelIndex)
    {
        levelIndex = Mathf.Clamp(levelIndex, 0, Mathf.Max(0, LevelCount));
        DataManager.Ins.SetProgress(levelIndex, levelIndex < LevelCount ? StageIdAt(levelIndex) : "");
    }

    /// <summary>
    /// Chạy một lần mỗi phiên, trước lần đọc tiến trình đầu tiên:
    ///   - save cũ (saveVersion 0, sao + tiến trình theo số file): chuyển sao sang stageId, tiến trình = level đầu tiên
    ///     trong thứ tự chơi mới mà người chơi chưa mở ở thứ tự cũ;
    ///   - save mới: tính lại currentLevelIndex từ progressStageId (thứ tự chơi có thể đã đổi / chèn level mới).
    ///     Level mới chèn trước tiến trình hiện ra là đã mở, chưa có sao.
    /// </summary>
    void EnsureSave()
    {
        if (saveChecked || config == null) return;
        var dm = DataManager.Ins;
        if (dm == null || dm.playerData == null) return;
        saveChecked = true;

        var data = dm.playerData;
        int count = LevelCount;
        int progress;
        bool migrated = data.saveVersion < PlayerData.CurrentSaveVersion;

        if (migrated)
        {
            int oldProgress = data.currentLevelIndex;
            if (data.levelStars != null)
            {
                for (int file = 0; file < data.levelStars.Count; file++)
                {
                    if (data.levelStars[file] <= 0) continue;
                    if (config.levelInfos == null || file >= config.levelInfos.Length || config.levelInfos[file] == null) continue;
                    dm.SetStars(config.levelInfos[file].stageId, data.levelStars[file], false);
                }
                data.levelStars.Clear();
            }

            progress = count;
            for (int i = 0; i < count; i++)
            {
                if (FileIndex(i) >= oldProgress) { progress = i; break; }
            }
            data.saveVersion = PlayerData.CurrentSaveVersion;
        }
        else
        {
            progress = IndexOfStage(data.progressStageId);
            if (progress < 0)
            {
                // Đã hết nội dung (hoặc level đang mở bị gỡ): đứng ngay sau level đã thắng xa nhất.
                progress = 0;
                for (int i = count - 1; i >= 0; i--)
                {
                    if (GetStars(i) > 0) { progress = i + 1; break; }
                }
            }
        }

        string stageId = progress < count ? StageIdAt(progress) : "";
        if (migrated || progress != data.currentLevelIndex || stageId != data.progressStageId)
        {
            dm.SetProgress(progress, stageId);   // có lưu
        }
    }

    #endregion

    #region Luồng màn

    /// <summary>Vào chơi một level (từ Home, Next, Retry). Đang ở GamePlay thì nạp luôn, không đổi scene.</summary>
    public void PlayLevel(int levelIndex)
    {
        if (LevelCount > 0) levelIndex = Mathf.Clamp(levelIndex, 0, LevelCount - 1);
        PlayingIndex = Mathf.Max(0, levelIndex);

        bool ads = adBreakPending;
        adBreakPending = false;

        if (GameSceneLoader.Ins.currentSceneType == SceneType.GamePlay && GameController.Ins != null)
        {
            ScreenWipe.Run(done =>
            {
                UIManager.Ins.CloseAll();
                UIManager.Ins.OpenUI<GamePlay>();
                StartPlaying();
                done();
            }, ads);
            return;
        }

        ChangeSceneWipe(SceneType.GamePlay, () =>
        {
            UIManager.Ins.OpenUI<GamePlay>();
            StartPlaying();
        }, ads);
    }

    /// <summary>Đổi scene sau màn khép hình (ScreenWipe); MANAGER chưa có ScreenWipe thì dùng màn mờ dần của core.</summary>
    static void ChangeSceneWipe(SceneType scene, Action onLoaded, bool ads = false)
    {
        bool wipe = ScreenWipe.Ins != null;
        ScreenWipe.Run(done => GameSceneLoader.Ins.ChangeScene(scene, onLoaded, done, !wipe, !wipe), ads);
    }

    // Vừa thắng một level: lần PlayLevel kế tiếp chèn "Ads break" (AdService.InterstitialDue).
    bool adBreakPending;

    public void GoHome()
    {
        IsPlaying = false;
        ChangeSceneWipe(SceneType.Home, () => UIManager.Ins.OpenUI<HomeScreen>());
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
        DataManager.Ins.SetStars(StageIdAt(index), stars);
        // Chỉ level đang mở cao nhất mới đẩy tiến trình; thắng level mở sớm (xem ads) không mở hộ các level bị bỏ qua.
        if (index == ProgressIndex) SetProgress(index + 1);
        if (coin > 0) DataManager.Ins.ChangeCoins(coin, "win_level");

        adBreakPending = AdService.InterstitialDue(index);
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

    public bool CanRevive => !IsPlaying && GameController.Ins != null
        && GameController.Ins.HasBoard && GameController.Ins.Clock.IsTimeUp;

    public bool TryReviveAfterTimeout()
    {
        if (!CanRevive || !GameController.Ins.Clock.TryResumeAfterTimeout(30f)) return false;
        IsPlaying = true;
        return true;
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
        SetProgress(levelIndex);
        PlayLevel(levelIndex);
    }

    #endregion
}
