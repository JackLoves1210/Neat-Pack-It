# Plan chapter: 6 level / chapter, 28 chapter

Nguồn số liệu: `Assets/_Game/Levels/level_###.json` (bảng, số món, công thức) và `Design/merge_book.md` (số lần ghép của lời giải ngắn nhất). Nhóm theme gốc xem `Design/level_themes.md`.

**Độ khó** = `lần ghép × 2 + số món × 0.5 + (số bảng − 1) × 0.7 + min(số công thức, 25) × 0.15`. Đây là ước lượng từ dữ liệu, chưa có số liệu người chơi thật; dùng để so sánh tương đối giữa các level.

## 1. Concept 1 chapter = 6 level

Mỗi chapter là một "chuyến" có mở đầu, cao trào và phần thưởng. 6 level giữ một vai trò cố định:

| Vị trí | Vai trò | Mục đích | Độ khó so với TB chapter |
|---|---|---|---|
| 1 | Mở đầu | Giới thiệu theme mới, thắng nhanh, tạo hứng | dễ nhất |
| 2 | Làm quen | Thêm món / công thức của theme | dễ |
| 3 | Tăng dần | Bắt đầu phải nghĩ thứ tự ghép | trung bình |
| 4 | Đỉnh phụ | Thử thách đầu tiên, dễ thua lần đầu | khó (thứ 2 trong chapter) |
| 5 | Nghỉ | Hạ nhịp sau level khó, cho người chơi thở | trung bình |
| 6 | Boss | Level khó nhất, thắng xong mở quà chapter | khó nhất |

Lý do chọn dạng "răng cưa" này thay vì tăng đều: level 4 tạo căng thẳng, level 5 cho cảm giác giỏi lên, level 6 là mục tiêu rõ ràng để chơi nốt phiên. Người chơi thoát game ở level 5 hoặc sau quà chapter (cảm xúc tốt) thay vì ngay sau một level thua.

Gợi ý meta đi kèm (cần code thêm, chưa có trong game):
- Level 6 gắn nhãn "Boss", thắng thì mở quà chapter (sticker / ảnh album theo theme).
- Sau quà chapter hiện ngay ảnh xem trước của chapter kế tiếp để kéo sang phiên sau.
- Thanh tiến độ 6 chấm trên Home để người chơi thấy còn mấy level nữa là xong chapter.

## 2. Nguyên tắc sắp chapter

1. **Xen kẽ Food và không-Food.** Có đúng 14 chapter đồ ăn và 14 chapter còn lại (Pack, Gift, Home, Craft), nên xen kẽ 1–1 được trọn vẹn, không bao giờ 2 chapter đồ ăn liền nhau.
2. **Xen kẽ kiểu chơi.** Chapter không-Food thiên về xếp hình (bảng to, ít ghép); chapter Food thiên về ghép chuỗi (bảng nhỏ, nhiều ghép). Xen kẽ theme cũng là xen kẽ kiểu chơi.
3. **Độ khó tăng dần có nhịp nghỉ.** Sau một chapter khó là một chapter dễ hơn (ví dụ chapter 25 Family Room nằm giữa Tea Break và Fast Food).
4. **5 chapter đầu là dễ nhất và đa dạng nhất**: Pack, Food, Gift, Food, Home — người chơi mới thấy đủ các loại nội dung trong 30 level đầu.
5. **Mỗi chapter một chủ đề rõ.** Theme 4 level được ghép thêm 2 level từ theme gần nghĩa (ví dụ Grill + 2 level BBQ của campcook/lunch). Các theme từng bị tách xa (travel, picnic, fastfood, lunch…) được gom lại.
6. **Level trùng tên để xa nhau**: "Makeup Box" (chapter 1 và 9), "Duck Suitcase" (chapter 1 và 9), "Beauty Essentials" (chapter 1 và 15).

## 3. Thứ tự 28 chapter

