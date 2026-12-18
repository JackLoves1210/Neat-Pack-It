# Level Inspector (Neat Pack): hướng dẫn dựng và sửa level

Menu: **MakeItFit > Level Inspector**. Cửa sổ có 2 chế độ:

- **Chế độ sửa: tắt** (mặc định): chỉ xem số liệu, lưới, món, công thức, lời giải.
- **Chế độ sửa: BẬT**: sửa được hết. Mọi thay đổi nằm trong **bản nháp** cho tới khi bấm **Lưu**.

## 0. Cài đặt

1. Chép cả thư mục `Assets/_Game/Scripts/Editor/LevelInspector/` vào project (ghi đè bản cũ), chờ Unity compile.
2. Nếu Console có lỗi đỏ ở các file `LevelInspector*`, chụp màn hình Console gửi lại để sửa.
3. Muốn dùng nút **Chạy kiểm thắng** cần có `dotnet` trong PATH (cùng thứ `Sim/` đang dùng).

## 1. Làm quen (2 phút)

1. Chọn level ở danh sách bên trái (đổi giữa "Số trong game" và "Số file" ở trên cùng).
2. Bấm **Chế độ sửa: tắt** ở header để bật. Hiện thêm hàng nút: **Lưu**, **Huỷ thay đổi**, **Undo**, **Redo**, chấm trạng thái **Chưa lưu / Đã lưu**, và hàng **Tên / Độ khó / Thời gian riêng**.
3. Sửa ở 4 tab: **Lưới**, **Món**, **Công thức**, **Lời giải**.
4. Xong thì **Lưu** (hoặc Ctrl+S). Tool tự backup file cũ vào `Library/LevelInspectorBackup/` (giữ 30 bản gần nhất mỗi level).
5. Phím tắt: Ctrl+S lưu, Ctrl+Z undo, Ctrl+Y (hoặc Ctrl+Shift+Z) redo. Khi đang gõ trong ô nhập thì Ctrl+Z là của ô nhập.
6. Chuyển level hoặc đóng cửa sổ khi chưa lưu: tool hỏi Lưu / Huỷ / Bỏ thay đổi. Compile giữa chừng cũng không mất bản nháp.

Mẹo: ô số/chữ ghi khi **Enter hoặc bấm ra ngoài**, không phải mỗi lần gõ phím.

## 2. Các việc hay làm, từng bước

### A. Thay ảnh một món

1. Tab **Món**, tìm món, bấm **Thay ảnh...** rồi chọn file PNG. Hoặc kéo file PNG (từ Explorer hay Project) thả vào khung ảnh của món.
2. Ảnh phải là **PNG nền trong suốt**, cùng kích thước pixel ảnh cũ. Khác kích thước hoặc lệch tỉ lệ ô thì tool hỏi lại trước khi thay.
3. Món có ảnh ở nhiều thư mục (VD vừa `5_` vừa `7_`) thì tool hỏi thay **Tất cả** hay chỉ một bản.
4. Tool tự backup bản gốc vào `_art_backup/Ingame_<ngày>/` (chỉ một lần, cùng quy ước `Tools/art/install.py`) và giữ nguyên `.meta`.
5. Việc này ghi file PNG ngay, **không** qua nút Lưu và **không** Undo được. Muốn quay lại thì chép từ `_art_backup`.

### B. Thêm món mới (VD "mũ" ghép với máy ảnh ra "mũ máy ảnh")

1. Tab **Món**, bấm **+ Món mới**.
2. Nhập **tên** (chữ không dấu, số, `_`, `-`), chọn **Rộng x Cao**. id tự thành `ten_WxH` (VD `mu_1x1`).
3. Chọn **Thư mục ảnh**: *Món ban đầu (5_)* nếu món có sẵn trong khay, *trung gian (6_)* hoặc *hoàn thành (7_)* nếu là món ghép ra. Bấm **Chọn ảnh PNG...** (có thể bỏ qua, thêm sau). Ảnh phải nằm sẵn trong thư mục `5_`/`6_`/`7_` của level; tool dùng thẳng file đó (không chép), **id = tên file**, thư mục và cỡ (từ đuôi `_WxH`) tự điền.
4. Với món ban đầu, để tick **Thêm 1 bản vào khay** thì tool tự đặt vào chỗ trống đầu tiên của khay. Khay đầy thì báo, tăng cỡ khay ở tab Lưới.
5. **Tạo món**. Làm tiếp cho món kết quả `mumayanh_1x1` (thư mục 7_, không cần vào khay).
6. Qua tab **Công thức** thêm công thức (mục C).
7. **Lưu**, rồi làm mục H (kiểm thắng) và mục J (Build).

