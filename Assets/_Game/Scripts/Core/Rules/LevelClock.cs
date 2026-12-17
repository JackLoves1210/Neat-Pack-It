using System;

/// <summary>
/// Đồng hồ ván chơi + sao (GDD 2.4) — C# thuần, dùng chung với simulator.
/// Bắt đầu 3 sao; tỉ lệ thời gian còn lại tụt dưới mỗi mốc (mặc định 0.66, 0.33) thì mất 1 sao, tối thiểu 1.
/// => 180s: xong trước ~61s = 3 sao, trước ~121s = 2 sao, còn lại = 1 sao. Hết giờ = thua ("out_of_time").
/// </summary>
public class LevelClock
{
    public const int MaxStars = 3;

    public float Duration { get; private set; }
    public float Remaining { get; private set; }
    public float[] Milestones { get; private set; } = new float[0];

    public float RemainingRatio => Duration > 0f ? Math.Min(1f, Remaining / Duration) : 0f;
    public bool IsTimeUp => Remaining <= 0f;

    public int Stars
    {
        get
        {
            int stars = MaxStars;
            float ratio = RemainingRatio;
            foreach (float m in Milestones)
            {
                if (ratio < m) stars = Math.Max(1, stars - 1);
            }
            return stars;
        }
    }

    public void Reset(float duration, float[] milestones)
    {
        Duration = Math.Max(1f, duration);
        Remaining = Duration;
        Milestones = milestones ?? new float[0];
    }

    /// <summary>Trừ thời gian; trả true đúng một lần lúc vừa hết giờ.</summary>
    public bool Tick(float deltaSeconds)
    {
        if (IsTimeUp) return false;
        Remaining = Math.Max(0f, Remaining - deltaSeconds);
        return IsTimeUp;
    }

    public bool TryResumeAfterTimeout(float seconds)
    {
        if (!IsTimeUp || Duration <= 0f || seconds <= 0f) return false;
        Remaining = seconds;
        return true;
    }
}
