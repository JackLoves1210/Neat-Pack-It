# Chương 14 · Sushi — kế hoạch reskin + công thức

Thứ tự (chapters.json): Level 79 level_069 Sushi Craft · 80 level_071 Mise en place · 81 level_072 Sushi Platter · 82 level_070 Leaf Wrap Sushi · 83, 84: 2 level mới (chương đang thiếu 2).
Art cả 4 level là art gốc (commit đầu 8e989cff, kiểu tả thực) → vẽ lại TOÀN BỘ theo style Chương 1, đổi thiết kế. Đồ ăn không mặt (như Ch11, Ch12).

## Level 79 · L069 sushi-a · Sushi Craft (6 ghép, người dùng duyệt 2026-12-17)
- Bản cũ: khay 4x3 khuyết 1 góc (11 ô), 5 công thức nhưng bot chỉ cần 2 ghép (dư 1 ô, bỏ qua được giấm, vừng, wasabi).
- Khay 4x3 đủ 12 ô, khít. Chuỗi cơm 4 bước với nồi cơm KHÓA: gạo → nồi ⇒ nồi có gạo; nước ⇒ khay cơm; giấm ⇒ cơm giấm; vừng ⇒ cơm vừng. Wasabi → bàn mài ⇒ đĩa wasabi. Mới: hũ nước tương → đĩa chấm trống ⇒ đĩa nước tương. Không ghép: hộp trứng cá hồi, đũa trên gác (mới), mành cuộn (mới), đĩa gừng hồng (mới).
- Khay 6x4. Thời gian 165 s (7 đặt, 6 ghép: 154 → 165). Art: vẽ lại toàn bộ + 6 món mới.

## Level 80 · L071 sushi-c · Mise en place (6 ghép, người dùng duyệt 2026-12-17)
- Bản cũ: khay 4x3, 4 ghép, dư 1 ô; món sống tả thực (nhím biển, bạch tuộc, lươn + bếp than, caviar) → bỏ hết.
- Thớt gỗ dài 5x2 đủ 10 ô, khít. Dao bếp dùng 3 lần: dưa leo ⇒ bát dưa leo thái que; khúc cá hồi ⇒ đĩa cá hồi lát; quả bơ ⇒ bát bơ thái. Bát trứng → chảo tamago KHÓA ⇒ chảo trứng cuộn → đĩa dài ⇒ đĩa trứng cuộn. Quạt giấy (1 lần) → thùng cơm nóng ⇒ thùng cơm nguội.
- Khay 6x4. Thời gian 150 s (6 đặt, 6 ghép: 148 → 150). Art: vẽ lại toàn bộ, đồ ăn không mặt.
- Level 81 (L072) bản cũ dùng lươn/bạch tuộc/trứng nhím từ level này → khi làm L81 đổi recipe theo món mới.

## Level 81 · L072 sushi-d · Sushi Platter (8 ghép, người dùng duyệt 2026-12-17)
- Bản cũ: thuyền gỗ 3 ô 1x2, 5 ghép (dao cắt lươn, bạch tuộc; đặt lên cơm). Bỏ hết lươn/bạch tuộc/nhím biển.
- Thớt geta 3x2 + đĩa gốm 2x2 = 10 ô, khít. 3 viên cơm: 2 lát cá hồi ⇒ 2 nigiri cá hồi; lát trứng cuộn ⇒ nigiri trứng, + dải rong ⇒ buộc rong. Maki: bát cơm → tấm rong ⇒ rong phủ cơm; + dưa leo ⇒ cuộn; mành tre (1 lần) ⇒ cây maki; dao (1 lần) ⇒ đĩa maki khoanh. Không ghép: đĩa gừng, đĩa wasabi.
- Khay 6x4. Thời gian 180 s (6 đặt, 8 ghép: 172 → 180). Art: vẽ lại toàn bộ.

## Level 82 · L070 sushi-b · Leaf Wrap Sushi (10 ghép, người dùng duyệt 2026-12-17)
- Bản cũ: bàn gỗ 3x2, 10 công thức (1 không dùng được), bot chỉ 6 ghép, dao còn lượt phải đặt lên bảng; tên "gói lá" mà không có món gói lá.
- Hộp gỗ lót lá trúc 4x2 = 8 ô, khít. Sushi gói lá: cá hồi → viên cơm ⇒ + lá hồng ⇒ sushi lá hồng; tôm → viên cơm ⇒ + lá trúc ⇒ sushi lá trúc. Temaki: bát cơm → rong vuông ⇒ rong cơm (x2); + bơ / + dưa leo; → ống tre ⇒ ống tre cắm temaki (1x2). Không ghép: đĩa gừng, đĩa wasabi.
- Khay 6x4. Thời gian 210 s (6 đặt, 10 ghép: 196 → 210). Art: vẽ lại toàn bộ.

## Level 83 · L185 sushi-e · Nigiri Counter (level mới, 12 ghép, người dùng duyệt 2026-12-17)
- Theo planned_levels.json và ảnh demo Design/ref/plan_demo/L185_sushi-e.png. Art mới trong 99_ngoai_lineup/L185_sushi-e/.
- Quầy gỗ hinoki: Grid_1 4x2 (8 nigiri) + Grid_2 1x2 (wasabi, gừng) = 10 ô, khít. Dao Nhật x3 cắt khối cá ngừ / cá hồi / cá tráp, mỗi khối ra 2 lát. Rổ tôm sống → nồi nước sôi KHÓA ⇒ 2 tôm luộc. 8 lát/tôm → 8 nắm cơm ⇒ 8 nigiri.
- Không dùng trứng cuộn (để cho Level 84 Chirashi). Khay 6x4 (23 ô). Thời gian 255 s (10 đặt, 12 ghép: 244 → 255).

## Level 84 · L186 sushi-f · Chirashi Bowl (level mới, cuối chương, 12 ghép, người dùng duyệt 2026-12-18)
- Theo planned_levels.json và ảnh demo Design/ref/plan_demo/L186_sushi-f.png. Art mới trong 99_ngoai_lineup/L186_sushi-f/.
- Khay sơn mài đỏ pastel: Grid_1 3x3 (tô) + Grid_2 1x3 (món phụ) = 12 ô, khít. Khay 7x6.
- Chuẩn bị: giấm → thùng cơm nóng ⇒ cơm giấm; dao x2 cắt khối cá ngừ, cuộn trứng. Phủ tô tuần tự 7 bước: cơm giấm → tô gốm ⇒ tô cơm; + cá ngừ, cá hồi, trứng, dưa leo, lá tía tô, trứng cá ⇒ tô chirashi. Món phụ: miso → bát nước dùng ⇒ súp miso; gói trà → chén nước nóng ⇒ trà xanh; đĩa gừng-wasabi không ghép.
- Thời gian 210 s (4 đặt, 12 ghép: 208 → 210). Chương 14 đủ 6 level (missing 0).
