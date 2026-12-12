using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Màn chuyển cảnh: một màu phủ kín khép lại theo hình (đầu mèo) rồi mở ra ở cảnh mới.
/// Kèm màn "Ads break!" hiện giữa lúc đã che kín, trước khi gọi quảng cáo xen kẽ.
/// Nằm trong prefab MANAGER (canvas riêng, trên mọi UI). Chạy bằng coroutine + thời gian thực nên
/// không bị DOTween.KillAll() lúc đổi scene cắt ngang.
/// </summary>
public class ScreenWipe : MonoBehaviour
{
    public static ScreenWipe Ins { get; private set; }

    [Header("Màn che")]
    public Image cover;
    public Shader shader;
    public Texture2D shape;
    [Tooltip("Bảng màu nền; mỗi lần chuyển cảnh lấy màu kế tiếp")]
    public Color[] colors =
    {
        new Color32(242, 184, 194, 255),   // hồng phấn
        new Color32(246, 201, 168, 255),   // đào
        new Color32(245, 222, 156, 255),   // vàng bơ
        new Color32(188, 215, 176, 255),   // xanh lá xô thơm
        new Color32(181, 211, 232, 255),   // xanh trời nhạt
        new Color32(205, 191, 230, 255),   // tím oải hương
    };
    [Tooltip("Hoạ tiết lặp trên nền; mỗi lần chuyển cảnh chọn ngẫu nhiên một cái")]
    public Texture2D[] patterns;
    [Tooltip("Số ô hoạ tiết theo chiều cao màn")]
    public float patternTiles = 4.5f;
    [Range(0f, 1f)] public float patternStrength = 0.28f;
    [Tooltip("Tốc độ trôi của hoạ tiết (ô / giây)")]
    public Vector2 patternSpeed = new Vector2(0.10f, 0.07f);
    [Tooltip("Cỡ lỗ lúc mở hết, tính theo chiều cao màn (đủ lớn để lỗ rộng hơn cả màn)")]
    public float openSize = 3.4f;
    public float closeTime = 0.38f;
    public float openTime = 0.45f;
    [Tooltip("Tâm lỗ trên màn (0..1)")]
    public Vector2 centre = new Vector2(0.5f, 0.5f);

    [Header("Ads break")]
    public CanvasGroup adsGroup;
    public RectTransform adsCat;
    public RectTransform spinner;
    public float adsFade = 0.25f;
    public float adsHold = 1.1f;

    static readonly int HoleId = Shader.PropertyToID("_Hole");
    static readonly int AspectId = Shader.PropertyToID("_Aspect");
    static readonly int MaskId = Shader.PropertyToID("_MaskTex");
    static readonly int PatternTexId = Shader.PropertyToID("_PatternTex");
    static readonly int PatternId = Shader.PropertyToID("_Pattern");

    Material mat;
    bool busy;
    Color color = Color.white;
    int colorIndex = -1;
    int patternIndex = -1;
    bool hasPattern;

    public static bool Busy => Ins != null && Ins.busy;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => Ins = null;

    void Awake()
    {
        Ins = this;
        if (shader != null)
        {
            mat = new Material(shader);
            mat.SetTexture(MaskId, shape);
            cover.material = mat;
        }
        cover.gameObject.SetActive(false);
        if (adsGroup != null) adsGroup.gameObject.SetActive(false);
    }

    void OnDestroy()
    {
        if (Ins == this) Ins = null;
        if (mat != null) Destroy(mat);
    }

    /// <summary>
    /// Khép màn -> (tuỳ chọn: Ads break + quảng cáo) -> gọi <paramref name="swap"/> để đổi nội dung -> mở màn.
    /// swap nhận một callback "xong rồi, mở màn đi" (đổi scene là bất đồng bộ).
    /// Không có ScreenWipe trong scene thì gọi swap ngay.
    /// </summary>
    public static void Run(Action<Action> swap, bool adsBreak = false)
    {
        if (Ins == null || !Ins.isActiveAndEnabled)
        {
            swap?.Invoke(() => { });
            return;
        }
        if (Ins.busy) return;
        Ins.StartCoroutine(Ins.IERun(swap, adsBreak));
    }

