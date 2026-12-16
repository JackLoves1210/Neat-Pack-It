using TMPro;
using UnityEngine.UI;

public class PopupLose : UICanvas
{
    public TMP_Text levelText;
    public TMP_Text reasonText;
    public Button btnRetry;
    public Button btnHome;
    public Button btnClose;
    public Button btnRevive;

    int adRequest;

    public override void Awake()
    {
        base.Awake();
        btnRetry.onClick.AddListener(OnRetry);
        btnHome.onClick.AddListener(OnHome);
        if (btnClose != null) btnClose.onClick.AddListener(OnHome);
        if (btnRevive != null) btnRevive.onClick.AddListener(OnRevive);
    }

    public void OnInitt(int levelIndex, string reason)
    {
        adRequest++;
        isClickedBtn = false;
        if (levelText != null) levelText.text = "Level " + (levelIndex + 1);
        bool timedOut = reason == "out_of_time" || string.IsNullOrEmpty(reason);
        reasonText.text = timedOut ? "Out of time!" : reason;
        if (btnRevive != null) btnRevive.gameObject.SetActive(timedOut && LevelManager.Ins.CanRevive);
        SetButtonsInteractable(true);
    }

    void OnRevive()
    {
        var level = LevelManager.Ins;
        if (isClickedBtn || level == null || !level.CanRevive) return;
        isClickedBtn = true;
        SetButtonsInteractable(false);
        int request = ++adRequest;
        AdService.ShowRewarded("revive_timeout", rewarded =>
        {
            if (this == null || !isActiveAndEnabled || request != adRequest) return;
            adRequest++;
            if (rewarded && level != null && level.TryReviveAfterTimeout())
            {
                CloseDirectly();
                return;
            }

            isClickedBtn = false;
            SetButtonsInteractable(true);
        });
    }

    void SetButtonsInteractable(bool interactable)
    {
        btnHome.interactable = interactable;
        btnRetry.interactable = interactable;
        if (btnClose != null) btnClose.interactable = interactable;
        if (btnRevive != null) btnRevive.interactable = interactable;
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
