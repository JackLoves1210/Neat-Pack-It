# Chapter 3 "Picnic Day" — plan 2 level mới (chờ duyệt)

Trạng thái: **bản nháp chờ người dùng duyệt**. Chưa thêm vào `Design/chapters.json`, chưa nhờ Art vẽ, chưa commit.
File nháp đã chạy bot `Tools/simfast` và thắng: `Design/pending_levels/level_172.json`, `level_173.json` (lời giải bot: `sol_172.txt`, `sol_173.txt` cùng thư mục).
File nháp để ngoài `Assets/` vì Build từ chối thứ tự chapter nếu có level chưa nằm trong chapter nào.

## Thứ tự level

Chapter 3 có 4 level và thiếu đúng 2 (`"missing": 2`), nên hai level mới là Level 17 và 18, cuối chapter. Các chapter sau lùi 2 số, không level nào đổi chapter.

| Thứ tự chơi | stageId | file | Tên | Số lần ghép |
|---|---|---|---|---|
| 13 | picnic-a | level_162 | Garden Picnic | 3 |
| 14 | picnic-b | level_163 | Homemade Sandwich | 4 |
| 15 | picnic-c | level_164 | Beach Brunch | 4 |
| 16 | picnic-d | level_165 | Sweet Sunset | 6 |
| **17** | **picnic-i** | **level_172** | **Meadow Blanket** | 6 |
| **18** | **picnic-j** | **level_173** | **Hilltop Backpack** | 9 |

## Level 17 — Meadow Blanket (thảm picnic)

**Khung:** thảm picnic caro đỏ kem trải trên cỏ, nhìn từ trên xuống, góc trên phải gấp lật lên (để lộ mặt dưới của thảm). Không phải hộp nên không có `_top`; viền thảm có tua rua. Art folder `99_ngoai_lineup/L172_picnic-i` (cùng chỗ với 4 level picnic hiện có).

**Cơ chế mới trong chapter:** lưới hình lạ có ô inactive, và **công cụ dùng 2 lần** (bình nước cam rót được 2 cốc rồi biến mất).

**Lưới:** một lưới 6x4, bỏ 3 ô ở góc gấp, còn 21 ô (`x,y`, y=0 là hàng dưới cùng):

```
y=3   X X X X . .
y=2   X X X X X .
y=1   X X X X X X
y=0   X X X X X X
```

Inactive: `4,3`, `5,3`, `5,2`.

**Khay 6x5, 16 món (27 ô):**

| Món | Cỡ | Vai trò |
|---|---|---|
| `binhnuoccam_1x2` | 1x2 | bình nước cam, công cụ `usableTimes: 2` |
| `coctrong_1x1` (2 cái) | 1x1 | cốc rỗng |
| `diabanhquygion_2x1` | 2x1 | đĩa bánh quy giòn |
| `latphomai_1x1` | 1x1 | lát phô mai |
| `banhwaffle_2x2` | 2x2 | bánh waffle |
| `lomutvietquat_1x1` | 1x1 | lọ mứt việt quất |
| `banhpie_2x2` | 2x2 | bánh pie trơn |
| `hopkemtuoi_1x1` | 1x1 | hộp kem tươi |
| `quaanhdao_1x1` | 1x1 | chùm anh đào |
| `chumnho_2x1` | 2x1 | chùm nho (không ghép) |
| `binhgiunhiet_1x2` | 1x2 | bình giữ nhiệt (không ghép) |
| `cuondaonia_1x2` | 1x2 | cuộn dao nĩa bọc vải (không ghép) |
| `banhpretzel_1x1` | 1x1 | bánh pretzel (không ghép) |
| `quale_1x1` | 1x1 | quả lê (không ghép) |
| `quacam_1x1` | 1x1 | quả cam (không ghép) |

**Công thức (5 rule, 6 lần ghép, đều bắt buộc, một chiều):**
1. `binhnuoccam_1x2` → `coctrong_1x1` ⇒ `cocnuoccam_1x1` + trả lại `binhnuoccam_1x2` (dùng 2 lần cho 2 cốc, hết lượt thì bình biến mất)
2. `latphomai_1x1` → `diabanhquygion_2x1` ⇒ `banhquyphomai_2x1`
3. `lomutvietquat_1x1` → `banhwaffle_2x2` ⇒ `banhwafflemut_2x2`
4. `hopkemtuoi_1x1` → `banhpie_2x2` ⇒ `banhpiekem_2x2`
5. `quaanhdao_1x1` → `banhpiekem_2x2` ⇒ `banhpieanhdao_2x2` (phải phủ kem trước)

Vì sao bắt buộc: khay có 27 ô đồ, thảm 21 ô. Bình nước cam chiếm 2 ô và chỉ biến mất khi rót đủ 2 lần; 4 lần ghép còn lại mỗi lần bớt 1 ô. Thiếu lần nào cũng còn thừa đồ trong khay.

