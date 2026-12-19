using System.Collections.Generic;
using UnityEngine;

// Bố cục khung level 26–36 (nhánh levels/A: Drawing Space, Cozy Corners, Farm's Product).
// Chỉ nhánh này sửa file này. Cách đo và ý nghĩa từng trường: HANDOFF.md mục 3, class LayoutOverride trong GameBuilder.Levels.cs.
public static partial class GameBuilder
{
    static readonly Dictionary<string, LayoutOverride> LayoutOverrides_A = new Dictionary<string, LayoutOverride>
    {
        // khungtranhbaotang 617x860: lòng 456x662 tâm (-1.5, 1) -> 2x3 ô 222 px.
        ["drawingspace-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 222f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-1.5f, 1f) },
        },
        // khaygodungdoresin 1041x1068: lòng 894x875 tâm (3.5, -4.5) -> 4x4 ô 218 px; _top = mép trước (lệch +6).
        ["drawingspace-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 218f,
            cellSize = 1.0f,
            grids = { ["Grid_1"] = new Vector2(3.5f, -4.5f) },
            frontPx = new Vector2(0f, 6f),
        },
        // khungtranhresin 767x555: lòng 664x405 tâm (-0.5, 8) -> 3x2 ô 205 px.
        ["drawingspace-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 205f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-0.5f, 8f) },
        },
        // ketreotuong2tang 1630x1394 (vẽ lại style Ch1 2026-12-16, Level 56): 3 ngăn gỗ óc chó, ô 240 px, đáy lưới = giữa sàn ngăn.
        // Trên 5x2 (-1, 339); dưới trái 3x2 (-345, -352); dưới phải 2x2 (464, -352). _top_1/2/3 = ván trước từng ngăn.
        ["cozycorners-a"] = new LayoutOverride
        {
            containerName = "ketreotuong2tang",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.05f,
            trayCenter = new Vector2(0f, -4.8f),
            grids =
            {
                ["Grid_3"] = new Vector2(-1f, 339f),
                ["Grid_2"] = new Vector2(-345f, -352f),
                ["Grid_1"] = new Vector2(464f, -352f),
            },
            frontName = "",
            overlays =
            {
                ["ketreotuong2tang_top_3"] = new Vector2(-0.5f, 37.5f),
                ["ketreotuong2tang_top_2"] = new Vector2(-344.5f, -653.5f),
                ["ketreotuong2tang_top_1"] = new Vector2(464.5f, -653.5f),
            },
        },
        // kebeptreo2tang_1 1184x1390 (vẽ lại style Ch1 2026-12-16, Level 57): tủ kệ 2 tầng, ô 240 px, đáy lưới = giữa sàn tầng.
        // Grid_1 4x2 trên (0, 338), Grid_2 4x2 dưới (0, -351). _top_1/2 = ván trước. Móc thớt (tag A) bên phải tầng trên:
        // ô Grid_3 tâm (740, 458); _3 = đế móc sau thớt, _2-1 = núm móc vẽ đè lỗ thớt.
        ["cozycorners-d"] = new LayoutOverride
        {
            containerName = "kebeptreo2tang_1",
            containerCenter = new Vector2(-0.6f, 2.6f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.0f,
            trayCenter = new Vector2(0f, -4.8f),
            grids =
            {
                ["Grid_1"] = new Vector2(0f, 338f),
                ["Grid_2"] = new Vector2(0f, -351f),
                ["Grid_3"] = new Vector2(740f, 458f),
            },
            frontName = "",
            overlays =
            {
                ["kebeptreo2tang_1_top_1"] = new Vector2(0f, 37.5f),
                ["kebeptreo2tang_1_top_2"] = new Vector2(0f, -651.5f),
                ["kebeptreo2tang_2-1"] = new Vector2(739.5f, 562.7f),
            },
            underlays = { ["kebeptreo2tang_3"] = new Vector2(739.5f, 573.2f) },
        },
        // ketreotuong3tang 1413x1935 (vẽ lại style Ch1 2026-12-16, Level 55): 3 tầng ô 240 px, đáy lưới = giữa sàn tầng.
        // Trên 3x2 (0.5, 636.5), giữa 5x2 (0.5, -4.5), dưới 2x2 (0.5, -645.5). _top_1/2/3 = ván trước từng tầng. BG31_2 = tủ thấp (x0.8) đỡ tầng dưới, kéo lên sát kệ để ít chồng khay đồ.
        // Chồng sách giờ là món chơi (không còn decor cố định).
        ["cozycorners-c"] = new LayoutOverride
        {
            containerName = "ketreotuong3tang",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 0.78f,
            trayCenter = new Vector2(0f, -4.8f),
            grids =
            {
                ["Grid_3"] = new Vector2(0.5f, 636.5f),
                ["Grid_2"] = new Vector2(0.5f, -4.5f),
                ["Grid_1"] = new Vector2(0.5f, -645.5f),
            },
            frontName = "",
            overlays =
            {
                ["ketreotuong3tang_top_1"] = new Vector2(0f, 346f),
                ["ketreotuong3tang_top_2"] = new Vector2(0f, -295f),
                ["ketreotuong3tang_top_3"] = new Vector2(0f, -936f),
            },
            underlays = { ["BG31_2"] = new Vector3(0f, -1075f, 0.8f) },
        },
        // kevuongtreotuong 2076x2097 (vẽ lại style Ch1 2026-12-16, Level 58): kệ 3 tầng ngăn gỗ caramel, ô 240 px, đáy lưới = giữa sàn ngăn.
        // Tầng trên: Grid_1 2x2, thỏ sứ (decor), Grid_3 2x2. Giữa: Grid_5 2x2, Grid_6 1x2, Grid_8 2x2.
        // Dưới: Grid_9 1x2, sách 01 (decor), Grid_2 2x1 trên ngăn kéo, sách 02 (decor). _top_1/2/3 = ván trước từng tầng.
        ["cozycorners-b"] = new LayoutOverride
        {
            containerName = "kevuongtreotuong",
            containerCenter = new Vector2(0f, 2.5f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 0.85f,
            trayCenter = new Vector2(0f, -4.9f),
            grids =
            {
                ["Grid_1"] = new Vector2(-577f, 689.5f),
                ["Grid_3"] = new Vector2(575f, 689.5f),
                ["Grid_5"] = new Vector2(-577f, -5.5f),
                ["Grid_6"] = new Vector2(-1f, -5.5f),
                ["Grid_8"] = new Vector2(575f, -5.5f),
                ["Grid_9"] = new Vector2(-805f, -700.5f),
                ["Grid_2"] = new Vector2(227f, -627.5f),
            },
            frontName = "",
            overlays =
            {
                ["kevuongtreotuong_top_1"] = new Vector2(0f, 386f),
                ["kevuongtreotuong_top_2"] = new Vector2(0f, -309f),
                ["kevuongtreotuong_top_3"] = new Vector2(0f, -1004f),
            },
            decor =
            {
                ["decorconthobangsu_1x2"] = new Vector3(-1f, 631f, 1f),
                ["chongsachdoc01_1x2"] = new Vector3(-349f, -693.5f, 0.95f),
                ["chongsachdoc_02_1x2"] = new Vector3(803f, -693.5f, 0.95f),
            },
        },
        // hopcatonlon 1454x1318 (vẽ lại style Ch1 2026-12-17, Level 67): thùng gỗ nhìn từ trên, lòng 5x4 ô 240 px, Grid_1 (-1, 0).
        ["farmproduct-a"] = new LayoutOverride
        {
            containerName = "hopcatonlon",
            frontName = "",
            containerCenter = new Vector2(0f, 2.5f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.0f,
            trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-1f, 0f) },
        },
        // hopcatonnho 1469x1275 (vẽ lại style Ch1 2026-12-17, Level 69): thùng gỗ đồ sữa nhìn từ trên, lòng 5x4 ô 240 px, Grid_1 (-1.5, -8.5).
        ["farmproduct-b"] = new LayoutOverride
        {
            containerName = "hopcatonnho",
            frontName = "",
            containerCenter = new Vector2(0f, 2.5f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.0f,
            trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-1.5f, -8.5f) },
        },
        // hopgodungtraicay 1239x1257 (vẽ lại style Ch1 2026-12-17, Level 70): hộp gỗ lót khăn caro đỏ nhìn từ trên, lòng 4x4 ô 240 px, Grid_1 (-0.9, -1.1).
        ["farmproduct-c"] = new LayoutOverride
        {
            containerName = "hopgodungtraicay",
            frontName = "",
            containerCenter = new Vector2(0f, 2.5f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.1f,
            trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(-0.9f, -1.1f) },
        },
        // hopgocaocap 1242x1534 (vẽ lại style Ch1 2026-12-17, Level 68): khay gỗ lót khăn caro nhìn từ trên, lòng 4x5 ô 240 px, Grid_1 (-0.7, -16.4).
        ["farmproduct-d"] = new LayoutOverride
        {
            containerName = "hopgocaocap",
            frontName = "",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 0.92f,
            trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-0.7f, -16.4f) },
        },
        // ===== Đợt 2: L49–60 (Tea Break, Lunchbox, Workshop Space). Lòng hộp đo bằng mask màu; cần duyệt khi chưa có ảnh thắng vẽ sẵn. =====
        // hopgodangoai 1224x1267: hộp 2 ngăn, lòng 1096x754 tâm y -78; lưới 2x3 ở ngăn trái (x64-600) ô 245 px.
        ["teabreak-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 245f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-280f, -78f) },
            frontPx = new Vector2(-1f, 63f),
        },
        // bantrakhanren 1222x1014 (vẽ lại Ch1 2026-12-18, Level 94): bàn trà phủ khăn ren viền vàng, lòng 4x3 ô 240 px, Grid_1 (1, 36). Chân nến bạc + hộp mũ trang trí.
        ["teabreak-b"] = new LayoutOverride { containerName = "bantrakhanren", frontName = "", containerCenter = new Vector2(0f, 2.1f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.15f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(1f, 36f) },
            decor = { ["chandenbac"] = new Vector3(-390f, 640f, 1f), ["hopmu"] = new Vector3(390f, 630f, 1f) } },
        // banda 1325x566 (vẽ lại Ch1 2026-12-18, Level 96): bàn đá cẩm thạch làm bánh, lòng 5x2 ô 240 px, Grid_1 (0.5, 1). Giỏ bánh mì + cối xay cà phê trang trí.
        ["teabreak-c"] = new LayoutOverride { containerName = "banda", frontName = "", containerCenter = new Vector2(0f, 2.2f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.15f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(0.5f, 1f) },
            decor = { ["giobanhmi"] = new Vector3(-420f, 580f, 1f), ["maxaycafe"] = new Vector3(420f, 580f, 1f) } },
        // khaysonmai 1059x617 (vẽ lại Ch1 2026-12-18, Level 95): khay sơn mài đỏ hai ngăn 2x2 | 2x2, ô 240 px, Grid_1 (-251.5, 6.5), Grid_2 (251.5, 6.5). Đèn kéo quân + đĩa bưởi trang trí.
        ["teabreak-d"] = new LayoutOverride { containerName = "khaysonmai", frontName = "", containerCenter = new Vector2(0f, 2.2f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.2f, trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-251.5f, 6.5f), ["Grid_2"] = new Vector2(251.5f, 6.5f) },
            decor = { ["denkeoquan"] = new Vector3(-400f, 600f, 1f), ["diabuoi"] = new Vector3(400f, 570f, 1f) } },
        // Bag05 1662x1167 (bản 2 theo ảnh mẫu, 2026-12-16, Level 61): hộp bento đỏ 2 ngăn lót xà lách, mỗi ngăn 3x4 ô 240 px.
        // Grid_1 (-384, 18.5), Grid_2 (384, 18.5). Không có _top.
        ["lunchbox-a"] = new LayoutOverride
        {
            containerName = "Bag05",
            frontName = "",
            containerCenter = new Vector2(0f, 2.5f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.05f,
            trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-384f, 18.5f), ["Grid_2"] = new Vector2(384f, 18.5f) },
        },
        // Bag06 1392x953 (vẽ lại style Ch1 2026-12-16, Level 62): hộp bento mint 1 ngăn, lòng 5x3 ô 240 px.
        // Grid_1 (0, 14.5). Bag06_top không dùng (mép trước nằm dưới lưới, không che món).
        ["lunchbox-b"] = new LayoutOverride
        {
            containerName = "Bag06",
            frontName = "",
            containerCenter = new Vector2(0f, 2.4f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.25f,
            trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(0f, 14.5f) },
        },
        // hopnhua2 1507x1016 (vẽ lại style Ch1 2026-12-16, Level 64): hộp gỗ 2 ngăn nhìn từ trên, ô 240 px.
        // Grid_1 3x3 (-284.5, 7), Grid_2 2x3 (404.5, 7). Không có _top.
        ["lunchbox-c"] = new LayoutOverride
        {
            containerName = "hopnhua2",
            frontName = "",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.05f,
            trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-284.5f, 7f), ["Grid_2"] = new Vector2(404.5f, 7f) },
        },
        // khaygiaydoan 1306x1346 (vẽ lại style Ch1 2026-12-16, Level 63): khay giấy caro đỏ trắng nhìn từ trên, lòng 4x4 ô 240 px.
        // Grid_1 (0, 1). Không có _top.
        ["lunchbox-e"] = new LayoutOverride
        {
            containerName = "khaygiaydoan",
            frontName = "",
            containerCenter = new Vector2(0f, 2.6f),
            itemScale = 1.07f,
            cellPx = 240f,
            cellSize = 1.05f,
            trayCenter = new Vector2(0f, -4.7f),
            grids = { ["Grid_1"] = new Vector2(0f, 1f) },
        },
        // bangodetrungbay 911x1044: tấm lót viền lượn ~877x805 tâm y 114 -> 3x3 ô 220 px (vuông nội tiếp).
        ["workshopspace-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 220f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-1.5f, 114f) },
        },
        // bangotrongvuon 750x768: lòng 652x632 -> 3x3 ô 205 px.
        ["workshopspace-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 205f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-3.5f, 2.5f) },
        },
        // khaygom 682x697: lòng ~518x518 tâm (-13, 48) -> 1 ô 250 px.
        ["workshopspace-d"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 250f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-13f, 48f) },
        },
        // ===== Đợt 3: L81–84, L101–120. Thứ tự Grid_n trong khung nhiều ngăn là đoán (cần duyệt). L112 không có khung: dùng bố cục ước lượng. =====
        // khayyenmach 1278x1162: khay gỗ có quai (4x2) + thớt có tay cầm tròn ngay bên dưới (2x1) ô 240 px.
        ["brunch-b"] = new LayoutOverride { containerName = "khayyenmach", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-1.4f, 194.9f), ["Grid_2"] = new Vector2(15f, -363.9f) },
            decor = { ["hungucoc"] = new Vector3(-790f, -330f, 1.1f), ["binhhoa"] = new Vector3(790f, -340f, 1.1f) } },
        // khaybuasang 1410x877: khay gỗ bữa sáng có quai, lót khăn ca-rô hồng, lòng 4x3 ô 240 px.
        ["brunch-c"] = new LayoutOverride { containerName = "khaybuasang", frontName = "", containerCenter = new Vector2(0f, 2.0f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(1f, -5.5f) },
            decor = { ["lohoa"] = new Vector3(-650f, -1830f, 1.0f), ["giobanh"] = new Vector3(650f, -1840f, 0.9f) } },
        // thotcharcuterie 2290x614: thớt gỗ có tay cầm (4x2) + phiến đá cẩm thạch (2x2) ô 240 px, khung rất rộng nên cellSize nhỏ.
        ["brunch-d"] = new LayoutOverride { containerName = "thotcharcuterie", frontName = "", containerCenter = new Vector2(0f, 2.2f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.76f, trayCenter = new Vector2(0f, -4.5f),
            grids = { ["Grid_1"] = new Vector2(-222.4f, 7.4f), ["Grid_2"] = new Vector2(842.6f, 1.3f) },
            decor = { ["binhnuocchanh"] = new Vector3(-680f, 620f, 1.4f), ["dianen"] = new Vector3(680f, 600f, 1.3f) } },
        // khaycaphe 1324x1096: khay gỗ dọc lót ca-rô hồng (2x3) + thớt tròn bên phải (2x2) ô 240 px.
        ["breakfastfam-b"] = new LayoutOverride { containerName = "khaycaphe", frontName = "", containerCenter = new Vector2(0f, 2.4f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-367.5f, 2.8f), ["Grid_2"] = new Vector2(305.5f, 2.5f) },
            decor = { ["xuongrong"] = new Vector3(-720f, -1930f, 1.1f), ["chongsach"] = new Vector3(720f, -1950f, 1.0f) } },
        // khaypancake 1822x647: khay gỗ dài lót ca-rô (4x2) + đế lót gỗ bầu dục đứng bên phải (1x2) ô 240 px.
        ["breakfastfam-a"] = new LayoutOverride { containerName = "khaypancake", frontName = "", containerCenter = new Vector2(0f, 2.2f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.95f, trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-240.5f, 3.2f), ["Grid_2"] = new Vector2(676.1f, 3.5f) },
            decor = { ["binhsua"] = new Vector3(-600f, 560f, 1.2f), ["lohoa"] = new Vector3(600f, 550f, 1.2f) } },
        // khanbananmy 1624x797: khăn ca-rô đỏ trắng, tấm lót lớn (3x2) + tấm lót nhỏ (2x1) ô 240 px.
        ["breakfastfam-c"] = new LayoutOverride { containerName = "khanbananmy", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.0f, trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(-307.7f, 17.3f), ["Grid_2"] = new Vector2(463.3f, 19.0f) },
            decor = { ["losiro"] = new Vector3(-700f, -1760f, 1.0f), ["khangap"] = new Vector3(700f, -1790f, 1.0f) } },
        // hopjubako 1706x784 (vẽ lại Ch1 2026-12-18, Level 110): hộp jubako 2 tầng mở cạnh nhau, Grid_1 3x2 (-404, -8) + Grid_2 3x2 (406, -8), ô 240 px. Đèn lồng + giỏ tulip phía trên hộp (dưới hộp bị khay che).
        ["picnic-e"] = new LayoutOverride { containerName = "hopjubako", frontName = "", containerCenter = new Vector2(0f, 2.6f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-404f, -8f), ["Grid_2"] = new Vector2(406f, -8f) },
            decor = { ["denlong"] = new Vector3(-560f, 465f, 0.6f), ["giotulip"] = new Vector3(560f, 465f, 0.6f) } },
        // thunggiulanh 1122x1657: thùng giữ lạnh đứng dọc, lòng 3x4 ô 240 px.
        ["picnic-f"] = new LayoutOverride { containerName = "thunggiulanh", frontName = "", containerCenter = new Vector2(0f, 2.5f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.95f, trayCenter = new Vector2(0f, -4.9f),
            grids = { ["Grid_1"] = new Vector2(4f, -132.5f) },
            decor = { ["duche"] = new Vector3(-720f, -300f, 1.5f), ["kinhram"] = new Vector3(720f, -420f, 1.15f) } },
        // giomaythu 1477x1480 (vẽ lại Ch1 2026-12-18, Level 109): giỏ mây mùa thu mở nắp, 3 ngăn lót caro: Grid_1 3x2 (-269.5, -13), Grid_2 2x2 (386.5, -13), Grid_3 2x1 túi trước (-11.5, -421), ô 240 px. Giỏ táo + bí ngô hai bên.
        ["picnic-g"] = new LayoutOverride { containerName = "giomaythu", frontName = "", containerCenter = new Vector2(0f, 2.3f), itemScale = 1.07f, cellPx = 240f, cellSize = 0.95f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-269.5f, -13f), ["Grid_2"] = new Vector2(386.5f, -13f), ["Grid_3"] = new Vector2(-11.5f, -421f) },
            decor = { ["giotao"] = new Vector3(-790f, -650f, 0.55f), ["bido"] = new Vector3(790f, -650f, 0.55f) } },
        // giopicnicconapday 1257x1104: lòng vải chấm bi -> 4x3 ô 220 px (đo bằng mắt).
        // xetruottuyet 2242x1072: xe trượt tuyết, thùng gỗ 4x2 + giỏ mây 2x2 ô 240 px.
        ["picnic-h"] = new LayoutOverride { containerName = "xetruottuyet", frontName = "", containerCenter = new Vector2(0f, 2.4f), itemScale = 1.07f, cellPx = 240f, cellSize = 1.05f, trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(-247f, 19f), ["Grid_2"] = new Vector2(615f, -14f) },
            decor = { ["nguoituyet"] = new Vector3(-660f, 690f, 1.5f), ["gangtay"] = new Vector3(660f, 680f, 1.5f) } },
    };
}