### C. Thêm / sửa công thức

1. Tab **Công thức** (đã bật chế độ sửa), bấm **+ Công thức**.
2. Mỗi công thức là một hàng: `[món kéo] → [món đứng yên] = [món ra]`.
   - Chọn món ở từng ô bằng dropdown (có hình xem trước).
   - Bấm nút giữa `→` / `↔` để đổi **một chiều** (chỉ kéo trái lên phải) hay **hai chiều**.
   - **+ món ra** để ghép ra nhiều món, **Bỏ món này** để bớt.
   - **Lên / Xuống / Nhân đôi / Xoá** theo từng công thức.
3. Thứ tự công thức quan trọng khi nhiều công thức cùng cặp nguyên liệu (công cụ dùng N lần). Đừng đổi thứ tự nếu không có chủ đích.
4. **Copy công thức (text)** chép toàn bộ công thức dạng chữ (`A → B = C`) để dán vào `Design/merge_book.md` mục `## L<số>`.

### D. Sửa lưới, khay, và xếp món

Tab **Lưới** (chế độ "Lúc vào màn"):

1. **Đổi cỡ**: ô **Rộng / Cao** trên mỗi thẻ lưới (khay cũng vậy). Thu nhỏ làm món rơi ra ngoài thì tool hỏi trước khi xoá chúng.
2. **Tắt ô** (tạo hình không chữ nhật): bấm **Bật / tắt ô**, rồi bấm ô. Ô đang có món thì không tắt được.
3. **Đặt món**: bấm **Đặt / dời món**, chọn một món ở bảng bên dưới (viền mint), rồi bấm ô trên lưới hoặc khay. Ô bạn bấm là **góc dưới-trái** của món. Đặt được nhiều bản liên tiếp. Bấm lại món đó để bỏ chọn.
4. **Dời / xoá**: bấm món đã đặt để chọn (viền vàng). Bấm ô trống để dời tới đó, hoặc dùng ô x, y. Panel "Đang chọn" có **Số lần dùng**, **Khoá**, **Xoá món này**.
5. **+ Thêm lưới** thêm lưới 3x3 (đặt trước khay). **Xoá lưới** có trên thẻ lưới (khay không xoá được). Ô **tag** là khe có tag.
6. Món chồng nhau, ra ngoài lưới hoặc đè ô tắt sẽ hiện lỗi đỏ ở khung "lỗi / cảnh báo".

Sau khi **đổi lưới hoặc khay** phải dựng lại scene level (mục J).

### D2. Xếp các lưới lên khung / màn chơi (Bố cục)

Tab **Lưới** > nút **Bố cục (xếp lưới lên khung)**. Không cần bật Chế độ sửa. Tool vẽ nền + khung của level theo toạ độ world như trong game (màn 10.8 x 19.2, gốc giữa màn, y hướng lên), kèm các lưới (nét xanh mint) và khay (nét cam).

