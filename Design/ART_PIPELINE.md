# Neat Pack: quy trình reskin art (ChatGPT → Unity)

Tài liệu cho người làm tiếp phần reskin art sang style **Neat Pack**. Style, luật nội dung và khối prompt gốc nằm ở `Design/ArtStyle_NeatPack.md`; file này ghi lại quy trình đã thật sự dùng cho UI và level 1–10 trong repo này, cùng các script ở `Tools/art/`.

## 0. Trạng thái

| Phần | Trạng thái |
|---|---|
| UI (`Assets/_Game/Art/UI`, 53 sprite) | Xong. Chữ trên UI chuyển sang TMP. |
| Level 1–10 (`Assets/_Game/Art/Ingame/01_Suitcase`, `02_Sweet_Gifts`, `03_Grill`) | Xong: món đồ, trang trí, khung chứa + `_top`/overlay, thảm lót, nền, ảnh thắng. Đã Build Game, bot chơi lại L1–L10 đều thắng. |
| `4_trang_tri_khi_thang` (mọi level) | Chưa đụng (builder không dùng). |
| Level 11 trở đi | Chưa làm. L11 (grill-c) dùng `vinuong1_dim`, chưa reskin dù cùng khung với L9. |
| L24 (travel-d), L25 (drawingspace-a) | Không có thư mục `8_anh_thang_that` → popup thắng hiện khung ảnh trống; cần vẽ thêm khi tới đợt đó. |

- Bản gốc trước reskin: `_art_backup/UI_2026-12-10/`, `_art_backup/Ingame_2026-12-10/` (cùng cấu trúc thư mục với `Assets/_Game/Art/<UI|Ingame>/`).
- Ảnh nguồn ChatGPT, ảnh cắt, file map, ảnh so sánh: `_art_staging/ui_neatpack/`, `_art_staging/level_neatpack/` (`gpt_src/`, `cut/`, `out/`, `map_L*.txt`, `_compare_*.png`, `_ingame_preview*.png`).

## 1. Chuẩn bị

- **ChatGPT web**, tài khoản Plus (Free chỉ ~9 ảnh liên tiếp). **Người dùng tự đăng nhập**; người/agent làm art không nhập mật khẩu hay mã xác minh.
- Làm **cả một đợt trong một cuộc trò chuyện** (đợt L1–L10 dùng một chat "Create Neat Pack Sprite Sheet"), để ChatGPT giữ được style giữa các ảnh. Mỗi tin nhắn xin **đúng một ảnh**.
- Python 3.12 + Pillow, numpy, scipy. Chạy script bằng `py -I Tools/art/<script>.py ...` từ gốc repo (`-I` để không nạp module lạ trong thư mục ảnh tải về).
- Script đọc/ghi art theo biến môi trường `ART_SUB` (`Ingame` mặc định, hoặc `UI`); thư mục sao lưu theo `ART_BACKUP_TAG` (mặc định `2026-12-10`, tức `_art_backup/<ART_SUB>_2026-12-10/`). Muốn đợt mới có thư mục sao lưu riêng thì đặt tag khác.

### Luật style và nội dung (người dùng đã chốt)
- Cozy hand-inked sticker art: viền nâu cacao, tô phẳng 2–3 tông, pastel ấm, nhìn thẳng/từ trên xuống, vật thẳng trục. Chi tiết và bảng màu: `ArtStyle_NeatPack.md` §1.
- **Không chữ, số, logo** trong art (game vẽ chữ bằng TMP). **Không mặt, không mắt, không người.** **Không tim** (đổi tim thành sao). Con capybara cũ thành đồng hồ cát không mặt; đồ chơi thú (thỏ bông) vẽ từ phía sau.
- Ảnh trong khung ảnh: chỉ phong cảnh/đồ vật (đồi, bánh, thuyền, hoa tulip), không người.

## 2. Viết prompt

