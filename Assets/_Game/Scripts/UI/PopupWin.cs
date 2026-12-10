using DG.Tweening;
using TMPro;
using UnityEngine.UI;

/// <summary>
/// Màn thắng (GDD 1, 2.4): ảnh chụp bức tranh, caption + hashtag, 1–3 sao. Thưởng và tiến trình đã được
/// LevelManager.Win() lưu trước khi mở popup — popup chỉ hiển thị. Next -> level kế; Home -> về Home.
/// Khung ảnh hiện ảnh hoàn thành có sẵn của level (LevelArtSO.winPhoto).
/// </summary>
public class PopupWin : UICanvas
{
    public TMP_Text levelText;
    public TMP_Text titleText;
    public TMP_Text captionText;
    public TMP_Text hashtagText;
    public TMP_Text rewardText;
    public StarRow starRow;
    public RawImage photo;
    public Button btnNext;
    public Button btnHome;

    public override void Awake()
    {
        base.Awake();
        btnNext.onClick.AddListener(OnNext);
        btnHome.onClick.AddListener(OnHome);
    }

    /// <summary>Gọi ngay sau OpenUI (Open chạy trước OnInitt nên mọi thứ hiển thị refresh ở đây).</summary>
    public void OnInitt(int levelIndex, LevelInfo info, int stars, int coin)
    {
        levelText.text = "Level " + (levelIndex + 1);
        titleText.text = info.title;
        captionText.text = info.winCaption;
        hashtagText.text = info.winHashtags;
        rewardText.text = coin > 0 ? "+" + coin + " coins" : "";
        starRow.Set(stars, true);

        // Ảnh bức tranh hoàn thành của level (art "8_anh_thang_that"); chụp bảng thật (CaptureScreenshotAsync) để sau.
        var art = LevelManager.Ins.GetLevelArt(levelIndex);
        var shot = art != null ? art.winPhoto : null;
        photo.texture = shot != null ? shot.texture : null;
        photo.uvRect = shot != null ? UvOf(shot) : new UnityEngine.Rect(0, 0, 1, 1);
        photo.color = shot != null ? UnityEngine.Color.white : new UnityEngine.Color(1, 1, 1, 0);

        btnNext.transform.DOKill();
        btnNext.transform.localScale = UnityEngine.Vector3.one;
        btnNext.transform.DOScale(1.06f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetDelay(1f);
    }

    static UnityEngine.Rect UvOf(UnityEngine.Sprite s)
    {
        var r = s.textureRect;
        float w = s.texture.width, h = s.texture.height;
        return new UnityEngine.Rect(r.x / w, r.y / h, r.width / w, r.height / h);
    }

    void OnNext()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        CloseDirectly();
        LevelManager.Ins.LoadNextLevel();
    }

    void OnHome()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        CloseDirectly();
        LevelManager.Ins.GoHome();
    }

    public override void CloseDirectly()
    {
        btnNext.transform.DOKill();
        base.CloseDirectly();
    }
}
