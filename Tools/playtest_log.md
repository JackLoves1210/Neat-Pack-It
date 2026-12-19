# Nhật ký play test

Mỗi dòng = một lần chạy `bash Tools/playtest.sh`. Trước khi chạy lại, xem dòng cuối: nếu art/code của level chưa đổi từ lần đó thì dùng lại ảnh ghép.

| Lúc | HEAD | Build | Kết quả | Lỗi Console (trước/sau) | Ảnh ghép | Ghi chú |
|---|---|---|---|---|---|---|
| 2026-12-13 00:07 | c5f8c3a2 | 0 | L1=win L2=win L3=win L4=win L5=win L6=win | 0/0 | Tools/out/playtest_20261213_0007_*.png | Art sua net ngang _top L2/4/5/6, ha tham L6; GD can lai luoi L2 (cellPx 196) |
| 2026-12-13 00:19 | 7f50b984 | 1 | L1=win | 0/1 | Tools/out/playtest_20261213_0019_*.png | L1: itemScale 1.07 (mon do to hon), ho tro khung_o; vali moi chua co |
| 2026-12-13 00:23 | 7f50b984 | 1 | L1=win L3=win | 0/0 | Tools/out/playtest_20261213_0023_*.png | decor thang om sat vali (decorTuck 0.22, decorBleed 0.3) |
| 2026-12-13 01:12 | 0f307c62 | 1 | L2=win | 0/0 | Tools/out/playtest_20261213_0112_*.png | L2: vali vang moi cua Art + khung_o, cellPx 240, itemScale 1.07 |
| 2026-12-13 01:14 | 0f307c62 | 1 | L2=win | 0/0 | Tools/out/playtest_20261213_0114_*.png | L2: cellSize 1.2, tham lot xuong -75 (duoi do trang tri) |
| 2026-12-13 11:03 | 0f307c62 | 1 | L3=win | 0/0 | Tools/out/playtest_20261213_1103_*.png | L3: thiet ke moi 4 cong thuc, vali moi + khung_o, 4 mon moi |
| 2026-12-13 11:08 | 0f307c62 | 0 | L1=win L2=win L3=win | 0/0 | Tools/out/playtest_20261213_1108_*.png | Dev: decor xep deu quanh vali, camera lui ra cho vua vanh decor |
| 2026-12-13 11:14 | 0f307c62 | 0 | L1=win L2=win L3=win L4=win L5=win L6=win | 0/0 | Tools/out/playtest_20261213_1114_*.png | Dev: decor phong to vua cho (decorGrow 1.6) |
| 2026-12-13 11:28 | 0f307c62 | 1 | L3=win | 0/0 | Tools/out/playtest_20261213_1128_*.png | L3: cong thuc moi (nap chai, hop phan ma), ca bo mon ChatGPT ve moi |
| 2026-12-13 12:02 | 0f307c62 | 1 | L4=win | 0/0 | Tools/out/playtest_20261213_1202_*.png | L4: vali hong dat moi + khung_o, cellPx 204, cellSize 1.2, itemScale 1.07 |
| 2026-12-13 12:15 | 0f307c62 | 1 | L4=win | 0/0 | Tools/out/playtest_20261213_1215_*.png | L4: cong thuc moi (bom hoi, kep sach), them gang tay, ca bo mon ChatGPT ve moi |
| 2026-12-13 12:27 | 0f307c62 | 1 | L5=win | 0/0 | Tools/out/playtest_20261213_1227_*.png | L5: vali bac ha moi + khung_o, cong thuc moi (coc nuoc, ruy bang), ca bo mon ve moi |
| 2026-12-13 12:29 | 0f307c62 | 1 | L5=win | 0/0 | Tools/out/playtest_20261213_1229_*.png | L5: cellSize 1.36 |
| 2026-12-13 12:31 | 0f307c62 | 1 | L5=win | 0/0 | Tools/out/playtest_20261213_1231_*.png | L5: cellSize 1.22 |
| 2026-12-13 12:38 | 0f307c62 | 1 | L1=win L2=win L3=win L4=win L5=win L6=win | 0/0 | Tools/out/playtest_20261213_1238_*.png | Camera insetTop 0.145, insetBottom 0.085 |
| 2026-12-13 12:50 | 0f307c62 | 1 | L6=win | 0/0 | Tools/out/playtest_20261213_1250_*.png | L6: vali cam dao moi + khung_o, cong thuc moi (hoa cai, day deo, dau tan gio), ca bo mon ve moi |
| 2026-12-13 13:03 | 0f307c62 | 1 | L6=win | 0/0 | Tools/out/playtest_20261213_1303_*.png | L6: bo dau tan gio, may anh ve lai |
| 2026-12-13 13:14 | 2af7707e | 0 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1314_*.png | ch2 hien trang truoc khi lam lai |
| 2026-12-13 13:19 | 2af7707e | 1 | L7=win | 0/0 | Tools/out/playtest_20261213_1319_*.png | L7: hop qua vang bo moi + khung_o, cellPx 243, itemScale 1.07 |
| 2026-12-13 13:21 | 2af7707e | 1 | L8=win | 0/0 | Tools/out/playtest_20261213_1321_*.png | L8: hop xanh ngoc moi + khung_o + _top, cellPx 206, itemScale 1.07 |
| 2026-12-13 13:26 | 2af7707e | 1 | L9=win | 0/0 | Tools/out/playtest_20261213_1326_*.png | L9: hop xanh da troi moi + khung_o, cong thuc moi (thiep, giay lua), ca bo mon ve moi |
| 2026-12-13 13:28 | 2af7707e | 1 | L9=win | 0/0 | Tools/out/playtest_20261213_1328_*.png | L9: can luoi theo hop moi (cellPx 141) |
| 2026-12-13 13:30 | 2af7707e | 1 | L10=win | 0/0 | Tools/out/playtest_20261213_1330_*.png | L10: hop no tim lilac moi + khung_o, mot _top, cellPx 140 |
| 2026-12-13 13:35 | 2af7707e | 1 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1335_*.png | ch2: do trang tri luc thang da sua (khong tim/mat/chu) |
| 2026-12-13 15:36 | 2af7707e | 1 | L7=win | 0/0 | Tools/out/playtest_20261213_1536_*.png | L7: thiệp nơ thành món kéo được |
| 2026-12-13 15:50 | 2af7707e | 1 | L7=win | 0/0 | Tools/out/playtest_20261213_1550_*.png | L7: váy bỏ tag |
| 2026-12-13 15:51 | 2af7707e | 1 | L7=win | 0/0 | Tools/out/playtest_20261213_1551_*.png | L7: váy bỏ tag + ending decor reskin |
| 2026-12-13 15:52 | 2af7707e | 1 | L8=win | 0/0 | Tools/out/playtest_20261213_1552_*.png | L8: ending decor reskin |
| 2026-12-13 15:56 | 2af7707e | 1 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1556_*.png | Chapter 2: ending decor reskin |
| 2026-12-13 16:02 | 2af7707e | 1 | L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1602_*.png | L8-10: ending decor phóng to |
| 2026-12-13 16:06 | 2af7707e | 1 | L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1606_*.png | L8-10: decorScale 1.5 |
| 2026-12-13 16:09 | 2af7707e | 1 | L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1609_*.png | L8-10: bỏ decorScale 1.5 (không tác dụng) |
| 2026-12-13 16:16 | 2af7707e | 0 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1616_*.png | decor theo bề ngang hộp |
| 2026-12-13 16:22 | 2af7707e | 0 | L1=win L2=win L3=win L4=win L5=win L6=win | 0/0 | Tools/out/playtest_20261213_1622_*.png | decor theo bề ngang hộp, kiểm ch1 |
| 2026-12-13 16:29 | 2af7707e | 0 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1629_*.png | decor mảnh to hơn, decor dưới hộp đè lên hộp |
| 2026-12-13 16:34 | 2af7707e | 0 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1634_*.png | decor chọn chỗ hợp dáng, lấn sâu mép dưới |
| 2026-12-13 16:38 | 2af7707e | 0 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1638_*.png | decorMinBox 0.25, thin 2 |
| 2026-12-13 16:43 | 2af7707e | 0 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1643_*.png | ring 0.42 |
| 2026-12-13 16:49 | 2af7707e | 0 | L1=win L2=win L3=win L4=win L5=win L6=win | 0/0 | Tools/out/playtest_20261213_1649_*.png | ring 0.42, kiểm ch1 |
| 2026-12-13 16:56 | 2af7707e | 0 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1656_*.png | L9: ruy băng Ending_52_04 vẽ lại dạng nơ (588x388) |
| 2026-12-13 17:04 | 2af7707e | 1 | L8=win | 0/0 | Tools/out/playtest_20261213_1704_*.png | L8: bó hoa + thiệp kéo được, bỏ nước hoa/scrunchie cố định |
| 2026-12-13 17:09 | 2af7707e | 1 | L8=win | 0/0 | Tools/out/playtest_20261213_1709_*.png | L8: thêm 5 ending decor |
| 2026-12-13 17:14 | 2af7707e | 1 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1714_*.png | hộp ≥52% màn, decor ≤1/3 hộp, không đè nơ |
| 2026-12-13 17:19 | 2af7707e | 0 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1719_*.png | ring 0.38 |
| 2026-12-13 17:24 | 2af7707e | 0 | L7=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1724_*.png | slot theo bề sâu dải |
| 2026-12-13 17:30 | 2af7707e | 0 | L1=win L2=win L3=win L4=win L5=win L6=win | 0/0 | Tools/out/playtest_20261213_1730_*.png | slot theo bề sâu dải, kiểm ch1 |
| 2026-12-13 17:39 | 2af7707e | 0 | L1=win L2=win L3=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1739_*.png | HUD v3 |
| 2026-12-13 17:46 | 2af7707e | 1 | L1=win L2=win L3=win L8=win L9=win L10=win | 0/0 | Tools/out/playtest_20261213_1746_*.png | HUD v3, insetTop 0.205 |
| 2026-12-13 17:49 | 2af7707e | 1 | L2=win L9=win | 0/0 | Tools/out/playtest_20261213_1749_*.png | insetTop 0.215 |
| 2026-12-13 17:53 | 2af7707e | 0 | L4=win L5=win L6=win L7=win | 0/0 | Tools/out/playtest_20261213_1753_*.png | HUD v3 L4-7 |
| 2026-12-13 19:05 | 07384740 | 0 | L9=win | 0/0 | Tools/out/playtest_20261213_1905_*.png | L9 bỏ decor trong hộp |
| 2026-12-13 19:33 | 07384740 | 1 | L11=FAIL | 1/0 | Tools/out/playtest_20261213_1933_*.png | L11 Sweet Valentine: level mới, hộp tim |
| 2026-12-13 19:35 | 07384740 | 1 | L11=win | 1/0 | Tools/out/playtest_20261213_1935_*.png | L11 Sweet Valentine: level mới, hộp tim |
| 2026-12-13 19:39 | 07384740 | 1 | L11=win L12=win | 0/0 | Tools/out/playtest_20261213_1939_*.png | L11 Valentine + L12 Noel: level mới |
| 2026-12-13 19:45 | 07384740 | 1 | L12=win | 0/0 | Tools/out/playtest_20261213_1945_*.png | L12 Noel: sửa nhựa ruồi, món to hơn |
| 2026-12-14 15:12 | 781a3ec8 | 1 | L3=FAIL | 0/0 | Tools/out/playtest_20261214_1512_*.png | L3 ghep linh hoat: duong moi qua tui thieu phan |
| 2026-12-14 15:27 | 781a3ec8 | 1 | L3=win | 0/0 | Tools/out/playtest_20261214_1527_*.png | L3 ghep linh hoat: 3 duong (them tui chi co hop phan ma) |
| 2026-12-14 15:29 | 781a3ec8 | 0 | L3=FAIL | 0/0 | Tools/out/playtest_20261214_1529_*.png | L3: duong cu van thang sau khi them 2 duong |
| 2026-12-14 15:31 | 781a3ec8 | 0 | L3=FAIL | 0/0 | Tools/out/playtest_20261214_1531_*.png | L3: chup mon trung gian tui chi co hop phan (chay nua duong, FAIL la dung) |
| 2026-12-14 23:11 | 39478ab3 | 0 | L19=FAIL | 0/0 | Tools/out/playtest_20261214_2311_*.png | L21 Skincare Pouch: thiết kế lại 5 ghép, art mới, decor ending |
| 2026-12-14 23:14 | 39478ab3 | 0 | L19=win | 0/0 | Tools/out/l19_*.png | L21 Skincare Pouch: chạy tay playsol (lần playtest.sh trước FAIL vì vào level khi Home chưa sẵn sàng) |
| 2026-12-14 23:29 | 39478ab3 | 0 | L20=FAIL | 0/0 | Tools/out/playtest_20261214_2329_*.png | L17 Sewing Kit: GD 5 ghép, 8 món mới, decor ending |
| 2026-12-14 23:32 | 39478ab3 | 0 | L20=win | 0/0 | Tools/out/l20_*.png | L17 Sewing Kit: chạy tay playsol (playtest.sh FAIL do vào level khi Home chưa mở xong; đã sửa vòng chờ) |
| 2026-12-14 23:59 | 39478ab3 | 0 | L19=win L20=win L21=win L22=win L23=win L24=win | 0/0 | Tools/out/playtest_20261214_2359_*.png | Ch4: khung hộp vẽ lại (Art), L3 thiết kế GD |
| 2026-12-15 00:10 | 39478ab3 | 0 | L22=win L23=win L24=win | 0/0 | Tools/out/playtest_20261215_0010_*.png | Ch4 L22-24: decor 4b, món mới GD |
| 2026-12-15 14:12 | 0c014af2 | 0 | L25=win L26=win L27=win L28=win L29=win L30=win | 0/0 | Tools/out/playtest_20261215_1412_*.png | Ch5 Asia Hotpot: reskin, công thức mới, máy cố định, layout GD |
| 2026-12-15 14:24 | 0c014af2 | 0 | L25=win L26=win L27=win L28=win L29=win L30=win | 0/0 | Tools/out/playtest_20261215_1424_*.png | Ch5: nồi chuyển sang overlay 40 (GD), sửa tên level |
| 2026-12-15 14:36 | 0c014af2 | 0 | L28=win L29=win L30=win | 0/0 | Tools/out/playtest_20261215_1436_*.png | Ch5 nền BG20/BG175/BG19 sửa (Art) |
| 2026-12-15 16:27 | f308866d | 0 | L31=win | 0/0 | Tools/out/playtest_20261215_1627_*.png | L158 Kitty Haven: thiết kế lại 5 ghép, art Neat Pack, quây gỗ |
| 2026-12-15 17:00 | f308866d | 0 | L32=win | 0/0 | Tools/out/playtest_20261215_1700_*.png | L160 Puppy Playground: thiết kế lại 7 ghép, art Neat Pack, sân rào |
| 2026-12-15 17:09 | f308866d | 0 | L32=win | 0/0 | Tools/out/playtest_20261215_1709_*.png | L160: nền bỏ bóng và dây thừng |
| 2026-12-15 17:25 | f308866d | 0 | L33=win | 0/0 | Tools/out/playtest_20261215_1725_*.png | L159 Hamster Home: thiết kế lại 7 ghép, art Neat Pack, bể kính 6x4 |
| 2026-12-15 17:43 | f308866d | 0 | L34=win | 0/0 | Tools/out/playtest_20261215_1743_*.png | L161 Little Pond: thiết kế lại 8 ghép, art Neat Pack, luống vườn 6x3 |
| 2026-12-15 18:07 | f308866d | 0 | L34=win | 0/0 | Tools/out/playtest_20261215_1807_*.png | L161 v2: làm đầy (tổ chim 1x3, đèn đá, chậu hoa; nền và mặt cỏ dày hơn) |
| 2026-12-15 18:50 | 205364bd | 0 | L33=win | 0/0 | Tools/out/playtest_20261215_1850_*.png | L176 Bunny Hutch: level mới, 7 ghép, chuồng thỏ gỗ |
| 2026-12-15 18:58 | 205364bd | 0 | L35=win L36=win | 0/0 | Tools/out/playtest_20261215_1858_*.png | L177 Grooming Day: level mới, 8 ghép, bàn chăm sóc; kiểm L161 lùi về Level 36 |
| 2026-12-15 23:24 | 205364bd | 0 | L37=FAIL | 0/0 | Tools/out/playtest_20261215_2324_*.png | L105 Cozy Fridge reskin Neat Pack, 5 ghép |
| 2026-12-15 23:26 | 205364bd | 0 | L37=win | 0/0 | Tools/out/playtest_20261215_2326_*.png | L105 Cozy Fridge reskin Neat Pack, 5 ghép (chạy lại, lần trước sai tên file sol) |
| 2026-12-15 23:40 | 205364bd | 0 | L38=win | 0/0 | Tools/out/playtest_20261215_2340_*.png | L108 Kitchen Pantry: reskin Neat Pack, 6 ghép, chuỗi hộp bánh 3 bước |
| 2026-12-15 23:55 | 205364bd | 0 | L39=win | 0/0 | Tools/out/playtest_20261215_2355_*.png | L107 Freezer Restock: reskin Neat Pack, 7 ghép, tủ đông 6x4 |
| 2026-12-16 00:05 | 205364bd | 0 | L40=win | 0/0 | Tools/out/playtest_20261216_0005_*.png | L106 Side refrigerator: reskin Neat Pack, 8 ghép, kệ cánh cửa + thanh chắn overlay |
| 2026-12-16 08:06 | 0db701d4 | 0 | L41=win | 0/0 | Tools/out/playtest_20261216_0806_*.png | L178 Meal Prep Sunday: level mới, 9 ghép, tủ lavender 2 kệ + 2 ngăn kéo |
| 2026-12-16 08:11 | 0db701d4 | 0 | L42=win | 0/0 | Tools/out/playtest_20261216_0811_*.png | L179 Party Fridge: level mới, 10 ghép, tủ mát teal 2 kệ 6x2 |
| 2026-12-16 08:52 | 0d7a8577 | 0 | L37=win L38=win L39=win L40=win L41=win L42=win | 0/0 | Tools/out/playtest_20261216_0852_*.png | Chapter 7 sau merge main (thùng rác, PuzzleBoardView mới) |
| 2026-12-16 09:21 | a583bc89 | 0 | L43=win | 0/0 | Tools/out/playtest_20261216_0921_*.png | L125 Campfire Feast: reskin Neat Pack, 5 ghép, bếp chiên công cụ 2 lượt, khay 5x4 |
| 2026-12-16 09:33 | a583bc89 | 0 | L44=win | 0/0 | Tools/out/playtest_20261216_0933_*.png | L126 Riverside BBQ: reskin Neat Pack, 6 ghép, vỉ nướng khoá trên bảng 3 lượt |
| 2026-12-16 09:51 | a583bc89 | 0 | L45=win | 0/0 | Tools/out/playtest_20261216_0951_*.png | L127 Crispy Bites: reskin Neat Pack, 7 ghép, dao 2 lượt + nồi chiên khoá 2 lượt, khay 4x4 |
| 2026-12-16 10:08 | a583bc89 | 0 | L46=win | 0/0 | Tools/out/playtest_20261216_1008_*.png | L128 Cozy Stew: reskin Neat Pack, 9 ghép, nồi chili thứ tự tuỳ ý + bánh ngô, s'mores, cà phê, bếp lửa 5x4 |
| 2026-12-16 10:26 | a409aee2 | 0 | L43=win L44=win L45=win L46=win | 0/0 | Tools/out/playtest_20261216_1026_*.png | Ch8 sau khi gộp main (cell frame chung) |
| 2026-12-16 10:38 | a409aee2 | 0 | L99=win L103=win | 0/0 | Tools/out/playtest_20261216_1038_*.png | Sau khi bỏ chapter Event Gift (GD): Picnic Seasons đầu = Level 99, Jobs Kit đầu = Level 103 |
| 2026-12-16 12:03 | 91e93fb7 | 0 | L44=win | 0/0 | Tools/out/playtest_20261216_1203_*.png | L012 Grand Grill Party: công thức mới 9 ghép, bát sốt 3 lượt, vỉ 6x3 |
| 2026-12-16 12:10 | 91e93fb7 | 0 | L46=win L44=win | 0/0 | Tools/out/playtest_20261216_1210_*.png | L011 Hearty Skewers: công thức mới 10 ghép, bếp 4x4; L012 kiểm lại sau khi đổi trái dừa |
| 2026-12-16 13:45 | 7ecbc06b | 0 | L49=win | 0/0 | Tools/out/playtest_20261216_1345_*.png | L104 Birthday Gift: reskin bỏ chữ/nhãn hiệu, 8 ghép, hộp 2 ngăn 3x5 |
| 2026-12-16 14:06 | 7ecbc06b | 0 | L50=win | 0/0 | Tools/out/playtest_20261216_1406_*.png | L102 Lavender Stationery Box: reskin lavender, 7 ghép, hộp 3x5 + 2x5 |
| 2026-12-16 14:24 | 7ecbc06b | 0 | L49=win L50=win | 0/0 | Tools/out/playtest_20261216_1424_*.png | L104, L102 vẽ lại style Ch1 (viền cacao), hộp mới + _top + khung_o |
| 2026-12-16 14:51 | 421d3e7c | 0 | L51=win | 0/0 | Tools/out/playtest_20261216_1451_*.png | L067 Christmas Present: vẽ lại style Ch1, 9 ghép, hộp 6x5 |
| 2026-12-16 15:08 | 421d3e7c | 0 | L49=win L50=win L51=win L52=win | 0/0 | Tools/out/playtest_20261216_1508_*.png | Ch9 49-52: mặt cute trả lại, L067 nền gỗ, L066 vẽ lại style Ch1 + 8 ghép |
| 2026-12-16 15:11 | 421d3e7c | 0 | L52=win | 0/0 | Tools/out/playtest_20261216_1511_*.png | L066: decor dời xuống hai góc trước hộp |
| 2026-12-16 15:14 | 421d3e7c | 0 | L52=win | 0/0 | Tools/out/playtest_20261216_1514_*.png | L066: nến decor dời ra dưới góc trái hộp |
| 2026-12-16 15:42 | 7181a55d | 0 | L53=win | 0/0 | Tools/out/playtest_20261216_1542_*.png | L065 Baby box: vẽ lại style Ch1, 7 ghép, hộp 6x5 |
| 2026-12-16 15:47 | 7181a55d | 0 | L53=win L54=win | 0/0 | Tools/out/playtest_20261216_1547_*.png | L065 decor to hơn; L101 Graduation Gift vẽ lại style Ch1, 7 ghép |
| 2026-12-16 16:49 | e121c6cb | 0 | L55=win | 0/0 | Tools/out/playtest_20261216_1649_*.png | L031 Little Greek: vẽ lại style Ch1, 8 ghép + 1 rác, kệ 3 tầng |
| 2026-12-16 16:52 | e121c6cb | 0 | L55=win | 0/0 | Tools/out/playtest_20261216_1652_*.png | L031: khay đồ hạ xuống dưới tủ thấp |
| 2026-12-16 16:55 | e121c6cb | 0 | L55=win | 0/0 | Tools/out/playtest_20261216_1655_*.png | L031: bỏ tủ thấp BG31_2 (chồng khay đồ) |
| 2026-12-16 17:03 | e121c6cb | 0 | L55=win | 0/0 | Tools/out/playtest_20261216_1703_*.png | L031: tủ thấp trở lại, kệ thu 0.78 + tâm 2.6 |
| 2026-12-16 17:06 | e121c6cb | 0 | L55=win | 0/0 | Tools/out/playtest_20261216_1706_*.png | L031: tủ thấp x0.8 đỡ tầng dưới |
| 2026-12-16 17:24 | 94871610 | 0 | L56=win | 0/0 | Tools/out/playtest_20261216_1724_*.png | L029 Around World: vẽ lại style Ch1, 9 ghép, kệ 3 ngăn |
| 2026-12-16 18:54 | 94871610 | 0 | L57=win | 0/0 | Tools/out/playtest_20261216_1854_*.png | L030 Kitchen Cozy: vẽ lại style Ch1, 7 ghép, tủ kệ 2 tầng + móc thớt |
| 2026-12-16 19:10 | 94871610 | 0 | L58=win | 0/0 | Tools/out/playtest_20261216_1910_*.png | L032 Night Shelf: vẽ lại style Ch1, 8 ghép + 1 rác, kệ 7 ngăn |
| 2026-12-16 19:55 | 94871610 | 0 | L55=win L56=win L57=win L58=win | 0/0 | Tools/out/playtest_20261216_1955_*.png | Ch10: đổi món công thức giữ lại |
| 2026-12-16 21:45 | fd85c054 | 0 | L58=win L59=win L60=win | 0/0 | Tools/out/playtest_20261216_2145_*.png | Ch10: 2 level mới Reading Nook, Vinyl Corner; Night Shelf hộp nhạc |
| 2026-12-16 22:07 | 9db08e84 | 0 | L61=win | 0/0 | Tools/out/playtest_20261216_2207_*.png | L053 Japanese Bento: vẽ lại style Ch1, 4 ghép, bento 2 ngăn |
| 2026-12-16 22:10 | 9db08e84 | 0 | L61=win | 0/0 | Tools/out/playtest_20261216_2210_*.png | L053: bỏ Bag05_top |
| 2026-12-16 22:27 | 9db08e84 | 0 | L62=win | 0/0 | Tools/out/playtest_20261216_2227_*.png | L054 Cute Onigiri: vẽ lại style Ch1, 5 ghép, bento 5x3 |
| 2026-12-16 22:33 | 9db08e84 | 0 | L61=win | 0/0 | Tools/out/playtest_20261216_2233_*.png | L053: món không mặt (Ch11) |
| 2026-12-16 23:09 | 9db08e84 | 0 | L61=win | 0/0 | Tools/out/playtest_20261216_2309_*.png | L053 bản 2 theo ảnh mẫu: 24 ô, 5 ghép |
| 2026-12-16 23:12 | 9db08e84 | 0 | L61=win | 0/0 | Tools/out/playtest_20261216_2312_*.png | L053: dời cơm nắm trong khay khỏi mép |
| 2026-12-16 23:34 | 9db08e84 | 0 | L63=win | 0/0 | Tools/out/playtest_20261216_2334_*.png | L056 Fried Box: vẽ lại style Ch1, 7 ghép, khay 4x4 |
| 2026-12-16 23:47 | 9db08e84 | 0 | L64=win | 0/0 | Tools/out/playtest_20261216_2347_*.png | L055 Gyoza Feast: vẽ lại style Ch1, 8 ghép |
| 2026-12-16 23:52 | 9db08e84 | 0 | L65=win | 0/0 | Tools/out/playtest_20261216_2351_*.png | L148 Fried Rice Box: vẽ lại style Ch1, 9 ghép |
| 2026-12-16 23:54 | 9db08e84 | 0 | L64=win | 0/0 | Tools/out/playtest_20261216_2354_*.png | L055: nền sáng |
| 2026-12-17 08:15 | 9db08e84 | 0 | L66=win | 0/0 | Tools/out/playtest_20261217_0815_*.png | L182 Sandwich Box: level mới, 10 ghép |
| 2026-12-17 09:05 | a076a7ae | 0 | L67=win | 0/0 | Tools/out/playtest_20261217_0905_*.png | L033 Garden Harvest Box: vẽ lại style Ch1, 4 ghép |
| 2026-12-17 09:08 | a076a7ae | 0 | L67=win | 0/0 | Tools/out/playtest_20261217_0908_*.png | L033: layout thùng gỗ mới |
| 2026-12-17 09:27 | a076a7ae | 0 | L68=win | 0/0 | Tools/out/playtest_20261217_0927_*.png | L036 Honey & Pantry: vẽ lại style Ch1, 5 ghép + rác |
| 2026-12-17 09:30 | a076a7ae | 0 | L68=win | 0/0 | Tools/out/playtest_20261217_0930_*.png | L036: món cắt lại từ bản nguồn |
| 2026-12-17 09:48 | a076a7ae | 0 | L69=win | 0/0 | Tools/out/playtest_20261217_0948_*.png | L034 Fresh Dairy Crate: vẽ lại style Ch1, 6 ghép |
| 2026-12-17 10:16 | a076a7ae | 0 | L70=win | 0/0 | Tools/out/playtest_20261217_1016_*.png | L035 Sweet Fruit Basket: vẽ lại style Ch1, 7 ghép |
| 2026-12-17 10:37 | a076a7ae | 0 | L71=win | 0/0 | Tools/out/playtest_20261217_1037_*.png | L183 Orchard Juice Crate: level mới, 8 ghép + rác |
| 2026-12-17 10:51 | a076a7ae | 0 | L72=win | 0/0 | Tools/out/playtest_20261217_1051_*.png | L184 Mill & Bakery: level mới, 9 ghép + rác |
| 2026-12-17 11:11 | a076a7ae | 0 | L73=win | 0/0 | Tools/out/playtest_20261217_1111_*.png | L145 Sticker Book: vẽ lại style Ch1, 4 ghép |
| 2026-12-17 11:26 | a076a7ae | 0 | L74=win | 0/0 | Tools/out/playtest_20261217_1126_*.png | L144 Nature Specimen Journal: vẽ lại style Ch1, 5 ghép + rác |
| 2026-12-17 11:29 | a076a7ae | 0 | L74=win | 0/0 | Tools/out/playtest_20261217_1129_*.png | L144: thu nhỏ bảng, hạ khay đồ |
| 2026-12-17 11:52 | a076a7ae | 0 | L75=win | 0/0 | Tools/out/playtest_20261217_1152_*.png | L090 Sweet Corner: 6 ghép + rác, thêm pin và sticker |
| 2026-12-17 13:41 | a076a7ae | 0 | L76=FAIL | 0/0 | Tools/out/playtest_20261217_1341_*.png | L089 Cozy Study reskin 6 ghep |
| 2026-12-17 13:43 | a076a7ae | 0 | L76=win | 0/0 | Tools/out/playtest_20261217_1343_*.png | L089 Cozy Study: 6 ghep, them den ban va chau sen da |
| 2026-12-17 14:02 | a076a7ae | 0 | L77=win | 0/0 | Tools/out/playtest_20261217_1402_*.png | L091 Calm Workspace: 7 ghep, loa, lo nuoc, chuot |
| 2026-12-17 14:04 | a076a7ae | 0 | L77=win | 0/0 | Tools/out/playtest_20261217_1404_*.png | L091: tai nghe bo chu L/R |
| 2026-12-17 14:34 | a076a7ae | 0 | L75=win | 0/0 | Tools/out/playtest_20261217_1434_*.png | L090 Sweet Corner: ve lai toan bo Ch1, ban hoc mint |
| 2026-12-17 14:40 | a076a7ae | 0 | L76=win | 0/0 | Tools/out/playtest_20261217_1440_*.png | L089 Cozy Study: ve lai toan bo Ch1, ban go mat ong |
| 2026-12-17 14:44 | a076a7ae | 0 | L76=win | 0/0 | Tools/out/playtest_20261217_1444_*.png | L089: doi chau xuong rong len tren phai |
| 2026-12-17 14:47 | a076a7ae | 0 | L77=win | 0/0 | Tools/out/playtest_20261217_1447_*.png | L091 Calm Workspace: ve lai toan bo Ch1, ban vien dao |
| 2026-12-17 14:49 | a076a7ae | 0 | L7=win | 0/0 | Tools/out/playtest_20261217_1449_*.png | L005 Gift With Love: ve lai mon goc con sot + nen |
| 2026-12-17 14:51 | a076a7ae | 0 | L8=win | 0/0 | Tools/out/playtest_20261217_1451_*.png | L006 Cozy Sleepover: ve lai mon goc con sot + nen |
| 2026-12-17 14:54 | a076a7ae | 0 | L10=win | 0/0 | Tools/out/playtest_20261217_1454_*.png | L007 Pretty in Pink: ve lai mon goc con sot + nen |
| 2026-12-17 14:56 | a076a7ae | 0 | L21=win | 0/0 | Tools/out/playtest_20261217_1456_*.png | L003 Makeup Box: ve lai mon goc con sot + nen |
| 2026-12-17 14:58 | a076a7ae | 0 | L2=win | 0/0 | Tools/out/playtest_20261217_1458_*.png | L004 Airport Ready: ve lai mon goc con sot + nen |
| 2026-12-17 15:03 | a076a7ae | 0 | L1=win L3=win L9=win | 0/0 | Tools/out/playtest_20261217_1503_*.png | L001 L002 L008: ve lai may anh + 3 nen |
| 2026-12-17 15:05 | a076a7ae | 0 | L77=win | 0/0 | Tools/out/playtest_20261217_1505_*.png | L091: lo hoa tulip cung lo tron |
| 2026-12-17 17:16 | 3bbfef2b | 0 | L78=win | 0/0 | Tools/out/playtest_20261217_1716_*.png | L146 Handmade Kit: ve lai toan bo Ch1, 7 ghep + rac |
| 2026-12-17 17:21 | 3bbfef2b | 0 | L78=win | 0/0 | Tools/out/playtest_20261217_1721_*.png | L146: sung ban keo gon hinh ¬ |
| 2026-12-17 17:44 | 3bbfef2b | 0 | L79=win | 0/0 | Tools/out/playtest_20261217_1744_*.png | L069 Sushi Craft: ve lai Ch1 (tru nen), 6 ghep |
| 2026-12-17 21:01 | 3bbfef2b | 0 | L79=win | 0/0 | Tools/out/playtest_20261217_2101_*.png | L069 nen BG41 ve lai |
| 2026-12-17 21:25 | 3bbfef2b | 0 | L80=win | 0/0 | Tools/out/playtest_20261217_2125_*.png | L071 Mise en place: thiet ke moi, ve lai Ch1, 6 ghep |
| 2026-12-17 22:39 | 3bbfef2b | 0 | L81=win | 0/0 | Tools/out/playtest_20261217_2239_*.png | L072 Sushi Platter: thiet ke moi, ve lai Ch1, 8 ghep |
| 2026-12-17 23:01 | 3bbfef2b | 0 | L82=win | 0/0 | Tools/out/playtest_20261217_2301_*.png | L070 Leaf Wrap Sushi: thiet ke moi, ve lai Ch1, 10 ghep |
| 2026-12-17 23:04 | 3bbfef2b | 0 | L82=win | 0/0 | Tools/out/playtest_20261217_2304_*.png | L070 doi trang tri vao trong |
| 2026-12-17 23:19 | 3bbfef2b | 0 | L83=win | 0/0 | Tools/out/playtest_20261217_2319_*.png | L185 Nigiri Counter: level moi, 12 ghep |
| 2026-12-17 23:25 | 3bbfef2b | 0 | L80=win L81=win L82=win L83=win | 0/0 | Tools/out/playtest_20261217_2325_*.png | Ch14: sua tieu de merge_book |
| 2026-12-18 08:13 | 3bbfef2b | 0 | L84=win | 0/0 | Tools/out/playtest_20261218_0813_*.png | L186 Chirashi Bowl: level moi cuoi Ch14, 12 ghep |
| 2026-12-18 09:19 | bac30e69 | 0 | L85=win | 0/0 | Tools/out/playtest_20261218_0919_*.png | L094 Blooming Corner: thiet ke moi, ve lai Ch1, 5 ghep |
| 2026-12-18 09:38 | bac30e69 | 0 | L86=win | 0/0 | Tools/out/playtest_20261218_0938_*.png | L093 Little Garden: thiet ke moi, ve lai Ch1, 6 ghep |
| 2026-12-18 09:53 | bac30e69 | 0 | L87=win | 0/0 | Tools/out/playtest_20261218_0953_*.png | L095 Garden Time: thiet ke moi, ve lai Ch1, 8 ghep |
| 2026-12-18 10:15 | bac30e69 | 0 | L88=win | 0/0 | Tools/out/playtest_20261218_1015_*.png | L096 Flower Stand: thiet ke moi, ve lai Ch1, 9 ghep |
| 2026-12-18 10:19 | bac30e69 | 0 | L88=win | 0/0 | Tools/out/playtest_20261218_1019_*.png | L096: doi decor ra goc duoi canh banh xe |
| 2026-12-18 10:35 | bac30e69 | 0 | L89=win | 0/0 | Tools/out/playtest_20261218_1035_*.png | L187 Herb Planter: level moi, 10 ghep |
| 2026-12-18 10:39 | bac30e69 | 0 | L89=win | 0/0 | Tools/out/playtest_20261218_1039_*.png | L187: doi decor vao trong man hinh |
| 2026-12-18 11:11 | bac30e69 | 0 | L90=win | 0/0 | Tools/out/playtest_20261218_1111_*.png | L188 Greenhouse Shelf: level moi, 10 ghep + 2 rac |
| 2026-12-18 11:35 | bac30e69 | 0 | L91=win | 0/0 | Tools/out/playtest_20261218_1135_*.png | L122 Charcuterie Board: thiet ke moi, ve lai Ch1, 5 ghep |
| 2026-12-18 11:44 | bac30e69 | 0 | L92=win | 0/0 | Tools/out/playtest_20261218_1144_*.png | L123 Matcha Cafe: thiet ke moi, ve lai Ch1, 8 ghep |
| 2026-12-18 11:48 | bac30e69 | 0 | L92=win | 0/0 | Tools/out/playtest_20261218_1148_*.png | L123: doi decor vao trong, tranh nut HUD |
| 2026-12-18 11:52 | bac30e69 | 0 | L93=win | 0/0 | Tools/out/playtest_20261218_1152_*.png | L121 Farmhouse Apple Tea: thiet ke moi, ve lai Ch1, 9 ghep |
| 2026-12-18 11:59 | bac30e69 | 0 | L94=win | 0/0 | Tools/out/playtest_20261218_1159_*.png | L050 Royal High Tea: thiet ke moi, ve lai Ch1, 12 ghep |
| 2026-12-18 12:03 | bac30e69 | 0 | L94=win | 0/0 | Tools/out/playtest_20261218_1203_*.png | L050: doi decor ra xa tieu de |
| 2026-12-18 12:43 | bac30e69 | 0 | L95=win | 0/0 | Tools/out/playtest_20261218_1243_*.png | L052 Mooncake Atelier: thiet ke moi, ve lai Ch1, 12 ghep |
| 2026-12-18 12:45 | bac30e69 | 0 | L95=win | 0/0 | Tools/out/playtest_20261218_1245_*.png | L052: chup lai man thang (lan truoc trang) |
| 2026-12-18 13:54 | 7aad4f85 | 0 | L96=win | 0/0 | Tools/out/playtest_20261218_1354_*.png | L051 Matcha & Croissant: thiet ke moi, ve lai Ch1, 11 ghep |
| 2026-12-18 14:01 | 7aad4f85 | 0 | L97=win | 0/0 | Tools/out/playtest_20261218_1401_*.png | L039 Spice Cabinet: thiet ke moi, ve lai Ch1, 11 ghep |
| 2026-12-18 14:06 | 7aad4f85 | 0 | L97=win | 0/0 | Tools/out/playtest_20261218_1406_*.png | L039: decor to hon, vao trong |
| 2026-12-18 14:21 | 7aad4f85 | 0 | L98=win | 0/0 | Tools/out/playtest_20261218_1421_*.png | L042 Medical Cabinet: thiet ke moi, ve lai Ch1, 9 ghep |
| 2026-12-18 14:25 | 7aad4f85 | 0 | L98=win | 0/0 | Tools/out/playtest_20261218_1425_*.png | L042: doi binh rua tay vao trong |
| 2026-12-18 14:42 | 7aad4f85 | 0 | L99=win | 0/0 | Tools/out/playtest_20261218_1442_*.png | L044 Toy storage: thiet ke moi, ve lai Ch1, 10 ghep |
| 2026-12-18 14:46 | 7aad4f85 | 0 | L99=win | 0/0 | Tools/out/playtest_20261218_1446_*.png | L044: itemScale 1.0, dieu xuong thap |
| 2026-12-18 14:50 | 7aad4f85 | 0 | L99=win | 0/0 | Tools/out/playtest_20261218_1450_*.png | L044: dieu nho hon, vao trong |
| 2026-12-18 14:54 | 7aad4f85 | 0 | L100=win | 0/0 | Tools/out/playtest_20261218_1454_*.png | L043 Desk drawers: thiet ke moi, ve lai Ch1, 10 ghep |
| 2026-12-18 15:32 | 7aad4f85 | 0 | L101=win | 0/0 | Tools/out/playtest_20261218_1532_*.png | L041 Bathroom Shelves: thiet ke moi, ve lai Ch1, 10 ghep |
| 2026-12-18 15:37 | 7aad4f85 | 0 | L101=win | 0/0 | Tools/out/playtest_20261218_1537_*.png | L041: ha decor xuong mat ke |
| 2026-12-18 15:41 | 7aad4f85 | 0 | L102=win | 0/0 | Tools/out/playtest_20261218_1541_*.png | L038 Kitchen Cupboard: thiet ke moi, ve lai Ch1, 10 ghep |
| 2026-12-18 15:46 | 7aad4f85 | 0 | L102=win | 0/0 | Tools/out/playtest_20261218_1546_*.png | L038: ha am dun + gio trung xuong noc tu |
| 2026-12-18 15:51 | 7aad4f85 | 0 | L103=win | 0/0 | Tools/out/playtest_20261218_1551_*.png | L076 Cheese Fondue: thiet ke moi, ve lai Ch1, 10 ghep |
| 2026-12-18 15:53 | 7aad4f85 | 0 | L104=win | 0/0 | Tools/out/playtest_20261218_1553_*.png | L075 Beef Wellington: thiet ke moi, ve lai Ch1, 10 ghep |
| 2026-12-18 15:58 | 7aad4f85 | 0 | L103=win | 0/0 | Tools/out/playtest_20261218_1558_*.png | L076: doi binh sua + gio banh mi vao trong |
| 2026-12-18 16:03 | 7aad4f85 | 0 | L103=win | 0/0 | Tools/out/playtest_20261218_1603_*.png | L076: dat lai decor theo ti le camera |
| 2026-12-18 16:38 | 7aad4f85 | 0 | L105=win | 0/0 | Tools/out/playtest_20261218_1638_*.png | L073 Sizzling Steak: thiet ke moi, ve lai Ch1, 10 ghep, chao gang khoa |
| 2026-12-18 16:42 | 7aad4f85 | 0 | L105=win | 0/0 | Tools/out/playtest_20261218_1642_*.png | L073: doi coi muoi tieu + gio khan vao trong |
| 2026-12-18 16:47 | 7aad4f85 | 0 | L106=win | 0/0 | Tools/out/playtest_20261218_1647_*.png | L074 Ratatouille: thiet ke moi, ve lai Ch1, 12 ghep |
| 2026-12-18 16:54 | 7aad4f85 | 0 | L107=win | 0/0 | Tools/out/playtest_20261218_1654_*.png | L009 Patio Grill Out: thiet ke moi, ve lai Ch1, 10 ghep |
| 2026-12-18 16:58 | 7aad4f85 | 0 | L107=win | 0/0 | Tools/out/playtest_20261218_1658_*.png | L009: doi binh chanh + ghe xep vao trong |
| 2026-12-18 17:05 | 7aad4f85 | 0 | L108=win | 0/0 | Tools/out/playtest_20261218_1705_*.png | L010 Whole Roast BBQ: thiet ke moi, ve lai Ch1, 11 ghep |
| 2026-12-18 17:09 | 7aad4f85 | 0 | L108=win | 0/0 | Tools/out/playtest_20261218_1709_*.png | L010: doi xo dua hau + khan caro khoi khay |
| 2026-12-18 17:15 | 7aad4f85 | 0 | L109=win | 0/0 | Tools/out/playtest_20261218_1715_*.png | L099 Autumn Basket: thiet ke moi, ve lai Ch1, 11 ghep |
| 2026-12-18 17:20 | 7aad4f85 | 0 | L109=win | 0/0 | Tools/out/playtest_20261218_1720_*.png | L099: doi gio tao + bi ngo vao trong |
| 2026-12-18 17:26 | 7aad4f85 | 0 | L110=win | 0/0 | Tools/out/playtest_20261218_1726_*.png | L097 Spring Bento: thiet ke moi, ve lai Ch1, 11 ghep |
| 2026-12-18 17:29 | 7aad4f85 | 0 | L109=win | 0/0 | Tools/out/playtest_20261218_1729_*.png | L099: binh giu nhiet ve lai thon |
| 2026-12-18 17:34 | 7aad4f85 | 0 | L110=win | 0/0 | Tools/out/playtest_20261218_1734_*.png | L097: day hop len, decor duoi hop |
| 2026-12-18 17:38 | 7aad4f85 | 0 | L110=win | 0/0 | Tools/out/playtest_20261218_1738_*.png | L097: decor len tren hop |
| 2026-12-18 23:16 | 8a4f10fd | 0 | L113=win L114=win L115=FAIL L116=win L117=win L118=FAIL L119=win L120=win L121=win L122=win L123=win L124=win L125=win L126=win L127=win L128=win L129=win L130=win L131=win L132=win L133=win L134=win L135=win L136=win L137=win L138=win L139=win L140=win L141=win L142=win | 0/2 | Tools/out/playtest_20261218_2316_*.png | LongDuna 27 level: kiem tra sau merge |
| 2026-12-18 23:30 | 8a4f10fd | 0 | L115=win L118=win | 0/0 | Tools/out/playtest_20261218_2330_*.png | LongDuna: L191 L192 sau Build dang ky |
| 2026-12-18 23:51 | 48bae0c7 | 0 | L111=win | 0/0 | Tools/out/playtest_20261218_2351_*.png | L100 Winter Treats art moi |
| 2026-12-18 23:56 | 48bae0c7 | 0 | L111=win | 0/0 | Tools/out/playtest_20261218_2356_*.png | L100 decor to hon |
| 2026-12-19 00:13 | 48bae0c7 | 0 | L112=win | 0/0 | Tools/out/playtest_20261219_0013_*.png | L098 Summer Picnic art moi |
| 2026-12-19 00:18 | 48bae0c7 | 0 | L112=win | 0/0 | Tools/out/playtest_20261219_0018_*.png | L098 doi decor vao trong |
| 2026-12-19 11:11 | 344a24a0 | 0 | L113=win L114=win L115=win L116=win | 0/0 | Tools/out/playtest_20261219_1111_*.png | Ch20 L113-116 art moi |
| 2026-12-19 11:19 | 344a24a0 | 0 | L113=win L115=win L116=win | 0/0 | Tools/out/playtest_20261219_1119_*.png | Ch20 sua luoi 115, decor 113/116 |
| 2026-12-19 11:26 | 344a24a0 | 0 | L113=win L115=win L116=win | 0/0 | Tools/out/playtest_20261219_1126_*.png | Ch20 decor vao trong |
| 2026-12-19 11:51 | 344a24a0 | 0 | L117=win | 0/0 | Tools/out/playtest_20261219_1151_*.png | L045 Sewing box art moi |
| 2026-12-19 11:56 | 344a24a0 | 0 | L117=win | 0/0 | Tools/out/playtest_20261219_1156_*.png | L045 decor goc duoi |
| 2026-12-19 12:01 | 344a24a0 | 0 | L117=win | 0/0 | Tools/out/playtest_20261219_1201_*.png | L045 decor vao trong |
| 2026-12-19 12:06 | 344a24a0 | 0 | L117=win | 0/0 | Tools/out/playtest_20261219_1206_*.png | L045 decor len |
| 2026-12-19 12:12 | 344a24a0 | 0 | L118=win | 0/0 | Tools/out/playtest_20261219_1212_*.png | L192 Photographer Bag art moi |
| 2026-12-19 12:39 | 344a24a0 | 0 | L119=win | 0/0 | Tools/out/playtest_20261219_1239_*.png | L119 Simple Breakfast art moi |
| 2026-12-19 12:44 | 344a24a0 | 0 | L119=win | 0/0 | Tools/out/playtest_20261219_1244_*.png | L119 decor goc duoi |
| 2026-12-19 13:05 | 344a24a0 | 0 | L120=win | 0/0 | Tools/out/playtest_20261219_1305_*.png | L120 ColdCut art moi |
| 2026-12-19 13:33 | 344a24a0 | 0 | L120=win L121=win | 0/0 | Tools/out/playtest_20261219_1333_*.png | L120 cellSize 0.76 + L118 Oatmeal art moi |
| 2026-12-19 13:39 | 344a24a0 | 0 | L120=win | 0/0 | Tools/out/playtest_20261219_1339_*.png | L120 cellSize 0.64 |
| 2026-12-19 13:45 | 344a24a0 | 0 | L120=win | 0/0 | Tools/out/playtest_20261219_1345_*.png | L120 frame 4096 import |
| 2026-12-19 13:53 | 344a24a0 | 0 | L122=win L123=win | 0/0 | Tools/out/playtest_20261219_1353_*.png | L082 L081 art moi |
| 2026-12-19 13:58 | 344a24a0 | 0 | L122=win | 0/0 | Tools/out/playtest_20261219_1358_*.png | L082 decor goc duoi |
| 2026-12-19 14:14 | 344a24a0 | 0 | L124=win | 0/0 | Tools/out/playtest_20261219_1414_*.png | L083 art moi |
| 2026-12-19 14:20 | 344a24a0 | 0 | L124=win | 0/0 | Tools/out/playtest_20261219_1420_*.png | L083 decor goc duoi |
| 2026-12-19 14:25 | 344a24a0 | 0 | L124=win | 0/0 | Tools/out/playtest_20261219_1425_*.png | L083 decor nang len |
| 2026-12-19 14:33 | 344a24a0 | 0 | L125=win L126=win | 0/0 | Tools/out/playtest_20261219_1433_*.png | L133 L134 art moi |
| 2026-12-19 14:49 | 344a24a0 | 0 | L127=win | 0/0 | Tools/out/playtest_20261219_1449_*.png | L136 art moi |
| 2026-12-19 14:56 | 344a24a0 | 0 | L128=win | 0/0 | Tools/out/playtest_20261219_1456_*.png | L135 art moi |
| 2026-12-19 15:04 | 344a24a0 | 0 | L129=win | 0/0 | Tools/out/playtest_20261219_1504_*.png | L078 art moi |
| 2026-12-19 15:10 | 344a24a0 | 0 | L130=win | 0/0 | Tools/out/playtest_20261219_1510_*.png | L079 art moi |
| 2026-12-19 15:16 | 344a24a0 | 0 | L128=win | 0/0 | Tools/out/playtest_20261219_1516_*.png | L135 cat lai 4 hinh |
