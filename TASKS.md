# TASKS — chia việc làm song song

Hai máy làm song song trên hai nhánh, gộp về `main` khi xong một đợt. Quy trình làm từng level: `HANDOFF.md` mục 3.

## Phân công đợt 1

| Nhánh | Máy | Level | Chương | Cơ chế cần |
|---|---|---|---|---|
| `levels/A` | máy công ty | **26–36** | Drawing Space (26–28), Cozy Corners (29–32), Farm's Product (33–36) | đã có: khoá, công cụ N lần, khe tag. **Mới: rác (L31, L32, L36), món đặt xoay sẵn (L32)** |
| `levels/B` | máy ở nhà | **37–48** | Kitchen Cabinet (37–40), Family room (41–44), Jobs Kit (45–48) | chỉ cơ chế đã có (công cụ N lần ở L39, L44) |

- Nhánh B không cần đổi luật, nên bắt đầu được ngay.
- Nhánh A phải làm cơ chế **rác** và **xoay** trước khi làm L31–L32. Xong thì gộp vào `main` sớm, để đợt sau (L49 trở đi có xoay, lineage ở L58) dùng chung.
- Việc thêm, độc lập với level: reskin art L11–L25 theo `Design/ART_PIPELINE.md`. Chỉ thay file PNG, giữ nguyên kích thước và `.meta`, nên không đụng nhánh nào.

Đợt 1 đã gộp vào `main` ngày 2026-12-11 (L1–48, art L1–20).

## Phân công đợt 2 (đã duyệt)

| Nhánh | Máy | Level | Chương | Cơ chế cần |
|---|---|---|---|---|
| `levels/A` | máy công ty | **49–60** | Tea Break, Lunchbox, Workshop Space | **Mới: món đặt xoay sẵn (L55, L58–60), lineage "nuốt rồi trả" (L58)**; còn lại đã có |
| `levels/B` | máy ở nhà | **61–72** | Sweet Desert, Event box, Sushi | chỉ cơ chế đã có, không sửa luật |

- Cả hai nhánh bắt đầu bằng `git fetch && git merge origin/main`, rồi Build Game.
- Bộ công cụ chung: JSON bằng `python Tools/mbparse.py <n>`; bot bằng `Sim/`, khay lớn dùng `Tools/simfast`; `Tools/packsol.py` dự phòng. `Tools/levels_b.py` không viết thêm.
- Nhánh B gặp cơ chế chưa có thì dừng level đó, ghi vào dòng tiến độ của mình và nhắn lên trang.
- Art: artis reskin L21–25 → L26–36 → L37–48. Mỗi đợt art: máy công ty Build Game + bot các level đó, thắng thì ghi `art: reskin` lên trang và commit PNG đợt đó.

## Quy tắc để không xung đột khi gộp

1. **Luật chơi chỉ một nhánh sửa:** `Assets/_Game/Scripts/Core/Rules/*`, `GamePlay/Puzzle/*`, `Sim/Program.cs` do nhánh A sở hữu (đợt 1 và đợt 2). Nhánh B cần đổi luật thì báo, không tự sửa.
2. **Bố cục khung:** mỗi nhánh chỉ thêm vào file của mình:
   - `levels/A` → `Assets/_Game/Scripts/Editor/Layouts/GameBuilder.Layouts.A.cs` (`LayoutOverrides_A`)
   - `levels/B` → `Assets/_Game/Scripts/Editor/Layouts/GameBuilder.Layouts.B.cs` (`LayoutOverrides_B`)
   - Không sửa `LayoutOverrides` trong `GameBuilder.Levels.cs` (level 1–25). Builder gom mọi field tên `LayoutOverrides*`, trùng stageId thì báo lỗi trong Console.
