using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Popup bấm vào thẻ level đang khoá: xem quảng cáo để mở sớm level đó.</summary>
public class PopupUnlock : UICanvas
{
    public TMP_Text titleText;
    public Image thumb;
    public Sprite defaultThumb;
    public Button btnUnlock;
    public Button btnClose;

    int levelIndex;
    Action onUnlocked;

    public override void Awake()
    {
        base.Awake();
        btnUnlock.onClick.AddListener(OnUnlock);
        btnClose.onClick.AddListener(CloseDirectly);
    }

    public static void Show(int levelIndex, Action onUnlocked)
    {
        UIManager.Ins.OpenUI<PopupUnlock>().OnInitt(levelIndex, onUnlocked);
    }

    public void OnInitt(int index, Action unlocked)
    {
        levelIndex = index;
        onUnlocked = unlocked;
        isClickedBtn = false;
        var lm = LevelManager.Ins;
        titleText.text = lm.GetInfo(index).title.ToUpperInvariant();
        Sprite s = lm.GetThumbnail(index);
        thumb.sprite = s != null ? s : defaultThumb;
    }

    void OnUnlock()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        AdService.ShowRewarded("unlock_level", ok =>
        {
            if (!ok)
            {
                isClickedBtn = false;
                return;
            }
            int index = levelIndex;
            EarlyUnlock.Add(index);
            CloseDirectly();
            onUnlocked?.Invoke();
            UIManager.Ins.OpenUI<PopupLevelInfo>().OnInitt(index);
        });
    }
}
