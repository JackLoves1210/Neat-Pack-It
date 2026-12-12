# HANDOFF — Neat Pack (Make It Fit: Packing Puzzle)

> Bàn giao project. Phiên Claude Code mới: "Đọc CLAUDE.md và HANDOFF.md rồi làm tiếp level 26".
> **Làm song song 2 nhánh: xem `TASKS.md`** (phân công level, quy tắc tránh xung đột).
> Cập nhật: 2026-12-11 · Repo: https://github.com/JackLoves1210/Neat-Pack-It (nhánh `main`)

---

## 1. Thông tin dự án

| Mục | Nội dung |
|---|---|
| Tên game | **Neat Pack** (`GameInfo.Name`). MenuRoot vẫn là `MakeItFit`, SaveKey không đổi |
| Thể loại | Puzzle xếp đồ 2D dọc: kéo món từ khay lên bảng, ghép món (kéo A lên B, có chiều), khay trống = thắng, 180 s |
| Unity | 6000.3.15f1, URP 2D, DOTween, **Input System**, Enter Play Mode Options (tắt domain reload) |
| Bộ khung | BaseProject, core `Assets/_Core` (không sửa) |
| Màn hình | dọc 1080x1920, PPU 100 |
| Thiết kế | `Design/GDD.md` (luật), `Design/merge_book.md` (công thức + lời giải từng level), `Design/merge_book_check.md` |
| Skill quy trình | `.claude/skills/unity-game-from-design/` (SKILL.md, starter, references, scripts) |

**Trạng thái (2026-12-11):** `main` có đủ **L1–167**, bot thắng mọi lời giải (`simfast --check` 167/167) và đã chơi thử trong Unity; Build Game ra 167/167. Đợt 4 (**L121–167**, 47 level ngoài lineup trong merge_book) đã gộp vào `main`. Từ đây làm thẳng trên `main` (một máy). Art reskin "Neat Pack" đã cài L1–25; L26–28 có bản nháp trong `_art_staging` (xem `_art_staging/HANDOFF_ART.md`). Các level chờ duyệt bố cục: xem trang tiến độ (mục "Bảng tiến độ chung" trong `TASKS.md`).

## 2. Cách chạy

1. Mở project bằng Unity 6000.3.x, chờ import.
2. Menu **MakeItFit > Build Game**: dựng config, prefab, UI, scene Loading/Home/GamePlay, LevelArt (`Assets/_Game/ScriptableObjects/LevelArt/level_###.asset`) và **tạo scene `Assets/_Game/Scenes/Levels/Level_###.unity` còn thiếu**.
   - Scene level được bake sẵn (nền, khung, gốc lưới). Build Game **không ghi đè scene đã có**. Sửa bố cục một level thì xoá scene của level đó rồi Build lại, hoặc dùng **MakeItFit > Rebuild Level Scenes (overwrite)** (dựng lại tất cả).
3. Bấm Play (luôn chạy từ scene Loading). Cheat HUD: WIN / LOSE / RESET.
4. Xoá save: **MakeItFit > Reset Player Data**.
5. Kiểm compile không cần mở Unity: `bash .claude/skills/unity-game-from-design/scripts/check-compile.sh . Assets/_Game/Scripts`

## 3. Quy trình làm 1 level (đã dùng cho L4–L48)

> Chỉnh lại một level đã có (tăng số merge, vẽ lại art, căn lưới, âm thanh) thì làm theo `Design/level_polish_workflow.md`, viết từ lần chỉnh Level 1 ngày 2026-12-12.

Art mỗi level ở `Assets/_Game/Art/Ingame/<NN_Theme>/L###_<stageId>/`:
`1_nen` (nền, có thể 2 mảnh), `2_khung_chua` (khung + `*_top`/`*_bottom` vẽ đè), `3_trang_tri` (đồ trang trí cố định), `5_mon_ban_dau` / `6_mon_trung_gian` / `7_mon_hoan_thanh` (sprite món, tên `ten_WxH`), `4_trang_tri_khi_thang` (đồ trang trí bay vào lúc thắng, không kèm vị trí: `WinSequence` tự xếp quanh hộp), `8_anh_thang_that` (ảnh thắng vẽ sẵn, giờ chỉ là dự phòng).

