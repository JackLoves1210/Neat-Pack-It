using TMPro;
using UnityEngine;

/// <summary>
/// The look of gold text in one place: font, TMP material preset, gradient and shine.
/// Every <see cref="TMPGoldShine"/> without its own style uses <see cref="Default"/> (Resources/GoldTextStyle),
/// so a text only needs the component to turn gold.
/// </summary>
[CreateAssetMenu(fileName = "GoldTextStyle", menuName = "Pixel Frenzy/Gold Text Style")]
public class GoldTextStyle : ScriptableObject
{
    const string DefaultPath = "GoldTextStyle";

    [Header("Font")]
    [Tooltip("Font used while the text is gold. Empty keeps the text's own font.")]
    public TMP_FontAsset font;
    [Tooltip("Material preset of that font (outline, underlay). Empty uses the font's default material.")]
    public Material material;

    [Header("Gold gradient")]
    public Color topColor = new Color(1f, 0.949f, 0.659f, 1f);
    public Color bottomColor = new Color(1f, 0.702f, 0f, 1f);

    [Header("Shine sweep")]
    public Color shineColor = Color.white;
    [Tooltip("Half width of the light band, in text units.")]
    [Min(1f)] public float shineWidth = 30f;
    [Tooltip("How much the band leans: 0 is vertical, 1 is 45 degrees.")]
    [Range(-2f, 2f)] public float shineSlant = 0.5f;
    [Range(0f, 1f)] public float shineStrength = 0.85f;
    [Min(0.05f)] public float sweepDuration = 0.6f;
    [Tooltip("Pause between two sweeps.")]
    [Min(0f)] public float pauseDuration = 1.5f;

    static GoldTextStyle _default;
    static GoldTextStyle _fallback;

    /// <summary>Resources/GoldTextStyle, or built-in values when that asset is missing.</summary>
    public static GoldTextStyle Default
    {
        get
        {
            if (_default == null) _default = Resources.Load<GoldTextStyle>(DefaultPath);
            if (_default != null) return _default;
            if (_fallback == null)
            {
                _fallback = CreateInstance<GoldTextStyle>();
                _fallback.hideFlags = HideFlags.HideAndDontSave;
            }
            return _fallback;
        }
    }

    /// <summary>Raised when the asset is edited in the Inspector, so gold texts repaint at once.</summary>
    public static event System.Action<GoldTextStyle> Changed;
    void OnValidate() => Changed?.Invoke(this);
}