1. **Dời lưới**: kéo lưới bằng chuột, hoặc gõ **x, y** ở bảng "Vị trí tâm" bên phải. Số là tâm lưới theo world.
2. **Dời khung**: kéo ảnh khung. Mặc định các lưới đi theo khung (bỏ tick **Kéo khung thì lưới đi theo** nếu chỉ muốn dời khung).
3. **Khay**: chỉ kéo ngang được (x). Chiều dọc game tự kéo khay lên sát dưới khung lúc chơi (`PuzzleBoardView.TightenTray`), nên y trong tool chỉ là xem trước.
4. **Cỡ ô (world)**: đổi thì khung co giãn theo, vị trí các lưới giữ nguyên.
5. Nút **Xếp ngang / Xếp dọc**: xếp các lưới cạnh nhau (cách 0.4) căn giữa theo khung. **Đưa về giữa khung**: dời cả cụm lưới sao cho tâm cụm trùng tâm khung. **Bám lưới 0.05** làm tròn khi kéo.
6. **Lưu bố cục** ghi `Assets/_Game/LevelLayouts/<stageId>.json`, dựng lại level, rồi hỏi có dựng lại scene `Level_###` không (vị trí lưới được bake trong scene, chỉnh tay trong scene đó sẽ mất). Chọn "Để sau" thì dùng nút **Rebuild scene level này** ở khung nhắc việc.
7. Bố cục đã lưu **đè lên** `LayoutOverrides` trong code (và đè ước lượng của level mới) mỗi lần Build. **Xoá bố cục đã lưu** để quay về bố cục cũ. Bố cục có nút Lưu riêng, không nằm trong Undo của level; rời level khi bố cục còn dở thì tool hỏi.
8. Ảnh phần trước của khung (`*_top`) và lớp phủ hiện mờ đè lên lưới, chỉ để nhìn. Level chưa Build thì chưa có ảnh xem trước (vẫn xếp và lưu được).

### E. Sửa hình dạng, kích thước, thuộc tính món

Tab **Món**, mở **Sửa món** trên thẻ:

- **Rộng / Cao**: ô nằm ngoài khung mới bị cắt. Nếu đuôi id không còn khớp (`_2x2` mà món 2x3) thì hiện nút **Đổi đuôi id thành ...**.
- **Hình dạng**: bấm từng ô để bỏ / thêm ô chiếm (món chữ L...). Luôn giữ ít nhất 1 ô.
- **Số lần dùng** (công cụ dùng N lần), **tag**, **Rác**, **Khoá**.

### F. Đổi id hoặc xoá món

- **Đổi id** (ô `id` trong Sửa món): tool cập nhật mọi chỗ (món đặt sẵn, công thức, lời giải) **và đổi tên file ảnh** (giữ GUID). Đổi tên ảnh không Undo được.
- **Xoá món**: tool liệt kê chỗ đang dùng; đồng ý thì xoá luôn các chỗ đó (món đặt sẵn, công thức, bước lời giải liên quan). File ảnh giữ nguyên.

### G. Chỉnh scale / offset ảnh trong game

Trong **Sửa món** có Scale X, Scale Y (0 = bằng X), Offset X / Y (theo cỡ một ô). Giá trị ghi **thẳng vào asset** `LevelItems/level_###.asset` (cùng chỗ với Item Art Editor), không qua nút Lưu. Tab Lưới vẽ ảnh theo số này để xem trước. Món chưa có trong asset thì chạy **Build Game** trước.

### H. Lời giải và kiểm thắng

Tab **Lời giải**:

1. **Chạy kiểm thắng**: chạy `Sim` (bot) trên file JSON. Chưa lưu thì tool hỏi lưu trước. Lần đầu có thể mất cả phút vì phải build Sim.
2. Bot thắng: hiện toàn bộ lời giải. Bấm **Ghi lời giải của bot vào level** để ghi `Tools/solutions/sol_###.txt` và cập nhật `solution` trong JSON (chạy `Sim --bake`).
3. Muốn sửa tay: dùng **Thêm bước** (Ghép / Đặt / Bỏ rác), **Lên / Xuống / Xoá** từng bước, hoặc **Sửa dạng chữ** (`combine:A>B`, `place:A@lưới:x,y`, `discard:A`). Rồi Lưu và chạy kiểm thắng lại.
4. Khay lớn mà Sim chạy quá lâu: dùng `Tools/simfast` ngoài tool.

### I. Tên, độ khó, thời gian riêng

Ở hàng dưới thanh Lưu: **Tên** và **Độ khó** ghi thẳng vào `Design/chapters.json` (chỉ vá đúng dòng của level đó), **Thời gian riêng** ghi vào asset LevelItems (0 = dùng thời gian chung). Cả ba không qua nút Lưu. Level không nằm trong `chapters.json` thì hai ô đầu bị khoá.

### J. Sau khi Lưu: việc còn phải làm

Sau Lưu có khung nhắc việc. Tuỳ bạn đã sửa gì:

