# Chương 22 · Fast Food — kế hoạch làm lại

Thứ tự (chapters.json): Level 125 level_133 Crispy Nuggets · 126 level_134 Cheesy Mac · 127 level_136 Nacho Fiesta · 128 level_135 Burrito Fiesta · 129 level_078 Crispy Chicken Tray · 130 level_079 Classic Burger Set.
Món ăn: vẽ theo style Chương 1, không vẽ mặt cho đồ ăn. Không chữ, không nhãn hiệu (hộp giấy, cốc giấy, túi khoai để trơn), không đồ uống có cồn.

## Level 125 · L133 fastfood-e · Crispy Nuggets (11 ghép, người dùng duyệt 2026-12-19)
- Bản hiện tại: hộp giấy 4x2 = 8 ô, chỉ 3 ghép nối tiếp (kéo thực phẩm → túi ức gà ⇒ gà cắt miếng; → bột ướt ⇒ tẩm bột; → chảo dầu 3x3 khoá ⇒ hộp nugget) + 1 burger đặt thẳng; art cũ (99_ngoai_lineup) chưa theo Chương 1 → vẽ lại toàn bộ.
- Combo nugget trong khay giấy: Grid_1 3x2 (khay giấy chia ngăn) + Grid_2 2x2 (ngăn để cốc và sốt) = 10 ô, khít.
- Khay 6x5: nồi chiên không dầu 2x2 (KHOÁ, dùng 2 lần), hộp nugget rỗng 2x2, khay gà viên sống 2x1, túi khoai rỗng 1x2, khay chấm đôi rỗng 1x2, cốc giấy rỗng 1x2, trứng đánh, bát bột chiên xù, khoai tây cắt sợi, lọ muối, tương cà, mayonnaise, viên đá, bình nước chanh nhỏ (24 ô).
- 11 ghép:
  - Nugget (4): trứng → khay gà sống ⇒ gà nhúng trứng; bột chiên xù → ⇒ gà tẩm bột; gà tẩm bột → nồi chiên ⇒ nugget vàng giòn; nugget → hộp nugget ⇒ hộp nugget đầy.
  - Khoai (3): khoai cắt → nồi chiên ⇒ khoai chiên (nồi hết lượt); khoai chiên → túi khoai ⇒; muối → ⇒ túi khoai rắc muối.
  - Sốt chấm (2): tương cà → khay chấm đôi ⇒ một ngăn; mayo → ⇒ khay chấm đủ 2 sốt.
  - Nước (2): đá → cốc giấy ⇒ cốc đá; nước chanh → ⇒ cốc nước chanh.
- Nồi chiên khoá, đúng 2 lượt (gà và khoai); gà phải nhúng trứng rồi tẩm bột trước khi chiên. Khác L078 (nồi chiên dầu, gà rán cả miếng, máy soda).
- Lên bảng: hộp nugget 2x2 + túi khoai 1x2 (khay giấy) | khay chấm 1x2 + cốc nước chanh 1x2 (ngăn cốc) = 10/10. Solver thử: thắng 15 bước, 11 ghép.
- Thời gian 210 s (4 đặt, 11 ghép: 196 → 210).
- Art: vẽ lại toàn bộ theo style Chương 1. Khung khay giấy đồ ăn nhanh màu pastel (khay chia ngăn 3x2 + ngăn cốc/sốt 2x2, một hình, mỗi chiều ≤ 2048 px), có khung_o. Nền quầy đồ ăn nhanh (bảng menu trơn không chữ, ống hút, hộp khăn giấy). Trang trí: hộp khăn giấy, ống hút sọc. Ending: 12 file E_fastfood-e_1..12, vẽ lại 5, xoá 7 (đã kiểm GUID, không level khác dùng). Đồ ăn không vẽ mặt; hộp, túi, cốc giấy không chữ, không logo.

