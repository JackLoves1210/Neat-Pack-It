# Nhật ký play test

Mỗi dòng = một lần chạy `bash Tools/playtest.sh`. Trước khi chạy lại, xem dòng cuối: nếu art/code của level chưa đổi từ lần đó thì dùng lại ảnh ghép.

| Lúc | HEAD | Build | Kết quả | Lỗi Console (trước/sau) | Ảnh ghép | Ghi chú |
|---|---|---|---|---|---|---|
| 2026-12-13 00:07 | c5f8c3a2 | 0 | L1=win L2=win L3=win L4=win L5=win L6=win | 0/0 | Tools/out/playtest_20261213_0007_*.png | Art sua net ngang _top L2/4/5/6, ha tham L6; GD can lai luoi L2 (cellPx 196) |
| 2026-12-13 00:19 | 7f50b984 | 1 | L1=win | 0/1 | Tools/out/playtest_20261213_0019_*.png | L1: itemScale 1.07 (mon do to hon), ho tro khung_o; vali moi chua co |
| 2026-12-13 00:23 | 7f50b984 | 1 | L1=win L3=win | 0/0 | Tools/out/playtest_20261213_0023_*.png | decor thang om sat vali (decorTuck 0.22, decorBleed 0.3) |
