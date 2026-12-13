using TMPro;
using UnityEngine.UI;

/// <summary>Màn thua (GDD 2.4): lý do duy nhất là hết giờ; chỉ có Replay / Home, không revive.</summary>
public class PopupLose : UICanvas
{
    public TMP_Text levelText;
    public TMP_Text reasonText;
    public Button btnRetry;
    public Button btnHome;

    public override void Awake()
    {
        base.Awake();
        btnRetry.onClick.AddListener(OnRetry);
        btnHome.onClick.AddListener(OnHome);
    }

    public void OnInitt(int levelIndex, string reason)
    {
        if (levelText != null) levelText.text = "Level " + (levelIndex + 1);
        reasonText.text = reason == "out_of_time" || string.IsNullOrEmpty(reason)
            ? "Out of time!"
            : reason;
    }

    void OnRetry()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        CloseDirectly();
        LevelManager.Ins.RetryLevel();
    }

    void OnHome()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        CloseDirectly();
        LevelManager.Ins.GoHome();
    }
}