| Đã sửa | Làm gì |
|---|---|
| Bố cục (vị trí lưới trên khung) | Lưu bố cục đã dựng LevelArt; scene cần dựng lại (hộp thoại hỏi sau khi lưu, hoặc nút "Rebuild scene level này"). |
| Lưới, khay (kích thước, ô tắt, thêm/xoá lưới) | Mở scene level rồi **MakeItFit > Rebuild This Level Scene** (nút "Rebuild scene level này" làm cả hai bước). Build Game **không** ghi đè scene đã có. |
| Thêm / đổi / xoá món, ảnh mới | **MakeItFit > Build Game** để nối sprite và thêm món vào asset LevelItems. Log `thiếu sprite block '...'` = tên PNG chưa khớp id. |
| Công thức, lời giải, vị trí món | Chạy kiểm thắng (mục H), Play thử. |
| Mọi thay đổi | Cập nhật `Design/merge_book.md` cho khớp (nút Copy công thức); chạy `python scan_levels.py` nếu muốn làm mới `Assets/levels_info.md`. |
| Tên, độ khó | **MakeItFit > Sync Chapters** nếu cần đồng bộ vào GameConfig. |

**Đừng chạy `Tools/mbparse.py` lên level đã sửa bằng tool**: nó sinh lại JSON từ merge_book và ghi đè.

### K. Xoá hết, và nhớ settings

- Chế độ sửa: tab **Món** có **Xoá hết món** (xoá theo món đặt sẵn, công thức, lời giải; giữ lưới và file ảnh). Tab **Công thức** có **Xoá hết công thức** (xoá theo lời giải; giữ món). Cả hai Undo được, chỉ ghi file khi bấm Lưu.
- Tool nhớ qua EditorPrefs (riêng từng project): level đang chọn, tab, bộ lọc món, kiểu số, chế độ sửa, chế độ lưới, thư mục chọn ảnh.

### L. Tự giải

Tab **Lời giải** > **Tự giải**: tự ghép theo công thức rồi xếp bảng, dừng ở cách thắng đầu tiên. Chạy trên bản đang sửa (không cần Lưu). Ô **Giới hạn (giây)** mặc định 10. Kết quả: thắng được / **nguy cơ stuck** (hết giờ) / không thắng được. Muốn ghi vào level: bật chế độ sửa, **Dùng làm lời giải của level**, rồi Lưu. Tool chỉ kiểm level có cách thắng, không kiểm người chơi đi sai thì có bị kẹt không.

### M. Tạo level mới từ plan

1. Chọn một level **dự kiến** (dòng có dấu `+` ở danh sách bên trái), bấm **Tạo level mới**.
2. Form điền sẵn từ plan: số file, stageId, tên, độ khó, **lưới** (đọc từ ô "Khung chứa", VD `4x2`; không đọc được thì mặc định `3x3`), khay (mặc định 4x4). Sửa tuỳ ý. Lưới nhập dạng `4x2; 3x3` nếu có nhiều lưới.
3. **Tạo level** làm lần lượt: ghi `level_###.json` (lưới + khay, chưa có món) → tạo thư mục art `L###_<stageId>` (cùng thư mục chủ đề với các level khác trong chương) với `1_nen`, `2_khung_chua`, `5_`, `6_`, `7_` và **ảnh nền + khung tạm** (tick được tắt) → chèn dòng vào `Design/chapters.json` đúng chỗ theo độ khó → tạo asset `LevelItems/level_###.asset` nếu chưa có → `GameBuilder.BuildLevel` (nối LevelArt, **thêm level vào GameConfig, tạo scene `Level_###`, thêm scene vào Build Settings, Sync Chapters**; không cần Build Game cả dự án) → `MakeItFit > Sync Chapters`.
4. Xong tool chọn luôn level mới, bật Chế độ sửa, hiện khung nhắc việc. Làm tiếp ở mục B (thêm món), C (công thức), H (lời giải).
5. Thư mục art đã có sẵn (VD hoạ sĩ giao trước) thì dùng lại, **không đè** ảnh đang có. Level dự kiến tạo xong thì tự biến mất khỏi danh sách dự kiến (vì đã có file).
6. Ảnh khung/nền tạm chỉ để có chỗ dựng scene: cỡ ô 128px, tên `khung.png`, `khung_o.png`, `nen.png`. Thay bằng ảnh thật cùng tên (hoặc đặt ảnh mới vào cùng thư mục).
7. Lỗi giữa chừng thì phần đã tạo vẫn còn trên đĩa (xem Console). Muốn làm lại: xoá `level_###.json`, thư mục art, dòng trong chapters.json rồi tạo lại.

