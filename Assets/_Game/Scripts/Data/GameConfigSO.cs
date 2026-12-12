using UnityEngine;

/// <summary>
/// Mọi số liệu thiết kế + dữ liệu level của game (một asset, builder tạo nếu chưa có).
/// Tooltip ghi tên hằng số gốc trong GDD để tra cứu.
/// </summary>
[CreateAssetMenu(menuName = GameInfo.MenuRoot + "/Game Config", fileName = "GameConfig")]
public class GameConfigSO : ScriptableObject
{
    [Header("Thưởng")]
    [Tooltip("Coin nhận khi thắng một level (GDD chưa nêu — giả định)")]
    public int winCoin = 10;

    [Header("Đồng hồ (GDD 2.4)")]
    [Tooltip("GameplayController._defaultTimeToWin")]
    public float timeToWin = 180f;

    [Tooltip("_starMilestones: tỉ lệ thời gian CÒN LẠI; tụt dưới mỗi mốc thì mất 1 sao (tối thiểu 1)")]
    public float[] starMilestones = { 0.66f, 0.33f };

    [Header("Meta (GDD 2.6)")]
    [Tooltip("Số level TỐI ĐA mỗi chapter = số thẻ trên trang Home (builder đặt theo HomeCardsPerPage)")]
    public int levelsPerChapter = 6;

    [Tooltip("Chapter theo thứ tự chơi (mỗi chapter một theme, tối đa levelsPerChapter level). Builder đồng bộ từ Design/chapters.json.")]
    public ChapterInfo[] chapters = new ChapterInfo[0];

    [Tooltip("Thứ tự chơi: [vị trí chơi] = index file (level_001.json -> 0). Trống = chơi theo số file. Builder đồng bộ từ Design/chapters.json.")]
    public int[] playOrder = new int[0];

    [Tooltip("Thông tin stage theo index FILE (level_001 -> [0]). Builder đồng bộ từ Design/merge_book.md.")]
    public LevelInfo[] levelInfos = new LevelInfo[0];

    [Header("Level")]
    [Tooltip("Level JSON theo index (level_001.json -> [0]). Chỗ trống = level chưa làm dữ liệu. Builder đồng bộ.")]
    public TextAsset[] levels = new TextAsset[0];

    [Tooltip("Art + bố cục theo index, song song với levels. Builder sinh từ Art/Ingame.")]
    public LevelArtSO[] levelArts = new LevelArtSO[0];

    [Tooltip("Ảnh thẻ level ở Home theo index (thumb_###.png). Chỗ trống = dùng ảnh mặc định. Builder đồng bộ.")]
    public Sprite[] levelThumbs = new Sprite[0];

    [Header("Màu nền camera")]
    public Color backgroundColor = new Color(0.97f, 0.80f, 0.70f);
}

/// <summary>Một chapter trên Home: các level liên tiếp [firstIndex, firstIndex + count) trong thứ tự chơi.</summary>
[System.Serializable]
public class ChapterInfo
{
    public string id;       // VD "suitcase", "picnic1"
    public string title;    // VD "Suitcase" — hiện trên ruy băng Home
    public int firstIndex;  // vị trí chơi của level đầu chapter
    public int count;       // số level hiện có (1..levelsPerChapter)
}