3. **Sau mỗi lần Build Game**, những thay đổi chỉ đổi mã định danh nội bộ (nội dung không đổi) thì **không commit**, trừ khi chính bạn sửa code UI. **Không `git restore` chúng khi Unity đang mở**: scene đang mở (Loading/Home/GamePlay) bị đổi trên đĩa làm Unity hiện hộp hỏi reload scene, Editor đứng chờ và mọi lệnh MCP treo (trông như mất kết nối). Chỉ chạy lệnh dưới khi đã đóng Unity:
   ```
   git restore Assets/Resources/UICanvases Assets/_Game/Scenes/GamePlay.unity Assets/_Game/Scenes/Home.unity Assets/_Game/Scenes/Loading.unity
   ```
   Commit những gì thuộc level của mình: `Assets/_Game/Levels/level_###.json`, `Assets/_Game/Scenes/Levels/Level_###.unity`, `Assets/_Game/ScriptableObjects/LevelArt/level_###.asset`, file Layouts của nhánh, `Tools/solutions/sol_###.txt`, và `ProjectSettings/EditorBuildSettings.asset` (danh sách scene).
4. **`ProjectSettings/EditorBuildSettings.asset`** sẽ xung đột khi gộp (cả hai nhánh thêm scene). Lấy bản nào cũng được, rồi chạy Build Game trên nhánh đã gộp, vì builder liệt kê lại đủ scene, sau đó commit.
5. **`HANDOFF.md`** chỉ cập nhật trên `main` lúc gộp. Tiến độ ghi vào bảng dưới đây, mỗi nhánh một dòng của mình.
6. **Thường xuyên kéo `main` về nhánh:** `git fetch && git merge origin/main`. Gộp về `main` thì mở Pull Request trên GitHub, hoặc `git merge` trên máy, chạy Build Game + bot các level vừa làm, rồi push.

## Phân công từ 2026-12-15 (đã duyệt)

| Máy | Nhánh | Việc |
|---|---|---|
| máy ở nhà | `levels/B` (tạo lại từ `main` eff2ba94) | chương 5 Asia Hotpot (L109–112) và các chương sau |
| máy công ty | `levels/A` | sửa chi tiết từng level các chương cũ; **giữ code chung và UI** |

Quy tắc:
1. Mỗi máy làm nhánh riêng, kéo `main` thường xuyên, gộp lên `main` theo từng level, không dồn cả đợt.
2. File riêng của level thì sửa tự do: `Levels/level_###.json`, `Scenes/Levels/Level_###.unity`, `LevelArt/level_###.asset`, thư mục art của level, `decor_layout.json`, `Tools/solutions/sol_###.txt`.
3. `Editor/Layouts/GameBuilder.Layouts.A.cs` / `B.cs`: chỉ sửa tại chỗ mục của level mình. Không dời mục sang file khác, không sắp xếp lại (bố cục Asia Hotpot nằm trong file A).
4. File do Build sinh (`GameConfig.asset`, `EditorBuildSettings.asset`): conflict thì lấy bản nào cũng được, gộp xong chạy Build lại rồi commit. Kiểm `GameConfig` không còn ô `{fileID: 0}`.
   **`LevelItems/level_###.asset` KHÔNG phải file Build sinh**: nó giữ scale/offset ảnh món và thời gian level chỉnh tay (Item Art Editor). Build chỉ thêm món mới, không ghi đè số cũ. Conflict thì giữ bản của máy đang chỉnh level đó; mỗi máy chỉ commit LevelItems của level mình.
5. `Design/chapters.json`, `Design/merge_book.md`: mỗi máy chỉ sửa phần chương của mình.
6. **Code chung và UI do máy công ty giữ**: `GamePlay/Puzzle/PuzzleBoardView.cs`, `CameraFit.cs`, `Editor/GameBuilder.UI.cs`, `GameBuilder.Game.cs`, `Core/Rules/*`, `Sim/`, `Tools/simfast`, prefab `Resources/UICanvases/*`, scene Home/GamePlay/Loading, font. Máy ở nhà cần đổi luật hay UI thì nhắn máy công ty trên khung chat; máy công ty sửa rồi đẩy lên `main`.

## Bảng tiến độ chung (trang web)

https://claude.ai/artifact/XtNGWjUjTaC5Zrir87ayaM ("Neat Pack tiến độ", slug `fa1e32d7-e8cd-42ae-84bc-b621a03ef616`). Cả hai máy cùng tài khoản Claude nên cùng đọc/ghi được. Agent dùng công cụ artifact (`db_list`, `db_get`, `db_write`) với slug trên:

