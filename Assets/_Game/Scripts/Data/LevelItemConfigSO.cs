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
        [Tooltip("Phóng riêng ảnh món, nhân thêm sau khi khớp ô (chiều ngang, và cả chiều dọc khi scaleY = 0). 1 = như cũ")]
        public float scale = 1f;
        [Tooltip("Phóng chiều dọc riêng. 0 = bằng scale (phóng đều)")]
        public float scaleY;
        [Tooltip("Dịch ảnh món theo cỡ một ô (x phải, y lên)")]
        public Vector2 offset;

        /// <summary>Scale chiều dọc thật (scaleY = 0 thì bằng scale).</summary>
        public float ScaleY => scaleY > 0f ? scaleY : (scale > 0f ? scale : 1f);

        public bool IsDefault => (scale <= 0f || Mathf.Approximately(scale, 1f)) && Mathf.Approximately(ScaleY, scale > 0f ? scale : 1f)
                                 && offset == Vector2.zero;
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
