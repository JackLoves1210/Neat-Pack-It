# CODEMAP: Neat Pack + tool Level Inspector

Đối chiếu ngày 17/12/2026: repo `main` @ `a076a7ae` và `GameBuilder_SingleLevel.zip`. **Code thật khác file này thì tin code.**

## 0. Claude nhận được file này thì làm gì

Gửi file này mà không kèm lệnh = **lấy repo, xem nhanh, rồi chờ lệnh**. Chưa sửa, commit, push gì.

```bash
GIT_LFS_SKIP_SMUDGE=1 git clone --depth 1 https://github.com/JackLoves1210/Neat-Pack-It
```

- Clone lỗi (repo private): xin quyền qua add_repo nếu có, không thì báo.
- Đọc: mục 1 và 2 của file này, rồi `ls Assets/_Game/Levels` và `ls Assets/_Game/Scripts/Editor/LevelInspector`. **Không đọc hết repo.** `Design/merge_book.md` rất to, chỉ grep `## L<số> `.
- Trả lời ngắn: sẵn sàng, mấy level, tool trên repo đã là bản mới chưa (mục 1). Rồi chờ.
- Nói tiếng Việt, user xưng "t", gọi Claude là "m". Chỉ commit/push khi được bảo. **Không sửa `Assets/_Core`.**
- Claude không compile/chạy được Unity nếu không có kết nối: viết xong nói rõ user cần bấm gì, không báo là đã chạy.

## 1. CẢNH BÁO: tool trên repo đang cũ

Ngày đối chiếu, repo chỉ có bản **chỉ xem** (`LevelInspectorData.cs`, `LevelInspectorWindow.cs`, `.uss`). Bản **sửa được** chỉ nằm trong zip của user.

- Kiểm: repo có `LevelInspector/LevelDraft.cs` và `Editor/GameBuilder.SingleLevel.cs` là bản mới.
- Chưa có mà cần sửa tool: xin user file zip. **Không sửa trên bản cũ của repo.**
- Vị trí đặt: thư mục `LevelInspector/` → `Assets/_Game/Scripts/Editor/LevelInspector/`; `GameBuilder.SingleLevel.cs` → `Assets/_Game/Scripts/Editor/` (ngoài thư mục tool). Thiếu file này thì tool không compile.

## 2. Yêu cầu nào thì mở đâu

`LI/` = `Assets/_Game/Scripts/Editor/LevelInspector/`, `Win` = `LevelInspectorWindow`.

### 2.1 Sửa data game

