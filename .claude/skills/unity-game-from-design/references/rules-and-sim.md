# Luật C# thuần + simulator

## Vì sao tách luật khỏi Unity

- Test được hàng nghìn ván bằng `dotnet run` trong vài giây, không mở Unity.
- Bot dùng **đúng** code luật của game → level bot thắng được là level game thắng được.
- View (MonoBehaviour) chỉ hiển thị kết quả mà luật trả về → ít bug trạng thái lệch.

## Cấu trúc

```
Assets/_Game/Scripts/Core/Rules/
  XxxConst.cs        hằng số (tên khớp SPEC)
  LevelModel.cs      [Serializable] model level + Parse(json)
  XxxRules.cs        trạng thái ván + thao tác + thắng/thua
  XxxBot.cs          (tuỳ) bot dùng chung cho simulator và cheat "tự chơi" trong game
Sim/
  Sim.csproj         console .NET, link file Rules
  Program.cs         chạy bot trên level / sinh level
```

`Core/Rules/*.cs`: **không** `using UnityEngine`, không `Debug.Log`, không `Mathf`, không `Vector2` của Unity.
Dùng `System.Math`, struct riêng (`readonly struct Cell { public readonly int X, Y; }`), `System.Random(seed)`.

## Mẫu Rules

```csharp
using System;
using System.Collections.Generic;

/// <summary>Toàn bộ luật của một ván. C# thuần: dùng chung với Sim/ (bot) — không tham chiếu Unity.</summary>
public class XxxRules
{
    public LevelModel Level { get; private set; }
    public int MovesLeft { get; private set; }
    public bool IsWin { get; private set; }
    public bool IsLose { get; private set; }
    public bool IsOver => IsWin || IsLose;

    public void Reset(LevelModel level)
    {
        Level = level;
        MovesLeft = level.moves;
        IsWin = IsLose = false;
        // dựng trạng thái từ level...
    }

    /// <summary>Thử một thao tác. Không hợp lệ -> false, trạng thái không đổi. Hợp lệ -> sự kiện cho view chạy animation.</summary>
    public bool TryAction(int x, int y, List<RuleEvent> events)
    {
        if (IsOver) return false;
        // 1. kiểm hợp lệ  2. đổi trạng thái  3. ghi events (Move, Remove, Spawn...)  4. cập nhật IsWin/IsLose
        return true;
    }

    /// <summary>Các thao tác hợp lệ hiện tại (bot + gợi ý).</summary>
    public IEnumerable<(int x, int y)> LegalActions() { yield break; }

    public XxxRules Clone() { var c = (XxxRules)MemberwiseClone(); /* copy sâu mảng/list */ return c; }
}

/// <summary>Một thay đổi để view diễn lại theo thứ tự.</summary>
public struct RuleEvent { public RuleEventType type; public int x, y, toX, toY, value; }
public enum RuleEventType { Move, Remove, Spawn, Score }
```

Quy tắc:
- Thắng/thua tính **trong** Rules sau mỗi thao tác; view chỉ đọc `IsWin/IsLose` sau khi chạy xong animation.
- Ngẫu nhiên đi qua `Random` truyền vào/seed trong level → tái lập được ván (bot và game cho cùng kết quả).
- Thời gian thực (đếm ngược) thì Rules nhận `Tick(float dt)` — Unity gọi từ `Update`, Sim gọi với dt cố định.

## Level JSON

```csharp
[Serializable]
public class LevelModel
{
    public int id;
    public int moves;
    public int seed;
    public int[] cells;      // mảng phẳng: JsonUtility không đọc được mảng 2 chiều / Dictionary
    public int width, height;
}
```

- Unity đọc bằng `JsonUtility.FromJson<LevelModel>(textAsset.text)` (trong `GameController`, không trong Rules).
- Sim đọc bằng `System.Text.Json` với `IncludeFields = true`.
- Chỉ dùng kiểu mà `JsonUtility` hỗ trợ: field public, mảng 1 chiều, `List<T>` của class `[Serializable]`.
- File: `Assets/_Game/Levels/level_001.json` … (3 chữ số → builder sắp đúng thứ tự).

## Sim project

`Sim/Sim.csproj`:

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <PropertyGroup>
    <OutputType>Exe</OutputType>
    <TargetFramework>net9.0</TargetFramework>
    <Nullable>disable</Nullable>
    <ImplicitUsings>disable</ImplicitUsings>
    <LangVersion>9.0</LangVersion>   <!-- giữ cú pháp trong tầm Unity -->
  </PropertyGroup>
  <ItemGroup>
    <Compile Include="../Assets/_Game/Scripts/Core/Rules/**/*.cs" />
  </ItemGroup>
</Project>
```

(`dotnet --list-sdks` để chọn TargetFramework có trên máy.) Thêm `Sim/bin/`, `Sim/obj/` vào `.gitignore`.

`Program.cs` tối thiểu:
- `dotnet run -- check` : chạy bot N lần trên mỗi level trong `Assets/_Game/Levels`, in bảng level | win-rate | lượt dư.
- `dotnet run -- gen 30` : sinh level, giữ level đạt dải win-rate, ghi JSON.

## Bot

Bắt đầu đơn giản, mạnh dần khi cần:
1. **Random hợp lệ** — đo độ khó "người chơi ngẫu nhiên".
2. **Greedy** — chọn thao tác có điểm heuristic cao nhất (xoá nhiều nhất, gần mục tiêu nhất).
3. **Lookahead/beam** — thử 2–3 bước bằng `Clone()`, nhớ nhánh đã thua.

Win-rate = tỉ lệ thắng của bot greedy-ngẫu nhiên (greedy có xác suất ε chọn random) trên ~200 ván/level.
"Bot thắng được" = bot mạnh nhất thắng ít nhất 1 lần → level giải được.

Dải win-rate gợi ý khi sinh level (bot greedy-ε): 1–5: 85–100%, 6–15: 60–95%, 16–30: 45–85%, 31+: 35–75%.
Có bộ level gốc thì không ép dải, chỉ báo level nào bot không thắng.

## Dùng lại bot trong game

Cheat "Auto play" trong HUD (chỉ Editor/Development): mỗi 0.3s lấy nước của bot từ `Rules.Clone()` rồi gọi đúng đường
input của `GameController` → kiểm được cả view + animation, không chỉ luật.
