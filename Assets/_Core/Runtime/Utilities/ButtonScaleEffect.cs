using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ButtonScaleEffect : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private Vector3 smallScale => Vector3.one * 0.94f;
    public Tween scaleTween;

    private void OnEnable()
    {
        Button button = GetComponent<Button>();
        ColorBlock cb = button.colors;
        cb.normalColor = new Color(1f, 1f, 1f, 1f);
        cb.highlightedColor = new Color(0.9f, 0.9f, 0.9f, 1f);
        cb.pressedColor = Color.white;
        cb.selectedColor = Color.white;
        cb.disabledColor = new Color(0.6f, 0.6f, 0.6f, 0.4f);
        button.colors = cb;
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        scaleTween?.Kill();
        transform.localScale = Vector3.one;
        scaleTween = transform.DOScale(smallScale, 0.07f).SetEase(Ease.OutSine);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        scaleTween?.Kill();
        transform.localScale = smallScale;
        scaleTween = transform.DOScale(Vector3.one, 0.07f).SetEase(Ease.OutSine);
    }
}
