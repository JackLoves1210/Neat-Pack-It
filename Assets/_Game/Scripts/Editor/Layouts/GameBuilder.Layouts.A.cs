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
    };
}
