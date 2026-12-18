# Chương 17 · Room Cabinet — kế hoạch làm lại

Thứ tự (chapters.json): Level 97 level_039 Spice Cabinet · 98 level_042 Medical Cabinet · 99 level_044 Toy storage cabinet · 100 level_043 Desk drawers · 101 level_041 Bathroom Shelves · 102 level_038 Kitchen Cupboard.
Đồ ăn không vẽ mặt. Không chữ, không nhãn hiệu (lọ gia vị phân biệt bằng màu và hình bên trong, không ghi tên).

## Level 97 · L039 roomcabinet-c · Spice Cabinet (11 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: 2 kệ 6x3 + 6x2 (tắt 2 ô) = 28 ô, chỉ 4 ghép (máy xay → ớt khô, bột ớt → lọ, hương thảo → lọ, nắp → chai tương ớt), phần lớn đồ đặt thẳng; art gốc → vẽ lại toàn bộ.
- Tủ gia vị gỗ treo tường hai tầng: Grid_1 4x2 (tầng trên) + Grid_2 4x2 (tầng dưới) = 16 ô, khít. Không dùng thiết bị khoá (Chương 16 đã dùng lò 3 lần).
- Khay 7x6: cối đá 2x2 (dùng 2 lần), 4 lọ thuỷ tinh rỗng 1x2, kéo bếp 1x2 (dùng 2 lần), bó hương thảo tươi 1x2, chai rỗng 1x2, chai dầu ô liu 1x2, giỏ hành tím 2x1, ớt khô, hạt tiêu, túi quế thanh, ớt tươi, củ tỏi, nắp chai, hộp muối, hũ đường (tổng 30 ô).
- 11 ghép:
  - Cối: cối → ớt khô ⇒ bột ớt (+cối); cối → hạt tiêu ⇒ bột tiêu (cối hết lượt).
  - Kéo: kéo → bó hương thảo ⇒ hương thảo cắt nhỏ (+kéo); kéo → túi quế ⇒ quế thanh (kéo hết lượt).
  - Vào lọ: bột ớt, bột tiêu, hương thảo, quế thanh → lọ rỗng ⇒ lọ ớt, lọ tiêu, lọ hương thảo, lọ quế.
  - Tương ớt: tỏi → ớt tươi ⇒ ớt tỏi băm; ớt tỏi băm → chai rỗng ⇒ chai tương ớt; nắp → chai ⇒ chai tương ớt đóng nắp.
- Lên bảng: 4 lọ gia vị (8) + chai tương ớt 2 + dầu ô liu 2 + giỏ hành tím 2 + hộp muối + hũ đường = 16/16. Solver thử: thắng 20 bước, 11 ghép.
- Thời gian 240 s (9 đặt, 11 ghép: 226 → 240).
- Art: nền góc bếp ấm (gạch men, rèm caro, chậu húng quế bên cửa sổ), không chữ. Trang trí: chuỗi ớt khô treo, bình hoa oải hương khô. 4 lọ cùng một dáng, nắp gỗ, phân biệt bằng màu đồ bên trong.