Cấu trúc theo `ArtStyle_NeatPack.md` §3.3: `STYLE` + `SHEET` + `ITEM`. Prompt đầu tiên của chat dán đủ khối STYLE (§4.2); các prompt sau mở bằng câu nhắc lại luật thay cho khối dài, và vẫn ghi lại đủ luật nền/khung/cấm. Dán thành **một đoạn liền** (Enter = gửi).

### 2.1 Tờ nhiều món (sheet) — cách tiết kiệm lượt
Thay vì 1 món/ảnh, xin **một ảnh ngang 1536x1024 chứa 8–12 món** xếp lưới 4 cột x 2–3 hàng, nền trắng, khe rộng. Mỗi món ghi rõ tỉ lệ rộng:cao theo số ô (`name_WxH` → W:H) và hướng đứng. Ví dụ thật (level 6):

```
Great. Create ONE NEW image (only one), landscape 1536x1024, exactly the same item art style, outline, palette and SHEET rules as the earlier sprite sheets (pure white background, separate items, wide gaps, no labels, no shadows, flat top-down view, no text, no letters, no faces, no eyes, no hearts). 12 beauty items in a 4 columns x 3 rows layout, each filling about 75% of its cell, perfectly upright. Respect each item's width:height. ROW 1: (1) a fluffy lavender spa headband with two rounded bunny ears and a small pom-pom, 2:1; (2) a dusty-blue deodorant spray can with a lavender cap and a small pink flower on a blank label, 1:2.5; ... ROW 3: ... (12) a cream nightgown ... laid out WIDE and flat with sleeves stretched out to the sides, a small blank tag at the collar, width:height 3:2.
```

Mẹo khi xếp tờ:
- Ghi số thứ tự (1)…(12) theo đúng thứ tự đọc (trái→phải, trên→dưới); `split_sheet.py` đánh số `e00…` cũng theo thứ tự đọc, nên map dễ khớp.
- Các **biến thể của cùng một món** (bảng phấn thiếu ô / đủ ô, khay mi thiếu / đủ, khung ảnh 2 / 3 / 4 ảnh) để chung một hàng và tả "four versions of the SAME ...", để chúng giống hệt nhau trừ chỗ khác.
- Món **3:2 trở lên** phải nói rõ "WIDE", nếu không ChatGPT hay vẽ gần vuông (váy ngủ L5 phải vẽ lại vì vậy).
- Que xiên dài mảnh (1:13) vẽ một que đứng, bản nằm ngang (`xiengo01_2x1`) thì xoay ảnh bằng script.
- Món có ruột rỗng (vòng dây, vòng scrunchie, cuộn dây sấy) cần `pockets=1` khi cắt (xem §3).

### 2.2 Khung chứa (hộp, vali, vỉ nướng)
Một ảnh / khung, nền trắng, **mở và rỗng, nhìn thẳng từ trên**, nói rõ: hình bao + tỉ lệ tổng, độ dày từng vách (trái/phải/trên/dưới tính theo % ảnh), lòng hộp **phẳng một màu** (để flood-fill tách được lòng), số ngăn và tỉ lệ từng ngăn. Ví dụ thật (vali L4):

```
Great. Create ONE NEW image (only one), SQUARE 1024x1024, same art style, outline and palette as the items above, plain flat pure white #ffffff background, no shadow, no text, no faces, no hearts. An open EMPTY butter-yellow (#f6d77a) hard-shell kids suitcase seen from directly above, flat top-down view, no perspective, perfectly centred and axis-aligned, filling about 88% of the image height. Its silhouette is an L-SHAPE: a near-square (width:height 11:12) with the TOP-LEFT QUARTER missing (that quarter is white background). The walls are thin butter-yellow rounded rims about 7% of the width ... Interior: one EMPTY warm cream-beige (#f0dcc0) L-shaped fabric lining, nothing inside, no dividers, no straps. The bottom (front) wall is thicker, about 16% of the total height ... two small cocoa rubber wheels ...
```

