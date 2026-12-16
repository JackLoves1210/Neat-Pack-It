# Kế hoạch gộp chương (2026-12-16)

> **Trạng thái 2026-12-16:** đã làm bước 3–5 (dọn ColdCut, sửa `chapters.json`, cất 8 level dự phòng). Id chương mới: `grillcamp`, `giftbox`, `studydesk`, `teatime`, `homecabinets`, `breakfast`, `fastfood`, `artstudio`. Bổ sung: user chọn dùng 3 level dự phòng: Patio Grill Out (009) và Whole Roast BBQ (010) vào Picnic Seasons, Romantic Present (103) vào Festival. Hai chương này đủ 6; còn 8 chương thiếu, tổng 14 level. Dự phòng còn 5: 037, 040, 049, 080, 092. Đang chờ Dev Build và chạy bot; chưa commit.

**Mục tiêu:** bớt các chương cùng chủ đề bị tách đôi, và bớt số level còn thiếu.

**Hiện tại:** 38 chương, 30 chương chưa đủ 6 level, tổng thiếu 57 level.

**Sau khi gộp:** 30 chương, 10 chương còn thiếu, tổng thiếu 15–17 level.

**Nguồn số liệu:** `Design/chapters.json` (thứ tự, độ khó) và dữ liệu `level_###.json`. Ký hiệu `#n` là vị trí chương hiện tại, `d` là độ khó.

## Nguyên tắc

- **Số level:** mỗi chương tối đa 6 level (`levelsPerChapter`). Gộp 4 + 4 thì giữ 6, còn 2 level **chuyển** sang một chương cùng chủ đề đang thiếu, hoặc **cất dự phòng** ở `Design/removed_levels/`.
- **Chọn 6 level giữ lại:**
  - Đường độ khó phải tăng dần.
  - Bỏ level trùng tên hoặc trùng chủ đề với chương khác.
  - Ưu tiên giữ level vừa được làm lại.
- **Vị trí:** chương gộp đứng ở vị trí của chương có độ khó hợp hơn, thường là chương đứng trước.
- **Art:** mỗi level giữ art riêng, nên trong một chương có thể có hai kiểu khung chứa.
- **Level dữ liệu:** không sửa level nào. Chỉ đổi `chapters.json` và chuyển file.

## 8 lượt gộp

### G1. Nướng ngoài trời: Camp Cook (#8) + Grill (#10), đặt ở #8

Camp Cook vừa được làm lại (commit dd7c2cc9) nên giữ đủ 4 level.

| Thứ tự | Level | File | d |
|---|---|---|---|
| 1 | Campfire Feast | 125 | 3.8 |
| 2 | Grand Grill Party | 012 | 5.4 |
| 3 | Riverside BBQ | 126 | 8.4 |
| 4 | Hearty Skewers | 011 | 8.9 |
| 5 | Crispy Bites | 127 | 9.4 |
| 6 | Cozy Stew | 128 | 14.3 |

