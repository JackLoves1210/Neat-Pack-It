# Chương 19 · Picnic Seasons — kế hoạch làm lại

Thứ tự (chapters.json): Level 107 level_009 Patio Grill Out · 108 level_010 Whole Roast BBQ · 109 level_099 Autumn Basket · 110 level_097 Spring Bento · 111 level_100 Winter Treats · 112 level_098 Summer Picnic.
Đồ ăn không vẽ mặt. Không chữ, không nhãn hiệu, không rượu bia. Tránh lặp Chương 18 (steak, bắp bơ paprika, khoai chiên).

## Level 107 · L009 grill-a · Patio Grill Out (10 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: vỉ nướng 4x3 = 12 ô, chỉ 1 ghép (ngô cắt → que xiên), 5 món đặt thẳng; art gốc → vẽ lại toàn bộ.
- Vỉ nướng than tròn ngoài sân, lòng vỉ Grid_1 3x3 = 9 ô, khít. Level đầu chương: luật đơn giản, chuỗi ngắn.
- Khay 5x5: 2 que xiên rỗng 3x1, xúc xích 2x1, bánh mì hot dog 2x1, thịt viên, ớt chuông khoanh, hành tây, tôm, dứa miếng, chổi quét sốt BBQ (dùng 2 lần), kẹo marshmallow, bánh quy giòn, thanh sô-cô-la (19 ô).
- 10 ghép:
  - Xiên thịt (3): thịt viên → que ⇒ xiên 1 món; ớt chuông → ⇒ 2 món; hành tây → ⇒ xiên thịt đủ.
  - Xiên tôm (2): tôm → que ⇒ xiên tôm; dứa → ⇒ xiên tôm dứa.
  - Chổi sốt (2): chổi → xiên thịt đủ ⇒ xiên thịt bóng sốt (+chổi); chổi → xiên tôm dứa ⇒ xiên tôm bóng sốt (chổi hết lượt).
  - Hot dog: xúc xích → bánh mì ⇒ hot dog.
  - S'mores (2): marshmallow → bánh quy ⇒ bánh quy kẹo; sô-cô-la → ⇒ s'mores.
- Lên bảng: xiên thịt 3 | xiên tôm 3 | hot dog 2 + s'mores 1 = 9/9. Solver thử: thắng 14 bước, 10 ghép.
- Thời gian 195 s (4 đặt, 10 ghép: 184 → 195).
- Art: nền sân sau mùa hè (hàng rào gỗ trắng, dây đèn bóng tròn, bãi cỏ, ô che nắng). Trang trí: bình nước chanh, ghế xếp gỗ nhỏ. Ending + ảnh thắng thật (8_anh_thang_that) vẽ lại. Món ăn không mặt.

## Level 108 · L010 grill-b · Whole Roast BBQ (11 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: vỉ 4x4 = 16 ô, 4 ghép (sốt → gà, bơ → khoai, xúc xích ↔ que, thịt bò ↔ que), lại có xiên trùng Level 107; art gốc → vẽ lại toàn bộ.
- Lò nướng thùng (barrel grill) có kệ bên: Grid_1 4x2 (vỉ nướng) + Grid_2 2x1 (kệ gỗ bên hông) = 10 ô, khít. Không xiên, không steak/bắp/khoai (đã có ở Level 105, 107).
- Khay 5x5: gà nguyên con sống 2x2, giỏ nướng rau rỗng 2x2, hũ gia vị xoa, lát chanh, bó thảo mộc, hũ mật ong (dùng 3 lần), nấm, bí ngòi khoanh, cà chua bi, 2 quả đào bổ đôi, 2 viên kem vani (20 ô).
- 11 ghép:
  - Gà quay (4): gia vị → gà ⇒ gà ướp; chanh → ⇒ gà nhồi chanh; thảo mộc → ⇒ gà nhồi thảo mộc; mật ong → ⇒ gà quay bóng mật (+mật ong).
  - Giỏ rau (3): nấm → giỏ rỗng ⇒ giỏ nấm; bí ngòi → ⇒ giỏ 2 món; cà chua bi → ⇒ giỏ rau nướng đủ.
  - Đào nướng (2 × 2): mật ong → đào ⇒ đào nướng mật (+mật ong; hết lượt sau lần 3); kem vani → ⇒ đào nướng kem.
