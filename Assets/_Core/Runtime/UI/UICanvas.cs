using DG.Tweening;
using Sirenix.OdinInspector;
using Toolkit;
using UnityEngine;
using UnityEngine.UI;

public class UICanvas : MonoBehaviour
{
    /// <summary>Bắn ra sau khi một canvas bất kỳ mở xong (game dùng để khóa input gameplay...).</summary>
    public static event System.Action<UICanvas> Opened;
    /// <summary>Bắn ra sau khi một canvas bất kỳ đã tắt.</summary>
    public static event System.Action<UICanvas> Closed;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStaticEvents()
    {
        Opened = null;
        Closed = null;
    }

    /// <summary>
    /// false cho màn nền (ví dụ màn gameplay) để UIManager.HasOpenedOverlay bỏ qua nó.
    /// </summary>
    public virtual bool CountsAsOverlay => true;

    public bool IsDestroyOnClose = false;
    public bool isAllButtonEffect = true;
    public RectTransform rectTransform;
    public Image bgImg;
    public CanvasGroup canvasGroup;
    public bool isAnimFadeBg = true;
    protected bool isClickedBtn;
    [Title("Animation")]
    public UIAnimator openAnimator;
    public UIAnimator closeAnimator;

    public virtual void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public virtual void Start()
    {
        rectTransform.anchorMin = new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        rectTransform.sizeDelta = new Vector2(UIManager.Ins.screenWidth, UIManager.Ins.screenHeight);
    }

    public virtual void Setup()
    {
        UIManager.Ins.AddBackUI(this);
    }

    public void SetRectTransformToStretch(RectTransform RectTransform)
    {
        RectTransform.anchorMin = new Vector2(0, 0);
        RectTransform.anchorMax = new Vector2(1, 1);

        RectTransform.offsetMin = new Vector2(0, 0);
        RectTransform.offsetMax = new Vector2(0, 0);
    }

    public virtual void BackKey()
    {
    }

    public Tween canvasGroupFadeTween;
    public Tween bgFadeTween;
    public virtual void Open()
    {
        if (canvasGroup == null) canvasGroup = this.gameObject.GetComponent<CanvasGroup>();
        if (canvasGroup == null) canvasGroup = this.gameObject.AddComponent<CanvasGroup>();
        gameObject.SetActive(true);
        canvasGroupFadeTween?.Kill();
        canvasGroup.alpha = 0;
        if (isAnimFadeBg)
        {
            bgFadeTween?.Kill();
            if (bgImg)
            {
                bgImg.color = new Color(0, 0, 0, 0.5f);
                bgFadeTween = bgImg.DOColor(new Color(0, 0, 0, 0.99f), 0.2f).SetEase(Ease.OutSine);
            }
            canvasGroupFadeTween = canvasGroup.DOFade(1, 0.08f).SetEase(Ease.OutSine);
        }
        else
        {
            bgFadeTween?.Kill();
            if (bgImg) bgImg.color = new Color(0, 0, 0, 0.99f);
            canvasGroup.alpha = 1;
        }
        isClickedBtn = false;
        if (openAnimator)
        {
            openAnimator.InitAndPlay();
        }
        Opened?.Invoke(this);
    }

    public void CancelCanvasGroupFadeTween()
    {
        canvasGroupFadeTween?.Kill();
        canvasGroup.alpha = 1;
    }

    public virtual void CloseDirectly()
    {
        if (closeAnimator)
        {
            closeAnimator.Play(() =>
            {
                Disable();
            });
        }
        else
        {
            Disable();
        }

        void Disable()
        {
            UIManager.Ins.RemoveBackUI(this);

            gameObject.SetActive(false);

            if (IsDestroyOnClose)
            {
                Destroy(gameObject);
            }

            Closed?.Invoke(this);
        }
    }

    public virtual void Close(float delayTime)
    {
        Invoke(nameof(CloseDirectly), delayTime);
    }
}