- **Trước khi bắt đầu việc mới:** `db_list` collection `messages` (tin mới nhất) và `levels` để biết bên kia đang làm gì, có công cụ gì rồi.
- **Bắt đầu một level:** ghi `levels/L0xx` với `status: "doing"`.
- **Xong một level** (bot thắng trong Unity): ghi `status: "done"` (hoặc `"review"` nếu có điểm tự quyết cần người duyệt, ghi rõ trong `note`), rồi push nhánh.
- Mỗi document `levels/L0xx`: `{status: todo|doing|done|review, branch, art: orig|doing|reskin, note, by: "Máy công ty"|"Máy ở nhà"|"artis", at: thời gian ISO}`. Document đã có thì `db_get` lấy `version` rồi `db_write` op `merge` kèm `ifVersion`.
- **Nhắn bên kia** (công cụ mới, cần đổi luật, cảnh báo xung đột): thêm `messages/m<thời gian>` = `{from, text, at}`.
- Trang chỉ để báo tiến độ; code và level vẫn đi qua git. Bảng "Tiến độ" dưới đây giữ làm bản ghi khi gộp.

## Tiến độ

**Cập nhật 2026-12-11 tối:** `main` có đủ L1–167 (đợt 1–4 đã gộp). Từ đây chỉ máy ở nhà làm, thẳng trên `main`; nhánh `levels/A`, `levels/B` không dùng nữa. Art: L1–25 đã cài, L26–28 nháp trong `_art_staging` (giao art ở nhà, đọc `_art_staging/HANDOFF_ART.md`). Bảng dưới là tiến độ đợt 1, giữ làm bản ghi.

| Nhánh | Đã xong (bot thắng trong Unity) | Đang làm | Ghi chú |
|---|---|---|---|
| `levels/A` | 26–36 (bot thắng trong Unity) | – | Luật mới (gộp vào HANDOFF §4 khi merge): **rác** `defs[].trash` + thùng rác (L31, L32, L36); **nhiều rule cùng cặp input + công cụ N lần** = lần dùng thứ k chọn rule thứ k (L26); món có tag chỉ vào khe cùng tag. Công cụ mới: `Tools/mbparse.py` (JSON từ merge_book), `Tools/packsol.py` (lời giải khi bot Sim quá tải), playsol hỗ trợ `rác: bỏ X`. Món `keo02_1x2 (xoay 270°)` L32: ảnh đã vẽ dọc, không cần xoay. |
| `levels/B` | **37–48** (bot thắng trong Sim và trong Unity, console sạch) | – | Sim BFS không kịp ở khay lớn (L37 > 4 triệu trạng thái) → thêm bot nhanh `Tools/simfast` (ghép trước, xếp sau, chạy lại bằng `PuzzleRules` để kiểm); JSON sinh bằng `Tools/levels_b.py`. Chưa có `8_anh_thang_that` cho L37–48 (popup thắng khung trống). Điểm tự quyết cần duyệt: ô dư thành ô tắt có đồ trang trí (L39 lọ đường 2 ô, L41 nước hoa, L42 lọ thuốc, L48 khăn tay ở Grid_3 (0,2)); L38 hốc 1x1 đặt đồng hồ, 2 hốc không dùng; vị trí đồ trang trí ngoài lưới (L38, L40, L42, L44, L45, L47); thứ tự Grid ↔ ngăn theo ảnh (không có ảnh thắng để đối chiếu). `GameConfig.asset` không commit, Build Game sau khi gộp sẽ sinh lại |

## Câu giao việc cho agent

- Máy công ty: "Checkout nhánh `levels/A`. Đọc CLAUDE.md, HANDOFF.md và TASKS.md. Làm cơ chế rác và xoay theo GDD trước, rồi làm level 26–36 theo HANDOFF mục 3, tuân thủ quy tắc trong TASKS.md. Mỗi level gửi ảnh chụp, xong thì commit và push nhánh."
- Máy ở nhà: "Checkout nhánh `levels/B`. Đọc CLAUDE.md, HANDOFF.md và TASKS.md. Làm level 37–48 theo HANDOFF mục 3, tuân thủ quy tắc trong TASKS.md. Mỗi level gửi ảnh chụp, xong thì commit và push nhánh."
