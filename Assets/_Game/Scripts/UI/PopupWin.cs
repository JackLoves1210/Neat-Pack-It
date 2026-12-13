using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Màn thắng (GDD 1, 2.4; Design/ref/win_sequence): thẻ to kiểu bài đăng — ruy băng "Completed!", tên level, ảnh chụp,
/// 3 sao, sao thích + bình luận + Share — rồi nút Next (thưởng được cộng nhưng không hiện). Thưởng và tiến trình đã được LevelManager.Win() lưu trước khi mở
/// popup — popup chỉ hiển thị. Next -> level kế. Các trường chữ cũ (level, tên, caption, hashtag, Home) là tuỳ chọn.
/// Khung ảnh hiện ảnh WinSequence vừa chụp; không có thì dùng ảnh hoàn thành vẽ sẵn của level (LevelArtSO.winPhoto).
/// Nút Next hiện sau thẻ một nhịp; lấp lánh nhấp nháy quanh thẻ.
/// </summary>
public class PopupWin : UICanvas
{
    public TMP_Text levelText;
    public TMP_Text titleText;
    public TMP_Text captionText;
    public TMP_Text hashtagText;
    public TMP_Text rewardText;
    public TMP_Text starRewardText;
    public StarRow starRow;
    public RawImage photo;
    [Tooltip("Cha của lấp lánh (thẻ ảnh). Ô ảnh nằm trong Mask nên không đặt lấp lánh vào cha của photo.")]
    public RectTransform sparkleHost;
    public Button btnNext;
    public Button btnHome;

    [Header("Thẻ ảnh")]
    public Button btnLike;
    public Image likeIcon;
    public Sprite likeOff;
    public Sprite likeOn;
    public Button btnShare;

    [Header("Lấp lánh quanh thẻ")]
    public Sprite sparkleSprite;
    public int sparkleCount = 7;

    readonly List<Image> sparkles = new List<Image>();

    /// <summary>Tỉ lệ rộng/cao của khung ảnh (WinSequence chụp theo tỉ lệ này).</summary>
    public float PhotoAspect
    {
        get
        {
            if (photo == null) return 1f;
            var r = photo.rectTransform.rect;
            return r.height > 0f ? r.width / r.height : 1f;
        }
    }

    public override void Awake()
    {
        base.Awake();
        // GameController gọi GetUI (lấy PhotoAspect) lúc bắt đầu màn thắng: prefab sinh ra đang bật sẽ hiện popup
        // trống đè lên đồ trang trí. Ẩn tới khi OpenUI -> Open() bật lại.
        gameObject.SetActive(false);
        btnNext.onClick.AddListener(OnNext);
        if (btnHome != null) btnHome.onClick.AddListener(OnHome);
        if (btnLike != null) btnLike.onClick.AddListener(OnLike);
        if (btnShare != null) btnShare.onClick.AddListener(OnShare);
    }

