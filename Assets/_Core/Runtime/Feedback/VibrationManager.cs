using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using MoreMountains.NiceVibrations;

public enum VibrationType { Selection, Success, Warning, Failure, LightImpact, MediumImpact, HeavyImpact, RigidImpact, SoftImpact, None }
public class VibrationManager : Singleton<VibrationManager>
{
    public const float MoveBlocksInterval = 0.0425f;

    bool blockVibrating = false;

    public void Init()
    {
        SetHapticsActive();
    }

    public void ToggleVibration()
    {
        CoreServices.Settings.IsVibrateOn = !CoreServices.Settings.IsVibrateOn;
        SetHapticsActive();
    }

    void SetHapticsActive()
    {
        MMVibrationManager.SetHapticsActive(CoreServices.Settings.IsVibrateOn);
    }

    public void Vibrate(VibrationType type = VibrationType.MediumImpact)
    {
        if (CoreServices.Settings.IsVibrateOn)
        {
            MMVibrationManager.Haptic(type.ToHapticType());
        }
    }

    public void VibrateBlock(VibrationType type = VibrationType.MediumImpact)
    {
        if (blockVibrating) return;

        blockVibrating = true;

        this.Invoke(MoveBlocksInterval * 1.5f, () =>
        {
            blockVibrating = false;
        });

        if (CoreServices.Settings.IsVibrateOn)
        {
            MMVibrationManager.Haptic(type.ToHapticType());
        }
    }
}
