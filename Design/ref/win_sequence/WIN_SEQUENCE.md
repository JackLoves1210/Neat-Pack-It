# Màn end game (thắng) theo video tham khảo

Nguồn: `reference.mp4` (9 giây, quay từ game gốc, level giỏ picnic sandwich + nước chanh). Bảng khung hình có ghi thời điểm: `timeline.png`.
Người dùng yêu cầu làm màn thắng của Neat Pack theo đúng trình tự này. Phần quảng cáo (banner, thanh trượt dưới nút Next) và chữ BANDICAM **không** làm.

## Trình tự (mốc tính từ lúc đặt món cuối; trong video món cuối vào ô lúc ~1.0s, nên mốc video = mốc dưới + 1.0s)

| Mốc | Việc | Ghi chú dựng |
|---|---|---|
| 0 → ~0.25s | Đặt món cuối, món nảy vào ô như bình thường. | `OnWin` bắn như hiện tại. |
| ~0.25s | **Ẩn HUD**: đồng hồ + thanh sao, nút Hint/Reset/Home, các nút cheat, khay (tray) trống. | Fade nhanh ~0.2s. |
| ~0.5 → 1.75s | **Đồ trang trí khi thắng bay vào** quanh bàn, lần lượt từng món (cách nhau ~0.1s): mỗi món scale 0 → 1.1 → 1 (hoặc trượt vào từ mép màn) + fade. Trong video: đĩa croissant, khăn kẻ ô, cà chua, bát salad, bát hoa quả, 2 chiếc lá. | Art đã có sẵn: `Assets/_Game/Art/Ingame/<theme>/<level>/4_trang_tri_khi_thang/*.png` (167 level có thư mục này), **code hiện chưa dùng**. Cần thêm vào LevelArtSO + vị trí từng món (lấy từ dữ liệu gốc nếu có, nếu không thì đặt tay trong Layouts). |
| ~1.75 → 3.0s | **Khung ngắm máy ảnh**: một ô vuông sáng hơn (lớp trắng mờ ~20–25%) phủ bàn + một ít trang trí; 4 góc ô có viền chữ L màu trắng; giữa ô có dấu ngắm lấy nét (4 góc nhỏ) và dấu `+` lệch phải. Phần ngoài ô giữ nguyên. | Khung là vùng sẽ được chụp. Có thể cho khung co nhẹ từ to xuống đúng cỡ (~0.3s) rồi đứng yên. |
| ~3.0s | **Chớp trắng** toàn màn (alpha 0 → 1 → 0 trong ~0.25s) + âm thanh chụp ảnh. | Chụp ảnh đúng vùng khung ngắm **ngay trước chớp**: `ScreenCapture.CaptureScreenshotAsTexture` cuối frame, hoặc render camera vào RenderTexture rồi cắt vùng khung. Không chụp UI. |
| ~3.25s | **Thẻ ảnh (PopupWin)** hiện trên nền tối (đen ~70%, vẫn thấy bàn mờ phía sau): thẻ trượt/scale từ nhỏ lên. Trên cùng có ruy băng "Completed". Trong thẻ: **ảnh vừa chụp** (vuông, bo góc), dưới ảnh là hàng **3 tim** (số tim = số sao, tim xám là chưa đạt), dòng caption, dòng hashtag màu xanh lá. Góc trên phải màn: bộ đếm tim/coin. | Thay `art.winPhoto` (ảnh vẽ sẵn `8_anh_thang_that`) bằng texture vừa chụp. Ảnh vẽ sẵn chỉ còn làm dự phòng khi chụp lỗi. Lưu texture chụp cho Sticker Book (GDD: `StageWins/<stage>.png`). |
| ~3.6s | **Nút Next** fade + scale vào dưới thẻ. | Nút Next nảy nhẹ như hiện tại. |
| sau đó | Đứng yên, **lấp lánh** (sao 4 cánh nhỏ) nhấp nháy ngẫu nhiên quanh mép thẻ. | Dùng ParticleImage hoặc vài Image + DOTween. |

## Khác với code hiện tại (`Assets/_Game/Scripts/UI/PopupWin.cs`, `GameController.HandleWin`)

1. Hiện tại thắng xong chờ `winDelay` rồi mở PopupWin ngay: thiếu ẩn HUD, trang trí bay vào, khung ngắm, chớp, chụp ảnh.
2. Ảnh trong thẻ đang là ảnh vẽ sẵn `8_anh_thang_that` (nhiều level không có → khung trống). Theo video phải là **ảnh chụp bàn thật** kèm trang trí, nên mọi level đều có ảnh.
3. `4_trang_tri_khi_thang` chưa được nạp ở đâu cả.
4. Popup hiện có 3 sao + nút Home + "+N coins" + "Level N / tên level"; video dùng 3 tim, chỉ có nút Next, không có tên level trong thẻ. Giữ nút Home hay không: hỏi người dùng/điều phối trước khi bỏ.

## Kiểm

- Bot chơi vài level (có và không có `4_trang_tri_khi_thang`, 1 lưới và nhiều lưới) bằng `Tools/playsol.py`, chụp ảnh thẻ thắng: ảnh trong thẻ phải là bàn đã xếp xong kèm trang trí, không dính HUD.
- Chơi 2 lần liên tiếp (domain reload tắt): trang trí, overlay, texture chụp phải được dọn khi sang level sau (despawn qua pool, `Destroy` texture cũ).
