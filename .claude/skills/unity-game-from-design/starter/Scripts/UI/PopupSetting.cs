using TMPro;
using UnityEngine.UI;

/// <summary>
/// Cài đặt nhạc / âm thanh / rung. Giá trị đọc-ghi qua CoreServices.Settings (GameCoreBindings nối vào PlayerData), lưu ngay.
/// </summary>
public class PopupSetting : UICanvas
{
    public Button btnMusic;
    public Button btnSound;
    public Button btnVibrate;
    public Button btnClose;
    public TMP_Text musicLabel;
    public TMP_Text soundLabel;
    public TMP_Text vibrateLabel;

    static IUserSettings Settings => CoreServices.Settings;

    public override void Awake()
    {
        base.Awake();
        btnMusic.onClick.AddListener(ToggleMusic);
        btnSound.onClick.AddListener(ToggleSound);
        btnVibrate.onClick.AddListener(ToggleVibrate);
        btnClose.onClick.AddListener(CloseDirectly);
    }

    public override void Open()
    {
        base.Open();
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
        musicLabel.text = Label("Nhạc", Settings.IsMusicOn);
        soundLabel.text = Label("Âm thanh", Settings.IsSoundOn);
        vibrateLabel.text = Label("Rung", Settings.IsVibrateOn);
    }

    static string Label(string name, bool on) => $"{name}: {(on ? "BẬT" : "TẮT")}";
}
