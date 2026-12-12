using System;
using System.Collections;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Lớp UI của màn thắng trước PopupWin: nút máy ảnh (chờ bấm), khung ngắm quanh vùng chụp, chớp trắng.
/// Prefab Resources/UICanvases/WinOverlay.prefab do GameBuilder dựng; bố cục, cỡ nút, độ dày góc khung chỉnh trong prefab.
/// WinSequence điều khiển (mở, gọi từng bước, đóng); class này chỉ lo hiện/ẩn và tween.
/// </summary>
public class WinOverlay : UICanvas
{
    /// <summary>Không phải popup: không chặn luồng kiểm "đang có popup".</summary>
    public override bool CountsAsOverlay => false;

    [Header("Nút chụp")]
    public Button btnShutter;

    [Header("Khung ngắm")]
    [Tooltip("Khung bao vùng chụp; anchor được đặt lúc chạy theo vùng chụp trên màn hình")]
    public RectTransform viewfinder;
    public CanvasGroup viewfinderGroup;

    [Header("Chớp trắng")]
    public Image flash;

    Action onShutter;
    bool flashing;

    public override void Awake()
    {
        base.Awake();
        btnShutter.onClick.AddListener(ClickShutter);
    }

    public override void Open()
    {
        base.Open();
        ResetParts();
    }

    public override void CloseDirectly()
    {
        ResetParts();
        base.CloseDirectly();
    }

    void ResetParts()
    {
        onShutter = null;
        flashing = false;
        btnShutter.transform.DOKill();
        btnShutter.gameObject.SetActive(false);
        DOTween.Kill(viewfinder);
        viewfinder.DOKill();
        viewfinder.gameObject.SetActive(false);
        flash.DOKill();
        flash.color = new Color(1f, 1f, 1f, 0f);
        flash.gameObject.SetActive(false);
    }

    // Chớp trắng phải phủ cả PopupWin mở ngay sau đó (UIManager đưa UI mới mở lên trên cùng).
    void LateUpdate()
    {
        if (flashing) transform.SetAsLastSibling();
    }

    #region Nút chụp

    /// <summary>Nút máy ảnh nảy vào rồi nhấp nhô chờ bấm; bấm thì gọi onClick một lần.</summary>
    public void ShowShutter(Action onClick)
    {
        onShutter = onClick;
        isClickedBtn = false;
        var t = btnShutter.transform;
        t.DOKill();
        btnShutter.gameObject.SetActive(true);
        t.localScale = Vector3.zero;
        t.DOScale(1f, 0.35f).SetEase(Ease.OutBack);
        t.DOScale(1.06f, 0.6f).SetLoops(-1, LoopType.Yoyo).SetEase(Ease.InOutSine).SetDelay(0.5f);
    }

    public void HideShutter()
    {
        onShutter = null;
        btnShutter.transform.DOKill();
        btnShutter.gameObject.SetActive(false);
    }

    void ClickShutter()
    {
        if (isClickedBtn || onShutter == null) return;
        isClickedBtn = true;   // tiếng bấm do ButtonClick trên nút lo
        onShutter.Invoke();
    }

    #endregion

    #region Khung ngắm + chớp

    /// <summary>Đặt khung ngắm theo toạ độ viewport (0..1) của vùng chụp: đúng chỗ ở mọi độ phân giải.</summary>
    public void ShowViewfinder(Vector2 viewportMin, Vector2 viewportMax)
    {
        viewfinder.anchorMin = viewportMin;
        viewfinder.anchorMax = viewportMax;
        viewfinder.anchoredPosition = Vector2.zero;
        viewfinder.sizeDelta = Vector2.zero;
        viewfinder.gameObject.SetActive(true);
        DOTween.Kill(viewfinder);
        viewfinder.DOKill();
        viewfinderGroup.alpha = 0f;
        viewfinderGroup.DOFade(1f, 0.2f).SetTarget(viewfinder);
        viewfinder.localScale = Vector3.one * 1.08f;
        viewfinder.DOScale(1f, 0.3f).SetEase(Ease.OutCubic);
    }

    public void HideViewfinder()
    {
        DOTween.Kill(viewfinder);
        viewfinder.DOKill();
        viewfinder.gameObject.SetActive(false);
    }

    /// <summary>Chớp trắng: sáng lên trong fadeIn (coroutine chờ tới đây), rồi tự mờ dần trong fadeOut.</summary>
    public IEnumerator Flash(float fadeIn, float fadeOut)
    {
        flash.DOKill();
        flash.gameObject.SetActive(true);
        flash.color = new Color(1f, 1f, 1f, 0f);
        flashing = true;
        flash.DOFade(1f, fadeIn);
        yield return new WaitForSeconds(fadeIn);
        flash.DOFade(0f, fadeOut).SetEase(Ease.OutSine).OnComplete(() =>
        {
            flashing = false;
            flash.gameObject.SetActive(false);
        });
    }

    #endregion
}
