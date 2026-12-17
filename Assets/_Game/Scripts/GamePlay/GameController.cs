using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Ván chơi trong scene GamePlay (không DontDestroyOnLoad).
///
///   StartLevel : dọn level cũ -> load ADDITIVE scene Level_### (nền, vali, khay, PuzzleBoardView) -> board.Load(JSON + LevelArt)
///                -> chạy đồng hồ. Chơi lại cùng level thì dùng lại scene đang mở; đổi level thì unload scene cũ.
///   Update     : đếm giờ (dừng khi có popup / đang animation); hết giờ -> LevelManager.Lose("out_of_time").
///   Input      : GameInput (EventSystem, nằm dưới nút HUD) -> đây -> board. Board tự lọc khi bận / bị khoá.
///   Thắng      : board báo khay trống -> chờ animation -> WinSequence (ẩn HUD, trang trí, khung ngắm, chụp, chớp)
///                -> LevelManager.Win(sao theo đồng hồ, ảnh chụp).
/// Level chưa có dữ liệu JSON: bàn trống, đồng hồ đứng, báo "coming soon" (cheat WIN/LOSE vẫn dùng được).
/// </summary>
public class GameController : Singleton<GameController>
{
    [Tooltip("Parent cho object spawn theo level (con của World trong scene GamePlay) — block pool nằm ở đây")]
    public Transform levelRoot;

    /// <summary>Bàn chơi của scene level đang mở (null khi chưa có).</summary>
    public PuzzleBoardView Board { get; private set; }
    string loadedScene;

    [Tooltip("Chờ sau khi đặt món cuối rồi mới chạy màn thắng (s)")]
    public float winDelay = 0.3f;

    [Tooltip("Màn thắng: trang trí, khung ngắm, chụp ảnh (null = mở popup Win ngay như cũ)")]
    public WinSequence winSequence;

    /// <summary>Đang chạy animation kết thúc: chặn input, dừng đồng hồ.</summary>
    public bool IsBusy { get; private set; }
    public bool HasBoard { get; private set; }
    public int WrongCombineCount { get; private set; }

    public LevelClock Clock { get; } = new LevelClock();
    public LevelInfo Info { get; private set; }

    /// <summary>Dữ liệu level đang chơi (có lời giải mẫu cho Hint / Complete Level).</summary>
    LevelModel model;

    /// <summary>Đang tự chơi nốt level (Complete Level): chặn input người chơi.</summary>
    public bool AutoPlaying { get; private set; }

    [Tooltip("Complete Level: nghỉ giữa hai nước tự chơi (s)")]
    public float autoMoveDelay = 0.15f;

    /// <param name="fileIndex">Index file (level_001 -> 0), xem LevelManager.FileIndex.</param>
    public static string LevelSceneName(int fileIndex) => $"Level_{fileIndex + 1:000}";

    void Bind(PuzzleBoardView b)
    {
        if (b == null || Board == b) return;
        Board = b;
        b.pollPointer = false;
        b.SpawnBlock = () => PoolManager.Ins.SpawnUnder<BlockView>(PoolType.Block, levelRoot, Vector3.zero,
            Quaternion.identity, Vector3.one);
        // Lúc thoát Play giữa màn, pool hoặc món có thể đã bị huỷ trước OnDisable -> bỏ qua thay vì ném NullReference.
        b.DespawnBlock = v => { if (v != null && PoolManager.Ins != null) PoolManager.Ins.Despawn(PoolType.Block, v.gameObject); };
        b.InputLocked = () => !CanInput;
        b.OnWin += HandleWin;
        b.OnWrongCombine += () => { WrongCombineCount++; SoundManager.Play(SFXType.WrongMerge); };
        b.OnWrongDrop += () => SoundManager.Play(SFXType.WrongMerge);
        b.OnReturned += () => SoundManager.Play(SFXType.Return);
        b.OnMerged += () => SoundManager.Play(SFXType.Merge);
        b.OnPicked += () => SoundManager.Play(SFXType.Pick);
        b.OnPlaced += () => SoundManager.Play(SFXType.Place);
    }

