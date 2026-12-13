using System;
using System.Collections.Generic;

/// <summary>
/// Dữ liệu level dạng JSON (GDD 3.1, rút gọn). Field public + [Serializable] để JsonUtility và System.Text.Json cùng đọc.
/// Toạ độ ô: x sang phải, y lên trên, gốc (0,0) là ô dưới-trái của lưới. Vị trí block = ô dưới-trái khung WxH của nó.
/// </summary>
[Serializable]
public class LevelModel
{
    public string stageId;
    public GridModel[] grids = new GridModel[0];
    public BlockDefModel[] defs = new BlockDefModel[0];
    public BlockModel[] blocks = new BlockModel[0];
    public CombineRuleModel[] rules = new CombineRuleModel[0];
    /// <summary>Lời giải mẫu cho Hint / Complete Level (PuzzleSolver), Sim --bake ghi vào. Trống = game tự tìm.</summary>
    public string[] solution = new string[0];
}

[Serializable]
public class GridModel
{
    public string id;           // "inventory" = khay
    public int width;
    public int height;
    /// <summary>Ô tắt (để tạo hình không chữ nhật), dạng "x,y". Trống = mọi ô bật.</summary>
    public string[] inactive = new string[0];
    /// <summary>Khe có tag (GDD forcedTag, VD Candy Fest): chỉ nhận block có cùng tag. Trống = nhận mọi block.</summary>
    public string tag;
}

[Serializable]
public class BlockDefModel
{
    public string id;           // trùng tên sprite, VD "mayxaytoc_2x2"
    public int width;
    public int height;
    /// <summary>Ô block chiếm, dạng "x,y" trong khung WxH. Trống = đủ WxH (hình chữ nhật).</summary>
    public string[] cells = new string[0];
    /// <summary>Số lần dùng mặc định khi món này là công cụ được giữ lại (GDD 2.3). 0 = không giới hạn.</summary>
    public int usableTimes;
    /// <summary>Tag của món, để vào khe có tag tương ứng.</summary>
    public string tag;
    /// <summary>Món rác (GDD isTrash): không đặt lên bảng được, phải kéo vào thùng rác để bỏ.</summary>
    public bool trash;
    /// <summary>Trạng thái mới của thiết bị khoá (merge_book ghi "(KHÓA)" ở món ra): sinh ra từ ghép lên món khoá thì vẫn khoá.</summary>
    public bool locked;
}

[Serializable]
public class BlockModel
{
    public string def;
    public string grid;         // "inventory" hoặc id lưới trên bảng
    public int x;
    public int y;
    /// <summary>Ghi đè số lần dùng của riêng block này (0 = theo def).</summary>
    public int usableTimes;
    /// <summary>Thiết bị cố định (GDD 2.3 isLocked): không kéo được, phải dùng hết thì khay mới trống.</summary>
    public bool locked;
}

[Serializable]
public class CombineRuleModel
{
    /// <summary>inputs[0] = món được KÉO, inputs[1] = món đứng yên (GDD 2.3: chiều kéo quan trọng).</summary>
    public string[] inputs = new string[0];
    public string[] outputs = new string[0];
    public bool isBidirectional;
}

/// <summary>Toạ độ ô nguyên (không dùng UnityEngine.Vector2Int để simulator .NET dùng chung).</summary>
[Serializable]
public struct Cell : IEquatable<Cell>
{
    public int x, y;
    public Cell(int x, int y) { this.x = x; this.y = y; }
    public static Cell operator +(Cell a, Cell b) => new Cell(a.x + b.x, a.y + b.y);
    public bool Equals(Cell o) => x == o.x && y == o.y;
    public override bool Equals(object obj) => obj is Cell c && Equals(c);
    public override int GetHashCode() => x * 397 ^ y;
    public override string ToString() => $"({x},{y})";

    public static Cell Parse(string s)
    {
        var p = s.Split(',');
        return new Cell(int.Parse(p[0].Trim()), int.Parse(p[1].Trim()));
    }
}

public class BlockDef
{
    public string Id;
    public int Width, Height;
    public Cell[] Cells;
    public int Uses;
    public string Tag;
    public bool Trash;
    public bool Locked;
    public int Size => Cells.Length;

    public static BlockDef From(BlockDefModel m)
    {
        var def = new BlockDef { Id = m.id, Width = m.width, Height = m.height, Uses = m.usableTimes, Tag = string.IsNullOrEmpty(m.tag) ? null : m.tag, Trash = m.trash, Locked = m.locked };
        if (m.cells != null && m.cells.Length > 0)
        {
            def.Cells = Array.ConvertAll(m.cells, Cell.Parse);
        }
        else
        {
            var list = new List<Cell>();
            for (int y = 0; y < m.height; y++)
            for (int x = 0; x < m.width; x++) list.Add(new Cell(x, y));
            def.Cells = list.ToArray();
        }
        return def;
    }
}
