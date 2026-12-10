using DG.Tweening;
using Sirenix.OdinInspector;
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;

public class SceneTransition2 : MonoBehaviour
{
    public CanvasGroup canvasGroup;
    public float halfDuration;
    [Header("scenes:")]
    public Image bgImg;

    private void OnEnable()
    {
        ChooseScene();
    }

    public void FadeOut(Action OnComplete)
    {
        canvasGroup.alpha = 0f;
        DOVirtual.Float(0, 1f, halfDuration, v =>
        {
            canvasGroup.alpha = v;
        }).SetEase(Ease.OutSine).OnComplete(() =>
        {
            OnComplete?.Invoke();
        });
    }

    public void FadeIn(Action OnComplete)
    {
        canvasGroup.alpha = 1f;
        DOVirtual.Float(1f, 0f, halfDuration, v =>
        {
            canvasGroup.alpha = v;
        }).SetEase(Ease.InSine).SetDelay(halfDuration * 0.1f).OnComplete(() =>
        {
            OnComplete?.Invoke();
        });
    }

    public void ChooseScene()
    {
        return;
    }
}