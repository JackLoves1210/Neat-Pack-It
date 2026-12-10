using TMPro;
using UnityEngine;

// Hiệu ứng chữ tiêu đề lặp vòng (gắn thẳng lên object TextMeshPro):
//   1. Wave  : từng chữ lần lượt nhảy lên rồi rơi về (trái -> phải), phồng nhẹ.
//   2. Shine : vệt sáng quét ngang qua chữ (trái -> phải).
//   3. Sparkle (tùy chọn): các ngôi sao nhỏ đặt quanh chữ chớp-xoay liên tục.
// Chỉ sửa vertex của mesh TMP -> outline/underlay/shadow trong material đi theo chữ, không tạo thêm object.
// Lưu ý Shine: chỉnh vertex color, nên màu vàng của chữ phải đến từ Vertex Color / Color Gradient của TMP
// (nếu màu vàng nằm ở Face Color của material thì vệt sáng sẽ không lên trắng được).
[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_Text))]
public class TextWaveShine : MonoBehaviour
{
    [Header("LOOP")]
    public bool playOnEnable = true;
    public bool useUnscaledTime = true;
    [Tooltip("Chờ sau khi bật rồi mới chạy wave đầu tiên.")]
    public float startDelay = 0.4f;
    [Tooltip("Nghỉ sau wave rồi mới shine.")]
    public float delayAfterWave = 2.5f;
    [Tooltip("Nghỉ sau shine rồi mới wave lại.")]
    public float delayAfterShine = 1.5f;

    [Header("WAVE")]
    public bool enableWave = true;
    [Tooltip("Độ cao nhảy, tính theo cỡ chữ (0.25 = 1/4 cỡ chữ).")]
    public float waveHeight = 0.28f;
    [Tooltip("Thời gian 1 chữ nhảy lên + rơi về.")]
    public float waveLetterDuration = 0.36f;
    [Tooltip("Chữ sau nhảy trễ hơn chữ trước bao lâu.")]
    public float waveStagger = 0.1f;
    [Tooltip("Phồng thêm khi lên đỉnh (0.08 = +8%).")]
    public float waveScale = 0.08f;
    [Tooltip("Khi bay lên chữ kéo dài theo Y (0.12 = cao thêm 12%, hẹp lại 1 nửa số đó).")]
    public float waveStretch = 0.12f;
    [Tooltip("Khi đáp đất chữ bẹp theo Y (0.25 = thấp đi 25%, bè ra theo X).")]
    public float waveSquash = 0.25f;
    [Tooltip("Thời gian bẹp rồi bật lại sau khi đáp đất.")]
    public float waveLandDuration = 0.18f;
    [Tooltip("Nghiêng nhẹ khi nhảy (độ). 0 = không nghiêng.")]
    public float waveTilt = 6f;

    [Header("SHINE")]
    public bool enableShine = true;
    public Color32 shineColor = new Color32(255, 255, 255, 255);
    [Range(0f, 1f)] public float shineStrength = 0.9f;
    public float shineDuration = 0.55f;
    [Tooltip("Bề rộng vệt sáng, tính theo bề rộng cả dòng chữ.")]
    [Range(0.05f, 1f)] public float shineWidth = 0.3f;

    [Header("SYNC UIShiny (tùy chọn)")]
    [Tooltip("Kéo UIShiny của nút vào: shine chữ chạy cùng lúc & cùng thời lượng với vệt sáng của nút, " +
             "wave chạy giữa 2 lần sáng. Khi gán, startDelay/delayAfterWave/delayAfterShine/shineDuration bị bỏ qua.")]
    public UIShiny syncShiny;
    [Tooltip("Lệch shine chữ so với vệt sáng nút (giây, + là trễ hơn).")]
    public float syncShineOffset = 0f;

    [Header("SPARKLE (tùy chọn)")]
    [Tooltip("Các Image ngôi sao đặt quanh chữ (để scale 1 trong prefab).")]
    public RectTransform[] sparkles;
    public float sparkleDuration = 0.5f;
    [Tooltip("Mỗi ngôi sao chớp 1 lần sau mỗi khoảng này; các sao lệch pha nhau.")]
    public float sparkleInterval = 1.4f;
    public float sparkleMaxScale = 1f;
    public float sparkleSpin = 180f;

    TMP_Text _text;
    TMP_MeshInfo[] _base;
    bool _hasBase;
    float _minX;
    float _maxX;

