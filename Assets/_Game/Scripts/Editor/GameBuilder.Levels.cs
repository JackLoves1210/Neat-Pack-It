using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>
/// Builder — dữ liệu level:
///   - GameConfig.levels   : level_###.json đặt đúng index (### - 1); thiếu số nào thì chỗ đó để trống.
///   - GameConfig.levelArts: LevelArtSO sinh cho mỗi level có JSON, từ thư mục Art/Ingame/&lt;chapter&gt;/L###_&lt;stageId&gt;/
///       1_nen (nền) · 2_khung_chua (khung; file "*_top*" = phần trước vẽ đè đồ) · 5/6/7 (sprite block theo defId)
///       · 8_anh_thang_that/&lt;stageId&gt;.png (ảnh thắng).
///     Bố cục world: mặc định 1 bảng ở trên + khay 4xN ở dưới; level có số đo riêng thì ghi trong LayoutOverrides.
///     Asset LevelArt do builder sinh lại mỗi lần build — chỉnh bố cục ở đây, không chỉnh tay asset.
/// </summary>
public static partial class GameBuilder
{
    const string LevelArtDir = ConfigDir + "/LevelArt";
    const string IngameArtDir = ArtDir + "/Ingame";

    const float LevelCellSize = 1.25f;
    const float LevelCellGap = 0.04f;
    /// <summary>Tên file ảnh một ô trong 2_khung_chua (không phải khung chứa).</summary>
    const string SlotArtName = "khung_o";
    const string TagBadgeArtName = "tag_badge";
    static readonly Vector2 DefaultTrayCenter = new Vector2(0f, -4.3f);
    const float DefaultBoardCenterY = 3.18f;

    /// <summary>
    /// Số đo riêng theo stage, tính bằng PIXEL của ảnh khung (gốc = tâm ảnh, y hướng lên):
    ///   cellPx    = khoảng cách 1 ô trên ảnh (bước ô = cellSize + cellGap) -> quyết định tỉ lệ khung;
    ///   grids     = tâm lòng chứa ứng với từng lưới bảng;
    ///   frontPx   = lệch phần trước (_top) so với vị trí căn đáy-giữa.
    /// containerCenter = tâm khung trong world.
    /// </summary>
    class LayoutOverride
    {
        public Vector2 containerCenter;
        public float cellPx;
        public Dictionary<string, Vector2> grids = new Dictionary<string, Vector2>();
        public Vector2 frontPx;
        /// <summary>0 = mặc định LevelCellSize. Khung cao/to thì giảm để vừa màn hình.</summary>
        public float cellSize;
        /// <summary>null = DefaultTrayCenter.</summary>
        public Vector2? trayCenter;
        /// <summary>Lớp đè thêm: tên file trong 2_khung_chua -> tâm pixel (gốc = tâm khung, y lên).</summary>
        // Các lớp ảnh: tên file -> tâm pixel (x, y) [, z = hệ số co giãn, 0 = 1]. Tên có hậu tố "#n" để dùng 1 ảnh nhiều lần.
        public Dictionary<string, Vector3> overlays = new Dictionary<string, Vector3>();
        /// <summary>Lớp lót DƯỚI khung (thảm...): tên file trong 2_khung_chua -> tâm pixel.</summary>
        public Dictionary<string, Vector3> underlays = new Dictionary<string, Vector3>();
        /// <summary>Đồ trang trí nằm cố định trên bảng (ô inactive): tên file trong 3_trang_tri -> tâm pixel.</summary>
        public Dictionary<string, Vector3> decor = new Dictionary<string, Vector3>();
        /// <summary>Như decor (ảnh trong 3_trang_tri) nhưng hiện mờ 50% lúc chơi, rõ 100% khi thắng.</summary>
        public Dictionary<string, Vector3> ghostDecor = new Dictionary<string, Vector3>();
        /// <summary>Tên file khung khi 2_khung_chua có nhiều ảnh (null = ảnh đầu tiên không phải _top).</summary>
        public string containerName;
        /// <summary>Tên file phần trước (vẽ đè đồ, căn đáy-giữa + frontPx). null = file "*_top*" đầu tiên; "" = không có.</summary>
        public string frontName;
        /// <summary>Hệ số phóng đồ trang trí lúc thắng (0 = 1). Tăng khi ảnh khung to khiến món trang trí bị bé.</summary>
        public float decorScale;
        /// <summary>Hệ số phóng món đồ so với ô (0 = 1). > 1 để đồ trông chật kín khung.</summary>
        public float itemScale;
    }

    /// <summary>
    /// Bố cục theo stageId. Gom từ MỌI field static kiểu Dictionary&lt;string, LayoutOverride&gt; có tên bắt đầu "LayoutOverrides"
    /// (file này = level 1–25; Editor/Layouts/GameBuilder.Layouts.*.cs = mỗi nhánh làm song song 1 file riêng, tránh xung đột git).
    /// Trùng stageId giữa các file -> báo lỗi.
    /// </summary>
    static bool TryGetLayout(string stageId, out LayoutOverride ov)
    {
        ov = null;
        if (string.IsNullOrEmpty(stageId)) return false;
        var flags = System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public;
        string owner = null;
        foreach (var f in typeof(GameBuilder).GetFields(flags))
        {
            if (!f.Name.StartsWith("LayoutOverrides") || f.FieldType != typeof(Dictionary<string, LayoutOverride>)) continue;
            if (!(f.GetValue(null) is Dictionary<string, LayoutOverride> d) || !d.TryGetValue(stageId, out var found)) continue;
            if (owner != null) Debug.LogError($"[{GameInfo.Name}] {stageId}: bố cục khai báo ở cả {owner} và {f.Name}");
            owner = f.Name; ov = found;
        }
        return ov != null;
    }

