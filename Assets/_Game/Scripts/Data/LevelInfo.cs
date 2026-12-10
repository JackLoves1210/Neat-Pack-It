using System;

/// <summary>
/// Thông tin hiển thị của một stage (Home, popup LevelInfo, popup Win). Builder điền từ Design/merge_book.md
/// (tiêu đề "## L1 · suitcase-a — "Weekend Escape" (Suitcase)"). Caption/hashtag chưa có nguồn -> builder sinh mặc định.
/// </summary>
[Serializable]
public class LevelInfo
{
    public string stageId;     // VD "suitcase-a"
    public string title;       // VD "Weekend Escape"
    public string theme;       // VD "Suitcase" (= tên chapter)
    public string description; // InfoText trên popup LevelInfo
    public string winCaption;  // caption kiểu mạng xã hội trên popup Win
    public string winHashtags; // VD "#WeekendEscape"
}