**Lời giải ngắn nhất (17 bước):** ghép 6 lần, rồi xếp:

```
y=3   W W P P . .      W = banhwafflemut_2x2   P = banhpieanhdao_2x2
y=2   W W P P T .      T = binhgiunhiet_1x2
y=1   Q Q N N T D      Q = banhquyphomai_2x1   N = chumnho_2x1   D = cuondaonia_1x2
y=0   c c z l o D      c = cocnuoccam_1x1 (x2)  z = pretzel   l = lê   o = cam
```

**Trang trí lúc thắng (9 món):** giỏ hoa dại, mũ rơm, chiếc diều nhỏ, bó hoa cúc, con bướm, quả bóng vải, đôi dép sandal, 2 lấp lánh vàng và xanh lá.

## Level 18 — Hilltop Backpack (ba lô picnic 3 ngăn)

**Khung:** ba lô picnic mở phẳng nhìn từ trên xuống, màu xanh ô liu viền da nâu, gồm 3 ngăn kích cỡ khác nhau. Art folder `99_ngoai_lineup/L173_picnic-j`.

**Cơ chế mới trong chapter:** 3 ngăn khác cỡ, **ngăn giữ lạnh có tag** (chỉ nhận đồ lạnh, đồ lạnh chỉ vào ngăn này), **công cụ dùng 3 lần** (cuộn giấy bạc), và **một rule ra 2 món** (túi kẹo dẻo + que xiên ra 2 xiên kẹo).

**Lưới (26 ô, không có ô inactive):**

| Lưới | Cỡ | Vai trò | Gợi ý vị trí |
|---|---|---|---|
| `Grid_1` | 4x4 | ngăn chính | giữa |
| `Grid_2` | 3x2, `tag: "lanh"` | ngăn giữ lạnh (lót bạc xanh, có hình bông tuyết) | dưới ngăn chính |
| `Grid_3` | 1x4 | túi hông đựng chai | bên phải ngăn chính |

**Khay 6x6, 18 món (35 ô):**

| Món | Cỡ | Vai trò |
|---|---|---|
| `cuongiaybac_1x2` | 1x2 | cuộn giấy bạc, công cụ `usableTimes: 3` |
| `banhburrito_2x1` | 2x1 | burrito chưa gói |
| `banhmibotoi_2x1` | 2x1 | bánh mì bơ tỏi chưa gói |
| `khoailang_1x1` | 1x1 | khoai lang chưa gói |
| `tuikeodeo_2x2` | 2x2 | túi kẹo dẻo marshmallow |
| `quexien_1x2` | 1x2 | bó que xiên |
| `hopcomnam_2x2` | 2x2 | hộp cơm nắm trắng |
| `laronbien_1x1` | 1x1 | lá rong biển |
| `lohatme_1x1` | 1x1 | lọ hạt mè |
| `totsalad_2x2` | 2x2 | tô salad (tag lạnh) |
| `chaisottron_1x1` | 1x1 | chai sốt trộn |
| `binhlacsua_1x2` | 1x2 | bình lắc sữa (tag lạnh) |
| `quaxoai_1x1` | 1x1 | quả xoài |
| `binhnuocthethao_1x2` | 1x2 | bình nước thể thao |
| `viensui_1x1` | 1x1 | ống viên sủi |
| `ongnhom_1x2` | 1x2 | ống nhòm (không ghép) |
| `thanhnangluong_2x1` | 2x1 | thanh ngũ cốc (không ghép) |
| `quabo_1x1` | 1x1 | quả bơ (không ghép) |

**Công thức (9 rule, 9 lần ghép, đều bắt buộc, một chiều):**
1. `cuongiaybac_1x2` → `banhburrito_2x1` ⇒ `burritogoi_2x1` + trả lại cuộn giấy bạc
2. `cuongiaybac_1x2` → `banhmibotoi_2x1` ⇒ `banhmibotoigoi_2x1` + trả lại cuộn giấy bạc
3. `cuongiaybac_1x2` → `khoailang_1x1` ⇒ `khoailanggoi_1x1` + trả lại cuộn giấy bạc (hết 3 lượt thì cuộn giấy bạc biến mất; thứ tự 3 món tuỳ ý)
4. `quexien_1x2` → `tuikeodeo_2x2` ⇒ `xienkeodeo_1x2` + `xienkeodeo_1x2` (ra 2 món)
5. `laronbien_1x1` → `hopcomnam_2x2` ⇒ `hopcomnamrongbien_2x2`
6. `lohatme_1x1` → `hopcomnamrongbien_2x2` ⇒ `hopcomnamhoanchinh_2x2` (phải quấn rong biển trước)
7. `chaisottron_1x1` → `totsalad_2x2` ⇒ `totsaladtron_2x2` (tag lạnh)
8. `quaxoai_1x1` → `binhlacsua_1x2` ⇒ `binhsinhtoxoai_1x2` (tag lạnh)
9. `viensui_1x1` → `binhnuocthethao_1x2` ⇒ `binhnuocsui_1x2`

