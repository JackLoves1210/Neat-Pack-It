using System;
using System.Collections.Generic;

/// <summary>
/// Dữ liệu lưu của người chơi (JSON qua SaveDataManagerBase, key GameInfo.SaveKey).
/// Field mới phải có giá trị mặc định an toàn: save cũ không có field thì JsonUtility để mặc định.
/// </summary>
[Serializable]
public class PlayerData
{
    public bool isNew = true;
    public bool isMusicOn = true;
    public bool isSoundOn = true;
    public bool isVibrateOn = true;

    /// <summary>Tiến trình: level cao nhất đã mở, tính từ 0 (hiển thị "Level 1" = 0).</summary>
    public int currentLevelIndex;
    public int coinAmount;
    public string firstOpenDateTimeStr = "";

    /// <summary>Số sao (1–3) tốt nhất của từng level đã thắng, index = level index. 0 = chưa thắng.</summary>
    public List<int> levelStars = new List<int>();
}
