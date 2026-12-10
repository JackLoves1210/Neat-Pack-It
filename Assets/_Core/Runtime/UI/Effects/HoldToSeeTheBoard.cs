using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;

public class HoldToSeeTheBoard : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    [SerializeField] private CanvasGroup targetCanvasGroup; // CanvasGroup cần làm mờ
    [SerializeField] private float fadeAlpha = 0.3f; // Độ mờ (alpha) khi giữ
    [SerializeField] private float fadeSpeed = 2f; // Tốc độ làm mờ

    private float originalAlpha; // Alpha gốc của CanvasGroup
    public bool isFading = false; // Trạng thái đang làm mờ

    void Start()
    {
        if (targetCanvasGroup == null)
            targetCanvasGroup = GetComponentInParent<CanvasGroup>();
        originalAlpha = 1f;
    }

    void Update()
    {
        if (isFading)
        {
            // Làm mờ dần
            targetCanvasGroup.alpha = Mathf.Lerp(targetCanvasGroup.alpha, fadeAlpha, Time.deltaTime * fadeSpeed);
        }
        else
        {
            // Phục hồi dần về trạng thái ban đầu

            targetCanvasGroup.alpha = Mathf.Lerp(targetCanvasGroup.alpha, originalAlpha, Time.deltaTime * fadeSpeed);
        }
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        isFading = true; // Bắt đầu làm mờ khi giữ chuột
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        isFading = false; // Ngừng làm mờ khi nhả chuột
    }
}