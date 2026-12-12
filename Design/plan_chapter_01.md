# Plan chapter 1 · Suitcase: tăng số lần ghép

Mục tiêu: mỗi level bắt người chơi ghép nhiều hơn, có thêm ghép chuỗi (ra món rồi ghép tiếp). Luật thắng giữ nguyên (khay trống). Mọi lần ghép trong plan đều **bắt buộc**: tổng ô lúc đầu trừ tổng ô tiết kiệm được đúng bằng số ô của bảng, bỏ một lần ghép là không xếp hết.

Trạng thái: bản đề xuất, **chưa chạy bot kiểm** (`Sim/`). Số ô đã tính tay, bố cục xếp đã thử trên giấy.

## Tổng quan

| Thứ tự chơi | Level | Ghép bắt buộc hiện tại | Sau khi sửa | Chuỗi dài nhất | Món trong khay | Sprite mới |
|---|---|---|---|---|---|---|
| 1 | L1 suitcase-a · Weekend Escape | 1 | **2** | 1 | 4 → 5 | 3 |
| 2 | L4 suitcase-d · Duck Suitcase | 2 (có 3 công thức) | **4** | 2 | 8 → 10 | 1 |
| 3 | L3 suitcase-c · Makeup Box | 1 | **4** | 2 | 9 → 12 | 6 |
| 4 | L2 suitcase-b · Dreamy Getaway | 2 | **5** | 3 | 6 → 9 | 4 |

Tổng: 6 → 15 lần ghép, 14 sprite mới. Bảng (khung chứa) của cả 4 level giữ nguyên, không phải vẽ lại nền hay khung.

Ký hiệu: `A → B ⇒ C` là kéo A thả lên B ra C. Số trong [ ] là số ô.

## 1. L1 suitcase-a · Weekend Escape (2 lần ghép)

Bảng 4x2 = 8 ô, khay 4x4 giữ nguyên. Đã chốt với Level Design ngày 2026-12-12.

- Giữ: `chongao_2x2` ⇄ `chongquan_2x2` ⇒ chồng áo quần [4] (2 chiều như hiện tại).
- Giữ: `mayanhchupngay_1x1` [1], không ghép.
- **Bỏ** `mayxaytoc_2x2`.
- **Thêm:** hai chiếc tất lộn xộn `tatdaile1_1x2` [2] ⇄ `tatdaile2_1x2` [2] ⇒ `doitatdaico_2x2` [3], đôi tất dài cổ hình chữ L (ống tất đứng bên phải, bàn chân nằm ngang phía dưới hướng sang trái, ô khuyết ở góc trên-trái; dev đặt `cells` theo đúng góc này). Ghép 2 chiều.
- Khay: áo 4, quần 4, máy ảnh 1, tất 2 + 2 = 13 ô. Sau ghép: 4 + 3 + 1 = 8 ô, khít bảng. Bỏ lần ghép tất thì còn 9 ô, không xếp hết.
- Bố cục xếp như hiện tại: chồng áo quần một bên, đôi tất chữ L bên kia, máy ảnh nằm ở góc khuyết. Prompt vẽ: `Design/art_prompts_chapter_01.md`.
- Sprite mới: `tatdaile1_1x2`, `tatdaile2_1x2`, `doitatdaico_2x2`.

## 2. L4 suitcase-d · Duck Suitcase (4 lần ghép, 1 chuỗi 2 bước)

Bảng 12 ô (4x4 bỏ góc 2x2), khay 6x4 giữ nguyên.

- Giữ 3 công thức: kính râm → hộp kính mở ⇒ hộp kính [2]; tiền lẻ → ví mở ⇒ ví da [1]; tai nghe → hộp mở ⇒ hộp tai nghe [4].
- **Thêm (chuỗi):** `chonggiaytohochieu_1x1` → `vida_1x1` ⇒ `vidulich_1x1` [1]. Phải ghép tiền vào ví trước mới có ví da.
- **Thêm 2 món độn không ghép** để bảng khít và lần ghép kính thành bắt buộc: `mayanhchupngay_1x1` (lấy từ L1) và `binhxitkhoang_1x2` (lấy từ L3).
- Khay: 19 + 3 = 22 ô (khay 24). Sau ghép: hộp tai nghe 4, hộp kính 2, gimbal 2, ví du lịch 1, máy ảnh 1, bình xịt 2 = 12 ô.
- Bố cục xếp: dải 4x2 gồm hộp tai nghe, gimbal, bình xịt; khối 2x2 còn lại gồm hộp kính, ví du lịch, máy ảnh.
- Sprite mới: `vidulich_1x1`.

## 3. L3 suitcase-c · Makeup Box (4 lần ghép, 1 chuỗi 2 bước)

