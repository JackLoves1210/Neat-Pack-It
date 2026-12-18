using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Màn Home (GDD 1, 2.6): trang Sticker Book theo chapter, mỗi trang tối đa 6 thẻ level (lưới 2x3); chuyển chapter bằng prev/next.
/// Mỗi chapter là một theme và có thể chưa đủ 6 level: thẻ thừa ẩn đi, các thẻ còn lại căn lại giữa trang.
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

    /// <summary>Bộ decor của một chapter: sprite thứ i đặt vào decorSlots[i] (ô nào thiếu sprite thì ẩn).</summary>
    [System.Serializable]
    public class ChapterDecor { public Sprite[] sprites; }

    [Header("Decor quanh khung theo chapter")]
    [Tooltip("Các ô decor đặt sẵn quanh khung trang: trên-trái, trên-phải, dưới-trái, dưới-phải, nhỏ bên trái, nhỏ bên phải")]
    public Image[] decorSlots;
    [Tooltip("Phần tử thứ n = decor của chapter n+1. Chapter chưa có bộ decor thì các ô ẩn đi")]
    public ChapterDecor[] chapterDecor;

    int chapter;
    Vector2[] cardSlots;   // vị trí gốc của 6 ô (lưới 2 cột) trong prefab

    public override void Awake()
    {
        base.Awake();
        cardSlots = new Vector2[cards.Length];
        for (int i = 0; i < cards.Length; i++) cardSlots[i] = ((RectTransform)cards[i].transform).anchoredPosition;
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
        if (end) playLabel.text = "Coming soon";
        else playLabel.text = $"Play Level {progress + 1}";
    }

    void ShowChapter(int index)
    {
        var lm = LevelManager.Ins;
        chapter = Mathf.Clamp(index, 0, lm.ChapterCount - 1);

        int first = lm.ChapterFirstIndex(chapter);
        int count = Mathf.Min(lm.ChapterLevelCount(chapter), cards.Length);
        string title = lm.ChapterTitle(chapter);
        chapterText.text = string.IsNullOrEmpty(title) ? $"Chapter {chapter + 1}" : $"Chapter {chapter + 1} · {title}";
        pageText.text = $"{chapter + 1}/{lm.ChapterCount}";

        for (int i = 0; i < cards.Length; i++)
        {
            cards[i].Setup(i < count ? first + i : -1);
        }
        LayoutCards(count);
        ShowDecor(chapter);

        // Hai nút luôn hiện; ở đầu/cuối danh sách thì mờ đi và không bấm được. Chapter chưa mở vẫn xem được (thẻ hiện ổ khoá).
        SetNav(btnPrev, chapter > 0);
        SetNav(btnNext, chapter < lm.ChapterCount - 1);
    }

    void ShowDecor(int chapterIndex)
    {
        if (decorSlots == null) return;
        Sprite[] set = chapterDecor != null && chapterIndex < chapterDecor.Length && chapterDecor[chapterIndex] != null
            ? chapterDecor[chapterIndex].sprites : null;
        for (int i = 0; i < decorSlots.Length; i++)
        {
            if (decorSlots[i] == null) continue;
            Sprite s = set != null && i < set.Length ? set[i] : null;
            decorSlots[i].sprite = s;
            decorSlots[i].gameObject.SetActive(s != null);
        }
    }

    static void SetNav(Button btn, bool usable)
    {
        btn.gameObject.SetActive(true);
        btn.interactable = usable;
        var g = btn.targetGraphic;
        if (g != null) { var c = g.color; c.a = usable ? 1f : 0.35f; g.color = c; }
    }

    /// <summary>
    /// Chapter chưa đủ thẻ: dồn các hàng đang dùng vào giữa vùng lưới, thẻ lẻ ở hàng cuối đứng giữa hai cột.
    /// Đủ thẻ thì về đúng vị trí trong prefab.
    /// </summary>
    void LayoutCards(int count)
    {
        const int columns = 2;
        if (cardSlots == null || cardSlots.Length < columns) return;

        int totalRows = (cardSlots.Length + columns - 1) / columns;
        int rows = (count + columns - 1) / columns;
        float gridCenterY = (cardSlots[0].y + cardSlots[(totalRows - 1) * columns].y) * 0.5f;
        float usedCenterY = rows > 0 ? (cardSlots[0].y + cardSlots[(rows - 1) * columns].y) * 0.5f : gridCenterY;
        float shiftY = gridCenterY - usedCenterY;
        float middleX = (cardSlots[0].x + cardSlots[1].x) * 0.5f;

        for (int i = 0; i < cards.Length && i < count; i++)
        {
            var pos = cardSlots[i];
            pos.y += shiftY;
            bool aloneInRow = i == count - 1 && count % columns == 1;
            if (aloneInRow) pos.x = middleX;
            ((RectTransform)cards[i].transform).anchoredPosition = pos;
        }
    }

    /// <summary>Tổng sao (tim) đã đạt — hiện ở ô tiền tệ tim góc trên (ui_heart_currency).</summary>
    static int TotalStars() => DataManager.Ins.TotalStars();

    void OnPlay()
    {
        if (isClickedBtn) return;
        if (LevelManager.Ins.IsEndOfContent)
        {
            LevelManager.Ins.PlayProgressOrNotify();
            return;
        }
        // Nút "Level N" vào chơi thẳng, không qua popup thông tin (popup chỉ mở khi bấm vào thẻ level).
        isClickedBtn = true;
        LevelManager.Ins.PlayLevel(LevelManager.Ins.ProgressIndex);
    }
}
