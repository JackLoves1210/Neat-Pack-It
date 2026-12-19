using System.Collections.Generic;
using UnityEngine;

// Bố cục khung level 37–48 (nhánh levels/B: Kitchen Cabinet, Family room, Jobs Kit).
// Chỉ nhánh này sửa file này. Cách đo và ý nghĩa từng trường: HANDOFF.md mục 3, class LayoutOverride trong GameBuilder.Levels.cs.
// Số đo pixel: gốc = tâm ảnh khung, y hướng lên.
public static partial class GameBuilder
{
    static readonly Dictionary<string, LayoutOverride> LayoutOverrides_B = new Dictionary<string, LayoutOverride>
    {
        // tubepgotrang 1220x866: tủ 4 ngăn. Trái: ngăn giữa (dưới ngăn kéo) x 95..603, y 251..481 = Grid_1 4x2;
        // ngăn dưới y 542..793 = Grid_2 4x2. Phải: x 657..942, ngăn trên y 75..488 = Grid_3 2x3, ngăn dưới = Grid_4 2x2. Ô 122 px.
        ["roomcabinet-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.75f),
            cellPx = 122f,
            cellSize = 0.98f,
            trayCenter = new Vector2(0f, -4.2f),
            grids =
            {
                ["Grid_1"] = new Vector2(-266f, 67f),
                ["Grid_2"] = new Vector2(-266f, -238f),
                ["Grid_3"] = new Vector2(190f, 130f),
                ["Grid_4"] = new Vector2(190f, -238f),
            },
        },
        // tuchenbat 1987x1099 (vẽ lại Ch1 2026-12-18, Level 102): tủ chén kem bạc hà, cửa kính mở hai bên, ô 240 px: Grid_1 4x1 (0.5, 290.5), Grid_2 3x2 (-261.5, -108.5), Grid_3 2x2 (382.5, -108.5). Ấm đun + giỏ trứng trên nóc tủ.
        ["roomcabinet-b"] = new LayoutOverride { containerName = "tuchenbat", frontName = "", containerCenter = new Vector2(0f, 2.2f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(0.5f, 290.5f), ["Grid_2"] = new Vector2(-261.5f, -108.5f), ["Grid_3"] = new Vector2(382.5f, -108.5f) },
            decor = { ["amdun"] = new Vector3(-360f, 660f, 1f), ["giotrung"] = new Vector3(360f, 660f, 1f) } },
        // tugiavi 1267x1507 (vẽ lại Ch1 2026-12-18, Level 97): tủ gia vị gỗ treo tường 2 tầng, mỗi tầng 4x2 ô 240 px, Grid_1 (0.5, 203.5), Grid_2 (0.5, -377.5). Chuỗi ớt khô + bình oải hương hai bên tủ.
        ["roomcabinet-c"] = new LayoutOverride { containerName = "tugiavi", frontName = "", containerCenter = new Vector2(0f, 2.6f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.85f, trayCenter = new Vector2(0f, -5.1f),
            grids = { ["Grid_1"] = new Vector2(0.5f, 203.5f), ["Grid_2"] = new Vector2(0.5f, -377.5f) },
            decor = { ["chuoiotkho"] = new Vector3(-860f, 330f, 1.4f), ["binhoaoaihuong"] = new Vector3(860f, -470f, 1.4f) } },
        // ngankeobep 1080x848: khay ngăn kéo 6 hốc (ô 140 px): 4 hốc 2x2 bên trái (Grid_1..4), cột phải 2x3 (Grid_5) + 2x1 (Grid_6).
        // Thìa vàng (thia_2x1) đặt trên mặt trước ngăn kéo, bên trái tay nắm.
        ["roomcabinet-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.9f),
            cellPx = 140f,
            cellSize = 1.05f,
            trayCenter = new Vector2(0f, -3.6f),
            grids =
            {
                ["Grid_1"] = new Vector2(-300f, 200f),
                ["Grid_2"] = new Vector2(-2f, 200f),
                ["Grid_3"] = new Vector2(-300f, -125f),
                ["Grid_4"] = new Vector2(-2f, -125f),
                ["Grid_5"] = new Vector2(300f, 140f),
                ["Grid_6"] = new Vector2(300f, -188f),
            },
            decor = { ["thia_2x1"] = new Vector3(-350f, -331f, 0.6f) },
        },
        // kegospa 1317x1147 (vẽ lại Ch1 2026-12-18, Level 101): kệ gỗ spa 2 tầng bậc thang, ô 240 px: Grid_1 3x2 (0.5, 239.5), Grid_2 5x2 (-0.5, -281.5). Bình tinh dầu + giỏ khăn hai bên.
        ["roomcabinet-e"] = new LayoutOverride { containerName = "kegospa", frontName = "", containerCenter = new Vector2(0f, 2.4f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.95f, trayCenter = new Vector2(0f, -4.9f),
            grids = { ["Grid_1"] = new Vector2(0.5f, 239.5f), ["Grid_2"] = new Vector2(-0.5f, -281.5f) },
            decor = { ["tinhdau"] = new Vector3(-560f, 232f, 1.1f), ["giokhan"] = new Vector3(560f, 192f, 0.9f) } },
        // tusocuu 1119x1318 (vẽ lại Ch1 2026-12-18, Level 98): tủ sơ cứu trắng, cánh gương mở bên phải, 3 tầng ô 240 px: Grid_1 3x1 (-117.5, 440), Grid_2 3x1 (-117.5, 149), Grid_3 3x2 (-117.5, -262). Dời khung sang phải 0.46 để lưới vào giữa. Gấu bông + bình rửa tay hai bên.
        ["roomcabinet-f"] = new LayoutOverride { containerName = "tusocuu", frontName = "", containerCenter = new Vector2(0.46f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.95f, trayCenter = new Vector2(0f, -4.9f),
            grids = { ["Grid_1"] = new Vector2(-117.5f, 440f), ["Grid_2"] = new Vector2(-117.5f, 149f), ["Grid_3"] = new Vector2(-117.5f, -262f) },
            decor = { ["gaubongbangdan"] = new Vector3(-840f, -420f, 1.1f), ["binhruatay"] = new Vector3(640f, -470f, 1.1f) } },
        // ngankeoban 1392x1012 (vẽ lại Ch1 2026-12-18, Level 100): ngăn kéo gỗ kéo ra có khay chia 3 ngăn, ô 240 px: Grid_1 3x2 (-250, 205), Grid_2 2x2 (368, 205), Grid_3 5x1 (-1, -191). Đèn kẹp + cốc bút màu trang trí.
        ["roomcabinet-g"] = new LayoutOverride { containerName = "ngankeoban", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-250f, 205f), ["Grid_2"] = new Vector2(368f, 205f), ["Grid_3"] = new Vector2(-1f, -191f) },
            decor = { ["denkep"] = new Vector3(-420f, 660f, 1f), ["cocbutmau"] = new Vector3(420f, 650f, 1f) } },
        // ruongdochoi 1363x1344 (vẽ lại Ch1 2026-12-18, Level 99): rương gỗ xanh pastel mở nắp, lòng 5x3 ô 240 px, Grid_1 (2.5, -49). Diều giấy + lật đật hai bên.
        ["roomcabinet-h"] = new LayoutOverride { containerName = "ruongdochoi", frontName = "", containerCenter = new Vector2(0f, 2.4f), itemScale = 1.0f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.9f),
            grids = { ["Grid_1"] = new Vector2(2.5f, -49f) },
            decor = { ["diereu"] = new Vector3(-770f, 120f, 0.8f), ["latdat"] = new Vector3(760f, -520f, 1f) } },
        // giomayva 1749x2044: giỏ may vá mây mở nắp (lót vải hoa), lòng trái 4x2 + túi dọc phải 1x3 ô 240 px.
        ["jobskit-a"] = new LayoutOverride { containerName = "giomayva", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.85f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-242.5f, -249f), ["Grid_2"] = new Vector2(517.5f, -222f) },
            decor = { ["manocanh"] = new Vector3(-880f, -2110f, 1.4f), ["giolen"] = new Vector3(870f, -2150f, 1.3f) } },
        // hopbarista 1845x1187: hộp gỗ barista mở nắp, ngăn lớn 3x2 + ngăn nhỏ 2x2 ô 240 px.
        ["jobskit-b"] = new LayoutOverride { containerName = "hopbarista", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-302.5f, -182.5f), ["Grid_2"] = new Vector2(523.5f, -182.5f) },
            decor = { ["baocaphe"] = new Vector3(-740f, -1890f, 1.1f), ["chaucay"] = new Vector3(740f, -1880f, 1.1f) } },
        // hopsocuu 1096x1341: hộp sơ cứu mở nắp (tim hồng), lòng 4x3 ô 240 px.
        ["jobskit-c"] = new LayoutOverride { containerName = "hopsocuu", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(0f, -64.5f) },
            decor = { ["gaubong"] = new Vector3(-700f, -330f, 1.4f), ["binhnuoc"] = new Vector3(700f, -360f, 1.4f) } },
        // hopdonghe 1371x1357: hộp đồ nghề 2 tầng, thùng dưới 4x2 + khay trên 4x1 ô 240 px.
        ["jobskit-e"] = new LayoutOverride { containerName = "hopdonghe", frontName = "", containerCenter = new Vector2(0f, 2.4f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-0.5f, -267.5f), ["Grid_2"] = new Vector2(-0.5f, 291.5f) },
            decor = { ["loxe"] = new Vector3(-740f, -420f, 1.1f), ["candau"] = new Vector3(740f, -430f, 1.1f) } },
        // hophoacu 1739x1236: hộp hoạ cụ gỗ mở nắp, ngăn trái 4x2 + ngăn phải 2x2 ô 240 px.
        ["jobskit-d"] = new LayoutOverride { containerName = "hophoacu", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-263.5f, -197f), ["Grid_2"] = new Vector2(522.5f, -197f) },
            decor = { ["giave"] = new Vector3(-720f, -1800f, 1.0f), ["munoi"] = new Vector3(720f, -1850f, 1.0f) } },
        // tuimayanh 1225x1888: túi máy ảnh tím lavender mở khoá kéo, lòng nỉ 3x4 ô 240 px (khoá kéo lòi bên phải).
        ["jobskit-f"] = new LayoutOverride { containerName = "tuimayanh", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.9f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-59.5f, -169f) },
            decor = { ["softbox"] = new Vector3(-840f, -390f, 1.2f), ["cuonphim"] = new Vector3(830f, -680f, 0.9f) } },
        // khaydiasu 926x445: khay sứ, lòng khay ~735x278 px → lưới 5x2 ô 140 px.
        // Bảng 10 ô, món chỉ lấp 9: ô (4,1) tắt, đặt bình sữa (bag_61_01) lên đó.
        ["lunch-f"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 140f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(0f, 6f) },
            decor = { ["bag_61_01"] = new Vector3(280f, 76f, 0.85f) },
        },
        // khaygodungbanh01 1080x712: khay gỗ 3 ngăn cao 564 px → ô 110 px. Ngăn trái 2x5 (Grid_1, ô (1,4) tắt),
        // giữa 3x5 (Grid_2), phải 1x5 (Grid_3). Hộp sô-cô-la (Bag_35_1) gác lên mép trên khay, phía trên ô tắt.
        ["foodinthedish-f"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.9f),
            cellPx = 110f,
            cellSize = 0.95f,
            grids =
            {
                ["Grid_1"] = new Vector2(-339f, 26f),
                ["Grid_2"] = new Vector2(51f, 26f),
                ["Grid_3"] = new Vector2(390f, 26f),
            },
            decor = { ["Bag_35_1"] = new Vector3(-300f, 385f, 0.7f) },
        },
        // khaygo02 1010x747: khay gỗ có quai, lòng ~847x590 px → lưới 5x4 ô 145 px. Bảng khít 20 ô nên 3 đồ trang trí
        // (đĩa dâu, chùm nho, hũ mứt) gác lên mép khay, ngoài lưới.
        ["foodinthedish-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.7f),
            cellPx = 145f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(3f, 12f) },
            decor =
            {
                ["Decor_1_0"] = new Vector3(-400f, 330f, 0.55f),
                ["Decor_4"] = new Vector3(410f, 345f, 0.55f),
                ["Decor_10"] = new Vector3(440f, -320f, 0.6f),
            },
        },
        // Gio01 1241x954: giỏ mây lót khăn, lòng ~765x579 px → lưới 4x3 ô 175 px. Món lấp 11/12 ô: ô (3,2) tắt,
        // đặt hũ mứt (Decor_10) lên đó; giỏ bánh quy và 2 chai nước cam gác ngoài giỏ.
        ["sweetdesert-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 175f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-10f, 49.5f) },
            decor =
            {
                ["Decor_10"] = new Vector3(252.5f, 224.5f, 0.9f),
                ["Decor_5"] = new Vector3(-470f, 370f, 0.6f),
                ["Decor_7"] = new Vector3(540f, -300f, 0.55f),
            },
        },
        ["eventbox-a"] = new LayoutOverride
        {
            // hopquaembe 1726x1737 (vẽ lại style Ch1 2026-12-16, Level 53): lưới 6x5 ô 240 px x 142..1582, y 177..1377 (từ đỉnh) -> tâm (-1, 91.5).
            // hopquaembe_top 1726x360 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô. Vịt, sao, khăn cuộn đứng ở hai góc trước hộp.
            containerName = "hopquaembe",
            containerCenter = new Vector2(0f, 2.4f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.0f,
            grids = { ["Grid_1"] = new Vector2(-1f, 91.5f) },
            decor =
            {
                ["Bag_62_02"] = new Vector3(-870f, -800f, 2.0f),
                ["Decor_90"] = new Vector3(-610f, -930f, 1.5f),
                ["bag_62_01"] = new Vector3(870f, -790f, 1.8f),
            },
        },
        ["eventbox-b"] = new LayoutOverride
        {
            // hopquachucmung 1560x1527 (vẽ lại style Ch1 2026-12-16, Level 52): lưới 5x4 ô 240 px x 177..1377, y 185..1145 (từ đỉnh) -> tâm (-3, 98.5).
            // hopquachucmung_top 1560x382 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô. Bag_63_* + bohoa đứng ở hai góc trước hộp (góc trên vướng nút HUD).
            containerName = "hopquachucmung",
            containerCenter = new Vector2(0f, 2.4f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.15f,
            grids = { ["Grid_1"] = new Vector2(-3f, 98.5f) },
            decor =
            {
                ["Bag_63_3"] = new Vector3(-640f, -840f, 0.9f),
                ["Bag_63_2"] = new Vector3(830f, -620f, 0.9f),
                ["bohoa_1x2"] = new Vector3(-830f, -640f, 0.8f),
            },
        },
        ["eventbox-c"] = new LayoutOverride
        {
            // hopquanoel 1780x1760 (vẽ lại style Ch1 2026-12-16, Level 51): lưới 6x5 ô 240 px x 168..1608, y 197..1397 (từ đỉnh) -> tâm (-2, 83).
            // hopquanoel_top 1780x363 căn đáy-giữa khớp sẵn. khung_o = ảnh một ô. decor_64_* xếp trên vành trên của hộp.
            containerName = "hopquanoel",
            containerCenter = new Vector2(0f, 2.4f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.0f,
            grids = { ["Grid_1"] = new Vector2(-2f, 83f) },
            decor =
            {
                ["decor_64_1"] = new Vector3(-600f, 790f, 0.6f),
                ["decor_64_2"] = new Vector3(-300f, 790f, 0.6f),
                ["decor_64_3"] = new Vector3(0f, 790f, 0.6f),
                ["decor_64_4"] = new Vector3(300f, 790f, 0.6f),
                ["decor_64_5"] = new Vector3(600f, 790f, 0.6f),
            },
        },
        // hopquahalloween 1052x1146: hộp Halloween có nơ, lòng ~873x800 px → lưới 5x5 ô 160 px. Bảng khít 25 ô:
        // Bag_65_1 đặt trên mặt trước hộp, ngoài lưới.
        ["eventbox-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 3.0f),
            cellPx = 160f,
            cellSize = 1.1f,
            grids = { ["Grid_1"] = new Vector2(5.5f, 122f) },
            decor = { ["Bag_65_1"] = new Vector3(-400f, -390f, 0.8f) },
        },
        // khaygochuanbi1 842x661: khay gỗ, lòng ~710x475 px → lưới 4x3 ô 155 px. Bảng 12 ô, đồ dùng 11 ô:
        // ô (3,2) tắt, đặt tấm rong biển; mành tre cuốn cơm đặt dưới khay.
        // khaygochuanbi1 1410x947 (vẽ lại Ch1 2026-12-17, Level 79): khay gỗ quai thừng nhìn từ trên, lòng 4x3 ô 240 px, Grid_1 (-1, -12.5). Bỏ _top. Rong biển + khăn gấp trang trí ngoài mép trên.
        ["sushi-a"] = new LayoutOverride { containerName = "khaygochuanbi1", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-1f, -12.5f) },
            decor = { ["saplarongbien_2x2"] = new Vector3(470f, 640f, 0.45f), ["cuontrecuoncomcuon_2x1"] = new Vector3(-440f, 600f, 0.5f) } },
        // hopgolatruc 1304x738 (vẽ lại Ch1 2026-12-17, Level 82): hộp gỗ tuyết tùng lót lá trúc nhìn từ trên, lòng 4x2 ô 240 px, Grid_1 (-1, 4). Lọ trúc + đèn đá trang trí.
        ["sushi-b"] = new LayoutOverride { containerName = "hopgolatruc", frontName = "", containerCenter = new Vector2(0f, 2.4f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.2f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-1f, 4f) },
            decor = { ["lotre"] = new Vector3(-330f, 515f, 1f), ["denda"] = new Vector3(330f, 515f, 1f) } },
        // khaygochuanbi2 1115x950: khay gỗ đỏ, lòng ~941x685 px (tâm lệch lên 30.5) → lưới 4x3 ô 228 px.
        // Đồ dùng 11/12 ô, không có 3_trang_tri: để trống 1 ô (thắng khi khay hết đồ).
        // thotgodai 1699x678 (vẽ lại Ch1 2026-12-17, Level 80): thớt hinoki dài nhìn từ trên, lòng 5x2 ô 240 px lệch phải, Grid_1 (153.5, 10). Bát chanh + hũ dụng cụ đứng trên mép thớt.
        ["sushi-c"] = new LayoutOverride { containerName = "thotgodai", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.2f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(153.5f, 10f) },
            decor = { ["batchanh"] = new Vector3(-560f, 520f, 0.8f), ["hudungcu"] = new Vector3(600f, 540f, 0.8f) } },
        // mamsushi 1858x889 (vẽ lại Ch1 2026-12-17, Level 81): thớt geta 3x2 bên trái + đĩa gốm hồng 2x2 bên phải, ô 240 px. Grid_1 (-500, 21.5), Grid_2 (442, 2.5).
        ["sushi-d"] = new LayoutOverride { containerName = "mamsushi", frontName = "", containerCenter = new Vector2(0f, 2.4f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-500f, 21.5f), ["Grid_2"] = new Vector2(442f, 2.5f) },
            decor = { ["binhnuoctuong"] = new Vector3(-620f, 640f, 1f), ["binhhoa"] = new Vector3(640f, 650f, 1f) } },
        // diagangnong 1193x1169 (vẽ lại Ch1 2026-12-18, Level 105): đĩa gang xèo xèo trên đế gỗ, lòng 3x3 ô 240 px, Grid_1 (-1.5, -56.5). Cối muối tiêu + giỏ khăn ăn hai bên.
        ["westernfood-a"] = new LayoutOverride { containerName = "diagangnong", frontName = "", containerCenter = new Vector2(0f, 2.2f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.1f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-1.5f, -56.5f) },
            decor = { ["coimuoitieu"] = new Vector3(-660f, -380f, 0.7f), ["gionapkin"] = new Vector3(670f, -420f, 0.7f) } },
        // banprovence 1287x1368 (vẽ lại Ch1 2026-12-18, Level 106): bàn gỗ Provence, khăn viền oải hương Grid_1 4x2 (-1.5, 213) + thớt Grid_2 2x1 (-11.5, -361), ô 240 px. Giỏ rau + cối đá hai bên.
        ["westernfood-b"] = new LayoutOverride { containerName = "banprovence", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.95f, trayCenter = new Vector2(0f, -4.9f),
            grids = { ["Grid_1"] = new Vector2(-1.5f, 213f), ["Grid_2"] = new Vector2(-11.5f, -361f) },
            decor = { ["giorau"] = new Vector3(-430f, -330f, 0.8f), ["coigia"] = new Vector3(420f, -350f, 0.8f) } },
        // thotgodai 1365x653 (vẽ lại Ch1 2026-12-18, Level 104): thớt gỗ dài có rãnh, lòng 5x2 ô 240 px, Grid_1 (-0.5, 8.5). Bình hoa hồng + giỏ que bánh sau thớt.
        ["westernfood-c"] = new LayoutOverride { containerName = "thotgodai", frontName = "", containerCenter = new Vector2(0f, 2.0f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-0.5f, 8.5f) },
            decor = { ["binhhoa"] = new Vector3(-420f, 480f, 1f), ["gioquebanh"] = new Vector3(420f, 480f, 1f) } },
        // thotfondue 1378x903 (vẽ lại Ch1 2026-12-18, Level 103): thớt gỗ tròn góc có tay cầm bên phải, lòng 4x3 ô 240 px, Grid_1 (-123, 12.5); dời khung sang phải 0.54 để lưới vào giữa. Bình sữa + giỏ bánh mì hai bên.
        ["westernfood-d"] = new LayoutOverride { containerName = "thotfondue", frontName = "", containerCenter = new Vector2(0.54f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-123f, 12.5f) },
            decor = { ["binhsua"] = new Vector3(-800f, -40f, 0.8f), ["giobanhmi"] = new Vector3(570f, 320f, 0.7f) } },
        // hopgiaopizza 900x1255: hộp pizza mở nắp, đáy giấy ~676x668 px (tâm lệch -15, -207) → lưới 3x3 ô 200 px; _top là mép trước hộp.
        ["fastfood-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 200f,
            cellSize = 1.2f,
            grids = { ["Grid_1"] = new Vector2(-15f, -207f) },
            frontPx = new Vector2(0f, 0f),
        },
        // khaynhuadoan 1076x848: khay nhựa đỏ, lòng khay ~896x678 px (tâm lệch 0, +10) → lưới 4x3 ô 210 px.
        // khaygaran 1697x613: khay nhựa dài lót giấy ca-rô, Grid_1 5x2 ô 240 px.
        ["fastfood-b"] = new LayoutOverride { containerName = "khaygaran", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(0f, 1f) },
            decor = { ["hopkhanuot"] = new Vector3(-700f, -1770f, 1.0f), ["tuongot"] = new Vector3(700f, -1760f, 1.0f) } },
        // diasutrang 1474x1183: đĩa sứ tròn trên khăn caro, lòng đĩa ~1140 px (tâm lệch -27, +13) → lưới 4x3 ô 215 px nằm trong đĩa.
        // khayburger 1615x821: khay giấy burger lót giấy kẻ ô (3x2) + đế lót cốc bầu dục (1x2) ô 240 px.
        ["fastfood-c"] = new LayoutOverride { containerName = "khayburger", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-254.7f, 0.2f), ["Grid_2"] = new Vector2(524.1f, -7.4f) },
            decor = { ["lomutat"] = new Vector3(-700f, -1760f, 1.0f), ["hopkhangiay"] = new Vector3(700f, -1770f, 1.0f) } },
        // diataco 808x594: khay đỏ lót giấy hoa văn, lòng giấy ~661x447 px (tâm lệch -29, +23) → lưới 3x2 ô 200 px.
        ["fastfood-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.8f),
            cellPx = 200f,
            cellSize = 2.0f,
            grids = { ["Grid_1"] = new Vector2(-29f, 23f) },
        },
        // hopgodungdove 716x1020: vali gỗ mở nắp. Ngăn dưới ~622x453 px → Grid_1 4x3; nắp ~640x314 px → Grid_2 3x2 + Grid_3 1x2 cạnh nhau. Ô 145 px.
        // _top/_bot chưa rõ vị trí nên không dùng.
        ["painting-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.2f),
            cellPx = 145f,
            cellSize = 1.1f,
            frontName = "",
            grids =
            {
                ["Grid_1"] = new Vector2(-18f, -130f),
                ["Grid_2"] = new Vector2(-97f, 330f),
                ["Grid_3"] = new Vector2(212f, 330f),
            },
        },
        // khungtranhtreotuong 788x799: khung tranh viền vàng, lòng ~708x697 px (tâm lệch +1, +10) → lưới 3x3 ô 220 px.
        ["painting-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.8f),
            cellPx = 220f,
            cellSize = 2.2f,
            grids = { ["Grid_1"] = new Vector2(1f, 10f) },
        },
        // giaketranh 628x247: kệ gỗ treo tường, mặt kệ ~529 px ở y=72 → lưới 3x2 ô 170 px đặt NGỒI TRÊN kệ.
        ["painting-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 0.6f),
            cellPx = 170f,
            cellSize = 1.8f,
            grids = { ["Grid_1"] = new Vector2(7f, 221f) },
        },
        // giagovetranh 819x1238: giá vẽ, mặt bảng ~482x698 px (tâm lệch +6, +115) → lưới 2x3 ô 220 px; _top là kẹp trên đỉnh tranh.
        ["painting-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 220f,
            cellSize = 1.4f,
            grids = { ["Grid_1"] = new Vector2(6f, 115f) },
            frontPx = new Vector2(0f, 1076f),
        },
        // banhoc 1547x827 (vẽ lại Ch1 2026-12-17, Level 76): bàn học gỗ mật ong viền vàng bơ nhìn từ trên, lòng 6x3 ô 240 px, Grid_1 (-1.5, 0.5). Chậu xương rồng trang trí đặt ngoài mép trên phải.
        ["desk-a"] = new LayoutOverride { containerName = "banhoc", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.95f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-1.5f, 0.5f) },
            decor = { ["chausendatrangtri_1x1"] = new Vector3(640f, 540f, 1f) } },
        // bandocsach 1365x1135 (vẽ lại Ch1 2026-12-17, Level 75): bàn học thấp mint nhìn từ trên, lòng 5x4 ô 240 px, Grid_1 (0.5, 0.5).
        ["desk-b"] = new LayoutOverride { containerName = "bandocsach", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(0.5f, 0.5f) } },
        // bannho 1274x1034 (vẽ lại Ch1 2026-12-17, Level 77): bàn nhỏ viền đào lượn sóng nhìn từ trên, lòng 4x3 ô 240 px, Grid_1 (0, 4).
        ["desk-c"] = new LayoutOverride { containerName = "bannho", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.2f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(0f, 4f) } },
        // bankempadvakego 965x756: bàn có kệ trên + tấm lót xanh. Lót: Grid_1 2x2 + Grid_2 1x2; kệ: Grid_3, Grid_4 2x1. Ô 140 px.
        ["desk-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.8f),
            cellPx = 140f,
            cellSize = 1.35f,
            grids =
            {
                ["Grid_1"] = new Vector2(-185f, 13f),
                ["Grid_2"] = new Vector2(172f, 13f),
                ["Grid_3"] = new Vector2(-190f, 295f),
                ["Grid_4"] = new Vector2(190f, 295f),
            },
        },
        // sancovienda 1263x951 (vẽ lại Ch1 2026-12-18, Level 86): mảng cỏ viền đá nhìn từ trên, lòng 4x3 ô 240 px, Grid_1 (-10.5, 23.5). Cuộn ống nước + máng chim ăn trang trí.
        ["garden-a"] = new LayoutOverride { containerName = "sancovienda", frontName = "", containerCenter = new Vector2(0f, 2.4f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.1f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-10.5f, 23.5f) },
            decor = { ["cuonongnuoc"] = new Vector3(-380f, 610f, 1f), ["maychimmoi"] = new Vector3(380f, 630f, 1f) } },
        // sangohien 1163x1180 (vẽ lại Ch1 2026-12-18, Level 85): sàn gỗ hiên vuông nhìn từ trên, lòng 4x4 ô 240 px, Grid_1 (0.5, 4). Nhà chim + chồng chậu đất trang trí.
        ["garden-b"] = new LayoutOverride { containerName = "sangohien", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.95f, trayCenter = new Vector2(0f, -4.9f),
            grids = { ["Grid_1"] = new Vector2(0.5f, 4f) },
            decor = { ["chimchuong"] = new Vector3(-400f, 700f, 1f), ["chongchauda"] = new Vector3(400f, 690f, 1f) } },
        // giomaythuhoach 1672x986 (vẽ lại Ch1 2026-12-18, Level 87): giỏ mây thu hoạch lót khăn caro nhìn từ trên, lòng 5x3 ô 240 px, Grid_1 (-5, 17). Thùng táo + ủng vườn trang trí.
        ["garden-c"] = new LayoutOverride { containerName = "giomaythuhoach", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.1f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-5f, 17f) },
            decor = { ["thungtao"] = new Vector3(-380f, 640f, 1f), ["ungvuon"] = new Vector3(380f, 640f, 1f) } },
        // xehoago 1544x1577 (vẽ lại Ch1 2026-12-18, Level 88): xe hoa gỗ hai tầng nhìn thẳng, kệ trên 5x1 Grid_1 (-7, 316.5), tủ dưới 5x2 Grid_2 (-7, -116.5), ô 240 px. Xô hoa + bảng phấn trang trí bên bánh xe.
        ["garden-d"] = new LayoutOverride { containerName = "xehoago", frontName = "", containerCenter = new Vector2(0f, 2.1f), itemScale = 1.07f, cellPx = 240f, cellSize = 1f, trayCenter = new Vector2(0f, -4.9f),
            grids = { ["Grid_1"] = new Vector2(-7f, 316.5f), ["Grid_2"] = new Vector2(-7f, -116.5f) },
            decor = { ["xohoatron"] = new Vector3(-830f, -690f, 0.9f), ["bangphanve"] = new Vector3(830f, -700f, 0.9f) } },

        // ---- Đợt 4: ngoài lineup ----
        // matbanmoc 1030x803 (vẽ lại Ch1 2026-12-18, Level 93): mặt bàn gỗ thông có khăn trải giữa, lòng 4x3 ô 240 px, Grid_1 (3, 7.5). Bình sữa bò + thùng táo xanh trang trí.
        ["afternoonbreak-a"] = new LayoutOverride { containerName = "matbanmoc", frontName = "", containerCenter = new Vector2(0f, 2.2f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.2f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(3f, 7.5f) },
            decor = { ["binhsuabo"] = new Vector3(-330f, 590f, 1f), ["thungtaoxanh"] = new Vector3(330f, 590f, 1f) } },
        // thotgophucvu 1348x870 (vẽ lại Ch1 2026-12-18, Level 91): thớt gỗ sồi có tay cầm bên phải, lòng 4x3 ô 240 px, Grid_1 (-121, 2). Dời khung sang phải 0.53 để lưới vào giữa. Bình nước ép + lọ hoa đậu thơm trang trí.
        ["afternoonbreak-b"] = new LayoutOverride { containerName = "thotgophucvu", frontName = "", containerCenter = new Vector2(0.53f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-121f, 2f) },
            decor = { ["binhnuocep"] = new Vector3(-500f, 620f, 1f), ["lohoadauthom"] = new Vector3(260f, 620f, 1f) } },
        // khaygoquay 1227x596 (vẽ lại Ch1 2026-12-18, Level 92): khay gỗ óc chó có quai hai bên, lòng 4x2 ô 240 px, Grid_1 (-0.5, -5). Bao cà phê + bánh kem chuông kính trang trí.
        ["afternoonbreak-c"] = new LayoutOverride { containerName = "khaygoquay", frontName = "", containerCenter = new Vector2(0f, 2.2f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.25f, trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-0.5f, -5f) },
            decor = { ["baocafe"] = new Vector3(-330f, 500f, 1f), ["banhkemchuong"] = new Vector3(330f, 510f, 1f) } },
        ["afternoonbreak-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 175f,
            cellSize = 1.5f,
            frontPx = new Vector2(0f, 28f),
            grids = { ["Grid_1"] = new Vector2(4f, 12f) },
        },
        // khaygo 1544x1209 (reskin Neat Pack 2026-12-16, khay gỗ mật ong nhìn từ trên): lòng 5x4 ô 240 px x 171..1371, y 127..1087.
        ["campcook-a"] = new LayoutOverride
        {
            containerName = "khaygo",
            frontName = "",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 240f,
            cellSize = 1.35f,
            grids = { ["Grid_1"] = new Vector2(-1f, -2.5f) },
        },
        // thotgodoan 1617x1178 (reskin Neat Pack 2026-12-16, thớt gỗ có rãnh, tay cầm phải): lòng 5x4 ô 240 px x 105..1305, y 101..1061.
        ["campcook-b"] = new LayoutOverride
        {
            containerName = "thotgodoan",
            frontName = "",
            containerCenter = new Vector2(0.5f, 2.6f),
            cellPx = 240f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-103.5f, 8f) },
        },
        // khaygodoan 1250x1144 (reskin Neat Pack 2026-12-16, khay cabin gỗ anh đào): lòng 4x4 ô 240 px x 144..1104, y 95..1055.
        ["campcook-c"] = new LayoutOverride
        {
            containerName = "khaygodoan",
            frontName = "",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 240f,
            cellSize = 1.5f,
            grids = { ["Grid_1"] = new Vector2(-1f, -3f) },
        },
        ["campcook-d"] = new LayoutOverride
        {
            // bepluacamping_4 1696x1512 (reskin Neat Pack 2026-12-16, bếp lửa đá chữ nhật có vỉ): lòng 5x4 ô 240 px x 238..1438, y 253..1213.
            containerCenter = new Vector2(0f, 2.5f),
            cellPx = 240f,
            cellSize = 1.2f,
            containerName = "bepluacamping_4",
            frontName = "",
            grids = { ["Grid_1"] = new Vector2(-10f, 23f) },
            underlays = { ["bepluacamping_glow"] = new Vector3(0f, 0f, 1.25f) },
        },
        ["eventgift-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 205f,
            cellSize = 1.4f,
            frontPx = new Vector2(0f, 51f),
            grids = { ["Grid_1"] = new Vector2(0f, 49f) },
        },
        ["eventgift-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 205f,
            cellSize = 1.25f,
            grids = { ["Grid_1"] = new Vector2(0f, -34f) },
        },
        ["eventgift-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 125f,
            cellSize = 0.85f,
            frontName = "",
            grids =
            {
                ["Grid_1"] = new Vector2(-233f, -93f), ["Grid_2"] = new Vector2(43f, -93f),
                ["Grid_3"] = new Vector2(-233f, 242f), ["Grid_4"] = new Vector2(43f, 242f),
                ["Grid_5"] = new Vector2(259f, 50f),
            },
        },
        ["eventgift-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 135f,
            cellSize = 0.85f,
            grids = { ["Grid_1"] = new Vector2(-232f, -136f), ["Grid_2"] = new Vector2(222f, -136f) },
        },
        // khaygiaynugget 1541x770: khay giấy đồ ăn nhanh, ngăn lót giấy (3x2) + ngăn cốc/sốt (2x2) ô 240 px.
        ["fastfood-e"] = new LayoutOverride { containerName = "khaygiaynugget", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-279.6f, 20.5f), ["Grid_2"] = new Vector2(412.4f, 20.5f) },
            decor = { ["hopkhangiay"] = new Vector3(-700f, -1770f, 1.0f), ["onghut"] = new Vector3(700f, -1760f, 1.0f) } },
        // khanxanhmac 1135x1228: khăn ca-rô xanh, lót nồi tròn (2x2) ở trên + thớt bánh mì (2x1) ở dưới, ô 240 px.
        ["fastfood-f"] = new LayoutOverride { containerName = "khanxanhmac", frontName = "", containerCenter = new Vector2(0f, 2.0f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-3.6f, 224.5f), ["Grid_2"] = new Vector2(0.1f, -313.2f) },
            decor = { ["gangtay"] = new Vector3(-740f, -80f, 1.1f), ["lotieu"] = new Vector3(740f, -60f, 1.1f) } },
        // giomaytaco 1451x742: giỏ mây lót giấy (2x2) + đế lót cốc bầu dục (1x2) ô 240 px.
        ["fastfood-g"] = new LayoutOverride { containerName = "giomaytaco", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-231.5f, 40.2f), ["Grid_2"] = new Vector2(363.4f, 8.8f) },
            decor = { ["xuongrongtaithotho"] = new Vector3(-700f, -1760f, 1.0f), ["binhhoagiay"] = new Vector3(700f, -1760f, 1.0f) } },
        // thotgotiec 1567x663: thớt gỗ tiệc trên khăn sọc, Grid_1 4x2 ô 240 px.
        ["fastfood-h"] = new LayoutOverride { containerName = "thotgotiec", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-0.5f, 28.5f) },
            decor = { ["xuongrong"] = new Vector3(-700f, -1760f, 1.0f), ["maracas"] = new Vector3(700f, -1770f, 1.0f) } },
        ["festival-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            containerName = "khantraibandailephucsinh",
            cellPx = 185f,
            cellSize = 1.0f,
            grids = { ["Grid_1"] = new Vector2(0f, 124f) },
        },
        ["festival-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            containerName = "khantraibananletaon",
            frontName = "",
            cellPx = 250f,
            cellSize = 1.4f,
            grids = { ["Grid_1"] = new Vector2(0f, 86f) },
            decor = { ["khantraibananletaon_top"] = new Vector3(0f, 86f, 1f) },
        },
        ["festival-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            containerName = "khantraibanangiangsinh",
            cellPx = 210f,
            cellSize = 1.6f,
            grids = { ["Grid_1"] = new Vector2(0f, 0f) },
        },
        ["festival-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.5f),
            cellPx = 260f,
            cellSize = 1.1f,
            grids =
            {
                ["Grid_1"] = new Vector2(0f, 378f),
                ["Grid_2"] = new Vector2(-300f, -160f),
                ["Grid_3"] = new Vector2(300f, -160f),
            },
        },
        ["foodinthedish-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 150f,
            cellSize = 1.2f,
            grids = { ["Grid_1"] = new Vector2(0f, 27f) },
        },
        ["foodinthedish-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 140f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(7f, 33f) },
        },
        ["foodinthedish-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 115f,
            cellSize = 1.2f,
            grids = { ["Grid_1"] = new Vector2(0f, 0f) },
        },
        // trangsojournal01 1676x1105 (vẽ lại style Ch1 2026-12-17, Level 74): sổ nhật ký bìa vải xanh rêu, 2 trang 3x4, ô 240 px.
        ["journal-a"] = new LayoutOverride
        {
            containerName = "trangsojournal01",
            frontName = "",
            containerCenter = new Vector2(0f, 2.4f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.1f,
            trayCenter = new Vector2(0f, -5.0f),
            grids =
            {
                ["Grid_1"] = new Vector2(-382f, 10.5f),
                ["Grid_2"] = new Vector2(381f, 10.5f),
            },
        },
        // trangsosticker01 1892x1102 (vẽ lại style Ch1 2026-12-17, Level 73): sổ sticker 2 trang, trái 3x4 + phải 4x4, ô 240 px.
        ["journal-b"] = new LayoutOverride
        {
            containerName = "trangsosticker01",
            frontName = "",
            containerCenter = new Vector2(0f, 2.4f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.2f,
            trayCenter = new Vector2(0f, -4.7f),
            grids =
            {
                ["Grid_1"] = new Vector2(-517f, 8f),
                ["Grid_2"] = new Vector2(388f, 8f),
            },
        },
        // ngankeotucochianhieungan 1890x1799 (vẽ lại Ch1 2026-12-17, Level 78): khay gỗ 5 ngăn nhìn từ trên, ô 240 px, vách 32 px.
        ["journal-c"] = new LayoutOverride { containerName = "ngankeotucochianhieungan", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.75f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-509f, 158.5f), ["Grid_2"] = new Vector2(-509f, -473.5f), ["Grid_3"] = new Vector2(123f, 278.5f), ["Grid_4"] = new Vector2(123f, -353.5f), ["Grid_5"] = new Vector2(635f, 278.5f) } },
        ["lunch-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 180f,
            cellSize = 1.5f,
            grids = { ["Grid_1"] = new Vector2(-8f, -9f) },
        },
        // hopgiunhiet 1548x1429 (vẽ lại style Ch1 2026-12-16, Level 65): hộp giữ nhiệt mint 3 ngăn nhìn từ trên, ô 240 px.
        ["lunchbox-d"] = new LayoutOverride
        {
            containerName = "hopgiunhiet",
            frontName = "",
            containerCenter = new Vector2(0f, 2.7f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 0.95f,
            trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(10f, 287.5f), ["Grid_2"] = new Vector2(-285f, -313.5f), ["Grid_3"] = new Vector2(306f, -313.5f) },
        },
        ["noodle-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 230f,
            cellSize = 1.8f,
            grids = { ["Grid_1"] = new Vector2(20f, -10f) },
        },
        ["noodle-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 160f,
            cellSize = 1.6f,
            grids = { ["Grid_1"] = new Vector2(0f, 8f) },
        },
        ["noodle-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 220f,
            cellSize = 1.9f,
            frontPx = new Vector2(-1f, 106f),
            grids = { ["Grid_1"] = new Vector2(-2f, 40f) },
        },
        ["noodle-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 210f,
            cellSize = 1.8f,
            frontPx = new Vector2(3f, 46f),
            grids = { ["Grid_1"] = new Vector2(0f, 28f) },
        },
        ["packagedelivery-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.8f),
            cellPx = 125f,
            cellSize = 0.85f,
            grids = { ["Grid_1"] = new Vector2(-4f, -135f) },
        },
        ["packagedelivery-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 120f,
            cellSize = 0.85f,
            grids =
            {
                ["Grid_1"] = new Vector2(-238f, -104f),
                ["Grid_2"] = new Vector2(162f, -104f),
            },
        },
        ["packagedelivery-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 130f,
            cellSize = 0.88f,
            grids =
            {
                ["Grid_1"] = new Vector2(-251f, 258f),
                ["Grid_2"] = new Vector2(48f, 258f),
                ["Grid_3"] = new Vector2(-251f, -99f),
                ["Grid_4"] = new Vector2(48f, -99f),
                ["Grid_5"] = new Vector2(285f, 58f),
            },
        },
        ["packagedelivery-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 140f,
            cellSize = 1.25f,
            grids = { ["Grid_1"] = new Vector2(12f, 66f) },
        },
        ["packagedelivery-e"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 170f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-6f, 79f) },
        },
        // thamphongkhachlon 1375x1201 (quây gỗ cho mèo, Neat Pack 2026-12-15): lòng trơn x 88..1287, y 88..1047
        // -> 5x4 ô 240 px, tâm lưới (0, +33). _top 1375x161 là dải đáy, căn đáy-giữa.
        ["petspace-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.9f),
            cellPx = 240f,
            cellSize = 1.65f,
            grids = { ["Grid_1"] = new Vector2(0f, 33f) },
        },
        // chaukinhthuytinhcoraicat 1652x1468 (bể kính hamster, Neat Pack 2026-12-15): lòng cát x 106..1544, y 241..1200
        // -> 6x4 ô 240 px, tâm lưới (-1, +13.5). _top 1652x278 (vách kính trước) căn đáy-giữa.
        ["petspace-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.8f),
            cellPx = 240f,
            cellSize = 1.4f,
            grids = { ["Grid_1"] = new Vector2(-1f, 13.5f) },
        },
        // sanchoichocho 1448x1307 (sân rào gỗ cho chó, Neat Pack 2026-12-15): lòng cỏ x 112..1335, y 139..1143;
        // lưới 5x4 ô 240 px đặt x 124..1324, y 161.5..1121.5 -> tâm lưới (0, +12). _top 1448x202 là dải đáy, căn đáy-giữa.
        ["petspace-c"] = new LayoutOverride
        {
            containerName = "sanchoichocho",
            containerCenter = new Vector2(0f, 3.0f),
            cellPx = 240f,
            cellSize = 1.5f,
            grids = { ["Grid_1"] = new Vector2(0f, 12f) },
        },
        // Không có khung. Bể cá (khoá, đặt sẵn) chiếm Grid_1.
        // luongvuongo 1646x1068 (luống vườn gỗ, Neat Pack 2026-12-15): lòng cỏ x 102..1542, y 153..872
        // -> 6x3 ô 240 px, tâm lưới (-0.5, +21). _top 1646x206 (tấm ván trước) căn đáy-giữa. Chậu đá KHÓA ở nửa trái.
        ["petspace-d"] = new LayoutOverride
        {
            containerName = "luongvuongo",
            containerCenter = new Vector2(0f, 3.0f),
            cellPx = 240f,
            cellSize = 1.4f,
            grids =
            {
                ["Grid_1"] = new Vector2(-0.5f, 21f),
            },
        },
        // chuongthogo 1385x1363 (chuồng thỏ gỗ lót rơm, Neat Pack 2026-12-15): lòng rơm x 92..1291, y 175..1134
        // -> 5x4 ô 240 px, tâm lưới (-0.5, +26.5). _top 1385x235 (cổng + ván trước) căn đáy-giữa.
        ["petspace-e"] = new LayoutOverride
        {
            containerName = "chuongthogo",
            containerCenter = new Vector2(0f, 2.95f),
            cellPx = 240f,
            cellSize = 1.45f,
            grids = { ["Grid_1"] = new Vector2(-0.5f, 26.5f) },
        },
        // bancatlong 1611x1245 (bàn chăm sóc thú cưng, Neat Pack 2026-12-15): thảm x 85..1524, y 135..1094
        // -> 6x4 ô 240 px, tâm lưới (-0.5, +7.5). _top 1611x161 căn đáy-giữa.
        ["petspace-f"] = new LayoutOverride
        {
            containerName = "bancatlong",
            containerCenter = new Vector2(0f, 2.9f),
            cellPx = 240f,
            cellSize = 1.4f,
            grids = { ["Grid_1"] = new Vector2(-0.5f, 7.5f) },
        },
        // Chapter 7 · tulanhdotuoi01 1564x1769 (reskin Neat Pack): lòng tủ x 69..1029; Grid_3 4x1 y 127..367,
        // Grid_1 4x2 y 424..904, Grid_2 4x2 y 959..1439 -> ô 240 px. _top 1564x330 cắt ở y 1439, căn đáy.
        ["thefridge-a"] = new LayoutOverride
        {
            containerName = "tulanhdotuoi01",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 240f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-233f, 220.5f), ["Grid_2"] = new Vector2(-233f, -314.5f), ["Grid_3"] = new Vector2(-233f, 637.5f) },
        },
        // tulanh2ngancaocap01 1829x1623 (reskin Neat Pack, tủ 2 cánh mint): lòng x 408..1408, ô 200 px.
        // Grid_2 kệ 1 y 162..362, Grid_3 kệ 2 y 404..604, Grid_4 kệ 3 y 653..853, Grid_1 5x2 y 910..1310. _top 1829x313 cắt ở y 1310.
        ["thefridge-d"] = new LayoutOverride
        {
            containerName = "tulanh2ngancaocap01",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 200f,
            cellSize = 1.1f,
            grids = { ["Grid_1"] = new Vector2(-6.5f, -298.5f), ["Grid_2"] = new Vector2(-6.5f, 549.5f), ["Grid_3"] = new Vector2(-6.5f, 307.5f), ["Grid_4"] = new Vector2(-6.5f, 58.5f) },
        },
        // canhcuatulanhcovua01 1970x1538 (reskin Neat Pack, tủ vàng bơ cửa mở phải): 6 kệ cánh cửa, ô 200 px.
        // Kệ (x0,y0,x1,y1): hàng 1 (1018,199,1418,599) (1475,199,1875,599); hàng 2 y 695..1095; hàng 3 2x1 y 1186..1386.
        // Thanh chắn: ngan1 901x102 góc (996,505); ngan2_3 901x99 góc (996,1006) và (996,1308) -> tâm, gốc = tâm khung, y lên.
        ["thefridge-b"] = new LayoutOverride
        {
            containerName = "canhcuatulanhcovua01",
            frontName = "",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 200f,
            cellSize = 1.0f,
            grids = { ["Grid_1"] = new Vector2(233f, 370f), ["Grid_2"] = new Vector2(690f, 370f), ["Grid_3"] = new Vector2(233f, -126f), ["Grid_4"] = new Vector2(690f, -126f), ["Grid_5"] = new Vector2(233f, -517f), ["Grid_6"] = new Vector2(690f, -517f) },
            overlays = { ["canhcuatulanhngan1"] = new Vector3(461.5f, 213f, 0f), ["canhcuatulanhngan2_3"] = new Vector3(461.5f, -286.5f, 0f), ["canhcuatulanhngan2_3#2"] = new Vector3(461.5f, -588.5f, 0f) },
        },
        // L178 level mới · tulanhmealprep 1255x1970 (tủ lavender 1 cánh), ô 240 px. Kệ 1 (73,168,1033,648), kệ 2 (73,737,1033,1217),
        // ngăn kéo trái (71,1316,551,1796), phải (560,1316,1040,1796). _top 1255x382 cắt ở y 1588 (mặt ngăn kéo), căn đáy.
        ["thefridge-e"] = new LayoutOverride
        {
            containerName = "tulanhmealprep",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 240f,
            cellSize = 1.15f,
            grids = { ["Grid_1"] = new Vector2(-74.5f, 577f), ["Grid_2"] = new Vector2(-74.5f, 8f), ["Grid_3"] = new Vector2(-316.5f, -571f), ["Grid_4"] = new Vector2(172.5f, -571f) },
        },
        // L179 level mới · tumatcuakinh 1767x1495 (tủ mát teal cửa kính mở phải), ô 240 px.
        // Kệ 1 (102,218,1542,698), kệ 2 (102,776,1542,1256). Không có _top.
        ["thefridge-f"] = new LayoutOverride
        {
            containerName = "tumatcuakinh",
            frontName = "",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 240f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-61.5f, 289.5f), ["Grid_2"] = new Vector2(-61.5f, -268.5f) },
        },
        // L180 level mới · kegocchuthap 1573x2312 (kệ chữ thập, style Ch1), ô 240 px, đáy lưới = giữa sàn hộp.
        // Grid_1 2x2 trên (-1.5, 693), Grid_2 5x2 giữa (1.5, 49), Grid_3 3x2 dưới (0.5, -582). _top_1/2/3 = ván trước từng hộp.
        ["cozycorners-e"] = new LayoutOverride
        {
            containerName = "kegocchuthap",
            frontName = "",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 0.75f,
            trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-1.5f, 693f), ["Grid_2"] = new Vector2(1.5f, 49f), ["Grid_3"] = new Vector2(0.5f, -582f) },
            overlays = { ["kegocchuthap_top_1"] = new Vector2(-0.5f, 346.5f), ["kegocchuthap_top_2"] = new Vector2(0f, -289f), ["kegocchuthap_top_3"] = new Vector2(0f, -927f) },
        },
        // L181 level mới · kevuonggodia 2051x1556 (kệ vuông 2 hàng x 3 ngăn), ô 240 px. Grid_1 4x2 = mặt trên kệ (lưới nằm trên ảnh),
        // Grid_2/3/4 2x2 = hàng ngăn trên; hàng dưới là decor đĩa xếp (3_trang_tri, sau _top_2).
        ["cozycorners-f"] = new LayoutOverride
        {
            containerName = "kevuonggodia",
            frontName = "",
            containerCenter = new Vector2(0f, 2.0f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 0.85f,
            trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-1.8f, 944.6f), ["Grid_2"] = new Vector2(-604.3f, 317.3f), ["Grid_3"] = new Vector2(-0.9f, 317.3f), ["Grid_4"] = new Vector2(602.4f, 317.3f) },
            overlays = { ["kevuonggodia_top_1"] = new Vector2(0.5f, -13.5f), ["kevuonggodia_top_2"] = new Vector2(0f, -639f) },
            decor =
            {
                ["decordiaxep01_2x2"] = new Vector3(-604.5f, -339.5f, 1f),
                ["decordiaxep02_2x2"] = new Vector3(-0.5f, -326.5f, 1f),
                ["decordiaxep03_2x2"] = new Vector3(602.5f, -326.5f, 1f),
            },
        },
        // hopcommint 1287x1209 (Level 66 Sandwich Box, 2026-12-17): hộp cơm mint 2 ngăn nhìn từ trên, mỗi ngăn 2x4 ô 240 px.
        ["lunchbox-f"] = new LayoutOverride { containerName = "hopcommint", frontName = "", containerCenter = new Vector2(0f, 2.6f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-261.5f, -13.5f), ["Grid_2"] = new Vector2(262.5f, -13.5f) } },
        // thungtaogo 1373x1413 (level mới 2026-12-17, Level 71 Orchard Juice Crate): thùng gỗ đỏ nâu nhìn từ trên, lòng 4x4 ô 240 px, Grid_1 (-0.5, 0.5).
        ["farmproduct-e"] = new LayoutOverride { containerName = "thungtaogo", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.1f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-0.5f, 0.5f) } },
        // thungquaida 1461x1548 (level mới 2026-12-17, Level 72 Mill & Bakery): thùng gỗ quai da góc đồng nhìn từ trên, lòng 4x5 ô 240 px, Grid_1 (-1.5, -2).
        ["farmproduct-f"] = new LayoutOverride { containerName = "thungquaida", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.95f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-1.5f, -2f) } },
        // quaysushi 1496x795 (level mới 2026-12-17, Level 83 Nigiri Counter): quầy hinoki chân thấp nhìn từ trên, vách ngăn bên phải. Grid_1 4x2 (-160, 34.5), Grid_2 1x2 (522, 34.5), ô 240 px.
        ["sushi-e"] = new LayoutOverride { containerName = "quaysushi", frontName = "", containerCenter = new Vector2(0f, 2.4f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.1f, trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-160f, 34.5f), ["Grid_2"] = new Vector2(522f, 34.5f) },
            decor = { ["amtra"] = new Vector3(-330f, 560f, 0.9f), ["chaytre"] = new Vector3(330f, 580f, 0.9f) } },
        // khaysonmai 1236x953 (level mới 2026-12-18, Level 84 Chirashi Bowl): khay sơn mài đỏ pastel có vách ngăn. Grid_1 3x3 (-153, -8.5), Grid_2 1x3 (400, -8.5), ô 240 px.
        ["sushi-f"] = new LayoutOverride { containerName = "khaysonmai", frontName = "", containerCenter = new Vector2(0f, 2.6f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-153f, -8.5f), ["Grid_2"] = new Vector2(400f, -8.5f) },
            decor = { ["khangapsong"] = new Vector3(-330f, 590f, 0.9f), ["duagacdua"] = new Vector3(330f, 580f, 0.9f) } },
        // bongobaucua 1511x1534 (vẽ mới Ch1 2026-12-18, Level 89 level mới): cửa sổ bếp, thùng gỗ trên bậu cửa, lòng 4x2 ô 240 px, Grid_1 (-11.5, -298). Cối giã rau thơm + bó thảo mộc khô trang trí.
        ["garden-e"] = new LayoutOverride { containerName = "bongobaucua", frontName = "", containerCenter = new Vector2(0f, 2.1f), itemScale = 1.07f, cellPx = 240f, cellSize = 1f, trayCenter = new Vector2(0f, -4.9f),
            grids = { ["Grid_1"] = new Vector2(-11.5f, -298f) },
            decor = { ["coigiathaomoc"] = new Vector3(-760f, -700f, 0.8f), ["bothaomockho"] = new Vector3(780f, 150f, 0.75f) } },
        // kenhakinh 1277x1741 (vẽ mới Ch1 2026-12-18, Level 90 level mới): kệ gỗ trắng nhà kính 2 tầng nhìn thẳng, tầng trên 3x2 Grid_1 (-32.5, 422.5), tầng dưới 4x3 Grid_2 (-27.5, -278.5), ô 240 px. Nhiệt kế treo + chồng chậu đất trang trí.
        ["garden-f"] = new LayoutOverride { containerName = "kenhakinh", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.88f, trayCenter = new Vector2(0f, -5.1f),
            grids = { ["Grid_1"] = new Vector2(-32.5f, 422.5f), ["Grid_2"] = new Vector2(-27.5f, -278.5f) },
            decor = { ["nhietketreo"] = new Vector3(-820f, 300f, 1f), ["chongchaubay"] = new Vector3(840f, -760f, 0.8f) } },
        // tudong01 1720x1613 (reskin Neat Pack, tủ đông xanh baby): lòng 6x4 ô 240 px x 140..1580, y 374..1334
        // -> tâm lưới (0, -47.5). _top 1720x289 cắt ở y 1324, căn đáy.
        ["thefridge-c"] = new LayoutOverride
        {
            containerName = "tudong01",
            containerCenter = new Vector2(0f, 2.5f),
            cellPx = 240f,
            cellSize = 1.35f,
            grids = { ["Grid_1"] = new Vector2(0f, -47.5f) },
        },
        // giopicnic 1054x736 (ChatGPT, lấy từ hộp thumbnail 13): lưới 5x3 ô 144 px, tâm (-5, 13). _top 1054x165.
        ["picnic-a"] = new LayoutOverride
        {
            containerName = "giopicnic",
            frontName = "giopicnic_top",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.36f,
            cellPx = 144f,
            cellSize = 0.95f,
            grids = { ["Grid_1"] = new Vector2(-5f, 13f) },
        },
        // hopcompicnic 1094x744 (ChatGPT, lấy từ hộp thumbnail 14, khay gỗ 2 ngăn): ngăn 3x3 tâm (-244, 46), (243, 46). _top 1094x202.
        ["picnic-b"] = new LayoutOverride
        {
            containerName = "hopcompicnic",
            frontName = "hopcompicnic_top",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.36f,
            cellPx = 144f,
            cellSize = 0.95f,
            grids = { ["Grid_1"] = new Vector2(-244f, 46f), ["Grid_2"] = new Vector2(243f, 46f) },
        },
        // thunggiulanh 1083x964 (ChatGPT, lấy từ hộp thumbnail 15): lưới 5x4 tâm (-1, -1). _top 1083x193.
        ["picnic-c"] = new LayoutOverride
        {
            containerName = "thunggiulanh",
            frontName = "thunggiulanh_top",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.36f,
            cellPx = 144f,
            cellSize = 0.95f,
            grids = { ["Grid_1"] = new Vector2(-1f, -1f) },
        },
        // hoptrangmieng 942x923 (ChatGPT, lấy từ hộp thumbnail 16): lưới 5x4 tâm (-4, 25). _top 942x198.
        ["picnic-d"] = new LayoutOverride
        {
            containerName = "hoptrangmieng",
            frontName = "hoptrangmieng_top",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.36f,
            cellPx = 144f,
            cellSize = 0.95f,
            grids = { ["Grid_1"] = new Vector2(-4f, 25f) },
        },
        // L17. khaypicnic 1116x866 (ChatGPT, lấy từ hộp thumbnail 17; khối đựng cốc che 3 ô inactive góc trên-phải):
        // lưới 6x4 tâm (-2, 40). _top 1116x185.
        ["picnic-i"] = new LayoutOverride
        {
            containerName = "khaypicnic",
            frontName = "khaypicnic_top",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.36f,
            cellPx = 144f,
            cellSize = 0.95f,
            grids = { ["Grid_1"] = new Vector2(-2f, 40f) },
        },
        // L18. balopicnic 1053x1363 (ChatGPT, lấy từ hộp thumbnail 18), _top 1053x306. Ảnh cao nên ô 0.85.
        // Grid_1 ngăn chính 4x4 (-92, 299); Grid_2 ngăn lạnh 3x2 (-142, -231); Grid_3 túi hông 1x4 (310, 299).
        ["picnic-j"] = new LayoutOverride
        {
            containerName = "balopicnic",
            frontName = "balopicnic_top",
            containerCenter = new Vector2(0f, 2.4f),
            itemScale = 1.36f,
            cellPx = 144f,
            cellSize = 0.85f,
            grids =
            {
                ["Grid_1"] = new Vector2(-92f, 299f),
                ["Grid_2"] = new Vector2(-142f, -231f),
                ["Grid_3"] = new Vector2(310f, 299f),
            },
        },
        // Cùng ảnh với suitcase-c (L3).
        ["travel-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 228f,
            cellSize = 1.12f,
            trayCenter = new Vector2(0f, -4.8f),
            grids =
            {
                ["Grid_1"] = new Vector2(0f, -330f),
                ["Grid_2"] = new Vector2(35f, 487f),
                ["Grid_4"] = new Vector2(261f, 487f),
                ["Grid_5"] = new Vector2(487f, 487f),
            },
            overlays = { ["hoptrangdiem_top_2"] = new Vector3(35f, 338f, 0f) },
        },
        // Cùng ảnh với suitcase-d (L4): vali chữ L, lưới 4x4 bỏ góc trên-trái.
        ["travel-b"] = new LayoutOverride
        {
            containerName = "valiconvit",
            containerCenter = new Vector2(0f, 2.5f),
            cellPx = 202f,
            grids = { ["Grid_1"] = new Vector2(0f, 86f) },
            frontPx = new Vector2(0f, 28f),
            underlays = { ["BG22_2"] = new Vector3(-40f, -60f, 0f) },
        },
    };
}
