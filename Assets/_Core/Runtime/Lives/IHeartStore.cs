using System.Collections.Generic;

/// <summary>Dữ liệu mà HeartManager cần. Game implement bằng dữ liệu người chơi của mình.</summary>
public interface IHeartStore
{
    /// <summary>Dữ liệu đã load xong chưa.</summary>
    bool IsReady { get; }
    int CurrentHeart { get; set; }
    int MaxHeart { get; }
    /// <summary>Thời điểm hồi từng mạng đang chờ (DateTime.ToString()).</summary>
    List<string> HeartExpires { get; }
    /// <summary>Hết hạn mạng vô hạn (DateTime.ToString(), rỗng = không có).</summary>
    string UnlimitedLivesExpire { get; set; }
    /// <summary>Vàng hiện có, dùng để kiểm tra RefillHeartsWithGold.</summary>
    int Gold { get; }
    void Save();
}
