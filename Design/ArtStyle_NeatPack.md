# Neat Pack — Style art và cách nhờ ChatGPT vẽ

> **Ghi chú khi đưa vào repo này:** file được người dùng cung cấp, viết cho một dự án khác. Các đường dẫn `Art/LevelSamples/...`, `Art/UI/loading_home_v1/...`, `Art/UI/gameplay_demo_v2/...`, `Docs/ArtStyle_Reference.md`, thư mục script `gpt_pipeline/` và menu `Tools > PackPuzzle > Level Pipeline` **không có trong repo Neat-Pack-It**. Phần style, luật nội dung và khối prompt (§1–4, §6–7) vẫn dùng nguyên. Quy trình thật của repo này xem `Design/ART_PIPELINE.md`, script ở `Tools/art/`.


Tài liệu gom một chỗ: game đang dùng style gì, luật nội dung, prompt mẫu dán thẳng vào ChatGPT, xử lý sau và checklist duyệt.

Nguồn gốc (chi tiết hơn ở đó, file này không thay thế):
- `Art/LevelSamples/_style/gpt_style_prompt.md`: prompt chuẩn cho món đồ + script xử lý.
- `Art/LevelSamples/<bộ>/prompts.txt`: nhật ký prompt thật của từng bộ level (ví dụ `level02_bento`, `level07_picnic`).
- `Art/UI/loading_home_v1/gpt_src/prompts.txt`: prompt logo, nút, nền phòng, vali Home.
- `Art/UI/gameplay_demo_v2/dev_handoff.md`: HUD gameplay.
- `Docs/ArtStyle_Reference.md`: phân tích game tham khảo + đề xuất hướng cozy ban đầu (§8). Phần §1–7 là của game khác, **chỉ để tham khảo, không bắt chước**.

> Mọi art phải là gốc. Không sao chép, đồ lại hay nhắc tên/art/level của game khác trong prompt. Ảnh mẫu kèm theo (nếu có) chỉ lấy từ art của chính dự án.

---

## 1. Style tóm tắt

**Cozy hand-inked sticker art**: tranh vẽ tay kiểu sách truyện, phẳng như vector, viền nâu cacao hơi run, mảng màu phẳng 2–3 tông, pastel ấm.

| Thuộc tính | Quy định |
|---|---|
| Viền | Nâu cacao **`#5A4038`** (chữ UI dùng `#5C3A34`). Nét vẽ tay hơi run, dày gần đều (~1/90 cỡ vật), hơi dày hơn ở phía dưới-phải. Đường chia bên trong (nếp gấp, đường may, lát cắt) cùng màu, mảnh hơn. **Không có đen thuần.** |
| Tô màu | Phẳng, mỗi phần 2–3 tông: sáng, chính, một mảng tối cạnh cứng ở dưới/phải. Không gradient, không airbrush, không 3D, không bóng nhựa, không màu nước, không texture giấy/noise. |
| Highlight | 1–2 nét kem ngắn ở trên-trái phần tròn. Không đốm bóng loáng, không cặp vệt chéo lấp lánh "//". |
| Chất liệu | Gợi bằng vài nét ngắn hoặc chấm phẳng, tông đậm hơn cùng màu. Thưa, sạch. |
| Góc nhìn | Thẳng mặt hoặc từ trên xuống, không phối cảnh, không 3/4. Vật đứng thẳng trục, không nghiêng. |
| Hình khối | Tròn trịa, bo góc, dễ đọc hình bao ở cỡ nhỏ. |

### Bảng màu

| Vai trò | Hex |
|---|---|
| Viền / chữ | `#5A4038` (chữ `#5C3A34`, chữ phụ `#7C6258`) |
| Trắng kem (thay trắng tinh) | `#FFF8EC` / `#FFF4E6` |
| Đất nung | `#E0957A` |
| Đào | `#F2BF98` |
| Bơ | `#F1D898` |
| Sage | `#A9C29A` |
| Bạc hà | `#B9D8C6` |
| Xanh xám | `#9DB6D3` |
| Lavender | `#BFB2DA` |
| Hồng đất | `#E6A6B3` |
| Gỗ | `#C69C78` |