| Yêu cầu | Mở |
|---|---|
| Lưới, món, công thức, lời giải của 1 level | `Assets/_Game/Levels/level_###.json` (mục 4, 5) |
| Tên, độ khó, chapter, thứ tự chơi | `Design/chapters.json` |
| Thời gian riêng, scale/offset ảnh món | `Assets/_Game/ScriptableObjects/LevelItems/level_###.asset` |
| Thời gian chung | `ScriptableObjects/GameConfig.asset` (`timeToWin`) |
| Ảnh món, nền, khung | `Assets/_Game/Art/Ingame/<NN_Theme>/L###_<stageId>/` (mục 6) |
| Bố cục khung, tâm lưới, cỡ ô | `Assets/_Game/LevelLayouts/<stageId>.json` (do tool lưu, ưu tiên cao nhất) → `LayoutOverride` theo stageId trong `Editor/GameBuilder.Levels.cs` (L1–25) hoặc `Editor/Layouts/*.cs` → ước lượng |
| Luật chơi | `Scripts/Core/Rules/` (C# thuần), `HANDOFF.md` mục 4, `Design/GDD.md` |
| Công thức dạng người đọc | `Design/merge_book.md` mục `## L<số>` |
| Level dự kiến (chưa làm) | `Design/planned_levels.json`, `Design/new_levels_plan.md` |

### 2.2 Sửa / nâng cấp tool

| Yêu cầu | File → hàm |
|---|---|
| Khung cửa sổ, menu, phím tắt | `Win.cs` → `Open`, `CreateGUI`, `OnKeyDown` |
| Danh sách level, tìm kiếm | `Win.cs` → `BuildSidebar`, `RebuildRows`; `Data.cs` → `LevelCatalog.Load` |
| Header, nút hành động, hàng Tên/Độ khó/Thời gian | `Win.cs` → `BuildHeader`, `BuildInfoRow` |
| Nút "Copy info" (1 dòng TSV dán Sheet: cột như `levels_info.md`, công thức mỗi cái một dòng trong ô có dấu `"`) | `Win.cs` → `CopyInfo` |
| Ô số liệu, 4 tab, khung lỗi | `Win.cs` → `BuildStats`, `RenderBody` (giữ cuộn) → `FillBody` (dựng stats/tab/nội dung), `AddIssues` |
| Cuộn trang (header + stats + tab + nội dung cuộn chung) | `Win.cs` → `CreateGUI` (`mainScroll` bao `headerHost` + `bodyHost`); `content` chỉ là `VisualElement`, KHÔNG tự cuộn; `.li-main-scroll` |
| Lưu, Undo, hỏi khi rời, giữ nháp qua compile | `Win.cs` → `Save`, `DoUndo`, `ConfirmLeave`, `StashDraft`; `LevelDraft.cs` |
| Màn level dự kiến | `Win.cs` → `RenderPlanned`; `Data.cs` → `LoadPlanned` |
| Tab Lưới > Bố cục (xếp lưới lên khung, kéo thả, lưu bố cục) | `Win.Layout.cs` → `BuildLayout`, `BuildLayoutCanvas`, `AttachLayoutDrag`, `ArrangeLayout`, `SaveLayout`, `AfterLayoutChange`; `LevelLayoutStore.cs`; `GameBuilder.Levels.cs` → `LayoutLevel` (biến `saved`) |
| Nút "Tạo level mới" (từ level dự kiến): form, tạo JSON/art/chapters/asset/scene | `Win.NewLevel.cs` → `OpenNewLevelForm`, `NewLevelForm`, `CreateNewLevel`; `LevelCreator.cs` → `Validate`, `NewModel`, `Create`; `ChaptersEditor.PlanInsert` |
| Tab Lưới | `Win.Grids.cs` → `BuildGrids`, `SetGridView` (0 vào màn / 1 đã giải / 2 so sánh), `BuildCompare`, `PlacedAtStart`, `PlacedSolved`, `GridCard`, `OnBoardClick`, `ResizeGrid` |
| Tab Món | `Win.Items.cs` → `ItemTile` (ô nhỏ), `ItemDetail` (panel món đang chọn), `ItemEditor`, `NewItemForm`, `RenameItem`, `DeleteItem`, `ReplaceArt` |
| Chọn món bằng danh sách có icon (thay dropdown) | `Win.Items.cs` → `ItemPick`, `OpenItemPicker`, `CloseItemPicker` (popup nằm trên `rootVisualElement`, Esc để đóng); dùng ở `Win.Rules.cs` `PickerCell`, `Win.Solution.cs` `AddStepForm` |
| Tab Công thức | `Win.Rules.cs` → `BuildRules`, `RuleEditRow`, `Thumb` |
| Tab Lời giải, Sim | `Win.Solution.cs` → `BuildSolution`, `StartSim`, `PollSim`; `SimRunner.cs` |
| Nút xoá hết | `Win.Items.cs` → `DeleteAllItems`; `Win.Rules.cs` → `DeleteAllRules`; `LevelOps.ClearDefs/ClearRules` |
| Nhớ settings (EditorPrefs) | `Win.cs` → `Settings`, `LoadSettings`, `SaveSettings` (gọi ở `RenderBody`, `OnDisable`). Thêm setting = thêm field ở cả 3 chỗ |
| Tự giải trong tool, giới hạn giây, cảnh báo stuck | `LevelAutoSolver.cs` (thuật toán, C# thuần); `Win.AutoSolve.cs` → `AutoSolveCard`, `StartAutoSolve` |
| Logic sửa model | `LevelOps.cs` |
| Thêm luật kiểm lỗi | `LevelValidator.cs` → `Validate` (kiểm ảnh: `Data.cs` `Warnings`) |
| Định dạng JSON ghi ra | `LevelWriter.cs` |
| Màu, kích thước, style | `Win.uss` (class `li-*`, chia mục bằng comment) |
| Dựng level sau khi Lưu, nút "Build level này" (`Win.cs` → `BuildThisLevel`) | `GameBuilder.SingleLevel.cs` → `BuildLevel` |

## 3. Mọi file của tool

| File (trong `LI/` trừ khi ghi khác) | Dòng | Công dụng |
|---|---|---|
| `LevelInspectorData.cs` | 385 | `LevelCatalog` (ghép JSON + chapters + planned), `LevelEntry`, `ItemInfo`, `SolutionStep`, `LevelDetails.FromModel` (sprite, role, số ô, parse lời giải) |
| `LevelInspectorWindow.cs` | 1122 | Khung cửa sổ (partial), sidebar, header, lưu, helper UI (`Div`, `Text`, `Btn`, `Chip`, `IntF`, `FloatF`, `StrF`, `Tog`, `Dd`) |
| `LevelInspectorWindow.Layout.cs` | ~570 | Tab Lưới > Bố cục: canvas world (nền, khung, lưới, khay, lớp phủ mờ), kéo thả (khay kéo cả x lẫn y), bảng x/y, ô "Khay lệch y", nút "Đưa khay vào màn" + cảnh báo khay tràn màn, xếp ngang/dọc/giữa/"Tự xếp (xuống dòng)" với ô "Khoảng cách", lưu + dựng lại level |
| `LevelLayoutStore.cs` | ~105 | `LevelLayoutData` (có `trayX`, `trayOffsetY`) + đọc/ghi/xoá `Assets/_Game/LevelLayouts/<stageId>.json` (ngoài `Levels/` để GameBuilder không coi là level) |
| `LevelInspectorWindow.Grids.cs` | 378 | Tab Lưới: 4 chế độ xem (thêm "Bố cục"; 3 chế độ cũ (vào màn / đã giải / so sánh đầu và cuối), bật/tắt ô, đổi cỡ, đặt/dời/xoá món, khay, ảnh nền/khung |
| `LevelInspectorWindow.Items.cs` | 707 | Tab Món: lưới ô nhỏ + panel chi tiết, thêm/sửa/xoá, đổi id, hình dạng, ảnh, scale/offset; popup chọn món có icon |
| `LevelInspectorWindow.Rules.cs` | 177 | Tab Công thức, nút copy công thức dạng chữ |
| `LevelInspectorWindow.Solution.cs` | 237 | Tab Lời giải, chạy Sim, ghi lời giải bot |
| `LevelInspectorWindow.uss` | 1017 | Style nền tối (mới: `li-tile*`, `li-item-detail*`, `li-compare*`, `li-itempick*`, `li-popup*`, `li-main-scroll`) |
| `LevelDraft.cs` | 150 | Bản nháp: `Load`, `Edit`, `Undo/Redo` (60 bước), `Revert`, `Save` (backup 30 bản/level) |
| `LevelWriter.cs` | 218 | `Detect` kiểu file, `Write` model → JSON |
| `LevelAutoSolver.cs` | 380 | Ghép theo chiều sâu + xếp bảng bitmask, dùng `PuzzleRules`; trả `Solved/NoSolution/Timeout/Cancelled` |
| `LevelInspectorWindow.NewLevel.cs` | 116 | Form + nút "Tạo level mới" ở màn level dự kiến, chọn level mới và hiện nhắc việc sau khi tạo |
| `LevelCreator.cs` | 338 | Tạo level mới: `ParseGrids`, `NewModel`, `Validate`, `Create` (JSON → art + ảnh nền/khung tạm → chapters.json → import → `BuildLevel` → asset LevelItems → Sync Chapters) |
| `LevelInspectorWindow.AutoSolve.cs` | 150 | Thẻ Tự giải ở tab Lời giải, chạy thread nền |
| `LevelOps.cs` | 370 | Thao tác thuần trên model: def, block, grid, rule, step, `CanPlace`, `FindFreeSpot`, `RenameDef`, `RemoveDefCascade` |
| `LevelValidator.cs` | 136 | Trả `LevelIssue { Error, Message, Tab }`, Tab: 0 Lưới, 1 Món, 2 Công thức, 3 Lời giải |
| `ArtOps.cs` | 136 | Đọc cỡ PNG, backup, thay/cài/đổi tên ảnh, ghi `LevelItemConfigSO` |
| `ChaptersEditor.cs` | 117 | Vá tên/độ khó trong `chapters.json` bằng regex; `PlanInsert` chèn level mới (sao khuôn dòng bên cạnh, tự kiểm lại bằng JsonUtility) |
| `SimRunner.cs` | 69 | Chạy `dotnet run --project Sim` ở nền; thắng = output có `THẮNG sau` |
| `README.md` | 145 | Hướng dẫn dùng tool (vài chỗ cũ, mục 8) |
| `../GameBuilder.SingleLevel.cs` | ~115 | `GameBuilder.BuildLevel(number, rebuildScene, out message)`: nối lại LevelArt cho 1 level, tuỳ chọn dựng lại scene. **Level mới** (chưa có trong `GameConfig` / chưa có scene) được thêm đủ: nới `levels/levelArts/levelThumbs`, `SyncChapters`, tạo scene `Level_###`, thêm vào Build Settings. `LoadLevelArtAsset(number)` cho tool xem trước bố cục |
| `*.meta` | | Của Unity, giữ nguyên |

Tool dựa vào code game (grep trước khi dùng field, đừng đoán):

| Thứ | Nằm ở (`Assets/_Game/Scripts/`) |
|---|---|
| `LevelModel`, `GridModel`, `BlockDefModel`, `BlockModel`, `CombineRuleModel`, `Cell`, `BlockDef` | `Core/Rules/PuzzleModel.cs` |
| `LevelItemConfigSO`, `LevelArtSO`, `GameConfigSO` | `Data/` |
| `GameInfo.MenuRoot` = `"MakeItFit"` | `GameInfo.cs` |
| `CreateLevelArt`, `LayoutLevel`, `NewBoard`, `LevelScenePath` | `Editor/GameBuilder.Levels.cs` |
| `CreateSprites`, đường dẫn hằng, menu Build Game | `Editor/GameBuilder.cs` |
| `PuzzleBoardView.Bake` | `GamePlay/Puzzle/PuzzleBoardView.cs` |
| Import PNG thành Sprite (PPU 100) | `Editor/ArtImportPostprocessor.cs` |

## 4. Định dạng data level

```json
{
  "stageId": "suitcase-a",
  "grids": [
    { "id": "Grid_1", "width": 4, "height": 2, "inactive": [] },
    { "id": "inventory", "width": 4, "height": 4, "inactive": [] }
  ],
  "defs":   [ { "id": "chongao_2x2", "width": 2, "height": 2, "cells": [] } ],
  "blocks": [ { "def": "chongao_2x2", "grid": "inventory", "x": 0, "y": 2 } ],
  "rules":  [ { "inputs": ["chongao_2x2", "chongquan_2x2"], "outputs": ["chongaoquan_2x2"], "isBidirectional": false } ],
  "solution": [ "combine:chongao_2x2>chongquan_2x2", "place:chongaoquan_2x2@Grid_1:0,0" ]
}
```
(Ví dụ rút gọn, không phải level đầy đủ.)

| Field | Ý nghĩa |
|---|---|
| `grids[]` | `id` (`inventory` = khay), `width`, `height`, `inactive: ["x,y"]` = ô tắt, `tag` (tuỳ chọn) = khe chỉ nhận món cùng tag |
| `defs[]` | khai báo món, kể cả món ghép ra. `id` = `ten_WxH` = tên PNG. `cells: []` = đủ hình chữ nhật, chữ L thì `["0,0","1,0","1,1"]`. Tuỳ chọn: `usableTimes`, `tag`, `trash`, `locked` |
| `blocks[]` | món có sẵn lúc vào màn: `def`, `grid`, `x`, `y`; tuỳ chọn `usableTimes` (0 = theo def), `locked` |
| `rules[]` | `inputs[0]` = món **kéo**, `inputs[1]` = món đứng yên, `outputs` (0 hoặc nhiều), `isBidirectional` |
| `solution[]` | `combine:A>B`, `place:A@grid:x,y`, `discard:A` |

- Toạ độ: `(0,0)` = ô **dưới-trái**, `y` lên trên. Vị trí món = ô dưới-trái của khung WxH.
- Công cụ dùng N lần: có trong cả inputs và outputs + `usableTimes`. Nhiều rule trùng cặp input: lần thứ k lấy rule thứ k, **đừng đổi thứ tự**.
- Thắng = khay trống, không cần lấp kín bảng.
- `Win`/`Data` còn tính (không lưu trong JSON): role món (có trong `blocks` = ban đầu; không thì là input = trung gian; còn lại = hoàn thành), số ô khung, số lần ghép (số dòng `combine:`).

`Design/chapters.json`: `{ levelsPerChapter, chapters: [ { chapter, id, title, levels: [ { stageId, file, name, difficulty } ] } ] }`. Thứ tự trong file = số level trong game, **khác số file**. User nói "level 5" mà không rõ thì hỏi: số trong game hay số file.

## 5. Lấy và ghi data

### 5.1 Lấy

- Một level: đọc thẳng JSON. Tên/độ khó: tìm `"file": "level_###"` trong `chapters.json`.
- Trong code tool: `LevelCatalog.Load(out warning)` → `LevelDetails.Load(entry)` (từ đĩa) hoặc `LevelDetails.FromModel(entry, model)` (từ bản nháp). Ảnh, role, lời giải đã tính sẵn.
- Bảng tất cả level: phụ lục A → `Assets/levels_info.md` (repo chưa có file này).

### 5.2 Ghi trong tool

Mọi sửa đổi: `Edit(() => LevelOps.Xxx(draft.Model, ...))` (nút, dropdown) hoặc `EditField(...)` (ô nhập delayed). **UI không tự ghi JSON.**

`Save()` làm: hỏi nếu còn lỗi → `draft.Save()` (backup vào `Library/LevelInspectorBackup/`, ghi UTF-8 không BOM) → import → nếu đổi lưới thì hỏi dựng lại scene → `GameBuilder.BuildLevel` → hiện việc còn lại.

**Ghi thẳng, không qua nút Lưu, không Undo:** thay ảnh, đổi tên ảnh, scale/offset, thời gian riêng, tên/độ khó.

Thêm field mới vào data: sửa `PuzzleModel.cs` + `LevelWriter.Build` (không thêm ở đây thì **Lưu sẽ làm mất field**) + `LevelDraft.Normalize` nếu là mảng + `LevelValidator` + UI.

### 5.3 Claude ghi tay (không có Unity)

1. Sửa bằng thay chuỗi đúng chỗ, **giữ kiểu file**. Repo có 169 level: 162 kiểu mở rộng (indent 2, mỗi field một dòng), 7 kiểu gọn (mỗi phần tử một dòng). Đừng `json.dump` lại cả file.
2. Món mới: thêm `defs` (cả món kết quả) → `blocks` nếu có sẵn → `rules` → `solution` → PNG đúng tên.
3. Tự kiểm: id khai đủ, món không ra ngoài lưới, không đè ô tắt, không chồng nhau.
4. Kiểm thắng: `dotnet run --project Sim -- Assets/_Game/Levels/level_###.json` (cần .NET 8+; không có thì nói là chưa kiểm). Khay lớn: biến `SIM_MAX_STATES` hoặc `Tools/simfast`.
5. Ghi lời giải: lưu output vào `Tools/solutions/sol_###.txt`, rồi `dotnet run --project Sim -- --bake <json>`. **Luôn truyền file**, không thì bake mọi level.
6. Sửa tên/độ khó: vá đúng object trong `chapters.json`, không ghi lại cả file.
7. **Không chạy `Tools/mbparse.py` lên level đã sửa tay/bằng tool**, nó sinh lại từ merge_book và ghi đè.

## 6. Art

```
L###_<stageId>/
  1_nen/                    nền
  2_khung_chua/             khung (*_top vẽ đè), khung_o.png = ảnh 1 ô, tag_badge.png
  3_trang_tri/              trang trí cố định (không phải level nào cũng có)
  4_trang_tri_khi_thang/    bay vào lúc thắng
  4b_trang_tri_gan_hop/     trang trí gắn cố định vào hộp
  5_mon_ban_dau/  6_mon_trung_gian/  7_mon_hoan_thanh/   <id>.png
  8_anh_thang_that/         <stageId>.png
```

- Game và tool tìm `<id>.png` theo thứ tự 5 → 6 → 7. Một món có thể có nhiều bản.
- Thay ảnh: PNG trong suốt, đúng cỡ cũ, ghi đè cùng tên, giữ `.meta`. Backup vào `_art_backup/Ingame_<ngày>/` (chỉ bản gốc đầu tiên). Ngoài tool: `python -I Tools/art/install.py <mới.png> <đường dẫn trong Ingame>`.
- Reskin hàng loạt: `Design/ART_PIPELINE.md`.

## 7. Sau khi sửa (user làm trong Unity)

| Đã sửa | Cần làm |
|---|---|
| Món, ảnh, công thức, vị trí | Lưu trong tool tự dựng level đó. Sửa tay ngoài tool: **MakeItFit > Build Game** |
| Bố cục (vị trí lưới) | Lưu bố cục trong tool (ghi `LevelLayouts/<stageId>.json`, tự dựng LevelArt) rồi dựng lại scene (hộp thoại hỏi) |
| Lưới, khay, bố cục | **MakeItFit > Rebuild This Level Scene** (mất chỉnh tay trong scene). Lòng khung phải khớp lưới (`cellPx`, `grids` trong `LayoutOverride`) |
| Tên, độ khó, chapter | **MakeItFit > Sync Chapters** |
| Level chưa từng Build | **Build Game** một lần |
| Mọi thay đổi data | Chạy kiểm thắng, Play thử, cập nhật `merge_book.md` |

Log `thiếu sprite block '...'` = tên PNG không khớp `id`. Log `bố cục khung ước lượng` = Unity chưa compile Layouts mới.

Tạo **level mới**: nút **Tạo level mới** ở màn level dự kiến (README mục M). Level không có trong plan thì theo `HANDOFF.md` mục 3.

## 8. Bẫy và giới hạn đã biết của tool

- **Tạo level mới** (`LevelCreator`): chưa chạy thử trong Unity. Chưa đọc được `GameBuilder.Levels.cs`/`SingleLevel.cs` khi viết, nên tên ảnh tạm (`nen.png`, `khung.png`, `khung_o.png`, ô 128px) và việc `BuildLevel` có tự tạo asset LevelItems hay không là **đoán**; thiếu asset thì `LevelCreator` tự tạo rỗng. Lưới lấy từ ô "Khung chứa" của plan bằng regex `WxH`, khay mặc định 4x4. `chapters.json` chèn bằng sao khuôn dòng level bên cạnh: nếu dòng đó có field lạ thì field đó bị sao theo.
- **Bố cục lưu riêng**: `GameBuilder.LayoutLevel` đọc `LevelLayoutStore.Load(stageId)` và ĐÈ lên `LayoutOverrides` (vị trí lưới, tâm khung, cỡ ô, x khay). Khay: y vẫn do `PuzzleBoardView.TightenTray` tính lúc chạy, tool lưu thêm `trayOffsetY` (lệch y, + = lên) để cộng vào. **Phía game phải đọc `trayOffsetY`** (`LevelArtSO` thêm field, `GameBuilder.LayoutLevel` chép từ `saved`, `TightenTray` cộng vào y). Chưa vá (lúc viết tool không có `PuzzleBoardView.cs`, `GameBuilder.Levels.cs`, `LevelArtSO.cs`): thiếu thì xem trước trong tool lệch y còn game thì không. Tool lấy giá trị ban đầu từ asset LevelArt đã Build (level chưa Build thì không có ảnh xem trước). Chưa chạy thử trong Unity: kiểm kéo thả (`AttachLayoutDrag`, PointerCapture) và độ khớp xem trước với game.
- **Lỗi "chapters.json thiếu level_###.json" sau khi tạo level mới** (đã sửa): `BuildLevel` cũ thoát sớm khi level nằm ngoài `GameConfig.levels` nên `Sync Chapters` không thấy level. Nay `BuildLevel` tự nới mảng, tạo scene, thêm Build Settings và chạy `SyncChapters`.
- **Món mới + chọn ảnh** (`NewItemForm`, `CreateItemFromForm`): id luôn do người dùng đặt (tên + `_WxH`). Id trùng tên file ảnh thì dùng thẳng file; id khác thì **chép** ảnh sang `<id>.png` cùng thư mục (`ArtOps.InstallNew`), nên nhiều món chung một hình = nhiều file PNG riêng, thay ảnh món này không đổi món kia. Làm vậy vì game tìm ảnh theo `<id>.png`; muốn một file dùng chung thật phải thêm field `art` vào `BlockDefModel` + sửa chỗ game/GameBuilder tìm sprite (chưa làm).
- **Đổi id món** đổi tên PNG và entry asset ngay, còn JSON đợi Lưu. Đổi xong mà Huỷ/Undo thì JSON trỏ id cũ, ảnh mang tên mới. Luôn Lưu ngay sau khi đổi id.
- README mục 5 ghi tool không tự build: **sai**, `Save()` và thay ảnh đều gọi `BuildLevel`.
- README ghi 171 level và "writer giống từng byte 171/171": repo hiện có 169, chưa kiểm lại.
- UI Toolkit: README ghi phần giao diện chưa chạy thử trong Unity (tại lúc viết README).
- Ô nhập dùng `isDelayed = true`; dựng lại UI từ ô nhập phải qua `ScheduleBodyRender` để không mất cú click.
- Project tắt domain reload khi Play và chỉ dùng Input System (`CLAUDE.md`).
- Cuộn: cả header lẫn thân nằm trong `mainScroll`. `RenderBody(true)` giữ offset và tạm đặt `minHeight` cho `bodyHost` để offset không bị kẹp khi dựng lại. Tab/bộ lọc/chế độ xem gọi `RenderBody()` (giữ cuộn); chỉ đổi level (`RenderAll(false)`) mới cuộn về đầu.
- Tab Lưới có thêm trường `showCompare` (cũng lưu trong `Settings`). Chế độ so sánh chỉ xem, `GridsEditable` = false.
- Popup chọn món là lớp phủ trên `rootVisualElement`: dựng lại `CreateGUI` hoặc `LoadDetails` phải đóng nó (đã làm). Chưa chạy thử trong Unity, cần mở tool kiểm.

## 9. Khi giao code tool

Giao đúng cấu trúc: `LevelInspector/` (kèm `.meta` cũ), `GameBuilder.SingleLevel.cs` và `GameBuilder.Levels.cs` (đã vá `LayoutLevel` đọc `LevelLayoutStore`; hai file này nằm ở `Assets/_Game/Scripts/Editor/`, ngoài thư mục tool). Nói rõ file nào đổi, chỗ nào chưa chắc, cần bấm gì để thử. Thêm/đổi file, hàm hay định dạng data thì **cập nhật CODEMAP này**.

## Phụ lục A: scan_levels.py

Lưu ở gốc repo, chạy `python scan_levels.py` → `Assets/levels_info.md` (file sinh ra, không sửa tay).

```python
#!/usr/bin/env python3
"""Quét level của Neat Pack và xuất bảng Markdown. Không cần cài thêm thư viện.

  python scan_levels.py                      # chạy ở gốc repo -> Assets/levels_info.md
  python scan_levels.py D:/path/Neat-Pack-It # chỉ định gốc repo
  python scan_levels.py . -o duong/dan/khac.md
"""
import argparse
import json
import re
import sys
from pathlib import Path


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def load_meta(root):
    """stageId -> (tên, độ khó). Ưu tiên chapters.json, thiếu tên thì lấy merge_book.md."""
    meta = {}
    book = root / "Design" / "merge_book.md"
    if book.exists():
        pat = r'^## L\d+ · (\S+) — "([^"]+)"'
        for sid, name in re.findall(pat, book.read_text(encoding="utf-8"), re.M):
            meta[sid] = (name, None)
    chapters = root / "Design" / "chapters.json"
    if chapters.exists():
        for ch in read_json(chapters).get("chapters", []):
            for lv in ch.get("levels", []):
                sid = lv.get("stageId")
                if sid:
                    old = meta.get(sid, ("", None))
                    meta[sid] = (lv.get("name") or old[0], lv.get("difficulty"))
    return meta


def item(def_id):
    return re.sub(r"_\d+x\d+$", "", def_id)


def formula(rule):
    arrow = " ↔ " if rule.get("isBidirectional") else " → "
    left = arrow.join(item(x) for x in rule.get("inputs", []))
    right = " + ".join(item(x) for x in rule.get("outputs", [])) or "(không ra món)"
    return f"{left} = {right}"


def cell(value):
    return str(value).replace("|", "\\|")


def row(path, meta):
    d = read_json(path)
    num = int(re.search(r"(\d+)$", path.stem).group(1))
    sid = d.get("stageId", "")
    name, diff = meta.get(sid, ("", None))
    boards = [g for g in d["grids"] if g["id"] != "inventory"]
    tray = next((g for g in d["grids"] if g["id"] == "inventory"), None)

    sizes = "; ".join(f"{g['width']}x{g['height']}" for g in boards)
    cells = sum(g["width"] * g["height"] - len(g.get("inactive") or []) for g in boards)
    merges = sum(1 for s in d.get("solution", []) if s.startswith("combine:"))
    return [
        num, name, sid, path.stem,
        "" if diff is None else f"{diff:g}".replace(".", ","),
        sizes, cells,
        f"{tray['width']}x{tray['height']}" if tray else "",
        len(d.get("blocks", [])), merges,
        "<br>".join(cell(formula(r)) for r in d.get("rules", [])),
    ]


def main():
    ap = argparse.ArgumentParser(description=__doc__,
                                 formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("root", nargs="?", default=".", type=Path, help="gốc repo")
    ap.add_argument("-o", "--out", default=None, type=Path)
    a = ap.parse_args()
    a.out = a.out or a.root / "Assets" / "levels_info.md"

    folder = a.root / "Assets" / "_Game" / "Levels"
    files = sorted(p for p in folder.glob("level_*.json") if re.fullmatch(r"level_\d+", p.stem))
    if not files:
        sys.exit(f"Không thấy level_*.json trong {folder.resolve()}\n"
                 "Hãy chạy ở gốc repo hoặc truyền đường dẫn repo vào.")

    meta = load_meta(a.root)
    header = ["Level", "Tên level", "Stage ID", "File", "Độ khó", "Kích thước khung",
              "Số ô khung", "Khay", "Số món ban đầu", "Số lần ghép", "Công thức ghép"]
    lines = ["# Thông tin các level", "",
             "| " + " | ".join(header) + " |",
             "|" + "---|" * len(header)]
    errors = []
    for p in files:
        try:
            r = row(p, meta)
        except Exception as e:
            errors.append(f"{p.name}: {type(e).__name__}: {e}")
            continue
        r[1] = cell(r[1])
        lines.append("| " + " | ".join(map(str, r)) + " |")

    a.out.parent.mkdir(parents=True, exist_ok=True)
    a.out.write_text("\n".join(lines) + "\n", encoding="utf-8")
    for e in errors:
        print("LỖI", e)
    print(f"OK: {len(files) - len(errors)}/{len(files)} level -> {a.out.resolve()}")


if __name__ == "__main__":
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    main()
```
