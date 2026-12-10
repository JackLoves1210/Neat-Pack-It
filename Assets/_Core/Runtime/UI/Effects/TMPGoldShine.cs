using DG.Tweening;
using TMPro;
using UnityEngine;

/// <summary>
/// Shiny gold text: switches the text to the gold font and material preset, paints a vertical gold gradient on every
/// character, sweeps a slanted band of light across it, and can twinkle stars around it.
/// All of the look comes from a <see cref="GoldTextStyle"/> (the shared Resources/GoldTextStyle when none is set), so
/// adding this component is all a text needs. Turning it off gives the text back its own font and material.
/// Only vertex colours are changed (no mesh rebuild), so it can sit next to <see cref="CurvedText"/>.
/// </summary>
[ExecuteAlways]
[RequireComponent(typeof(TMP_Text))]
public class TMPGoldShine : MonoBehaviour
{
    [Tooltip("Look of the gold text. Empty uses the shared Resources/GoldTextStyle.")]
    [SerializeField] private GoldTextStyle style;
    [Tooltip("Sweep again and again. Off: one sweep each time Play is called.")]
    [SerializeField] private bool loop = true;
    [SerializeField] private bool playOnEnable = true;

    [Header("Sparkles (optional)")]
    [Tooltip("Small star images (children of this text) that twinkle at random places over the text.")]
    [SerializeField] private RectTransform[] sparkles = new RectTransform[0];
    [SerializeField, Min(0.1f)] private float sparkleDuration = 0.6f;
    [SerializeField, Min(0f)] private float sparkleMaxDelay = 1.2f;
    [SerializeField, Min(0.1f)] private float sparkleScale = 1f;

    // The text's own font and material, saved so they come back when the shine is off (also after an Editor reload).
    [SerializeField, HideInInspector] private TMP_FontAsset normalFont;
    [SerializeField, HideInInspector] private Material normalMaterial;
    [SerializeField, HideInInspector] private bool wearingGold;

    private TMP_Text _text;
    private float _sweepStart = float.NegativeInfinity;
    private bool _bandVisible;
    private Tween[] _sparkleTweens = new Tween[0];

    private GoldTextStyle Style => style != null ? style : GoldTextStyle.Default;

    private void Awake() => _text = GetComponent<TMP_Text>();

    private void OnEnable()
    {
        if (_text == null) _text = GetComponent<TMP_Text>();
        // Colours are set inside TMP's rebuild, before the mesh is uploaded, so a text change never shows a plain frame.
        _text.OnPreRenderText += OnPreRenderText;
        GoldTextStyle.Changed += OnStyleChanged;
        UseGoldLook(true);
        if (playOnEnable) _sweepStart = Now();
        _text.SetVerticesDirty();
        if (Application.isPlaying) StartSparkles();
    }

    private void OnDisable()
    {
        GoldTextStyle.Changed -= OnStyleChanged;
        if (_text != null)
        {
            _text.OnPreRenderText -= OnPreRenderText;
            UseGoldLook(false);
            _text.SetVerticesDirty();
        }
        StopSparkles();
    }

    private void OnValidate()
    {
        if (_text == null) _text = GetComponent<TMP_Text>();
        if (_text != null && isActiveAndEnabled) UseGoldLook(true);
        if (_text != null) _text.SetVerticesDirty();
    }

    private void OnStyleChanged(GoldTextStyle changed)
    {
        if (changed != Style || _text == null) return;
        UseGoldLook(true);
        _text.SetVerticesDirty();
    }

    /// <summary>Style used by this text; setting it applies it at once while the shine is on.</summary>
    public GoldTextStyle TextStyle
    {
        get => Style;
        set
        {
            if (style == value) return;
            style = value;
            if (isActiveAndEnabled) UseGoldLook(true);
        }
    }

    // On: remember the text's own font and material, then switch to the style's. Off: put them back.
    private void UseGoldLook(bool on)
    {
        if (_text == null) return;
        if (on)
        {
            // Already gold (the style was edited): keep the saved plain look, only switch to the new gold one.
            if (!wearingGold)
            {
                normalFont = _text.font;
                normalMaterial = _text.fontSharedMaterial;
                wearingGold = true;
            }
            GoldTextStyle look = Style;
            if (look.font != null && _text.font != look.font) _text.font = look.font;
            Material material = look.material != null ? look.material : look.font != null ? look.font.material : null;
            if (material != null && _text.fontSharedMaterial != material) _text.fontSharedMaterial = material;
        }
        else if (wearingGold)
        {
            wearingGold = false;
            if (normalFont != null && _text.font != normalFont) _text.font = normalFont;
            if (normalMaterial != null && _text.fontSharedMaterial != normalMaterial) _text.fontSharedMaterial = normalMaterial;
        }
    }

    /// <summary>Starts a sweep now (also when <see cref="loop"/> is off).</summary>
    public void Play() => _sweepStart = Now();

    private static float Now() => Application.isPlaying ? Time.unscaledTime : (float)Time.realtimeSinceStartupAsDouble;

    private void LateUpdate()
    {
        if (_text == null) return;
        float band = BandPosition(out bool visible);
        // Nothing moves during the pause: one last write clears the band, then the frames cost nothing.
        if (!visible && !_bandVisible) return;
        _bandVisible = visible;
        Paint(_text.textInfo, visible ? band : -1f);
        _text.UpdateVertexData(TMP_VertexDataUpdateFlags.Colors32);
    }