Bão hoà vừa – thấp. Đồ ăn được tươi hơn một chút nhưng vẫn ấm, không neon.

### Chữ và UI
- Font game: **Baloo 2 ExtraBold** (chữ động do game vẽ, không để ChatGPT vẽ chữ vào art).
- Nút kiểu "bánh macaron/bánh quy": mặt pastel, đường chỉ may đứt nét bên trong mép, môi đế đậm hơn ở đáy tạo độ dày, viền nâu cacao. Nút ấn = đế mỏng hơn, mặt tối hơn chút.
- Panel nền kem, viền nâu, góc bo lớn. Thẻ hành lý màu bơ cho số level.
- Logo "Neat Pack": chữ tròn phồng vẽ tay, mỗi chữ một màu pastel xoay vòng, viền nâu dày, bóng khối nâu đặc đổ thẳng xuống, một thẻ hành lý nhỏ màu bơ treo ở chữ N.

---

## 2. Luật nội dung (người dùng đã chốt)

- **Không mặt**: không mắt, miệng, nụ cười, không cụm 2 chấm + 1 vạch dễ thành mặt (kể cả trên hộp, nắp).
- **Tim tối đa 1** trong cả bộ (tính cả nắp). Mặc định prompt ghi "no hearts".
- **Không chữ, số, logo, nhãn hiệu, địa danh thật, người.**
- Món phải **nhận ra ngay** khi nhìn lướt, kể cả ở ~35% cỡ. Món lạ thì thay bằng món quen (bánh sando → sandwich thường).
- Món nhỏ ngoài đời (dâu, bông cải) vẽ đúng tỉ lệ thật và lặp nhiều bản, không phóng to lấp ô.
- Chủ đề đẹp, quen ở các level đầu; không để hai level liền nhau cùng kiểu hộp.

---

## 3. Quy trình nhờ ChatGPT

### 3.1 Công cụ
| Đường | Ghi chú |
|---|---|
| ChatGPT web (đang dùng) | Người dùng tự đăng nhập. Tài khoản Free chạy ~9 ảnh liên tiếp rồi bị mời Plus. Ảnh ra ~1254², nền trắng. Trình duyệt tích hợp không tải ảnh mẫu lên được → chỉ dùng prompt chữ (vẫn ổn định). |
| Skill `gpt-image-skill` (API) | Cần key do người dùng tự ghi vào `~/.gpt-image.env`. `gpt-image-2`, 1024×1024, quality high, background opaque. Dùng `edit --input` khi muốn kèm ảnh mẫu của dự án. Chưa dùng thật. |

### 3.2 Cách làm việc với ChatGPT web
1. Làm **cả bộ trong một cuộc trò chuyện**, mỗi tin nhắn **một ảnh**.
2. Dán prompt thành **một đoạn liền** (Enter = gửi).
3. Mỗi món dán lại **đủ khối STYLE + SHEET**, không viết tắt "same style". Từ món thứ 2 mở đầu: *"Create one NEW image ... in exactly the same drawing style as the previous images."*
4. Đặt **hạn mức lượt** cho mỗi bộ trước khi làm (ví dụ hộp + nắp + N món + 2 dự phòng) và ghi số lượt đã dùng vào `prompts.txt`.
5. Lấy file bằng nút Download; nếu không về thì mở ảnh trong trình xem và chụp vùng ảnh (ghi chú lại trong `prompts.txt`).
6. Không đổi công cụ vẽ (ChatGPT ↔ Gemini ↔ API) khi chưa hỏi người dùng.

### 3.3 Cấu trúc một prompt
`[REFERENCE]` (chỉ khi kèm ảnh mẫu) + `STYLE` + `SHEET` + một câu `ITEM`.

---