- Lên bảng: gà quay 4 + giỏ rau 4 (vỉ) | 2 đĩa đào kem (kệ bên) = 10/10. Solver thử: thắng 15 bước, 11 ghép.
- Thời gian 210 s (4 đặt, 11 ghép: 196 → 210).
- Art: nền vườn sau nhà chiều tà (bàn gỗ dài, cây táo, đèn lồng giấy, chậu cây), khác sân hàng rào trắng Level 107. Trang trí: thùng đá có dưa hấu (không chữ), khăn caro gấp. Ending + ảnh thắng thật (8_anh_thang_that) vẽ lại. Món ăn không mặt.

## Level 109 · L099 picnic-g · Autumn Basket (11 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: giỏ 4x4 = 16 ô, 6 ghép (dao cắt bánh mì, lò khoá nướng cupcake, kem vani / dâu theo thứ tự tuỳ ý), bánh sừng bò hình chữ L đặt thẳng; art gốc → vẽ lại toàn bộ.
- Giỏ mây dã ngoại mùa thu mở nắp, 3 ngăn: Grid_1 3x2 (ngăn lớn) + Grid_2 2x2 (ngăn vuông) + Grid_3 2x1 (túi trước) = 12 ô, khít. Không lò, không dao.
- Khay 6x5: vỏ bánh tart rỗng 2x2, bình giữ nhiệt rỗng 1x2, hũ thuỷ tinh rỗng 1x2, que gỗ 1x2, 2 lát bánh mì gối 2x1, bột ca cao, ca sữa nóng, thanh quế, 2 bát bí đỏ nghiền, bình kem tươi (dùng 2 lần), lát phô mai, táo cắt lát, quả táo đỏ, chén caramel (23 ô).
- 11 ghép:
  - Ca cao (3): bột ca cao → bình rỗng ⇒ bình ca cao; sữa nóng → ⇒ bình ca cao sữa; quế → ⇒ bình ca cao quế.
  - Bí đỏ (2): bí nghiền → hũ ⇒ hũ súp bí; bí nghiền → vỏ tart ⇒ bánh tart bí.
  - Kem tươi (2): kem → hũ súp ⇒ súp bí kem (+kem); kem → tart ⇒ tart bí kem (kem hết lượt).
  - Sandwich (2): phô mai → bánh mì ⇒ sandwich phô mai; táo lát → ⇒ sandwich táo phô mai.
  - Táo caramel (2): táo → que gỗ ⇒ táo cắm que; caramel → ⇒ táo bọc caramel.
- Lên bảng: tart bí 4 + bình ca cao 2 (ngăn lớn) | súp bí 2 + táo caramel 2 (ngăn vuông) | sandwich 2 (túi trước) = 12/12. Solver thử: thắng 16 bước, 11 ghép.
- Thời gian 210 s (5 đặt, 11 ghép: 202 → 210).
- Art: nền rừng mùa thu (cây phong lá đỏ cam, thảm lá rơi, khăn trải caro nâu). Trang trí: giỏ táo nhỏ, quả bí ngô trang trí. Khung giỏ có phần nắp/viền trước (_top) nếu cần. Ending vẽ lại. Món ăn không mặt.

