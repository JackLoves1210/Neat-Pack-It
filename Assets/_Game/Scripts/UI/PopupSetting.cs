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
    [Tooltip("Khung popup (neo mép trên): đổi chiều cao theo có/không có Home + Replay")]
    public RectTransform panel;
    public float panelHeightInGame;
    public float panelHeightMenu;
    [Tooltip("Khung vẽ tay đúng tỉ lệ cho từng chiều cao (trống = giữ sprite đang gắn)")]
    public Sprite panelSpriteInGame;
    public Sprite panelSpriteMenu;

    [Header("Chỉ khi mở trong ván chơi")]
    public GameObject inGameGroup;
    public Button btnHome;
    public Button btnReplay;

    [Header("Cheat (chỉ Editor / Development build, chỉ khi mở trong ván chơi)")]
    public GameObject cheatGroup;
    public Button btnCheatWin;
    public Button btnCheatLose;
    public Button btnCheatReset;
    [Tooltip("Chiều cao panel thêm vào khi hiện hàng cheat")]
    public float cheatExtraHeight;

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
        if (btnCheatWin != null) btnCheatWin.onClick.AddListener(OnCheatWin);
        if (btnCheatLose != null) btnCheatLose.onClick.AddListener(OnCheatLose);
        if (btnCheatReset != null) btnCheatReset.onClick.AddListener(OnCheatReset);
    }

    public void OnInitt(bool inGame)
    {
        inGameGroup.SetActive(inGame);
        bool cheat = inGame && cheatGroup != null && LevelManager.CheatEnabled;
        if (cheatGroup != null) cheatGroup.SetActive(cheat);
        if (panel != null && panelHeightInGame > 0f)
            panel.sizeDelta = new Vector2(panel.sizeDelta.x,
                (inGame ? panelHeightInGame : panelHeightMenu) + (cheat ? cheatExtraHeight : 0f));
        Sprite frame = inGame ? panelSpriteInGame : panelSpriteMenu;
        if (panel != null && frame != null && panel.TryGetComponent(out Image panelImage)) panelImage.sprite = frame;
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

    // Cheat: đóng popup (đồng hồ chạy lại) rồi thắng / thua / xoá tiến trình.
    void OnCheatWin()
    {
        if (isClickedBtn || !LevelManager.CheatEnabled) return;
        isClickedBtn = true;
        CloseDirectly();
        if (GameController.Ins != null) GameController.Ins.CheatWin();
    }

    void OnCheatLose()
    {
        if (isClickedBtn || !LevelManager.CheatEnabled) return;
        isClickedBtn = true;
        CloseDirectly();
        var controller = GameController.Ins;
        if (controller != null) controller.Clock.Tick(controller.Clock.Remaining);
        if (LevelManager.Ins != null) LevelManager.Ins.Lose("out_of_time");
    }

    void OnCheatReset()
    {
        if (isClickedBtn || !LevelManager.CheatEnabled || DataManager.Ins == null) return;
        isClickedBtn = true;
        CloseDirectly();
        DataManager.Ins.ResetAll();
        LevelManager.Ins.CheatJumpToLevel(0);
    }
}
