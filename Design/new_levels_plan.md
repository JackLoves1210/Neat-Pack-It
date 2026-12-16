# Kế hoạch 14 level mới để đủ 6 level mỗi chương (2026-12-16)

Kế hoạch này làm sau khi gộp chương (xem `chapter_merge_plan.md`). Có 8 chương còn thiếu, tổng 14 level.

**Số file:** dùng tiếp từ `level_180` đến `level_193`. Số 172–179 đã có người dùng.

**stageId:** đặt tiếp theo chữ cái của chương, ví dụ `cozycorners-e`.

**Độ khó:** mỗi level mới lấp khoảng trống trong đường độ khó của chương. Sau khi chèn, xếp lại thứ tự level theo độ khó.

## Bảng tổng

| # | Chương | Level mới | File | d mục tiêu | Chèn vào khoảng |
|---|---|---|---|---|---|
| 1 | 10 Cozy Corners | Reading Nook | 180 | ~14 | 11.2 → 18.6 |
| 2 | 10 Cozy Corners | Vinyl Corner | 181 | ~21 | sau 18.6 |
| 3 | 11 Lunchbox | Sandwich Box | 182 | ~16 | 13.5 → 19.8 |
| 4 | 12 Farm Product | Orchard Juice Crate | 183 | ~17 | sau 14.5 |
| 5 | 12 Farm Product | Mill & Bakery | 184 | ~20 | cuối chương |
| 6 | 14 Sushi | Nigiri Counter | 185 | ~20 | sau 18 |
| 7 | 14 Sushi | Chirashi Bowl | 186 | ~23 | cuối chương |
| 8 | 15 Garden | Herb Planter | 187 | ~14 | 11.6 → 18.8 |
| 9 | 15 Garden | Greenhouse Shelf | 188 | ~22 | cuối chương |
| 10 | 18 Western Food | Roast Chicken Dinner | 189 | ~17 | 14.4 → 20.1 |
| 11 | 18 Western Food | Mushroom Risotto | 190 | ~23 | cuối chương |
| 12 | 20 Jobs Kit | Mechanic Toolbox | 191 | ~14 | 11.1 → 18.9 |
| 13 | 20 Jobs Kit | Photographer Bag | 192 | ~22 | cuối chương |
| 14 | 30 Noodle | Udon Bowl | 193 | ~18 | 12.1 → 24.8 |

## Ý tưởng từng level

Đây là gợi ý ban đầu. Khi làm từng level sẽ chốt món, kích thước và công thức, rồi chạy simfast.

Quy ước công thức: "A → B ⇒ C" nghĩa là kéo A thả lên B để được C. Mỗi level nên có ít nhất 2 kiểu cơ chế, không chỉ dùng dao cắt.

Ghi chú về chữ trong cột "Gợi ý cơ chế":
- **dụng cụ ×n**: món dùng được n lần, có `usableTimes`.
- **thiết bị khoá**: món đứng yên, có `locked`.
- **thùng rác**: món cần bỏ đi, có `trash`.
- **chuỗi**: kết quả của công thức này là nguyên liệu của công thức sau.

### Chương 10 Cozy Corners (kệ treo tường, ấm cúng)

Các level cũ ghép đồ trang trí lên kệ.

**Reading Nook (~14)**
- Khung: kệ treo tường hình chữ thập, giống các level cũ của chương (user chọn demo bản 1).
- Món: chồng sách đổ (ghép 2 nửa thành chồng sách gọn), kẹp sách, nến, cây xương rồng, đèn đọc sách.
- Gợi ý cơ chế:
  - Hai nửa chồng sách: công thức hai chiều.
  - Diêm → nến ⇒ nến sáng: diêm là dụng cụ ×2, thắp nến và đèn dầu.
  - Vỏ hộp nến bỏ vào thùng rác.

**Vinyl Corner (~21)**
- Khung: kệ vuông, có máy quay đĩa.
- Món: vỏ đĩa than, đĩa than, máy quay đĩa (thiết bị khoá), loa nhỏ, dây đèn.
- Gợi ý cơ chế:
  - Đĩa → vỏ đĩa ⇒ đĩa trong vỏ (chuỗi 2 bước với 2 màu đĩa).
  - Đĩa → máy quay ⇒ máy đang phát.
  - Dây đèn → lọ thuỷ tinh. Tránh lặp lọ đèn đom đóm của Night Shelf: đổi sang dây đèn quấn khung ảnh không người (tranh phong cảnh).

