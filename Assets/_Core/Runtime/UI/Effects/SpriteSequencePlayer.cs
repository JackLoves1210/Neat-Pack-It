using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class SpriteSequencePlayer : MonoBehaviour
{
    [SerializeField] private Sprite[] _frames;
    [SerializeField] private float _framesPerSecond = 24f;
    [SerializeField] private float _speed = 1f;
    [SerializeField] private float _scale = 1f;
    [SerializeField] private float _scaleSpeed = 8f;
    [SerializeField] private float _fadeOutDuration = 0.2f;
    [SerializeField] private bool _loop = true;
    [SerializeField] private bool _playOnEnable = true;
    [SerializeField] private bool _disableRendererWhenFinished;

    private SpriteRenderer _spriteRenderer;
    private Image _image;
    private Tween _scaleTween;
    private Tween _fadeTween;
    private float _elapsed;
    private int _index;
    private bool _playing;

    public bool IsPlaying => _playing;

    public float Duration
    {
        get
        {
            if (_frames == null || _frames.Length == 0)
            {
                return 0f;
            }

            float framesPerSecond = Mathf.Max(1f, _framesPerSecond * Mathf.Max(0f, _speed));
            return _frames.Length / framesPerSecond;
        }
    }

    public float DurationWithFade => Duration + Mathf.Max(0f, _fadeOutDuration);

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _image = GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (_playOnEnable)
            Play();
    }

    private void OnDisable()
    {
        KillTweens();
        _playing = false;
    }

    public void PlayOnce(float targetScale = -1f)
    {
        _loop = false;
        Play();
        if (targetScale >= 0f)
        {
            PlayScale(targetScale);
        }
    }

    public void Play()
    {
        if (_frames == null || _frames.Length == 0)
            return;

        KillFadeTween();
        SetAlpha(1f);
        _elapsed = 0f;
        _index = 0;
        _playing = true;
        SetVisible(true);
        ApplyFrame(_frames[0]);
        PlayScale(_scale);
    }

    public void Stop()
    {
        _playing = false;
        KillTweens();
        if (_disableRendererWhenFinished)
            SetVisible(false);
    }

    private void Update()
    {
        if (!_playing || _frames == null || _frames.Length == 0)
            return;

        float framesPerSecond = Mathf.Max(1f, _framesPerSecond * Mathf.Max(0f, _speed));
        _elapsed += Time.unscaledDeltaTime;
        int targetIndex = Mathf.FloorToInt(_elapsed * framesPerSecond);

        if (_loop)
        {
            targetIndex %= _frames.Length;
        }
        else if (targetIndex >= _frames.Length)
        {
            ApplyFrame(_frames[_frames.Length - 1]);
            FadeOutThenStop();
            return;
        }

        if (targetIndex == _index)
            return;

        _index = targetIndex;
        ApplyFrame(_frames[_index]);
    }

    private void ApplyFrame(Sprite sprite)
    {
        if (_spriteRenderer != null)
            _spriteRenderer.sprite = sprite;

        if (_image != null)
            _image.sprite = sprite;
    }

    private void SetVisible(bool visible)
    {
        if (_spriteRenderer != null)
            _spriteRenderer.enabled = visible;

        if (_image != null)
            _image.enabled = visible;
    }

    private void PlayScale(float targetScale)
    {
        KillScaleTween();

        targetScale = Mathf.Max(0f, targetScale);
        if (_scaleSpeed <= 0f)
        {
            transform.localScale = Vector3.one * targetScale;
            return;
        }

        transform.localScale = Vector3.zero;
        float duration = 1f / _scaleSpeed;
        _scaleTween = transform
            .DOScale(targetScale, duration)
            .SetEase(Ease.OutBack)
            .SetUpdate(true);
    }

    private void FadeOutThenStop()
    {
        _playing = false;
        KillScaleTween();
        KillFadeTween();

        float fadeDuration = Mathf.Max(0f, _fadeOutDuration);
        if (fadeDuration <= 0f)
        {
            Stop();
            return;
        }

        Sequence fadeSequence = DOTween.Sequence().SetUpdate(true);
        if (_spriteRenderer != null)
        {
            fadeSequence.Join(_spriteRenderer.DOFade(0f, fadeDuration));
        }

        if (_image != null)
        {
            fadeSequence.Join(_image.DOFade(0f, fadeDuration));
        }

        if (fadeSequence.Duration() <= 0f)
        {
            Stop();
            return;
        }

        _fadeTween = fadeSequence
            .OnComplete(Stop)
            .OnKill(() => _fadeTween = null);
    }

    private void SetAlpha(float alpha)
    {
        if (_spriteRenderer != null)
        {
            Color color = _spriteRenderer.color;
            color.a = alpha;
            _spriteRenderer.color = color;
        }

        if (_image != null)
        {
            Color color = _image.color;
            color.a = alpha;
            _image.color = color;
        }
    }

    private void KillTweens()
    {
        KillScaleTween();
        KillFadeTween();
    }

    private void KillScaleTween()
    {
        _scaleTween?.Kill();
        _scaleTween = null;
    }

    private void KillFadeTween()
    {
        _fadeTween?.Kill();
        _fadeTween = null;
    }

    private void OnDestroy()
    {
        KillTweens();
    }
}