## 4. Prompt mẫu (copy dùng ngay)

### 4.1 REFERENCE — chỉ khi kèm ảnh mẫu của dự án
Ảnh mẫu dùng được: `Art/LevelSamples/level01_suitcase/preview.png`, `level02_bento/preview.png`, `level04_drawer/preview.png`.
```
The attached images are style references from my own game. Match their drawing style exactly (brown hand-inked outline, flat 2-3 tone fills, soft warm pastel palette). Do NOT copy any object from them; draw only the new object described below.
```

### 4.2 STYLE — món đồ
```
Create one image: a single 2D game item sprite. Art style: cozy hand-inked 2D game sticker art, like a hand-drawn storybook packing game. Cel-shaded flat vector look. OUTLINE: every shape has a dark warm-brown ink outline (#5a4038), drawn by hand with a slightly wobbly, imperfect line of fairly even thickness (about 1/90 of the object size). The outline is a little heavier on the lower-right side of each shape. Inner part divisions (folds, layers, seams, slices) use the same brown ink, a bit thinner. No black lines, no pure black anywhere. FILL: flat colour shapes only. NO smooth gradients, NO airbrush, NO soft shading, NO 3D render, NO glossy plastic, NO watercolour or paper texture, NO noise. Each part uses 2-3 flat tones only: a light tone, a main tone, and one shadow tone placed as a clean hard-edged shape on the lower/right side. HIGHLIGHT: one or two short, soft cream-white highlight strokes on the upper-left of rounded parts. No glossy specular blobs, do NOT draw pairs of diagonal shine marks. TEXTURE: suggest materials only with a few short hand-drawn strokes or small flat dots in a slightly darker tone of the same colour. Keep it sparse and clean. PALETTE: warm, cozy pastels with medium saturation; creamy whites (#fff8ec) instead of pure white; examples: terracotta #e0957a, peach #f2bf98, butter #f1d898, sage #a9c29a, mint #b9d8c6, dusty blue #9db6d3, lavender #bfb2da, rose #e6a6b3, wood #c69c78. Food may be a bit brighter but still soft and warm, never neon. VIEW: flat, straight-on front or top view, no perspective, no 3/4 view. CONTENT RULES: no faces, no eyes, no smiles, no dots-and-line pattern that could read as a face, no hearts, no text, no letters, no logos.
```

### 4.3 SHEET — luật khung ảnh món đồ
```
Draw ONLY ONE object, alone, centered, perfectly upright and axis-aligned (not tilted), filling about 80-85% of the square 1024x1024 image, fully inside the frame with a clear margin on all sides. Background: plain flat pure white #ffffff, nothing else in the image: no plate, no table, no box, no props, no cast shadow, no drop shadow, no glow, no sticker border, no white outline around the object. The object's silhouette is one single connected shape (parts touch or overlap; nothing floating).
```

### 4.4 Câu ITEM
Mẫu: `Object: <số lượng + tên món>, <hình bao tổng thể>, <2-3 chi tiết nhận dạng>, <hướng đứng>. <màu chính>. <tỉ lệ rộng:cao>.`

Ví dụ đã dùng:
```
Object: a picnic thermos flask standing perfectly straight and vertical, tall narrow cylinder, sage green body, cream screw-on cup lid, thin cream band near the bottom, small flat side handle. Width to height about 1:3.
```
```
Object: a closed picnic food container seen from directly above, wide rounded rectangle, dusty-blue lid, two cream snap clips on the left and right, cream elastic band across the centre. Width to height about 3:2.
```

