# Nhánh `levels/B` — việc cho máy ở nhà

> Đọc file này trước. Sau đó đọc `CLAUDE.md`, `HANDOFF.md` (quy trình) và `TASKS.md` (quy tắc làm song song).
> Câu giao việc cho agent: **"Đang ở nhánh `levels/B`. Đọc BRANCH_B.md, CLAUDE.md, HANDOFF.md, TASKS.md rồi làm level 37–48 theo BRANCH_B.md."**

## 1. Phạm vi

Làm **level 37–48** (3 chương: Kitchen Cabinet, Family room, Jobs Kit). Song song, máy công ty làm level 26–36 trên nhánh `levels/A`.

| Level | stageId | Tên | Bảng | Khay | Số lần ghép (lời giải) | Art |
|---|---|---|---|---|---|---|
| 37 | `roomcabinet-a` | Spice Cabinet | Grid_1 4x2; Grid_2 4x2; Grid_3 2x3; Grid_4 2x2 | 8x6 | 5 | `10_Kitchen_Cabinet/L037_roomcabinet-a` |
| 38 | `roomcabinet-b` | Kitchen Cupboard | 9 lưới: 2x1, 3x1, 2x2, 2x2, 2x3, 1x3, 1x3, 2x2, 2x2 | 8x5 | 3 | `10_Kitchen_Cabinet/L038_roomcabinet-b` |
| 39 | `roomcabinet-c` | Spice Cabinet | Grid_1 6x3; Grid_2 6x2 | 7x5 | 1 | `10_Kitchen_Cabinet/L039_roomcabinet-c` |
| 40 | `roomcabinet-d` | Ceramic Tea Set | Grid_1–4 2x2; Grid_5 2x3; Grid_6 2x1 | 7x5 | 3 | `10_Kitchen_Cabinet/L040_roomcabinet-d` |
| 41 | `roomcabinet-e` | Bathroom Shelves | Grid_1 5x2 (9 ô); Grid_2 5x2 | 7x5 | 4 | `11_Family_room/L041_roomcabinet-e` |
| 42 | `roomcabinet-f` | Medical Cabinet | Grid_1 6x2; Grid_2 4x1; Grid_3 4x1; Grid_4 2x2 | 6x5 | 1 | `11_Family_room/L042_roomcabinet-f` |
| 43 | `roomcabinet-g` | Desk drawers | Grid_1 5x5 | 7x5 | 4 | `11_Family_room/L043_roomcabinet-g` |
| 44 | `roomcabinet-h` | Toy storage cabinet | Grid_1 6x4 | 6x5 | 4 | `11_Family_room/L044_roomcabinet-h` |
| 45 | `jobskit-a` | Sewing box | 6 lưới: 1x3, 3x3, 2x1, 2x1, 1x2, 1x2 | 6x5 | 4 | `12_Jobs_Kit/L045_jobskit-a` |
| 46 | `jobskit-b` | Barista Set | Grid_1 3x4; Grid_2 3x4 | 6x5 | 1 | `12_Jobs_Kit/L046_jobskit-b` |
| 47 | `jobskit-c` | First Aid Box | Grid_1 6x5 | 7x6 | 2 | `12_Jobs_Kit/L047_jobskit-c` |
| 48 | `jobskit-d` | Painting set | 6 lưới: 1x3, 3x3, 1x3, 2x2, 2x2, 1x2 | 7x6 | 4 | `12_Jobs_Kit/L048_jobskit-d` |

Chi tiết từng level (món, công thức, lời giải): `Design/merge_book.md`, mục `## L37` … `## L48`. Art: `Assets/_Game/Art/Ingame/<thư mục ở bảng trên>`.

**Cơ chế:** các level này chỉ cần luật đã có (lưới nhiều mảnh, ô tắt, ghép có chiều, ra nhiều món). Không có rác, không có món đặt xoay sẵn. Nếu gặp cơ chế chưa có thì **dừng level đó**, ghi vào `TASKS.md` và báo; không tự sửa luật.

**Đã biết trước:** cả 12 level **không có thư mục `8_anh_thang_that`**, nên popup thắng sẽ hiện khung ảnh trống. Đây không phải lỗi của bạn; ghi chú lại, art bổ sung sau.

## 2. Cách làm mỗi level

Theo `HANDOFF.md` mục 3, tóm tắt:
1. Đọc công thức trong merge_book.
2. `python Tools/survey.py <thư mục art> L0xx` → xem ảnh `Tools/out/L0xx_frame.png`.
3. Đo khung bằng `Tools/gridov.py`, `Tools/fastmatch.py` và mask màu.
4. Thêm bố cục vào **`Assets/_Game/Scripts/Editor/Layouts/GameBuilder.Layouts.B.cs`** (chỉ file này).
5. Viết `Assets/_Game/Levels/level_0xx.json` bằng `Tools/mklevel.py` (hàm `level2`).
6. Bot: `cd Sim && dotnet run -- ../Assets/_Game/Levels/level_0xx.json > ../Tools/solutions/sol_0xx.txt` phải ra **THẮNG**.
7. Unity: refresh/compile → **MakeItFit > Build Game** → kiểm log không có `bố cục khung ước lượng`.
8. Bot chơi trong Unity: `python Tools/playsol.py <số level> Tools/solutions/sol_0xx.txt` → xem 4 ảnh trong `Tools/out/`: đồ đúng ô, khung không tràn màn, thắng.

Muốn sửa bố cục level đã có scene: xoá `Assets/_Game/Scenes/Levels/Level_0xx.unity` rồi Build Game lại (Build Game không ghi đè scene đã có).

## 3. Commit

Sau Build Game, bỏ các thay đổi chỉ đổi mã định danh nội bộ:
```
git restore Assets/Resources/UICanvases Assets/_Game/Scenes/GamePlay.unity Assets/_Game/Scenes/Home.unity Assets/_Game/Scenes/Loading.unity
```
Rồi commit, mỗi level hoặc vài level một lần:
- `Assets/_Game/Levels/level_0xx.json`
- `Assets/_Game/Scenes/Levels/Level_0xx.unity` (+ `.meta`)
- `Assets/_Game/ScriptableObjects/LevelArt/level_0xx.asset` (+ `.meta`)
- `Assets/_Game/Scripts/Editor/Layouts/GameBuilder.Layouts.B.cs`
- `Tools/solutions/sol_0xx.txt`
- `ProjectSettings/EditorBuildSettings.asset`
- dòng `levels/B` trong bảng tiến độ của `TASKS.md`

Push: `git push origin levels/B`. Thỉnh thoảng kéo `main` về: `git fetch && git merge origin/main`.

**Không sửa:** `Assets/_Core`, `Assets/_Game/Scripts/Core/Rules/*`, `Assets/_Game/Scripts/GamePlay/Puzzle/*`, `Sim/Program.cs`, `GameBuilder.Levels.cs`, `GameBuilder.Layouts.A.cs`, `HANDOFF.md`.

## 4. Xong khi

- 12 level 37–48 đều có JSON, scene, bố cục; bot Sim thắng; bot chơi trong Unity thắng, console sạch.
- Bảng tiến độ trong `TASKS.md` đã cập nhật; nhánh `levels/B` đã push.
- Báo lại những điểm tự quyết (ô trống, kích thước khay, hình món không chữ nhật…) để người duyệt.