| Ch | Chapter | Loại | Level mới | Khó TB | Khó nhất | Level cũ (theo thứ tự chơi) |
|---|---|---|---|---|---|---|
| 1 | Suitcase | Pack | 1–6 | 6.8 | 10.9 | 1, 2, 4, 21, 3, 22 |
| 2 | BBQ Grill | Food | 7–12 | 7.9 | 12.4 | 9, 12, 126, 10, 11, 115 |
| 3 | Sweet Gifts | Gift | 13–18 | 10.4 | 15.6 | 5, 6, 8, 155, 154, 7 |
| 4 | Picnic Day | Food | 19–24 | 9 | 18.5 | 125, 162, 163, 165, 164, 98 |
| 5 | Farm to Fridge | Home | 25–30 | 10.9 | 14.8 | 33, 36, 105, 35, 34, 153 |
| 6 | Asia Hotpot | Food | 31–36 | 9.5 | 20.2 | 109, 110, 112, 128, 111, 116 |
| 7 | Desk & Journal | Craft | 37–42 | 10.7 | 16.1 | 145, 144, 90, 91, 89, 146 |
| 8 | Cafe | Food | 43–48 | 11.7 | 15.8 | 124, 122, 120, 82, 123, 157 |
| 9 | Pack & Go | Pack | 49–54 | 10.3 | 13.8 | 166, 19, 20, 23, 167, 24 |
| 10 | Western Food | Food | 55–60 | 12.2 | 20.1 | 143, 76, 75, 117, 73, 74 |
| 11 | Gift Box | Gift | 61–66 | 10.1 | 13.6 | 104, 129, 130, 103, 102, 101 |
| 12 | Sushi | Food | 67–72 | 12.6 | 18 | 69, 54, 71, 72, 142, 70 |
| 13 | Garden | Home | 73–78 | 12 | 18.8 | 94, 31, 93, 161, 95, 96 |
| 14 | Sweet Box | Food | 79–84 | 15 | 21.7 | 64, 15, 62, 14, 13, 16 |
| 15 | Jobs Kit | Pack | 85–90 | 11.9 | 19.4 | 17, 18, 46, 48, 47, 45 |
| 16 | Snack Fiesta | Food | 91–96 | 13.2 | 16.8 | 133, 127, 136, 134, 135 |
| 17 | Cozy Corners & Pets | Home | 97–102 | 12.3 | 18.6 | 158, 29, 160, 92, 159, 32 |
| 18 | Seasons & Festival | Food | 103–108 | 13.3 | 21.6 | 137, 99, 139, 100, 138, 140 |
| 19 | Event Box | Gift | 109–114 | 12.6 | 15.6 | 67, 132, 66, 68, 65, 131 |
| 20 | Lunchbox | Food | 115–120 | 16.2 | 34.9 | 53, 97, 56, 148, 55, 114 |
| 21 | Kitchen Cabinet | Home | 121–126 | 14.8 | 19.9 | 39, 30, 108, 38, 40, 37 |
| 22 | Breakfast | Food | 127–132 | 17.1 | 26.4 | 63, 119, 118, 83, 81, 141 |
| 23 | Drawing Space | Craft | 133–138 | 17.8 | 27.6 | 27, 25, 85, 28, 87, 26 |
| 24 | Tea Break | Food | 139–144 | 18.7 | 31.1 | 121, 61, 50, 51, 52, 49 |
| 25 | Family Room | Home | 145–150 | 14.8 | 20.3 | 42, 107, 44, 41, 43, 106 |
| 26 | Fast Food | Food | 151–156 | 23.2 | 30.3 | 78, 156, 147, 77, 79, 80 |
| 27 | Workshop | Craft | 157–162 | 26 | 32.8 | 60, 86, 59, 88, 57, 58 |
| 28 | Noodle | Food | 163–168 | 24.3 | 31.3 | 84, 113, 152, 150, 149, 151 |

Đường cong độ khó TB theo chapter: 6.8 → 7.9 → 10.4 → 9.0 → 10.9 → 9.5 → 10.7 → 11.7 → 10.3 → 12.2 → 10.1 → 12.6 → 12.0 → 15.0 → 11.9 → 13.2 → 12.3 → 13.3 → 12.6 → 16.2 → 14.8 → 17.1 → 17.8 → 18.7 → 14.8 → 23.2 → 26.0 → 24.3.

## 4. Việc cần làm / cần quyết

