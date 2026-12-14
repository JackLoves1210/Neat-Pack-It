using UnityEngine;

/// <summary>
/// Chỗ DUY NHẤT nối core (Assets/_Core) với game. Chạy trước mọi Awake (BeforeSceneLoad).
/// Core chỉ gọi qua interface trong CoreServices; adapter phải chịu được lúc DataManager chưa load.
/// </summary>
public static class GameCoreBindings
{
    /// <summary>
    /// Có popup (UICanvas tính là overlay) đang mở hoặc BlockUI đang chặn -> khoá input gameplay.
    /// Tính trực tiếp mỗi lần hỏi (không cache theo event Opened/Closed: dễ kẹt giá trị cũ khi chuyển scene).
    /// </summary>
    public static bool IsInputLocked => UIManager.Ins != null && UIManager.Ins.HasOpenedOverlay();

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Install()
    {
        CoreServices.Settings = new DataManagerUserSettings();
        CoreServices.UIAudio = new SoundManagerUIAudio();
    }

#if UNITY_ANDROID
    /// <summary>
    /// Không bao giờ được gọi. Chỉ để Unity thấy code có dùng Handheld.Vibrate và tự thêm quyền
    /// android.permission.VIBRATE vào APK. NiceVibrations (VibrationManager) gọi rung qua Java nên Unity không tự nhận ra;
    /// thiếu quyền thì mỗi lần rung ném SecurityException và cắt ngang thao tác kéo/thả (món không snap).
    /// </summary>
    public static void KeepVibratePermission() => Handheld.Vibrate();
#endif

    #region Adapters

    sealed class DataManagerUserSettings : IUserSettings
    {
        static PlayerData Data => DataManager.Ins != null ? DataManager.Ins.playerData : null;

        public bool IsMusicOn
        {
            get => Data == null || Data.isMusicOn;
            set { if (Data != null) Data.isMusicOn = value; }
        }

        public bool IsSoundOn
        {
            get => Data == null || Data.isSoundOn;
            set { if (Data != null) Data.isSoundOn = value; }
        }

        public bool IsVibrateOn
        {
            get => Data == null || Data.isVibrateOn;
            set { if (Data != null) Data.isVibrateOn = value; }
        }
    }

    sealed class SoundManagerUIAudio : IUIAudio
    {
        public void Play(UISound sound)
        {
            if (SoundManager.Ins == null) return;
            switch (sound)
            {
                case UISound.Click: SoundManager.Ins.ClickUI(); break;
                case UISound.RewardCollect:
                case UISound.CoinLand: SoundManager.Ins.PlaySFX(SFXType.Coin); break;
            }
        }
    }

    #endregion
}