## Level 98 · L042 roomcabinet-f · Medical Cabinet (9 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: 4 lưới (6x2, 4x1 tắt 1 ô, 4x1, 2x2 = 23 ô), 4 ghép (bông → hộp, thuốc → lọ, nắp → lọ, nhiệt kế → hộp), phần lớn đồ đặt thẳng; art gốc → vẽ lại toàn bộ.
- Tủ sơ cứu gia đình treo tường có cánh gương mở, 3 tầng: Grid_1 3x1 (trên) + Grid_2 3x1 (giữa) + Grid_3 3x2 (dưới) = 12 ô, khít. Không vẽ viên thuốc; chủ đề là sơ cứu và chăm sóc khi ốm nhẹ.
- Khay 6x5: hộp sơ cứu trống 2x2, hũ thuỷ tinh rỗng 1x2, bình nước ấm 1x2 (dùng 2 lần), nhiệt kế 2x1, hộp đựng nhiệt kế mở 2x1, hộp khăn giấy 2x1, bông gòn, nắp hũ, cuộn băng, hộp băng dán, kéo y tế, túi chườm, cốc rỗng, túi trà gừng (tổng 24 ô).
- 9 ghép:
  - Hũ bông: bông gòn → hũ rỗng ⇒ hũ bông; nắp → hũ bông ⇒ hũ bông đậy nắp.
  - Nhiệt kế → hộp mở ⇒ hộp nhiệt kế đóng.
  - Hộp sơ cứu: cuộn băng → hộp trống ⇒ hộp 1 món; hộp băng dán → ⇒ hộp 2 món; kéo y tế → ⇒ hộp sơ cứu đầy.
  - Bình nước ấm → túi chườm ⇒ túi chườm ấm (+bình); bình → cốc rỗng ⇒ cốc nước ấm (bình hết lượt); túi trà gừng → cốc nước ấm ⇒ cốc trà gừng.
- Lên bảng: hộp sơ cứu đầy 4 + hũ bông 2 (tầng dưới) | hộp nhiệt kế 2 + túi chườm (tầng trên) | hộp khăn giấy 2 + cốc trà gừng (tầng giữa) = 12/12. Solver thử: thắng 15 bước, 9 ghép.
- Thời gian 195 s (6 đặt, 9 ghép: 184 → 195).
- Art: nền phòng tắm sáng màu (gạch men xanh nhạt, khăn treo, chậu cây nhỏ), không chữ. Dấu chữ thập trên hộp sơ cứu vẽ bằng hình trái tim hoặc ngôi sao thay cho chữ thập đỏ. Trang trí: gấu bông có băng dán, bình xịt rửa tay không nhãn.

## Level 99 · L044 roomcabinet-h · Toy storage cabinet (10 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: giỏ đồ chơi 6x4 = 24 ô, 5 ghép (2 ghép khối hình không đổi gì), phần lớn đặt thẳng; art gốc → vẽ lại toàn bộ.
- Rương gỗ đồ chơi mở nắp, nhìn từ trên: 5x3 = 15 ô, khít (một lưới, khác kệ tầng của Level 97–98). Đồ chơi được phép có mặt (gấu, búp bê) theo quy tắc art.
- Khay 6x5: gấu bông rách 2x2, hộp thả hình 2x2, cọc tháp vòng 1x3, kim chỉ 1x2 (dùng 2 lần), búp bê nằm 2x1, xe gỗ thiếu bánh 2x1, vòng to, vòng vừa, vòng nhỏ, nơ lụa, mảnh vải hoa, bánh xe, khối tròn, khối sao (tổng 25 ô).
- 10 ghép:
  - Tháp vòng: vòng to → cọc ⇒ tháp 1 vòng; vòng vừa ⇒ 2 vòng; vòng nhỏ ⇒ tháp vòng đủ.
  - Kim chỉ → gấu rách ⇒ gấu đã vá (+kim chỉ); nơ lụa → gấu vá ⇒ gấu đeo nơ.
  - Kim chỉ → vải hoa ⇒ váy búp bê (kim chỉ hết lượt); váy → búp bê ⇒ búp bê mặc váy.
  - Bánh xe → xe thiếu bánh ⇒ xe gỗ đủ bánh.
  - Khối tròn → hộp thả hình ⇒ hộp 1 khối; khối sao → ⇒ hộp đủ khối.
- Lên bảng: gấu đeo nơ 4 + hộp thả hình 4 + tháp vòng 3 + búp bê váy 2 + xe gỗ 2 = 15/15. Solver thử: thắng 15 bước, 10 ghép.
- Thời gian 195 s (5 đặt, 10 ghép: 190 → 195).
- Art: nền phòng trẻ em (giấy dán tường mây sao, thảm tròn, giá sách nhỏ), không chữ. Trang trí: diều giấy treo, con lật đật. Đồ chơi gỗ và vải, màu pastel.

