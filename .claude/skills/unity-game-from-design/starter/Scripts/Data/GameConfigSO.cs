using UnityEngine;

/// <summary>
/// Mọi số liệu thiết kế + tham chiếu art của game nằm ở đây (một asset, builder tạo nếu chưa có).
/// Thêm field theo bản thiết kế; ghi tên hằng số gốc trong GDD vào [Tooltip] để tra cứu.
/// </summary>
[CreateAssetMenu(menuName = GameInfo.MenuRoot + "/Game Config", fileName = "GameConfig")]
public class GameConfigSO : ScriptableObject
{
    [Header("Thưởng")]
    [Tooltip("Coin nhận khi thắng một level")]
    public int winCoin = 10;

    [Header("Level")]
    [Tooltip("Hết level thì quay lại level này (index từ 0). Level đầu thường là tutorial nên không loop về 0.")]
    public int loopFromLevelIndex = 0;

    [Tooltip("Level dạng JSON (TextAsset), thứ tự = thứ tự chơi. Để trống nếu game không có level.")]
    public TextAsset[] levels = new TextAsset[0];

    [Header("Màu nền camera")]
    public Color backgroundColor = new Color(0.12f, 0.14f, 0.2f);
}