    IEnumerator IERun(Action<Action> swap, bool adsBreak)
    {
        busy = true;
        NextLook();
        cover.gameObject.SetActive(true);
        yield return Hole(openSize, 0f, closeTime, true);

        if (adsBreak && adsGroup != null)
        {
            adsGroup.gameObject.SetActive(true);
            yield return Fade(adsGroup, 0f, 1f, adsFade);
            yield return Wait(adsHold);
            bool adDone = false;
            AdService.ShowInterstitial("level_next", () => adDone = true);
            while (!adDone) yield return null;
        }

        bool swapped = false;
        swap?.Invoke(() => swapped = true);
        while (!swapped) yield return null;
        // Level mới nạp scene bất đồng bộ: chờ bàn chơi dựng xong (tối đa 3 giây) rồi mới mở màn.
        for (float t = 0f; t < 3f && GameController.Ins != null && GameController.Ins.IsBusy; t += Time.unscaledDeltaTime) yield return null;
        yield return null;   // cho cảnh mới vẽ một khung trước khi mở màn

        if (adsGroup != null && adsGroup.gameObject.activeSelf)
        {
            yield return Fade(adsGroup, 1f, 0f, adsFade);
            adsGroup.gameObject.SetActive(false);
        }

        yield return Hole(0f, openSize, openTime, false);
        cover.gameObject.SetActive(false);
        busy = false;
    }

    /// <summary>Đổi màu nền (xoay vòng, bắt đầu ngẫu nhiên) và hoạ tiết (ngẫu nhiên, không lặp lại cái vừa dùng).</summary>
    void NextLook()
    {
        if (colors != null && colors.Length > 0)
        {
            colorIndex = colorIndex < 0 ? UnityEngine.Random.Range(0, colors.Length) : (colorIndex + 1) % colors.Length;
            color = colors[colorIndex];
        }
        cover.color = color;

        hasPattern = false;
        if (mat == null || patterns == null || patterns.Length == 0) return;
        int pick = UnityEngine.Random.Range(0, patterns.Length);
        if (pick == patternIndex && patterns.Length > 1) pick = (pick + 1) % patterns.Length;
        patternIndex = pick;
        if (patterns[pick] == null) return;
        mat.SetTexture(PatternTexId, patterns[pick]);
        hasPattern = true;
    }

    IEnumerator Hole(float from, float to, float time, bool closing)
    {
        for (float t = 0f; t < time; t += Time.unscaledDeltaTime)
        {
            float k = t / time;
            k = closing ? 1f - (1f - k) * (1f - k) : k * k;   // khép: nhanh rồi chậm lại; mở: chậm rồi bung nhanh
            SetHole(Mathf.Lerp(from, to, k));
            yield return null;
        }
        SetHole(to);
    }

    void SetHole(float size)
    {
        if (mat == null)
        {
            // Thiếu shader: lùi về mờ dần cả màn.
            var c = color;
            c.a = 1f - Mathf.Clamp01(size / openSize);
            cover.color = c;
            return;
        }
        float shapeAspect = shape != null ? (float)shape.width / shape.height : 1f;
        mat.SetVector(HoleId, new Vector4(centre.x, centre.y, size, shapeAspect));
        mat.SetFloat(AspectId, (float)Screen.width / Mathf.Max(1, Screen.height));
    }

    static IEnumerator Fade(CanvasGroup g, float from, float to, float time)
    {
        for (float t = 0f; t < time; t += Time.unscaledDeltaTime)
        {
            g.alpha = Mathf.Lerp(from, to, t / time);
            yield return null;
        }
        g.alpha = to;
    }

    static IEnumerator Wait(float time)
    {
        for (float t = 0f; t < time; t += Time.unscaledDeltaTime) yield return null;
    }

    void Update()
    {
        if (mat != null && cover.gameObject.activeSelf)
        {
            Vector2 o = patternSpeed * Time.unscaledTime;
            mat.SetVector(PatternId, new Vector4(patternTiles, o.x % 1f, o.y % 1f, hasPattern ? patternStrength : 0f));
        }
        if (adsGroup == null || !adsGroup.gameObject.activeSelf) return;
        float time = Time.unscaledTime;
        // Vòng chấm xoay từng nấc 45 độ; mèo nhún nhẹ.
        if (spinner != null) spinner.localEulerAngles = new Vector3(0, 0, -45f * Mathf.Floor(time * 10f));
        if (adsCat != null) adsCat.localScale = Vector3.one * (1f + 0.03f * Mathf.Sin(time * 5f));
    }
}