- **Thiếu 1 level.** 167 level = 27 chapter × 6 + 5. Chapter 16 (Snack Fiesta) chỉ có 5 level; slot 96 để trống cho 1 level fastfood mới làm boss. Nếu không làm, chapter 16 có 5 level và các số level phía sau lùi 1.
- **Đổi cấu hình, không đổi tên file.** `GameConfig` đã có `levelsPerChapter` (đang là 4) và mảng `levels`. Chỉ cần đổi `levelsPerChapter = 6` và sắp lại mảng `levels` / `levelArts` theo cột "Level cũ"; giữ nguyên `level_###.json` và scene.
- **Kiểm lại hướng dẫn cơ chế.** Theo thứ tự mới, công cụ có số lượt dùng xuất hiện lần đầu ở level mới 8 (cũ 12), thiết bị khóa ở level mới 9 (cũ 126). Chapter 1 chỉ có ghép cơ bản. Nếu tutorial đang gắn theo số level cũ thì phải gắn lại.
- **Level lệch độ khó trong chapter** nên xem lại bằng tay: cũ 114 "Bento Lunch Box" (34.9, boss chapter 20, khó gấp đôi TB chapter) và cũ 49 "Tea Set Outside" (31.1, boss chapter 24).
- **Chapter ghép hơi gượng về theme**: 17 Cozy Corners & Pets (kệ + thú cưng), 25 Family Room (tủ + 2 level tủ lạnh), 13 Garden (thêm "Little Greek"). Nếu muốn chặt hơn thì cần làm thêm level cho petspace / thefridge.
- Số liệu độ khó chưa tính hình học xếp bảng; nên cho bot / người chơi thử các level Boss trước khi chốt.

## 5. Chi tiết từng chapter

### Chapter 1 · Suitcase (Pack) — độ khó TB 6.8

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 1 | Mở đầu | 1 | suitcase-a | Weekend Escape | 8 | 4 | 1 | 4.3 |
| 2 | Làm quen | 2 | suitcase-b | Dreamy Getaway | 12 | 6 | 2 | 8 |
| 3 | Tăng dần | 4 | suitcase-d | Duck Suitcase | 12 | 8 | 1 | 6.5 |
| 4 | Đỉnh phụ | 21 | travel-e | Beauty Essentials | 20 | 7 | 0 | 4.4 |
| 5 | Nghỉ | 3 | suitcase-c | Makeup Box | 19 | 9 | 0 | 6.8 |
| 6 | Boss | 22 | travel-f | Winter Getaway | 16 | 9 | 3 | 10.9 |

### Chapter 2 · BBQ Grill (Food) — độ khó TB 7.9

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 7 | Mở đầu | 9 | grill-a | Patio Grill Out | 12 | 6 | 0 | 3.1 |
| 8 | Làm quen | 12 | grill-d | Grand Grill Party | 18 | 9 | 0 | 5.4 |
| 9 | Tăng dần | 126 | campcook-b | Riverside BBQ | 8 | 4 | 3 | 8.4 |
| 10 | Đỉnh phụ | 10 | grill-b | Whole Roast BBQ | 16 | 9 | 2 | 9.3 |
| 11 | Nghỉ | 11 | grill-c | Hearty Skewers | 10 | 8 | 2 | 8.9 |
| 12 | Boss | 115 | lunch-d | Outdoor BBQ Party | 30 | 11 | 3 | 12.4 |

### Chapter 3 · Sweet Gifts (Gift) — độ khó TB 10.4

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 13 | Mở đầu | 5 | sweetgifts-a | Gift With Love | 10 | 6 | 1 | 5.3 |
| 14 | Làm quen | 6 | sweetgifts-d | Cozy Sleepover | 13 | 8 | 1 | 6.9 |
| 15 | Tăng dần | 8 | sweetgifts-b | Bunny Surprise | 27 | 9 | 1 | 7.8 |
| 16 | Đỉnh phụ | 155 | packagedelivery-c | Pink Vanity Box | 25 | 12 | 2 | 13.6 |
| 17 | Nghỉ | 154 | packagedelivery-b | Clothes Box | 30 | 12 | 3 | 13.4 |
| 18 | Boss | 7 | sweetgifts-c | Pretty in Pink | 24 | 12 | 3 | 15.6 |