## Level 126 · L134 fastfood-f · Cheesy Mac (11 ghép, người dùng duyệt 2026-12-19)
- Bản hiện tại: khăn trải bàn 3x2 = 6 ô, 14 công thức nhiều nhánh trùng nhau quanh 1 nồi 3x3 khoá (nồi nui / nồi kem sữa / nồi phô mai, đi đường nào cũng ra cùng khay), lò nướng 3x3 khoá, chỉ 5 ghép; đồ 3x3 rất to; art cũ (99_ngoai_lineup) chưa theo Chương 1 → vẽ lại toàn bộ.
- Mac & cheese nướng kèm bánh mì bơ tỏi: Grid_1 2x2 (miếng lót nồi gỗ tròn) + Grid_2 2x1 (thớt bánh mì) = 6 ô, khít.
- Khay 6x5: lò nướng nhỏ 2x2 (KHOÁ, dùng 2 lần), dụng cụ bào phô mai 1x2 (KHOÁ, dùng 2 lần), nồi rỗng 2x2, khay nướng rỗng 2x2, ổ bánh mì dài 2x1, 2 khối phô mai cheddar, miếng bơ, hộp sữa, gói nui, củ tỏi (20 ô).
- 11 ghép:
  - Bào phô mai (2): phô mai → dụng cụ bào ⇒ phô mai bào (2 lần; dụng cụ hết lượt).
  - Sốt phô mai (3): bơ → nồi ⇒ bơ tan; sữa → ⇒ nồi sốt sữa; phô mai bào → ⇒ nồi sốt phô mai.
  - Mac & cheese (4): nui → nồi sốt phô mai ⇒ nồi mac; nồi mac → khay nướng ⇒ khay mac; phô mai bào thứ 2 → ⇒ khay mac phủ phô mai; khay → lò ⇒ khay mac nướng vàng.
  - Bánh mì tỏi (2): tỏi → bánh mì dài ⇒ bánh mì bơ tỏi; bánh mì → lò ⇒ bánh mì tỏi nướng (lò hết lượt).
- Hai dụng cụ khoá, mỗi cái đúng 2 lượt; phô mai bào dùng hai chỗ (nấu sốt và phủ mặt); lò dùng cho cả mac và bánh mì. Khác Crispy Nuggets (Level 125: nồi chiên, nugget, khoai).
- Lên bảng: khay mac nướng 2x2 (lót nồi) | bánh mì tỏi nướng 2x1 (thớt) = 6/6. Solver thử: thắng 13 bước, 11 ghép.
- Thời gian 195 s (2 đặt, 11 ghép: 184 → 195).
- Art: vẽ lại toàn bộ theo style Chương 1. Khung: khăn trải bàn ca-rô xanh pastel với miếng lót nồi gỗ tròn + thớt bánh mì (một hình, mỗi chiều ≤ 2048 px), có khung_o. Nền bếp quán ăn kiểu Mỹ (kệ gia vị trơn, chậu cây, găng tay lò). Trang trí: găng tay nhấc nồi, lọ tiêu. Ending: 7 file E_fastfood-f_1..7, vẽ lại 5, xoá 2 (đã kiểm GUID, không level khác dùng). Đồ ăn không vẽ mặt; gói nui, hộp sữa không chữ.