Mẹo:
- **Hình bao** và **tỉ lệ** quyết định món xếp thế nào: luôn nói rõ ("tall rectangle", "rounded triangle", "~1:3").
- **Hướng**: "standing perfectly straight and vertical", "tip pointing straight down".
- Món nhiều phần: "touching each other", "stacked vertically in one column" để ra một khối liền.
- Chỉ 2–3 chi tiết nhận dạng; nhiều hơn sẽ rối ở cỡ nhỏ. Hoạ tiết lặp xếp thành hàng/cột (tránh thành mặt).
- **Biến thể cùng loại**: `Object: a SECOND <món> that is a sibling of the <món> you drew earlier, same colours and same style, but a slightly different individual: <2-3 khác biệt nhỏ>.` Biến thể rẻ hơn: lật ngang ảnh, đổi cỡ ±8%.

### 4.5 Hộp đựng và nắp
Vẽ hộp **mở, rỗng, nhìn thẳng từ trên**, rồi nắp là **cùng hộp, cùng khung, cùng vị trí** đã đóng. Đặt cả hai trong cùng cuộc trò chuyện với các món.
```
BOX: Same game, same cozy hand-drawn style as the items above (STYLE block). Create ONE image, square 1024x1024, pure white background. An open, EMPTY <tên hộp> seen from directly above, flat top-down view, no perspective. Overall silhouette: <hình: rounded rectangle slightly wider than tall / oval / L-shape / hexagon ...>. Thick <chất liệu> rim about 1/10 of the width. One large EMPTY interior <lót gì, màu gì>, no dividers, nothing inside, no handles over the interior. <1-2 chi tiết ở viền ngoài>. No faces, no hearts, no text.
```
```
LID: The SAME <tên hộp>, exactly the same silhouette, size and position in the frame, now CLOSED by one flat lid panel covering everything inside the rim, <1 chi tiết khoá/quai ở giữa>. Same style, pure white background, no text, no hearts, no faces.
```
- Hộp chữ L / U / nhiều ngăn: nói rõ ngăn bị chặn bằng gì (vách gỗ, ngăn kéo vẽ sẵn).
- Hộp tròn / bầu dục: chấp nhận độ lấp thấp hơn (~55%); cân lại số món.

### 4.6 UI, logo, nền
Mở đầu `Same game, same cozy hand-drawn UI style ...`, **một ảnh mỗi lượt**, nền trắng, các phần tách rời, **để trống chữ** (game tự vẽ chữ):
```
STYLE: warm pastel colours, low saturation, uniform chunky cocoa-brown outline (#5A4038), slightly wobbly hand-drawn feel, flat colour fills with at most one soft shade and one small highlight, no gradients, no glossy shine, no drop shadows. RULES: no faces, no eyes, no hearts, no text, no letters, no digits, no logos, no brand marks, no people.
```
- Nút: "soft rounded rectangle like a <màu> macaron cushion, dashed lighter stitch line just inside the edge, darker base lip along the bottom, cocoa-brown outline". Vẽ thêm bản PRESSED.
- Nền màn hình: ảnh dọc 2:3 lấp kín khung, tương phản thấp, **cột giữa 70% để trống** cho logo/nút.
- Logo: chỉ đúng chữ cần, đánh vần từng ký tự (N-e-a-t / P-a-c-k), không tagline.

---

## 5. Xử lý sau (script, không vẽ tay)

Script ở `Art/LevelSamples/_style/gpt_pipeline/` (Python 3 + Pillow, numpy, opencv-python; chạy với `py -I`):

| Bước | Script | Việc |
|---|---|---|
| Tách nền | `cut_items.py` | Flood-fill nền trắng từ mép, giữ khối lớn nhất, co mặt nạ 2 px bỏ viền trắng lem, cắt sát. |
| Chuẩn hoá viền | trong `cut_items.py` / `restyle_to_game_style.py` | Kéo màu viền về `#5A4038` (ChatGPT hay ra nâu đỏ `#79483A`); bỏ vệt lấp lánh "//". |
| Tăng chất vẽ tay | `handdrawn_pass.py` | Làm run viền, đổi độ dày nét, texture nhẹ (tuỳ chọn). |
| Xếp hộp | `layout_level02_example.py`, `relayout_tools.py` | Thu nhỏ đều theo tỉ lệ (không kéo dãn), thẳng trục, xếp vào `interior` của hộp. |
| Hộp / nắp | `box_level07_example.py` | Ghép hộp, nắp lên canvas 1024, căn khớp nắp. |
| Làm sạch | `clean_sheet.py` | Xoá pixel lạc trên `items.png`. |

