using DG.Tweening;
using UnityEngine;

/// <summary>
/// Đồ trang trí hiện mờ lúc chơi (LevelArtSO.Overlay.ghostAlpha) và hiện rõ 100% khi thắng.
/// Bake sẵn trong scene level; WinSequence gọi <see cref="RevealAll"/> lúc bắt đầu màn thắng.
/// </summary>
[RequireComponent(typeof(SpriteRenderer))]
public class WinRevealDecor : MonoBehaviour
{
    [Range(0f, 1f)] public float ghostAlpha = 0.5f;

    SpriteRenderer sr;

    void OnEnable() => ResetOpacity();

    public void ResetOpacity()
    {
        sr = GetComponent<SpriteRenderer>();
        sr.DOKill();
        var c = sr.color; c.a = ghostAlpha; sr.color = c;
    }

    void OnDisable()
    {
        if (sr != null) sr.DOKill();
    }

    public void Reveal(float duration)
    {
        if (sr == null) sr = GetComponent<SpriteRenderer>();
        sr.DOKill();
        if (duration > 0f) sr.DOFade(1f, duration).SetEase(Ease.OutSine);
        else { var c = sr.color; c.a = 1f; sr.color = c; }
    }

    public static void RevealAll(float duration)
    {
        foreach (var d in FindObjectsByType<WinRevealDecor>(FindObjectsSortMode.None))
            if (d.isActiveAndEnabled) d.Reveal(duration);
    }
}
