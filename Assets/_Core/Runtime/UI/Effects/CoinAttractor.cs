using UnityEngine;

public class CoinAttractor : MonoBehaviour
{
    public void OnParticleFinish()
    {
        VibrationManager.Ins.Vibrate();
        CoreServices.UIAudio.Play(UISound.CoinLand);
        Debug.LogError("OnParticleFinish");
    }
}