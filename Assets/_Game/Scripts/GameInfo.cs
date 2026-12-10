/// <summary>
/// Thông tin riêng của game. MenuRoot dùng trong [MenuItem] nên phải là const.
/// </summary>
public static class GameInfo
{
    public const string Name = "Neat Pack";
    public const string MenuRoot = "MakeItFit";
    public const string SaveKey = "MAKEITFIT_PLAYER_DATA";

    /// <summary>Độ phân giải thiết kế (portrait).</summary>
    public const float RefWidth = 1080f;
    public const float RefHeight = 1920f;
    public const bool IsPortrait = true;
}