    bool _looping;
    float _loopTimer;
    bool _nextIsWave = true;
    float _waveTime = -1f;
    float _shineTime = -1f;
    float _activeShineDuration = 0.55f;
    float _syncClock;
    int _syncShineCycle = -1;
    int _syncWaveCycle = -1;
    bool _dirty;
    float _sparkleClock;
    Vector3[] _sparkleBaseScale;

    int _visibleCount;

    float Dt => useUnscaledTime ? Time.unscaledDeltaTime : Time.deltaTime;
    float WaveTotal => waveLetterDuration + Mathf.Max(0f, waveLandDuration) + waveStagger * Mathf.Max(0, _visibleCount - 1);

    void Awake()
    {
        _text = GetComponent<TMP_Text>();
        if (sparkles != null)
        {
            _sparkleBaseScale = new Vector3[sparkles.Length];
            for (int i = 0; i < sparkles.Length; i++)
            {
                _sparkleBaseScale[i] = sparkles[i] != null ? sparkles[i].localScale : Vector3.one;
            }
        }
    }

    void OnEnable()
    {
        TMPro_EventManager.TEXT_CHANGED_EVENT.Add(OnTextChanged);
        _text.ForceMeshUpdate();
        CacheBase();
        _waveTime = -1f;
        _shineTime = -1f;
        _sparkleClock = 0f;
        if (playOnEnable)
        {
            Play();
        }
    }

    void OnDisable()
    {
        TMPro_EventManager.TEXT_CHANGED_EVENT.Remove(OnTextChanged);
        _looping = false;
        _waveTime = -1f;
        _shineTime = -1f;
        RestoreMesh();
        ResetSparkles();
    }

    // ===== API =====

    // Chạy vòng lặp wave -> nghỉ -> shine -> nghỉ -> ...
    public void Play()
    {
        _looping = true;
        _nextIsWave = true;
        _loopTimer = startDelay;
        // UIShiny (UIEffectTweener resetTimeOnEnable) cũng đếm lại từ 0 khi bật -> 2 bên cùng mốc.
        _syncClock = 0f;
        _syncShineCycle = -1;
        _syncWaveCycle = -1;
    }

    // Dừng vòng lặp; hiệu ứng đang chạy dở thì chạy nốt.
    public void Stop()
    {
        _looping = false;
    }

    // Dừng ngay và trả chữ về như cũ.
    public void StopImmediate()
    {
        _looping = false;
        _waveTime = -1f;
        _shineTime = -1f;
        RestoreMesh();
        ResetSparkles();
    }

    public void PlayWaveOnce()
    {
        if (enableWave)
        {
            _waveTime = 0f;
        }
    }

    public void PlayShineOnce()
    {
        if (enableShine)
        {
            StartShine(shineDuration);
        }
    }

    void StartShine(float duration)
    {
        _activeShineDuration = Mathf.Max(0.05f, duration);
        _shineTime = 0f;
    }

    // ===== LOOP =====

    void LateUpdate()
    {
        float dt = Dt;

        if (_looping)
        {
            if (syncShiny != null)
            {
                StepSync(dt);
            }
            else
            {
                _loopTimer -= dt;
                if (_loopTimer <= 0f)
                {
                    StepLoop();
                }
            }
        }

        bool animating = false;
        if (_waveTime >= 0f)
        {
            _waveTime += dt;
            if (_waveTime >= WaveTotal)
            {
                _waveTime = -1f;
            }
            animating = true;
        }

        if (_shineTime >= 0f)
        {
            _shineTime += dt;
            if (_shineTime >= _activeShineDuration)
            {
                _shineTime = -1f;
            }
            animating = true;
        }

        // Chạy thêm 1 khung sau khi xong để trả chữ về đúng vị trí/màu gốc.
        if (animating || _dirty)
        {
            ApplyMesh();
            _dirty = animating;
        }

        UpdateSparkles(dt);
    }

    void StepLoop()
    {
        bool canWave = enableWave && _visibleCount > 0;
        bool canShine = enableShine && _visibleCount > 0;
        if (!canWave && !canShine)
        {
            _loopTimer = 0.5f;
            return;
        }

        if ((_nextIsWave && canWave) || !canShine)
        {
            _waveTime = 0f;
            _loopTimer = WaveTotal + delayAfterWave;
            _nextIsWave = false;
        }
        else
        {
            StartShine(shineDuration);
            _loopTimer = shineDuration + delayAfterShine;
            _nextIsWave = true;
        }
    }

