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

    /// <summary>Đã xong hướng dẫn chơi ở Level 1 (thắng Level 1 lần đầu). Save cũ không có field -> false.</summary>
    public bool tutorialDone;

    /// <summary>Phiên bản cấu trúc save. Save cũ không có field này -> 0 (sao lưu theo index, xem LevelManager.EnsureSave).</summary>
    public int saveVersion;
    public const int CurrentSaveVersion = 2;

    /// <summary>Tiến trình: level cao nhất đã mở, tính từ 0 theo THỨ TỰ CHƠI (hiển thị "Level 1" = 0).</summary>
    public int currentLevelIndex;

    /// <summary>stageId của level đang mở cao nhất ("" = đã hết nội dung). Thứ tự chơi đổi / chèn level mới thì
    /// currentLevelIndex được tính lại từ đây.</summary>
    public string progressStageId = "";
    public int coinAmount;
    public string firstOpenDateTimeStr = "";

    /// <summary>CŨ (saveVersion 0): sao theo index file. Chỉ còn để đọc save cũ rồi chuyển sang stageStars.</summary>
    public List<int> levelStars = new List<int>();

    /// <summary>Số sao (1–3) tốt nhất của từng level đã thắng, khoá theo stageId.</summary>
    public List<StageStar> stageStars = new List<StageStar>();
}

[Serializable]
public class StageStar
{
    public string stageId;
    public int stars;
}