### Chapter 4 · Picnic Day (Food) — độ khó TB 9

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 19 | Mở đầu | 125 | campcook-a | Campfire Feast | 6 | 3 | 1 | 3.8 |
| 20 | Làm quen | 162 | picnic-a | Garden Picnic | 4 | 4 | 1 | 4.2 |
| 21 | Tăng dần | 163 | picnic-b | Homemade Sandwich | 6 | 4 | 2 | 6.8 |
| 22 | Đỉnh phụ | 165 | picnic-d | Sweet Sunset | 15 | 7 | 3 | 13.3 |
| 23 | Nghỉ | 164 | picnic-c | Beach Brunch | 9 | 5 | 2 | 7.3 |
| 24 | Boss | 98 | picnic-f | Summer Picnic | 12 | 10 | 6 | 18.5 |

### Chapter 5 · Farm to Fridge (Home) — độ khó TB 10.9

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 25 | Mở đầu | 33 | farmproduct-a | Garden Harvest Box | 20 | 8 | 0 | 4.5 |
| 26 | Làm quen | 36 | farmproduct-d | Honey & Pantry | 20 | 10 | 2 | 9.6 |
| 27 | Tăng dần | 105 | thefridge-a | Cozy Fridge | 20 | 9 | 2 | 10.2 |
| 28 | Đỉnh phụ | 35 | farmproduct-c | Sweet Fruit Basket | 16 | 10 | 4 | 14.5 |
| 29 | Nghỉ | 34 | farmproduct-b | Fresh Dairy Crate | 20 | 10 | 3 | 11.6 |
| 30 | Boss | 153 | packagedelivery-a | Farm Fresh Crate | 30 | 12 | 4 | 14.8 |

### Chapter 6 · Asia Hotpot (Food) — độ khó TB 9.5

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 31 | Mở đầu | 109 | asiahotpot-a | Sichuan Hotpot | 16 | 6 | 0 | 3.6 |
| 32 | Làm quen | 110 | asiahotpot-b | Twin Hotpot | 23 | 6 | 0 | 3.6 |
| 33 | Tăng dần | 112 | asiahotpot-d | Hotpot Family | 24 | 9 | 1 | 7 |
| 34 | Đỉnh phụ | 128 | campcook-d | Cozy Stew | 9 | 5 | 4 | 14.3 |
| 35 | Nghỉ | 111 | asiahotpot-c | Hotpot Night | 16 | 8 | 2 | 8.4 |
| 36 | Boss | 116 | lunch-e | Korean Feast | 16 | 10 | 7 | 20.2 |

### Chapter 7 · Desk & Journal (Craft) — độ khó TB 10.7

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 37 | Mở đầu | 145 | journal-b | Sticker Book | 30 | 10 | 0 | 6.5 |
| 38 | Làm quen | 144 | journal-a | Nature Specimen Journal | 35 | 10 | 1 | 7.5 |
| 39 | Tăng dần | 90 | desk-b | Sweet Corner | 20 | 8 | 2 | 8.6 |
| 40 | Đỉnh phụ | 91 | desk-c | Calm Workspace | 12 | 11 | 4 | 14.1 |
| 41 | Nghỉ | 89 | desk-a | Cozy Study | 18 | 10 | 3 | 11.6 |
| 42 | Boss | 146 | journal-c | Handmade Kit | 28 | 13 | 3 | 16.1 |

### Chapter 8 · Cafe (Food) — độ khó TB 11.7

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 43 | Mở đầu | 124 | afternoonbreak-d | Mini S'Mores Board | 9 | 5 | 2 | 6.8 |
| 44 | Làm quen | 122 | afternoonbreak-b | Charcuterie Board | 16 | 9 | 2 | 8.9 |
| 45 | Tăng dần | 120 | brunch-d | ColdCut | 12 | 7 | 2 | 11.3 |
| 46 | Đỉnh phụ | 82 | breakfastfam-b | Coffee morning | 6 | 8 | 5 | 14.9 |
| 47 | Nghỉ | 123 | afternoonbreak-c | Matcha Cafe | 4 | 7 | 4 | 12.3 |
| 48 | Boss | 157 | packagedelivery-e | Coffee Takeaway | 12 | 10 | 5 | 15.8 |