Vì sao bắt buộc: khay có 35 ô đồ, ba lô 26 ô. Cuộn giấy bạc (2 ô) chỉ biến mất sau đủ 3 lần gói; rule xiên kẹo bớt 2 ô; 5 lần ghép còn lại mỗi lần bớt 1 ô. Tổng bớt đúng 9 ô.

**Lời giải ngắn nhất (21 bước):** ghép 9 lần, rồi xếp:

```
Grid_1 (ngăn chính 4x4)        Grid_3 (túi hông 1x4)
y=3   O O X X                  y=3   S     S = binhnuocsui_1x2
y=2   O O X X                  y=2   S
y=1   B B G G                  y=1   N     N = ongnhom_1x2
y=0   T T K A                  y=0   N

O = hopcomnamhoanchinh_2x2   X = xienkeodeo_1x2 (x2, đứng cạnh nhau)
B = burritogoi_2x1   G = banhmibotoigoi_2x1
T = thanhnangluong_2x1   K = khoailanggoi_1x1   A = quabo_1x1

Grid_2 (ngăn lạnh 3x2)
y=1   L L M      L = totsaladtron_2x2   M = binhsinhtoxoai_1x2
y=0   L L M
```

**Trang trí lúc thắng (10 món):** la bàn, bản đồ cuộn (không chữ), đôi giày leo núi, mũ tai bèo, cây thông nhỏ, đám mây, bông hoa dại, tảng đá có rêu, 2 lấp lánh vàng.

## Kiểm tra trùng trong chapter 3

- **Khung**: giỏ mây (L13), hộp cơm gỗ 2 ngăn (L14), thùng giữ lạnh (L15), hộp tráng miệng (L16) → mới: thảm picnic (L17), ba lô 3 ngăn (L18).
- **Cơ chế**: L13–L15 chỉ ghép thường; L14 có dao cắt ổ bánh; L16 có lò nướng khoá và rule ra 2 bánh. Mới: lưới hình lạ + công cụ 2 lần (L17); 3 ngăn khác cỡ + ngăn có tag + công cụ 3 lần + rule ra 2 món (L18).
- **Món**: không món nào trùng tên hay trùng ý với 4 level cũ. Gần nhau nhất: "bình nước cam rót cốc" (L17) với "lát chanh lên bình nước" (L13) cùng là đồ uống nhưng thao tác khác; "cơm nắm" (L18) và "sandwich" (L14) cùng là món mặn nhiều bước nhưng nguyên liệu khác.
- **Độ khó**: 3 → 4 → 4 → 6 → 6 (thêm lưới lạ, công cụ) → 9 (3 ngăn, tag). L18 khó nhất chapter.

## Luật art áp dụng

Không người, không trái tim, không chữ/số/logo (bản đồ và nhãn chai không có chữ); đồ vật được vẽ mặt và mắt. Tranh gốc vẽ bằng ChatGPT theo style Neat Pack của chapter 3: món 115 px mỗi ô, ô khung 144 px, `itemScale` 1.36.

Món sau ghép giữ dáng món gốc, chỉ thêm chi tiết: cốc có nước cam, bánh quy có phô mai, waffle có mứt, pie có kem rồi thêm anh đào, đồ ăn bọc giấy bạc, cơm nắm quấn rong biển rồi rắc mè, salad có sốt, bình lắc đổi màu xoài, bình nước sủi bọt.

## Việc cần Dev/Art lưu ý

- Ngăn lạnh `Grid_2` dùng `grids[].tag` + `defs[].tag` (đã có ở L16, L30 lineup cũ). Cần hình khung cho thấy rõ đây là ngăn lạnh, và nên kiểm game có phản hồi khi thả đồ thường vào ngăn lạnh.
- Cuộn giấy bạc và bình nước cam là công cụ có lượt: cần kiểm game hiện số lượt còn lại.
- L17 là thảm, không có mặt trước (`_top`).

## Sau khi duyệt

1. Đưa `level_172.json`, `level_173.json` vào `Assets/_Game/Levels`, nạp lời giải (`cd Sim && dotnet run -- --bake <level.json>`), thêm vào `Design/chapters.json` và `Design/merge_book.md`.
2. Art vẽ khung, món, món sau ghép, trang trí lúc thắng, nền.
3. Viết LayoutOverride, Build, chơi thử bằng bot.
