using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Thẻ polaroid một level trên trang chapter ở Home (6 thẻ / chapter):
///   đã thắng   : ảnh màu + huy hiệu tick xanh;
///   đang mở    : khung sáng vàng + ảnh màu + huy hiệu play;
///   đang khoá  : ảnh xám + ổ khoá "xem quảng cáo" (chưa có SDK quảng cáo -> báo sắp có).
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
    [Tooltip("Vật liệu NeatPack/UIGrayscale cho ảnh level đang khoá")]
    public Material grayMaterial;

    int levelIndex;

    void Awake()
    {
        button.onClick.AddListener(OnClick);
    }

    public void Setup(int index)
    {
        levelIndex = index;
        var lm = LevelManager.Ins;
        bool exists = index < lm.LevelCount;
        gameObject.SetActive(exists);
        if (!exists) return;

        bool unlocked = lm.IsUnlocked(index);
        bool done = DataManager.Ins.GetStars(index) > 0;

        frame.sprite = unlocked && !done ? currentFrameSprite : frameSprite;
        Sprite levelThumb = lm.GetThumbnail(index);
        thumb.sprite = levelThumb != null ? levelThumb : defaultThumb;
        thumb.material = unlocked ? null : grayMaterial;
        badge.sprite = done ? doneBadge : unlocked ? playBadge : adLockBadge;
        numberText.text = (index + 1).ToString();
        titleText.text = lm.GetInfo(index).title.ToUpperInvariant();
    }

    void OnClick()
    {
        if (!LevelManager.Ins.IsUnlocked(levelIndex))
        {
            PopupNotice.Show("Locked", "Watching an ad to unlock levels is coming soon!");
            return;
        }
        UIManager.Ins.OpenUI<PopupLevelInfo>().OnInitt(levelIndex);
    }
}
