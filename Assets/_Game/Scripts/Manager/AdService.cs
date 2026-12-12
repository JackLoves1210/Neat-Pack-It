using System;
using UnityEngine;

/// <summary>
/// Chỗ gọi quảng cáo. Game chưa gắn SDK: ShowRewarded coi như xem xong và trả thưởng ngay.
/// Gắn SDK thì chỉ sửa trong hàm này (gọi onDone(true) khi người chơi xem hết, false khi bỏ / lỗi).
/// </summary>
public static class AdService
{
    public static void ShowRewarded(string placement, Action<bool> onDone)
    {
        Debug.Log($"[AdService] Rewarded '{placement}': chưa có SDK, coi như đã xem xong.");
        onDone?.Invoke(true);
    }

    /// <summary>Từ level số mấy (1 = level đầu) thì thắng xong bấm Next sẽ có "Ads break" + quảng cáo xen kẽ.</summary>
    public const int InterstitialFromLevel = 1;

    /// <summary>Vừa thắng level <paramref name="levelIndex"/> (0-based): lần vào level kế tiếp có quảng cáo xen kẽ không.</summary>
    public static bool InterstitialDue(int levelIndex) => levelIndex + 1 >= InterstitialFromLevel;

    /// <summary>Quảng cáo xen kẽ; ScreenWipe gọi sau màn "Ads break!". Chưa có SDK: coi như đã đóng quảng cáo ngay.</summary>
    public static void ShowInterstitial(string placement, Action onDone)
    {
        Debug.Log($"[AdService] Interstitial '{placement}': chưa có SDK, bỏ qua.");
        onDone?.Invoke();
    }
}
