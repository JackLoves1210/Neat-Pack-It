# Chapter 2 "Sweet Gifts" — plan 2 level mới (chờ duyệt)

Trạng thái: **bản nháp chờ người dùng duyệt**. Chưa có file level trong `Assets/`, chưa nhờ Art vẽ.
Bản nháp dữ liệu đã chạy bot (`Tools/simfast`) và thắng được.

## Thứ tự level

Chapter 2 hiện có 4 level và còn thiếu đúng 2 (`"missing": 2` trong `Design/chapters.json`), nên thêm 2 level này là vừa đủ 6.

| Thứ tự chơi | stageId | file | Tên | Ghi chú |
|---|---|---|---|---|
| 7 | sweetgifts-a | level_005 | Gift With Love | giữ nguyên |
| 8 | sweetgifts-d | level_006 | Cozy Sleepover | giữ nguyên |
| 9 | sweetgifts-b | level_008 | Bunny Surprise | giữ nguyên |
| 10 | sweetgifts-c | level_007 | Pretty in Pink | giữ nguyên |
| **11** | **sweetgifts-e** | **level_170** | **Sweet Valentine** | mới, 3 lần ghép |
| **12** | **sweetgifts-f** | **level_171** | **Christmas Morning** | mới, 5 lần ghép |

Hệ quả: mọi level từ chapter 3 trở đi lùi 2 số (Garden Picnic từ Level 11 thành Level 13). Không level nào đổi chapter, vì mỗi chapter vẫn bắt đầu ở bội số của 6.

Phương án khác (nếu muốn độ khó tăng dần): đưa "Pretty in Pink" (khó nhất, 5 ngăn) xuống cuối thành Level 12, Valentine là 10, Noel là 11.

## Level 11 — Sweet Valentine (hộp quà hình trái tim)

**Hộp:** hộp trái tim đỏ hồng nhìn từ trên xuống, có chiều sâu, mặt trước có nơ. Art folder `02_Sweet_Gifts/L170_sweetgifts-e`.

**Lưới:** một lưới 5x5, 18 ô dùng được, 7 ô inactive tạo hình tim (toạ độ `x,y`, y=0 là hàng dưới cùng):

```
y=4   X X . X X
y=3   X X X X X
y=2   X X X X X
y=1   . X X X .
y=0   . . X . .
```

Inactive: `2,4`, `0,1`, `4,1`, `0,0`, `1,0`, `3,0`, `4,0`.

**Khay 6x4, 11 món (21 ô):**

| Món | Cỡ | Vai trò |
|---|---|---|
| `khaysocolathieu_2x2` | 2x2 | khay socola còn thiếu 1 viên |
| `viensocola_1x1` | 1x1 | viên socola |
| `nenthomchuathap_1x2` | 1x2 | nến thơm chưa thắp |
| `hopdiem_1x1` | 1x1 | hộp diêm |
| `phongbithu_2x1` | 2x1 | phong bì thư chưa niêm |
| `condausap_1x1` | 1x1 | con dấu sáp |
| `bohoahong_2x2` | 2x2 | bó hoa hồng (không ghép) |
| `banhmacaron_2x1` | 2x1 | hàng bánh macaron (không ghép) |
| `thanhsocola_2x1` | 2x1 | thanh socola (không ghép) |
| `keongoisao_1x1` | 1x1 | kẹo ngôi sao (không ghép) |
| `nuhoahong_1x1` | 1x1 | nụ hồng (không ghép) |

**Công thức (3, đều bắt buộc, một chiều):**
1. `viensocola_1x1` → `khaysocolathieu_2x2` ⇒ `hopsocola_2x2`
2. `hopdiem_1x1` → `nenthomchuathap_1x2` ⇒ `nenthomdathap_1x2`
3. `condausap_1x1` → `phongbithu_2x1` ⇒ `phongbidaniem_2x1`

Vì sao bắt buộc: khay có 21 ô đồ, hộp chỉ 18 ô; mỗi lần ghép bớt 1 ô, nên phải ghép đủ 3 lần.

**Lời giải ngắn nhất (11 bước):** ghép 3 công thức, rồi xếp:

```
y=4   S S . H H      S = hopsocola_2x2      H = bohoahong_2x2
y=3   S S N H H      N = nenthomdathap_1x2
y=2   P P N M M      P = phongbidaniem_2x1  M = banhmacaron_2x1
y=1   . T T K .      T = thanhsocola_2x1    K = keongoisao_1x1
y=0   . . R . .      R = nuhoahong_1x1
```

**Trang trí lúc thắng (8 món):** bó hồng nhỏ, 2 cánh hoa hồng rơi, ruy băng đỏ uốn lượn, hộp quà nhỏ thắt nơ, kẹo bọc giấy, 2 lấp lánh hồng và kem.

**Điểm cần bạn quyết:** luật art hiện tại là "không vẽ trái tim, dùng ngôi sao". Plan này chỉ cho **hộp** mang hình tim (theo yêu cầu), còn các món và đồ trang trí vẫn không có tim. Nếu bạn cho phép tim trên cả món Valentine (viên socola hình tim, kẹo tim), mình đổi `keongoisao_1x1` thành kẹo tim.

