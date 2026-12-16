using System;
using UnityEngine;

/// <summary>
/// Art + bố cục world của MỘT level: nền, khung chứa (vali/hộp...), vị trí từng lưới, sprite từng block, ảnh thắng.
/// Builder sinh tự động từ thư mục Assets/_Game/Art/Ingame/&lt;chapter&gt;/L###_&lt;stageId&gt;/ (có chỉnh riêng theo level).
/// Toạ độ world: khung thiết kế 10.8 x 19.2, gốc giữa màn (PPU 100).
/// </summary>
[CreateAssetMenu(menuName = GameInfo.MenuRoot + "/Level Art", fileName = "level_000")]
public class LevelArtSO : ScriptableObject
{
    [Serializable]
    public class GridPlacement
    {
        public string gridId;
        [Tooltip("Tâm world của lưới")]
        public Vector2 center;
    }

    [Serializable]
    public class BlockArt
    {
        public string defId;
        public Sprite sprite;
    }

    [Tooltip("Cấu hình đồ của level (phóng / dịch ảnh từng món). Build tự tạo + gắn, không ghi đè số đã chỉnh.")]
    public LevelItemConfigSO itemConfig;

    public string stageId;
    [Range(0f, 0.08f)] public float gameplayLift;

    [Header("Nền + khung chứa")]
    public Sprite background;
    [Tooltip("Nền 2 mảnh: mảnh dưới, ghép ngay dưới background (cùng bề rộng)")]
    public Sprite backgroundBottom;
    public Sprite container;
    [Tooltip("Phần trước của khung (VD viền có quai) — vẽ ĐÈ lên đồ trên bảng")]
    public Sprite containerFront;
    public Vector2 containerCenter = new Vector2(0f, 2.7f);
    public float containerWidth = 5.75f;
    [Tooltip("Lệch của phần trước so với vị trí căn đáy-giữa khung (world)")]
    public Vector2 containerFrontOffset;

    [Serializable]
    public class Overlay
    {
        public Sprite sprite;
        [Tooltip("Tâm world; cùng tỉ lệ với khung")]
        public Vector2 center;
        [Tooltip("40 = đè lên đồ; < -60 = lót dưới khung (VD thảm)")]
        public int sortingOrder = 40;
        [Tooltip("Nhân thêm vào tỉ lệ khung (ảnh trang trí vẽ ở độ phân giải khác)")]
        public float scale = 1f;
        public float scaleY;
        [Tooltip("> 0: đồ trang trí hiện mờ bằng độ đậm này lúc chơi, hiện rõ 100% khi thắng (WinRevealDecor). 0 = luôn rõ")]
        [Range(0f, 1f)] public float ghostAlpha;
        [Tooltip("Enable the win reveal even if the initial opacity is zero.")]
        public bool revealOnWin;
    }

    [Tooltip("Lớp vẽ đè khác (VD túi lưới trên nắp hộp) — sortingOrder 40 như phần trước")]
    public Overlay[] overlays = new Overlay[0];

    [Header("Lưới (GDD 2.1)")]
    public float cellSize = 1.25f;
    public float cellGap = 0.04f;
    public GridPlacement[] grids = new GridPlacement[0];

    [Header("Block + ảnh thắng")]
    public BlockArt[] blocks = new BlockArt[0];
    public Sprite winPhoto;

    [Tooltip("Đồ trang trí bay vào quanh bàn lúc thắng (art 4_trang_tri_khi_thang). Vị trí do WinSequence tự xếp.")]
    public Sprite[] winDecor = new Sprite[0];

    /// <summary>Một món trang trí gắn cố định vào hộp lúc thắng. Toạ độ / bề rộng tính theo bề ngang hộp (W), gốc = tâm hộp, y lên.</summary>
    [System.Serializable]
    public class FixedDecor
    {
        public Sprite sprite;
        [Tooltip("Tâm món so với tâm hộp, theo bề ngang hộp")]
        public Vector2 pos;
        [Tooltip("Bề rộng món, theo bề ngang hộp")]
        public float width = 0.25f;
        [Tooltip("Góc xoay (độ, dương = ngược chiều kim đồng hồ)")]
        public float rotation;
        [Tooltip("true = đè lên hộp (lớp trước); false = nằm sau hộp, ló ra từ mép sau")]
        public bool front;
        [Tooltip("Thứ tự trong lớp: lớn hơn vẽ trên")]
        public int order;
        [Tooltip("Món treo (thẻ, móc khoá): đung đưa ± bấy nhiêu độ quanh điểm móc. 0 = đứng yên")]
        public float swing;
        [Tooltip("Điểm móc trong ảnh (tỉ lệ từ góc dưới-trái): vòng / dây treo vào quai, khoá")]
        public Vector2 hook = new Vector2(0.5f, 0.95f);
    }

    [Tooltip("Có thì màn thắng dùng bộ này (gắn cố định vào hộp, art 4b_trang_tri_gan_hop + decor_layout.json) thay cho winDecor tự rải.")]
    public FixedDecor[] winDecorFixed = new FixedDecor[0];

    [Tooltip("Include all fixed ending decorations in the completion photo.")]
    public bool frameWinDecor;

    [Tooltip("Hệ số phóng đồ trang trí lúc thắng. Khung có ảnh to (tỉ lệ world/pixel nhỏ) thì tăng lên để món không bị bé.")]
    public float winDecorScale = 1f;

    [Tooltip("Ảnh một ô của lưới (2_khung_chua/khung_o.png). Có thì lát vào từng ô thay cho ô xám mặc định.")]
    public Sprite slotSprite;

    [Tooltip("Dấu hiệu món có tag, VD bông tuyết cho món lạnh (2_khung_chua/tag_badge.png). Hiện ở góc trên-phải món có tag.")]
    public Sprite tagBadge;

    [Tooltip("Hệ số phóng món đồ so với ô. > 1 = đồ to hơn một chút, trông chật kín khung.")]
    public float blockScale = 1f;

    public Sprite GetBlockSprite(string defId)
    {
        foreach (var b in blocks) if (b.defId == defId) return b.sprite;
        return null;
    }

    public bool TryGetGridCenter(string gridId, out Vector2 center)
    {
        foreach (var g in grids)
        {
            if (g.gridId == gridId) { center = g.center; return true; }
        }
        center = default;
        return false;
    }
}
