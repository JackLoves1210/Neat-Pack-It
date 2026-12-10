using System;
using DG.Tweening;
using UnityEngine;

/// <summary>Vòng tròn loang khi chạm — object pool mẫu: reset state trong Play(), dọn tween trước khi trả pool.</summary>
public class TapVfx : MonoBehaviour
{
    public SpriteRenderer sprite;
    public float duration = 0.35f;
    public float endScale = 1.4f;

    public void Play(Action onDone)
    {
        transform.DOKill();
        sprite.DOKill();
        transform.localScale = Vector3.one * 0.3f;
        sprite.color = new Color(1f, 1f, 1f, 0.8f);

        transform.DOScale(endScale, duration).SetEase(Ease.OutQuad);
        sprite.DOFade(0f, duration).OnComplete(() => onDone?.Invoke());
    }

    void OnDisable()
    {
        transform.DOKill();
        if (sprite != null) sprite.DOKill();
    }
}