Level dư:
- Patio Grill Out (009, d 3.1, chỉ 1 công thức): **dự phòng**.
- Whole Roast BBQ (010, d 9.3): **dự phòng**.
- Phương án khác: chuyển cả hai sang Picnic Seasons (#22, đang thiếu 2).

### G2. Hộp quà: Gift Box (#9) + Event Box (#18), đặt ở #9

| Thứ tự | Level | File | d |
|---|---|---|---|
| 1 | Birthday Gift | 104 | 7 |
| 2 | Lavender Stationery Box | 102 | 9.6 |
| 3 | Christmas Present | 067 | 9.6 |
| 4 | Celebration gift | 066 | 12.1 |
| 5 | Baby box | 065 | 12.3 |
| 6 | Graduation Gift | 101 | 13.6 |

Level dư:
- Halloween set (068, d 15.6): **chuyển sang Festival** (#28), làm level 5 của chương đó.
- Romantic Present (103, d 13.3): **dự phòng**, vì trùng chủ đề Sweet Valentine ở Chapter 2.

### G3. Góc học tập: Journal (#14) + Desk Decor (#17), đặt ở #14

| Thứ tự | Level | File | d |
|---|---|---|---|
| 1 | Sticker Book | 145 | 6.5 |
| 2 | Nature Specimen Journal | 144 | 7.5 |
| 3 | Sweet Corner | 090 | 8.6 |
| 4 | Cozy Study | 089 | 11.6 |
| 5 | Calm Workspace | 091 | 14.1 |
| 6 | Handmade Kit | 146 | 16.1 |

Level dư: Gaming Time (092, d 18.4) **dự phòng**. Level này lệch chủ đề sổ tay và bàn học.

### G4. Trà chiều: Afternoon Break (#19) + Tea Break (#35), đặt ở #19

| Thứ tự | Level | File | d |
|---|---|---|---|
| 1 | Charcuterie Board | 122 | 8.9 |
| 2 | Matcha Cafe | 123 | 12.3 |
| 3 | Farmhouse Apple Tea | 121 | 12.6 |
| 4 | Royal High Tea | 050 | 17.7 |
| 5 | Mooncake Atelier | 052 | 17.9 |
| 6 | Matcha & Croissant | 051 | 19 |

Level dư:
- Mini S'Mores Board (124, d 6.8): **chuyển sang Sweet Box** (#30, đang thiếu 1), đặt làm level 2.
- Tea Set Outside (049, d 31.1): **dự phòng**. Quá khó so với vị trí #19.

### G5. Tủ trong nhà: Family Room (#20) + Kitchen Cabinet (#25), đặt ở #20

| Thứ tự | Level | File | d |
|---|---|---|---|
| 1 | Spice Cabinet | 039 | 9.8 |
| 2 | Medical Cabinet | 042 | 10.7 |
| 3 | Toy storage cabinet | 044 | 14.3 |
| 4 | Desk drawers | 043 | 15.1 |
| 5 | Bathroom Shelves | 041 | 16.1 |
| 6 | Kitchen Cupboard | 038 | 19.2 |

Level dư:
- Spice Cabinet (037, d 19.9): **dự phòng**. Trùng tên với level 039.
- Ceramic Tea Set (040, d 16.4): **dự phòng**. Hoặc đổi chỗ với một level của G4 nếu muốn chương trà có bộ ấm chén.

### G6. Bữa sáng: Brunch Meal (#24) + Breakfast Family (#32), đặt ở #24

| Thứ tự | Level | File | d |
|---|---|---|---|
| 1 | Simple Breakfast | 119 | 9.4 |
| 2 | ColdCut | 120 | 11.3 |
| 3 | Oatmeal | 118 | 14.1 |
| 4 | Coffee morning | 082 | 14.9 |
| 5 | Sweet Breakfast | 081 | 22.7 |
| 6 | American Breakfast | 083 | 23.1 |

Level dư:
- Ramen Bowl (084, d 12.1): **chuyển sang Noodle** (#38, đang thiếu 2), đặt làm level 1.
- Fish'n Chip (117, d 14.4): **chuyển sang Food in the Dish** (#29, đang thiếu 1).

Trước khi gộp cần dọn `level_120` (ColdCut). File này chứa 615 món và 434 công thức thừa chép từ level khác, trong khi game chỉ dùng 7 món và 9 công thức.

### G7. Đồ ăn nhanh: Snack Fiesta (#26) + Fast Food (#36), đặt ở #26

| Thứ tự | Level | File | d |
|---|---|---|---|
| 1 | Crispy Nuggets | 133 | 8.9 |
| 2 | Cheesy Mac | 134 | 15.1 |
| 3 | Nacho Fiesta | 136 | 15.8 |
| 4 | Burrito Fiesta | 135 | 16.8 |
| 5 | Crispy Chicken Tray | 078 | 17.9 |
| 6 | Classic Burger Set | 079 | 21.8 |

Level dư:
- Fast Pizza Box (077, d 28.6): **chuyển sang Package Delivery** (#27, đang thiếu 1). Hộp pizza giao tận nhà, làm level cuối.
- Fresh Taco Plate (080, d 30.3): **dự phòng**. Trùng món Mexico với Nacho và Burrito.

### G8. Góc nghệ thuật: Drawing Space (#31) + Painting (#34), đặt ở #31

| Thứ tự | Level | File | d |
|---|---|---|---|
| 1 | Resin Set | 027 | 5.6 |
| 2 | Drawing Set | 025 | 12.4 |
| 3 | Art Picnic Set | 085 | 12.5 |
| 4 | Painting Corner | 086 | 20.8 |
| 5 | Little Artist | 087 | 22.4 |
| 6 | Meownalisa | 026 | 27.6 |

Level dư: Epoxy Resin Beach (028, d 26.1) và Dreamy Gallery (088, d 31.1) **chuyển sang Workshop Space** (#37, đang thiếu 2, cùng chủ đề đồ thủ công). Workshop Space sẽ đủ 6.

## Các chương nhận thêm level

| Chương | Trước | Nhận thêm | Sau |
|---|---|---|---|
| Festival (#28) | 4 | Halloween set | 5 |
| Sweet Box (#30) | 5 | Mini S'Mores Board | 6 |
| Food in the Dish (#29) | 5 | Fish'n Chip | 6 |
| Package Delivery (#27) | 5 | Fast Pizza Box | 6 |
| Noodle (#38) | 4 | Ramen Bowl | 5 |
| Workshop Space (#37) | 4 | Epoxy Resin Beach, Dreamy Gallery | 6 |

Trong mỗi chương nhận, xếp lại thứ tự theo độ khó tăng dần.

## Level dự phòng

Gồm 8 level:
- Patio Grill Out (009)
- Whole Roast BBQ (010)
- Romantic Present (103)
- Gaming Time (092)
- Tea Set Outside (049)
- Spice Cabinet (037)
- Ceramic Tea Set (040)
- Fresh Taco Plate (080)

Các level này chuyển `level_###.json` sang `Design/removed_levels/` (giống cách làm với Event Gift), dùng lại khi cần lấp các chương còn thiếu.

## Không gộp

- **Picnic Time (#3, đủ 6) + Picnic Seasons (#22, 4):** gộp thì ra 10 level, quá nhiều. Giữ hai chương riêng. Picnic Seasons có chủ đề 4 mùa, còn thiếu 2, có thể nhận Patio Grill Out và Whole Roast BBQ.
- **Các cặp liên quan yếu:** Farm Product + Garden, Lunchbox + Sushi, Kit Pack + Jobs Kit. Món và chủ đề khác nhau rõ.

## Sau khi gộp: các chương còn thiếu

| Chương | Thiếu |
|---|---|
| Cozy Corners | 2 |
| Lunchbox | 1 |
| Farm Product | 2 |
| Sushi | 2 |
| Garden | 2 |
| Western Food | 2 |
| Picnic Seasons | 2 (0 nếu nhận 2 level nướng) |
| Jobs Kit | 2 |
| Festival | 1 |
| Noodle | 1 |

Tổng thiếu 17 level (15 nếu Picnic Seasons nhận 2 level nướng), trước đây là 57.

## Các bước làm

1. **Chốt phương án.** User duyệt danh sách giữ, chuyển và dự phòng ở trên. Đặt tên 8 chương mới (gợi ý ở tiêu đề mỗi mục).
2. **Phối hợp hai máy.** `chapters.json` là file dùng chung. Máy ở nhà (`levels/B`) chỉ được sửa phần Chapter 5, nên việc gộp phải làm ở `main` hoặc do máy công ty làm, sau khi cả hai máy đã merge và pull.
3. **Dọn ColdCut** (`level_120`): bỏ món và công thức thừa. Chạy simfast để chắc level vẫn thắng, rồi bake lại.
4. **Sửa `Design/chapters.json`:**
   - Thay 16 chương cũ bằng 8 chương gộp (id và title mới).
   - Thêm level vào 6 chương nhận.
   - Xếp lại thứ tự level theo độ khó trong mỗi chương.
   - Bỏ level dự phòng khỏi danh sách.
5. **Cất level dự phòng:**
   - `git mv` các `level_###.json` sang `Design/removed_levels/`.
   - Xoá `Level_###.unity`, `LevelArt/level_###.asset`, `LevelItems/level_###.asset` (kèm `.meta`).
6. **Build Game** (hoặc Sync Chapters). Kiểm console: không có "không nằm trong chapter nào" hay lỗi null.
7. **Kiểm màn Home:**
   - Còn 30 chương, tên và ảnh thẻ chương đúng.
   - Nếu chương có ảnh bìa hoặc ảnh thumbnail riêng, 8 chương gộp cần ảnh mới (việc của Art hoặc Dev).
8. **Playtest:** chạy bot qua toàn bộ level của các chương đã đổi. Chơi tay level đầu mỗi chương gộp.
9. **Commit một lần:** gồm `chapters.json`, `GameConfig.asset`, các file đã chuyển hoặc xoá, và level ColdCut đã dọn.

## Rủi ro

- **Số level đổi:** số level trên màn chơi đổi từ chương 8 trở đi. Nếu đã có người chơi và save lưu vị trí level, phải kiểm cách save trước khi phát hành bản này.
- **Art không đồng bộ trong một chương:** nhiều level ở `99_ngoai_lineup` chưa reskin Neat Pack. Chương gộp có thể có level đã reskin và level chưa reskin. Nên reskin cả chương cùng lúc.
- **Độ khó nhảy:** G7 (đến 21.8 ở #26) và G8 (đến 27.6 ở #31) có level khó hơn các chương xung quanh. Cần xem lại khi playtest.