    static readonly Dictionary<string, LayoutOverride> LayoutOverrides = new Dictionary<string, LayoutOverride>
    {
        // valivintage 1415x1001 (vali mint, nhìn thẳng có chiều sâu): đáy x 102..1316, y 122..729 (từ đỉnh) = 1214x607 -> 4x2 ô bước 303.5 px, tâm lưới (1.5, 75).
        // cellSize 1.23 giữ vali rộng ~5.9 đơn vị. valivintage_top 1415x342 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô lát vào lưới.
        // itemScale 1.07: đồ to hơn ô một chút, xếp vào trông chật kín vali.
        ["suitcase-a"] = new LayoutOverride
        {
            containerName = "valivintage",
            containerCenter = new Vector2(0f, 2.7f),
            cellPx = 303.5f,
            cellSize = 1.23f,
            itemScale = 1.07f,
            grids = { ["Grid_1"] = new Vector2(1.5f, 75f) },
        },
        // valimay 941x1095 (vali mây đi biển, nhìn chếch từ phía trước; quai trên thành trước; valimay_top = thành trước + 2 góc, vẽ đè đồ).
        // Ảnh đã chỉnh để 4x4 ô nằm trọn trên ĐÁY (không lấn thành sau): co ngang 0.95, kéo dọc dải đáy 8%.
        // Đáy x 123..817, y 210..896 (từ đỉnh) -> ô bước 170 px, tâm (0, -6).
        ["suitcase-e"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.9f),
            cellPx = 170f,
            cellSize = 1.05f,
            grids = { ["Grid_1"] = new Vector2(0f, -6f) },
            trayCenter = new Vector2(0f, -3.7f),
        },
        // valichanbong 1046x1068 (vali chần bông mùa đông 2 ngăn; valichanbong_top = thành trước + 2 góc, vẽ đè đồ).
        // Ảnh đã chỉnh để lưới nằm trọn trên ĐÁY từng ngăn: ngăn trái 3 ô, ngăn phải 2 ô, kéo dọc dải đáy 11%.
        // Đáy ngăn trái x 121..579, ngăn phải x 617..925, y 237..846 (từ đỉnh) -> ô bước 151 px; tâm lưới (-173, -8) và (248, -8).
        ["suitcase-f"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 3.0f),
            cellPx = 151f,
            cellSize = 0.88f,
            grids = { ["Grid_1"] = new Vector2(-173f, -8f), ["Grid_2"] = new Vector2(248f, -8f) },
            trayCenter = new Vector2(0f, -3.7f),
        },
        // valinhohaingan 1219x1030 (vali kéo xanh tím mở đôi, nhìn thẳng có chiều sâu): 2 nửa 2x3 ô 215 px,
        // nửa trái x 87..517, nửa phải x 642..1072, y 212..857 (từ đỉnh) -> tâm lưới (-307.5, -19.5) và (247.5, -19.5).
        // valinhohaingan_top 1219x173 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô lát vào lưới.
        ["suitcase-b"] = new LayoutOverride
        {
            containerName = "valinhohaingan",
            containerCenter = new Vector2(0f, 2.3f),
            itemScale = 1.07f,   // đồ to hơn ô một chút, trông chật kín vali
            cellPx = 215f,
            grids = { ["Grid_1"] = new Vector2(-307.5f, -19.5f), ["Grid_2"] = new Vector2(247.5f, -19.5f) },
        },
        // hoptrangdiem21 1410x1785: nắp trên có 5 túi lưới (top_2, 1128x258, túi ~225 px), ngăn dưới 5x3.
        // 3 túi phải chứa Grid_2/4/5 (túi 1-2 để trống như ảnh thắng). Khung cao -> ô nhỏ hơn.
        // Lưới túi y 480, lệch trái 10 px (trước 520/560, ban đầu 487; đỉnh ô vẫn dưới mép trong nắp): đồ nhô lên khỏi miệng túi nhiều hơn, túi không che quá nửa món.
        ["suitcase-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 228f,
            cellSize = 1.12f,
            trayCenter = new Vector2(0f, -4.8f),
            grids =
            {
                ["Grid_1"] = new Vector2(0f, -330f),
                ["Grid_2"] = new Vector2(25f, 480f),     // túi 3
                ["Grid_4"] = new Vector2(251f, 480f),    // túi 4
                ["Grid_5"] = new Vector2(477f, 480f),    // túi 5
                ["Grid_6"] = new Vector2(-427f, 480f),   // túi 1
                ["Grid_7"] = new Vector2(-201f, 480f),   // túi 2
            },
            overlays = { ["hoptrangdiem_top_2"] = new Vector2(35f, 363f) },
        },
        // valiconvit 1151x1317 (vali vàng chữ L, nhìn thẳng có chiều sâu): lưới 4x4 bỏ góc trên-trái 2x2, ô 240 px,
        // cả lưới x 92..1052, y 146..1106 (từ đỉnh) -> tâm lưới (-3.5, 32.5). valiconvit_top 1151x211 căn đáy-giữa khớp sẵn.
        // khung_o = ảnh một ô lát vào lưới. BG22_2 = thảm lót dưới vali (phóng 1.22 để giữ cỡ cũ khi ảnh vali to hơn).
        ["suitcase-d"] = new LayoutOverride
        {
            containerName = "valiconvit",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,   // đồ to hơn ô một chút, trông chật kín vali
            cellSize = 1.2f,     // vali mới cao hơn: thu nhỏ chút để không chạm thanh thời gian và khay đồ
            cellPx = 240f,
            grids = { ["Grid_1"] = new Vector2(-3.5f, 32.5f) },
            underlays = { ["BG22_2"] = new Vector3(-49f, -73f, 1.22f) },
        },
        // hopquasinhnhat 1216x1205 (hộp quà vàng bơ, có chiều sâu): lưới 4x3 ô 243 px, đáy x 121..1093, y 158..887 (từ đỉnh)
        // -> tâm lưới (-1, 80). hopquasinhnhat_top 1216x318 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô.
        // Thiệp nơ hồng (2x1) là món người chơi tự kéo lên (không còn là đồ trang trí cố định).
        ["sweetgifts-a"] = new LayoutOverride
        {
            containerName = "hopquasinhnhat",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 243f,
            grids = { ["Grid_1"] = new Vector2(-1f, 80f) },
        },
        // hopquamotherday 1102x1342 (hộp vuông xanh ngọc, có chiều sâu): lưới 4x4 ô 206 px, đáy x 141..965, y 177..1001 (từ đỉnh)
        // -> tâm lưới (2, 82). hopquamotherday_top 1102x341 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô.
        // Hộp trống cả 16 ô: bó hoa (1x2) + thiệp (1x1) là món người chơi tự kéo (không còn đồ trang trí cố định).
        ["sweetgifts-d"] = new LayoutOverride
        {
            containerName = "hopquamotherday",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 206f,
            cellSize = 1.12f,
            trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(2f, 82f) },
        },
        // hoptraitim 1159x1144 (hộp trái tim cong, hai thuỳ tròn, có chiều sâu): lưới 5x5 ô 144 px, đáy x 218..938, y 151..871 (từ đỉnh)
        // -> tâm lưới (-1.5, 61). 7 ô inactive tạo hình tim. hoptraitim_top 1159x272 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô.
        ["sweetgifts-e"] = new LayoutOverride
        {
            containerName = "hoptraitim",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.12f,
            cellPx = 144f,
            cellSize = 0.75f,
            grids = { ["Grid_1"] = new Vector2(-1.5f, 61f) },
        },
        // hopquanoel 1206x1006 (hộp chữ nhật đỏ viền xanh, có chiều sâu): lưới 6x4 ô 175 px, đáy x 84..1134, y 123..823 (từ đỉnh)
        // -> tâm lưới (6.5, 30). hopquanoel_top 1206x182 căn đáy-giữa (mặt trước dưới đáy lưới, nơ + nhựa ruồi hai bên). khung_o = ảnh một ô.
        ["sweetgifts-f"] = new LayoutOverride
        {
            containerName = "hopquanoel",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 175f,
            cellSize = 0.9f,
            grids = { ["Grid_1"] = new Vector2(6.5f, 30f) },
        },
        // hopgiay01 1211x1290 (hộp nơ tím lilac, khay 5 ngăn có chiều sâu), ô 140 px: trên-trái/trên-giữa 2x2, dưới-trái/dưới-giữa 2x3,
        // cột phải 1x4 + ngăn nhỏ 1x1 dưới (Grid_6; trước là ngôi sao Decor_90, đã bỏ).
        // hopgiay01_top_1 1211x259 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô.
        ["sweetgifts-c"] = new LayoutOverride
        {
            containerName = "hopgiay01",
            containerCenter = new Vector2(0f, 2.9f),
            itemScale = 1.1f,
            cellPx = 140f,
            cellSize = 0.95f,
            grids =
            {
                ["Grid_1"] = new Vector2(-251.5f, -176f),
                ["Grid_2"] = new Vector2(68.5f, -176f),
                ["Grid_3"] = new Vector2(-251.5f, 214f),
                ["Grid_4"] = new Vector2(68.5f, 214f),
                ["Grid_5"] = new Vector2(318.5f, 74f),
                ["Grid_6"] = new Vector2(318.5f, -316f),   // ngăn nhỏ dưới cột phải (lọ sơn móng tay)
            },
        },
        // hopquanao01 1147x1273 (hộp xanh da trời, nắp mở phía trên, có chiều sâu): 2 ngăn 3x5 ô 141 px,
        // ngăn trái tâm (-249, -102), phải (248, -102). hopquanao01_top_1 1147x182 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô.
        // Hộp trống: không còn món trang trí đặt sẵn (Bag_52_01..04 trong 3_trang_tri không dùng).
        ["sweetgifts-b"] = new LayoutOverride
        {
            containerName = "hopquanao01",
            containerCenter = new Vector2(0f, 2.9f),
            itemScale = 1.2f,    // đồ to hơn ô một chút: mép đồ đè lên vách, như dựa vào thành hộp
            cellPx = 141f,
            cellSize = 0.8f,
            grids = { ["Grid_1"] = new Vector2(-249f, -102f), ["Grid_2"] = new Vector2(248f, -102f) },
        },
        // vinuongtron 1372x1232 (vẽ lại Ch1 2026-12-18, Level 107): lò nướng tròn nhìn từ trên, vỉ vuông 3x3 ô 240 px, Grid_1 (-1, 10). Bình chanh + ghế xếp hai bên.
        ["grill-a"] = new LayoutOverride { containerName = "vinuongtron", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-1f, 10f) },
            decor = { ["binhchanh"] = new Vector3(-640f, -540f, 0.75f), ["ghexep"] = new Vector3(640f, -560f, 0.75f) } },
        // lonuongthung 1723x1318 (vẽ lại Ch1 2026-12-18, Level 108): lò thùng mở nắp, vỉ Grid_1 4x2 (-246.5, -117) + kệ gỗ bên phải Grid_2 2x1 (589.5, -124), ô 240 px. Xô dưa hấu + khăn caro bên dưới.
        ["grill-b"] = new LayoutOverride { containerName = "lonuongthung", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-246.5f, -117f), ["Grid_2"] = new Vector2(589.5f, -124f) },
            decor = { ["xodaxigua"] = new Vector3(690f, -510f, 0.7f), ["khangingham"] = new Vector3(-790f, -560f, 0.55f) } },
        // vinuong1_dim 1350x1352 (vẽ lại 2026-12-16, Hearty Skewers): lòng vỉ 4x4 ô 240 px x 194..1154, y 90..1050 -> tâm (-1, 106).
        ["grill-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.3f),
            cellPx = 240f,
            cellSize = 1.5f,
            grids = { ["Grid_1"] = new Vector2(-1f, 106f) },
        },
        // vinuong4_on 1257x592 (than hồng): vỉ x 126..1131, y 21..559 -> 6x3 ô ~172 px, tâm (0, 6).
        ["grill-d"] = new LayoutOverride
        {
            containerName = "vinuong4_on",
            containerCenter = new Vector2(0f, 2.8f),
            cellPx = 172f,
            cellSize = 1.15f,
            grids = { ["Grid_1"] = new Vector2(0f, 6f) },
        },
        // hopbanhdonut 761x764: 4 ngăn 2x2 (ô ~130 px). _top khớp lệch +24; 2 thanh vách ngang (top_2*) đè lên đồ.
        ["sweetbox-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.7f),
            cellPx = 130f,
            cellSize = 1.0f,
            trayCenter = new Vector2(0f, -4.8f),
            grids =
            {
                ["Grid_1"] = new Vector2(-163f, 172f),
                ["Grid_2"] = new Vector2(167f, 172f),
                ["Grid_3"] = new Vector2(-163f, -140.5f),
                ["Grid_4"] = new Vector2(167f, -140.5f),
            },
            frontPx = new Vector2(0f, 24f),
            overlays = { ["hopbanhdonut_top_2"] = new Vector2(0f, 13.5f), ["hopbanhdonut_top_2_1_0"] = new Vector2(0f, 34f) },
        },
        // hopchoco 958x626: 12 hốc 4x3 (cột cách 142 px, hàng tâm y 104/229/353 từ đỉnh) = 3 lưới 4x1.
        // 8 hốc có sẵn socola trang trí (3_trang_tri, ảnh 280 px -> x0.5), 4 hốc trống cho người chơi. Khăn ren BG14_2 lót dưới (x0.55).
        ["sweetbox-b"] = new LayoutOverride
        {
            containerName = "hopchoco",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 142f,
            grids = { ["Grid_1"] = new Vector2(0f, 209f), ["Grid_2"] = new Vector2(0f, 84f), ["Grid_3"] = new Vector2(0f, -40f) },
            underlays = { ["BG14_2"] = new Vector3(0f, -60f, 0.55f) },
            decor =
            {
                ["viensocoladenhinhcau_1x1"] = new Vector3(-71f, 209f, 0.5f),
                ["viensocolatrangvuonghinhmeo_1x1"] = new Vector3(213f, 209f, 0.5f),
                ["viensocolatranghinhcau_1x1"] = new Vector3(-213f, 84f, 0.5f),
                ["viensocoladenvuonghinhmeo_1x1"] = new Vector3(71f, 84f, 0.5f),
                ["viensocoladenhinhcau_1x1#2"] = new Vector3(213f, 84f, 0.5f),
                ["viensocoladenvuonghinhmeo_1x1#2"] = new Vector3(-213f, -40f, 0.5f),
                ["viensocolatranghinhcau_1x1#2"] = new Vector3(-71f, -40f, 0.5f),
                ["viensocolatrangvuonghinhmeo_1x1#2"] = new Vector3(71f, -40f, 0.5f),
            },
        },
        // hopcake 1377x612: lòng hộp x 230..1148, y 84..467 -> lưới 3x2 ô 200 px ở giữa, tâm (0, 31). _top lệch +37. Nền 2 mảnh.
        ["sweetbox-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 200f,
            grids = { ["Grid_1"] = new Vector2(0f, 31f) },
            frontPx = new Vector2(0.5f, 37f),
        },
        // hopkeo 1533x895: hộp tròn tâm (-17.5, 30), 6 khe nan quạt cách tâm ~264 px, mỗi khe = lưới 2x2 có tag
        // (A trên, B trên-phải, C dưới-phải, D dưới, E dưới-trái, F trên-trái — theo ảnh thắng). Ô 160 px (món ~320 px).
        ["sweetbox-d"] = new LayoutOverride
        {
            containerName = "hopkeo",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 160f,
            cellSize = 0.8f,
            grids =
            {
                ["Grid_A"] = new Vector2(-17.5f, 294f),
                ["Grid_B"] = new Vector2(211.5f, 162f),
                ["Grid_C"] = new Vector2(211.5f, -102f),
                ["Grid_D"] = new Vector2(-17.5f, -234f),
                ["Grid_E"] = new Vector2(-246.5f, -102f),
                ["Grid_F"] = new Vector2(-246.5f, 162f),
            },
            frontPx = new Vector2(-17.5f, 38f),
            overlays = { ["nhieukeobocnhieumau_2x2"] = new Vector3(-17.5f, 30f, 0.9f) },
        },
        // tuidungdolen 932x1179: nắp (lòng 800x438, tâm y 250) + ngăn dưới (800x390, tâm y -187) -> 2 lưới 4x2 ô 185 px.
        // _bottom = mép trước ngăn dưới; _top = túi lưới trên nắp.
        ["kitpack-a"] = new LayoutOverride
        {
            containerName = "tuidungdolen",
            frontName = "tuidungdolen_bottom",
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 185f,
            cellSize = 1.1f,
            grids = { ["Grid_1"] = new Vector2(0f, 250f), ["Grid_2"] = new Vector2(0f, -200f) },
            frontPx = new Vector2(0.5f, 46f),
            overlays = { ["tuidungdolen_top"] = new Vector2(1f, 200f) },
        },
        // tuidungdocattoc 1056x1396: nắp (lòng ~840x428, tâm y 418) + ngăn dưới (tâm y ~-150) -> 2 lưới 4x2 ô 200 px.
        ["kitpack-b"] = new LayoutOverride
        {
            frontName = "",
            containerCenter = new Vector2(0f, 2.3f),
            cellPx = 200f,
            cellSize = 1.1f,
            grids = { ["Grid_1"] = new Vector2(4f, 418f), ["Grid_2"] = new Vector2(4f, -150f) },
            overlays = { ["tuidungdocattoc_top"] = new Vector2(4f, 330f) },
            // Máy uốn tóc nằm ngang (1x3, ~600x130 px) ở dải trống dưới cùng ngăn dưới (y ảnh 1048..1180 từ đỉnh):
            // chỉ là trang trí, mờ 50% lúc chơi, rõ khi thắng. Ảnh: 3_trang_tri/mayuontoc_1x3.png.
            ghostDecor = { ["mayuontoc_1x3"] = new Vector3(4f, -416f, 0f) },
        },
        // tuidungdodientu 1200x896 (phương án A, 2026-12-15): hộp cứng một ngăn, lòng x 91..1109 y 139..799 (từ đỉnh),
        // tâm lệch (0, -21) -> 1 lưới 4x3 ô 206 px (chiều cao giới hạn; dư ~97 px mỗi bên). _top 1200x157 = viền khoá kéo
        // dưới, vẽ đè mép dưới của đồ, căn đáy-giữa.
        ["kitpack-c"] = new LayoutOverride
        {
            containerName = "tuidungdodientu",
            frontName = "tuidungdodientu_top",
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 206f,
            cellSize = 1.2f,
            grids = { ["Grid_1"] = new Vector2(0f, -21f) },
            frontPx = new Vector2(0f, 0f),
        },
        // tuidungdocuutzhuong 1176x1335: nắp (806x442, tâm (-7, 268)) + ngăn dưới (890x464, tâm (-6, -288)) -> 2 lưới 4x2 ô 200 px.
        // _top = mép trước (lệch +36); _top_1 = túi lưới trên nắp.
        ["kitpack-d"] = new LayoutOverride
        {
            containerName = "tuidungdocuutzhuong",
            frontName = "tuidungdocuutzhuong_top",
            containerCenter = new Vector2(0f, 2.3f),
            cellPx = 200f,
            cellSize = 1.1f,
            grids = { ["Grid_1"] = new Vector2(-7f, 268f), ["Grid_2"] = new Vector2(-6f, -300f) },
            frontPx = new Vector2(0.5f, 36f),
            overlays = { ["tuidungdocuutzhuong_top_1"] = new Vector2(-5.5f, 204f) },
        },
        // tuiskincare 1113x1788: nắp (lòng 940x591, tâm y 497) = Grid_2 4x2; ngăn dưới (951x675, tâm y -304) = Grid_1 4x3. Ô 220 px.
        // _bottom = mép trước; _top = túi lưới dưới nắp.
        ["travel-e"] = new LayoutOverride
        {
            containerName = "tuiskincare",
            frontName = "tuiskincare_bottom",
            containerCenter = new Vector2(0f, 2.3f),
            cellPx = 220f,
            cellSize = 0.95f,
            grids = { ["Grid_1"] = new Vector2(-3f, -295f), ["Grid_2"] = new Vector2(-3f, 497f) },
            frontPx = new Vector2(0.5f, 58f),
            overlays = { ["tuiskincare_top"] = new Vector2(-2.5f, 360f) },
        },
        // valimuadong 1081x1257 (vali hồng đất, nhìn thẳng có chiều sâu): lưới 4x4 ô 204 px, đáy x 154..970, y 245..1061 (từ đỉnh)
        // -> tâm lưới (21.5, -24.5). valimuadong_top 1081x196 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô lát vào lưới.
        ["travel-f"] = new LayoutOverride
        {
            containerName = "valimuadong",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,   // đồ to hơn ô một chút, trông chật kín vali
            cellSize = 1.2f,     // vali mới cao hơn: thu nhỏ chút để không chạm thanh thời gian và khay đồ
            cellPx = 204f,
            grids = { ["Grid_1"] = new Vector2(21.5f, -24.5f) },
        },
        // validulich2 1221x1242 (vali xanh bạc hà, hai ngăn xếp dọc có chiều sâu): 2 lưới 4x2 ô 210 px,
        // Grid_1 tâm (14.5, 268), Grid_2 tâm (14.5, -323). validulich2_top 1221x88 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô.
        ["travel-c"] = new LayoutOverride
        {
            containerName = "validulich2",
            containerCenter = new Vector2(0f, 2.5f),
            itemScale = 1.07f,
            cellPx = 210f,
            grids = { ["Grid_1"] = new Vector2(14.5f, 268f), ["Grid_2"] = new Vector2(14.5f, -323f) },
            decorScale = 1.25f,
        },
        // validulich 1425x1027 (vali cam đào mở ngang, có chiều sâu): 2 lưới 3x4 ô 176 px,
        // Grid_1 tâm (-343.5, -21.5), Grid_2 tâm (343.5, -21.5). validulich_top 1425x140 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô.
        // BG24_2 = khăn lót dưới vali (thu 0.78 để giữ cỡ cũ khi ảnh vali nhỏ hơn).
        ["travel-d"] = new LayoutOverride
        {
            containerName = "validulich",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 176f,
            cellSize = 1.0f,
            grids = { ["Grid_1"] = new Vector2(-343.5f, -21.5f), ["Grid_2"] = new Vector2(343.5f, -21.5f) },
            decorScale = 1.6f,
            underlays = { ["BG24_2"] = new Vector3(0f, -31f, 0.78f) },
        },
        // hopgodungcongcu 1255x1464: lòng 1078x1031 tâm (-2.5, 140.5) -> 4x4 ô 255 px.
        ["drawingspace-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.5f),
            cellPx = 255f,
            cellSize = 1.0f,
            grids = { ["Grid_1"] = new Vector2(-2.5f, 135f) },
            frontPx = new Vector2(0f, 82f),
        },
    };

    /// <summary>Đồng bộ levels + levelArts theo số file level_###.json.</summary>
    static void SyncLevels(GameConfigSO cfg)
    {
        Directory.CreateDirectory(LevelArtDir);
        var jsons = LoadLevelJsons();
        int count = Mathf.Max(cfg.levelInfos != null ? cfg.levelInfos.Length : 0, 0);
        var byIndex = new Dictionary<int, TextAsset>();
        var re = new Regex(@"level_(\d+)$");
        foreach (var j in jsons)
        {
            var m = re.Match(j.name);
            if (!m.Success) { Debug.LogWarning($"[{GameInfo.Name}] Bỏ qua {j.name}: tên phải là level_###.json"); continue; }
            int index = int.Parse(m.Groups[1].Value) - 1;
            byIndex[index] = j;
            count = Mathf.Max(count, index + 1);
        }

        cfg.levels = new TextAsset[count];
        cfg.levelArts = new LevelArtSO[count];
        foreach (var kv in byIndex)
        {
            cfg.levels[kv.Key] = kv.Value;
            var model = JsonUtility.FromJson<LevelModel>(kv.Value.text);
            cfg.levelArts[kv.Key] = CreateLevelArt(kv.Key + 1, model);
        }
        Debug.Log($"[{GameInfo.Name}] Level có dữ liệu: {byIndex.Count}/{count}.");
    }

    static LevelArtSO CreateLevelArt(int number, LevelModel model)
    {
        string path = $"{LevelArtDir}/level_{number:000}.asset";
        var art = AssetDatabase.LoadAssetAtPath<LevelArtSO>(path);
        if (art == null)
        {
            art = ScriptableObject.CreateInstance<LevelArtSO>();
            AssetDatabase.CreateAsset(art, path);
        }

        art.stageId = model.stageId;
        art.cellSize = LevelCellSize;
        art.cellGap = LevelCellGap;

        string dir = FindLevelArtDir(number, model.stageId);
        if (dir == null) Debug.LogWarning($"[{GameInfo.Name}] Không thấy thư mục art L{number:000}_{model.stageId} trong {IngameArtDir}");

        art.background = FirstSprite(dir, "1_nen", null);
        art.backgroundBottom = SecondSprite(dir, "1_nen");
        TryGetLayout(model.stageId, out var lov);
        string cname = lov?.containerName;
        art.container = FirstSprite(dir, "2_khung_chua", n => cname != null ? n == cname : !n.Contains("_top") && n != SlotArtName && n != TagBadgeArtName);
        art.slotSprite = FirstSprite(dir, "2_khung_chua", n => n == SlotArtName);
        art.tagBadge = FirstSprite(dir, "2_khung_chua", n => n == TagBadgeArtName);
        string fname = lov?.frontName;
        art.containerFront = fname == "" ? null : FirstSprite(dir, "2_khung_chua", n => fname != null ? n == fname : n.Contains("_top"));
        art.overlays = new LevelArtSO.Overlay[0];
        art.winPhoto = dir != null ? AssetDatabase.LoadAssetAtPath<Sprite>($"{dir}/8_anh_thang_that/{model.stageId}.png") : null;
        art.winDecor = AllSprites(dir, "4_trang_tri_khi_thang");
        art.winDecorFixed = LoadFixedDecor(dir);

        var blocks = new List<LevelArtSO.BlockArt>();
        foreach (var def in model.defs)
        {
            Sprite s = null;
            foreach (var sub in new[] { "5_mon_ban_dau", "6_mon_trung_gian", "7_mon_hoan_thanh" })
            {
                if (dir == null) break;
                s = AssetDatabase.LoadAssetAtPath<Sprite>($"{dir}/{sub}/{def.id}.png");
                if (s != null) break;
            }
            if (s == null) Debug.LogWarning($"[{GameInfo.Name}] Level {number}: thiếu sprite block '{def.id}'");
            blocks.Add(new LevelArtSO.BlockArt { defId = def.id, sprite = s });
        }
        art.blocks = blocks.ToArray();
        art.itemConfig = SyncItemConfig(number, art.blocks);

        LayoutLevel(art, model);
        EditorUtility.SetDirty(art);
        return art;
    }

    static void LayoutLevel(LevelArtSO art, LevelModel model)
    {
        TryGetLayout(model.stageId, out var ov);
        var saved = LevelLayoutStore.Load(model.stageId);   // bố cục do Level Inspector lưu (tab Lưới > Bố cục), đè lên LayoutOverrides
        if (ov != null && ov.cellSize > 0f) art.cellSize = ov.cellSize;
        if (saved != null && saved.cellSize > 0f) art.cellSize = saved.cellSize;
        art.winDecorScale = ov != null && ov.decorScale > 0f ? ov.decorScale : 1f;
        art.blockScale = ov != null && ov.itemScale > 0f ? ov.itemScale : 1f;
        float pitch = art.cellSize + art.cellGap;
        var boardGrids = new List<GridModel>();
        GridModel tray = null;
        foreach (var g in model.grids)
        {
            if (g.id == PuzzleRules.InventoryId) tray = g; else boardGrids.Add(g);
        }

        var placements = new List<LevelArtSO.GridPlacement>();
        float containerPxW = art.container != null ? art.container.rect.width : 1000f;
        art.containerFrontOffset = Vector2.zero;

        if (ov != null)
        {
            float k = pitch / ov.cellPx;          // world / pixel
            Vector2 cc = saved != null && saved.hasContainer ? saved.containerCenter : ov.containerCenter;
            art.containerCenter = cc;
            art.containerWidth = containerPxW * k;
            art.containerFrontOffset = ov.frontPx * k;
            foreach (var g in boardGrids)
            {
                if (!ov.grids.TryGetValue(g.id, out var px))
                {
                    Debug.LogWarning($"[{GameInfo.Name}] {model.stageId}: LayoutOverrides thiếu {g.id}");
                    px = Vector2.zero;
                }
                placements.Add(new LevelArtSO.GridPlacement { gridId = g.id, center = cc + px * k });
            }
            var overlays = new List<LevelArtSO.Overlay>();
            var layers = new List<(string sub, string name, Vector3 px, int order, float ghost)>();
            foreach (var kv in ov.underlays) layers.Add(("2_khung_chua", kv.Key, kv.Value, -75, 0f));   // dưới đồ trang trí lúc thắng (-70)
            foreach (var kv in ov.decor) layers.Add(("3_trang_tri", kv.Key, kv.Value, -45, 0f));
            foreach (var kv in ov.ghostDecor) layers.Add(("3_trang_tri", kv.Key, kv.Value, -45, 0.5f));
            foreach (var kv in ov.overlays)
            {
                float ghost = model.stageId == "asiahotpot-a" && kv.Key == "noilau" ? 0.5f : 0f;
                layers.Add(("2_khung_chua", kv.Key, kv.Value, 40, ghost));
            }
            string levelDir = art.container != null
                ? Path.GetDirectoryName(Path.GetDirectoryName(AssetDatabase.GetAssetPath(art.container))).Replace('\\', '/')
                : null;
            foreach (var kv in layers)
            {
                string file = kv.name.Split('#')[0];
                var sp = levelDir != null ? AssetDatabase.LoadAssetAtPath<Sprite>($"{levelDir}/{kv.sub}/{file}.png") : null;
                if (sp == null) { Debug.LogWarning($"[{GameInfo.Name}] {model.stageId}: thiếu lớp {kv.name}.png"); continue; }
                overlays.Add(new LevelArtSO.Overlay { sprite = sp, center = cc + (Vector2)kv.px * k, sortingOrder = kv.order, scale = kv.px.z > 0f ? kv.px.z : 1f, ghostAlpha = kv.ghost });
            }
            art.overlays = overlays.ToArray();
        }
        else
        {
            // Chưa đo: các lưới xếp ngang cách 0.4 quanh tâm bảng; khung ước lượng rộng hơn bảng ~12%.
            float totalW = -0.4f;
            foreach (var g in boardGrids) totalW += g.width * pitch - art.cellGap + 0.4f;
            var boardCenter = new Vector2(0f, DefaultBoardCenterY);
            float x = boardCenter.x - totalW * 0.5f;
            foreach (var g in boardGrids)
            {
                float w = g.width * pitch - art.cellGap;
                placements.Add(new LevelArtSO.GridPlacement { gridId = g.id, center = new Vector2(x + w * 0.5f, boardCenter.y) });
                x += w + 0.4f;
            }
            art.containerWidth = Mathf.Max(totalW, 1f) * 1.12f;
            art.containerCenter = boardCenter - new Vector2(0f, 0.08f * art.containerWidth);
            if (saved != null && saved.hasContainer) art.containerCenter = saved.containerCenter;
            Debug.LogWarning($"[{GameInfo.Name}] {model.stageId}: bố cục khung ước lượng — thêm LayoutOverrides theo art.");
        }

        if (tray != null)
        {
            Vector2 trayAt = ov?.trayCenter ?? DefaultTrayCenter;
            if (saved != null && saved.hasTrayX) trayAt.x = saved.trayX;   // y do PuzzleBoardView.TightenTray tự kéo lên sát dưới khung
            placements.Add(new LevelArtSO.GridPlacement { gridId = tray.id, center = trayAt });
        }
        if (saved != null)
        {
            // Vị trí lưới người dùng đã xếp trong tool: ưu tiên hơn số đo trong code.
            foreach (var pl in placements)
                if (pl.gridId != PuzzleRules.InventoryId && saved.TryGetGrid(pl.gridId, out var at)) pl.center = at;
        }
        art.grids = placements.ToArray();
    }

    static string FindLevelArtDir(int number, string stageId)
    {
        if (!Directory.Exists(IngameArtDir)) return null;
        foreach (var d in Directory.GetDirectories(IngameArtDir, $"L{number:000}_{stageId}", SearchOption.AllDirectories))
            return d.Replace('\\', '/');
        return null;
    }

    /// <summary>Ảnh thứ 2 (theo tên) trong thư mục, hoặc null — dùng cho nền 2 mảnh.</summary>
    static Sprite SecondSprite(string dir, string sub)
    {
        if (dir == null || !Directory.Exists($"{dir}/{sub}")) return null;
        var files = Directory.GetFiles($"{dir}/{sub}", "*.png");
        if (files.Length < 2) return null;
        System.Array.Sort(files, string.CompareOrdinal);
        return AssetDatabase.LoadAssetAtPath<Sprite>(files[1].Replace('\\', '/'));
    }

    const string FixedDecorDir = "4b_trang_tri_gan_hop";

    [System.Serializable] class FixedDecorJson
    {
        public string sprite; public float x, y, width, rotation; public bool front; public int order;
        public float swing, hookX = 0.5f, hookY = 0.95f;
    }
    [System.Serializable] class FixedDecorFile { public FixedDecorJson[] items; }

    /// <summary>
    /// Trang trí gắn cố định vào hộp lúc thắng: {dir}/4b_trang_tri_gan_hop/decor_layout.json
    /// ({"items":[{"sprite":"decor_map","x":0.44,"y":0.38,"width":0.23,"rotation":-15,"front":false,"order":0}, ...]}),
    /// món treo thêm "swing" (độ đung đưa) và "hookX"/"hookY" (điểm móc trong ảnh, tỉ lệ từ góc dưới-trái; mặc định 0.5/0.95),
    /// toạ độ / bề rộng theo bề ngang thân hộp, gốc = tâm hộp. Không có file thì trả rỗng (dùng winDecor tự rải).
    /// </summary>
    internal static Sprite LoadFixedDecorSprite(string dir, string name)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>($"{dir}/{FixedDecorDir}/{name}.png");
        return sprite != null ? sprite : AssetDatabase.LoadAssetAtPath<Sprite>($"{dir}/4_trang_tri_khi_thang/{name}.png");
    }

    static LevelArtSO.FixedDecor[] LoadFixedDecor(string dir)
    {
        string path = dir != null ? $"{dir}/{FixedDecorDir}/decor_layout.json" : null;
        if (path == null || !File.Exists(path)) return new LevelArtSO.FixedDecor[0];
        var file = JsonUtility.FromJson<FixedDecorFile>(File.ReadAllText(path));
        var list = new List<LevelArtSO.FixedDecor>();
        if (file?.items != null)
            foreach (var it in file.items)
            {
                var s = LoadFixedDecorSprite(dir, it.sprite);
                if (s == null) { Debug.LogWarning($"[{GameInfo.Name}] {path}: thiếu sprite '{it.sprite}'"); continue; }
                list.Add(new LevelArtSO.FixedDecor
                {
                    sprite = s, pos = new Vector2(it.x, it.y), width = it.width,
                    rotation = it.rotation, front = it.front, order = it.order,
                    swing = it.swing, hook = new Vector2(it.hookX, it.hookY),
                });
            }
        return list.ToArray();
    }

    static Sprite[] AllSprites(string dir, string sub)
    {
        if (dir == null || !Directory.Exists($"{dir}/{sub}")) return new Sprite[0];
        var files = Directory.GetFiles($"{dir}/{sub}", "*.png");
        System.Array.Sort(files, string.CompareOrdinal);
        var list = new List<Sprite>();
        foreach (var f in files)
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(f.Replace('\\', '/'));
            if (s != null) list.Add(s);
        }
        return list.ToArray();
    }

    static Sprite FirstSprite(string dir, string sub, System.Func<string, bool> filter)
    {
        if (dir == null || !Directory.Exists($"{dir}/{sub}")) return null;
        var files = Directory.GetFiles($"{dir}/{sub}", "*.png");
        System.Array.Sort(files, string.CompareOrdinal);
        foreach (var f in files)
        {
            string name = Path.GetFileNameWithoutExtension(f);
            if (filter != null && !filter(name)) continue;
            return AssetDatabase.LoadAssetAtPath<Sprite>(f.Replace('\\', '/'));
        }
        return null;
    }

    #region Scene level

    const string LevelSceneDir = SceneDir + "/Levels";

    static string LevelScenePath(int number) => $"{LevelSceneDir}/Level_{number:000}.unity";

    /// <summary>Scene level đang có (đã sắp theo số) — để đưa vào Build Settings.</summary>
    static List<string> LevelScenePaths()
    {
        var list = new List<string>();
        if (!Directory.Exists(LevelSceneDir)) return list;
        foreach (var f in Directory.GetFiles(LevelSceneDir, "Level_*.unity")) list.Add(f.Replace('\\', '/'));
        list.Sort(string.CompareOrdinal);
        return list;
    }

    [MenuItem(GameInfo.MenuRoot + "/Rebuild Level Scenes (overwrite)", priority = 5)]
    static void RebuildLevelScenesMenu()
    {
        if (EditorApplication.isPlaying) return;
        if (!EditorUtility.DisplayDialog(GameInfo.Name, "Dựng lại TOÀN BỘ scene Level_### từ LevelArt?\nChỉnh tay trong các scene đó sẽ mất.", "Dựng lại", "Huỷ")) return;
        foreach (var path in LevelScenePaths()) AssetDatabase.DeleteAsset(path);
        BuildAll();   // tạo lại mọi scene level còn thiếu (= tất cả)
    }

    /// <summary>
    /// Dựng lại riêng scene level đang mở (Level_###) hoặc các scene Level_### đang chọn trong Project: xoá rồi Build Game
    /// (Build chỉ tạo scene còn thiếu). Dùng sau khi sửa layout (lưới, khung, overlay) của level đó. Chỉnh tay trong scene đó sẽ mất.
    /// </summary>
    [MenuItem(GameInfo.MenuRoot + "/Rebuild This Level Scene", priority = 6)]
    static void RebuildThisLevelScene()
    {
        if (EditorApplication.isPlaying) { Debug.LogWarning($"[{GameInfo.Name}] Thoát Play Mode trước."); return; }
        var paths = new List<string>();
        foreach (var o in Selection.objects)
        {
            string ap = AssetDatabase.GetAssetPath(o);
            if (ap.StartsWith(LevelSceneDir + "/Level_") && ap.EndsWith(".unity")) paths.Add(ap);
        }
        string active = EditorSceneManager.GetActiveScene().path;
        if (paths.Count == 0 && active.StartsWith(LevelSceneDir + "/Level_")) paths.Add(active);
        if (paths.Count == 0)
        {
            EditorUtility.DisplayDialog(GameInfo.Name, "Mở scene Level_### cần dựng lại, hoặc chọn nó trong Project, rồi chạy lại.", "OK");
            return;
        }
        if (!EditorUtility.DisplayDialog(GameInfo.Name, "Dựng lại " + string.Join(", ", paths.ConvertAll(Path.GetFileNameWithoutExtension))
                + " theo layout hiện tại?\nChỉnh tay trong scene đó sẽ mất.", "Dựng lại", "Huỷ")) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        foreach (var path in paths) AssetDatabase.DeleteAsset(path);
        BuildAll();
        if (paths.Count == 1) EditorSceneManager.OpenScene(paths[0]);
    }

    /// <summary>
    /// Mỗi level có JSON -> 1 scene Level_###.unity: nền, khung chứa, khay, gốc lưới + PuzzleBoardView (bake sẵn, chỉnh tay được).
    /// overwrite = false: giữ nguyên scene đã có (không mất chỉnh tay), chỉ tạo scene còn thiếu.
    /// </summary>
    static void BuildLevelScenes(Ctx ctx, bool overwrite = false)
    {
        Directory.CreateDirectory(LevelSceneDir);
        // NewScene(Single) dỡ asset chưa lưu khỏi bộ nhớ -> lưu rồi nạp lại config + LevelArt từ đĩa.
        AssetDatabase.SaveAssets();
        var cfg = AssetDatabase.LoadAssetAtPath<GameConfigSO>(GameConfigPath);
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PoolPrefabDir + "/BlockView.prefab").GetComponent<BlockView>();
        int made = 0;
        for (int i = 0; i < cfg.levels.Length; i++)
        {
            if (cfg.levels[i] == null) continue;
            string path = LevelScenePath(i + 1);
            if (!overwrite && File.Exists(path)) continue;

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var model = JsonUtility.FromJson<LevelModel>(cfg.levels[i].text);
            var art = AssetDatabase.LoadAssetAtPath<LevelArtSO>($"{LevelArtDir}/level_{i + 1:000}.asset");
            if (art == null) Debug.LogError($"[{GameInfo.Name}] Thiếu LevelArt level_{i + 1:000} — scene level sẽ thiếu nền/khung.");
            var board = NewBoard(null, ctx, prefab, false);
            board.Bake(model, art);
            EditorSceneManager.SaveScene(scene, path);
            made++;
        }
        Debug.Log($"[{GameInfo.Name}] Scene level: tạo {made}, tổng {LevelScenePaths().Count} ({LevelSceneDir}).");
    }

    #endregion

    /// <summary>Thiết lập PuzzleBoardView (nằm trong scene level).</summary>
    static PuzzleBoardView NewBoard(Transform parent, Ctx ctx, BlockView blockPrefab, bool pollPointer)
    {
        var go = new GameObject("PuzzleBoard");
        if (parent != null) go.transform.SetParent(parent, false);
        var board = go.AddComponent<PuzzleBoardView>();
        board.pollPointer = pollPointer;
        board.blockPrefab = blockPrefab;
        board.cellSprite = ctx.square;
        board.trayPanelSprite = ctx.uiSliced;
        board.wrongMarkSprite = Art("UI/04_Man_choi_Gameplay/2_icon/ui_mergesai.png", ctx.circle);
        board.fxGlowSprite = Art("UI/07_Ket_qua_Result/6_hieu_ung/glow1.png", ctx.circle);
        board.fxSparkleSprite = Art("UI/00_Khoi_dong_Loading/6_hieu_ung/sparkle3.png", ctx.circle);
        board.trashBinSprite = Art("UI/04_Man_choi_Gameplay/2_icon/ui_trashcan.png", ctx.circle);
        return board;
    }

    static BlockView CreateBlockPrefab()
    {
        var go = new GameObject("BlockView");
        var view = go.AddComponent<BlockView>();
        // Ảnh ở object con: dịch riêng ảnh (LevelItemConfigSO.offset) mà không đổi vị trí món.
        var art = new GameObject("art");
        art.transform.SetParent(go.transform, false);
        view.sprite = art.AddComponent<SpriteRenderer>();
        return SavePrefab(go, PoolPrefabDir + "/BlockView.prefab").GetComponent<BlockView>();
    }
}
