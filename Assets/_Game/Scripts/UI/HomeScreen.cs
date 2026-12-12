using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Màn Home (GDD 1, 2.6): trang Sticker Book theo chapter, mỗi trang 6 thẻ level (lưới 2x3); chuyển chapter bằng prev/next.
/// Nút Play = chơi level đang mở cao nhất. Màn nền: không tính là popup.
/// </summary>
public class HomeScreen : UICanvas
{
    public override bool CountsAsOverlay => false;

    public TMP_Text totalStarsText;
    public TMP_Text chapterText;
    public TMP_Text pageText;
    public HomeLevelCard[] cards;
    public Button btnPrev;
    public Button btnNext;
    public Button btnPlay;
    public Image playImage;
    public TMP_Text playLabel;
    public Sprite playSprite;
    public Sprite playLockedSprite;
    public Button btnSetting;
    public Button btnSticker;

    int chapter;

    public override void Awake()
    {
        base.Awake();
        btnPrev.onClick.AddListener(() => ShowChapter(chapter - 1));
        btnNext.onClick.AddListener(() => ShowChapter(chapter + 1));
        btnPlay.onClick.AddListener(OnPlay);
        btnSetting.onClick.AddListener(() => UIManager.Ins.OpenUI<PopupSetting>().OnInitt(false));
        btnSticker.onClick.AddListener(() => PopupNotice.Show("Sticker Book", "Stickers are coming soon!"));
    }

    public override void Open()
    {
        base.Open();
        var lm = LevelManager.Ins;
        int progress = Mathf.Min(lm.ProgressIndex, Mathf.Max(0, lm.LevelCount - 1));
        ShowChapter(lm.ChapterOf(progress));
        totalStarsText.text = TotalStars().ToString();

        bool end = lm.IsEndOfContent;
        playImage.sprite = end ? playLockedSprite : playSprite;
        playLabel.text = end ? "Coming soon" : "Level " + (lm.ProgressIndex + 1);
    }

    void ShowChapter(int index)
    {
        var lm = LevelManager.Ins;
        chapter = Mathf.Clamp(index, 0, lm.ChapterCount - 1);

        int first = chapter * lm.LevelsPerChapter;
        string theme = lm.GetInfo(first).theme;
        chapterText.text = string.IsNullOrEmpty(theme) ? $"Chapter {chapter + 1}" : $"Chapter {chapter + 1} · {theme}";
        pageText.text = $"{chapter + 1}/{lm.ChapterCount}";

        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].Setup(first + i);
        }

        btnPrev.gameObject.SetActive(chapter > 0);
        // Chỉ cho lật tới chapter đã mở ít nhất 1 level.
        btnNext.gameObject.SetActive(chapter < lm.ChapterCount - 1 && lm.IsUnlocked((chapter + 1) * lm.LevelsPerChapter));
    }

    /// <summary>Tổng sao (tim) đã đạt — hiện ở ô tiền tệ tim góc trên (ui_heart_currency).</summary>
    static int TotalStars()
    {
        var list = DataManager.Ins.playerData.levelStars;
        int sum = 0;
        if (list != null) foreach (int s in list) sum += s;
        return sum;
    }

    void OnPlay()
    {
        if (isClickedBtn) return;
        if (LevelManager.Ins.IsEndOfContent)
        {
            LevelManager.Ins.PlayProgressOrNotify();
            return;
        }
        UIManager.Ins.OpenUI<PopupLevelInfo>().OnInitt(LevelManager.Ins.ProgressIndex);
    }
}
