using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Màn loading: chờ dữ liệu + manager sẵn sàng rồi vào Home (hoặc thẳng level 1 nếu là người chơi mới).
/// Bước SDK sau này (remote config, ads...) thêm vào đây và PHẢI có timeout để mất mạng vẫn vào được game.
/// </summary>
public class Loading : MonoBehaviour
{
    public Image fillImage;
    public TMP_Text percentText;
    public float minDuration = 0.8f;
    public float maxWait = 6f;
    public float fillSpeed = 1.5f;

    IEnumerator Start()
    {
        SetFill(0f);
        float start = Time.realtimeSinceStartup;

        while (!(GameManager.Ins != null && GameManager.Ins.isInited) ||
               Time.realtimeSinceStartup - start < minDuration)
        {
            float target = Mathf.Clamp01((Time.realtimeSinceStartup - start) / maxWait) * 0.9f;
            SetFill(Mathf.MoveTowards(fillImage.fillAmount, Mathf.Max(target, fillImage.fillAmount), fillSpeed * Time.unscaledDeltaTime));
            yield return null;
        }

        while (fillImage.fillAmount < 1f)
        {
            SetFill(Mathf.MoveTowards(fillImage.fillAmount, 1f, fillSpeed * 2f * Time.unscaledDeltaTime));
            yield return null;
        }

        if (SoundManager.Ins != null) SoundManager.Ins.PlayBackgroundMusic();

        // Người chơi mới (chưa thắng level nào) vào thẳng level 1 (tutorial); còn lại về Home.
        // Giả định — GDD không nói rõ màn đầu tiên sau Loading.
        if (LevelManager.Ins.ProgressIndex == 0) LevelManager.Ins.PlayLevel(0);
        else LevelManager.Ins.GoHome();
    }

    void SetFill(float value)
    {
        fillImage.fillAmount = value;
        if (percentText != null) percentText.text = Mathf.RoundToInt(value * 100f) + "%";
    }
}