## Level 110 · L097 picnic-e · Spring Bento (11 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: giỏ kiểu Nhật 5x3 = 15 ô, 6 ghép (chày giã mochi → dao → găng tay nặn → hộp mochi, que → dango, rong biển → cơm nắm); art gốc → vẽ lại toàn bộ.
- Hộp jubako 2 tầng mở ra đặt cạnh nhau dưới gốc anh đào: Grid_1 3x2 (tầng trái) + Grid_2 3x2 (tầng phải) = 12 ô, khít. Tránh trùng Chương 11 (cơm nắm, trứng cuộn, xúc xích bạch tuộc) và mochi Chương 16.
- Khay 6x5: hộp salad có lá xà lách 2x2, que xiên tre 3x1, bánh mì sữa mềm 2x1, củ cà rốt 1x2, quả dưa leo 1x2, chai sữa rỗng 1x2, viên dango hồng / trắng / xanh, chén kem tươi, quả dâu tây, khuôn cắt hình hoa (dùng 2 lần), chén dâu nghiền, viên đá, cốc thạch dâu (24 ô).
- 11 ghép:
  - Dango 3 màu (3): viên hồng → que ⇒ que 1 viên; viên trắng → ⇒ 2 viên; viên xanh → ⇒ dango ngắm hoa.
  - Sando dâu (2): kem tươi → bánh mì ⇒ bánh mì phết kem; dâu → ⇒ sando dâu kem.
  - Khuôn hoa (2): khuôn → cà rốt ⇒ cà rốt hình hoa (+khuôn); khuôn → dưa leo ⇒ dưa leo hình hoa (khuôn hết lượt).
  - Salad (2): cà rốt hoa → hộp salad ⇒ salad 1 màu; dưa leo hoa → ⇒ salad hoa đủ.
  - Sữa dâu (2): dâu nghiền → chai sữa ⇒ sữa dâu; đá → ⇒ sữa dâu đá.
- Lên bảng: salad 4 + sữa dâu 2 (tầng trái) | dango 3 + sando 2 + thạch dâu 1 (tầng phải) = 12/12. Solver thử: thắng 16 bước, 11 ghép.
- Thời gian 210 s (5 đặt, 11 ghép: 202 → 210).
- Art: nền công viên mùa xuân (cây anh đào nở, tấm thảm picnic xanh nhạt, cánh hoa bay). Trang trí: đèn lồng giấy tròn, giỏ hoa tulip nhỏ. Ending vẽ lại (13 file, chỉ L097 dùng → giữ 5, xoá phần còn lại). Món ăn không mặt (kể cả dango).

## Level 111 · L100 picnic-h · Winter Treats (11 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: giỏ 4x3 = 12 ô, 5 ghép (cối xay cà phê + chảo khoá rang cà phê, bánh su kem bơm nhân, churros rắc đường); art gốc → vẽ lại toàn bộ.
- Xe trượt tuyết gỗ chở đồ dã ngoại mùa đông, 2 ngăn: Grid_1 4x2 (thùng lớn) + Grid_2 2x2 (giỏ nhỏ phía sau) = 12 ô, khít. Tránh trùng: ca cao/bình giữ nhiệt (L109), dango/sữa dâu (L110), s'more (L107), nhà bánh gừng (Christmas Magic).
- Khay 6x5: bếp than nhỏ 2x2 (KHOÁ, dùng 2 lần), hộp bánh quy rỗng 2x2, củ khoai lang 2x1, bát gốm 2x1, phễu giấy 1x2, ấm trà rỗng 1x2, hạt dẻ sống, giấy bạc, miếng bơ, lát gừng, lát chanh, bánh quy bơ, đường bột, quả quýt, lá bạc hà (23 ô).
- 11 ghép:
  - Hạt dẻ rang (2): hạt dẻ sống → bếp than ⇒ hạt dẻ rang (bếp giữ lại); hạt dẻ rang → phễu giấy ⇒ phễu hạt dẻ nóng.
  - Khoai lang nướng (3): giấy bạc → khoai ⇒ khoai bọc bạc; khoai bọc bạc → bếp than ⇒ khoai nướng (bếp hết lượt); bơ → ⇒ khoai nướng bơ.
  - Trà gừng chanh (2): gừng → ấm ⇒ ấm trà gừng; chanh → ⇒ ấm trà gừng chanh.
  - Hộp bánh quy (2): bánh quy → hộp ⇒ hộp bánh quy; đường bột → ⇒ bánh quy rắc đường tuyết.
  - Bát quýt (2): quýt → bát ⇒ bát quýt bóc vỏ; lá bạc hà → ⇒ bát quýt bạc hà.