## Level 127 · L136 fastfood-h · Nacho Fiesta (11 ghép, người dùng duyệt 2026-12-19)
- Bản hiện tại: khay 3x3 = 9 ô chỉ chứa 1 đĩa nachos 3x3; 16 công thức nhiều nhánh trùng nhau (thịt bò / rau / sốt phô mai theo mọi thứ tự ra cùng một đĩa), 7 ghép; đồ 3x3 và chai dầu 1x3 rất to; art cũ (99_ngoai_lineup) chưa theo Chương 1 → vẽ lại toàn bộ.
- Tránh trùng Burrito Fiesta (Level 128: thịt bò nướng, guacamole, pico de gallo, kem chua) → nachos đậu đen + phô mai chảy, chén queso, salsa bắp, nước dưa hấu.
- Thớt gỗ tiệc: Grid_1 4x2 = 8 ô, khít.
- Khay 6x5: lò vi sóng 2x2 (KHOÁ, dùng 2 lần), đĩa rỗng 2x2, bình thuỷ tinh rỗng 1x2, túi bánh tortilla chips 1x2, bát salsa rỗng, chén sứ rỗng, đậu đen, phô mai bào, ớt jalapeño, bắp, ớt chuông đỏ, khối phô mai, miếng dưa hấu, đá (22 ô).
- 11 ghép:
  - Nachos (5): chips → đĩa ⇒ đĩa chips; đậu đen → ⇒; phô mai bào → ⇒; đĩa → lò vi sóng ⇒ nachos phô mai chảy; jalapeño → ⇒ đĩa nachos hoàn chỉnh.
  - Queso (2): khối phô mai → chén ⇒ chén phô mai; chén → lò vi sóng ⇒ chén queso nóng (lò hết lượt).
  - Salsa bắp (2): bắp → bát ⇒ bát bắp; ớt chuông → ⇒ bát salsa bắp.
  - Agua fresca (2): dưa hấu → bình ⇒ bình dưa hấu; đá → ⇒ bình nước dưa hấu đá.
- Lò vi sóng khoá, đúng 2 lượt (đĩa nachos và chén queso); jalapeño chỉ rắc được sau khi phô mai đã chảy.
- Lên bảng: đĩa nachos 2x2 + chén queso + bát salsa (xếp chồng 1 cột) + bình agua fresca 1x2 = 8/8. Solver thử: thắng 15 bước, 11 ghép.
- Thời gian 210 s (4 đặt, 11 ghép: 196 → 210).
- Art: vẽ lại toàn bộ theo style Chương 1. Khung: thớt gỗ tiệc dài trên khăn sọc pastel kiểu Mexico (không chữ), một hình, mỗi chiều ≤ 2048 px, có khung_o. Nền bàn tiệc (dây cờ đuôi nheo pastel trơn, xương rồng, đèn lồng). Trang trí: chậu xương rồng, bộ chuông lắc maracas. Ending: 16 file E_fastfood-h_*, vẽ lại 5, xoá 11 (đã kiểm GUID, không level khác dùng). Đồ ăn không vẽ mặt; túi chips không chữ, không logo.

## Level 128 · L135 fastfood-g · Burrito Fiesta (11 ghép, người dùng duyệt 2026-12-19)
- Bản hiện tại: hộp xốp 3x2 = 6 ô chỉ chứa 1 burrito 3x2; 29 công thức tổ hợp (thịt / guacamole / pico / kem chua theo mọi thứ tự trên tấm bánh 3x3), chỉ 5 ghép; chảo 3x3 khoá rất to; art cũ (99_ngoai_lineup) chưa theo Chương 1 → vẽ lại toàn bộ.
- Burrito bò áp chảo kèm guacamole, pico de gallo và horchata. Khác Nacho Fiesta (Level 127: lò vi sóng, nachos, queso, salsa bắp, nước dưa hấu).
- Giỏ lót giấy sáp + đế lót cốc: Grid_1 2x2 (giỏ) + Grid_2 1x2 (đế lót cốc) = 6 ô, khít.
- Khay 6x5: chảo gang 2x2 (KHOÁ, dùng 2 lần), bánh tortilla 2x1, cốc rỗng 1x2, cối đá nhỏ rỗng, bát nhỏ rỗng, thịt bò thái, bát cơm, đậu pinto, quả bơ, chanh, cà chua, hành tím, bình sữa gạo, thanh quế (19 ô).
- 11 ghép:
  - Burrito (5): thịt bò → chảo ⇒ bò xào; bò xào → tortilla ⇒; cơm → ⇒; đậu → ⇒ tortilla đầy nhân (cuộn); tortilla đầy → chảo ⇒ burrito áp chảo (chảo hết lượt).
  - Guacamole (2): bơ → cối đá ⇒ bơ nghiền; chanh → ⇒ cối guacamole.
  - Pico de gallo (2): cà chua → bát nhỏ ⇒; hành tím → ⇒ bát pico de gallo.
  - Horchata (2): sữa gạo → cốc ⇒; quế → ⇒ cốc horchata.
