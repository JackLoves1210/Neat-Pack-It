using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine.Networking;
using Sirenix.OdinInspector;

public class WorldTimeAPI : Singleton<WorldTimeAPI>
{
    /// <summary>Game gán: có đang bật cheat thời gian không (bỏ qua việc chờ fetch giờ server).</summary>
    public static Func<bool> CheatTimeEnabledProvider;
    /// <summary>Game gán: ngày mở game lần đầu (chuỗi DateTime), dùng cho GetDurationFromFirstOpen.</summary>
    public static Func<string> FirstOpenDateProvider;

    const string PrefsLastTrustedUtc = "WorldTimeAPI.LastTrustedUtc";
    const string GoogleTimeUrl = "https://www.google.com";
    const int FetchTimeoutSeconds = 3;

    static readonly string[] DateHeaderNames = { "date", "Date", "DATE" };
    static readonly string[] DateFormats =
    {
        "ddd, dd MMM yyyy HH:mm:ss 'GMT'",
        "ddd, dd MMM yyyy HH:mm:ss z",
        "ddd, dd MMM yyyy HH:mm:ss"
    };

    [HideInInspector] public bool IsTimeLoaded;

    DateTime _trustedBase = DateTime.MinValue;
    float _realtimeAtTrust;
    bool _hasTrustedBase;
    bool _isFetching;

    public bool isFetched;
    public bool IsReadyForGame => isFetched || IsTimeLoaded || IsCheatTimeEnabled();
    public float timeOut = 3f;
    public float startGameToFinishGetDuration;

    public float loopCapping => timeOut + 2f;
    public float loopCappingTimer;

    void Awake()
    {
        InitializeTrustedClock();
    }

    void Start()
    {
        isFetched = false;
        loopCappingTimer = loopCapping;
        StartGetCurrentDateTime();
    }

    void Update()
    {
        if (IsTimeLoaded || IsCheatTimeEnabled())
        {
            return;
        }

        if (loopCappingTimer > 0f)
        {
            loopCappingTimer -= Time.deltaTime;
            return;
        }

        loopCappingTimer = loopCapping;
        StartGetCurrentDateTime();
    }

