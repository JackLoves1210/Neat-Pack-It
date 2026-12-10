using MoreMountains.NiceVibrations;

public static class VibrationExtensions
{
    public static HapticTypes ToHapticType(this VibrationType vibrationType)
    {
        return (HapticTypes)(int)vibrationType;
    }
}