Hộp nhiều ngăn (hộp bướm L7): tả từng cột theo % bề rộng khay và tỉ lệ cao các ngăn ("LEFT column (38% of the tray width): a square compartment on top and a taller compartment below (heights 2:3)"). Không cần khớp tuyệt đối, vì sẽ kéo giãn từng đoạn ở §4.2.

### 2.3 Nền và ảnh thắng
- **Nền**: `PORTRAIT 1024x1536, filling the whole frame edge to edge (no white background)`, nhìn từ trên, tương phản thấp, **phần giữa (khoảng 80% bề rộng, 18–85% chiều cao) để trống** vì khung chứa nằm đè lên; đạo cụ nhỏ chỉ ở mép. Có thể dùng chung một nền cho cả theme rồi lật/đối xứng mỗi level (L5–L8 dùng chung một nền bàn gói quà, L9–L10 chung một sân sau).
- **Ảnh thắng** (757x730): `SQUARE 1024x1024, filling the whole frame`, cảnh "đã xếp xong" nhìn từ trên: đúng khung chứa của level đó, nhồi các món hoàn thành, trên nền của level. Liệt kê món, ghi lại luật không chữ/mặt/tim. **Luôn soi kỹ**: ChatGPT hay tự thêm mặt (gói mặt nạ L7 có lỗ mắt/miệng, phải xoá bằng script).

## 3. Lấy ảnh về và cắt

### 3.1 Lấy file
Ảnh tải từ ChatGPT là file bên ngoài: để vào `_art_staging/<đợt>/gpt_src/`, mở xem trước khi dùng.
- **Người làm tay**: bấm Download trên ảnh trong ChatGPT, lưu vào `gpt_src/` với tên rõ (`L6_items.png`, `L4_box.png`, `L4_bg.png`, `L4_win.png`).
- **Agent Claude dùng trình duyệt tích hợp** (cách đã dùng cho L1–L10): người dùng đăng nhập ChatGPT trong pane, agent dán `Tools/art/neatpack_helpers.js` vào trang qua công cụ chạy JS, rồi `await __wait(<key ảnh trước>)` → `await __b64()`; kết quả base64 (~2 MB) được lưu thành file, `py -I Tools/art/decode_b64.py <file> gpt_src/L6_items.png`. Helper mất khi trang tải lại; mỗi lần đợi giữ ≤ ~40 s để không quá thời gian chờ của công cụ. Nếu agent tải bằng nút Download của trình duyệt thì phải hỏi người dùng trước (tải file là hành động cần đồng ý).

### 3.2 Tách nền, tách món
```
py -I Tools/art/split_sheet.py gpt_src/L6_items.png cut/L6 8 1
```
- Tham số 3 `merge_px`: các mảnh cách nhau ≤ khoảng này gộp thành một món. Món nhiều mảnh rời (đôi tất, dây buộc) cần lớn hơn (14–30); món đặt sát nhau bị dính (nến + khăn ở L6) thì giảm (5–8). Ảnh có hai cụm rất khác nhau (L10: 3 món bên trái + vòng rau to bên phải) thì cắt ảnh làm hai rồi tách riêng.
- Tham số 4 `pockets` (0/1): 1 = các vùng trắng tinh bị bao kín bên trong (lỗ vòng scrunchie, vòng dây máy sấy) cũng thành trong suốt. Khung chứa và ảnh có lòng kem nhạt thì để 0.
- Xem `cut/L6/_elements.png` (khung đỏ + số) trước khi map. Script in kích thước và tỉ lệ từng món.

## 4. Fit vào canvas gốc và cài

**Luật vàng: ảnh mới phải đúng kích thước canvas của file gốc và giữ nguyên file `.meta`** (GUID, PPU, pivot). Như vậy `LayoutOverride` trong `GameBuilder.Levels.cs`, prefab và ScriptableObject không phải sửa. `install.py` từ chối nếu khác kích thước.

