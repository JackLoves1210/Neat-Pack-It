using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Popup thông tin level (GDD 1: Home -> Level info popup -> Gameplay): thẻ sổ dán có nhãn "Level N", tên level,
/// ảnh polaroid của level (đã thắng thì là ảnh người chơi tự chụp), mô tả, 3 sao tốt nhất và nút Play.
/// Level đang khoá: cùng popup, thay 3 sao bằng ổ khoá, mô tả thành lời nhắc, nút thành "Unlock" (xem quảng cáo để mở sớm).
/// </summary>
public class PopupLevelInfo : UICanvas
{
    public TMP_Text levelText;
    public TMP_Text titleText;
    public TMP_Text descText;
    public StarRow starRow;
    public Button btnPlay;
    public Button btnClose;
    [Tooltip("Ảnh level trong khung polaroid")]
    public Image thumb;
    [Tooltip("Ảnh khi level chưa có thumbnail riêng")]
    public Sprite defaultThumb;

    [Header("Level đang khoá")]
    public GameObject lockIcon;
    [Tooltip("Icon video trên nút khi nút là Unlock")]
    public GameObject adIcon;
    public TMP_Text playLabel;
    public string playText = "Play";
    public string unlockText = "Unlock";
    public string lockedDesc = "Unlock by completing all previous levels";

    int levelIndex;
    bool locked;
    System.Action onUnlocked;

    public override void Awake()
    {
        base.Awake();
        btnPlay.onClick.AddListener(OnPlay);
        btnClose.onClick.AddListener(CloseDirectly);
    }

    /// <param name="unlocked">Gọi khi level đang khoá vừa được mở sớm (thẻ ở Home vẽ lại).</param>
    public void OnInitt(int index, System.Action unlocked = null)
    {
        levelIndex = index;
        onUnlocked = unlocked;
        isClickedBtn = false;
        locked = !EarlyUnlock.IsOpen(index);
        var lm = LevelManager.Ins;
        var info = lm.GetInfo(index);
        levelText.text = "Level " + (index + 1);
        titleText.text = info.title;
        descText.text = locked ? lockedDesc : info.description;
        if (lockIcon != null) lockIcon.SetActive(locked);
        if (adIcon != null) adIcon.SetActive(locked);
        if (playLabel != null) playLabel.text = locked ? unlockText : playText;

        // Level đã mở luôn hiện 3 ô sao (chưa thắng thì cả 3 ô trống); level khoá hiện ổ khoá thay cho sao.
        int stars = lm.GetStars(index);
        starRow.gameObject.SetActive(!locked);
        starRow.Set(stars);

        if (thumb != null)
        {
            Sprite s = lm.GetThumbnail(index);
            if (s == null) s = defaultThumb;
            if (stars > 0)
            {
                float aspect = s != null ? s.rect.width / s.rect.height : 0f;
                Sprite photo = WinPhotoStore.GetSprite(lm.StageIdAt(index), aspect);
                if (photo != null) s = photo;
            }
            thumb.sprite = s;
        }
    }

    void OnPlay()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        if (locked)
        {
            AdService.ShowRewarded("unlock_level", ok =>
            {
                isClickedBtn = false;
                if (!ok) return;
                EarlyUnlock.Add(levelIndex);
                onUnlocked?.Invoke();
                OnInitt(levelIndex);   // ở lại popup, giờ là trạng thái đã mở với nút Play
            });
            return;
        }
        CloseDirectly();
        LevelManager.Ins.PlayLevel(levelIndex);
    }
}
