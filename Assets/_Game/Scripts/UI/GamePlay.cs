using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD ván chơi (màn nền, không tính là popup nên không khoá input gameplay).
/// Trên: nút tạm dừng (mở Setting kiểu in-game), Level + tên stage, thanh đồng hồ 180s có 2 mốc sao + sao hiện tại.
/// Dưới: nút Hint. Góc dưới: WIN / LOSE / RESET chỉ hiện ở Editor & Development build.
/// </summary>
public class GamePlay : UICanvas
{
    public override bool CountsAsOverlay => false;

    public TMP_Text levelText;
    public TMP_Text titleText;
    public Button btnPause;

    [Header("Đồng hồ")]
    public Image timeFill;
    public TMP_Text timeText;
    public StarRow starRow;

    [Header("Hint")]
    public Button btnHint;

    [Header("Cheat")]
    public GameObject cheatGroup;
    public Button btnCheatWin;
    public Button btnCheatLose;
    public Button btnCheatReset;

    int lastStars = -1;
    int lastSeconds = -1;

    public override void Awake()
    {
        base.Awake();
        btnPause.onClick.AddListener(() => UIManager.Ins.OpenUI<PopupSetting>().OnInitt(true));
        btnHint.onClick.AddListener(() => PopupNotice.Show("Hint", "Hints will be available\nwith the puzzle board."));
        btnCheatWin.onClick.AddListener(() => { if (GameController.Ins != null) GameController.Ins.CheatWin(); });
        btnCheatLose.onClick.AddListener(() => { if (LevelManager.Ins != null) LevelManager.Ins.Lose("out_of_time"); });
        btnCheatReset.onClick.AddListener(CheatReset);
    }

    void OnEnable()
    {
        LevelManager.LevelStarted += OnLevelStarted;
    }

    void OnDisable()
    {
        LevelManager.LevelStarted -= OnLevelStarted;
    }

    public override void Open()
    {
        // Màn thắng làm mờ HUD (HideForWin): huỷ tween đó TRƯỚC base.Open, base.Open tự fade lại từ 0.
        if (canvasGroup != null)
        {
            canvasGroup.DOKill();
            canvasGroup.blocksRaycasts = true;
        }
        base.Open();
        cheatGroup.SetActive(LevelManager.CheatEnabled);
        Refresh();
    }

    /// <summary>Màn thắng: ẩn đồng hồ, nút, cheat (mở lại ở Open của level sau).</summary>
    public void HideForWin(float duration)
    {
        if (canvasGroup == null) return;
        CancelCanvasGroupFadeTween();
        canvasGroup.DOKill();
        canvasGroup.blocksRaycasts = false;
        canvasGroup.DOFade(0f, duration).SetEase(Ease.OutSine);
    }

    void OnLevelStarted(int levelIndex) => Refresh();

    void Refresh()
    {
        if (LevelManager.Ins == null) return;
        int index = LevelManager.Ins.PlayingIndex;
        levelText.text = "Level " + (index + 1);
        titleText.text = LevelManager.Ins.GetInfo(index).title;
        lastStars = -1;
        lastSeconds = -1;
        UpdateClock();
    }

    void Update() => UpdateClock();

    void UpdateClock()
    {
        if (GameController.Ins == null) return;
        var clock = GameController.Ins.Clock;
        timeFill.fillAmount = clock.RemainingRatio;

        int seconds = Mathf.CeilToInt(clock.Remaining);
        if (seconds != lastSeconds)
        {
            lastSeconds = seconds;
            timeText.text = $"{seconds / 60}:{seconds % 60:00}";
        }

        int stars = clock.Stars;
        if (stars != lastStars)
        {
            lastStars = stars;
            starRow.Set(stars);
        }
    }

    void CheatReset()
    {
        if (!LevelManager.CheatEnabled || DataManager.Ins == null) return;
        DataManager.Ins.ResetAll();
        LevelManager.Ins.CheatJumpToLevel(0);
    }
}
