using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Hàng 3 sao (art dùng tim: ic_heart / ic_heart_grey). Dùng ở thẻ level Home, LevelInfo, popup Win.</summary>
public class StarRow : MonoBehaviour
{
    public Image[] stars;
    public Sprite onSprite;
    public Sprite offSprite;

    public void Set(int count, bool animate = false)
    {
        for (int i = 0; i < stars.Length; i++)
        {
            var img = stars[i];
            bool on = i < count;
            img.transform.DOKill();
            img.sprite = on ? onSprite : offSprite;
            img.transform.localScale = Vector3.one;
            if (animate && on)
            {
                img.transform.localScale = Vector3.zero;
                img.transform.DOScale(1f, 0.35f).SetEase(Ease.OutBack).SetDelay(0.25f + i * 0.2f);
            }
        }
    }

    void OnDisable()
    {
        foreach (var img in stars)
        {
            if (img != null) img.transform.DOKill();
        }
    }
}
