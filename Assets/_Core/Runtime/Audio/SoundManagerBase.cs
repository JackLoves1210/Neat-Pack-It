using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

/// <summary>
/// Quản lý nhạc nền + SFX theo enum của game. Game kế thừa:
/// <code>public class SoundManager : SoundManagerBase&lt;SoundManager, SFXType&gt; { ... }</code>
/// Base lo: tự load clip từ Resources theo bảng tên file, clip fallback, throttle SFX lặp nhanh,
/// rung đi kèm SFX, bật/tắt theo CoreServices.Settings.
/// Game override các bảng (ClipFileNames, Throttle...) và ResolveSource/ResolveVolume nếu cần.
/// </summary>
public abstract class SoundManagerBase<TSelf, TSfx> : Singleton<TSelf>
    where TSelf : MonoBehaviour
    where TSfx : struct, Enum
{
    [Serializable]
    public class SFXData
    {
        public TSfx sfxType;
        public AudioSource audioSource;
        public AudioClip audioClip;
    }

    public AudioSource bgAudioSource;
    public SFXData[] sfxDatas;
    public AudioSource sfxSource;

    readonly Dictionary<TSfx, SFXData> sfxLookup = new Dictionary<TSfx, SFXData>();
    readonly Dictionary<TSfx, float> lastSfxPlayTimes = new Dictionary<TSfx, float>();

    static readonly IReadOnlyDictionary<TSfx, string> EmptyNames = new Dictionary<TSfx, string>();
    static readonly IReadOnlyDictionary<TSfx, TSfx> EmptyFallbacks = new Dictionary<TSfx, TSfx>();
    static readonly IReadOnlyDictionary<TSfx, float> EmptyThrottles = new Dictionary<TSfx, float>();
    static readonly IReadOnlyDictionary<TSfx, VibrationType> EmptyHaptics = new Dictionary<TSfx, VibrationType>();
    static readonly IReadOnlyDictionary<TSfx, string[]> EmptyVariants = new Dictionary<TSfx, string[]>();

    readonly Dictionary<TSfx, AudioClip[]> sfxVariantClips = new Dictionary<TSfx, AudioClip[]>();
    readonly Dictionary<TSfx, int> lastSfxVariantIndex = new Dictionary<TSfx, int>();

    #region Cấu hình game override

    /// <summary>Thư mục trong Resources chứa clip.</summary>
    protected virtual string SfxResourceFolder => "Sounds";
    /// <summary>Tên file nhạc nền trong SfxResourceFolder (null = không tự load).</summary>
    protected virtual string BgmClipFileName => null;
    /// <summary>SFX -> tên file clip trong SfxResourceFolder.</summary>
    protected virtual IReadOnlyDictionary<TSfx, string> ClipFileNames => EmptyNames;
    /// <summary>SFX chưa có clip thì dùng clip của SFX khác.</summary>
    protected virtual IReadOnlyDictionary<TSfx, TSfx> ClipFallbacks => EmptyFallbacks;
    /// <summary>Khoảng cách tối thiểu (giây) giữa 2 lần phát cùng một SFX.</summary>
    protected virtual IReadOnlyDictionary<TSfx, float> ThrottleIntervals => EmptyThrottles;
    /// <summary>
    /// Các SFX phát cùng lúc từ nhiều chỗ dùng chung một slot throttle (key = SFX chính của nhóm),
    /// cái nào phát trước thì thắng.
    /// </summary>
    protected virtual IReadOnlyDictionary<TSfx, TSfx> ThrottleGroups => EmptyFallbacks;
    /// <summary>
    /// Các bản thu thêm cho SFX lặp nhiều: mỗi lần phát chọn ngẫu nhiên giữa clip chính và các bản này
    /// (không lặp lại bản vừa phát).
    /// </summary>
    protected virtual IReadOnlyDictionary<TSfx, string[]> ClipVariantFileNames => EmptyVariants;
    /// <summary>SFX nào phát kèm rung.</summary>
    protected virtual IReadOnlyDictionary<TSfx, VibrationType> HapticTypes => EmptyHaptics;

    /// <summary>AudioSource dùng cho từng SFX (mặc định sfxSource).</summary>
    protected virtual AudioSource ResolveSource(TSfx sfxType) => sfxSource;
    /// <summary>Âm lượng cho từng SFX.</summary>
    protected virtual float ResolveVolume(TSfx sfxType) => 1f;

    /// <summary>false = chưa phát gì (ví dụ dữ liệu cài đặt chưa sẵn sàng).</summary>
    protected virtual bool CanPlay => true;
    /// <summary>Start() chờ tới khi true rồi mới bật nhạc theo cài đặt.</summary>
    protected virtual bool IsSettingsLoaded => true;

    #endregion

    protected virtual IEnumerator Start()
    {
        InitAudioSources();
        yield return new WaitUntil(() => IsSettingsLoaded);
        OnInit();
    }

    public virtual void OnInit()
    {
        TurnMusic(CoreServices.Settings.IsMusicOn);
    }

    public void ToggleMusic()
    {
        IUserSettings settings = CoreServices.Settings;
        settings.IsMusicOn = !settings.IsMusicOn;
        bgAudioSource.enabled = settings.IsMusicOn;
        TurnMusic(settings.IsMusicOn);
    }

    public void ToggleSound()
    {
        CoreServices.Settings.IsSoundOn = !CoreServices.Settings.IsSoundOn;
    }

    public void InitAudioSources()
    {
        EnsureSfxLibrary();
        BuildSfxLookup();

        foreach (var sfxData in sfxDatas)
        {
            sfxData.audioSource = ResolveSource(sfxData.sfxType);
        }

        EnsureBackgroundMusicClip();
        if (bgAudioSource != null)
        {
            bgAudioSource.loop = true;
            bgAudioSource.playOnAwake = false;
        }
    }

    public void TurnMusic(bool isOn)
    {
        if (bgAudioSource == null)
        {
            return;
        }

        float value = isOn ? 1f : 0f;
        bgAudioSource.volume = value;
        bgAudioSource.enabled = isOn;
        if (isOn)
            bgAudioSource.Play();
    }

    public void PlayBackgroundMusic()
    {
        if (bgAudioSource == null || bgAudioSource.clip == null || !CanPlay)
        {
            return;
        }

        if (!CoreServices.Settings.IsMusicOn)
        {
            return;
        }

        if (!bgAudioSource.isPlaying)
        {
            bgAudioSource.Play();
        }
    }

    public void StopBackgroundMusic()
    {
        if (bgAudioSource == null)
        {
            return;
        }

        bgAudioSource.Stop();
    }

    public void PlaySFX(TSfx sfxType, bool ignoreSoundSetting = false)
    {
        if (!CanPlay)
        {
            return;
        }

        if (!CanPlayThrottledSfx(sfxType))
        {
            return;
        }

        PlaySfxHaptic(sfxType);

        if (!ignoreSoundSetting && !CoreServices.Settings.IsSoundOn)
        {
            return;
        }

        if (sfxDatas == null || sfxDatas.Length <= 0)
        {
            return;
        }

        if (!sfxLookup.TryGetValue(sfxType, out var sfxData) || sfxData == null)
        {
            sfxData = sfxDatas.FirstOrDefault(x => EqualityComparer<TSfx>.Default.Equals(x.sfxType, sfxType));
        }

        if (sfxData?.audioClip == null || sfxData.audioSource == null)
        {
            return;
        }

        sfxData.audioSource.volume = ResolveVolume(sfxType);
        sfxData.audioSource.PlayOneShot(PickVariant(sfxType, sfxData.audioClip));
    }

    AudioClip PickVariant(TSfx sfxType, AudioClip mainClip)
    {
        if (!sfxVariantClips.TryGetValue(sfxType, out AudioClip[] variants) || variants.Length == 0)
        {
            return mainClip;
        }

        // Index 0 là clip chính, 1..n là các bản thu thêm.
        int count = variants.Length + 1;
        lastSfxVariantIndex.TryGetValue(sfxType, out int last);
        int index = UnityEngine.Random.Range(0, count - 1);
        if (index >= last)
        {
            index++;
        }

        lastSfxVariantIndex[sfxType] = index;
        return index == 0 ? mainClip : variants[index - 1];
    }

    void LoadVariantClips()
    {
        sfxVariantClips.Clear();
        foreach (var pair in ClipVariantFileNames)
        {
            var clips = new List<AudioClip>();
            foreach (string fileName in pair.Value)
            {
                AudioClip clip = LoadClipByFileName(fileName);
                if (clip != null)
                {
                    clips.Add(clip);
                }
            }

            if (clips.Count > 0)
            {
                sfxVariantClips[pair.Key] = clips.ToArray();
            }
        }
    }

    public void StopSFX(TSfx sfxType)
    {
        if (!CoreServices.Settings.IsSoundOn)
        {
            return;
        }

        if (!sfxLookup.TryGetValue(sfxType, out var sfxData) || sfxData?.audioSource == null)
        {
            return;
        }

        sfxData.audioSource.Stop();
    }

    void PlaySfxHaptic(TSfx sfxType)
    {
        if (VibrationManager.Ins == null)
        {
            return;
        }

        if (!HapticTypes.TryGetValue(sfxType, out VibrationType hapticType))
        {
            return;
        }

        VibrationManager.Ins.Vibrate(hapticType);
    }

    bool CanPlayThrottledSfx(TSfx sfxType)
    {
        TSfx throttleKey = ThrottleGroups.TryGetValue(sfxType, out TSfx group) ? group : sfxType;
        if (!ThrottleIntervals.TryGetValue(throttleKey, out float minInterval))
        {
            return true;
        }

        float now = Time.unscaledTime;
        if (lastSfxPlayTimes.TryGetValue(throttleKey, out float lastPlayTime) &&
            now - lastPlayTime < minInterval)
        {
            return false;
        }

        lastSfxPlayTimes[throttleKey] = now;
        return true;
    }

    void BuildSfxLookup()
    {
        sfxLookup.Clear();
        if (sfxDatas == null)
        {
            return;
        }

        for (int i = 0; i < sfxDatas.Length; i++)
        {
            var entry = sfxDatas[i];
            if (entry == null)
            {
                continue;
            }

            sfxLookup[entry.sfxType] = entry;
        }
    }

    void EnsureSfxLibrary()
    {
        var existing = new HashSet<TSfx>();
        if (sfxDatas != null)
        {
            for (int i = 0; i < sfxDatas.Length; i++)
            {
                var entry = sfxDatas[i];
                if (entry == null)
                {
                    continue;
                }

                existing.Add(entry.sfxType);
                // Clip trong Resources (theo ClipFileNames) thay cho clip gán ở Inspector.
                AudioClip resourceClip = LoadClip(entry.sfxType);
                if (resourceClip != null)
                {
                    entry.audioClip = resourceClip;
                }
            }
        }

        var merged = sfxDatas != null ? sfxDatas.ToList() : new List<SFXData>();
        foreach (TSfx sfxType in Enum.GetValues(typeof(TSfx)))
        {
            if (existing.Contains(sfxType))
            {
                continue;
            }

            merged.Add(new SFXData
            {
                sfxType = sfxType,
                audioClip = LoadClip(sfxType),
            });
        }

        sfxDatas = merged.ToArray();
        ApplyFallbackClips();
        LoadVariantClips();
    }

    void ApplyFallbackClips()
    {
        if (sfxDatas == null)
        {
            return;
        }

        for (int i = 0; i < sfxDatas.Length; i++)
        {
            SFXData entry = sfxDatas[i];
            if (entry == null || entry.audioClip != null)
            {
                continue;
            }

            if (!ClipFallbacks.TryGetValue(entry.sfxType, out TSfx fallbackType))
            {
                continue;
            }

            entry.audioClip = FindAssignedClip(fallbackType);
        }
    }

    AudioClip FindAssignedClip(TSfx sfxType)
    {
        if (sfxDatas != null)
        {
            for (int i = 0; i < sfxDatas.Length; i++)
            {
                SFXData entry = sfxDatas[i];
                if (entry != null && EqualityComparer<TSfx>.Default.Equals(entry.sfxType, sfxType) && entry.audioClip != null)
                {
                    return entry.audioClip;
                }
            }
        }

        return LoadClip(sfxType);
    }

    void EnsureBackgroundMusicClip()
    {
        if (bgAudioSource == null || bgAudioSource.clip != null || string.IsNullOrEmpty(BgmClipFileName))
        {
            return;
        }

        bgAudioSource.clip = LoadClipByFileName(BgmClipFileName);
    }

    AudioClip LoadClip(TSfx sfxType)
    {
        if (!ClipFileNames.TryGetValue(sfxType, out var fileName))
        {
            return null;
        }

        return LoadClipByFileName(fileName);
    }

    AudioClip LoadClipByFileName(string fileName)
    {
        return Resources.Load<AudioClip>($"{SfxResourceFolder}/{fileName}");
    }
}
