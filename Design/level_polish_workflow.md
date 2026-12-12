# Quy trình chỉnh một level (làm theo mẫu Level 1, 2026-12-12)

Tài liệu này ghi lại cách đã chỉnh Level 1 (`suitcase-a`) để áp dụng cho các level sau. Mỗi level đi qua 6 bước theo thứ tự; bước nào không cần thì bỏ qua. Kế hoạch số merge của từng level nằm ở `Design/plan_chapter_01.md` (L4, L3, L2 trong đó mới là đề xuất, chưa được duyệt).

Phần lớn chỉnh sửa về cảm giác chơi ở mục 7 nằm trong code dùng chung, đã áp dụng cho mọi level. Việc phải làm lại cho từng level là các bước 1 đến 6.

## Nguyên tắc làm việc

- Người dùng duyệt từng bước bằng ảnh chụp màn hình trong Unity. Sau khi sửa chỉ chạy kiểm compile rồi báo lại; **không chạy Build Game và không chạy bot Play**, người dùng tự kiểm. Khi một thay đổi cần Build thì nói rõ.
- Chỉ commit hoặc push khi người dùng bảo.
- Không sửa `Assets/_Core`. Không `git restore` file `.unity` đang mở.
- Mọi art phải là gốc, không sao chép game khác (xem `Design/ArtStyle_NeatPack.md`).

## Bước 1: Thiết kế lại độ khó (GD)

Mục tiêu: tăng số lần ghép bắt buộc mà vẫn giữ chủ đề của level.

1. Đề xuất món thêm vào hoặc thay thế, và chốt với người dùng trước khi làm. Đếm đúng số ô của hình: hình chữ L 3 ô nằm trong khung 2x2, khuyết một góc.
2. Kiểm phép tính ghép bắt buộc: **số ô lúc đầu − số ô tiết kiệm do ghép = số ô của bảng**. Điều kiện thắng là khay trống, bảng không cần kín.
3. Ghi thiết kế vào `Design/plan_chapter_##.md` và cập nhật công thức trong `Design/merge_book.md`.

## Bước 2: Dữ liệu level (Dev)

1. Sửa `Assets/_Game/Levels/level_###.json`: `defs` (hình không chữ nhật thì khai `cells`, trục y hướng lên), `blocks`, `rules` (`isBidirectional` nếu ghép hai chiều).
2. Chạy bot trong `Sim/` để chắc level thắng được và đúng số lần ghép.
3. Cập nhật `Tools/solutions/sol_###.txt`.
4. Xoá `Assets/_Game/Scenes/Levels/Level_###.unity` (giữ `.meta`) rồi Build Game để dựng lại scene. Build giữ nguyên scene level đã có, nên phải xoá mới nhận thay đổi.

## Bước 3: Art món đồ (qua ChatGPT)

1. Viết prompt theo khối STYLE và SHEET trong `Design/ArtStyle_NeatPack.md` mục 4.2 và 4.3. Nhiều món thì vẽ thành một bảng (2x2, 4x3) trên nền trắng để tiết kiệm lượt.
2. Gửi prompt trong trình duyệt tích hợp, ở đoạn chat ChatGPT của dự án (người dùng đã đăng nhập sẵn). Dán helper `Tools/art/neatpack_helpers.js` vào trang (đổi ngưỡng `naturalWidth` xuống 600 vì ảnh dọc rộng 887 px; helper mất khi tải lại trang). Lấy ảnh bằng `__b64()`, rồi giải mã bằng `py -I Tools/art/decode_b64.py <file kết quả> <đích.png>`.
3. Cắt nền và xử lý mép. Máy này không có scipy, nên dùng một trong hai cách:
   - `py -I D:/Claude_Artis/skills/flower-art/scripts/process_asset.py <src> <dst> --size <px> --margin 0.03` cho ảnh một món. `--margin` là **tỉ lệ**, không phải pixel.
   - Script chỉ dùng Pillow trong `_art_staging/chapter01_merge/work/`: `cut_fit.py` (một món), `decor_cut.py` (tách bảng, có xoá các hốc trắng kín như lòng vòng tay).
4. Đặt khung ảnh đúng tỉ lệ ô. `BlockView` co sprite theo **bề ngang** của vùng ô, nên món 1x2 phải có khung 1:2, món 2x2 khung 1:1. Muốn món trông nhỏ hơn thì chừa viền trong suốt, đừng đổi tỉ lệ khung. Sai tỉ lệ là món sẽ to ra và đè lên món bên cạnh.
5. Thay file `.png` và giữ nguyên `.meta`. Sao lưu bản cũ vào `_art_backup/<Ingame|UI>_<ngày>/` trước khi ghi đè (`Tools/art/install.py` làm việc này khi ảnh mới cùng kích thước ảnh cũ).
6. Ghi nhật ký prompt và các bước xử lý vào `_art_staging/<bộ>/prompts.txt`.

Những thứ người dùng đã yêu cầu ở Level 1, nên giữ cho level sau: phong cách nữ tính (hồng, ren, nơ); viền của mọi món dày bằng nhau, không món nào viền đậm hơn hẳn; vẽ lại cả bộ đồ trang trí lúc thắng cho cùng phong cách.

## Bước 4: Dọn mép ảnh khung chứa

Ảnh khung chứa (vali, hộp) tách nền sẵn hay còn viền trắng mờ. Chạy:

```
py -I Tools/art/defringe.py <ảnh gốc> <ảnh đích>
```

