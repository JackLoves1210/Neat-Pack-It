using AssetKits.ParticleImage;
using DG.Tweening;
using System;
using UnityEngine;

public class ParticleImagePlayer : MonoBehaviour
{
    [SerializeField] RectTransform iconRect;
    [SerializeField] ParticleImage particle;
    [SerializeField] RectTransform particleRect;

    public void Collect(Action onReceiveReward, Action onComplete, RectTransform sourceRect = null)
    {
        CoreServices.UIAudio.Play(UISound.RewardCollect);
        particle.onFirstParticleFinish.RemoveAllListeners();
        particle.onFirstParticleFinish.AddListener(() =>
        {
            onReceiveReward?.Invoke();
        });
        particle.onLastParticleFinish.RemoveAllListeners();
        particle.onLastParticleFinish.AddListener(() =>
        {
            DOVirtual.DelayedCall(0.65f , ()=> onComplete());
          // onComplete?.Invoke();
        });
        var spawnRect = sourceRect != null ? sourceRect : iconRect;
        particleRect.position = spawnRect.position;
        particle.Play();
    }
}