### Chapter 9 · Pack & Go (Pack) — độ khó TB 10.3

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 49 | Mở đầu | 166 | travel-a | Makeup Box | 21 | 9 | 0 | 6.8 |
| 50 | Làm quen | 19 | kitpack-c | Tech Kit | 12 | 8 | 2 | 9 |
| 51 | Tăng dần | 20 | kitpack-d | Care Kit | 16 | 8 | 2 | 9.1 |
| 52 | Đỉnh phụ | 23 | travel-c | Summer Trip | 16 | 8 | 4 | 13.4 |
| 53 | Nghỉ | 167 | travel-b | Duck Suitcase | 12 | 10 | 2 | 9.4 |
| 54 | Boss | 24 | travel-d | Long Term travel | 24 | 13 | 3 | 13.8 |

### Chapter 10 · Western Food (Food) — độ khó TB 12.2

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 55 | Mở đầu | 143 | foodinthedish-d | Hearty Steak Dinner | 28 | 9 | 0 | 4.8 |
| 56 | Làm quen | 76 | westernfood-d | Cheese Fondue | 24 | 8 | 2 | 8.6 |
| 57 | Tăng dần | 75 | westernfood-c | Beef Wellington | 16 | 8 | 3 | 11.1 |
| 58 | Đỉnh phụ | 117 | brunch-a | Fish'n Chip | 6 | 7 | 5 | 14.4 |
| 59 | Nghỉ | 73 | westernfood-a | Sizzling Steak | 15 | 7 | 5 | 14.4 |
| 60 | Boss | 74 | westernfood-b | Ratatouille | 6 | 8 | 7 | 20.1 |

### Chapter 11 · Gift Box (Gift) — độ khó TB 10.1

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 61 | Mở đầu | 104 | gift-a | Birthday Gift | 30 | 11 | 0 | 7 |
| 62 | Làm quen | 129 | eventgift-a | Event Gift A | 12 | 7 | 2 | 8 |
| 63 | Tăng dần | 130 | eventgift-b | Event Gift D | 16 | 8 | 2 | 9.1 |
| 64 | Đỉnh phụ | 103 | gift-c | Romantic Present | 25 | 8 | 4 | 13.3 |
| 65 | Nghỉ | 102 | gift-b | Lavender Stationery Box | 25 | 9 | 2 | 9.6 |
| 66 | Boss | 101 | gift-d | Graduation Gift | 20 | 10 | 4 | 13.6 |

### Chapter 12 · Sushi (Food) — độ khó TB 12.6

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 67 | Mở đầu | 69 | sushi-a | Sushi Craft | 11 | 8 | 2 | 8.8 |
| 68 | Làm quen | 54 | lunchbox-b | Cute Onigiri | 12 | 8 | 2 | 8.8 |
| 69 | Tăng dần | 71 | sushi-c | Mise en place | 12 | 7 | 4 | 12.1 |
| 70 | Đỉnh phụ | 72 | sushi-d | Sushi Platter | 6 | 7 | 5 | 15.7 |
| 71 | Nghỉ | 142 | foodinthedish-c | Sushi & Sashimi Platter | 21 | 11 | 3 | 12.1 |
| 72 | Boss | 70 | sushi-b | Leaf Wrap Sushi | 6 | 9 | 6 | 18 |

### Chapter 13 · Garden (Home) — độ khó TB 12

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 73 | Mở đầu | 94 | garden-b | Blooming Corner | 20 | 10 | 0 | 5.6 |
| 74 | Làm quen | 31 | cozycorners-c | Little Greek | 20 | 9 | 0 | 6.7 |
| 75 | Tăng dần | 93 | garden-a | Little Garden | 20 | 9 | 3 | 10.9 |
| 76 | Đỉnh phụ | 161 | petspace-d | Little Pond | 15 | 7 | 6 | 18.6 |
| 77 | Nghỉ | 95 | garden-c | Garden Time | 20 | 10 | 3 | 11.6 |
| 78 | Boss | 96 | garden-d | Flower Stand | 25 | 13 | 4 | 18.8 |

