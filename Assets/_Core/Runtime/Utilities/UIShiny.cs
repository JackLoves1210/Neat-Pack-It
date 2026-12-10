using Coffee.UIEffects;
using UnityEngine;
using UnityEngine.UI;

[ExecuteAlways]
[DisallowMultipleComponent]
public class UIShiny : MonoBehaviour
{
    [Header("Target:")]
    public Graphic target;

    [Header("Look:")]
    public Texture gradientTexture;
    [Range(0f, 1f)] public float width = 0.15f;
    [Range(0f, 1f)] public float softness = 0.6f;
    [Range(0f, 360f)] public float rotation = 135f;
    public Color color = new Color(0.6f, 0.6f, 0.6f, 1f);
    public bool glow = false;

    [Header("Timing:")]
    [Min(0.05f)] public float duration = 0.8f;
    [Min(0f)] public float interval = 2f;
    [Min(0f)] public float delay = 0f;
    public bool loop = true;
    public bool playOnEnable = true;
    public bool unscaledTime = true;

    UIEffect _effect;
    UIEffectTweener _tweener;

    static Texture2D _defaultGradient;

    static Texture2D DefaultGradient
    {
        get
        {
            if (_defaultGradient != null)
            {
                return _defaultGradient;
            }

            const int size = 256;
            _defaultGradient = new Texture2D(size, 1, TextureFormat.RGBA32, false, true)
            {
                name = "UIShiny_DefaultGradient",
                wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear,
                hideFlags = HideFlags.DontSave
            };

            Color32[] pixels = new Color32[size];
            for (int i = 0; i < size; i++)
            {
                pixels[i] = new Color32(255, 255, 255, (byte)(i * 255 / (size - 1)));
            }

            _defaultGradient.SetPixels32(pixels);
            _defaultGradient.Apply(false, true);
            return _defaultGradient;
        }
    }

    const string PackageGradientGuid = "944c3fa29663042a1bdc35546c2eda58";

    void Reset()
    {
        target = GetComponent<Graphic>();
        AssignPackageGradient();
    }

    void AssignPackageGradient()
    {
#if UNITY_EDITOR
        if (gradientTexture != null)
        {
            return;
        }

        string path = UnityEditor.AssetDatabase.GUIDToAssetPath(PackageGradientGuid);
        if (!string.IsNullOrEmpty(path))
        {
            gradientTexture = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture>(path);
        }
#endif
    }

    void OnEnable()
    {
        AssignPackageGradient();
        EnsureComponents();
        Apply();
    }

    void OnValidate()
    {
        if (ResolveComponents())
        {
            Apply();
        }
    }

    public void Play()
    {
        if (EnsureComponents())
        {
            _tweener.Play(true);
        }
    }

    public void PlayOnce()
    {
        if (!EnsureComponents())
        {
            return;
        }

        _tweener.wrapMode = UIEffectTweener.WrapMode.Once;
        _tweener.Play(true);
    }

    public void Stop()
    {
        if (!ResolveComponents())
        {
            return;
        }

        _tweener.Stop();
        _effect.transitionRate = 0f;
    }

    public void Apply()
    {
        if (!ResolveComponents())
        {
            return;
        }

        _effect.transitionFilter = TransitionFilter.Shiny;
        _effect.transitionTexture = gradientTexture != null ? gradientTexture : DefaultGradient;
        _effect.transitionKeepAspectRatio = true;
        _effect.transitionColorFilter = ColorFilter.MultiplyAdditive;
        _effect.transitionWidth = width;
        _effect.transitionSoftness = softness;
        _effect.transitionRotation = rotation;
        _effect.transitionColor = color;
        _effect.transitionColorGlow = glow;

        _tweener.cullingMask = UIEffectTweener.CullingMask.Transition;
        _tweener.duration = duration;
        _tweener.interval = interval;
        _tweener.delay = delay;
        _tweener.wrapMode = loop ? UIEffectTweener.WrapMode.Loop : UIEffectTweener.WrapMode.Once;
        _tweener.updateMode = unscaledTime ? UIEffectTweener.UpdateMode.Unscaled : UIEffectTweener.UpdateMode.Normal;
        _tweener.playOnEnable = playOnEnable ? UIEffectTweener.PlayOnEnable.Forward : UIEffectTweener.PlayOnEnable.None;
        _tweener.resetTimeOnEnable = true;
    }

    Graphic ResolveTarget()
    {
        if (target == null)
        {
            target = GetComponent<Graphic>();
        }

        return target;
    }

    bool ResolveComponents()
    {
        Graphic graphic = ResolveTarget();
        if (graphic == null)
        {
            return false;
        }

        if (_effect == null || _effect.gameObject != graphic.gameObject)
        {
            _effect = graphic.GetComponent<UIEffect>();
        }

        if (_tweener == null || _tweener.gameObject != graphic.gameObject)
        {
            _tweener = graphic.GetComponent<UIEffectTweener>();
        }

        return _effect != null && _tweener != null;
    }

    bool EnsureComponents()
    {
        Graphic graphic = ResolveTarget();
        if (graphic == null)
        {
            Debug.LogWarning("[UIShiny] Chưa có target Graphic/Image.", this);
            return false;
        }

        if (graphic.GetComponent<UIEffect>() == null)
        {
            graphic.gameObject.AddComponent<UIEffect>();
        }

        if (graphic.GetComponent<UIEffectTweener>() == null)
        {
            graphic.gameObject.AddComponent<UIEffectTweener>();
        }

        return ResolveComponents();
    }
}