## Level 12 — Christmas Morning (hộp quà Noel)

**Hộp:** hộp chữ nhật đỏ viền xanh lá, có chiều sâu, mặt trước thắt nơ vàng kem, mép có vài lá nhựa ruồi. Art folder `02_Sweet_Gifts/L171_sweetgifts-f`.

**Lưới:** một lưới 6x4, 24 ô, không có ô inactive.

**Khay 6x5, 13 món (30 ô, đầy khay):**

| Món | Cỡ | Vai trò |
|---|---|---|
| `caythongnho_2x3` | 2x3 | cây thông mini chưa trang trí |
| `cuondenled_1x1` | 1x1 | cuộn dây đèn |
| `ngoisaodinh_1x1` | 1x1 | ngôi sao gắn đỉnh |
| `tatnoel_2x2` | 2x2 | chiếc tất Noel rỗng |
| `keogay_1x2` | 1x2 | kẹo gậy |
| `vongnguyetque_2x2` | 2x2 | vòng nguyệt quế trơn |
| `chuongvang_1x1` | 1x1 | đôi chuông vàng |
| `coccacao_1x2` | 1x2 | cốc cacao nóng |
| `keodeo_1x1` | 1x1 | kẹo dẻo marshmallow |
| `munoel_2x2` | 2x2 | mũ Noel (không ghép) |
| `daykimtuyen_2x1` | 2x1 | dây kim tuyến (không ghép) |
| `quathong_1x1` | 1x1 | quả thông (không ghép) |
| `quachau_1x1` | 1x1 | quả châu (không ghép) |

**Công thức (5, đều bắt buộc, một chiều):**
1. `cuondenled_1x1` → `caythongnho_2x3` ⇒ `caythongcoden_2x3`
2. `ngoisaodinh_1x1` → `caythongcoden_2x3` ⇒ `caythonghoanchinh_2x3` (phải quấn đèn trước)
3. `keogay_1x2` → `tatnoel_2x2` ⇒ `tatnoelcokeo_2x2`
4. `chuongvang_1x1` → `vongnguyetque_2x2` ⇒ `vongnguyetquecochuong_2x2`
5. `keodeo_1x1` → `coccacao_1x2` ⇒ `coccacaokeodeo_1x2`

Vì sao bắt buộc: khay có 30 ô đồ, hộp 24 ô; 5 lần ghép bớt đúng 6 ô (kẹo gậy 2 ô), thiếu lần nào cũng không xếp hết.

**Lời giải ngắn nhất (13 bước):** ghép 5 công thức (đèn trước, sao sau), rồi xếp:

```
y=3   C C T T V V     C = caythonghoanchinh_2x3   T = tatnoelcokeo_2x2
y=2   C C T T V V     V = vongnguyetquecochuong_2x2
y=1   C C M M O Q     M = munoel_2x2   O = coccacaokeodeo_1x2   Q = quathong_1x1
y=0   D D M M O B     D = daykimtuyen_2x1   B = quachau_1x1
```

**Trang trí lúc thắng (8 món):** hộp quà đỏ nơ xanh, hộp quà xanh nơ đỏ, cành nhựa ruồi, bánh quy ngôi sao, kẹo gậy bắt chéo, bông tuyết, 2 lấp lánh vàng.

## Kiểm tra trùng công thức trong chapter 2

- Đã có: buộc ruy băng vào váy và khăn (L7, L8), bỏ lọ kem vào hộp (L7), đan len (L8), gắn ảnh vào khung (L8), thiệp vào phong bì, đậy nắp hộp, gói giấy lụa (L9), các công thức trang điểm (L10).
- Mới: lấp viên socola vào khay, thắp nến bằng diêm, đóng dấu sáp, quấn đèn và gắn sao cho cây thông, nhét kẹo gậy vào tất, gắn chuông lên vòng nguyệt quế, thả kẹo dẻo vào cacao. Không công thức nào lặp ý với 4 level cũ.
- Gần nhau nhất: "đóng dấu sáp phong bì" (L11) và "thiệp vào phong bì" (L9) cùng dùng phong bì nhưng thao tác khác nhau.

## Luật art áp dụng

Không người (mũ Noel và tất không kèm nhân vật), không trái tim (trừ dáng hộp Level 11), không chữ/số/logo; đồ vật được vẽ mặt và mắt (luật "không mặt/mắt" đã bỏ từ 2026-12-13), tranh gốc vẽ bằng ChatGPT cùng kiểu chapter 2 (viền nâu cacao, pastel, phẳng mềm).

## Sau khi duyệt

1. GD đưa `level_170.json`, `level_171.json` vào `Assets/_Game/Levels`, thêm vào `Design/chapters.json` và `Design/merge_book.md`.
2. Art vẽ hộp (có `_top` và `khung_o`), món, món sau ghép, trang trí lúc thắng, nền.
3. GD viết LayoutOverride, Build, chơi thử bằng bot; báo Dev nếu cần sửa code (lưới hình tim dùng ô inactive nên dự kiến không cần).