Script viết cứng đường dẫn cho level mẫu: sao chép rồi sửa cho bộ mới.

### Số đo bắt buộc (bộ level ở chế độ xếp hộp cũ)
- Số khối alpha = số món (không còn pixel lạc).
- Khe nhỏ nhất giữa các món ≥ 16 px; lề tới mép interior ≥ 16 px (nhắm 18).
- Độ lấp 58–68% (hộp cong ~55%).
- Nắp phủ kín: alpha `lid.png` trên interior = 255.
- Chuẩn là số của **Tools > PackPuzzle > Level Pipeline > Kiểm art**.

### File của một bộ (`Art/LevelSamples/<tên>/`)
`box.png`, `items.png`, `lid.png`, `stamp.png`, `meta.json`, `preview.png`, `open_closed.png`, `layout.json`, `gpt_src/` (ảnh gốc ChatGPT), `prompts.txt` (prompt + nhật ký từng lượt + số lượt đã dùng). Bản cũ chuyển vào `old_vN/`.

---

## 6. Lỗi ChatGPT hay mắc và câu chặn

| Lỗi | Thêm vào prompt |
|---|---|
| Viền đen | `No black lines, no pure black anywhere.` |
| Bóng 3D, bóng nhựa, gradient | `cel-shaded flat vector look`, `NO soft shading, NO 3D render, NO glossy plastic` |
| Tự thêm viền trắng sticker, bóng đổ | `no drop shadow, no glow, no sticker border, no white outline around the object` |
| Vẽ 2 phương án | `Create exactly ONE new image (only one version, not two)` |
| Nghiêng, phối cảnh | `perfectly upright and axis-aligned`, `flat, straight-on, no perspective` |
| Hoạ tiết thành mặt | `no dots-and-line pattern that could read as a face` |
| Vệt lấp lánh cặp "//" | `do NOT draw pairs of diagonal shine marks` |
| Màu đồ ăn quá rực | `warm muted cozy pastels with low-medium saturation` |
| Món rời rạc nhiều mảnh | `one single connected shape (parts touch or overlap; nothing floating)` |

Những chỗ còn lệch sau prompt (script xử lý): viền mảnh và đều hơn hộp, đôi chỗ còn chuyển màu mềm, món nhiều que/lát hơi thấy mặt trên.

---

## 7. Checklist duyệt trước khi đưa người dùng

- [ ] Viền nâu `#5A4038`, không đen; tô phẳng 2–3 tông; không gradient/3D/bóng loáng.
- [ ] Không mặt; tim ≤ 1 cả bộ; không chữ/số/logo.
- [ ] Từng món nhận ra ngay ở cỡ lớn **và** ở ~35%.
- [ ] Các món cùng bộ đồng đều nét, cùng cách đổ bóng, cùng tỉ lệ thật với nhau.
- [ ] Món thẳng trục, một khối liền.
- [ ] Số đo §5 đạt (khe, lề, độ lấp, nắp kín) theo Kiểm art.
- [ ] `prompts.txt` ghi đủ prompt và số lượt đã dùng.
- [ ] Người dùng duyệt cả bộ một lượt **trước** khi Dev import.

---

## 8. Ghi chú cho gameplay mới (lưới + ghép đồ, nhánh `New_GamePlay`)

Style trên vẫn áp dụng nguyên cho món đồ. Phần số đo "khe / lề / độ lấp" ở §5 là của chế độ xếp hộp tự do cũ; với lưới ô, kích thước món theo số ô trong dữ liệu level (HANDOFF §0) — khi brief art cho chế độ mới, ghi rõ tỉ lệ rộng:cao theo số ô của từng món thay vì số đo pixel.