## Level 100 · L043 roomcabinet-g · Desk drawers (10 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: ngăn kéo 5x5 = 25 ô, 4 ghép (bút màu → hộp, nắp → bút, bút → khay, ghim → lọ), phần lớn đặt thẳng; art gốc → vẽ lại toàn bộ.
- Ngăn kéo bàn kéo ra, nhìn từ trên, có khay chia 3 ngăn: Grid_1 3x2 (ngăn lớn) + Grid_2 2x2 (ngăn vuông) + Grid_3 5x1 (rãnh dài phía trước) = 15 ô, khít.
- Tránh trùng chương Study Desk (hộp kính, sticker, đèn bàn, keo nến): ở đây là gọt bút chì, nạp ghim, lắp pin máy tính, đóng dấu sổ.
- Khay 6x5: sổ tay bìa vải 2x2, hộp bút chì rỗng 3x1, dập ghim rỗng 2x1, máy tính tắt màn hình 2x1, thước kẻ gỗ 2x1, lọ kẹp giấy rỗng 1x2, gọt bút chì (dùng 2 lần), 2 bút chì cùn, hộp ghim, viên pin, ruy băng đánh dấu, con dấu gỗ, hộp mực dấu, kẹp giấy (tổng 26 ô).
- 10 ghép:
  - Gọt → bút chì cùn ⇒ bút chì nhọn (×2, gọt hết lượt ở lần 2); bút nhọn → hộp bút rỗng ⇒ hộp 1 bút; bút nhọn → hộp 1 bút ⇒ hộp bút đầy.
  - Hộp ghim → dập ghim rỗng ⇒ dập ghim đầy.
  - Viên pin → máy tính tắt ⇒ máy tính sáng màn hình (màn hình trống, không số).
  - Ruy băng → sổ tay ⇒ sổ có dây đánh dấu; mực → con dấu ⇒ con dấu có mực; con dấu có mực → sổ ⇒ sổ đóng dấu hình trái tim.
  - Kẹp giấy → lọ rỗng ⇒ lọ kẹp giấy đầy.
- Lên bảng: sổ đóng dấu 4 + lọ kẹp giấy 2 (ngăn lớn) | máy tính 2 + dập ghim 2 (ngăn vuông) | hộp bút chì 3 + thước 2 (rãnh dài) = 15/15. Solver thử: thắng 16 bước, 10 ghép.
- Thời gian 210 s (6 đặt, 10 ghép: 196 → 210).
- Art: nền góc học tập (bảng ghim ảnh không chữ, cửa sổ, chậu xương rồng), không chữ, không số. Trang trí: đèn kẹp bàn nhỏ, cốc bút màu.

## Level 101 · L041 roomcabinet-e · Bathroom Shelves (10 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: 2 kệ 5x2 (tắt 1 ô) = 19 ô, 6 ghép (2 luật khăn trùng nhau, bình to → chai, nắp → chai, bông tai → hộp, bàn chải → cốc), nhiều đồ đặt thẳng; art gốc → vẽ lại toàn bộ.
- Kệ gỗ phòng tắm kiểu spa, 2 tầng bậc thang: Grid_1 3x2 (tầng trên, hẹp) + Grid_2 5x2 (tầng dưới, rộng) = 16 ô, khít. Khác tủ sơ cứu của Level 98 (không cửa, gỗ mộc, cây xanh).
- Khay 7x5: khăn tắm xanh 2x2, khăn tắm hồng 2x2, can xà bông thảo mộc 2x2 (dùng 2 lần), lọ thuỷ tinh rỗng 1x2, 2 chai rỗng 1x2, bàn chải 1x2, chậu dương xỉ 1x2, dây buộc, muối tắm hồng, cánh hoa khô, 2 vòi bơm, cốc sứ, tuýp kem đánh răng, bánh xà phòng, bọt biển (tổng 31 ô).
- 10 ghép:
  - Khăn: khăn này ↔ khăn kia (kéo cái nào lên cái nào cũng được) ⇒ chồng khăn gấp; dây buộc → chồng khăn ⇒ chồng khăn buộc dây.
  - Muối tắm: muối hồng → lọ rỗng ⇒ lọ muối; cánh hoa khô → lọ muối ⇒ lọ muối hoa.
  - Can xà bông → chai rỗng ⇒ chai đầy (+can) ×2 (can hết lượt); vòi bơm → chai đầy ⇒ chai có vòi bơm ×2.
  - Bàn chải → cốc sứ ⇒ cốc bàn chải; kem đánh răng → cốc bàn chải ⇒ cốc đủ bộ.