Bảng 19 ô (Grid_1 13 ô + 3 khe 1x2), **khay tăng từ 6x4 lên 6x5**.

- Giữ: `bongdanhphan_1x1` → `hopphanmo_1x2` ⇒ `hopphandong_1x1` [1].
- **Thêm (chuỗi túi mỹ phẩm):** `tuimyphammo_2x2` [4] nhận lần lượt hai tuýp kem.
  - `tuypkemnen_1x2` → `tuimyphammo_2x2` ⇒ `tuimyphamcokemnen_2x2`
  - `tuypkemtrangda_1x2` → `tuimyphamcokemnen_2x2` ⇒ `tuimypham_2x2` [4]
  - Cho ghép cả thứ tự ngược lại (kem trắng da trước) qua `tuimyphamcokemtrangda_2x2`, để người chơi không bị kẹt vì chọn sai thứ tự.
- **Thêm:** `napchainuochoa_1x1` → `chainuochoakhongnap_1x2` ⇒ `chainuochoa_1x2` [2] (sprite kết quả đã có).
- Khay: bảng phấn 6, túi mở 4, kem nền 2, kem trắng da 2, bông 1, hộp phấn mở 2, lược 2, xịt khoáng 2, xịt khử mùi 2, chai không nắp 2, nắp 1 = 26 ô (khay 30). Sau ghép: 6 + 4 + 1 + 4 món 1x2 = 19 ô.
- Bố cục xếp: trong Grid_1 đặt bảng phấn 2x3 bên phải, túi 2x2 bên trái, cột giữa một món 1x2 và hộp phấn; 3 khe 1x2 nhận 3 món còn lại.
- Sprite mới: `tuimyphammo_2x2`, `tuimyphamcokemnen_2x2`, `tuimyphamcokemtrangda_2x2`, `tuimypham_2x2`, `chainuochoakhongnap_1x2`, `napchainuochoa_1x1`.

## 4. L2 suitcase-b · Dreamy Getaway (5 lần ghép, 1 chuỗi 3 bước)

Bảng 2x3 + 2x3 = 12 ô, **khay tăng từ 5x4 lên 6x4**.

- **Chuỗi hộp giày 3 bước:**
  1. `giaythethaobentrai_1x2` → `hopgiaythethaorong_2x2` ⇒ `hopgiaythethaothieumotchiec_2x2` (sprite đã có)
  2. `giaythethaobenphai_1x2` → hộp thiếu một chiếc ⇒ `hopgiaythethaodu_2x2` (công thức đang có)
  3. `chaixitkhumuigiay_2x1` → `hopgiaythethaodu_2x2` ⇒ `hopgiaythethaodong_2x2` [4]
- **Thêm:** `vayxep_2x1` → `chongao_2x2` (sprite L1) ⇒ `chongaovay_2x2` [4] (sprite đã có).
- Giữ: `dotrangdiem_2x1` → túi vải mở ⇒ túi vải [2].
- **Thêm 1 món độn không ghép:** `hopdungkinh_2x1` (sprite hộp kính đóng của L4).
- Khay: hộp rỗng 4, giày trái 2, giày phải 2, xịt 2, chồng áo 4, váy 2, túi mở 2, đồ trang điểm 2, hộp kính 2 = 22 ô (khay 24). Sau ghép: hộp giày 4, chồng áo váy 4, túi 2, hộp kính 2 = 12 ô.
- Bố cục xếp: mỗi bảng 2x3 một món 2x2 và một món 2x1.
- Sprite mới: `giaythethaobentrai_1x2`, `hopgiaythethaorong_2x2`, `hopgiaythethaodong_2x2`, `vayxep_2x1`.

## Việc cần làm sau khi duyệt

1. Art vẽ 14 sprite mới theo style Neat Pack, đặt vào `5_mon_ban_dau` / `6_mon_trung_gian` / `7_mon_hoan_thanh` của từng level.
2. Dev sửa `level_001`–`level_004.json` (defs, blocks, rules, kích thước khay), chạy bot `Sim/` kiểm thắng được và đếm số lần ghép tối thiểu.
3. Cập nhật `Design/merge_book.md` và điểm độ khó trong `Design/chapters.json`.
4. Chơi thử: mục tiêu level 1 dưới 30 giây, level 4 của chapter không quá 90 giây (timer 180 giây).

## Điểm cần bạn quyết

- L3 có cho ghép túi mỹ phẩm theo cả hai thứ tự không (tốn thêm 1 sprite).
- Món độn lấy lại sprite của level khác (máy ảnh, bình xịt, hộp kính) hay vẽ món mới cho đỡ lặp.