### Chương 11 Lunchbox

**Sandwich Box (~16)**
- Khung: hộp cơm 2 ngăn.
- Món: ổ bánh mì sandwich, xà lách, cà chua, phô mai, trứng.
- Gợi ý cơ chế:
  - Dao ×3 cắt bánh mì, cà chua, trứng.
  - Chuỗi xếp lớp: bánh → xà lách → phô mai → nắp bánh.
  - Máy nướng bánh (thiết bị khoá) cho lát bánh.
  - Khác với các level Nhật trong chương.

### Chương 12 Farm Product (nông sản trong thùng gỗ)

**Orchard Juice Crate (~17)**
- Khung: thùng gỗ.
- Món: táo, lê, giỏ, chai rỗng, máy ép (thiết bị khoá ×2).
- Gợi ý cơ chế:
  - Táo → máy ép ⇒ nước táo.
  - Lê → máy ép ⇒ nước lê.
  - Nước → chai rỗng ⇒ chai nước.
  - Táo lẻ → giỏ ⇒ giỏ táo.
  - Lõi táo bỏ vào thùng rác.

**Mill & Bakery (~20)**
- Khung: thùng gỗ.
- Món: bó lúa mì, cối xay (thiết bị khoá), bao bột, trứng, bơ, khay nướng.
- Chuỗi dài:
  - Lúa → cối xay ⇒ bao bột.
  - Bột → tô ⇒ tô bột.
  - Trứng → tô bột ⇒ bột nhào.
  - Bột nhào → khay ⇒ ổ bánh mộc.
- Tránh lặp các level bánh của chương Sweet Box: giữ là bánh mì nông trại.

### Chương 14 Sushi

**Nigiri Counter (~20)**
- Khung: thớt gỗ dài.
- Món: phi lê cá ngừ, phi lê cá hồi, tôm, cơm, wasabi.
- Gợi ý cơ chế:
  - Dao Nhật ×3 cắt cá.
  - Lát cá → nắm cơm ⇒ nigiri.
  - Tôm cần luộc qua nồi (thiết bị khoá) trước.
- Dùng lại art dao, cơm, wasabi của chương Sushi.

**Chirashi Bowl (~23)**
- Khung: khay sơn mài đỏ.
- Món: tô cơm giấm, các lát cá, trứng cuộn, dưa leo, trứng cá.
- Chuỗi phủ tô nhiều bước (giống kiểu Ratatouille, nhưng ít nhánh hơn). Dao ×2.

### Chương 15 Garden

**Herb Planter (~14)**
- Khung: bồn cây dài trên bậu cửa.
- Món: túi hạt húng quế, túi hạt bạc hà, chậu đất, xẻng nhỏ, bình tưới (dụng cụ ×2), bảng tên.
- Gợi ý cơ chế:
  - Xẻng → bao đất ⇒ chậu đất.
  - Hạt → chậu ⇒ chậu gieo.
  - Bình tưới → chậu gieo ⇒ chậu mầm.

**Greenhouse Shelf (~22)**
- Khung: kệ nhà kính 2 tầng.
- Món: cây non, chậu lớn, giàn leo, cà chua bi, đèn trồng cây (thiết bị khoá).
- Gợi ý cơ chế:
  - Chuỗi trồng, cắm giàn, đèn.
  - Kéo cắt tỉa ×2. Cành tỉa bỏ vào thùng rác.

### Chương 18 Western Food

**Roast Chicken Dinner (~17)**
- Khung: khay đá đen.
- Món: gà nguyên con, hương thảo, chanh, khoai tây, cà rốt, lò nướng (thiết bị khoá).
- Gợi ý cơ chế:
  - Chanh → gà ⇒ gà nhồi chanh.
  - Hương thảo → gà ⇒ gà ướp.
  - Gà ướp → lò ⇒ gà quay.
  - Dao ×2 cắt khoai và cà rốt.

**Mushroom Risotto (~23)**
- Khung: bàn gỗ.
- Món: nồi gang (thiết bị khoá), gạo arborio, nấm, hành, bơ, phô mai parmesan, bào phô mai (dụng cụ).
- Chuỗi nồi nhiều bước. Bào → phô mai ⇒ phô mai bào. Phô mai bào cho vào cuối.

