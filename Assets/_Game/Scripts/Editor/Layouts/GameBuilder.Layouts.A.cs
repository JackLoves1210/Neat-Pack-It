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
        // ketreotuong2tang 1209x970: kệ bậc thang, 4 mặt kệ (mép trên y ảnh): trên-trái x0-890 @1, trên-phải x900-1209 @216,
        // dưới-trái x0-500 @827, dưới-phải x560-1209 @603. Ô 160 px: 5x2 trên-trái (đồ nhô khỏi đỉnh ảnh), 3x2 dưới-trái, 2x2 dưới-phải.
        ["cozycorners-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 1.3f),
            cellPx = 160f,
            cellSize = 1.0f,
            grids =
            {
                ["Grid_3"] = new Vector2(-157f, 619f),
                ["Grid_2"] = new Vector2(-354.5f, -207f),
                ["Grid_1"] = new Vector2(275.5f, 17f),
            },
        },
        // kebeptreo2tang_1/_2: 2 kệ treo 1276x351 (mặt kệ y ảnh 146) xếp chồng; ô 240 px: 4x1 trên kệ 1, 4x2 trên kệ 2.
        // _3 = đế móc treo, _2-1 = núm móc vẽ đè lên thớt treo (khe tag A, thớt 1x2 chỉ chiếm ô trên).
        ["cozycorners-d"] = new LayoutOverride
        {
            containerName = "kebeptreo2tang_1",
            containerCenter = new Vector2(-0.55f, 3.9f),
            cellPx = 240f,
            trayCenter = new Vector2(0f, -4.9f),
            cellSize = 1.0f,
            grids =
            {
                ["Grid_1"] = new Vector2(0f, 135.5f),
                ["Grid_2"] = new Vector2(0f, -356.5f),
                ["Grid_3"] = new Vector2(780f, 100f),
            },
            underlays = { ["kebeptreo2tang_2"] = new Vector2(0f, -612f), ["kebeptreo2tang_3"] = new Vector2(780f, 170f) },
            overlays = { ["kebeptreo2tang_2-1"] = new Vector2(780f, 170f) },
        },
        // ketreotuong3tang 1275x1636: 3 ngăn (lòng, tâm px): trên 567x313 (-1, 530.5), giữa 1016x308 (0.5, 41), dưới 360x325 (1.5, -454.5).
        // Ô 160 px, đáy lưới = sàn ngăn: 3x2 trên, 5x2 giữa (lệch trái, chồng sách trang trí bên phải), 2x2 dưới.
        // _top_1/2/3 = mép trước từng tầng (fastmatch). BG31_2 = mặt bàn dưới kệ.
        ["cozycorners-c"] = new LayoutOverride
        {
            containerName = "ketreotuong3tang",
            containerCenter = new Vector2(0f, 2.2f),
            cellPx = 160f,
            cellSize = 0.8f,
            trayCenter = new Vector2(0f, -4.7f),
            grids =
            {
                ["Grid_3"] = new Vector2(0f, 534f),
                ["Grid_2"] = new Vector2(-108f, 47f),
                ["Grid_1"] = new Vector2(1.5f, -457f),
            },
            frontName = "",
            overlays =
            {
                ["ketreotuong3tang_top_1"] = new Vector2(-3.5f, 698f),
                ["ketreotuong3tang_top_2"] = new Vector2(-0.5f, 219f),
                ["ketreotuong3tang_top_3"] = new Vector2(-1f, -252.5f),
            },
            underlays = { ["BG31_2"] = new Vector2(0f, -1250f) },
            decor = { ["chongsachdoc_1x2"] = new Vector3(400f, 43f, 0.7f) },
        },
        // kevuongtreotuong 1483x1898: kệ 3 tầng nhiều ngăn, ô 175 px, đáy lưới = sàn ngăn.
        // Lưới: 1x2 ngăn trái tầng 1, 2x2 trái + 1x2 phải tầng 2, 2x1 dưới ngăn kéo + 2x2 phải tầng 3. Các ngăn còn lại: đồ trang trí.
        ["cozycorners-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.2f),
            cellPx = 175f,
            cellSize = 0.75f,
            trayCenter = new Vector2(0f, -4.9f),
            grids =
            {
                ["Grid_6"] = new Vector2(-437.5f, 477f),
                ["Grid_3"] = new Vector2(-330f, -17f),
                ["Grid_9"] = new Vector2(517f, -17f),
                ["Grid_2"] = new Vector2(-65.5f, -565.5f),
                ["Grid_5"] = new Vector2(408f, -478f),
            },
            decor =
            {
                ["buctranhhoala_2x2"] = new Vector3(-106f, 465f, 0.7f),
                ["chongsachdoc01_1x2"] = new Vector3(215f, 460f, 0.7f),
                ["decorconthobangsu_1x2"] = new Vector3(517.5f, 462f, 0.7f),
                ["chaudaylaru_2x2"] = new Vector3(147.5f, -14f, 0.72f),
                ["chongsachdoc_02_1x2"] = new Vector3(-436.5f, -498f, 0.66f),
            },
        },
        // hopcatonlon 1430x1220: sàn hộp ~1143x827 -> 5x4 ô 215 px, tâm (0, 44); _top = mép trước (fastmatch).
        ["farmproduct-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 215f,
            cellSize = 1.0f,
            grids = { ["Grid_1"] = new Vector2(0f, 44f) },
            frontPx = new Vector2(-2f, 103f),
        },
        // hopcatonnho 1580x1380 (thùng nhựa): sàn ~1240x900 -> 5x4 ô 220 px, tâm (-14, 40).
        ["farmproduct-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.3f),
            cellPx = 220f,
            cellSize = 1.0f,
            grids = { ["Grid_1"] = new Vector2(-14f, 40f) },
            frontPx = new Vector2(0f, 105f),
        },
        // hopgodungtraicay 1366x1429 (hộp gỗ lót khăn caro): lòng ~890x880 -> 4x4 ô 220 px, tâm (0, 60).
        ["farmproduct-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 220f,
            cellSize = 1.0f,
            trayCenter = new Vector2(0f, -4.6f),
            grids = { ["Grid_1"] = new Vector2(0f, 60f) },
            frontPx = new Vector2(-4.5f, 100f),
        },
        // hopgocaocap 1310x1650 (hộp gỗ cao lót khăn caro): lòng ~920x1150 -> 4x5 ô 225 px, tâm (0, 95).
        ["farmproduct-d"] = new LayoutOverride
        {
            containerName = "hopgocaocap",
            containerCenter = new Vector2(0f, 2.6f),
            cellPx = 225f,
            cellSize = 0.85f,
            trayCenter = new Vector2(0f, -4.8f),
            grids = { ["Grid_1"] = new Vector2(0f, 95f) },
            frontPx = new Vector2(4f, 109f),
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
        // BG50_1 2048x1545: xe đẩy trà, mặt bàn x193-1626 y41-896 (tâm -114, 304). 2x2 | 2x2 | 1x1/1x1 xếp 5 cột, ô 260 px.
        ["teabreak-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.2f),
            cellPx = 260f,
            cellSize = 1.1f,
            grids =
            {
                ["Grid_1"] = new Vector2(-543f, 304f),
                ["Grid_2"] = new Vector2(16f, 304f),
                ["Grid_3"] = new Vector2(445f, 434f),
                ["Grid_4"] = new Vector2(445f, 174f),
            },
        },
        // khaygochaua 843x616: lòng ~692x480 (vân gỗ cắt mask, đo theo tường) -> 3x2 ô 228 px.
        ["teabreak-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 228f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(0f, 18f) },
            frontPx = new Vector2(0f, 60f),
        },
        // bangotrunghoa 1775x1336: khay 5 ngăn (1 dọc trái + 4 vuông). Grid_1 ngăn trên-giữa, Grid_4 ngăn dưới-phải (đoán theo thứ tự đọc), ô 215 px.
        ["teabreak-d"] = new LayoutOverride
        {
            containerName = "bangotrunghoa",
            containerCenter = new Vector2(0f, 2.3f),
            cellPx = 215f,
            cellSize = 1.05f,
            grids =
            {
                ["Grid_1"] = new Vector2(-15.5f, 329f),
                ["Grid_4"] = new Vector2(493f, -184f),
            },
            frontName = "",
        },
        // Bag05 1155x925 (khay đỏ trên khăn): lòng 780x543 -> 4x3 ô 180 px.
        ["lunchbox-a"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 180f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-40f, -10.5f) },
            frontPx = new Vector2(-0.5f, 8f),
        },
        // Bag06 910x810: lòng 733x508 -> 4x3 ô 170 px.
        ["lunchbox-b"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 170f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(10f, 13.5f) },
            frontPx = new Vector2(0f, 55f),
        },
        // hopnhua2 872x875: lòng 715x518 -> 4x3 ô 172 px.
        ["lunchbox-c"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 172f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(1f, 22f) },
            frontPx = new Vector2(0f, 36f),
        },
        // khaygiaydoan 848x663: lòng 696x429 -> 3x2 ô 214 px.
        ["lunchbox-e"] = new LayoutOverride
        {
            containerCenter = new Vector2(0f, 2.4f),
            cellPx = 214f,
            cellSize = 1.3f,
            grids = { ["Grid_1"] = new Vector2(-1.5f, 10.5f) },
            frontPx = new Vector2(0.5f, 40f),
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
    };
}