### 4.1 Món đồ, trang trí, UI: file map
Tạo map cho một level:
```
py -I Tools/art/mkmap.py 02_Sweet_Gifts/L006_sweetgifts-d map_L6.txt e00=2quedanlen_1x2.png e01=bitmat_2x1.png ... e09=xiengo_1x2.png:stretch
```
`mkmap.py` thêm một dòng cho **mỗi** thư mục con (`3_trang_tri`, `5_mon_ban_dau`, `6_mon_trung_gian`, `7_mon_hoan_thanh`) đang có file cùng tên; một món thường nằm ở cả `5_` và `7_`. Có thể viết map bằng tay (map UI đều viết tay).

Định dạng một dòng map:
```
<eNN> <đường dẫn tương đối dưới Assets/_Game/Art/$ART_SUB> <mode> [margin_px=2]
e00   02_Sweet_Gifts/L006_sweetgifts-d/5_mon_ban_dau/2quedanlen_1x2.png  fit
e07   02_Sweet_Gifts/L005_sweetgifts-a/3_trang_tri/thiepquatang_2x1.png  slice
e11   02_Sweet_Gifts/L005_sweetgifts-a/5_mon_ban_dau/vayngudacattag_3x2.png stretch
```
- Cột 1: tên file trong thư mục cắt (`e00` → `cut/L6/e00.png`; được dùng tên khác, ví dụ `ring`, `p_perfume`).
- Cột 2: file đích; canvas W x H lấy từ file gốc đang có.
- Cột 3 `mode` (`fit_el.py`):
  - `fit`: giữ tỉ lệ, đặt giữa canvas (mặc định cho món đồ).
  - `slice`: cắt bỏ một dải ở giữa (giữ nguyên hai đầu, góc bo) cho tới khi đúng tỉ lệ rồi phóng đầy canvas. Dùng cho nút, thanh, thẻ, panel UI và thẻ quà. Kiểm tra dải bị cắt không đi qua chi tiết (thẻ quà L5 từng bị cắt mất đuôi nơ, phải cắt dải thấp hơn bằng tay).
  - `stretch`: kéo thẳng về W x H. Dùng khi tỉ lệ đã gần đúng hoặc vật mảnh (que xiên) hay khi `slice` cắt vào khoá kéo, hoạ tiết.
- Cột 4 (tuỳ chọn): lề trong suốt mỗi cạnh, mặc định 2 px.

Chạy và duyệt:
```
py -I Tools/art/apply_map.py cut/L6 map_L6.txt out          # ghi out/<rel> + out/_compare_map_L6.png (trái: gốc, phải: mới)
py -I Tools/art/install_map.py map_L6.txt out               # sao lưu bản gốc một lần rồi ghi đè .png
```
(Với UI: `ART_SUB=UI`.) Muốn cài lẻ một file: `py -I Tools/art/install.py out/<rel> <rel>`.

### 4.2 Khung chứa, phần trước `_top`, overlay
Khung chứa phải để **lưới ô của `LayoutOverride` nằm trong lòng hộp mới**. Số liệu cần đọc trong `GameBuilder.Levels.cs` cho level đó: `cellPx`, `grids` (tâm lưới, pixel tính từ tâm ảnh khung, y hướng lên), `frontPx`, `overlays`, `underlays`, `decor`.

1. Đo lòng hộp ảnh mới: `py -I Tools/art/interior.py cut/L4box/e00.png <x> <y> <tol>` (flood-fill từ một điểm trong lòng, in bbox), hoặc tự lọc theo màu nếu có nhiều ngăn.
2. Tính vị trí lưới trên canvas gốc: tâm canvas + `grids` (đổi trục y), mỗi lưới rộng `w*cellPx`, cao `h*cellPx`.
3. Kéo giãn ảnh mới lên canvas gốc bằng các knot sao cho mép lòng hộp/vách ngăn rơi vào mép lưới; vách và phần trước có thể co nhẹ:
   ```
   py -I Tools/art/pwarp.py cut/L4box/e00.png cut/L4box/warp.png 953 1041 "0:0,110:88,593:470,991:868,1102:953" "0:0,129:62,570:440,896:800,1201:1041"
   ```