1. **Đọc công thức** trong `Design/merge_book.md` (bảng, khay, món, rule, lời giải).
2. **Xem art:** `python Tools/survey.py <thư mục level> L###` → liệt kê kích thước, ghép ảnh khung vào `Tools/out/L###_frame.png`.
3. **Đo khung:**
   - `python Tools/gridov.py <khung.png> Tools/out/g.png` phủ lưới 50/100 px để đo bằng mắt.
   - `python Tools/fastmatch.py <khung.png> <khung_top.png>` dò vị trí mảnh trước → `frontPx`.
   - Đo lòng hộp bằng mask màu (numpy + scipy `ndimage.label`): tìm bbox các vùng sáng/đồng màu → tâm lưới (pixel, gốc = tâm ảnh, y lên) và `cellPx` (kích thước ô theo pixel).
4. **Thêm `LayoutOverride`** cho stageId (level 26 trở đi: trong file Layouts của nhánh, `Assets/_Game/Scripts/Editor/Layouts/`, xem `TASKS.md`; level 1–25 nằm trong `Assets/_Game/Scripts/Editor/GameBuilder.Levels.cs`) (mọi số đo đều là pixel trên ảnh khung):
   - `containerCenter` (world), `cellPx`, `cellSize` (giảm khi khung to), `trayCenter`, `grids` (tâm từng lưới), `frontPx`.
   - `containerName` (khi `2_khung_chua` có nhiều ảnh), `frontName` (mảnh trước; `""` = không có).
   - `overlays` (đè lên đồ, order 40), `underlays` (lót dưới khung, order -70), `decor` (từ `3_trang_tri`, order -45).
   - Giá trị lớp là `Vector3(x, y, scale)`. Tên có hậu tố `#n` để dùng 1 ảnh nhiều lần.
5. **Viết JSON level** bằng `python Tools/mbparse.py <n>` (đọc thẳng merge_book: món, rule, `dùng N lần`, KHÓA, rác, `tag X`; tuỳ chọn `--cells`, `--inactive`, `--tray`). Cách cũ: `Tools/mklevel.py` (hàm `level2(...)`: tự xếp khay, hỗ trợ `uses`, `locked`, `defuses`; sau đó vá thêm `cells` cho món không chữ nhật, `tag` cho khe). Xem các ví dụ trong phần cuối file.
6. **Bot kiểm level:** `cd Sim && dotnet run -- ../Assets/_Game/Levels/level_###.json > ../Tools/solutions/sol_###.txt`.
   - Level lớn: đặt biến môi trường `SIM_MAX_STATES` (mặc định 500000), ví dụ `SIM_MAX_STATES=3000000`.
   - Khay lớn (Sim không kịp): `dotnet run --project Tools/simfast -- Assets/_Game/Levels/level_###.json > Tools/solutions/sol_###.txt` (ghép trước, xếp sau, tự bỏ rác, chạy lại bằng `PuzzleRules` để kiểm).
   - Dự phòng: `python Tools/packsol.py <n> --mb` (ghép theo dãy merge_book rồi xếp bảng).
   - L24, L29 viết tay theo merge_book.