- Chảo khoá, đúng 2 lượt: xào thịt trước, áp chảo burrito sau; burrito chỉ cuộn được khi đủ 3 lớp nhân.
- Lên bảng: burrito 2x1 + cối guacamole + bát pico (giỏ) | cốc horchata 1x2 (đế lót) = 6/6. Solver thử: thắng 15 bước, 11 ghép.
- Thời gian 210 s (4 đặt, 11 ghép: 196 → 210).
- Art: vẽ lại toàn bộ theo style Chương 1. Khung: giỏ mây lót giấy sáp ca-rô + đế lót cốc tròn bên cạnh, trên khăn sọc pastel (một hình, mỗi chiều ≤ 2048 px), có khung_o. Nền quầy taco ngoài trời (dây cờ pastel trơn, chậu xương rồng, đèn dây). Trang trí: chậu xương rồng tai thỏ, bình hoa giấy. Ending: 8 file (E_fastfood-g_1..4 + 4 file mang tên level khác Ending_66_05, Ending_66_10, ending_65_04, ending_65_06 — đã kiểm GUID, không level khác dùng), vẽ lại 5 (E_fastfood-g_1..4 + Ending_66_05), xoá 3. Đồ ăn không vẽ mặt; không chữ, không nhãn hiệu.

## Level 129 · L078 fastfood-b · Crispy Chicken Tray (11 ghép, người dùng duyệt 2026-12-19)
- Bản hiện tại (round 1): khay nhựa 3x2 = 6 ô; gà tẩm bột ướt (bát bột / bát sữa 2 nhánh) → nồi chiên khoá → xô giấy, máy soda 2x3 khoá cho 2 cốc cùng lúc; có bước bỏ vỏ túi gà; 8 ghép; art chưa theo Chương 1 → vẽ lại toàn bộ.
- Combo xô gà rán kiểu miền Nam. Khác Crispy Nuggets (Level 125: nồi chiên không dầu, nugget, khoai, tương cà/mayo, nước chanh).
- Khay nhựa dài: Grid_1 5x2 = 10 ô, khít.
- Khay 6x6: nồi chiên dầu 2x2 (KHOÁ, dùng 2 lần), máy soda 2x2 (KHOÁ, dùng 2 lần), xô giấy rỗng 2x2, bát trộn rỗng 2x2, khay đùi gà sống 2x1, 2 cốc giấy rỗng 1x2, hộp giấy nhỏ rỗng, cốc nhựa nhỏ rỗng, sữa, bột chiên, hành tây khoanh, bắp cải bào, cà rốt bào (29 ô).
- 11 ghép:
  - Gà rán (5): sữa → bát ⇒ bát sữa; bột → ⇒ bát bột ướt; bát bột → khay đùi gà ⇒ đùi gà tẩm bột; khay → nồi chiên ⇒ đùi gà rán; gà rán → xô giấy ⇒ xô gà rán.
  - Hành chiên (2): hành khoanh → nồi chiên ⇒ hành chiên giòn (nồi hết lượt); hành chiên → hộp giấy ⇒ hộp hành chiên.
  - Coleslaw (2): bắp cải → cốc nhựa ⇒; cà rốt → ⇒ cốc coleslaw.
  - Soda (2): cốc giấy → máy soda ⇒ cốc soda (2 lần; máy hết lượt).