Script bỏ lớp pixel mờ ngoài cùng, bóc các pixel mép sáng nhạt màu, rồi gọi hàm loang màu mép (alpha bleed) của skill `flower-art`. Bước loang màu là phần quan trọng nhất: pixel trong suốt quanh hình còn mang màu trắng của nền gốc, Unity lọc ảnh sẽ kéo màu đó vào mép. Kiểm kết quả bằng cách phóng to 3 lần trên nền tối, không kiểm trên nền trắng.

## Bước 5: Căn lưới ô vào khung chứa

Sửa `LayoutOverride` của stage trong `Assets/_Game/Scripts/Editor/GameBuilder.Levels.cs`:

- `cellPx`: bước ô tính bằng pixel trên ảnh khung chứa. Tăng lên để lưới to ra cho khít lòng khung.
- `grids`: tâm lưới tính bằng pixel lệch so với tâm ảnh, trục y hướng lên. Dịch xuống theo góc nhìn của ảnh (lòng vali thường thấp hơn tâm ảnh).
- `cellSize`, `containerCenter` nếu cần.

Đo lòng khung trên ảnh trước rồi tính, ghi số đo vào chú thích ngay trên khối layout. Sau đó xoá scene level (giữ `.meta`) và Build Game.

## Bước 6: Âm thanh (nhờ session Game Audio Designer)

1. Gửi brief cho session **Tùng Anh <Game Audio Designer>** (thư mục `D:\Claude_Studio_Audio`): chủ đề và chất liệu đồ trong level, danh sách tiếng cần, yêu cầu kỹ thuật (`.wav`, mono, 44,1 kHz, 16-bit, cắt sát đầu). Dặn xuất vào thư mục `exports` bên đó, không ghi vào repo game.
2. Khi nhận tin báo xong, chép `sfx_*.wav` vào `Assets/Resources/Sounds/`. Tên file phải khớp bảng `ClipFiles` trong `Assets/_Game/Scripts/Manager/SoundManager.cs`.
3. Tiếng mới thì thêm vào `SFXType` (`GameEnums.cs`), bảng `ClipFiles`, rồi gọi `SoundManager.Play(...)` ở đúng chỗ.

Bộ v1 (16 file) đã có sẵn cho mọi level. Level sau chỉ cần nhờ làm lại `sfx_pick`, `sfx_place`, `sfx_merge` nếu chất liệu đồ khác hẳn (Level 1 là vải). Hiện mỗi tiếng chỉ có một file dùng chung, nên muốn mỗi chủ đề một bộ riêng thì phải thêm cơ chế chọn clip theo level. Ba tiếng `sfx_popup`, `sfx_tick`, `sfx_level_start` đã có file nhưng chưa nối vào code.

## 7. Những gì đã chỉnh trong code dùng chung (không phải làm lại)

`PuzzleBoardView.cs`:

- Ô trống của bảng là ô xám bo góc, khe giữa các ô `slotInset = 0.03`.
- Ô xám ẩn đi khi có món đặt lên, hiện lại khi nhấc món ra.
- Bóng vị trí thả (ô xanh) bo góc, nằm dưới mọi món, và chỉ hiện khi kéo lên bảng, không hiện khi còn ở khay.
- Tắt gợi ý sáng lên khi kéo gần món ghép được (`showCombineHint = false`).
- Hiệu ứng ghép nhẹ nhàng hơn: chậm hơn, ít nảy, ít tia sáng.
- Thả lên món không ghép được thì hiện bong bóng X ở góc trên-phải món đó (`wrongMarkCells`, `wrongMarkTail`), không tính là ghép sai.
- Trên bảng, thả vào ô trống bên cạnh món ghép được chỉ là đặt xuống; phải thả đè lên ô của món kia mới ghép.

Màn thắng (`WinSequence.cs`, `WinOverlay.cs`):

- Camera lia và phóng vào khung chứa, đồ trang trí nghiêng nhẹ xen kẽ (`decorTilt`).
- Nút chụp, khung ngắm, chớp trắng là UICanvas `WinOverlay`; prefab do Build Game dựng trong `BuildWinOverlay` (`GameBuilder.UI.cs`). Chỉnh bố cục thì sửa số trong hàm đó, vì Build ghi đè prefab.

## 8. Lỗi đã gặp, tránh lặp lại

| Hiện tượng | Nguyên nhân | Cách xử lý |
|---|---|---|
| Món to, đè lên món bên cạnh | Khung ảnh sai tỉ lệ ô | Bước 3.4 |
| Sửa layout mà scene không đổi | Build giữ scene level cũ | Xoá `Level_###.unity`, giữ `.meta`, Build lại |
| Mép khung chứa còn chấm trắng | Màu trắng ẩn dưới pixel trong suốt | Bước 4 |
| Thắng mà không thấy nút chụp | Chưa có `WinOverlay.prefab` | Chạy Build Game |
| Ảnh ra gần như trống sau `process_asset.py` | Truyền `--margin` bằng pixel | Dùng tỉ lệ, ví dụ 0.03 |
| Ảnh cắt còn hốc trắng trong vòng, quai | Cắt nền chỉ loang từ mép ngoài | Dùng `decor_cut.py` hoặc xoá hốc trắng kín |

## Danh sách kiểm cho một level

- [ ] Thiết kế được duyệt; phép tính ghép bắt buộc đúng
- [ ] JSON, `merge_book.md`, file lời giải đã cập nhật; bot trong `Sim/` thắng
- [ ] Art món mới và món ghép: đúng tỉ lệ ô, viền đều, đã sao lưu bản cũ
- [ ] Đồ trang trí lúc thắng cùng phong cách
- [ ] Khung chứa sạch mép trên nền tối
- [ ] Lưới ô khít lòng khung; đã xoá scene và báo người dùng Build
- [ ] Âm thanh hợp chất liệu của level
- [ ] Kiểm compile sạch; báo người dùng tự kiểm trong Unity