    private void OnPreRenderText(TMP_TextInfo textInfo)
    {
        float band = BandPosition(out bool visible);
        _bandVisible = visible;
        Paint(textInfo, visible ? band : -1f);
    }

    // 0..1 position of the band across the text, or not visible during the pause.
    private float BandPosition(out bool visible)
    {
        visible = false;
        float elapsed = Now() - _sweepStart;
        if (elapsed < 0f || float.IsInfinity(elapsed)) return 0f;
        GoldTextStyle look = Style;
        float sweepDuration = Mathf.Max(0.05f, look.sweepDuration);
        float cycle = sweepDuration + Mathf.Max(0f, look.pauseDuration);
        if (loop) elapsed %= cycle;
        if (elapsed > sweepDuration) return 0f;
        visible = true;
        return elapsed / sweepDuration;
    }

    // Writes the gradient, and the band when band01 >= 0, into the vertex colours. Keeps each vertex's own alpha.
    private void Paint(TMP_TextInfo textInfo, float band01)
    {
        if (textInfo == null || textInfo.characterCount == 0) return;
        GoldTextStyle look = Style;
        float shineSlant = look.shineSlant, shineWidth = Mathf.Max(1f, look.shineWidth), shineStrength = look.shineStrength;
        Color32 topColor = look.topColor, bottomColor = look.bottomColor, shineColor = look.shineColor;

        float minP = float.MaxValue, maxP = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo c = textInfo.characterInfo[i];
            if (!c.isVisible) continue;
            minY = Mathf.Min(minY, c.bottomLeft.y);
            maxY = Mathf.Max(maxY, c.topRight.y);
        }
        if (minY > maxY) return;
        float midY = (minY + maxY) * 0.5f;

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo c = textInfo.characterInfo[i];
            if (!c.isVisible) continue;
            Vector3[] v = textInfo.meshInfo[c.materialReferenceIndex].vertices;
            for (int j = 0; j < 4; j++)
            {
                float p = v[c.vertexIndex + j].x + shineSlant * (v[c.vertexIndex + j].y - midY);
                minP = Mathf.Min(minP, p);
                maxP = Mathf.Max(maxP, p);
            }
        }
        // The band starts fully left of the text and ends fully right of it.
        float centre = Mathf.Lerp(minP - shineWidth, maxP + shineWidth, band01);

        for (int i = 0; i < textInfo.characterCount; i++)
        {
            TMP_CharacterInfo c = textInfo.characterInfo[i];
            if (!c.isVisible) continue;
            int index = c.vertexIndex;
            Vector3[] v = textInfo.meshInfo[c.materialReferenceIndex].vertices;
            Color32[] colors = textInfo.meshInfo[c.materialReferenceIndex].colors32;
            if (colors == null) continue;
            for (int j = 0; j < 4; j++)
            {
                // TMP order: 0 bottom left, 1 top left, 2 top right, 3 bottom right.
                Color32 baseColor = j == 1 || j == 2 ? topColor : bottomColor;
                if (band01 >= 0f)
                {
                    Vector3 pos = v[index + j];
                    float distance = Mathf.Abs(pos.x + shineSlant * (pos.y - midY) - centre);
                    float light = Mathf.SmoothStep(1f, 0f, distance / shineWidth) * shineStrength;
                    baseColor = Color32.Lerp(baseColor, shineColor, light);
                }
                baseColor.a = colors[index + j].a;
                colors[index + j] = baseColor;
            }
        }
    }

    private void StartSparkles()
    {
        StopSparkles();
        if (sparkles == null || sparkles.Length == 0) return;
        _sparkleTweens = new Tween[sparkles.Length];
        for (int i = 0; i < sparkles.Length; i++)
        {
            RectTransform star = sparkles[i];
            if (star == null) continue;
            star.localScale = Vector3.zero;
            _sparkleTweens[i] = DOTween.Sequence()
                .AppendCallback(() => PlaceSparkle(star))
                .Append(star.DOScale(sparkleScale, sparkleDuration * 0.4f).SetEase(Ease.OutBack))
                .Join(star.DOLocalRotate(new Vector3(0f, 0f, 90f), sparkleDuration, RotateMode.LocalAxisAdd))
                .Append(star.DOScale(0f, sparkleDuration * 0.6f).SetEase(Ease.InSine))
                .AppendInterval(Random.Range(0f, sparkleMaxDelay))
                .SetDelay(Random.Range(0f, sparkleMaxDelay))
                .SetLoops(-1)
                .SetUpdate(true)
                .SetLink(star.gameObject);
        }
    }

    private void StopSparkles()
    {
        foreach (Tween tween in _sparkleTweens) tween?.Kill();
        _sparkleTweens = new Tween[0];
        if (sparkles == null) return;
        foreach (RectTransform star in sparkles)
            if (star != null) star.localScale = Vector3.zero;
    }

    // A random point over the visible text (the stars are children of the text, so its local space is theirs).
    private void PlaceSparkle(RectTransform star)
    {
        Bounds bounds = _text.textBounds;
        if (bounds.size.x <= 0f) return;
        star.localPosition = new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            Random.Range(bounds.min.y, bounds.max.y),
            0f);
    }
}
