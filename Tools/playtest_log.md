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