4. Cắt phần trước và overlay ở đúng chỗ builder vẽ chúng, lòng hộp thành trong suốt, kèm ảnh preview vẽ lưới (đỏ) và mảnh (xanh):
   ```
   py -I Tools/art/box_fit.py cut/L4box/warp.png <Art>/.../valiconvit.png out/.../valiconvit.png 202 "0,-116,4,2;202,288,2,2" --nocrop --scale 1 --top <gốc>/valiconvit_top.png out/.../valiconvit_top.png 0 28 --preview prev_L4box.png
   ```
   `--top <cũ> <mới> fx fy` = `frontPx`; `--overlay <cũ> <mới> cx cy` (lặp được) = mỗi mục trong `overlays`. Lưới chữ L thì chia thành nhiều hình chữ nhật.
5. Xem preview: lưới phải nằm trong lòng hộp; hàng dưới cùng được phép khuất một chút sau phần trước (giống bản gốc). Rồi `install.py` từng file.

Thảm lót (`underlays`, ví dụ `BG22_2`) có thể vẽ bằng script theo hình bao alpha của bản gốc (đổ màu kem, viền nâu, đường chỉ) thay vì xin ChatGPT.

### 4.3 Nền và ảnh thắng
```
py -I Tools/art/bg_fit.py gpt_src/L4_bg.png out/<rel>/BG22_1.png 2048 1985     # phủ chiều cao, đối xứng gương hai bên; ghi thêm _screen.jpg = vùng hiện trên màn hình
py -I Tools/art/win_fit.py gpt_src/L4_win.png out/<rel>/suitcase-d.png         # cover 757x730
```
- Game phủ nền theo `max(10.8/w, 24/h)` và chỉ thấy phần giữa; xem `_screen.jpg`.
- Level có **nền 2 mảnh** (`1_nen` có 2 file, ví dụ `BG10_01` trên + `BG10_02` dưới, ghép dọc cùng bề rộng): vẽ một ảnh dọc, phóng tới bề rộng chung rồi cắt thành hai đúng kích thước gốc để mối nối liền.
- UI: `py -I Tools/art/ui_pipeline.py cut|fit|cover|preview ...` (tách nền trắng giữ lỗ giữa chữ, fit, cover).

## 5. Phần vẽ vs. phần chữ TMP

