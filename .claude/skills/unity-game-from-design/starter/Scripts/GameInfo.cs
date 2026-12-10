/// <summary>
/// Thông tin riêng của game. Đổi ở đây khi bắt đầu game mới (skill unity-game-from-design bước 5).
/// MenuRoot dùng trong [MenuItem] nên phải là const.
/// </summary>
public static class GameInfo
{
    public const string Name = "MyGame";
    public const string MenuRoot = "MyGame";
    public const string SaveKey = "MYGAME_PLAYER_DATA";

    /// <summary>Độ phân giải thiết kế (portrait). Đổi sang 1920x1080 nếu game ngang.</summary>
    public const float RefWidth = 1080f;
    public const float RefHeight = 1920f;
    public const bool IsPortrait = true;
}
