using System.Collections.Generic;

/// <summary>
/// Âm thanh của game. Cơ chế phát / throttle / rung nằm ở core (SoundManagerBase).
/// Clip đặt ở Assets/Resources/Sounds với tên file như bảng ClipFiles; thiếu clip thì im lặng, không lỗi.
/// Chỗ khác gọi: SoundManager.Play(SFXType.X) — an toàn cả khi chưa có SoundManager.
/// </summary>
public class SoundManager : SoundManagerBase<SoundManager, SFXType>
{
    public static void Play(SFXType type)
    {
        if (Ins != null) Ins.PlaySFX(type);
    }

    public void ClickUI() => PlaySFX(SFXType.Click);

    /// <summary>SFX -> tên file (không đuôi) trong Resources/Sounds.</summary>
    static readonly Dictionary<SFXType, string> ClipFiles = new Dictionary<SFXType, string>
    {
        { SFXType.Click, "sfx_click" },
        { SFXType.Coin,  "sfx_coin" },
        { SFXType.Win,   "sfx_win" },
        { SFXType.Lose,  "sfx_lose" },
        { SFXType.Pick,  "sfx_pick" },
        { SFXType.Place, "sfx_place" },
        { SFXType.Merge, "sfx_merge" },
        { SFXType.WrongMerge, "sfx_wrong" },
        { SFXType.Return, "sfx_return" },
        { SFXType.Shutter, "sfx_shutter" },
        { SFXType.DecorPop1, "sfx_decor_pop_1" },
        { SFXType.DecorPop2, "sfx_decor_pop_2" },
        { SFXType.DecorPop3, "sfx_decor_pop_3" },
        { SFXType.Popup, "sfx_popup" },
        { SFXType.Tick, "sfx_tick" },
        { SFXType.LevelStart, "sfx_level_start" },
    };

    /// <summary>Chưa có clip riêng thì mượn clip gần nghĩa.</summary>
    static readonly Dictionary<SFXType, SFXType> Fallbacks = new Dictionary<SFXType, SFXType>
    {
        { SFXType.Coin, SFXType.Click },
        { SFXType.Pick, SFXType.Click },
        { SFXType.Place, SFXType.Click },
    };

    static readonly Dictionary<SFXType, float> Throttles = new Dictionary<SFXType, float>
    {
        { SFXType.Coin, 0.05f },
        { SFXType.Place, 0.05f },
        { SFXType.Return, 0.08f },
    };

    static readonly Dictionary<SFXType, VibrationType> Haptics = new Dictionary<SFXType, VibrationType>
    {
        { SFXType.Win,  VibrationType.Success },
        { SFXType.Lose, VibrationType.Failure },
        { SFXType.Pick, VibrationType.Selection },
        { SFXType.Place, VibrationType.LightImpact },
        { SFXType.Merge, VibrationType.MediumImpact },
        { SFXType.WrongMerge, VibrationType.Warning },
    };

    protected override string BgmClipFileName => "bgm_main";
    protected override IReadOnlyDictionary<SFXType, string> ClipFileNames => ClipFiles;
    protected override IReadOnlyDictionary<SFXType, SFXType> ClipFallbacks => Fallbacks;
    protected override IReadOnlyDictionary<SFXType, float> ThrottleIntervals => Throttles;
    protected override IReadOnlyDictionary<SFXType, VibrationType> HapticTypes => Haptics;
    protected override bool IsSettingsLoaded => DataManager.Ins != null && DataManager.Ins.isLoaded;
}