    void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus)
        {
            PersistTrustedNow();
        }
    }

    void OnApplicationQuit()
    {
        PersistTrustedNow();
    }

    public void OnInit()
    {
        StartGetCurrentDateTime();
    }

    public void StartGetCurrentDateTime()
    {
        if (_isFetching || IsTimeLoaded || IsCheatTimeEnabled())
        {
            return;
        }

        StartCoroutine(IEFetchTrustedDateTimeFromServer());
    }

    public DateTime GetCurrentDateTime()
    {
        if (IsCheatTimeEnabled())
        {
            return DateTime.Now;
        }

        if (!_hasTrustedBase)
        {
            InitializeTrustedClock();
        }

        return _trustedBase.AddSeconds(Time.realtimeSinceStartup - _realtimeAtTrust);
    }

    IEnumerator IEFetchTrustedDateTimeFromServer()
    {
        _isFetching = true;
        Debug.Log("getting real datetime from server...");

        using (UnityWebRequest request = UnityWebRequest.Get(GoogleTimeUrl))
        {
            request.timeout = Mathf.Max(1, FetchTimeoutSeconds);
            request.SetRequestHeader("User-Agent", "Unity Web Request");
            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success &&
                TryParseDateHeader(request.GetResponseHeaders(), out DateTime serverLocalTime))
            {
                SetTrustedBase(serverLocalTime, fromServer: true);
                Debug.Log("Time from server now is: " + _trustedBase);
            }
            else
            {
                if (!_hasTrustedBase)
                {
                    ApplyOfflineOrFirstLaunchBase();
                }

                Debug.LogWarning(
                    "Fetch trusted time failed: " +
                    (request.error ?? "date header missing/unparsed") +
                    ". Using last trusted / first-launch base.");
            }
        }

        isFetched = true;
        _isFetching = false;
    }

    void InitializeTrustedClock()
    {
        if (IsCheatTimeEnabled())
        {
            return;
        }

        if (TryLoadLastTrusted(out DateTime lastTrusted))
        {
            SetTrustedBase(lastTrusted, fromServer: false);
            return;
        }

        ApplyOfflineOrFirstLaunchBase();
    }

    void ApplyOfflineOrFirstLaunchBase()
    {
        SetTrustedBase(DateTime.Now, fromServer: false);
        PersistTrustedNow();
    }

    void SetTrustedBase(DateTime localTime, bool fromServer)
    {
        _trustedBase = localTime;
        _realtimeAtTrust = Time.realtimeSinceStartup;
        _hasTrustedBase = true;
        startGameToFinishGetDuration = _realtimeAtTrust;

        if (fromServer)
        {
            IsTimeLoaded = true;
            PersistTrustedNow();
        }
    }

    void PersistTrustedNow()
    {
        if (IsCheatTimeEnabled() || !_hasTrustedBase)
        {
            return;
        }

        DateTime nowUtc = GetCurrentDateTime().ToUniversalTime();
        PlayerPrefs.SetString(
            PrefsLastTrustedUtc,
            nowUtc.ToString("o", CultureInfo.InvariantCulture));
        PlayerPrefs.Save();
    }

    static bool TryLoadLastTrusted(out DateTime localTime)
    {
        localTime = default;
        if (!PlayerPrefs.HasKey(PrefsLastTrustedUtc))
        {
            return false;
        }

        string value = PlayerPrefs.GetString(PrefsLastTrustedUtc, string.Empty);
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        if (!DateTime.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind,
                out DateTime parsed))
        {
            return false;
        }

        localTime = parsed.Kind switch
        {
            DateTimeKind.Utc => parsed.ToLocalTime(),
            DateTimeKind.Local => parsed,
            _ => DateTime.SpecifyKind(parsed, DateTimeKind.Utc).ToLocalTime()
        };
        return true;
    }

    static bool TryParseDateHeader(Dictionary<string, string> headers, out DateTime localTime)
    {
        localTime = default;
        if (headers == null || headers.Count == 0)
        {
            return false;
        }

        string dateString = null;
        foreach (string headerName in DateHeaderNames)
        {
            if (headers.TryGetValue(headerName, out dateString) && !string.IsNullOrEmpty(dateString))
            {
                break;
            }
        }

        if (string.IsNullOrEmpty(dateString))
        {
            return false;
        }

        foreach (string format in DateFormats)
        {
            if (DateTime.TryParseExact(
                    dateString,
                    format,
                    CultureInfo.InvariantCulture,
                    DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                    out DateTime parsedUtc))
            {
                localTime = parsedUtc.ToLocalTime();
                return true;
            }
        }

        if (DateTime.TryParse(
                dateString,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal,
                out DateTime parsedGeneric))
        {
            localTime = parsedGeneric.ToLocalTime();
            return true;
        }

        return false;
    }

    static bool IsCheatTimeEnabled()
    {
        return CheatTimeEnabledProvider != null && CheatTimeEnabledProvider();
    }

    [Button]
    public void DebugDateTime()
    {
        Debug.Log(GetCurrentDateTime().ToString());
    }

    public int GetDurationFromFirstOpen()
    {
        string firstOpenStr = FirstOpenDateProvider?.Invoke();
        if (string.IsNullOrWhiteSpace(firstOpenStr))
        {
            return 0;
        }

        if (!DateTime.TryParse(
                firstOpenStr,
                CultureInfo.InvariantCulture,
                DateTimeStyles.AssumeLocal | DateTimeStyles.AllowWhiteSpaces,
                out DateTime firstOpenTime) &&
            !DateTime.TryParse(
                firstOpenStr,
                CultureInfo.CurrentCulture,
                DateTimeStyles.AssumeLocal | DateTimeStyles.AllowWhiteSpaces,
                out firstOpenTime))
        {
            return 0;
        }

        return (int)GetCurrentDateTime().Subtract(firstOpenTime).TotalSeconds;
    }

    public DayOfWeek GetDayOfWeek()
    {
        return GetCurrentDateTime().DayOfWeek;
    }

    public static DateTime GetEndOfDay()
    {
        DateTime now = Ins != null ? Ins.GetCurrentDateTime() : DateTime.Now;
        return new DateTime(now.Year, now.Month, now.Day, 23, 59, 59);
    }

    public static DateTime GetEndOfWeek()
    {
        DateTime today = Ins != null ? Ins.GetCurrentDateTime() : DateTime.Now;
        int daysUntilSunday = ((int)DayOfWeek.Sunday - (int)today.DayOfWeek + 7) % 7;
        DateTime sunday = today.AddDays(daysUntilSunday);
        return new DateTime(sunday.Year, sunday.Month, sunday.Day, 23, 59, 59);
    }
}