### Chapter 14 · Sweet Box (Food) — độ khó TB 15

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 79 | Mở đầu | 64 | sweetdesert-a | Sunset Sweet | 11 | 7 | 0 | 4 |
| 80 | Làm quen | 15 | sweetbox-c | Cake Box | 6 | 7 | 4 | 12.1 |
| 81 | Tăng dần | 62 | foodinthedish-f | Dessert Box | 29 | 13 | 3 | 16.1 |
| 82 | Đỉnh phụ | 14 | sweetbox-b | Chocolate Workshop | 4 | 9 | 6 | 20 |
| 83 | Nghỉ | 13 | sweetbox-a | Donut Day | 16 | 7 | 5 | 16.4 |
| 84 | Boss | 16 | sweetbox-d | Candy Fest | 24 | 10 | 6 | 21.7 |

### Chapter 15 · Jobs Kit (Pack) — độ khó TB 11.9

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 85 | Mở đầu | 17 | kitpack-a | Sewing Kit | 16 | 8 | 0 | 5.2 |
| 86 | Làm quen | 18 | kitpack-b | Beauty Essentials | 16 | 10 | 1 | 8.2 |
| 87 | Tăng dần | 46 | jobskit-b | Barista Set | 24 | 11 | 1 | 8.6 |
| 88 | Đỉnh phụ | 48 | jobskit-d | Painting set | 24 | 13 | 4 | 18.9 |
| 89 | Nghỉ | 47 | jobskit-c | First Aid Box | 30 | 13 | 2 | 11.1 |
| 90 | Boss | 45 | jobskit-a | Sewing box | 20 | 14 | 4 | 19.4 |

### Chapter 16 · Snack Fiesta (Food) — độ khó TB 13.2

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 91 | Mở đầu | 133 | fastfood-e | Crispy Nuggets | 8 | 5 | 3 | 8.9 |
| 92 | Làm quen | 127 | campcook-c | Crispy Bites | 6 | 6 | 3 | 9.4 |
| 93 | Đỉnh phụ | 136 | fastfood-h | Nacho Fiesta | 12 | 7 | 5 | 15.8 |
| 94 | Nghỉ | 134 | fastfood-f | Cheesy Mac | 6 | 6 | 5 | 15.1 |
| 95 | Boss | 135 | fastfood-g | Burrito Fiesta | 9 | 6 | 5 | 16.8 |
| 96 | Boss | — | (cần làm mới) | Level fastfood mới, 6–7 lần ghép | | | | ~20 |

### Chapter 17 · Cozy Corners & Pets (Home) — độ khó TB 12.3

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 97 | Mở đầu | 158 | petspace-a | Kitty Haven | 20 | 8 | 1 | 6.6 |
| 98 | Làm quen | 29 | cozycorners-a | Around World | 20 | 10 | 0 | 7.3 |
| 99 | Tăng dần | 160 | petspace-c | Puppy Playground | 15 | 9 | 3 | 11.3 |
| 100 | Đỉnh phụ | 92 | desk-d | Gaming Time | 10 | 11 | 5 | 18.4 |
| 101 | Nghỉ | 159 | petspace-b | Hamster Home | 20 | 9 | 3 | 11.6 |
| 102 | Boss | 32 | cozycorners-b | Night Shelf | 14 | 10 | 5 | 18.6 |

### Chapter 18 · Seasons & Festival (Food) — độ khó TB 13.3

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 103 | Mở đầu | 137 | festival-a | Easter Joy | 12 | 6 | 3 | 9.4 |
| 104 | Làm quen | 99 | picnic-g | Autumn Basket | 16 | 9 | 2 | 9.4 |
| 105 | Tăng dần | 139 | festival-c | Christmas Magic | 16 | 8 | 3 | 11.2 |
| 106 | Đỉnh phụ | 100 | picnic-h | Winter Treats | 12 | 9 | 5 | 15.3 |
| 107 | Nghỉ | 138 | festival-b | Thanksgiving Dinner | 12 | 7 | 4 | 12.6 |
| 108 | Boss | 140 | festival-d | Spring Festival | 12 | 10 | 7 | 21.6 |

