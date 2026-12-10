using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimOpenUI : MonoBehaviour
{
    public Tween scaleTween;

    private void OnEnable()
    {
        float smallScale = 0.95f;    
        float duration = 0.25f;  

        scaleTween?.Kill();
        this.transform.localScale = smallScale * Vector3.one;
        scaleTween = this.transform.DOScale(1f, duration).SetEase(Ease.OutBack);
    }
}