7. **Build Game** (xem gotcha #1), rồi **bot chơi trong Unity** và chụp ảnh:
   ```
   python .claude/skills/unity-game-from-design/scripts/unity_mcp.py call manage_editor '{"action":"play"}'
   python .claude/skills/unity-game-from-design/scripts/unity_mcp.py code Tools/unity/run_in_background.cs
   python Tools/playsol.py 21 Tools/solutions/sol_021.txt      # ảnh ở Tools/out/l21_*.png
   python .claude/skills/unity-game-from-design/scripts/unity_mcp.py code Tools/unity/hide_win.cs
   ```
   Kiểm 4 ảnh (start / merged / before_last / win): đồ nằm đúng ô, khung không tràn màn, popup thắng hiện.

## 4. Luật đã cài (`Assets/_Game/Scripts/Core/Rules`, C# thuần, dùng chung với `Sim/`)

| Cơ chế | Dữ liệu JSON | Ghi chú |
|---|---|---|
| Lưới nhiều mảnh, ô tắt | `grids[].inactive: ["x,y"]` | y lên, (0,0) = dưới-trái |
| Món không chữ nhật | `defs[].cells: ["x,y"]` | VD máy sấy chữ L (L18, L24) |
| Ghép có chiều / hai chiều | `rules[].inputs[0]` = món kéo, `isBidirectional` | |
| Ra nhiều món | `outputs` lặp | món ra thêm hiện ở ô trống gần nhất, hết chỗ thì vào khay |
| Công cụ giữ lại, dùng N lần | món có trong cả inputs và outputs; `blocks[].usableTimes` hoặc `defs[].usableTimes` | công cụ bật về chỗ cũ, hết lượt thì biến mất (L12, L14, L16) |
| Thiết bị khoá | `blocks[].locked: true` | không kéo được, chỉ làm đích ghép (L13) |
| Khe có tag | `grids[].tag` + `defs[].tag` | hai chiều: lưới có tag chỉ nhận món cùng tag, món có tag chỉ vào lưới cùng tag (L16, L30) |
| Rác | `defs[].trash: true` | không đặt lên bảng được; kéo món rác lên bảng thì hiện thùng rác giữa bảng, thả vào để bỏ (`TryDiscard`) (L31, L32, L36) |
| Nhiều rule cùng cặp input + công cụ N lần | nhiều `rules[]` cùng `inputs`, công cụ có `usableTimes` (ở `blocks[]` hoặc `defs[]`, luật đếm theo `Block.MaxUses`) | lần dùng thứ k chọn rule thứ k theo thứ tự trong JSON (L26: bảng màu ra đen → vàng → xanh) |
| Lineage "nuốt rồi trả" | công cụ có lượt giới hạn (`blocks[].usableTimes` hoặc `defs[].usableTimes`) bị tiêu vào output khác (không có trong `outputs`); rule sau ghi lại công cụ đó trong `outputs` | `Block.Carried` mang lượt còn lại qua các món; khi rule trả công cụ về, nó quay lại với lượt còn lại − 1, hết lượt thì không trả (L58 súng bắn len, L113 bếp từ dùng 2 lần). Lineage đi cả qua thiết bị khoá đổi trạng thái (L149: bếp điện trong chảo/nồi khoá) |
| Thiết bị khoá đổi trạng thái | merge_book ghi "(KHÓA)" ở món ra -> `defs[].locked` (mbparse tự ghi) | món ra đó vẫn khoá nếu sinh ra từ ghép lên món đang khoá (chảo L81, máy pha cà phê L82, nhiều nồi/chảo L120); món ra khác không khoá |
| Món đặt xoay sẵn | merge_book ghi "(xoay 90°/270°)" | không cần luật: ảnh đã vẽ đúng chiều WxH trong tên (L32, L55, L58, L59), giữ nguyên WxH |
| Khay tự xếp lại | không cần dữ liệu | món ra không có chỗ trong khay thì xếp lại cả khay: first-fit trước, kẹt thì quay lui (giới hạn 20000 bước). Bản cũ chỉ first-fit nên có lúc đặt đè món (L165) |
| Thắng | khay trống | không bắt buộc lấp đầy bảng |

## 5. Công cụ

| Đường dẫn | Vai trò |
|---|---|
| `Sim/` | bot .NET (BFS) kiểm level thắng được, in lời giải |
| `Tools/playsol.py`, `Tools/unity/*.cs` | bot chơi lời giải trong Unity qua MCP, chụp ảnh |
| `Tools/mbparse.py` | sinh JSON level từ merge_book (cách chính) |
| `Tools/simfast` | bot nhanh cho khay lớn (.NET), in lời giải cùng định dạng Sim, có bước `rác: bỏ X` |
| `Tools/packsol.py` | dự phòng: ghép theo dãy cho trước rồi xếp bảng bằng quay lui |
| `Tools/mklevel.py`, `Tools/levels_b.py` | cách sinh JSON cũ (L1–25, L37–48), giữ làm bản ghi |
| `Tools/survey.py`, `gridov.py`, `fastmatch.py` | xem và đo art |
| `Tools/frontfit.py <khung.png> <khung_top.png>` | tính `frontPx` của mảnh trước (khớp ảnh với đáy khung, quy về cách game căn đáy-giữa) |
| `Tools/fixdef.py <level.json> <defId> <W>x<H>` | sửa khung món khi tên `ten_WxH` sai so với hình, rồi đặt lại món vào chỗ trống trong khay |
| `Tools/inner.py`, `Tools/gridtry.py` | đo lòng khung tự động (cellPx, tâm lưới); vẽ thử lưới lên khung để chỉnh bằng mắt |
| `Tools/simfast --check <level.json> <sol.txt>` | phát lại lời giải đã lưu theo luật hiện tại, in OK/HỎNG (chạy hết L1–120 sau khi sửa luật hoặc gộp nhánh) |
| `Tools/unity/winstate.cs` | sau khi bot chơi: PopupWin đã hiện chưa, còn đang chơi không |
| `Tools/solutions/sol_###.txt` | lời giải L1–L120 (playsol hiểu `ghép`, `rác: bỏ`, `đặt`) |
| `.claude/skills/unity-game-from-design/scripts/unity_mcp.py` | điều khiển Unity Editor (MCP server `http://127.0.0.1:8080`, package `com.coplaydev.unity-mcp`) |

## 6. Gotcha đã gặp

1. **Refresh trước khi Build:** nếu Unity chưa compile lại code Editor, Build Game dùng `LayoutOverride` cũ và log báo `bố cục khung ước lượng`. Luôn `refresh_unity` (compile) trước, kiểm log không còn dòng đó. Scene tạo ra từ lần build sai phải xoá rồi build lại (gotcha ở mục 2).
2. **Bot kéo giữa tâm món 2x2** rơi đúng ranh giới 4 ô → không nhấc được món. `Tools/unity/drag.cs` đã lệch điểm bấm (0.03, 0.02).
3. **Sim gộp trạng thái** theo loại món: món không có trong rule được gộp theo hình, có tính tag và số lượt dùng. Thêm cơ chế mới thì nhớ cập nhật `Kind/Key` trong `Sim/Program.cs`.
4. Play mode khi Unity không focus chạy rất chậm: chạy `Tools/unity/run_in_background.cs` sau khi vào Play.
5. MCP mất kết nối (WebSocket đóng): khởi động lại Unity / MCP server.
6. **Sau khi merge nhánh**, refresh xong Unity có thể vẫn chưa nạp file Layouts mới: Build Game lặng lẽ dùng bố cục ước lượng cho các level đó (L37–48 lần gộp đợt 1, LevelArt bị đổi `containerWidth`/`cellSize`). Trước khi Build chạy `unity_mcp.py code Tools/unity/layouts.cs`: phải thấy đủ `LayoutOverrides_A` và `LayoutOverrides_B` với số level đúng. Sau Build, `git diff Assets/_Game/ScriptableObjects/LevelArt` của level cũ phải trống.

7. **MCP treo, log báo `[WebSocket] Connection closed` lặp lại, Unity vẫn chạy:** thường không phải mất kết nối mà là hộp thoại "scene đã đổi trên đĩa, reload?" đang chờ trong Editor. Gây ra khi `git restore`/`checkout`/`stash`/`merge` đụng file `.unity` của scene đang mở (đã gặp 2026-12-11 khi restore Loading/Home/GamePlay sau Build Game). Bấm Reload trong Unity là chạy tiếp. Phòng tránh: sau Build Game để yên thay đổi scene/prefab (không commit), không restore khi Unity đang mở.

## 7. Việc còn lại

- [x] **L1–L48** chơi được, bot thắng trong Unity (đợt 1 gộp vào `main` ngày 2026-12-11).
- [x] **L49–L120** chơi được, bot thắng trong Unity (đợt 2 và 3, gộp vào `main` ngày 2026-12-11). Cơ chế thêm: món đặt xoay sẵn, lineage "nuốt rồi trả", thiết bị khoá đổi trạng thái, rule thứ k theo lượt của chính món (`Block.MaxUses`).
- [x] **L121–L167** (đợt 4, 47 level "ngoài lineup" trong merge_book, đánh số theo thứ tự merge_book; art ở `Ingame/99_ngoai_lineup/L1xx_<stageId>`). Bot thắng trong Unity, gộp vào `main` ngày 2026-12-11. 29 level ghi "review" trên trang. L160, L161 không có ảnh khung: lưới đặt thẳng trên nền.
- [ ] Duyệt bố cục các level ghi "review" trên trang tiến độ (nhiều khung nhiều ngăn phải đoán lưới nào vào ngăn nào; L112 không có khung). Lỗi lặp ở nhiều level: chữ HUD khó đọc trên nền tối. (Khay đồ to tràn đáy màn hình: đã sửa 2026-12-12, `CameraFit` zoom ra tới `maxZoomOut` 1.3 khi hộp + khay không vừa vùng chơi, `PuzzleBoardView.CoverView` giãn nền phủ khung nhìn. Dải nút WIN/LOSE/RESET chỉ có trong Editor/Development build, có thể che hàng cuối khay khi bot chơi.)
- [ ] Món hình chữ L có tên lệch kích thước: L100 `binhmokalaphinhchuL_2x1` thật ra vẽ 2x2 (def đã sửa thành 2x2, 3 ô). Sau khi gộp nhánh, kiểm GameConfig không có ô `{fileID: 0}` (đã gặp ở đợt 2 và 3), có thì Build lại rồi commit.
- [x] **Màn thắng mới** theo `Design/ref/win_sequence` (`GamePlay/WinSequence.cs`): ẩn HUD → đồ trang trí `4_trang_tri_khi_thang` bay vào chỗ trống quanh hộp → khung ngắm → chụp vùng khung (render camera vào RenderTexture, không dính UI; lưu `persistentDataPath/StageWins/<stage>.png`) → chớp trắng → PopupWin hiện ảnh vừa chụp, tim, lấp lánh. Mọi level đều có ảnh thắng; `8_anh_thang_that` chỉ dùng khi chụp lỗi. Bot thử L1, L21, L37. Cheat WIN cũng chạy màn này.
- [ ] Màn thắng: còn thiếu âm thanh chụp ảnh (chưa có file SFX). Popup vẫn giữ nút Home và dòng Level/tên/+coins (video không có): chờ người dùng quyết. Vị trí trang trí là tự xếp, chưa đúng ý đồ art gốc.
- [ ] L31, L36 thắng được mà không cần làm hết công thức (simfast thắng L31 với 0 lần ghép, L36 với 2): bảng dư chỗ. Cần duyệt có siết lại không.
- [ ] Điểm tự quyết L29–32, L38–48: xem ghi chú từng level trên trang tiến độ.
- [ ] **Hiệu ứng thắng "Cooked"** cho chapter Grill (GDD: `WinTransformRule`) — chưa có art món chín.
- [ ] Decor bàn trang điểm L3 (cọ, son), file SFX.
- [ ] Reskin art "Neat Pack" cho level 26 trở đi (L1–25 đã cài; L26–28 nháp trong `_art_staging`, hướng dẫn ở `_art_staging/HANDOFF_ART.md`, xem mục 8).
- [ ] Các điểm tự quyết cần người duyệt: tag khe L16 (theo ảnh thắng), hình chữ L của máy sấy L18/L24 (bỏ trống góc dưới-trái), ô trống bảng L11/L14/L15, kích thước khay một số level, bút lông L25 giữ 1x3 dọc.

## 8. Reskin art (Neat Pack)

**Quy trình đầy đủ: `Design/ART_PIPELINE.md`** (prompt ChatGPT, cắt, khớp kích thước, cài art giữ `.meta`), style guide `Design/ArtStyle_NeatPack.md`, script ở `Tools/art/`.

- Làm bằng ChatGPT trong một phiên Claude riêng; bản nháp/nguồn ở `_art_staging/` (ui_neatpack, level_neatpack).
- Art gốc trước reskin sao lưu ở `_art_backup/` (UI_2026-12-10, Ingame_2026-12-10).
- Quy tắc: giữ nguyên kích thước canvas và GUID `.meta` khi thay art, để `LayoutOverride` và prefab không phải sửa. Sau khi thay art: Build Game rồi chạy lại bot các level của đợt đó để kiểm, thắng thì commit PNG đợt đó.
- Chữ trên UI không vẽ sẵn trong art mà dùng TMP (font Baloo2): Completed, Time's up!, Setting, Next, Replay, Notice, Loading...