### Chapter 19 · Event Box (Gift) — độ khó TB 12.6

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 109 | Mở đầu | 67 | eventbox-c | Christmas Present | 30 | 13 | 1 | 9.6 |
| 110 | Làm quen | 132 | eventgift-d | Event Gift B | 30 | 10 | 2 | 10.6 |
| 111 | Tăng dần | 66 | eventbox-b | Celebration gift | 20 | 10 | 3 | 12.1 |
| 112 | Đỉnh phụ | 68 | eventbox-d | Halloween set | 25 | 13 | 4 | 15.6 |
| 113 | Nghỉ | 65 | eventbox-a | Baby box | 30 | 15 | 2 | 12.3 |
| 114 | Boss | 131 | eventgift-c | Event Gift C | 24 | 12 | 3 | 15.6 |

### Chapter 20 · Lunchbox (Food) — độ khó TB 16.2

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 115 | Mở đầu | 53 | lunchbox-a | Japanese Bento | 12 | 5 | 2 | 6.8 |
| 116 | Làm quen | 97 | picnic-e | Spring Bento | 15 | 8 | 3 | 10.9 |
| 117 | Tăng dần | 56 | lunchbox-e | Fried Box | 6 | 5 | 4 | 11.1 |
| 118 | Đỉnh phụ | 148 | lunchbox-d | Fried Rice Box | 8 | 8 | 6 | 19.8 |
| 119 | Nghỉ | 55 | lunchbox-c | Gyoza Feast | 12 | 8 | 4 | 13.5 |
| 120 | Boss | 114 | lunch-c | Bento Lunch Box | 12 | 14 | 12 | 34.9 |

### Chapter 21 · Kitchen Cabinet (Home) — độ khó TB 14.8

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 121 | Mở đầu | 39 | roomcabinet-c | Spice Cabinet | 28 | 13 | 1 | 9.8 |
| 122 | Làm quen | 30 | cozycorners-d | Kitchen Cozy | 13 | 10 | 2 | 11.2 |
| 123 | Tăng dần | 108 | thefridge-d | Kitchen Pantry | 25 | 11 | 2 | 12.2 |
| 124 | Đỉnh phụ | 38 | roomcabinet-b | Kitchen Cupboard | 33 | 14 | 3 | 19.2 |
| 125 | Nghỉ | 40 | roomcabinet-d | Ceramic Tea Set | 24 | 12 | 3 | 16.4 |
| 126 | Boss | 37 | roomcabinet-a | Spice Cabinet | 26 | 14 | 5 | 19.9 |

### Chapter 22 · Breakfast (Food) — độ khó TB 17.1

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 127 | Mở đầu | 63 | foodinthedish-a | Sweet Pancake Breakfast | 20 | 8 | 1 | 6.8 |
| 128 | Làm quen | 119 | brunch-c | Simple Breakfast | 16 | 6 | 3 | 9.4 |
| 129 | Tăng dần | 118 | brunch-b | Oatmeal | 12 | 7 | 4 | 14.1 |
| 130 | Đỉnh phụ | 83 | breakfastfam-c | American Breakfast | 12 | 9 | 8 | 23.1 |
| 131 | Nghỉ | 81 | breakfastfam-a | Sweet Breakfast | 6 | 8 | 8 | 22.7 |
| 132 | Boss | 141 | foodinthedish-b | Brunch Taco Spread | 20 | 18 | 8 | 26.4 |

### Chapter 23 · Drawing Space (Craft) — độ khó TB 17.8

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 133 | Mở đầu | 27 | drawingspace-c | Resin Set | 16 | 2 | 2 | 5.6 |
| 134 | Làm quen | 25 | drawingspace-a | Drawing Set | 16 | 9 | 3 | 12.4 |
| 135 | Tăng dần | 85 | painting-a | Art Picnic Set | 20 | 9 | 3 | 12.5 |
| 136 | Đỉnh phụ | 28 | drawingspace-d | Epoxy Resin Beach | 6 | 10 | 9 | 26.1 |
| 137 | Nghỉ | 87 | painting-c | Little Artist | 6 | 7 | 8 | 22.4 |
| 138 | Boss | 26 | drawingspace-b | Meownalisa | 6 | 9 | 10 | 27.6 |