    public void StartLevel(int levelIndex, LevelInfo info, TextAsset levelJson)
    {
        DOTween.Kill(this);
        IsBusy = false;
        AutoPlaying = false;
        ClockPaused = false;
        model = null;
        Info = info;
        WrongCombineCount = 0;

        var cfg = LevelManager.Ins.config;
        // Thời gian riêng của level (LevelItemConfigSO.timeToWin > 0), không có thì số chung.
        var levelArt = LevelManager.Ins.GetLevelArt(levelIndex);
        var levelCfg = levelArt != null ? levelArt.itemConfig : null;
        float time = levelCfg != null && levelCfg.timeToWin > 0f ? levelCfg.timeToWin : cfg != null ? cfg.timeToWin : 180f;
        Clock.Reset(time, cfg != null ? cfg.starMilestones : null);

        StopAllCoroutines();
        if (winSequence != null) winSequence.Cleanup();
        if (Board != null) Board.Clear();
        HasBoard = false;
        if (levelJson == null)
        {
            Debug.LogWarning($"[{GameInfo.Name}] Level {levelIndex + 1} ({info.stageId}) chưa có dữ liệu JSON.");
            StartCoroutine(UnloadLevelScene());
            ComingSoon(levelIndex);
            return;
        }
        StartCoroutine(LoadLevelRoutine(levelIndex, levelJson));
    }

    IEnumerator LoadLevelRoutine(int levelIndex, TextAsset levelJson)
    {
        IsBusy = true;
        // Scene level đặt tên theo số file (Level_###), không theo vị trí chơi.
        string sceneName = LevelSceneName(LevelManager.Ins.FileIndex(levelIndex));
        if (loadedScene != sceneName)
        {
            yield return UnloadLevelScene();
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError($"[{GameInfo.Name}] Thiếu scene {sceneName} trong Build Settings — chạy {GameInfo.MenuRoot}/Build Game.");
                IsBusy = false;
                ComingSoon(levelIndex);
                yield break;
            }
            loadedScene = sceneName;
            yield return SceneManager.LoadSceneAsync(sceneName, LoadSceneMode.Additive);
        }
        if (Board == null) Bind(FindBoard(SceneManager.GetSceneByName(sceneName)));

