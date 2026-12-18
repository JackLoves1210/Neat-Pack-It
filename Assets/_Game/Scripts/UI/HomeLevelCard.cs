using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Thẻ polaroid một level trên trang chapter ở Home (6 thẻ / chapter):
///   đã thắng   : ảnh người chơi chụp lúc thắng (WinPhotoStore; chưa có thì ảnh vẽ sẵn) + huy hiệu tick xanh;
///   đang mở    : khung sáng vàng + ảnh màu + huy hiệu play;
///   đang khoá  : ảnh che bí ẩn + tên "? ? ?" (thiếu ảnh che thì ảnh xám) + ổ khoá; bấm -> PopupLevelInfo ở trạng thái khoá (xem quảng cáo để mở sớm).
/// Bấm thẻ đã mở -> popup LevelInfo.
/// </summary>
public class HomeLevelCard : MonoBehaviour
{
    public Button button;
    public Image frame;
    public Image thumb;
    public Sprite photoOutline;
    public Image badge;
    public TMP_Text numberText;
    public TMP_Text titleText;

    [Header("Sprite theo trạng thái")]
    public Sprite frameSprite;
    public Sprite currentFrameSprite;
    public Sprite doneBadge;
    public Sprite earnedStar;
    public Sprite emptyStar;
    public Sprite playBadge;
    public Sprite adLockBadge;
    [Tooltip("Ảnh khi level chưa có thumbnail riêng")]
    public Sprite defaultThumb;
    [Tooltip("Ảnh che cho level chưa mở (gói quà dấu hỏi). Để trống thì dùng ảnh level tô xám như cũ")]
    public Sprite mysteryThumb;
    [Tooltip("Tên hiện trên thẻ level chưa mở")]
    public string mysteryTitle = "? ? ?";
    [Tooltip("Tô xám ảnh che của level chưa mở")]
    public bool mysteryGray = true;
    [Tooltip("Vật liệu NeatPack/UIGrayscale cho ảnh level đang khoá")]
    public Material grayMaterial;
    [Tooltip("Cỡ khung level đang chơi so với khung thường (ảnh khung sáng có viền phát sáng to hơn)")]
    public Vector2 currentFrameScale = Vector2.one;
    [Tooltip("Viết hoa tên level")]
    public bool uppercaseTitle = true;

    public const float BadgeSize = 56f;
    const float StarSpacing = 39f;

    int levelIndex;
    AspectRatioFitter thumbFit;
    Image[] stars;
    Vector2 titlePosition;
    Vector2 titleSize;

    void Awake()
    {
        button.onClick.AddListener(OnClick);
        thumbFit = thumb.gameObject.AddComponent<AspectRatioFitter>();
        thumbFit.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        if (photoOutline != null)
        {
            var window = (RectTransform)thumb.transform.parent;
            var go = new GameObject("photo-outline", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(window.parent, false);
            rect.SetSiblingIndex(window.GetSiblingIndex() + 1);
            rect.anchorMin = window.anchorMin;
            rect.anchorMax = window.anchorMax;
            rect.pivot = window.pivot;
            rect.sizeDelta = window.sizeDelta;
            rect.anchoredPosition = window.anchoredPosition;
            var outline = go.GetComponent<Image>();
            outline.sprite = photoOutline;
            outline.raycastTarget = false;
        }
        titlePosition = titleText.rectTransform.anchoredPosition;
        titleSize = titleText.rectTransform.sizeDelta;
        if (earnedStar == null || emptyStar == null) return;

        stars = new Image[LevelClock.MaxStars];
        for (int i = 0; i < stars.Length; i++)
        {
            var go = new GameObject($"rating-star-{i + 1}", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)go.transform;
            rect.SetParent(transform, false);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.anchoredPosition = new Vector2((i - (stars.Length - 1) * 0.5f) * StarSpacing, -151f);
            stars[i] = go.GetComponent<Image>();
            stars[i].preserveAspect = true;
            stars[i].raycastTarget = false;
            go.SetActive(false);
        }
    }

    /// <param name="index">Vị trí chơi của level; âm = chapter không có level ở ô này -> ẩn thẻ.</param>
    public void Setup(int index)
    {
        levelIndex = index;
        var lm = LevelManager.Ins;
        bool exists = index >= 0 && index < lm.LevelCount;
        gameObject.SetActive(exists);
        if (!exists) return;

        bool unlocked = EarlyUnlock.IsOpen(index);   // mở theo tiến trình hoặc đã mở sớm bằng quảng cáo
        int rating = lm.GetStars(index);
        bool done = rating > 0;

        bool current = unlocked && !done;
        frame.sprite = current ? currentFrameSprite : frameSprite;
        frame.rectTransform.localScale = current ? new Vector3(currentFrameScale.x, currentFrameScale.y, 1f) : Vector3.one;
        Sprite levelThumb = lm.GetThumbnail(index);
        if (levelThumb == null) levelThumb = defaultThumb;
        // Level đã thắng: hiện ảnh người chơi tự chụp (cắt giữa theo tỉ lệ ảnh thẻ); chưa có ảnh thì dùng ảnh vẽ sẵn.
        if (done)
        {
            float aspect = levelThumb != null ? levelThumb.rect.width / levelThumb.rect.height : 0f;
            Sprite photo = WinPhotoStore.GetSprite(lm.StageIdAt(index), aspect);
            if (photo != null) levelThumb = photo;
        }
        // Level chưa mở: giấu ảnh và tên thật sau ảnh che bí ẩn (không có ảnh che thì tô xám ảnh level như cũ).
        bool mystery = !unlocked && mysteryThumb != null;
        thumb.sprite = mystery ? mysteryThumb : levelThumb;
        if (thumb.sprite != null)
            thumbFit.aspectRatio = thumb.sprite.rect.width / Mathf.Max(1f, thumb.sprite.rect.height);
        ShowRating(rating);
        thumb.material = unlocked || (mystery && !mysteryGray) ? null : grayMaterial;
        badge.sprite = done ? doneBadge : unlocked ? playBadge : adLockBadge;
        badge.preserveAspect = true;
        badge.SetNativeSize();
        badge.rectTransform.localScale = Vector3.one;
        numberText.text = (index + 1).ToString();
        titleText.text = mystery ? mysteryTitle : (uppercaseTitle ? lm.GetInfo(index).title.ToUpperInvariant() : lm.GetInfo(index).title);
    }

    void ShowRating(int rating)
    {
        if (stars == null) return;
        bool show = rating > 0;
        var title = titleText.rectTransform;
        title.anchoredPosition = titlePosition + Vector2.up * (show ? 13f : 0f);
        title.sizeDelta = new Vector2(titleSize.x, show ? 63f : titleSize.y);
        for (int i = 0; i < stars.Length; i++)
        {
            var star = stars[i];
            star.gameObject.SetActive(show);
            star.sprite = i < rating ? earnedStar : emptyStar;
            star.SetNativeSize();
            star.rectTransform.localScale = Vector3.one;
            star.color = i < rating ? new Color32(255, 207, 150, 255) : new Color32(255, 246, 232, 165);
        }
    }

    void OnClick()
    {
        if (!EarlyUnlock.IsOpen(levelIndex))
        {
            UIManager.Ins.OpenUI<PopupLevelInfo>().OnInitt(levelIndex, () => Setup(levelIndex));
            return;
        }
        UIManager.Ins.OpenUI<PopupLevelInfo>().OnInitt(levelIndex);
    }
}