- **Vẽ trong art**: mọi hình, nút trống, panel trống, thẻ trống, logo "Neat Pack" (chữ tròn phồng do ChatGPT vẽ, chỉ đúng hai từ đó).
- **Không vẽ, dùng TMP (font Baloo 2)**: tiêu đề và nhãn UI (Completed, Time's up!, Setting, Next, Replay, Notice, Loading...), số level, thời gian, số xu, nhãn trên thẻ/hộp trong level. Art chỉ để chỗ trống cho chữ. Thêm/sửa nhãn TMP là việc code + Build Game (do session phát triển làm).

## 6. Kiểm tra trong Unity

1. Mở Unity, chạy menu **Build Game** (builder dựng lại prefab, scene, `LevelArtSO`). Xem console không lỗi.
2. Cho bot chơi lại các level vừa đổi và chụp ảnh:
   ```
   python .claude/skills/unity-game-from-design/scripts/unity_mcp.py call manage_editor '{"action":"play"}'
   python .claude/skills/unity-game-from-design/scripts/unity_mcp.py code Tools/unity/run_in_background.cs
   python Tools/playsol.py <level> Tools/solutions/sol_###.txt
   python .claude/skills/unity-game-from-design/scripts/unity_mcp.py code Tools/unity/hide_win.cs
   ```
   Ảnh ra `Tools/out/l<n>_start|_merged|_before_last|_win.png`. Kiểm: món nằm đúng ô, khung/`_top`/overlay khớp, nền, ảnh thắng trong PopupWin, và level vẫn thắng.
3. Kiểm mọi file dùng trong level đã được thay (khác bản sao lưu), ví dụ:
   ```
   for f in $(find Assets/_Game/Art/Ingame/03_Grill/L010_grill-b -name '*.png' ! -path '*4_trang_tri_khi_thang*'); do r=${f#Assets/_Game/Art/Ingame/}; b=_art_backup/Ingame_2026-12-10/$r; [ -f "$b" ] || echo "CHƯA THAY $r"; done
   ```

## 7. Lỗi hay gặp

| Lỗi | Cách xử lý |
|---|---|
| ChatGPT vẽ tỉ lệ sai (món 3:2 ra vuông) | Ghi "WIDE … width:height 3:2" và mô tả dáng trải rộng; vẽ lại ở tờ sau. |
| Món bị tự thêm chữ, mặt, tim, người | Ghi lại luật cuối mỗi prompt; soi từng món ở cỡ lớn; xoá bằng script (đổ màu nền lên nét) hoặc vẽ lại. |
| Hai món dính nhau / một món vỡ thành nhiều mảnh | Đổi `merge_px` của `split_sheet.py`; cắt ảnh nguồn làm nhiều vùng. |
| Lỗ trong vòng (dây, scrunchie) còn trắng | `pockets=1`. |
| `slice` cắt vào chi tiết | Dùng `stretch`, hoặc cắt dải ở chỗ khác bằng tay. |
| Lòng hộp lệch lưới | Thêm knot cho `pwarp.py` (mép lòng, vách ngăn, góc chữ L); chấp nhận vách co nhẹ hơn là để lưới tràn ra vách. |
| Overlay vách ngăn ra rỗng | Lòng flood-fill tràn vào vách (vách cùng màu lòng): giảm `--tol` hoặc cắt overlay theo từng cột bằng tay. |
| Viền cạnh bị kéo thành vệt ngang sau `pwarp` | Knot đầu/cuối phải phủ đúng mép canvas; bản `Tools/art/pwarp.py` đã sửa để không kéo pixel ngoài vùng knot. |
| Map mất dòng khi lọc bằng grep (ví dụ lọc "vayngu" xoá luôn "daydaivayngu") | Lọc theo tên file đầy đủ; luôn chạy bước kiểm §6.3. |
| Ảnh tải về rỗng/không phải PNG | `decode_b64.py` kiểm chữ ký PNG; lấy lại ảnh. |
| Helper JS mất sau khi trang tải lại; danh sách chat ảo hoá nên đếm ảnh không đổi | Dán lại `neatpack_helpers.js`; so ảnh mới bằng `key`, không bằng số ảnh. |

## 8. Script (`Tools/art/`)

| Script | Việc |
|---|---|
| `neatpack_helpers.js` | `__getNew`, `__wait`, `__b64` trong trang ChatGPT. |
| `decode_b64.py` | Base64 → PNG. |
| `split_sheet.py` | Tách nền trắng, tách món, đánh số theo thứ tự đọc, `_elements.png`. |
| `mkmap.py` | Tạo file map cho một level. |
| `fit_el.py` | Fit một món vào W x H (`fit`/`slice`/`stretch`). |
| `apply_map.py` | Fit cả map + ảnh so sánh. |
| `install.py`, `install_map.py` | Sao lưu bản gốc một lần, kiểm kích thước, ghi đè `.png` (giữ `.meta`). |
| `interior.py` | Đo bbox lòng hộp bằng flood-fill. |
| `pwarp.py` | Kéo giãn từng đoạn ảnh khung chứa lên canvas gốc. |
| `box_fit.py` | Đặt khung lên canvas, cắt `_top`/overlay, preview lưới. |
| `bg_fit.py` | Nền: phủ chiều cao, đối xứng gương hai bên, ảnh vùng hiện trên màn hình. |
| `win_fit.py` | Ảnh thắng 757x730 (cover). |
| `ui_pipeline.py` | UI: `cut`, `fit`, `cover`, `preview`. |
| `_paths.py` | Gốc repo, `ART_SUB`, thư mục sao lưu. |

Chạy từ gốc repo hoặc từ thư mục staging; script tự tìm gốc repo theo vị trí của chính nó.