### Chương 20 Jobs Kit (hộp dụng cụ nghề)

**Mechanic Toolbox (~14)**
- Khung: hộp đồ nghề kim loại 2 tầng.
- Món: cờ lê, tua vít, hộp ốc vít, bánh răng, can dầu.
- Gợi ý cơ chế:
  - Ốc → hộp ốc thiếu ⇒ hộp ốc đầy.
  - Hai nửa bộ cờ lê ghép hai chiều.
  - Can dầu (dụng cụ ×2) → bánh răng ⇒ bánh răng tra dầu.

**Photographer Bag (~22)**
- Khung: túi máy ảnh có ngăn chia.
- Món: thân máy, ống kính, nắp ống kính, cuộn phim, pin, khăn lau, chân máy gấp.
- Gợi ý cơ chế:
  - Ống kính → thân máy ⇒ máy hoàn chỉnh.
  - Phim → máy ⇒ máy có phim.
  - Pin → sạc (thiết bị khoá).
  - Khăn lau (dụng cụ ×2) lau ống kính.
  - Vỏ hộp phim bỏ vào thùng rác.

### Chương 30 Noodle

**Udon Bowl (~18)**
- Khung: khay tre.
- Món: tô udon, nồi nước dùng (thiết bị khoá), mì udon, chả cá, hành lá, tempura tôm.
- Gợi ý cơ chế:
  - Dao ×2 cắt hành và chả cá.
  - Mì → nồi ⇒ mì chín.
  - Mì chín → tô ⇒ tô mì.
  - Tô mì nhận topping theo chuỗi.
- Chương có Ramen Bowl ở d 12.1 rồi tới 24.8. Level này lấp khoảng giữa.
- Tránh giống Ramen: không dùng thịt xá xíu hay trứng.

## Quy trình mỗi level

Làm theo `HANDOFF.md`:

1. **GD:**
   - Viết `level_###.json`, gồm board, khay, món, công thức và lời giải.
   - Chạy `simfast` để kiểm thắng được và không có đường tắt.
   - Lưu `Tools/solutions/sol_###.txt` và bake.
   - Thêm vào `chapters.json`.
   - Thêm `LayoutOverride`.
   - Ghi `merge_book.md`.
2. **Art:**
   - Vẽ món theo tên `ten_WxH`, 240 px mỗi ô.
   - Vẽ khung chứa (`2_khung_chua`) và background.
   - Đặt vào thư mục art của chương.
   - Tận dụng art sẵn có của chương (dao, chén, cơm…) để giữ đồng bộ.
3. **Dev:**
   - Không ở Play mode thì Build Game.
   - Chạy bot level mới.
   - Chụp ảnh trong game.
4. **User:** chơi thử và duyệt.

Bản nháp level để ngoài `Assets/` cho tới khi được thêm vào `chapters.json`.

## Thứ tự làm đề xuất

Làm theo đợt, mỗi đợt 1–2 chương. Ưu tiên chương đứng trước vì người chơi gặp sớm hơn.

| Đợt | Chương |
|---|---|
| 1 | 10 Cozy Corners, 11 Lunchbox (3 level) |
| 2 | 12 Farm Product, 14 Sushi (4 level) |
| 3 | 15 Garden, 18 Western Food (4 level) |
| 4 | 20 Jobs Kit, 30 Noodle (3 level) |

## Phân máy

Theo quy ước hiện tại, máy ở nhà (`levels/B`) chỉ làm Chapter 5. Cần user chốt máy nào làm chương nào. Ví dụ: máy ở nhà làm đợt 1–2, máy công ty làm đợt 3–4.

Mỗi máy chỉ sửa phần chương của mình trong `chapters.json`, `merge_book.md` và `GameBuilder.Layouts.*.cs`, để giảm xung đột khi gộp code.

## Rủi ro

- **Art chưa đồng bộ:** các chương 10–20 dùng art gốc chưa reskin Neat Pack. Level mới vẽ theo Neat Pack sẽ lệch style với level cũ trong chương. Nên quyết định: vẽ theo style cũ, hoặc reskin cả chương luôn.
- **Trùng chủ đề:** đã tránh Picnic, Tea, Gift. Khi chốt món, cần chạy lại kiểm trùng món (Jaccard) với các chương khác.
