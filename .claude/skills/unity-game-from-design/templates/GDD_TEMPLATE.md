# ‹Tên game› — Thiết kế gameplay

> Mẫu cho designer. Đặt file này ở `Design/GDD.md`, art ở `Design/Art/`, âm thanh ở `Design/Audio/`.
> Không cần điền hết: phần nào chưa có thì để trống, AI sẽ hỏi hoặc tự đặt giả định và ghi lại.
> Càng ghi **số cụ thể** và **điều kiện chính xác** thì game càng đúng ý.

## 1. Tổng quan
- Thể loại: ‹VD: puzzle sắp xếp, match-3, merge, idle, hyper-casual›
- Một câu mô tả: ‹người chơi làm gì, để đạt được gì›
- Màn hình: ‹dọc / ngang›
- Game tham khảo về cảm giác (không sao chép): ‹…›

## 2. Luật chơi
### 2.1 Bàn chơi / không gian
‹kích thước lưới, vật thể có trên màn, vị trí›

### 2.2 Thao tác
‹chạm / kéo / giữ vào cái gì; thao tác không hợp lệ thì sao›

### 2.3 Điều gì xảy ra sau mỗi thao tác
‹từng bước theo thứ tự: di chuyển → kiểm tra ghép → xoá → rơi → sinh mới...›

### 2.4 Thắng
‹điều kiện chính xác›

### 2.5 Thua
‹điều kiện chính xác: hết lượt / hết giờ / đầy ô...›

### 2.6 Hằng số
| Tên | Giá trị | Ghi chú |
|---|---|---|
| ‹Const_Board_Width› | ‹8› | |

## 3. Level
- Số level bản đầu: ‹VD: 30›
- Độ khó tăng thế nào: ‹thêm màu, ít lượt hơn, thêm chướng ngại...›
- Có sẵn dữ liệu level không: ‹có (đính kèm bảng/JSON) / không (để AI sinh và cho bot kiểm)›
- Hết level thì: ‹lặp lại từ level N›
- Mẫu một level (nếu có):
```
‹VD: lưới ký tự, R=đỏ, G=xanh, .=trống›
```

## 4. Phần thưởng / kinh tế (nếu có)
‹coin khi thắng, dùng coin để làm gì›

## 5. UI
| Màn | Có gì |
|---|---|
| HUD trong level | ‹level, lượt còn lại, coin, nút cài đặt› |
| Thắng | ‹…› |
| Thua | ‹…› |
| Khác | ‹Home, shop... — bỏ nếu chưa cần› |

## 6. Art
Đặt ở `Design/Art/`. Đặt tên theo nhóm giúp AI map nhanh (không bắt buộc — AI sẽ mở ảnh ra xem):

| Nhóm | Gợi ý tên file | Ghi chú |
|---|---|---|
| Nền | `bg_main.png` | ≥ 1242x2688 để phủ máy dài / iPad |
| Vật thể gameplay | `item_<tên>.png`, `tile_<màu>.png` | nền trong suốt, cùng kích thước mỗi nhóm |
| UI | `ui_btn_<màu>.png`, `ui_panel.png`, `ui_icon_<tên>.png` | khung co giãn: ghi "9-slice" + viền bao nhiêu px |
| Hiệu ứng | `fx_<tên>.png` | |

Art nào chưa có → AI dùng hình khối placeholder, sau chỉ cần chép đè đúng tên rồi Build lại.

## 7. Âm thanh (nếu có)
`Design/Audio/`: `sfx_click`, `sfx_win`, `sfx_lose`, `sfx_<hành động>`, nhạc nền `bgm_main`.

## 8. Ngoài phạm vi bản này
‹VD: ads, IAP, tutorial, đa ngôn ngữ — liệt kê để AI không làm›
