using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using UnityEngine;

public class SmoothAds : Singleton<SmoothAds>
{
    public CanvasGroup canvasGroup;
    public float duration;
    public float delay;
    public float timeOut = 2f; 

    private Tween timeoutTween;

    private void Start()
    {
        Hide();
    }

    [Button]
    public void Show(Action OnComplete)
    {
        canvasGroup.alpha = 0f;
        canvasGroup.gameObject.SetActive(true);

        canvasGroup.DOFade(1f, duration)
            .SetEase(Ease.OutSine)
            .OnComplete(() =>
            {
                DOVirtual.DelayedCall(delay, () =>
                {
                    OnComplete?.Invoke(); 
                    timeoutTween = DOVirtual.DelayedCall(timeOut, () =>
                    {
                        Hide();
                    });
                });
            });
    }

    public void Hide()
    {
        timeoutTween?.Kill();

        canvasGroup.alpha = 0f;
        canvasGroup.gameObject.SetActive(false);
    }
}