using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Popup thông tin level (GDD 1: Home -> Level info popup -> Gameplay): thẻ sổ dán có nhãn "Level N", tên level,
/// ảnh polaroid của level (đã thắng thì là ảnh người chơi tự chụp), mô tả, 3 sao tốt nhất và nút Play.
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

    int levelIndex;

    public override void Awake()
    {
        base.Awake();
        btnPlay.onClick.AddListener(OnPlay);
        btnClose.onClick.AddListener(CloseDirectly);
    }

    public void OnInitt(int index)
    {
        levelIndex = index;
        var lm = LevelManager.Ins;
        var info = lm.GetInfo(index);
        levelText.text = "Level " + (index + 1);
        titleText.text = info.title;
        descText.text = info.description;

        // Luôn hiện 3 ô sao: chưa thắng thì cả 3 ô trống.
        int stars = lm.GetStars(index);
        starRow.gameObject.SetActive(true);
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
        CloseDirectly();
        LevelManager.Ins.PlayLevel(levelIndex);
    }
}
