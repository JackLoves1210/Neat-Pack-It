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
}
