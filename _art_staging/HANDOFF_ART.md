# Bàn giao art Neat Pack (từ phiên "artis", máy công ty)

## Tình trạng

| Level | Art |
|---|---|
| UI (53 sprite), L1–L20 | Đã reskin, đã cài vào `Assets/_Game/Art`, dev đã build và bot thắng. |
| L21–L25 | Main đã có bản reskin riêng (commit 368ec37). Bản nháp L21–24 trong `level_neatpack/out/06_Travel` **bỏ, không cài**. |
| L26 drawingspace-b | **Nháp xong toàn bộ, chưa cài.** Item, 9 trạng thái tranh trên giá vẽ, khung tranh, nền BG53, 10 đồ trang trí màn thắng (cả đèn tranh có luồng sáng). |
| L27 drawingspace-c | **Nháp xong toàn bộ, chưa cài.** Item, khay gỗ + `_top`, nền BG55, 8 đồ trang trí. |
| L28 drawingspace-d | **Nháp dở.** Đã có item, 15 trạng thái tranh resin, khung gỗ `khungtranhresin`. Còn thiếu đồ trang trí (`Ending_54_*`) và nền BG54. |
| L29, L30 | Chưa tạo ảnh. Prompt đã viết sẵn trong `level_neatpack/prompts_L26-30.txt`. |
| L31 trở đi | Chưa làm. |

Không còn phải vẽ ảnh thắng (`8_anh_thang_that`): màn thắng mới tự chụp bàn chơi. Thay vào đó, reskin luôn thư mục `4_trang_tri_khi_thang` của mỗi level (đồ bay vào quanh hộp).

## Cài bản nháp L26–L28 vào game

Chạy từ `_art_staging/level_neatpack`:

```
export ART_SUB=Ingame
py -I ../../Tools/art/install_map.py map_L26.txt out
py -I ../../Tools/art/install_map.py map_L26s.txt out
py -I ../../Tools/art/install_map.py map_L26d.txt out
py -I ../../Tools/art/install_map.py map_L27.txt out
py -I ../../Tools/art/install_map.py map_L27d.txt out
py -I ../../Tools/art/install_map.py map_L28.txt out
py -I ../../Tools/art/install_map.py map_L28s.txt out
# file không nằm trong map (khung, nền, đèn): mỗi dòng của manual_L26-30.txt
while read r; do py -I ../../Tools/art/install.py "out/$r" "$r"; done < manual_L26-30.txt
```

`install.py` tự sao lưu bản gốc vào `_art_backup/` và báo lỗi nếu kích thước khác bản gốc. Cài xong thì nhờ dev chạy Build Game và bot. L28 chỉ nên cài khi đã có đủ đồ trang trí và nền, hoặc cài phần đã có rồi ghi rõ phần còn thiếu.

## Quy trình

Quy trình đầy đủ ở `Design/ART_PIPELINE.md`. Style, luật nội dung và khối prompt ở `Design/ArtStyle_NeatPack.md`.

1. Xem art gốc của level, viết prompt bảng item (5x3 ô), hộp chứa, nền, đồ trang trí. Luật: không mặt/mắt, không người, không chữ/số/logo, không địa danh thật, không tim (đổi sang sao).
2. Tạo ảnh bằng ChatGPT (người dùng tự đăng nhập, tài khoản Plus có hạn mức ảnh theo giờ). Lưu ảnh vào `gpt_src/`.
3. Cắt bảng: `split_sheet.py <sheet> cut/<L> [merge]` (item: merge 3–6, món rời nhiều mảnh: cắt crop riêng với merge 60–80). Xem `cut/<L>/_elements.png`.
4. Ghép tên: `mkmap.py <thư mục level> map_Lxx.txt eNN=ten_WxH.png[:stretch] ...`. Script tìm trong `3_trang_tri`, `4_trang_tri_khi_thang`, `5_`, `6_`, `7_`. Sau đó `apply_map.py cut/<L> map_Lxx.txt out` và xem `out/_compare_map_Lxx.png`.
5. Hộp chứa: `interior.py` đo lòng hộp gốc và mới, `pwarp.py` kéo khung mới cho lòng khớp lưới, `box_fit.py ... --top/--overlay --preview` để cắt mép trước và kiểm lưới (toạ độ lưới lấy trong `Assets/_Game/Scripts/Editor/Layouts/GameBuilder.Layouts.*.cs`).
6. Nền: `bg_fit.py src dst W H`.
7. Món có nhiều trạng thái (tranh tô dần, chồng bát…): tạo một ảnh hoàn chỉnh, rồi tách màu bằng script. Xem `level_neatpack/work/l26_states.py` (giá vẽ L26) và `work/l28_states.py` (tranh resin L28; các tổ hợp cây/bụi/đá ghép bằng PIL).
8. Cài như mục trên, nhắn dev build + bot, ghi `art` trên trang tiến độ.

## Lưu ý

- Không sửa code trong `Assets/_Game/Scripts`, `Assets/_Core`. Không chạy Build Game; việc đó của dev.
- Giữ nguyên kích thước canvas và GUID `.meta` của sprite gốc (install.py đảm bảo).
- Đã sửa `Tools/art/mkmap.py` để tìm cả `4_trang_tri_khi_thang`.
