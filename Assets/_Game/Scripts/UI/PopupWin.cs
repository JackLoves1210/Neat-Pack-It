using System.Collections.Generic;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Màn thắng (GDD 1, 2.4; Design/ref/win_sequence): ảnh chụp bức tranh, caption + hashtag, 1–3 tim. Thưởng và tiến trình
/// đã được LevelManager.Win() lưu trước khi mở popup — popup chỉ hiển thị. Next -> level kế; Home -> về Home.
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
    public StarRow starRow;
    public RawImage photo;
    public Button btnNext;
    public Button btnHome;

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
        btnNext.onClick.AddListener(OnNext);
        btnHome.onClick.AddListener(OnHome);
    }

    /// <summary>Gọi ngay sau OpenUI (Open chạy trước OnInitt nên mọi thứ hiển thị refresh ở đây).</summary>
    public void OnInitt(int levelIndex, LevelInfo info, int stars, int coin, Texture2D shot = null)
    {
        levelText.text = "Level " + (levelIndex + 1);
        titleText.text = info.title;
        captionText.text = info.winCaption;
        hashtagText.text = info.winHashtags;
        rewardText.text = coin > 0 ? "+" + coin + " coins" : "";
        starRow.Set(stars, true);

        if (shot != null)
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
        btnHome.transform.DOKill();
        btnHome.transform.localScale = Vector3.zero;
        btnHome.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetDelay(0.55f);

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
        var host = (RectTransform)photo.transform.parent;   // khung ảnh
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
        btnHome.transform.DOKill();
        StopSparkles();
        base.CloseDirectly();
    }
}
