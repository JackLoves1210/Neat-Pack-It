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
    public Image badge;
    public TMP_Text numberText;
    public TMP_Text titleText;

    [Header("Sprite theo trạng thái")]
    public Sprite frameSprite;
    public Sprite currentFrameSprite;
    public Sprite doneBadge;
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

    int levelIndex;

    void Awake()
    {
        button.onClick.AddListener(OnClick);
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
        bool done = lm.GetStars(index) > 0;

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
        thumb.material = unlocked || (mystery && !mysteryGray) ? null : grayMaterial;
        badge.sprite = done ? doneBadge : unlocked ? playBadge : adLockBadge;
        numberText.text = (index + 1).ToString();
        titleText.text = mystery ? mysteryTitle : (uppercaseTitle ? lm.GetInfo(index).title.ToUpperInvariant() : lm.GetInfo(index).title);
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
