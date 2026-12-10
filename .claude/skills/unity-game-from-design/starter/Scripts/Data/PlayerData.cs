using System;

/// <summary>
/// Dữ liệu lưu của người chơi (JSON qua SaveDataManagerBase, key GameInfo.SaveKey).
/// Field mới phải có giá trị mặc định an toàn: save cũ không có field thì JsonUtility để mặc định C#.
/// </summary>
[Serializable]
public class PlayerData
{
    public bool isNew = true;
    public bool isMusicOn = true;
    public bool isSoundOn = true;
    public bool isVibrateOn = true;

    /// <summary>Level đang chơi, tính từ 0 (hiển thị "Level 1" = 0). Tăng mãi, LevelManager tự loop.</summary>
    public int currentLevelIndex;
    public int coinAmount;
    public string firstOpenDateTimeStr = "";
}
