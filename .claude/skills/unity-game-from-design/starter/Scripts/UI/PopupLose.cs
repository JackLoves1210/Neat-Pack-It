using TMPro;
using UnityEngine.UI;

/// <summary>Màn thua. Nút Retry: đóng popup -> chơi lại level hiện tại.</summary>
public class PopupLose : UICanvas
{
    public TMP_Text titleText;
    public TMP_Text reasonText;
    public Button btnRetry;

    public override void Awake()
    {
        base.Awake();
        btnRetry.onClick.AddListener(OnRetry);
    }

    public void OnInitt(int levelIndex, string reason)
    {
        titleText.text = $"Level {levelIndex + 1}\nTHẤT BẠI";
        reasonText.text = string.IsNullOrEmpty(reason) ? "" : reason;
    }

    void OnRetry()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        CloseDirectly();
        LevelManager.Ins.RetryLevel();
    }
}
