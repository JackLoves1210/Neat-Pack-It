using UnityEngine;

/// <summary>
/// Cấu hình đồ trong một level: phóng / dịch riêng ảnh từng món (chỉ ảnh, ô logic và luật không đổi).
/// Mỗi level một file ScriptableObjects/LevelItems/level_###.asset. Build Game tạo file, thêm món mới, giữ nguyên số đã chỉnh.
/// Sửa trong Inspector, hoặc lúc Play bằng MakeItFit/Item Art Editor.
/// </summary>
[CreateAssetMenu(menuName = "Neat Pack/Level Item Config", fileName = "level_000")]
public class LevelItemConfigSO : ScriptableObject
{
    [System.Serializable]
    public class Item
    {
        [Tooltip("Id món trong level json")]
        public string defId;
        [Tooltip("Ảnh món (chỉ để xem, Build tự điền)")]
        public Sprite sprite;
        [Tooltip("Phóng riêng ảnh món, nhân thêm sau khi khớp ô. 1 = như cũ")]
        public float scale = 1f;
        [Tooltip("Dịch ảnh món theo cỡ một ô (x phải, y lên)")]
        public Vector2 offset;

        public bool IsDefault => (scale <= 0f || Mathf.Approximately(scale, 1f)) && offset == Vector2.zero;
    }

    [Header("Đồng hồ")]
    [Tooltip("Thời gian chơi level này (giây). 0 = dùng số chung GameConfig.timeToWin")]
    [Min(0f)] public float timeToWin;

    [Header("Đồ trong level")]
    public Item[] items = new Item[0];

    public Item Get(string defId)
    {
        if (items == null) return null;
        foreach (var it in items) if (it != null && it.defId == defId) return it;
        return null;
    }
}