### Chapter 24 · Tea Break (Food) — độ khó TB 18.7

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 139 | Mở đầu | 121 | afternoonbreak-a | Farmhouse Apple Tea | 12 | 8 | 4 | 12.6 |
| 140 | Làm quen | 61 | lunch-f | Sweet Tea Set | 9 | 10 | 4 | 13.6 |
| 141 | Tăng dần | 50 | teabreak-b | Royal High Tea | 10 | 9 | 5 | 17.7 |
| 142 | Đỉnh phụ | 51 | teabreak-c | Matcha & Croissant | 6 | 11 | 6 | 19 |
| 143 | Nghỉ | 52 | teabreak-d | Mooncake Atelier | 8 | 8 | 6 | 17.9 |
| 144 | Boss | 49 | teabreak-a | Tea Set Outside | 6 | 12 | 11 | 31.1 |

### Chapter 25 · Family Room (Home) — độ khó TB 14.8

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 145 | Mở đầu | 42 | roomcabinet-f | Medical Cabinet | 23 | 12 | 1 | 10.7 |
| 146 | Làm quen | 107 | thefridge-c | Freezer Restock | 20 | 8 | 4 | 12.6 |
| 147 | Tăng dần | 44 | roomcabinet-h | Toy storage cabinet | 24 | 11 | 4 | 14.3 |
| 148 | Đỉnh phụ | 41 | roomcabinet-e | Bathroom Shelves | 19 | 13 | 4 | 16.1 |
| 149 | Nghỉ | 43 | roomcabinet-g | Desk drawers | 25 | 13 | 4 | 15.1 |
| 150 | Boss | 106 | thefridge-b | Side refrigerator | 20 | 12 | 5 | 20.3 |

### Chapter 26 · Fast Food (Food) — độ khó TB 23.2

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 151 | Mở đầu | 78 | fastfood-b | Crispy Chicken Tray | 12 | 9 | 6 | 17.9 |
| 152 | Làm quen | 156 | packagedelivery-d | Food Delivery | 16 | 13 | 6 | 19.7 |
| 153 | Tăng dần | 147 | lunch-a | Fast-Food Combo | 12 | 11 | 7 | 20.6 |
| 154 | Đỉnh phụ | 77 | fastfood-a | Fast Pizza Box | 9 | 11 | 10 | 28.6 |
| 155 | Nghỉ | 79 | fastfood-c | Classic Burger Set | 12 | 8 | 7 | 21.8 |
| 156 | Boss | 80 | fastfood-d | Fresh Taco Plate | 6 | 10 | 11 | 30.3 |

### Chapter 27 · Workshop (Craft) — độ khó TB 26

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 157 | Mở đầu | 60 | workshopspace-d | Ceramic Space | 1 | 7 | 6 | 16.4 |
| 158 | Làm quen | 86 | painting-b | Painting Corner | 9 | 2 | 8 | 20.8 |
| 159 | Tăng dần | 59 | workshopspace-c | Terrarium | 9 | 10 | 9 | 26 |
| 160 | Đỉnh phụ | 88 | painting-d | Dreamy Gallery | 6 | 7 | 12 | 31.1 |
| 161 | Nghỉ | 57 | workshopspace-a | Candle Birthday | 9 | 7 | 11 | 29.1 |
| 162 | Boss | 58 | workshopspace-b | MeowCarpet | 16 | 10 | 12 | 32.8 |

### Chapter 28 · Noodle (Food) — độ khó TB 24.3

| Lv mới | Vai trò | Lv cũ | Stage | Tên | Bảng | Món | Lần ghép | Độ khó |
|---|---|---|---|---|---|---|---|---|
| 163 | Mở đầu | 84 | breakfastfam-d | Ramen Bowl | 16 | 7 | 4 | 12.1 |
| 164 | Làm quen | 113 | lunch-b | Italian Spaghetti | 10 | 9 | 6 | 17.6 |
| 165 | Tăng dần | 152 | noodle-d | Spicy Noodles | 12 | 10 | 8 | 24.8 |
| 166 | Đỉnh phụ | 150 | noodle-b | Cozy Lasagna | 6 | 10 | 12 | 30.8 |
| 167 | Nghỉ | 149 | noodle-a | Pasta Love | 9 | 11 | 11 | 29.4 |
| 168 | Boss | 151 | noodle-c | Cozy Ramen | 9 | 11 | 11 | 31.3 |
