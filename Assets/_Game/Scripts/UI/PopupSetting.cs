using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Cài đặt nhạc / âm thanh / rung. Giá trị đọc-ghi qua CoreServices.Settings (GameCoreBindings nối vào PlayerData), lưu ngay.
/// Mở từ GamePlay (inGame = true) thì kiêm màn tạm dừng: đồng hồ dừng vì đây là overlay; thêm nút Home / Replay.
/// </summary>
public class PopupSetting : UICanvas
{
    [System.Serializable]
    public class SettingToggle
    {
        public Button button;
        public Image background;
        public Image icon;
        public Sprite iconOn;
        public Sprite iconOff;
    }

    public SettingToggle music;
    public SettingToggle sound;
    public SettingToggle vibrate;
    public Sprite bgOn;
    public Sprite bgOff;
    public Button btnClose;

    [Header("Chỉ khi mở trong ván chơi")]
    public GameObject inGameGroup;
    public Button btnHome;
    public Button btnReplay;

    static IUserSettings Settings => CoreServices.Settings;

    public override void Awake()
    {
        base.Awake();
        music.button.onClick.AddListener(ToggleMusic);
        sound.button.onClick.AddListener(ToggleSound);
        vibrate.button.onClick.AddListener(ToggleVibrate);
        btnClose.onClick.AddListener(CloseDirectly);
        btnHome.onClick.AddListener(OnHome);
        btnReplay.onClick.AddListener(OnReplay);
    }

    public void OnInitt(bool inGame)
    {
        inGameGroup.SetActive(inGame);
        Refresh();
    }

    void ToggleMusic()
    {
        if (SoundManager.Ins != null) SoundManager.Ins.ToggleMusic();
        else Settings.IsMusicOn = !Settings.IsMusicOn;
        SaveAndRefresh();
    }

    void ToggleSound()
    {
        if (SoundManager.Ins != null) SoundManager.Ins.ToggleSound();
        else Settings.IsSoundOn = !Settings.IsSoundOn;
        SaveAndRefresh();
    }

    void ToggleVibrate()
    {
        if (VibrationManager.Ins != null) VibrationManager.Ins.ToggleVibration();
        else Settings.IsVibrateOn = !Settings.IsVibrateOn;
        SaveAndRefresh();
    }

    void SaveAndRefresh()
    {
        Refresh();
        if (DataManager.Ins != null) DataManager.Ins.SaveData();
    }

    void Refresh()
    {
        Apply(music, Settings.IsMusicOn);
        Apply(sound, Settings.IsSoundOn);
        Apply(vibrate, Settings.IsVibrateOn);
    }

    void Apply(SettingToggle t, bool on)
    {
        t.background.sprite = on ? bgOn : bgOff;
        t.icon.sprite = on ? t.iconOn : t.iconOff;
    }

    void OnHome()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        CloseDirectly();
        LevelManager.Ins.GoHome();
    }

    void OnReplay()
    {
        if (isClickedBtn) return;
        isClickedBtn = true;
        CloseDirectly();
        LevelManager.Ins.RetryLevel();
    }
}
