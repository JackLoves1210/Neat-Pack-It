# Mẫu `Design/SPEC.md` — bản chốt thiết kế

Rút từ GDD trước khi code. Ngắn, dạng bảng; mỗi luật/hằng số có **nguồn** (mục/dòng GDD hoặc "Giả định").
Người sau đọc SPEC là đủ để viết lại luật, không cần đọc lại GDD.

```markdown
# SPEC — ‹Tên game›

Nguồn: Design/GDD.md (‹ngày/bản›) · Art: Design/Art (‹N› file)

## 1. Tóm tắt
- Thể loại: ‹puzzle sắp xếp / match-3 / idle / runner...›
- Core loop (1–3 câu): ‹người chơi làm gì → được gì›
- Màn hình: ‹dọc 1080x1920 / ngang 1920x1080›
- Phạm vi bản này: ‹VD: 30 level, không ads/IAP, không tutorial›

## 2. Entity
| Entity | Mô tả | Art | Pool? | PoolType |
|---|---|---|---|---|
| Tile | ô trên bàn 8x8 | Art/Tiles/tile_*.png | có | Tile |
| Board | khung bàn | Art/UI/board.png | không (tĩnh trong scene) | — |

## 3. Luật và hằng số
| # | Luật / hằng số | Giá trị | Tên trong code | Nguồn |
|---|---|---|---|---|
| L1 | Kích thước bàn | 8 x 8 | `XxxConst.BoardSize` | GDD §2.1 |
| L2 | Ghép ≥ 3 ô cùng màu thì nổ | 3 | `XxxConst.MinMatch` | GDD §2.3 |
| L3 | Số lượt mỗi level | theo level (JSON `moves`) | `LevelModel.moves` | GDD §3 |

## 4. State machine của một ván
```
Idle ──chạm ô hợp lệ──▶ Animating ──xong──▶ CheckEnd ──thắng──▶ Win
                                              ├─thua──▶ Lose
                                              └─còn──▶ Idle
```
- Input chỉ nhận ở `Idle`.

## 5. Thắng / thua
- Thắng: ‹điều kiện chính xác›
- Thua: ‹điều kiện chính xác, kiểm sau mỗi thao tác hay theo thời gian›
- Thứ tự kiểm khi cùng lúc: ‹VD: thắng trước thua›

## 6. Dữ liệu level (JSON)
```json
{ "id": 1, "moves": 20, "cells": [[0,1,2],[...]] }
```
| Trường | Kiểu | Ý nghĩa, đơn vị, hệ toạ độ |
|---|---|---|
| cells | int[][] | hàng 0 = dưới cùng, giá trị = màu (0 = trống) |

Nguồn level: ‹có sẵn trong GDD / sinh bằng bot (dải win-rate)›. Số level: ‹N›. Loop từ level: ‹index›.

## 7. Input
- Thao tác: ‹chạm / kéo / giữ›, trên ‹object nào›. Chạm ngoài vùng: ‹bỏ qua›.

## 8. UI
| Màn | Nội dung | Mở khi |
|---|---|---|
| GamePlay (HUD) | Level, coin, số lượt, nút cài đặt | vào level |
| PopupWin | ‹…› | thắng |
| PopupLose | lý do thua, chơi lại | thua |

## 9. Art map
| File gốc (Design/Art) | Chép tới (Assets/_Game/Art) | Dùng cho | Ghi chú (9-slice, pivot, kích thước world) |
|---|---|---|---|
| tile_red.png | Tiles/tile_red.png | Tile màu 1 | 1 x 1 unit |

Art còn thiếu → placeholder: ‹liệt kê›.

## 10. Âm thanh
| SFXType | File | Khi nào |
|---|---|---|

## 11. Chưa rõ → Giả định
| # | Câu hỏi | Giả định đã dùng | Người dùng đã xác nhận? |
|---|---|---|---|
```