        if (Board == null)
        {
            Debug.LogError($"[{GameInfo.Name}] Scene {sceneName} không có PuzzleBoardView.");
            IsBusy = false;
            yield break;
        }
        model = JsonUtility.FromJson<LevelModel>(levelJson.text);
        Board.Load(model, LevelManager.Ins.GetLevelArt(levelIndex));
        var fit = Camera.main != null ? Camera.main.GetComponent<CameraFit>() : null;
        if (fit != null) { fit.Focus(Board.ContentBounds(), Board.Art != null ? Board.Art.gameplayLift : 0f); Board.CoverView(Camera.main); }
        HasBoard = true;
        IsBusy = false;
    }

    IEnumerator UnloadLevelScene()
    {
        if (loadedScene == null) yield break;
        var fit = Camera.main != null ? Camera.main.GetComponent<CameraFit>() : null;
        if (fit != null) fit.ClearFocus();
        if (Board != null) Board.Clear();
        Board = null;
        var scene = SceneManager.GetSceneByName(loadedScene);
        loadedScene = null;
        if (scene.isLoaded) yield return SceneManager.UnloadSceneAsync(scene);
    }

    static PuzzleBoardView FindBoard(Scene scene)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            var b = root.GetComponentInChildren<PuzzleBoardView>(true);
            if (b != null) return b;
        }
        return null;
    }

    static void ComingSoon(int levelIndex) =>
        PopupNotice.Show("Coming soon", $"Level {levelIndex + 1} puzzle\nis not built yet.");

    void Update()
    {
        if (!IsClockRunning) return;
        if (Clock.Tick(Time.deltaTime)) LevelManager.Ins.Lose("out_of_time");
    }

    /// <summary>Dừng đồng hồ (hướng dẫn Level 1: HUD ẩn, không tính giờ). Tự bỏ khi vào level mới.</summary>
    public bool ClockPaused { get; set; }

    /// <summary>Đồng hồ chạy khi đang chơi có bàn, không popup, không animation (GDD 2.4: đang ghép thì hoãn thua).</summary>
    bool IsClockRunning => HasBoard && !IsBusy && !ClockPaused && !Board.IsBusy
                           && LevelManager.Ins != null && LevelManager.Ins.IsPlaying
                           && !GameCoreBindings.IsInputLocked;

    bool CanInput => !IsBusy && !AutoPlaying
                     && LevelManager.Ins != null && LevelManager.Ins.IsPlaying
                     && !GameCoreBindings.IsInputLocked;

    #region Input từ GameInput (toạ độ world)

    public void OnPointerDown(Vector2 worldPos) { if (HasBoard) Board.PointerDown(worldPos); }
    public void OnDrag(Vector2 worldPos) { if (HasBoard) Board.PointerDrag(worldPos); }
    public void OnPointerUp(Vector2 worldPos) { if (HasBoard) Board.PointerUp(worldPos); }

    #endregion

    void HandleWin()
    {
        if (LevelManager.Ins == null || !LevelManager.Ins.IsPlaying || IsBusy) return;
        IsBusy = true;
        StartCoroutine(WinRoutine(Clock.Stars));
    }

    IEnumerator WinRoutine(int stars)
    {
        while (Board != null && Board.IsBusy) yield return null;   // món cuối nảy xong
        yield return new WaitForSeconds(winDelay);

        Texture2D photo = null;
        if (winSequence != null && Board != null)
        {
            int index = LevelManager.Ins.PlayingIndex;
            var popup = UIManager.Ins.GetUI<PopupWin>();
            yield return winSequence.Play(Board, Board.Art, popup.PhotoAspect, Info.stageId);
            photo = winSequence.Photo;
            if (LevelManager.Ins.PlayingIndex != index) yield break;
        }
        IsBusy = false;
        LevelManager.Ins.Win(stars, photo);
    }

    #region Hint + Complete Level

    /// <summary>Đang chơi được (có bàn, không animation, không tự chơi): mới cho Hint / Complete Level.</summary>
    public bool CanUseHelper => HasBoard && model != null && !IsBusy && !AutoPlaying && !Board.IsBusy
                                && LevelManager.Ins != null && LevelManager.Ins.IsPlaying;

    /// <summary>Kế hoạch thắng từ trạng thái hiện tại (null nếu không tìm được).</summary>
    public System.Collections.Generic.List<PuzzleSolver.Move> FindPlan() =>
        CanUseHelper ? PuzzleSolver.Plan(Board.Rules, model.solution) : null;

    /// <summary>Có gợi ý cho trạng thái hiện tại không (kiểm trước khi bắt xem quảng cáo).</summary>
    public bool HasHint()
    {
        var plan = FindPlan();
        return plan != null && plan.Count > 0;
    }

    /// <summary>Hiện gợi ý nước tiếp theo. false nếu không tìm được.</summary>
    public bool ShowHint()
    {
        var plan = FindPlan();
        if (plan == null || plan.Count == 0) return false;
        Board.ShowHint(plan[0]);
        return true;
    }

    /// <summary>
    /// Tự chơi nốt level với animation rồi thắng như thường (sao theo đồng hồ).
    /// Bế tắc (ghép nhầm thành món không dùng được) thì đặt lại bàn về đầu level rồi chơi theo lời giải mẫu.
    /// </summary>
    public bool CompleteLevel()
    {
        if (!CanUseHelper) return false;
        var plan = FindPlan();
        if (plan == null)
        {
            Board.Load(model, Board.Art);
            plan = PuzzleSolver.FollowSolution(Board.Rules, model.solution);
            if (plan == null) return false;
        }
        StartCoroutine(AutoPlayRoutine(plan));
        return true;
    }

    IEnumerator AutoPlayRoutine(System.Collections.Generic.List<PuzzleSolver.Move> plan)
    {
        AutoPlaying = true;
        Board.HideHint();
        foreach (var m in plan)
        {
            while (Board != null && Board.IsBusy) yield return null;
            if (Board == null || IsBusy) break;   // đã thắng / rời level
            yield return new WaitForSeconds(autoMoveDelay);
            if (!Board.PlayMove(m))
            {
                Debug.LogWarning($"[{GameInfo.Name}] Complete Level: nước '{m}' không làm được, dừng.");
                break;
            }
        }
        while (Board != null && Board.IsBusy) yield return null;
        AutoPlaying = false;
    }

    #endregion

    /// <summary>Cheat trên HUD: thắng với số sao theo đồng hồ hiện tại (có bàn thì chạy cả màn thắng).</summary>
    public void CheatWin()
    {
        if (LevelManager.Ins == null || !LevelManager.Ins.IsPlaying) return;
        if (HasBoard && !IsBusy)
        {
            IsBusy = true;
            StartCoroutine(WinRoutine(Clock.Stars));
        }
        else if (!HasBoard) LevelManager.Ins.Win(Clock.Stars);
    }

    void OnDisable()
    {
        DOTween.Kill(this);
        if (winSequence != null) winSequence.Cleanup();
        if (Board != null) Board.Clear();   // trả block về pool trước khi scene bị huỷ
    }
}