    // Bám nhịp UIShiny (UIEffectTweener Loop): lần sáng thứ k bắt đầu ở delay + k * (duration + interval).
    // Shine chữ chạy đúng lúc đó với cùng duration; wave chạy giữa khoảng nghỉ interval.
    void StepSync(float dt)
    {
        _syncClock += dt;
        float shinyDuration = Mathf.Max(0.05f, syncShiny.duration);
        float period = shinyDuration + Mathf.Max(0f, syncShiny.interval);
        float t = _syncClock - syncShiny.delay - syncShineOffset;
        if (t < 0f || _visibleCount == 0)
        {
            return;
        }

        int cycle = syncShiny.loop ? Mathf.FloorToInt(t / period) : 0;
        float inCycle = t - cycle * period;

        if (cycle != _syncShineCycle)
        {
            _syncShineCycle = cycle;
            if (enableShine)
            {
                StartShine(shinyDuration);
            }
        }

        // Wave nằm giữa khoảng nghỉ; khoảng nghỉ ngắn hơn wave thì chạy ngay sau khi sáng xong.
        float waveAt = shinyDuration + Mathf.Max(0f, (period - shinyDuration - WaveTotal) * 0.5f);
        if (enableWave && cycle != _syncWaveCycle && inCycle >= waveAt)
        {
            _syncWaveCycle = cycle;
            _waveTime = 0f;
        }
    }

    // ===== MESH =====

    void OnTextChanged(Object obj)
    {
        // TMP vừa dựng lại mesh (đổi chữ, đổi ngôn ngữ...) -> lấy lại mesh gốc mới.
        if (obj == _text)
        {
            CacheBase();
            _dirty = true;
        }
    }