- Lên bảng: chồng khăn 4 + lọ muối hoa 2 (tầng trên) | 2 chai vòi bơm 4 + cốc bàn chải 2 + chậu dương xỉ 2 + xà phòng + bọt biển (tầng dưới) = 16/16. Solver thử: thắng 18 bước, 10 ghép.
- Thời gian 210 s (8 đặt, 10 ghép: 208 → 210).
- Art: nền phòng tắm spa (tường gạch thẻ màu kem, bồn tắm chân sư tử ở góc, cây treo), khác nền gạch xanh của Level 98. Trang trí: bình khuếch tán tinh dầu có que gỗ, giỏ mây cuộn khăn nhỏ. Hai chai cùng dáng, không nhãn.

## Level 102 · L038 roomcabinet-b · Kitchen Cupboard (10 ghép, người dùng duyệt 2026-12-18)
- Bản cũ: ngăn kéo dao thìa 9 ô chia nhỏ (2x1, 3x1, 2x2…), 4 ghép (muôi vào bộ, dao vào bao, đũa vào bộ ×2), nhiều đồ đặt thẳng; art gốc → vẽ lại toàn bộ.
- Đổi sang tủ chén bát gỗ đứng (cửa mở, không phải ngăn kéo, tránh trùng Level 100 và tủ gia vị Level 97): Grid_1 4x1 (kệ trên, giá úp đĩa) + Grid_2 3x2 (kệ giữa) + Grid_3 2x2 (ngăn dưới) = 14 ô, khít.
- Khay 7x5: thớt gỗ 2x2, giá úp đĩa rỗng 3x1, cây treo cốc 1x2, hũ rỗng 1x2, ống đũa 1x2, khăn lau (dùng 2 lần), 2 đĩa bám bụi, 2 cốc, 3 bát, túi bột, nắp gỗ (23 ô).
- 10 ghép:
  - Đĩa: khăn lau → đĩa bụi ⇒ đĩa sạch (+khăn) ×2 (khăn hết lượt); đĩa sạch → giá đĩa ⇒ giá 1 đĩa ⇒ giá đủ 2 đĩa.
  - Cốc: cốc → cây treo cốc ⇒ cây 1 cốc ⇒ cây đủ 2 cốc.
  - Bát: bát → bát ⇒ chồng 2 bát; bát → chồng 2 ⇒ chồng 3 bát.
  - Hũ bột: túi bột → hũ rỗng ⇒ hũ bột; nắp gỗ → hũ bột ⇒ hũ đậy nắp.
- Lên bảng: giá đĩa đủ 3 + chồng 3 bát 1 (kệ trên) | thớt 4 + hũ đậy nắp 2 (kệ giữa) | cây cốc 2 + ống đũa 2 (ngăn dưới) = 14/14. Solver thử: thắng 16 bước, 10 ghép.
- Thời gian 210 s (6 đặt, 10 ghép: 196 → 210).
- Art: tủ chén gỗ màu kem bạc hà, cửa kính mở hai bên, viền cacao. Nền góc bếp (gạch caro, cửa sổ rèm, chậu húng quế), khác nền bếp Level 97. Trang trí: ấm đun nước, giỏ trứng. Đĩa/bát/cốc cùng bộ hoa văn; không chữ trên túi bột.
