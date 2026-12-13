using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// HUD ván chơi (màn nền, không tính là popup nên không khoá input gameplay).
/// Trên (HUD v3): nút tạm dừng (mở Setting kiểu in-game), thanh thời gian 180s có 3 sao trên mốc, đồng hồ, tên level;
/// hàng dưới: nút Skip (trái) và Hint (phải). Góc dưới: WIN / LOSE / RESET chỉ hiện ở Editor & Development build.
/// </summary>
public class GamePlay : UICanvas
{
    public override bool CountsAsOverlay => false;

    [Tooltip("Tuỳ chọn: dòng \"Level N\" (HUD v3 không có, chỉ hiện tên level)")]
    public TMP_Text levelText;
    public TMP_Text titleText;
    public Button btnPause;

    [Header("Đồng hồ")]
    [Tooltip("Dải thời gian: Filled thì đổi fillAmount; Sliced thì co bề ngang (giữ bo tròn hai đầu)")]
    public Image timeFill;
    public TMP_Text timeText;
    public StarRow starRow;

    [Header("Hint")]
    public Button btnHint;
    public Button btnSkip;


    int lastStars = -1;
    int lastSeconds = -1;
    float fillFullWidth = -1f;

    public override void Awake()
    {
        base.Awake();
        btnPause.onClick.AddListener(() => UIManager.Ins.OpenUI<PopupSetting>().OnInitt(true));
        btnHint.onClick.AddListener(() => PopupNotice.Show("Hint", "Hints will be available\nwith the puzzle board."));
        if (btnSkip != null)
            btnSkip.onClick.AddListener(() => PopupNotice.Show("Skip", "Skipping levels will be\navailable soon."));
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
        Refresh();
    }

    /// <summary>Màn thắng: ẩn đồng hồ, nút (mở lại ở Open của level sau).</summary>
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
        if (levelText != null) levelText.text = "Level " + (index + 1);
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
        SetFill(clock.RemainingRatio);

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

    void SetFill(float ratio)
    {
        if (timeFill.type != Image.Type.Sliced)
        {
            timeFill.fillAmount = ratio;
            return;
        }
        var rt = timeFill.rectTransform;
        if (fillFullWidth < 0f) fillFullWidth = rt.sizeDelta.x;
        // Sliced hẹp hơn 2 đầu bo thì Unity tự thu nhỏ hai đầu; hết giờ thì ẩn.
        float w = fillFullWidth * Mathf.Clamp01(ratio);
        timeFill.enabled = w > 0.5f;
        rt.sizeDelta = new Vector2(w, rt.sizeDelta.y);
    }
}