- Hai máy khoá, mỗi máy đúng 2 lượt; gà phải qua bát sữa + bột trước khi chiên.
- Lên bảng: cốc soda 1x2 + xô gà 2x2 + cốc soda 1x2 + hộp hành chiên và coleslaw (xếp chồng 1 cột) = 10/10. Solver thử: thắng 16 bước, 11 ghép.
- Thời gian 210 s (5 đặt, 11 ghép: 202 → 210).
- Art: vẽ lại toàn bộ theo style Chương 1. Khung: khay nhựa dài màu pastel lót giấy ca-rô (một hình, 5x2 ô 240 px, mỗi chiều ≤ 2048 px), có khung_o. Nền quầy gà rán (bảng menu trơn không chữ, kệ xô giấy, cây cảnh). Trang trí: hộp khăn giấy ướt, lọ tương ớt không nhãn. Ending: 11 file Ending_66_01..11, vẽ lại 5, xoá 6 (đã kiểm GUID, không level khác dùng). Đồ ăn không vẽ mặt; xô, cốc, hộp giấy không chữ, không logo.

## Level 130 · L079 fastfood-c · Classic Burger Set (11 ghép, người dùng duyệt 2026-12-19)
- Bản hiện tại (round 1): đĩa sứ 2x2 = 4 ô chỉ chứa 1 burger; 37 công thức tổ hợp (thịt / phô mai / cà chua / xà lách theo mọi thứ tự), bếp nướng 3x2 khoá + máy xay thịt 2x3 khoá, khay 8x6 rất to; 9 ghép; art chưa theo Chương 1 → vẽ lại toàn bộ.
- Set burger bò phô mai + bắp nướng bơ + milkshake dâu (khác Level 125–129: không khoai chiên, không soda, không nồi chiên).
- Khay giấy burger + đế lót cốc: Grid_1 3x2 (khay) + Grid_2 1x2 (đế lót cốc) = 8 ô, khít.
- Khay 6x5: vỉ nướng 2x2 (KHOÁ, dùng 3 lần), bánh burger 2x2, cốc thuỷ tinh rỗng 1x2, bắp nguyên trái 1x2, viên thịt bò, lát phô mai, lá xà lách, cà chua, viên kem vani, dâu tây, kem tươi, miếng bơ (20 ô).
- 11 ghép:
  - Burger (6): bánh burger → vỉ nướng ⇒ bánh nướng; viên thịt → vỉ nướng ⇒ miếng thịt nướng; thịt → bánh nướng ⇒; phô mai → ⇒; xà lách → ⇒; cà chua → ⇒ burger hoàn chỉnh.
  - Bắp nướng (2): bắp → vỉ nướng ⇒ bắp nướng (vỉ hết lượt); bơ → ⇒ bắp nướng bơ.
  - Milkshake (3): kem vani → cốc ⇒; dâu → ⇒; kem tươi → ⇒ milkshake dâu.
- Vỉ nướng khoá, đúng 3 lượt (bánh, thịt, bắp); thịt chỉ đặt được lên bánh đã nướng, và phải lên trước phô mai, xà lách, cà chua.
- Lên bảng: burger 2x2 + milkshake 1x2 (khay) | bắp nướng bơ 1x2 (đế lót) — milkshake và bắp đổi chỗ cho nhau được = 8/8. Solver thử: thắng 14 bước, 11 ghép.
- Thời gian 195 s (3 đặt, 11 ghép: 190 → 195).
- Art: vẽ lại toàn bộ theo style Chương 1. Khung: khay giấy burger lót giấy ca-rô + đế lót cốc tròn bên phải (một hình, mỗi chiều ≤ 2048 px), có khung_o. Nền quán burger cổ điển (quầy, đèn treo, ghế đẩu pastel, bảng menu trơn). Trang trí: lọ mù tạt không nhãn, hộp khăn giấy. Ending: 10 file (Decor_43, Ending_10_8, Ending_66_03, Ending_66_05, ending_13_04, ending_67_01..05 — đã kiểm GUID, không level khác dùng), vẽ lại 5 (ending_67_01..05), xoá 5. Đồ ăn không vẽ mặt; không chữ, không nhãn hiệu.
