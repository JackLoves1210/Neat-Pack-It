using UnityEngine;

/// <summary>
/// Điểm nối giữa core và game. Core chỉ gọi qua các interface ở đây,
/// mỗi game gán implementation của mình khi khởi động (xem GameCoreBindings bên game).
/// Nếu game không gán gì, core dùng implementation mặc định để vẫn chạy được độc lập.
/// </summary>
public static class CoreServices
{
    static IUserSettings settings;
    static IUIAudio uiAudio;

    public static IUserSettings Settings
    {
        get => settings ??= new PlayerPrefsUserSettings();
        set => settings = value;
    }

    public static IUIAudio UIAudio
    {
        get => uiAudio ??= NullUIAudio.Instance;
        set => uiAudio = value;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetOnDomainReload()
    {
        settings = null;
        uiAudio = null;
    }
}

/// <summary>Cài đặt người chơi mà core cần đọc (âm thanh, rung).</summary>
public interface IUserSettings
{
    bool IsMusicOn { get; set; }
    bool IsSoundOn { get; set; }
    bool IsVibrateOn { get; set; }
}

/// <summary>Các âm thanh mà component core có thể yêu cầu. Game map sang SFX của mình.</summary>
public enum UISound
{
    Click,
    RewardCollect,  // bắt đầu bay coin/thưởng về
    CoinLand,       // coin chạm đích
}

/// <summary>Âm thanh UI chung mà các component core (ButtonClick, ParticleImagePlayer...) phát ra.</summary>
public interface IUIAudio
{
    void Play(UISound sound);
}

public sealed class NullUIAudio : IUIAudio
{
    public static readonly NullUIAudio Instance = new NullUIAudio();
    public void Play(UISound sound) { }
}

/// <summary>Mặc định khi game chưa gán Settings: lưu vào PlayerPrefs.</summary>
public sealed class PlayerPrefsUserSettings : IUserSettings
{
    const string MusicKey = "core_music_on";
    const string SoundKey = "core_sound_on";
    const string VibrateKey = "core_vibrate_on";

    public bool IsMusicOn
    {
        get => PlayerPrefs.GetInt(MusicKey, 1) == 1;
        set => PlayerPrefs.SetInt(MusicKey, value ? 1 : 0);
    }

    public bool IsSoundOn
    {
        get => PlayerPrefs.GetInt(SoundKey, 1) == 1;
        set => PlayerPrefs.SetInt(SoundKey, value ? 1 : 0);
    }

    public bool IsVibrateOn
    {
        get => PlayerPrefs.GetInt(VibrateKey, 1) == 1;
        set => PlayerPrefs.SetInt(VibrateKey, value ? 1 : 0);
    }
}