    /// <summary>Gọi ngay sau OpenUI (Open chạy trước OnInitt nên mọi thứ hiển thị refresh ở đây).</summary>
    public void OnInitt(int levelIndex, LevelInfo info, int stars, int coin, Texture2D shot = null)
    {
        if (levelText != null) levelText.text = "Level " + (levelIndex + 1);
        if (titleText != null) titleText.text = info.title;
        if (captionText != null) captionText.text = info.winCaption;
        if (hashtagText != null) hashtagText.text = info.winHashtags;
        if (rewardText != null) rewardText.text = "+" + coin;
        if (starRewardText != null) starRewardText.text = "+" + stars;
        if (starRow != null) starRow.Set(stars, true);
        SetLiked(false);

        var ws = GameController.Ins != null ? GameController.Ins.winSequence : null;
        var live = ws != null ? ws.LiveTexture : null;
        if (live != null)
        {
            // Màn game realtime đúng vùng chụp (camera phụ của WinSequence).
            photo.texture = live;
            photo.uvRect = new Rect(0, 0, 1, 1);
            photo.color = Color.white;
        }
        else if (shot != null)
        {
            photo.texture = shot;
            photo.uvRect = new Rect(0, 0, 1, 1);
            photo.color = Color.white;
        }
        else
        {
            // Ảnh bức tranh hoàn thành vẽ sẵn (art "8_anh_thang_that") khi không chụp được.
            var art = LevelManager.Ins.GetLevelArt(levelIndex);
            var still = art != null ? art.winPhoto : null;
            photo.texture = still != null ? still.texture : null;
            photo.uvRect = still != null ? UvOf(still) : new Rect(0, 0, 1, 1);
            photo.color = still != null ? Color.white : new Color(1, 1, 1, 0);
        }

        // Nút hiện sau thẻ, rồi nảy nhẹ.
        var next = btnNext.transform;
        next.DOKill();
        next.localScale = Vector3.zero;
        next.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetDelay(0.45f);
        next.DOScale(1.06f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetDelay(1.4f);
        if (btnHome != null)
        {
            btnHome.transform.DOKill();
            btnHome.transform.localScale = Vector3.zero;
            btnHome.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetDelay(0.55f);
        }

        StartSparkles();
    }

    static Rect UvOf(Sprite s)
    {
        var r = s.textureRect;
        float w = s.texture.width, h = s.texture.height;
        return new Rect(r.x / w, r.y / h, r.width / w, r.height / h);
    }

    #region Lấp lánh

    void StartSparkles()
    {
        StopSparkles();
        if (sparkleSprite == null || photo == null) return;
        var host = sparkleHost != null ? sparkleHost : (RectTransform)photo.transform.parent;   // thẻ ảnh
        while (sparkles.Count < sparkleCount)
        {
            var go = new GameObject("sparkle", typeof(RectTransform));
            go.transform.SetParent(host, false);
            var img = go.AddComponent<Image>();
            img.sprite = sparkleSprite;
            img.raycastTarget = false;
            sparkles.Add(img);
        }

        Vector2 half = host.rect.size * 0.5f;
        for (int i = 0; i < sparkles.Count; i++)
        {
            var img = sparkles[i];
            var rt = img.rectTransform;
            // Rải quanh mép khung, lệch ra ngoài một chút.
            float a = (i + Random.value * 0.6f) / sparkles.Count * Mathf.PI * 2f;
            Vector2 dir = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float scale = Mathf.Min(half.x / Mathf.Max(0.01f, Mathf.Abs(dir.x)), half.y / Mathf.Max(0.01f, Mathf.Abs(dir.y)));
            rt.anchoredPosition = dir * (scale + Random.Range(10f, 60f));
            float size = Random.Range(36f, 70f);
            rt.sizeDelta = new Vector2(size, size);
            rt.localScale = Vector3.zero;
            img.color = Color.white;
            float delay = 0.6f + Random.Range(0f, 1.6f);
            rt.DOScale(1f, 0.45f).SetEase(Ease.OutSine).SetLoops(-1, LoopType.Yoyo).SetDelay(delay);
            rt.DOLocalRotate(new Vector3(0f, 0f, 90f), 1.8f, RotateMode.LocalAxisAdd).SetLoops(-1).SetEase(Ease.Linear);
        }
    }

    void StopSparkles()
    {
        foreach (var img in sparkles)
        {
            if (img == null) continue;
            img.rectTransform.DOKill();
            img.rectTransform.localScale = Vector3.zero;
        }
    }

    #endregion

    #region Thẻ ảnh

    bool liked;

    void SetLiked(bool on)
    {
        liked = on;
        if (likeIcon != null) likeIcon.sprite = on ? likeOn : likeOff;
    }

    void OnLike()
    {
        SetLiked(!liked);
        if (likeIcon == null) return;
        var t = likeIcon.transform;
        t.DOKill();
        t.localScale = Vector3.one;
        t.DOPunchScale(Vector3.one * 0.3f, 0.3f, 6, 0.6f);
    }

    void OnShare()
    {
        PopupNotice.Show("Share", "Sharing your photo is coming soon!");
    }

    #endregion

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
        if (btnHome != null) btnHome.transform.DOKill();
        if (likeIcon != null) likeIcon.transform.DOKill();
        StopSparkles();
        base.CloseDirectly();
    }
}