- Phải rang hạt dẻ trước mới cho vào phễu; khoai phải bọc bạc mới nướng được.
- Lên bảng: khoai bơ 2 + hộp bánh quy 4 + bát quýt 2 (thùng lớn) | phễu hạt dẻ 2 + ấm trà 2 (giỏ nhỏ) = 12/12. Solver thử: thắng 16 bước, 11 ghép.
- Thời gian 210 s (5 đặt, 11 ghép: 202 → 210).
- Art: nền đồi tuyết (thông phủ tuyết, bông tuyết rơi, hàng rào gỗ). Trang trí: người tuyết nhỏ, đôi găng len. Ending vẽ lại (15 file, giữ 5, xoá phần còn lại sau khi kiểm GUID). Món ăn không mặt; không chữ, không nhãn.

## Level 112 · L098 picnic-f · Summer Picnic (11 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: giỏ 4x3 = 12 ô, 10 công thức nhưng chỉ ~5 ghép (bột mì → bơ → máy đánh → khay → lò nướng; nước chanh đường); art gốc → vẽ lại toàn bộ.
- Thùng giữ lạnh mở nắp đứng dọc, lòng 3x4 = 12 ô, khít. Tránh trùng: nước chanh (bản cũ), bánh mì/sandwich (Ch16–18), kem dâu (L110 sữa dâu chỉ là đồ uống).
- Khay 7x5: thùng đá nhỏ 2x2 (KHOÁ, dùng 2 lần), quả dưa hấu 2x2, khay tre 2x2, khuôn kem que rỗng 2x2, dao 1x2 (dùng 2 lần), bình thuỷ tinh 1x2, que xiên 1x2, quả đào, nước ép dâu, que gỗ, nho, miếng dứa, lá bạc hà (27 ô).
- 11 ghép:
  - Dưa hấu (3): dao → dưa hấu ⇒ dưa cắt miếng (dao giữ lại); dưa miếng → khay tre ⇒ khay dưa; bạc hà → ⇒ khay dưa bạc hà.
  - Trà đào (3): dao → đào ⇒ đào lát (dao hết lượt); đào lát → bình ⇒ bình trà đào; bình → thùng đá ⇒ bình trà đào mát (thùng giữ lại).
  - Kem que (3): nước dâu → khuôn ⇒ khuôn có nước; que gỗ → ⇒ khuôn cắm que; khuôn → thùng đá ⇒ khuôn kem que dâu đông (thùng hết lượt).
  - Xiên trái cây (2): nho → que xiên ⇒ xiên nho; dứa → ⇒ xiên trái cây.
- Phải cắt đào trước khi vào bình; trà và kem đều phải qua thùng đá, mà thùng chỉ dùng 2 lần.
- Lên bảng: khay dưa 2x2 + khuôn kem 2x2 (cột trái) | bình trà 1x2 + xiên 1x2 (cột phải) = 12/12. Solver thử: thắng 15 bước, 11 ghép.
- Khi cài: đổi id quả đào thành quadao_1x1 (bản thử tạm dùng dao1_1x1, dễ nhầm với dao).
- Thời gian 210 s (4 đặt, 11 ghép: 196 → 210).
- Art: khung thùng giữ lạnh đứng dọc (3x4 ô 240 px). Nền bãi cỏ mùa hè ven hồ (nắng, ô dù, hoa cúc). Trang trí: ô dù sọc, kính râm. Ending: 8 file, vẽ lại 5, xoá 3 sau khi kiểm GUID. Món ăn không mặt; không chữ, không nhãn.