    void CacheBase()
    {
        TMP_TextInfo info = _text.textInfo;
        if (info == null || info.meshInfo == null)
        {
            _hasBase = false;
            return;
        }

        _base = info.CopyMeshInfoVertexData();
        _hasBase = true;

        _visibleCount = 0;
        _minX = float.MaxValue;
        _maxX = float.MinValue;
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo ch = info.characterInfo[i];
            if (!ch.isVisible)
            {
                continue;
            }

            _visibleCount++;
            _minX = Mathf.Min(_minX, ch.bottomLeft.x);
            _maxX = Mathf.Max(_maxX, ch.topRight.x);
        }
    }

    void ApplyMesh()
    {
        if (!_hasBase)
        {
            return;
        }

        TMP_TextInfo info = _text.textInfo;
        if (info.meshInfo.Length != _base.Length)
        {
            CacheBase();
            if (!_hasBase || info.meshInfo.Length != _base.Length)
            {
                return;
            }
        }

        float width = Mathf.Max(1f, _maxX - _minX);
        // Tâm vệt sáng chạy từ ngoài mép trái tới ngoài mép phải.
        float shineCenter = _shineTime >= 0f
            ? Mathf.Lerp(-shineWidth, 1f + shineWidth, EaseInOut(_shineTime / Mathf.Max(0.01f, _activeShineDuration)))
            : float.NaN;

        int order = 0;
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo ch = info.characterInfo[i];
            if (!ch.isVisible)
            {
                continue;
            }

            int mi = ch.materialReferenceIndex;
            int vi = ch.vertexIndex;
            Vector3[] src = _base[mi].vertices;
            Color32[] srcCol = _base[mi].colors32;
            Vector3[] dst = info.meshInfo[mi].vertices;
            Color32[] dstCol = info.meshInfo[mi].colors32;
            if (src == null || vi + 3 >= src.Length || vi + 3 >= dst.Length)
            {
                order++;
                continue;
            }

            // --- Wave ---
            float offsetY = 0f;
            float scaleX = 1f;
            float scaleY = 1f;
            float angle = 0f;
            if (_waveTime >= 0f)
            {
                float localT = _waveTime - order * waveStagger;
                float jumpDur = Mathf.Max(0.01f, waveLetterDuration);
                float lt = localT / jumpDur;
                if (lt > 0f && lt < 1f)
                {
                    // Bay lên: nhảy theo sin, phồng + kéo dài theo Y.
                    float s = Mathf.Sin(lt * Mathf.PI);
                    offsetY = s * waveHeight * ch.pointSize;
                    float grow = 1f + s * waveScale;
                    scaleY = grow * (1f + s * waveStretch);
                    scaleX = grow * (1f - s * waveStretch * 0.5f);
                    angle = Mathf.Sin(lt * Mathf.PI * 2f) * waveTilt;
                }
                else if (lt >= 1f && waveLandDuration > 0f)
                {
                    // Đáp đất: bẹp theo Y, bè theo X, rồi bật về (có nảy nhẹ quá đà).
                    float ld = (localT - jumpDur) / waveLandDuration;
                    if (ld < 1f)
                    {
                        float k = Mathf.Sin(ld * Mathf.PI) * (1f - ld * 0.35f)
                                  - Mathf.Sin(ld * Mathf.PI * 2f) * 0.15f * ld;
                        scaleY = 1f - k * waveSquash;
                        scaleX = 1f + k * waveSquash * 0.6f;
                    }
                }
            }

            // Trục riêng của từng chữ (vertex TMP: 0 đáy trái, 1 đỉnh trái, 2 đỉnh phải, 3 đáy phải).
            // Chữ bị uốn cong (TextTitleArcAngle) thì chữ nghiêng -> nhảy/bẹp theo hướng nghiêng của chính nó.
            Vector3 right = src[vi + 3] - src[vi];
            Vector3 up = src[vi + 1] - src[vi];
            right = right.sqrMagnitude > 1e-6f ? right.normalized : Vector3.right;
            up = up.sqrMagnitude > 1e-6f ? up.normalized : Vector3.up;
            // Scale quanh giữa cạnh đáy chữ (chân chạm đất) để bẹp xuống mặt đất, không lơ lửng.
            Vector3 pivot = (src[vi] + src[vi + 3]) * 0.5f;
            Quaternion rot = Quaternion.Euler(0f, 0f, angle);
            for (int j = 0; j < 4; j++)
            {
                Vector3 p = src[vi + j] - pivot;
                float px = Vector3.Dot(p, right) * scaleX;
                float py = Vector3.Dot(p, up) * scaleY;
                dst[vi + j] = rot * (right * px + up * py) + pivot + up * offsetY;
            }

            // --- Shine ---
            for (int j = 0; j < 4; j++)
            {
                Color32 c = srcCol[vi + j];
                if (!float.IsNaN(shineCenter))
                {
                    // Vệt nghiêng nhẹ: đỉnh chữ sáng sớm hơn đáy chữ một chút.
                    float slant = (src[vi + j].y - (src[vi].y + src[vi + 2].y) * 0.5f) / width * 0.35f;
                    float u = (src[vi + j].x - _minX) / width + slant;
                    float k = 1f - Mathf.Abs(u - shineCenter) / shineWidth;
                    if (k > 0f)
                    {
                        k = k * k * (3f - 2f * k) * shineStrength;
                        byte a = c.a;
                        c = Color32.Lerp(c, shineColor, k);
                        c.a = a;
                    }
                }
                dstCol[vi + j] = c;
            }

            order++;
        }

        _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Vertices | TMP_VertexDataUpdateFlags.Colors32);
    }

    void RestoreMesh()
    {
        if (_text != null && _text.isActiveAndEnabled)
        {
            _text.ForceMeshUpdate();
        }
        else if (_text != null)
        {
            _text.SetAllDirty();
        }
        _dirty = false;
    }

    static float EaseInOut(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    // ===== SPARKLE =====

    void UpdateSparkles(float dt)
    {
        if (sparkles == null || sparkles.Length == 0)
        {
            return;
        }

        _sparkleClock += dt;
        float interval = Mathf.Max(sparkleDuration, sparkleInterval);
        for (int i = 0; i < sparkles.Length; i++)
        {
            RectTransform s = sparkles[i];
            if (s == null)
            {
                continue;
            }

            // Lệch pha đều giữa các sao để không chớp cùng lúc.
            float t = Mathf.Repeat(_sparkleClock + interval * i / sparkles.Length, interval);
            float k = t < sparkleDuration ? Mathf.Sin(t / sparkleDuration * Mathf.PI) : 0f;
            Vector3 baseScale = _sparkleBaseScale != null && i < _sparkleBaseScale.Length ? _sparkleBaseScale[i] : Vector3.one;
            s.localScale = baseScale * (k * sparkleMaxScale);
            s.localRotation = Quaternion.Euler(0f, 0f, t * sparkleSpin);
        }
    }

    void ResetSparkles()
    {
        if (sparkles == null)
        {
            return;
        }

        for (int i = 0; i < sparkles.Length; i++)
        {
            if (sparkles[i] == null)
            {
                continue;
            }

            sparkles[i].localScale = Vector3.zero;
            sparkles[i].localRotation = Quaternion.identity;
        }
    }
}