## 3. Khung "lỗi / cảnh báo"

Tool kiểm liên tục. Lỗi (đỏ) nên sửa trước khi lưu, bấm **Tới tab** để nhảy đến chỗ sai. Lưu khi còn lỗi thì tool hỏi lại.

- Lỗi: thiếu khay; lưới/món trùng id; món đặt sẵn ra ngoài lưới, đè ô tắt, chồng nhau; món/lưới chưa khai báo (trong blocks, công thức, lời giải); ô sai định dạng.
- Cảnh báo: id không khớp kích thước; công thức trùng hoặc không đủ 2 nguyên liệu; món khai báo mà không dùng; lời giải trống hoặc sai định dạng; thiếu ảnh.

## 4. Khôi phục khi lỡ tay

- **Chưa lưu**: Undo / Huỷ thay đổi.
- **Đã lưu**: chép lại từ `Library/LevelInspectorBackup/level_###_<giờ>.json` (hoặc `git restore`).
- **Ảnh đã thay**: bản gốc ở `_art_backup/Ingame_<ngày>/...` (hoặc `git restore`).

## 5. Tool làm và không làm

- Ghi JSON **đúng khuôn file gốc** (repo có hai kiểu: mở rộng 164 file, gọn 7 file; tool giữ nguyên kiểu từng file), nên git diff chỉ hiện phần thật sự đổi.
- Không tạo level mới **từ trống**. Level đã có trong plan (`Design/planned_levels.json`) thì tạo được bằng nút **Tạo level mới** (mục M). Level không có trong plan: dùng `Tools/mklevel.py` / `HANDOFF.md` mục 3.
- Không sửa `Assets/_Core`. Không tự Build Game cả dự án; Lưu / Tạo level mới thì tự dựng riêng level đó (`GameBuilder.BuildLevel`), còn dựng lại scene khi đổi lưới hoặc bố cục thì có hỏi.
- Đang sửa dở trong tool mà file JSON bị sửa ở ngoài (git pull, editor khác): tool báo vàng, Lưu sẽ ghi đè (có backup).

## 6. Ghi chú kỹ thuật (cho người sửa tool)

| File | Vai trò |
|---|---|
| `LevelWriter.cs` | Ghi `LevelModel` ra JSON đúng khuôn (C# thuần) |
| `LevelOps.cs` | Mọi thao tác sửa model: món, lưới, khối, công thức, lời giải (C# thuần) |
| `LevelValidator.cs` | Kiểm lỗi data (C# thuần) |
| `LevelDraft.cs` | Bản nháp: Undo/Redo, Lưu có backup |
| `ArtOps.cs`, `ChaptersEditor.cs`, `SimRunner.cs` | Thao tác ảnh/asset, vá `chapters.json`, chạy Sim |
| `LevelLayoutStore.cs` | Đọc/ghi bố cục world `Assets/_Game/LevelLayouts/<stageId>.json` (GameBuilder.LayoutLevel đọc để đè LayoutOverrides) |
| `LevelInspectorWindow.Layout.cs` | Tab Lưới > Bố cục: vẽ nền/khung/lưới theo world, kéo thả, bảng số, xếp tự động, lưu |
| `LevelInspectorData.cs` | Danh mục level, đọc thông tin hiển thị |
| `LevelCreator.cs` | Tạo level mới từ plan: JSON, thư mục art + ảnh tạm, chapters.json, asset, BuildLevel |
| `LevelInspectorWindow*.cs` + `.uss` | Giao diện (partial: Grids, Items, Rules, Solution, NewLevel) |

Đã kiểm ngoài Unity: writer ghi lại **171/171** level giống từng byte; thao tác sửa/undo/chồng món/ô món; file tool ghi ra được `Sim` đọc và giải được; mã compile với C# 9. Phần giao diện UI Toolkit chưa chạy thử trong Unity, nếu gặp lỗi hãy gửi nội dung Console.
