# Make It Fit – công thức merge từng level (lineup AB1)

Sinh tự động bởi `tools/merge_book.py` từ `levels/stages.json`. Ký hiệu:
- `ten_WxH`[n] = món, n = số ô thật sự chiếm. `A → B` = **kéo A thả lên B** (đúng chiều mới ghép); `A ⇄ B` = chiều nào cũng được.
- "giữ lại" = công cụ/thiết bị không mất sau khi ghép (trừ khi hết lượt). "trả lại X" = công cụ bị nuốt ở bước trước nay nhả ra.
- Lời giải = chuỗi ghép ngắn nhất cho end-state lấp bảng khít nhất (bỏ qua hình học, chỉ so tổng ô). Sau khi ghép xong, kéo các món còn lại lên bảng.
- Công thức ✗ = không bao giờ kích hoạt được (thiếu nguyên liệu) – công thức thừa/nhánh mồi.

## L1 · suitcase-a — "Weekend Escape" (Suitcase)
- **Bảng:** 8 ô — Grid_1 4x2
- **Khay 4x4:** `chongao_2x2`[4], `chongquan_2x2`[4], `tatdaile1_1x2`[2], `tatdaile2_1x2`[2], `mayanhchupngay_1x1`[1]  → tổng 13 ô
- **Công thức (3/3 dùng được):**
  1. `chongao_2x2`[4] → `chongquan_2x2`[4] ⇒ `chongaoquan_2x2`[4]
  2. `chongquan_2x2`[4] → `chongao_2x2`[4] ⇒ `chongquanao_2x2`[4]
  3. `tatdaile1_1x2`[2] ⇄ `tatdaile2_1x2`[2] ⇒ `doitatdaico_2x2`[3] (2 chiều; đôi tất chữ L, khuyết góc trên-trái)
- **Lời giải (2 lần ghép):**
  1. #1: kéo `chongao_2x2` lên `chongquan_2x2`
  2. #3: kéo `tatdaile1_1x2` lên `tatdaile2_1x2`
  → còn 3 món lên bảng: `chongaoquan_2x2`[4], `doitatdaico_2x2`[3], `mayanhchupngay_1x1`[1] (máy ảnh vào góc khuyết của đôi tất) — 8/8 ô (khít)

## L2 · suitcase-b — "Dreamy Getaway" (Suitcase)
- **Bảng:** 12 ô — Grid_1 2x3; Grid_2 2x3
- **Khay 5x4:** `hopgiaythethaothieumotchiec_2x2`[4], `chongaovay_2x2`[4], `giaythethaobenphai_1x2`[2], `tuivaidungdotrangdiemmo_2x1`[2], `dotrangdiemthieuphan_2x1`[2], `hopphanma_1x1`[1], `chaixitkhumuigiaykhongnap_2x1`[2], `napchaixit_1x1`[1]  → tổng 18 ô
- **Công thức (8/8 dùng được; #2→#3, #5→#6 và #7→#8 là ba thứ tự cho cùng một kết quả):**
  1. `giaythethaobenphai_1x2`[2] → `hopgiaythethaothieumotchiec_2x2`[4] ⇒ `hopgiaythethaodu_2x2`[4]
  2. `hopphanma_1x1`[1] → `dotrangdiemthieuphan_2x1`[2] ⇒ `dotrangdiem_2x1`[2]
  3. `dotrangdiem_2x1`[2] → `tuivaidungdotrangdiemmo_2x1`[2] ⇒ `tuivaidungdotrangdiem_2x1`[2]
  4. `napchaixit_1x1`[1] → `chaixitkhumuigiaykhongnap_2x1`[2] ⇒ `chaixitkhumuigiay_2x1`[2]
  5. `dotrangdiemthieuphan_2x1`[2] → `tuivaidungdotrangdiemmo_2x1`[2] ⇒ `tuivaidungdotrangdiemthieuphan_2x1`[2]
  6. `hopphanma_1x1`[1] → `tuivaidungdotrangdiemthieuphan_2x1`[2] ⇒ `tuivaidungdotrangdiem_2x1`[2]
  7. `hopphanma_1x1`[1] → `tuivaidungdotrangdiemmo_2x1`[2] ⇒ `tuivaidunghopphanma_2x1`[2]
  8. `dotrangdiemthieuphan_2x1`[2] → `tuivaidunghopphanma_2x1`[2] ⇒ `tuivaidungdotrangdiem_2x1`[2]
- **Lời giải (4 lần ghép; #2 rồi #3 là chuỗi hai bước, hoặc thay bằng #5 rồi #6, hoặc #7 rồi #8):**
  1. #1: kéo `giaythethaobenphai_1x2` lên `hopgiaythethaothieumotchiec_2x2`
  2. #2: kéo `hopphanma_1x1` lên `dotrangdiemthieuphan_2x1`
  3. #3: kéo `dotrangdiem_2x1` lên `tuivaidungdotrangdiemmo_2x1`
  4. #4: kéo `napchaixit_1x1` lên `chaixitkhumuigiaykhongnap_2x1`
  → còn 4 món lên bảng: `chaixitkhumuigiay_2x1`[2], `chongaovay_2x2`[4], `hopgiaythethaodu_2x2`[4], `tuivaidungdotrangdiem_2x1`[2] — 12/12 ô (khít)

## L3 · suitcase-c — "Makeup Box" (Suitcase)
- **Bảng:** 20 ô — Grid_1 5x3; Grid_6, Grid_7, Grid_2, Grid_4, Grid_5 mỗi túi 1x2 (túi lưới 1→5 trên nắp)
- **Khay 6x5:** `bangphannhieumaudong_2x3`[6], `luoc_1x2`[2], `binhxitkhoang_1x2`[2], `binhxitkhumui_1x2`[2], `chainuochoa_1x2`[2], `tuypkemtrangda_1x2`[2], `hopphanmo_1x2`[2], `bongdanhphan_1x1`[1], `tuypkemnen_1x2`[2], `thoisonkhongnap_1x2`[2], `napson_1x1`[1], `cotrangdiem_1x2`[2], `phanmahong_1x1`[1], `hopphannenkem_1x1`[1]  → tổng 28 ô
- **Công thức (2/2 dùng được, đều bắt buộc):**
  1. `bongdanhphan_1x1`[1] → `hopphanmo_1x2`[2] ⇒ `hopphandong_1x1`[1]
  2. `napson_1x1`[1] → `thoisonkhongnap_1x2`[2] ⇒ `thoison_1x2`[2]
- **Lời giải (2 lần ghép, 14 bước):** xem `Tools/solutions/sol_003.txt`
  → còn 12 món lên bảng — 20/20 ô (khít): Grid_1 lược, xịt khoáng, phấn má (0,0), phấn nén kem (1,0), bảng phấn 2x3, xịt khử mùi, hộp phấn đóng; túi 1 son, túi 2 cọ, túi 3 nước hoa, túi 4 tuýp kem trắng da, túi 5 tuýp kem nền
- **Ghi chú (2026-12-14):** làm lại theo bản phác của Art (`_art_staging/l003/L003_level_demo_v1.png`); trước đó Grid_1 tắt 2 ô dưới-trái và túi 1, 2 chưa có ô.

## L4 · suitcase-d — "Airport Ready" (Suitcase)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x4:** `tainghechuptai_2x2`[4], `hopdungtainghenapkinhmo_2x2`[4], `kinhram_2x1`[2], `hopdungkinhmo_2x1`[2], `gimbal_2x1`[2], `binhnuoc_1x2`[2], `vidamo_2x1`[2], `nhieutienle_2x1`[2], `chonggiaytohochieu_1x1`[1]  → tổng 21 ô
- **Công thức (3/3 dùng được):**
  1. `kinhram_2x1`[2] → `hopdungkinhmo_2x1`[2] ⇒ `hopdungkinh_2x1`[2]
  2. `nhieutienle_2x1`[2] → `vidamo_2x1`[2] ⇒ `vida_1x1`[1]
  3. `tainghechuptai_2x2`[4] → `hopdungtainghenapkinhmo_2x2`[4] ⇒ `hopdungtainghenapkinh_2x2`[4]
- **Lời giải (1 lần ghép, 8 trạng thái khả dĩ):**
  1. #2: kéo `nhieutienle_2x1` lên `vidamo_2x1`
  → còn 7 món lên bảng: `chonggiaytohochieu_1x1`[1], `gimbal_2x1`[2], `hopdungkinhmo_2x1`[2], `hopdungtainghenapkinhmo_2x2`[4], `kinhram_2x1`[2], `tainghechuptai_2x2`[4], `vida_1x1`[1] — 16/16 ô (khít)

## L5 · sweetgifts-a — "Birthday Surprise" (Sweet Gifts)
- **Bảng:** 12 ô — Grid_1 4x3 (không còn ô khoá; thiệp nơ hồng giờ là món kéo được)
- **Khay 5x3:** `vayngudacattag_3x2`[6], `lokemduongda_1x1`[1], `chainuochoa_1x2`[2], `hopquarong_1x1`[1], `daybuoctocscrunchie_1x1`[1], `daydaivayngu_2x1`[2], `thiepquatang_2x1`[2]  → tổng 15 ô
- **Công thức (2/2 bắt buộc):**
  1. `daydaivayngu_2x1`[2] ⇄ `vayngudacattag_3x2`[6] ⇒ `vayngudagapgon_3x2`[6]
  2. `lokemduongda_1x1`[1] → `hopquarong_1x1`[1] ⇒ `lokemduongdatronghopqua_1x1`[1]
- **Lời giải (2 lần ghép):**
  1. #1: kéo `daydaivayngu_2x1` lên `vayngudacattag_3x2` (hoặc ngược lại)
  2. #2: kéo `lokemduongda_1x1` lên `hopquarong_1x1`
  → còn 5 món lên bảng: `vayngudagapgon_3x2`[6], `chainuochoa_1x2`[2], `thiepquatang_2x1`[2], `lokemduongdatronghopqua_1x1`[1], `daybuoctocscrunchie_1x1`[1] — 12/12 ô (khít)

## L6 · sweetgifts-d — "For Mom, With Love" (Sweet Gifts)
- **Bảng:** 16 ô — Grid_1 4x4 (không còn ô khoá; nước hoa + scrunchie cố định đã bỏ, thay bằng bó hoa + thiệp kéo được)
- **Khay 5x4:** `cuonlento_2x2`[4], `2quedanlen_1x2`[2], `tamanhroi01_1x1`[1], `tamanhroi02_1x1`[1], `bitmat_2x1`[2], `nenthom03_1x1`[1], `khung4anhcosan2anh_2x2`[4], `soiruybangbuockhan_2x1`[2], `bohoa_1x2`[2], `thiepchucmung_1x1`[1]  → tổng 20 ô
- **Công thức (6/6 dùng được):**
  1. `2quedanlen_1x2`[2] → `cuonlento_2x2`[4] ⇒ `khanlendadanxong_2x3`[6]
  2. `soiruybangbuockhan_2x1`[2] ⇄ `khanlendadanxong_2x3`[6] ⇒ `khanlendabuocruybang_2x3`[6]
  3. `tamanhroi02_1x1`[1] ⇄ `khung4anhcosan2anh_2x2`[4] ⇒ `khung4anhcosan3anh01_2x2`[4]
  4. `tamanhroi01_1x1`[1] ⇄ `khung4anhcosan2anh_2x2`[4] ⇒ `khung4anhcosan3anh02_2x2`[4]
  5. `tamanhroi02_1x1`[1] ⇄ `khung4anhcosan3anh02_2x2`[4] ⇒ `khung4anhdaydu_2x2`[4]
  6. `tamanhroi01_1x1`[1] ⇄ `khung4anhcosan3anh01_2x2`[4] ⇒ `khung4anhdaydu_2x2`[4]
- **Lời giải (4 lần ghép, bắt buộc cả 4):**
  1. #1: kéo `2quedanlen_1x2` lên `cuonlento_2x2`
  2. #2: kéo `soiruybangbuockhan_2x1` lên `khanlendadanxong_2x3`
  3. #3/#4: kéo một `tamanhroi` lên `khung4anhcosan2anh_2x2`
  4. #5/#6: kéo `tamanhroi` còn lại lên khung 3 ảnh
  → còn 6 món lên bảng: `khanlendabuocruybang_2x3`[6], `khung4anhdaydu_2x2`[4], `bitmat_2x1`[2], `bohoa_1x2`[2], `nenthom03_1x1`[1], `thiepchucmung_1x1`[1] — 16/16 ô (khít)

## L7 · sweetgifts-c — "Pretty in Pink" (Sweet Gifts)
- **Bảng:** 24 ô — Grid_1 2x3; Grid_2 2x3; Grid_3 2x2; Grid_4 2x2; Grid_5 1x4
- **Khay 6x5:** `bangphanthieu01_2x2`[4], `phanhong01_1x1`[1], `phando01_1x1`[1], `goimatna_2x2`[4], `luocgoto_1x2`[2], `chailankhumui01_1x2`[2], `damassage_1x2`[2], `bangdo_2x1`[2], `son02_1x2`[2], `kepmi_2x1`[2], `doimigia_1x1`[1], `khaydungmigiathieu_2x2`[4]  → tổng 27 ô
- **Công thức (5/5 dùng được):**
  1. `phanhong01_1x1`[1] → `bangphanthieu01_2x2`[4] ⇒ `bangphanhong01_2x2`[4]
  2. `phando01_1x1`[1] → `bangphanthieu01_2x2`[4] ⇒ `bangphando01_2x2`[4]
  3. `phando01_1x1`[1] → `bangphanhong01_2x2`[4] ⇒ `bangphandohong01_2x2`[4]
  4. `phanhong01_1x1`[1] → `bangphando01_2x2`[4] ⇒ `bangphandohong01_2x2`[4]
  5. `doimigia_1x1`[1] → `khaydungmigiathieu_2x2`[4] ⇒ `khaydungmigia_2x2`[4]
- **Lời giải (3 lần ghép, 10 trạng thái khả dĩ):**
  1. #1: kéo `phanhong01_1x1` lên `bangphanthieu01_2x2`
  2. #3: kéo `phando01_1x1` lên `bangphanhong01_2x2`
  3. #5: kéo `doimigia_1x1` lên `khaydungmigiathieu_2x2`
  → còn 9 món lên bảng: `bangdo_2x1`[2], `bangphandohong01_2x2`[4], `chailankhumui01_1x2`[2], `damassage_1x2`[2], `goimatna_2x2`[4], `kepmi_2x1`[2], `khaydungmigia_2x2`[4], `luocgoto_1x2`[2], `son02_1x2`[2] — 24/24 ô (khít)

## L8 · sweetgifts-b — "Bunny Surprise" (Sweet Gifts)
- **Bảng:** 30 ô — Grid_1 3x5; Grid_2 3x5
- **Khay 7x6:** `aoquanbo01_2x2`[4], `vayhoa_2x3`[6], `giayluagoiqua_2x2`[4], `thiepchucmung_1x2`[2], `phongbimo_1x2`[2], `nuochoaxitquancao01_1x2`[2], `hopdepmo01_2x2`[4], `naphopdep01_2x2`[4], `thobong_2x3`[6]  → tổng 34 ô
- **Công thức (4/4 dùng được):**
  1. `thiepchucmung_1x2`[2] → `phongbimo_1x2`[2] ⇒ `phongbicothiep_1x2`[2]
  3. `naphopdep01_2x2`[4] → `hopdepmo01_2x2`[4] ⇒ `hopdepdong01_2x2`[4]
  4. `giayluagoiqua_2x2`[4] → `vayhoa_2x3`[6] ⇒ `vaygoigiaylua_2x2`[4]
- **Lời giải (1 lần ghép, 8 trạng thái khả dĩ):**
  1. #3: kéo `naphopdep01_2x2` lên `hopdepmo01_2x2`
  → còn 8 món lên bảng: `aoquanbo01_2x2`[4], `giayluagoiqua_2x2`[4], `hopdepdong01_2x2`[4], `nuochoaxitquancao01_1x2`[2], `phongbimo_1x2`[2], `thiepchucmung_1x2`[2], `thobong_2x3`[6], `vayhoa_2x3`[6] — 30/30 ô (khít)

- **Ghi chú 2026-12-13:** đổi hai công thức trùng chapter 1 (tất trái + phải, bàn là) thành thiệp → phong bì (một chiều) và giấy lụa → váy; kích thước món giữ nguyên.

## L9 · grill-a — "Patio Grill Out" (Grill)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 4x3:** `suontomahawkgiavi_1x2`[2], `suontomahawknguocgiavi_1x2`[2], `suonlon_2x1`[2], `nhieungocat_2x1`[2], `xiengo_1x2`[2], `nhieumangtay_1x2`[2]  → tổng 12 ô
- **Công thức (1/1 dùng được):**
  1. `nhieungocat_2x1`[2] ⇄ `xiengo_1x2`[2] ⇒ `ngoxien_1x2`[2]  _[xienthit Visual]_
- **Khi thắng:** `suontomahawkgiavi_1x2` → Cooked, `suontomahawknguocgiavi_1x2` → Cooked, `suonlon_2x1` → Cooked, `nhieumangtay_1x2` → Cooked, `ngoxien_1x2` → Cooked
- **Lời giải (0 lần ghép, 2 trạng thái khả dĩ):**
  → còn 6 món lên bảng: `nhieumangtay_1x2`[2], `nhieungocat_2x1`[2], `suonlon_2x1`[2], `suontomahawkgiavi_1x2`[2], `suontomahawknguocgiavi_1x2`[2], `xiengo_1x2`[2] — 12/12 ô (khít)

## L10 · grill-b — "Whole Roast BBQ" (Grill)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 5x4:** `gasong_2x2`[4], `sotphetcocayphet_1x1`[1], `xiengo_1x2`[2], `khaykhoaitaycat_2x2`[4], `cucbo_1x1`[1], `batthitbootcat_1x1`[1], `xienraucu_1x2`[2], `diaxucxichsong_2x1`[2], `xiengo01_2x1`[2]  → tổng 19 ô
- **Công thức (4/5 dùng được):**
  1. `sotphetcocayphet_1x1`[1] → `gasong_2x2`[4] ⇒ `gaphetsot_2x2`[4]  _[phetBo_tomHum 58 Visual]_
  2. `cucbo_1x1`[1] → `khaykhoaitaycat_2x2`[4] ⇒ `khoaitaycatbo_2x2`[4]
  3. `diaxucxichsong_2x1`[2] ⇄ `xiengo01_2x1`[2] ⇒ `xienxucxich_2x1`[2]
  4. `batthitbootcat_1x1`[1] ⇄ `xiengo_1x2`[2] ⇒ `xienthitdaydu_1x2`[2]
  5. ✗ `batotchuongnhieumau_1x1`[1] ⇄ `xienthit_1x2`[2] ⇒ `xienthitdaydu_1x2`[2]
- **Khi thắng:** `gaphetsot_2x2` → Cooked, `khoaitaycatbo_2x2` → Cooked, `miengsteaksong_2x1` → Cooked, `xienraucu_1x2` → Cooked, `xienthitdaydu_1x2` → Cooked, `xienxucxich_2x1` → Cooked
- **Lời giải (2 lần ghép, 16 trạng thái khả dĩ):**
  1. #1: kéo `sotphetcocayphet_1x1` lên `gasong_2x2`
  2. #3: kéo `diaxucxichsong_2x1` lên `xiengo01_2x1`
  → còn 7 món lên bảng: `batthitbootcat_1x1`[1], `cucbo_1x1`[1], `gaphetsot_2x2`[4], `khaykhoaitaycat_2x2`[4], `xiengo_1x2`[2], `xienraucu_1x2`[2], `xienxucxich_2x1`[2] — 16/16 ô (khít)

## L11 · grill-c — "Hearty Skewers" (Grill)
- **Bảng:** 16 ô — Grid_1 4x4 (bếp nướng điện, bỏ 2 ô chết và cà chua trang trí)
- **Khay 7x5:** `quexientrong_2x1`[2] x2, `thitbokhoi_1x1`[1], `otchuong_1x1`[1], `gakhoi_1x1`[1], `sotteriyaki_1x1`[1], `khaybac1_2x2`[4], `goinui_1x2`[2], `chaikemsua_1x2`[2], `batphomai_1x1`[1], `khaydungcahoi_2x1`[2], `daocanngan_1x2`[2], `latchanh_1x1`[1], `tangsuonlongiavi_2x1`[2], `banhburgermo_2x2`[4], `thitboburger_1x1`[1]  → tổng 30 ô
- **Công thức (12, một chiều, đổi 2026-12-16):**
  1. `thitbokhoi_1x1` → `quexientrong_2x1` ⇒ `xienbo_2x1`; `otchuong_1x1` → `xienbo_2x1` ⇒ `xienborau_2x1`
  2. `gakhoi_1x1` → `quexientrong_2x1` ⇒ `xienga_2x1`; `sotteriyaki_1x1` → `xienga_2x1` ⇒ `xiengateriyaki_2x1`
  3. Nui: `goinui_1x2` → `khaybac1_2x2` ⇒ `khaybacnui1_2x2`; rồi kem và phô mai theo thứ tự tuỳ ý (4 luật cũ) ⇒ `khaynuiphomaihoanthien_2x2`
  4. `daocanngan_1x2` → `khaydungcahoi_2x1` ⇒ `miengfilletcahoi_2x1`; `latchanh_1x1` → ⇒ `filletcahoichanh_2x1`
  5. `thitboburger_1x1` → `banhburgermo_2x2` ⇒ `burger_2x2`
- **Lời giải (10 lần ghép, 16 bước)**
  → 6 món lên bảng: `xienborau_2x1`, `xiengateriyaki_2x1`, `khaynuiphomaihoanthien_2x2`, `filletcahoichanh_2x1`, `tangsuonlongiavi_2x1`, `burger_2x2` — 16/16 ô (khít)

## L12 · grill-d — "Grand Grill Party" (Grill)
- **Bảng:** 18 ô — Grid_1 6x3 (vỉ nướng bãi biển)
- **Khay 7x5:** `cahongsong_3x1`[3], `daongan_1x2`[2], `latchanhvang_1x1`[1], `logiavicanuong_1x1`[1], `tomhumcatnua_1x2`[2] x2, `sotbotoikemcayquet_1x1`[1] (công cụ, 3 lượt), `sodiepsong_1x1`[1], `tomsong_2x1`[2], `muoiot_1x1`[1], `khayraucusong_2x2`[4], `dauoliu_1x1`[1], `traidua_2x2`[4], `onghut_1x1`[1]  → tổng 26 ô
- **Công thức (10, một chiều, đổi 2026-12-16):**
  1. `daongan_1x2` → `cahongsong_3x1` ⇒ `cahongkhua_3x1` (dao hết)
  2. `latchanhvang_1x1` → `cahongkhua_3x1` ⇒ `cahongchanh_3x1`; `logiavicanuong_1x1` → `cahongchanh_3x1` ⇒ `cahongtamgiavichanh_3x1`
  3. `logiavicanuong_1x1` → `cahongkhua_3x1` ⇒ `cahongtamgiavi_3x1`; `latchanhvang_1x1` → `cahongtamgiavi_3x1` ⇒ `cahongtamgiavichanh_3x1`
  4. `sotbotoikemcayquet_1x1` → `tomhumcatnua_1x2` ⇒ `tomhumcatnuanuong_1x2` (bát giữ, trừ lượt; 2 lần)
  5. `sotbotoikemcayquet_1x1` → `sodiepsong_1x1` ⇒ `sodiepnuong_1x1` (lượt cuối, bát biến mất)
  6. `muoiot_1x1` → `tomsong_2x1` ⇒ `tommuoiot_2x1`
  7. `dauoliu_1x1` → `khayraucusong_2x2` ⇒ `khayraucunuong_2x2`
  8. `onghut_1x1` → `traidua_2x2` ⇒ `duacongonghut_2x2`
- **Lời giải (9 lần ghép, 16 bước):** cá 3 bước, tôm hùm x2 + sò điệp bằng bát sốt, tôm, rau củ, dừa
  → 7 món lên bảng: `cahongtamgiavichanh_3x1`[3], `tomhumcatnuanuong_1x2`[2] x2, `sodiepnuong_1x1`[1], `tommuoiot_2x1`[2], `khayraucunuong_2x2`[4], `duacongonghut_2x2`[4] — 18/18 ô (khít)

## L13 · sweetbox-a — "Donut Day" (Sweet Box)
- **Bảng:** 16 ô — Grid_1 2x2; Grid_2 2x2; Grid_3 2x2; Grid_4 2x2
- **Khay 5x5:** `khaybotdonutbacai_3x1`[3], `chaodauchien01_2x2`[4] (KHÓA), `batbotduongkemray_1x1`[1], `tuibatsotmatcha_1x2`[2], `tuibatsotkemdau_1x2`[2], `nhieudaucat_1x1`[1], `donutkemblueberry_2x2`[4]  → tổng 17 ô
- **Công thức (5/5 dùng được):**
  1. `khaybotdonutbacai_3x1`[3] → `chaodauchien01_2x2`[4] ⇒ `donutran_2x2`[4] + `donutran_2x2`[4] + `donutran_2x2`[4]
  2. `tuibatsotmatcha_1x2`[2] → `donutran_2x2`[4] ⇒ `donutmatcha_2x2`[4]
  3. `tuibatsotkemdau_1x2`[2] → `donutran_2x2`[4] ⇒ `donutkemdau_2x2`[4]
  4. `nhieudaucat_1x1`[1] → `donutkemdau_2x2`[4] ⇒ `donutkemdauhoanthien_2x2`[4]
  5. `batbotduongkemray_1x1`[1] → `donutran_2x2`[4] ⇒ `donutracduong_2x2`[4]  _[racphomai Visual]_
- **Lời giải (5 lần ghép, 17 trạng thái khả dĩ):**
  1. #1: kéo `khaybotdonutbacai_3x1` lên `chaodauchien01_2x2`
  2. #2: kéo `tuibatsotmatcha_1x2` lên `donutran_2x2`
  3. #3: kéo `tuibatsotkemdau_1x2` lên `donutran_2x2`
  4. #4: kéo `nhieudaucat_1x1` lên `donutkemdau_2x2`
  5. #5: kéo `batbotduongkemray_1x1` lên `donutran_2x2`
  → còn 4 món lên bảng: `donutkemblueberry_2x2`[4], `donutkemdauhoanthien_2x2`[4], `donutmatcha_2x2`[4], `donutracduong_2x2`[4] — 16/16 ô (khít)

## L14 · sweetbox-b — "Chocolate Workshop" (Sweet Box)
- **Bảng:** 12 ô — Grid_1 4x1; Grid_2 4x1; Grid_3 4x1
- **Khay 6x4:** `nhanbanhlon_2x2`[4], `daobep_1x2`[2], `tosocolatrangchay_2x2`[4] (dùng 2 lần), `noinuocsoi_2x2`[4], `tonhieuthanhsocoladen_2x2`[4] (dùng 2 lần), `khuonhinhmeo_1x1`[1], `khuonhinhla_1x1`[1], `khuonhinhtraitim_1x1`[1], `khuonhinhtaymeo_1x1`[1]  → tổng 22 ô
- **Công thức (18/18 dùng được):**
  1. `daobep_1x2`[2] → `nhanbanhlon_2x2`[4] ⇒ `nhanbanhcat_1x1`[1] + `nhanbanhcat_1x1`[1] + `nhanbanhcat_1x1`[1] + `nhanbanhcat_1x1`[1]  _[chatga Visual]_
  2. `khuonhinhmeo_1x1`[1] ⇄ `nhanbanhcat_1x1`[1] ⇒ `nhanhinhmeo_1x1`[1]  _[Nhet A vao B Visual]_
  3. `khuonhinhla_1x1`[1] ⇄ `nhanbanhcat_1x1`[1] ⇒ `nhanhinhla_1x1`[1]  _[Nhet A vao B Visual]_
  4. `khuonhinhtraitim_1x1`[1] ⇄ `nhanbanhcat_1x1`[1] ⇒ `nhanhinhtraitim_1x1`[1]  _[Nhet A vao B Visual]_
  5. `khuonhinhtaymeo_1x1`[1] ⇄ `nhanbanhcat_1x1`[1] ⇒ `nhanhinhtaymeo_1x1`[1]  _[Nhet A vao B Visual]_
  6. `tonhieuthanhsocoladen_2x2`[4] → `noinuocsoi_2x2`[4] ⇒ `tosocoladenchay_2x2`[4] (dùng 2 lần)
  7. `nhanhinhla_1x1`[1] ⇄ `tosocoladenchay_2x2`[4] ⇒ `viensocoladenhinhla_1x1`[1] + `tosocoladenchay_2x2`[4] giữ lại
  8. `nhanhinhtraitim_1x1`[1] ⇄ `tosocoladenchay_2x2`[4] ⇒ `viensocoladentraitimhanhnhan_1x1`[1] + `tosocoladenchay_2x2`[4] giữ lại
  9. `nhanhinhmeo_1x1`[1] ⇄ `tosocolatrangchay_2x2`[4] ⇒ `viensocolatranghinhmeo_1x1`[1] + `tosocolatrangchay_2x2`[4] giữ lại
  10. `nhanhinhtaymeo_1x1`[1] ⇄ `tosocolatrangchay_2x2`[4] ⇒ `viensocolatrangtaymeo_1x1`[1] + `tosocolatrangchay_2x2`[4] giữ lại
  11. `nhanhinhmeo_1x1`[1] ⇄ `tosocoladenchay_2x2`[4] ⇒ `viensocoladenhinhmeo_1x1`[1] + `tosocoladenchay_2x2`[4] giữ lại
  12. `nhanhinhtaymeo_1x1`[1] ⇄ `tosocoladenchay_2x2`[4] ⇒ `viensocoladentaymeo_1x1`[1] + `tosocoladenchay_2x2`[4] giữ lại
  13. `nhanhinhla_1x1`[1] ⇄ `tosocolatrangchay_2x2`[4] ⇒ `viensocolatranghinhla_1x1`[1] + `tosocolatrangchay_2x2`[4] giữ lại
  14. `nhanhinhtraitim_1x1`[1] ⇄ `tosocolatrangchay_2x2`[4] ⇒ `viensocolatrangtraitimhanhnhan_1x1`[1] + `tosocolatrangchay_2x2`[4] giữ lại
  15. `nhanhinhmeo_1x1`[1] ⇄ `tosocoladenchay_2x2`[4] ⇒ `viensocoladenhinhmeo_1x1`[1] + `tosocoladenchay_2x2`[4] giữ lại
  16. `nhanhinhtaymeo_1x1`[1] ⇄ `tosocoladenchay_2x2`[4] ⇒ `viensocoladentaymeo_1x1`[1] + `tosocoladenchay_2x2`[4] giữ lại
  17. `nhanhinhla_1x1`[1] ⇄ `tosocolatrangchay_2x2`[4] ⇒ `viensocolatranghinhla_1x1`[1] + `tosocolatrangchay_2x2`[4] giữ lại
  18. `nhanhinhtraitim_1x1`[1] ⇄ `tosocolatrangchay_2x2`[4] ⇒ `viensocolatrangtraitimhanhnhan_1x1`[1] + `tosocolatrangchay_2x2`[4] giữ lại
- **Lời giải (6 lần ghép, 526 trạng thái khả dĩ):**
  1. #1: kéo `daobep_1x2` lên `nhanbanhlon_2x2`
  2. #2: kéo `khuonhinhmeo_1x1` lên `nhanbanhcat_1x1`
  3. #3: kéo `khuonhinhla_1x1` lên `nhanbanhcat_1x1`
  4. #4: kéo `khuonhinhtraitim_1x1` lên `nhanbanhcat_1x1`
  5. #5: kéo `khuonhinhtaymeo_1x1` lên `nhanbanhcat_1x1`
  6. #6: kéo `tonhieuthanhsocoladen_2x2` lên `noinuocsoi_2x2`
  → còn 6 món lên bảng: `nhanhinhla_1x1`[1], `nhanhinhmeo_1x1`[1], `nhanhinhtaymeo_1x1`[1], `nhanhinhtraitim_1x1`[1], `tosocoladenchay_2x2`[4], `tosocolatrangchay_2x2`[4] — 12/12 ô (khít)

## L15 · sweetbox-c — "Cake Box" (Sweet Box)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 4x3:** `cotbanhdau_1x2`[2], `cotbanhxoai_1x2`[2], `tuibatkemxoai_2x1`[2], `tuibatsotdautay_2x1`[2], `miengbanhkemvietquat_1x2`[2], `nhieudautay_1x1`[1], `batxoaicatvuong_1x1`[1]  → tổng 12 ô
- **Công thức (4/4 dùng được):**
  1. `tuibatkemxoai_2x1`[2] → `cotbanhxoai_1x2`[2] ⇒ `banhphukemxoai_1x2`[2]
  2. `tuibatsotdautay_2x1`[2] → `cotbanhdau_1x2`[2] ⇒ `banhphukemdau_1x2`[2]
  3. `batxoaicatvuong_1x1`[1] → `banhphukemxoai_1x2`[2] ⇒ `banhkemxoai_1x2`[2]
  4. `nhieudautay_1x1`[1] → `banhphukemdau_1x2`[2] ⇒ `banhkemdautay_1x2`[2]
- **Lời giải (4 lần ghép, 9 trạng thái khả dĩ):**
  1. #1: kéo `tuibatkemxoai_2x1` lên `cotbanhxoai_1x2`
  2. #2: kéo `tuibatsotdautay_2x1` lên `cotbanhdau_1x2`
  3. #3: kéo `batxoaicatvuong_1x1` lên `banhphukemxoai_1x2`
  4. #4: kéo `nhieudautay_1x1` lên `banhphukemdau_1x2`
  → còn 3 món lên bảng: `banhkemdautay_1x2`[2], `banhkemxoai_1x2`[2], `miengbanhkemvietquat_1x2`[2] — 6/6 ô (khít)

## L16 · sweetbox-d — "Candy Fest" (Sweet Box)
- **Bảng:** 6 ô — Grid_A 1x1 tag A [slot]; Grid_B 1x1 tag B [slot]; Grid_C 1x1 tag C [slot]; Grid_D 1x1 tag D [slot]; Grid_E 1x1 tag E [slot]; Grid_F 1x1 tag F [slot]
- **Khay 6x6:** `caykeodaimiengcam_1x2`[2], `miengkeotovoquadua_2x2`[4], `miengkeotovotrangquadua_2x2`[4], `miengkeotoruotquadua_1x2`[2], `daocatkeo_1x1`[1] (dùng 2 lần), `goikeoskittles_2x1`[2], `goikeodeohinhthu_1x2`[2], `keo02_2x1`[2] (dùng 2 lần), `nhieukeohinhburger_2x2`[4] (tag D), `nhieukeohinhquatrung_2x2`[4] (tag A)  → tổng 27 ô
- **Công thức (8/8 dùng được):**
  1. `miengkeotoruotquadua_1x2`[2] ⇄ `miengkeotovotrangquadua_2x2`[4] ⇒ `miengkeovotrangruot_2x2`[4]
  2. `miengkeotovotrangquadua_2x2`[4] ⇄ `miengkeotovoquadua_2x2`[4] ⇒ `miengkeovoxanhvotrang_2x2`[4]
  3. `miengkeovotrangruot_2x2`[4] ⇄ `miengkeotovoquadua_2x2`[4] ⇒ `caykeodaimiengdua_1x2`[2]
  4. `miengkeotoruotquadua_1x2`[2] ⇄ `miengkeovoxanhvotrang_2x2`[4] ⇒ `caykeodaimiengdua_1x2`[2]
  5. `daocatkeo_1x1`[1] → `caykeodaimiengcam_1x2`[2] ⇒ `nhieukeohinhmiengcam_2x2`[4] (tag E) + `daocatkeo_1x1`[1] giữ lại
  6. `daocatkeo_1x1`[1] → `caykeodaimiengdua_1x2`[2] ⇒ `nhieukeohinhmiengduahau_2x2`[4] (tag B) + `daocatkeo_1x1`[1] giữ lại  _[daoBepNhat cat sushi Visual]_
  7. `keo02_2x1`[2] → `goikeodeohinhthu_1x2`[2] ⇒ `nhieukeodeohinhthu_2x2`[4] (tag C) + `keo02_2x1`[2] giữ lại
  8. `keo02_2x1`[2] → `goikeoskittles_2x1`[2] ⇒ `nhieukeoskittles_2x2`[4] (tag F) + `keo02_2x1`[2] giữ lại
- **Lời giải (6 lần ghép, 56 trạng thái khả dĩ):**
  1. #1: kéo `miengkeotoruotquadua_1x2` lên `miengkeotovotrangquadua_2x2`
  2. #3: kéo `miengkeovotrangruot_2x2` lên `miengkeotovoquadua_2x2`
  3. #5: kéo `daocatkeo_1x1` lên `caykeodaimiengcam_1x2`
  4. #6: kéo `daocatkeo_1x1` lên `caykeodaimiengdua_1x2` — daocatkeo_1x1 hết lượt
  5. #7: kéo `keo02_2x1` lên `goikeodeohinhthu_1x2`
  6. #8: kéo `keo02_2x1` lên `goikeoskittles_2x1` — keo02_2x1 hết lượt
  → còn 6 món lên bảng: `nhieukeodeohinhthu_2x2`[4], `nhieukeohinhburger_2x2`[4], `nhieukeohinhmiengcam_2x2`[4], `nhieukeohinhmiengduahau_2x2`[4], `nhieukeohinhquatrung_2x2`[4], `nhieukeoskittles_2x2`[4] — 6/6 khe

## L17 · kitpack-a — "Sewing Kit" (Kit Pack)
- **Bảng:** 16 ô — Grid_1 4x2; Grid_2 4x2
- **Khay 6x4:** `cuonlenhong_1x2`[2], `tuidungcaydancosan_2x2`[4], `haicaydanlendon_1x2`[2], `hopdungghimnhieumaumo_1x1`[1], `naphopdungghim_1x1`[1], `thuocdaycuon_1x1`[1], `cuonlenvangchuabuoc_1x2`[2], `daybuoclen_1x1`[1], `cuonlenxanhbacha_2x1`[2], `tuivaicuonkimmoctrong_2x1`[2], `bokimmoc_1x1`[1], `ghimdaumau_1x1`[1], `goicamghimtrong_1x1`[1], `hopcucao_1x1`[1]  → tổng 22 ô
- **Công thức (5/5 dùng được, đều bắt buộc):**
  1. `haicaydanlendon_1x2`[2] → `tuidungcaydancosan_2x2`[4] ⇒ `tuidungcaydancosandaydu_2x2`[4]
  2. `naphopdungghim_1x1`[1] → `hopdungghimnhieumaumo_1x1`[1] ⇒ `hopdungghimnhieumau_1x1`[1]
  3. `daybuoclen_1x1`[1] → `cuonlenvangchuabuoc_1x2`[2] ⇒ `cuonlenvang_1x2`[2]
  4. `bokimmoc_1x1`[1] → `tuivaicuonkimmoctrong_2x1`[2] ⇒ `tuivaicuonkimmoc_2x1`[2]
  5. `ghimdaumau_1x1`[1] → `goicamghimtrong_1x1`[1] ⇒ `goicamghim_1x1`[1]
- **Lời giải (5 lần ghép, 14 bước):** xem `Tools/solutions/sol_017.txt`
  → còn 10 món lên bảng: Grid_1 `cuonlenhong_1x2`, `tuidungcaydancosandaydu_2x2`, `thuocdaycuon_1x1`, `hopdungghimnhieumau_1x1`; Grid_2 `cuonlenvang_1x2`, `cuonlenxanhbacha_2x1` (trên), `tuivaicuonkimmoc_2x1` (dưới), `hopcucao_1x1` (trên phải), `goicamghim_1x1` (dưới phải) — 16/16 ô (khít)
- **Ghi chú (2026-12-14):** khung dưới làm lại theo bản phác của Art (`_art_staging/l017/L017_level_demo_v1.png`); trước đó bảng chỉ lấp 10/16 ô.

## L18 · kitpack-b — "Beauty Essentials" (Kit Pack)
- **Bảng:** 16 ô — Grid_1 4x2; Grid_2 4x2
- **Khay 5x5:** `tongdocattockhongluoi_1x2`[2], `luoidaotongdo_1x1`[1], `chaixittoc_1x2`[2], `maysaytochinhchuL_2x2`[3], `logomtocmo_1x1`[1], `naplogom_1x1`[1], `cayluoclon_1x2`[2], `binhxitamtocmo_1x1`[1], `napbinhxitcovoi_1x2`[2], `hopdunglouontoc_1x2`[2]  → tổng 17 ô
- **Công thức (4/4 dùng được, đều bắt buộc):**
  1. `napbinhxitcovoi_1x2`[2] → `binhxitamtocmo_1x1`[1] ⇒ `binhxitamtoc_1x2`[2]
  2. `naplogom_1x1`[1] → `logomtocmo_1x1`[1] ⇒ `logom_1x1`[1]
  3. `luoidaotongdo_1x1`[1] → `tongdocattockhongluoi_1x2`[2] ⇒ `tongdocattoc_1x2`[2]
  4. `keptoc_1x1`[1] → `thecaikeptoctrong_1x2`[2] ⇒ `thecaikeptoc_1x2`[2]
- **Lời giải (4 lần ghép):** xem `Tools/solutions/sol_018.txt` — 16/16 ô (khít)
- **Ghi chú (2026-12-14):** thêm thẻ cài kẹp tóc (khay: `thecaikeptoctrong_1x2`, `keptoc_1x1`) vào cột phải Grid_2, trước đó trống 2 ô.

## L19 · kitpack-c — "Tech Kit" (Kit Pack)
- **Bảng:** 12 ô — Grid_1 3x2; Grid_2 3x2
- **Khay 5x3:** `ocungssddidong_1x2`[2], `cucsacduphong_2x2`[4], `khaydungthenhomo_3x1`[3], `thenho_1x1`[1], `camhanhtrinhgopro_1x1`[1], `casetainghemo01_1x1`[1], `haitainghe_1x1`[1], `cuondaysac_1x1`[1]  → tổng 14 ô
- **Công thức (2/2 dùng được):**
  1. `haitainghe_1x1`[1] → `casetainghemo01_1x1`[1] ⇒ `casetainghedong01_1x1`[1]
  2. `thenho_1x1`[1] → `khaydungthenhomo_3x1`[3] ⇒ `khaydungthenhodong_3x1`[3]
- **Lời giải (2 lần ghép, 4 trạng thái khả dĩ):**
  1. #1: kéo `haitainghe_1x1` lên `casetainghemo01_1x1`
  2. #2: kéo `thenho_1x1` lên `khaydungthenhomo_3x1`
  → còn 6 món lên bảng: `camhanhtrinhgopro_1x1`[1], `casetainghedong01_1x1`[1], `cucsacduphong_2x2`[4], `cuondaysac_1x1`[1], `khaydungthenhodong_3x1`[3], `ocungssddidong_1x2`[2] — 12/12 ô (khít)

## L20 · kitpack-d — "Care Kit" (Kit Pack)
- **Bảng:** 16 ô — Grid_1 4x2; Grid_2 4x2
- **Khay 6x4:** `tuidungmaydohuyetapmo_2x2`[4], `maydohuyepap_2x2`[4], `hopgangtay_2x2`[4], `cuongbanggac_1x2`[2], `lothuocgiamdautrongkemnap_2x1`[2], `nhieuthuocgiamdau_1x1`[1], `hopdungnhietkemo01_2x1`[2], `nhietke01_2x1`[2]  → tổng 21 ô
- **Công thức (4/4 dùng được, đều bắt buộc):**
  1. `nhietke01_2x1`[2] → `hopdungnhietkemo01_2x1`[2] ⇒ `hopdungnhietke_2x1`[2]
  2. `maydohuyepap_2x2`[4] → `tuidungmaydohuyetapmo_2x2`[4] ⇒ `tuidungmaydohuyetap_2x2`[4]
  3. `nhieuthuocgiamdau_1x1`[1] → `lothuocgiamdautrongkemnap_2x1`[2] ⇒ `lothuocgiamdau_1x2`[2]
  4. `xapkhautrang_1x1`[1] → `hopkhautrangtrong_2x1`[2] ⇒ `hopkhautrang_2x1`[2]
- **Lời giải (4 lần ghép):** xem `Tools/solutions/sol_020.txt` — 16/16 ô (khít)
- **Ghi chú (2026-12-14):** thêm hộp khẩu trang (khay: `hopkhautrangtrong_2x1`, `xapkhautrang_1x1`) vào Grid_2(2,0), trước đó trống 2 ô.

## L21 · travel-e — "Skincare Pouch" (Travel)

Level 19, Chapter 4 — thiết kế lại 2026-12-14, người dùng duyệt.
- **Bảng:** 20 ô — Grid_1 4x3; Grid_2 4x2
- **Khay 6x5:** `hopkhanlaumo_2x2`[4], `khanlau_1x1`[1], `tuimyphammo_2x2`[4], `tuypsuaruamat_1x2`[2], `bongtaytrang_1x1`[1], `naploduongdaongbopnhogiot_1x2`[2], `loduongdamatmo_1x1`[1], `keptoccangcua_1x2`[2], `daybuoctoc01_1x1`[1], `loxitkhoangchoda_1x3`[3], `bangdoskincare_2x1`[2], `matnagiay_1x1`[1], `toner_1x2`[2]  → tổng 26 ô
- **Công thức (5 lần ghép, đều bắt buộc: 26 − 6 = 20 ô):**
  1. `naploduongdaongbopnhogiot_1x2`[2] ⇄ `loduongdamatmo_1x1`[1] ⇒ `loduongdamatdong_1x2`[2]
  2. `khanlau_1x1`[1] → `hopkhanlaumo_2x2`[4] ⇒ `hopkhanlautrangdiem_2x2`[4]
  3. `tuypsuaruamat_1x2`[2] → `tuimyphammo_2x2`[4] ⇒ `tuimyphamcosuaruamat_2x2`[4]
  4. `bongtaytrang_1x1`[1] → `tuimyphamcosuaruamat_2x2` ⇒ `tuiskincareday_2x2`[4]
     (thứ tự ngược: `bongtaytrang_1x1` → `tuimyphammo_2x2` ⇒ `tuimyphamcobong_2x2`; `tuypsuaruamat_1x2` → `tuimyphamcobong_2x2` ⇒ `tuiskincareday_2x2`)
  5. `daybuoctoc01_1x1`[1] → `keptoccangcua_1x2`[2] ⇒ `bokeptoc_1x2`[2]
- **Lời giải (5 lần ghép, simfast, `Tools/solutions/sol_021.txt`):**
  → còn 8 món lên bảng: `hopkhanlautrangdiem_2x2`[4], `tuiskincareday_2x2`[4], `loxitkhoangchoda_1x3`[3], `toner_1x2`[2], `bokeptoc_1x2`[2], `bangdoskincare_2x1`[2], `loduongdamatdong_1x2`[2], `matnagiay_1x1`[1] — 20/20 ô (khít)

## L22 · travel-f — "Long Flight" (Travel)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x4:** `tuivaidunggiaytrong_2x2`[4], `doigiaythethao_2x2`[4], `goingumaybayxephoi_2x2`[4], `bomhoi_1x1`[1], `sachdulich_1x2`[2], `kepdanhdausach_1x1`[1], `khanquangcogap_2x1`[2], `doigangtay_2x1`[2], `cuondoitatxanh_1x1`[1], `cuondoitatdo_1x1`[1]  → tổng 22 ô
- **Công thức (3/3 dùng được, cả 3 đều bắt buộc vì bảng chỉ vừa 16 ô):**
  1. `bomhoi_1x1`[1] → `goingumaybayxephoi_2x2`[4] ⇒ `goingumaybay_2x2`[4]
  2. `doigiaythethao_2x2`[4] ⇄ `tuivaidunggiaytrong_2x2`[4] ⇒ `tuivaidunggiay_2x2`[4]
  3. `kepdanhdausach_1x1`[1] → `sachdulich_1x2`[2] ⇒ `sachdulichcokep_1x2`[2]
- **Lời giải (3 lần ghép):** #2, #3, #1 rồi xếp
  → còn 7 món lên bảng: `goingumaybay_2x2`[4], `tuivaidunggiay_2x2`[4], `khanquangcogap_2x1`[2], `doigangtay_2x1`[2], `sachdulichcokep_1x2`[2], `cuondoitatxanh_1x1`[1], `cuondoitatdo_1x1`[1] — 16/16 ô (khít)

## L23 · travel-c — "Summer Trip" (Travel)
- **Bảng:** 16 ô — Grid_1 4x2; Grid_2 4x2
- **Khay 6x4:** `aonhan_2x2`[4], `doisneakerthieuday_2x2`[4], `hopquachuathatno_2x2`[4], `chongaoquangap_2x2`[4], `banlahetnuoc_1x2`[2], `cocnuoc_1x1`[1], `daygiay_1x1`[1], `ruybang_1x1`[1]  → tổng 21 ô
- **Công thức (4/4 dùng được, cả 4 đều bắt buộc):**
  1. `cocnuoc_1x1`[1] → `banlahetnuoc_1x2`[2] ⇒ `banla_1x2`[2]
  2. `banla_1x2`[2] → `aonhan_2x2`[4] ⇒ `aogap_2x2`[4]
  3. `daygiay_1x1`[1] → `doisneakerthieuday_2x2`[4] ⇒ `hopgiaysneaker_2x2`[4]
  4. `ruybang_1x1`[1] → `hopquachuathatno_2x2`[4] ⇒ `hopquathatno_2x2`[4]
- **Lời giải (4 lần ghép; #1 rồi #2 là chuỗi hai bước):** #1, #2, #3, #4 rồi xếp
  → còn 4 món lên bảng: `aogap_2x2`[4], `hopgiaysneaker_2x2`[4], `hopquathatno_2x2`[4], `chongaoquangap_2x2`[4] — 16/16 ô (khít)

## L24 · travel-d — "The Big Trip" (Travel)
- **Bảng:** 24 ô — Grid_1 3x4; Grid_2 3x4
- **Khay 6x5:** `chongquanao_2x2`[4], `munantron_2x2`[4], `tuidungdotrangdiem_2x2`[4], `mayxaytoc_2x2`[3, chữ L], `mayanhkhongday_1x2`[2], `khancuon_1x2`[2], `hopdungtrangsuc_1x2`[2], `hopytemo_1x1`[1], `nhieuthuoc_1x1`[1], `hopkhanuot_1x1`[1], `cuclens_1x1`[1], `hoacaimu_1x1`[1], `daydeomayanh_1x1`[1]  → tổng 27 ô
- **Công thức (3/3 dùng được, cả 3 đều bắt buộc):**
  1. `nhieuthuoc_1x1`[1] → `hopytemo_1x1`[1] ⇒ `hopyte_1x1`[1]
  2. `hoacaimu_1x1`[1] → `munantron_2x2`[4] ⇒ `munan_2x2`[4]
  3. `daydeomayanh_1x1`[1] → `mayanhkhongday_1x2`[2] ⇒ `mayanh_1x2`[2]
- **Lời giải (3 lần ghép):** #1, #2, #3 rồi xếp (xem `Tools/solutions/sol_024.txt`)
  → còn 10 món lên bảng: `chongquanao_2x2`[4], `munan_2x2`[4], `tuidungdotrangdiem_2x2`[4], `mayxaytoc_2x2`[3], `mayanh_1x2`[2], `khancuon_1x2`[2], `hopdungtrangsuc_1x2`[2], `hopyte_1x1`[1], `hopkhanuot_1x1`[1], `cuclens_1x1`[1] — 24/24 ô (khít)

## L25 · drawingspace-a — "Drawing Set" (Drawing Space)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x6:** `tuypmaudo_2x1`[2], `tuypmauxanhduong_2x1`[2], `tuypmauvang_2x1`[2], `sovemo_4x3`[12], `giayvesketchlungtung_2x3`[6], `tuidungbutmo_3x1`[3], `butchi_2x1`[2], `cuctay_1x1`[1], `nambutlong_1x3`[3] (xoay 90°)  → tổng 33 ô
- **Công thức (13/13 dùng được):**
  1. `giayvesketchlungtung_2x3`[6] ⇄ `sovemo_4x3`[12] ⇒ `sovedong_2x3`[6]
  2. `butchi_2x1`[2] → `tuidungbutmo_3x1`[3] ⇒ `tudungbutchi_3x1`[3]
  3. `cuctay_1x1`[1] → `tuidungbutmo_3x1`[3] ⇒ `tuidungbuttay_3x1`[3]
  4. `nambutlong_1x3`[3] → `tuidungbutmo_3x1`[3] ⇒ `tudungbutlong_3x1`[3]
  5. `butchi_2x1`[2] → `tudungbutlong_3x1`[3] ⇒ `tudungbutchilong_3x1`[3]
  6. `nambutlong_1x3`[3] → `tudungbutchi_3x1`[3] ⇒ `tudungbutchilong_3x1`[3]
  7. `nambutlong_1x3`[3] → `tuidungbuttay_3x1`[3] ⇒ `tudungbuttaylong_3x1`[3]
  8. `cuctay_1x1`[1] → `tudungbutlong_3x1`[3] ⇒ `tudungbuttaylong_3x1`[3]
  9. `butchi_2x1`[2] → `tuidungbuttay_3x1`[3] ⇒ `tudungbutchitay_3x1`[3]
  10. `cuctay_1x1`[1] → `tudungbutchi_3x1`[3] ⇒ `tudungbutchitay_3x1`[3]
  11. `cuctay_1x1`[1] → `tudungbutchilong_3x1`[3] ⇒ `tuidungbutdong_3x1`[3]
  12. `butchi_2x1`[2] → `tudungbuttaylong_3x1`[3] ⇒ `tuidungbutdong_3x1`[3]
  13. `nambutlong_1x3`[3] → `tudungbutchitay_3x1`[3] ⇒ `tuidungbutdong_3x1`[3]
- **Lời giải (3 lần ghép, 32 trạng thái khả dĩ):**
  1. #1: kéo `giayvesketchlungtung_2x3` lên `sovemo_4x3`
  2. #2: kéo `butchi_2x1` lên `tuidungbutmo_3x1`
  3. #6: kéo `nambutlong_1x3` lên `tudungbutchi_3x1`
  → còn 6 món lên bảng: `cuctay_1x1`[1], `sovedong_2x3`[6], `tudungbutchilong_3x1`[3], `tuypmaudo_2x1`[2], `tuypmauvang_2x1`[2], `tuypmauxanhduong_2x1`[2] — 16/16 ô (khít)

## L26 · drawingspace-b — "Meownalisa" (Drawing Space)
- **Bảng:** 6 ô — Grid_1 2x3
- **Khay 5x6:** `tuypmauxanhduong_1x2`[2], `tuypmauvang_1x2`[2], `bangmauve5mautrong2_2x2`[4], `butchicun_1x2`[2], `butcove_1x2`[2], `butcove_1x2`[2], `butcove_1x2`[2], `bangvekemgiaytrang_2x3`[6], `gotbutchicam_1x1`[1]  → tổng 23 ô
- **Công thức (21/21 dùng được):**
  1. `tuypmauxanhduong_1x2`[2] → `bangmauve5mautrong2_2x2`[4] ⇒ `bangvemauve5mauxanh_2x2`[4]
  2. `tuypmauvang_1x2`[2] → `bangmauve5mautrong2_2x2`[4] ⇒ `bangvemauve5mauvang_2x2`[4]
  3. `tuypmauxanhduong_1x2`[2] → `bangvemauve5mauvang_2x2`[4] ⇒ `bangve5mau_2x2`[4] (dùng 3 lần)
  4. `tuypmauvang_1x2`[2] → `bangvemauve5mauxanh_2x2`[4] ⇒ `bangve5mau_2x2`[4] (dùng 3 lần)
  5. `butchicun_1x2`[2] ⇄ `gotbutchicam_1x1`[1] ⇒ `butchi_1x2`[2]
  6. `butchi_1x2`[2] → `bangvekemgiaytrang_2x3`[6] ⇒ `bucvesketchmonalisa_2x3`[6] (KHÓA)
  7. `butcove_1x2`[2] → `bangve5mau_2x2`[4] ⇒ `bangve5mau_2x2`[4] giữ lại + `butcovemauden_1x2`[2]
  8. `butcovemauden_1x2`[2] → `bucvesketchmonalisa_2x3`[6] ⇒ `bucvemauden_2x3`[6] (KHÓA)
  9. `butcove_1x2`[2] → `bangve5mau_2x2`[4] ⇒ `bangve5mau_2x2`[4] giữ lại + `butcovemauvang_1x2`[2]
  10. `butcovemauvang_1x2`[2] → `bucvesketchmonalisa_2x3`[6] ⇒ `bucvemauvang_2x3`[6] (KHÓA)
  11. `butcove_1x2`[2] → `bangve5mau_2x2`[4] ⇒ `bangve5mau_2x2`[4] giữ lại + `butcovemauxanhduong_1x2`[2]
  12. `butcovemauxanhduong_1x2`[2] → `bucvesketchmonalisa_2x3`[6] ⇒ `bucvemauxanh_2x3`[6] (KHÓA)
  13. `butcovemauxanhduong_1x2`[2] → `bucvemauden_2x3`[6] ⇒ `bucvemauxanhden_2x3`[6] (KHÓA)
  14. `butcovemauden_1x2`[2] → `bucvemauxanh_2x3`[6] ⇒ `bucvemauxanhden_2x3`[6] (KHÓA)
  15. `butcovemauxanhduong_1x2`[2] → `bucvemauvang_2x3`[6] ⇒ `bucvemauxanhvang_2x3`[6] (KHÓA)
  16. `butcovemauvang_1x2`[2] → `bucvemauxanh_2x3`[6] ⇒ `bucvemauxanhvang_2x3`[6]
  17. `butcovemauden_1x2`[2] → `bucvemauvang_2x3`[6] ⇒ `bucvemauvangden_2x3`[6] (KHÓA)
  18. `butcovemauvang_1x2`[2] → `bucvemauden_2x3`[6] ⇒ `bucvemauvangden_2x3`[6] (KHÓA)
  19. `butcovemauvang_1x2`[2] → `bucvemauxanhden_2x3`[6] ⇒ `bucvehoanthien_2x3`[6]
  20. `butcovemauden_1x2`[2] → `bucvemauxanhvang_2x3`[6] ⇒ `bucvehoanthien_2x3`[6]
  21. `butcovemauxanhduong_1x2`[2] → `bucvemauvangden_2x3`[6] ⇒ `bucvehoanthien_2x3`[6]
- **Lời giải (10 lần ghép, 177 trạng thái khả dĩ):**
  1. #1: kéo `tuypmauxanhduong_1x2` lên `bangmauve5mautrong2_2x2`
  2. #4: kéo `tuypmauvang_1x2` lên `bangvemauve5mauxanh_2x2`
  3. #5: kéo `butchicun_1x2` lên `gotbutchicam_1x1`
  4. #6: kéo `butchi_1x2` lên `bangvekemgiaytrang_2x3`
  5. #7: kéo `butcove_1x2` lên `bangve5mau_2x2`
  6. #8: kéo `butcovemauden_1x2` lên `bucvesketchmonalisa_2x3`
  7. #9: kéo `butcove_1x2` lên `bangve5mau_2x2`
  8. #11: kéo `butcove_1x2` lên `bangve5mau_2x2` — bangve5mau_2x2 hết lượt
  9. #13: kéo `butcovemauxanhduong_1x2` lên `bucvemauden_2x3`
  10. #19: kéo `butcovemauvang_1x2` lên `bucvemauxanhden_2x3`
  → còn 1 món lên bảng: `bucvehoanthien_2x3`[6] — 6/6 ô (khít)

## L27 · drawingspace-c — "Resin Set" (Drawing Space)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 5x4:** `daorocgiay_1x2`[2] (dùng 2 lần), `hopgiaohangto_4x4`[16]  → tổng 18 ô
- **Công thức (4/4 dùng được):**
  1. `daorocgiay_1x2`[2] → `hopgiaygiaohang_2x2`[4] ⇒ `chaiepoxyresin_1x2`[2] + `chaihardener_1x2`[2]
  2. `napdunglomau_1x1`[1] ⇄ `lomauacrylixtimmo_1x1`[1] ⇒ `lomauacrylixtim_1x1`[1]
  3. `daycuon_1x1`[1] → `quegokhuaymaulungtung_2x2`[4] ⇒ `cuonquegokhuaymau_2x1`[2]
  4. `daorocgiay_1x2`[2] → `hopgiaohangto_4x4`[16] ⇒ `lomauacrylicxanhduong_1x1`[1] + `lomauacrylicxanhla_1x1`[1] + `lomauacryliccam_1x1`[1] + `lomauacrylixtimmo_1x1`[1] + `napdunglomau_1x1`[1] + `hopgiaygiaohang_2x2`[4] + `quegokhuaymaulungtung_2x2`[4] + `hopdunggangtay_2x1`[2] + `daorocgiay_1x2`[2] giữ lại + `daycuon_1x1`[1]
- **Lời giải (2 lần ghép, 9 trạng thái khả dĩ):**
  1. #4: kéo `daorocgiay_1x2` lên `hopgiaohangto_4x4`
  2. #1: kéo `daorocgiay_1x2` lên `hopgiaygiaohang_2x2`
  → còn 10 món lên bảng: `chaiepoxyresin_1x2`[2], `chaihardener_1x2`[2], `daycuon_1x1`[1], `hopdunggangtay_2x1`[2], `lomauacryliccam_1x1`[1], `lomauacrylicxanhduong_1x1`[1], `lomauacrylicxanhla_1x1`[1], `lomauacrylixtimmo_1x1`[1], `napdunglomau_1x1`[1], `quegokhuaymaulungtung_2x2`[4] — 16/16 ô (khít)

## L28 · drawingspace-d — "Epoxy Resin Beach" (Drawing Space)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 5x5:** `khunggotranhvaitrang_3x2`[6], `lokeodinh_1x2`[2], `nhieumohinhcaydua_1x1`[1], `nhieumohinhdabien_1x1`[1], `nhieumohinhbuicay_2x1`[2], `batcatbien_1x1`[1], `lomauxanhduongnhatpharesin_1x1`[1], `lomauanhduongdampharesin_1x1`[1], `lomauanhtrangpharesin_1x1`[1], `maysay_2x2`[4]  → tổng 20 ô
- **Công thức (21/21 dùng được):**
  1. `lokeodinh_1x2`[2] → `khunggotranhvaitrang_3x2`[6] ⇒ `khunggodokeo_3x2`[6]
  2. `batcatbien_1x1`[1] → `khunggodokeo_3x2`[6] ⇒ `khunggodocat_3x2`[6]
  3. `lomauxanhduongnhatpharesin_1x1`[1] → `khunggodocat_3x2`[6] ⇒ `khunggoxanhnhat_3x2`[6]
  4. `lomauanhduongdampharesin_1x1`[1] → `khunggodocat_3x2`[6] ⇒ `khunggoxanhdam_3x2`[6]
  5. `lomauxanhduongnhatpharesin_1x1`[1] → `khunggoxanhdam_3x2`[6] ⇒ `khunggoxanhnhatdam_3x2`[6]
  6. `lomauanhduongdampharesin_1x1`[1] → `khunggoxanhnhat_3x2`[6] ⇒ `khunggoxanhnhatdam_3x2`[6]
  7. `lomauanhtrangpharesin_1x1`[1] → `khunggoxanhnhatdam_3x2`[6] ⇒ `khunggoxanhtrang_3x2`[6]
  8. `maysay_2x2`[4] → `khunggoxanhtrang_3x2`[6] ⇒ `khunggobienresin_3x2`[6]
  9. `nhieumohinhcaydua_1x1`[1] → `khunggobienresin_3x2`[6] ⇒ `khunggobiencay_3x2`[6]
  10. `nhieumohinhdabien_1x1`[1] → `khunggobienresin_3x2`[6] ⇒ `khunggobienda_3x2`[6]
  11. `nhieumohinhbuicay_2x1`[2] → `khunggobienresin_3x2`[6] ⇒ `khunggobienco_3x2`[6]
  12. `nhieumohinhdabien_1x1`[1] → `khunggobienco_3x2`[6] ⇒ `khunggobiencoda_3x2`[6]
  13. `nhieumohinhbuicay_2x1`[2] → `khunggobienda_3x2`[6] ⇒ `khunggobiencoda_3x2`[6]
  14. `nhieumohinhcaydua_1x1`[1] → `khunggobienco_3x2`[6] ⇒ `khunggobiencocay_3x2`[6]
  15. `nhieumohinhcaydua_1x1`[1] → `khunggobienda_3x2`[6] ⇒ `khunggobiendacay_3x2`[6]
  16. `nhieumohinhbuicay_2x1`[2] → `khunggobiencay_3x2`[6] ⇒ `khunggobiencocay_3x2`[6]
  17. `nhieumohinhbuicay_2x1`[2] → `khunggobienda_3x2`[6] ⇒ `khunggobiendacay_3x2`[6]
  18. `nhieumohinhdabien_1x1`[1] → `khunggobiencay_3x2`[6] ⇒ `khunggobiendacay_3x2`[6]
  19. `nhieumohinhdabien_1x1`[1] → `khunggobiencocay_3x2`[6] ⇒ `khungtranhresinhoanthien_3x2`[6]
  20. `nhieumohinhbuicay_2x1`[2] → `khunggobiendacay_3x2`[6] ⇒ `khungtranhresinhoanthien_3x2`[6]
  21. `nhieumohinhcaydua_1x1`[1] → `khunggobiencoda_3x2`[6] ⇒ `khungtranhresinhoanthien_3x2`[6]
- **Lời giải (9 lần ghép, 43 trạng thái khả dĩ):**
  1. #1: kéo `lokeodinh_1x2` lên `khunggotranhvaitrang_3x2`
  2. #2: kéo `batcatbien_1x1` lên `khunggodokeo_3x2`
  3. #3: kéo `lomauxanhduongnhatpharesin_1x1` lên `khunggodocat_3x2`
  4. #6: kéo `lomauanhduongdampharesin_1x1` lên `khunggoxanhnhat_3x2`
  5. #7: kéo `lomauanhtrangpharesin_1x1` lên `khunggoxanhnhatdam_3x2`
  6. #8: kéo `maysay_2x2` lên `khunggoxanhtrang_3x2`
  7. #9: kéo `nhieumohinhcaydua_1x1` lên `khunggobienresin_3x2`
  8. #16: kéo `nhieumohinhbuicay_2x1` lên `khunggobiencay_3x2`
  9. #19: kéo `nhieumohinhdabien_1x1` lên `khunggobiencocay_3x2`
  → còn 1 món lên bảng: `khungtranhresinhoanthien_3x2`[6] — 6/6 ô (khít)

## L29 · cozycorners-a — "Around World" (Cozy Corners)
- **Bảng:** 20 ô — Grid_1 2x2; Grid_2 3x2; Grid_3 5x2
- **Khay 7x5:** `hoptrungbayxutrong_2x2`[4], `dongxuluuniem01_1x1`[1], `dongxuluuniem02_1x1`[1], `bongkhinhkhicau_1x1`[1], `giokhinhkhicau_1x2`[2], `toataumohinh_2x1`[2], `duongraymohinh_2x1`[2], `huoucaocodochoi_2x2`[4], `khanquanghuoucao_1x1`[1], `buuthiep_2x1`[2], `temthu_1x1`[1], `mayanhcu_1x1`[1], `cuonphim_1x1`[1], `dequadiacau_1x2`[2], `quadiacau_1x1`[1], `buptebenho_1x1`[1], `buptebelon_1x1`[1], `snowglobe_1x1`[1], `meomayman_1x1`[1]  → tổng 30 ô
- **Công thức (11, 9 lần ghép; Level 56 Chương 10, reskin Neat Pack 2026-12-16):**
  1. `dongxuluuniem01_1x1` → `hoptrungbayxutrong_2x2` ⇒ `hoptrungbayxu01_2x2`
  2. `dongxuluuniem02_1x1` → `hoptrungbayxutrong_2x2` ⇒ `hoptrungbayxu02_2x2`
  3. `dongxuluuniem02_1x1` → `hoptrungbayxu01_2x2` ⇒ `hoptrungbayxudaydu_2x2`
  4. `dongxuluuniem01_1x1` → `hoptrungbayxu02_2x2` ⇒ `hoptrungbayxudaydu_2x2`
  5. `bongkhinhkhicau_1x1` → `giokhinhkhicau_1x2` ⇒ `khinhkhicaumohinh_1x2`
  6. `toataumohinh_2x1` → `duongraymohinh_2x1` ⇒ `tauhoamohinh_2x1`
  7. `khanquanghuoucao_1x1` → `huoucaocodochoi_2x2` ⇒ `huoucaodeokhan_2x2`
  8. `temthu_1x1` → `buuthiep_2x1` ⇒ `buuthiepdantem_2x1`
  9. `cuonphim_1x1` → `mayanhcu_1x1` ⇒ `mayanhcophim_1x1`
  10. `quadiacau_1x1` → `dequadiacau_1x2` ⇒ `quadiacau_1x2`
  11. `buptebenho_1x1` → `buptebelon_1x1` ⇒ `bupbenga_1x1`
- **Lời giải (9 lần ghép, 19 bước)**
  → 10 món lên bảng: `hoptrungbayxudaydu_2x2`, `khinhkhicaumohinh_1x2`, `tauhoamohinh_2x1`, `huoucaodeokhan_2x2`, `buuthiepdantem_2x1`, `mayanhcophim_1x1`, `quadiacau_1x2`, `bupbenga_1x1`, `snowglobe_1x1`, `meomayman_1x1` — 20/20 ô (khít)

## L30 · cozycorners-d — "Kitchen Cozy" (Cozy Corners)
- **Bảng:** 17 ô — Grid_1 4x2; Grid_2 4x2; Grid_3 1x1 tag A (móc treo thớt)
- **Khay 7x5:** `caphugiavi_2x1`[2], `kegiavitrong_2x2`[4], `hugiavi_1x1`[1], `huthuytinhrong_1x2`[2], `rodautay_2x2`[4], `amtrarong_2x2`[4], `tuitra_1x1`[1], `giomayrong_2x1`[2], `banhmi_1x1`[1], `caicoctrangtri01_1x1`[1], `latchanh_1x1`[1], `caicoctrangtri04_1x1`[1], `goicacao_1x1`[1], `caicoctrangtri02_1x1`[1], `caicoctrangtri03_1x1`[1], `1caithottreo_1x2`[1] (tag A)  → tổng 29 ô
- **Công thức (9, 7 lần ghép; Level 57 Chương 10, reskin Neat Pack 2026-12-16):**
  1. `caphugiavi_2x1` → `kegiavitrong_2x2` ⇒ `kegiavicaphu_2x2`
  2. `hugiavi_1x1` → `caphugiavi_2x1` ⇒ `bobahugiavi_2x1`
  3. `bobahugiavi_2x1` → `kegiavitrong_2x2` ⇒ `kegiavidaydu_2x2`
  4. `hugiavi_1x1` → `kegiavicaphu_2x2` ⇒ `kegiavidaydu_2x2`
  5. `rodautay_2x2` → `huthuytinhrong_1x2` ⇒ `humutdau_1x2`
  6. `tuitra_1x1` → `amtrarong_2x2` ⇒ `amtradapha_2x2`
  7. `banhmi_1x1` → `giomayrong_2x1` ⇒ `giobanhmi_2x1`
  8. `latchanh_1x1` → `caicoctrangtri01_1x1` ⇒ `coctrachanh_1x1`
  9. `goicacao_1x1` → `caicoctrangtri04_1x1` ⇒ `coccacao_1x1`
- **Lời giải (7 lần ghép, 16 bước)**
  → 9 món lên bảng: `kegiavidaydu_2x2`, `humutdau_1x2`, `amtradapha_2x2`, `giobanhmi_2x1`, `coctrachanh_1x1`, `coccacao_1x1`, `caicoctrangtri02_1x1`, `caicoctrangtri03_1x1`, `1caithottreo_1x2` — 17/17 ô (khít)

## L31 · cozycorners-c — "Little Greek" (Cozy Corners)
- **Bảng:** 20 ô — Grid_1 2x2; Grid_2 5x2; Grid_3 3x2 (kệ treo tường 3 tầng)
- **Khay 7x6:** `keo03_1x2`[2], `luoibocuhoa_1x1`[1], `chaucaycodat_1x1`[1], `binhtuoinuoccamtay_2x2`[4] (dùng 2 lần), `chaucayheo_2x2`[4], `lotinhdau_1x1`[1], `denxong_1x1`[1], `saobien_1x1`[1], `chuonggiovoso_1x2`[2], `binhgomtrong_1x2`[2], `canholiu_1x1`[1], `diatrong_2x1`[2], `quaoliu_1x1`[1], `chaucaysenda_1x1`[1], `chongsachdoc_1x2`[2], `tuongcu_1x1`[1], `voso_1x1`[1]  → tổng 28 ô
- **Công thức (8, Level 55 Chương 10, reskin Neat Pack 2026-12-16):**
  1. `keo03_1x2` → `luoibocuhoa_1x1` ⇒ `cuhoa_1x1` + `luoirong_1x1` (rác)
  2. `cuhoa_1x1` → `chaucaycodat_1x1` ⇒ `chaucocuhoa_1x1`
  3. `binhtuoinuoccamtay_2x2` → `chaucocuhoa_1x1` ⇒ `chauthuytien_2x2` (bình giữ lại, còn 1 lần)
  4. `binhtuoinuoccamtay_2x2` → `chaucayheo_2x2` ⇒ `chaucaytuoi_2x2`
  5. `lotinhdau_1x1` → `denxong_1x1` ⇒ `denxongtoahuong_1x1`
  6. `saobien_1x1` → `chuonggiovoso_1x2` ⇒ `chuonggiohoanchinh_1x2`
  7. `canholiu_1x1` → `binhgomtrong_1x2` ⇒ `binhgomcamoliu_1x2`
  8. `quaoliu_1x1` → `diatrong_2x1` ⇒ `diaoliu_2x1`
- **Lời giải (8 lần ghép, 1 rác, 19 bước)**
  → 10 món lên bảng: `chauthuytien_2x2`, `chaucaytuoi_2x2`, `denxongtoahuong_1x1`, `chuonggiohoanchinh_1x2`, `binhgomcamoliu_1x2`, `diaoliu_2x1`, `chaucaysenda_1x1`, `chongsachdoc_1x2`, `tuongcu_1x1`, `voso_1x1` — 20/20 ô (khít)

## L32 · cozycorners-b — "Night Shelf" (Cozy Corners)
- **Bảng:** 22 ô — Grid_1 2x2; Grid_2 2x1; Grid_3 2x2; Grid_5 2x2; Grid_6 1x2; Grid_8 2x2; Grid_9 1x2 (kệ vuông nhiều ngăn; thỏ sứ + 2 chồng sách là decor)
- **Khay 7x6:** `munam_2x2`[4], `chandennam_2x1`[2], `vucongnho_1x1`[1], `hopnhacmo_2x1`[2], `keo02_1x2`[2], `tuibocchanlen_2x2`[4], `giomaytrong_1x1`[1], `nentealight_1x1`[1], `denlonggiay_1x2`[2], `gaubongnho_1x1`[1], `hopquatrong_1x2`[2], `khungtranhtrong_2x2`[4], `tranhcuon_1x2`[2], `canhdaylaru_2x2`[4], `chautrong_1x1`[1]  → tổng 33 ô
- **Công thức (8, Level 58 Chương 10, reskin Neat Pack 2026-12-16):**
  1. `munam_2x2` ⇄ `chandennam_2x1` ⇒ `dennamsang_2x2`
  2. `vucongnho_1x1` → `hopnhacmo_2x1` ⇒ `hopnhacdangquay_2x1`
  3. `keo02_1x2` → `tuibocchanlen_2x2` ⇒ `chanlencuon_2x2` + `tuibocrong_1x1` (rác)
  4. `chanlencuon_2x2` ⇄ `giomaytrong_1x1` ⇒ `giochanlen_2x2`
  5. `nentealight_1x1` ⇄ `denlonggiay_1x2` ⇒ `denlongsang_1x2`
  6. `gaubongnho_1x1` → `hopquatrong_1x2` ⇒ `hopthudecorsu_1x2`
  7. `tranhcuon_1x2` → `khungtranhtrong_2x2` ⇒ `buctranhhoala_2x2`
  8. `canhdaylaru_2x2` → `chautrong_1x1` ⇒ `chaudaylaru_2x2`
- **Lời giải (8 lần ghép, 1 rác, 16 bước)**
  → 7 món lên bảng: `dennamsang_2x2`, `hopnhacdangquay_2x1`, `giochanlen_2x2`, `denlongsang_1x2`, `hopthudecorsu_1x2`, `buctranhhoala_2x2`, `chaudaylaru_2x2` — 22/22 ô (khít)

## L33 · farmproduct-a — "Garden Harvest Box" (Farm Product)
- **Bảng:** 20 ô — Grid_1 5x4 (thùng gỗ nông sản)
- **Khay 7x5:** `xengdao_1x2` (dùng 2 lần), `chaukhoaitay_3x2`, `luongcarot_2x2`, `nhieucachuabi_1x1`, `hopnhuamo_1x1`, `duachuotcatlatdoc_2x1`, `lothuytinhnuocngam_1x2`, `bongcaixanhlon_2x2`, `bingo_2x2`, `hanhtoi_1x1`, `bapngo_2x1`
- **Công thức (4, Level 67 Chương 12, reskin Neat Pack 2026-12-17):**
  1. `xengdao_1x2` → `chaukhoaitay_3x2` ⇒ `xengdao_1x2` + `giokhoaitay_2x2`
  2. `xengdao_1x2` → `luongcarot_2x2` ⇒ `xengdao_1x2` + `bocarotconla_2x1`
  3. `nhieucachuabi_1x1` → `hopnhuamo_1x1` ⇒ `hopcachuabi_1x1`
  4. `duachuotcatlatdoc_2x1` → `lothuytinhnuocngam_1x2` ⇒ `huduachuotmuoi_1x2`
- **Lời giải (4 lần ghép, 12 bước)**
  → 8 món lên bảng: `giokhoaitay_2x2`, `bocarotconla_2x1`, `hopcachuabi_1x1`, `huduachuotmuoi_1x2`, `bongcaixanhlon_2x2`, `bingo_2x2`, `hanhtoi_1x1`, `bapngo_2x1` — 20/20 ô (khít)

## L34 · farmproduct-b — "Fresh Dairy Crate" (Farm Product)
- **Bảng:** 20 ô — Grid_1 5x4 (thùng gỗ đồ sữa)
- **Khay 7x6:** `xosuatuoi_2x2` (khoá, dùng 2 lần), 2× `chairong_1x1`, `khaydungsuathieumot_2x2`, `batdungthoc_1x1`, `oromgamai_2x2`, `khayxopdungtrungtrong_2x2`, `cucdongdauphomai_1x2`, `tangphomaiparmesanlontron_2x2`, `husuachuatulam_2x2`, `goibodongvat_1x2`, `cucphomaixanh_1x1`
- **Công thức (6 ghép, Level 69 Chương 12, reskin Neat Pack 2026-12-17):**
  1. `chairong_1x1` → `xosuatuoi_2x2` ⇒ `xosuatuoi_2x2` + `chaisuabo_1x1` (×2)
  2. `chaisuabo_1x1` → `khaydungsuathieumot_2x2` ⇒ `khaydungsua_2x2`
  3. `batdungthoc_1x1` → `oromgamai_2x2` ⇒ `oromtrungga_2x2`
  4. `khayxopdungtrungtrong_2x2` ⇄ `oromtrungga_2x2` ⇒ `khaydungtrung_2x2`
  5. `cucdongdauphomai_1x2` → `tangphomaiparmesanlontron_2x2` ⇒ `tangphomaiparmesanlondongdau_2x2`
- **Lời giải (6 lần ghép, 13 bước)**
  → 7 món lên bảng: `khaydungsua_2x2`, `khaydungtrung_2x2`, `tangphomaiparmesanlondongdau_2x2`, `husuachuatulam_2x2`, `goibodongvat_1x2`, `chaisuabo_1x1`, `cucphomaixanh_1x1` — 20/20 ô (khít, không bỏ qua được ghép)

## L35 · farmproduct-c — "Sweet Fruit Basket" (Farm Product)
- **Bảng:** 16 ô — Grid_1 4x4 (hộp gỗ)
- **Khay 7x6:** `noikembep01_2x2` (khoá), `tuiduongtrang_2x1`, `nhieudautaycat_1x1`, 2× `huthuytinhlon_1x1`, 2× `temdanmutdau_1x1`, `khaygo_2x2`, `caycam_2x3`, `naichuoi01_2x2` (chữ L), `quadua_1x2`, `hopboccherry_2x1`, `duahau_2x1`, `taodo_1x1`
- **Công thức (7 ghép, Level 70 Chương 12, reskin Neat Pack 2026-12-17):**
  1. `tuiduongtrang_2x1` → `noikembep01_2x2` ⇒ `noiduongkembep_2x2`
  2. `nhieudautaycat_1x1` → `noiduongkembep_2x2` ⇒ `noimutdautay_2x2` (dùng 2 lần)
  3. `huthuytinhlon_1x1` → `noimutdautay_2x2` ⇒ `noimutdautay_2x2` + `lomutdautay_1x1` (×2)
  4. `temdanmutdau_1x1` → `lomutdautay_1x1` ⇒ `lomudautaydannhan_1x1` (×2)
  5. `khaygo_2x2` ⇄ `caycam_2x3` ⇒ `khaycam_2x2`
- **Lời giải (7 lần ghép, 15 bước)**
  → 8 món lên bảng: 2× `lomudautaydannhan_1x1`, `khaycam_2x2`, `naichuoi01_2x2`, `quadua_1x2`, `hopboccherry_2x1`, `duahau_2x1`, `taodo_1x1` — 16/16 ô (khít)

## L36 · farmproduct-d — "Honey & Pantry" (Farm Product)
- **Bảng:** 20 ô — Grid_1 4x5 (hộp gỗ tủ đồ khô)
- **Khay 7x6:** `toongtudong_3x4` (khoá, dùng 2 lần), `lothuytinhtronkhong_1x1`, `hunhokhong_1x1`, `vaibocnap_2x1`, `buadap_1x2`, `nhieuhatocchonguyenvo_2x1`, `tuigiaykhonggap_2x2`, `hopdungmiengtoongnguyenchat_2x2`, 2× `lothuytinhdunghatdieu_1x1`, `lothuytinhdunghatmacca_1x1`, `baoyenmach_1x2`, `nensapong_1x1`
- **Công thức (5 + rác, Level 68 Chương 12, reskin Neat Pack 2026-12-17):**
  1. `lothuytinhtronkhong_1x1` → `toongtudong_3x4` ⇒ `toongtudong_3x4` + `lothuytinhdungmatong_2x2`; `hunhokhong_1x1` → `toongtudong_3x4` ⇒ `toongtudong_3x4` + `humatongnho_1x2`
  2. `vaibocnap_2x1` → `lothuytinhdungmatong_2x2` ⇒ `lomatongdongboc_2x2`
  3. `buadap_1x2` → `nhieuhatocchonguyenvo_2x1` ⇒ `hatochodap_2x1` + `vunvohatoccho_1x1` (rác)
  4. `hatochodap_2x1` ⇄ `tuigiaykhonggap_2x2` ⇒ `tuidunghatoccho_2x2`
- **Lời giải (5 lần ghép + 1 rác, 15 bước)**
  → 9 món lên bảng: `lomatongdongboc_2x2`, `humatongnho_1x2`, `tuidunghatoccho_2x2`, `hopdungmiengtoongnguyenchat_2x2`, 2× `lothuytinhdunghatdieu_1x1`, `lothuytinhdunghatmacca_1x1`, `baoyenmach_1x2`, `nensapong_1x1` — 20/20 ô (khít)

## L37 · roomcabinet-a — "Spice Cabinet" (Kitchen Cabinet)
- **Bảng:** 26 ô — Grid_1 4x2; Grid_2 4x2; Grid_3 2x3; Grid_4 2x2
- **Khay 8x6:** `lokinhcao_1x3`[3], `lokinhthap_2x2`[4], `lokinhnho_1x2`[2], `nhieuhatocchonguyenvo_2x1`[2], `chaydapvo_2x1`[2], `lokinhbanhcracker_2x2`[4], `lokinhngucoc01_1x3`[3], `hopyenmachmo01_2x3`[6], `lokinhnhohanhnhan_1x2`[2], `goibanhchocochipcookiesmo_2x2`[4], `lonngodonghop_1x2`[2], `londauxanhdonghop_1x2`[2], `hopmigoimo_2x3`[6], `vatmygoi_2x2`[4]  → tổng 46 ô
- **Công thức (5/5 dùng được):**
  1. `chaydapvo_2x1`[2] → `nhieuhatocchonguyenvo_2x1`[2] ⇒ `nhieuhatochodapvo_2x1`[2]  _[nghienHat Visual]_
  2. `nhieuhatochodapvo_2x1`[2] → `lokinhnho_1x2`[2] ⇒ `lokinhhatoccho_1x2`[2]
  3. `hopyenmachmo01_2x3`[6] → `lokinhcao_1x3`[3] ⇒ `lokinhcaoyenmach_1x3`[3]
  4. `goibanhchocochipcookiesmo_2x2`[4] → `lokinhthap_2x2`[4] ⇒ `lokinhthapcookies_2x2`[4]
  5. `vatmygoi_2x2`[4] ⇄ `hopmigoimo_2x3`[6] ⇒ `hopmigoidong_2x2`[4]
- **Lời giải (5 lần ghép, 24 trạng thái khả dĩ):**
  1. #1: kéo `chaydapvo_2x1` lên `nhieuhatocchonguyenvo_2x1`
  2. #2: kéo `nhieuhatochodapvo_2x1` lên `lokinhnho_1x2`
  3. #3: kéo `hopyenmachmo01_2x3` lên `lokinhcao_1x3`
  4. #4: kéo `goibanhchocochipcookiesmo_2x2` lên `lokinhthap_2x2`
  5. #5: kéo `vatmygoi_2x2` lên `hopmigoimo_2x3`
  → còn 9 món lên bảng: `hopmigoidong_2x2`[4], `lokinhbanhcracker_2x2`[4], `lokinhcaoyenmach_1x3`[3], `lokinhhatoccho_1x2`[2], `lokinhngucoc01_1x3`[3], `lokinhnhohanhnhan_1x2`[2], `lokinhthapcookies_2x2`[4], `londauxanhdonghop_1x2`[2], `lonngodonghop_1x2`[2] — 26/26 ô (khít)

## L38 · roomcabinet-b — "Kitchen Cupboard" (Kitchen Cabinet)
- **Bảng:** 33 ô — Grid_1 2x1; Grid_2 3x1; Grid_3 2x2; Grid_4 2x2; Grid_5 2x3; Grid_6 1x3; Grid_7 1x3; Grid_8 2x2; Grid_9 2x2
- **Khay 8x5:** `muongdongto_2x1`[2], `bomuongdongthieu_2x2`[4], `daonho_2x1`[2], `baodaonho_2x1`[2], `daototrongbao_3x1`[3], `boduadenthieu_2x1`[2], `duaden_2x1`[2], `boduagothieu_2x1`[2], `duago_2x1`[2], `muonggo_1x3`[3], `muongxao_1x3`[3], `thotgo_2x2`[4], `nhieuthia_2x2`[4], `nhieudia_2x2`[4]  → tổng 39 ô
- **Công thức (4/4 dùng được):**
  1. `muongdongto_2x1`[2] → `bomuongdongthieu_2x2`[4] ⇒ `bomuongdongdu_2x2`[4]
  2. `baodaonho_2x1`[2] ⇄ `daonho_2x1`[2] ⇒ `daonhotrongbao_2x1`[2]  _[nhetDaoVaoBao Visual]_
  3. `duaden_2x1`[2] → `boduadenthieu_2x1`[2] ⇒ `boduadendu_2x1`[2]
  4. `duago_2x1`[2] → `boduagothieu_2x1`[2] ⇒ `boduagodu_2x1`[2]
- **Lời giải (3 lần ghép, 16 trạng thái khả dĩ):**
  1. #1: kéo `muongdongto_2x1` lên `bomuongdongthieu_2x2`
  2. #2: kéo `baodaonho_2x1` lên `daonho_2x1`
  3. #3: kéo `duaden_2x1` lên `boduadenthieu_2x1`
  → còn 11 món lên bảng: `boduadendu_2x1`[2], `boduagothieu_2x1`[2], `bomuongdongdu_2x2`[4], `daonhotrongbao_2x1`[2], `daototrongbao_3x1`[3], `duago_2x1`[2], `muonggo_1x3`[3], `muongxao_1x3`[3], `nhieudia_2x2`[4], `nhieuthia_2x2`[4], `thotgo_2x2`[4] — 33/33 ô (khít)

## L39 · roomcabinet-c — "Spice Cabinet" (Kitchen Cabinet)
- **Bảng:** 30 ô — Grid_1 6x3; Grid_2 6x2
- **Khay 7x5:** `batotkho_3x2`[6], `bathuongthao_1x1`[1], `lothuytinhnho_1x2`[2], `lothuytinhnho_1x2`[2], `logiavibotnghe_1x2`[2], `logiavithyme_1x2`[2], `logiavicarry_1x2`[2], `loractieubanggo_1x2`[2], `chaituongosrirachatmo_1x2`[2], `napchaisriracha_1x1`[1], `chaiketchup_1x2`[2], `chaimutat_1x2`[2], `mayxaybot_2x3`[6]  → tổng 32 ô
- **Công thức (4/4 dùng được):**
  1. `batotkho_3x2`[6] → `mayxaybot_2x3`[6] ⇒ `batbotot_2x1`[2] + `mayxaybot_2x3`[6] giữ lại  _[mayxaybot Visual]_
  2. `batbotot_2x1`[2] → `lothuytinhnho_1x2`[2] ⇒ `logiavibotot_1x2`[2]
  3. `bathuongthao_1x1`[1] → `lothuytinhnho_1x2`[2] ⇒ `logiavihuongthao_1x2`[2]
  4. `napchaisriracha_1x1`[1] → `chaituongosrirachatmo_1x2`[2] ⇒ `chaituongosriracha_1x3`[3]  _[chaidongnap Visual]_
- **Lời giải (1 lần ghép, 12 trạng thái khả dĩ):**
  1. #1: kéo `batotkho_3x2` lên `mayxaybot_2x3`
  → còn 13 món lên bảng: `batbotot_2x1`[2], `bathuongthao_1x1`[1], `chaiketchup_1x2`[2], `chaimutat_1x2`[2], `chaituongosrirachatmo_1x2`[2], `logiavibotnghe_1x2`[2], `logiavicarry_1x2`[2], `logiavithyme_1x2`[2], `loractieubanggo_1x2`[2], `lothuytinhnho_1x2`[2], `lothuytinhnho_1x2`[2], `mayxaybot_2x3`[6], `napchaisriracha_1x1`[1] — 28/30 ô (dư 2)

## L40 · roomcabinet-d — "Ceramic Tea Set" (Kitchen Cabinet)
- **Bảng:** 24 ô — Grid_1 2x2; Grid_2 2x2; Grid_3 2x2; Grid_4 2x2; Grid_5 2x3; Grid_6 2x1
- **Khay 7x5:** `nhieugoitratuiloc_2x1`[2], `nhieugoicaphe_2x1`[2], `hopgonhohaingan_2x2`[4], `goimatcha_1x2`[2], `goicacao_1x2`[2], `bolydiacaphe02_2x2`[4], `lycaphe_2x2`[4], `dia_2x2`[4], `batduongvien_1x1`[1], `lothuytinhnho_1x2`[2], `hoptrakieuanh_2x1`[2], `loduongnau_1x2`[2]  → tổng 31 ô
- **Công thức (6/6 dùng được):**
  1. `batduongvien_1x1`[1] → `lothuytinhnho_1x2`[2] ⇒ `loduongvien_1x2`[2]
  2. `lycaphe_2x2`[4] → `dia_2x2`[4] ⇒ `bolydiacaphe_2x2`[4]  _[datvaohop Visual]_
  3. `nhieugoicaphe_2x1`[2] → `hopgonhohaingan_2x2`[4] ⇒ `hopgodungcaphe_2x2`[4]
  4. `nhieugoitratuiloc_2x1`[2] → `hopgonhohaingan_2x2`[4] ⇒ `hopgodungtra_2x2`[4]
  5. `nhieugoicaphe_2x1`[2] → `hopgodungtra_2x2`[4] ⇒ `hopgodungday_2x2`[4]
  6. `nhieugoitratuiloc_2x1`[2] → `hopgodungcaphe_2x2`[4] ⇒ `hopgodungday_2x2`[4]
- **Lời giải (3 lần ghép, 20 trạng thái khả dĩ):**
  1. #1: kéo `batduongvien_1x1` lên `lothuytinhnho_1x2`
  2. #2: kéo `lycaphe_2x2` lên `dia_2x2`
  3. #3: kéo `nhieugoicaphe_2x1` lên `hopgonhohaingan_2x2`
  → còn 9 món lên bảng: `bolydiacaphe02_2x2`[4], `bolydiacaphe_2x2`[4], `goicacao_1x2`[2], `goimatcha_1x2`[2], `hopgodungcaphe_2x2`[4], `hoptrakieuanh_2x1`[2], `loduongnau_1x2`[2], `loduongvien_1x2`[2], `nhieugoitratuiloc_2x1`[2] — 24/24 ô (khít)

## L41 · roomcabinet-e — "Bathroom Shelves" (Family room)
- **Bảng:** 19 ô — Grid_1 5x2 (9 ô); Grid_2 5x2
- **Khay 7x5:** `khantam01_2x2`[4], `khantam02_2x2`[4], `chaidaugoi_1x2`[2], `chaidauxa_1x2`[2], `cuongiay_1x1`[1], `hopbongtaimo_1x2`[2], `nhieubongtai_1x2`[2], `hoptamnhakhoa_1x2`[2], `chairuataytrong_1x2`[2], `napchainuocruatay_1x2`[2], `binhnuocruatayto_2x2`[4], `cocnhua_1x1`[1], `banchai_1x2`[2]  → tổng 30 ô
- **Công thức (6/6 dùng được):**
  1. `khantam01_2x2`[4] → `khantam02_2x2`[4] ⇒ `chongkhantam_2x2`[4]  _[chongKhanTam Visual]_
  2. `khantam02_2x2`[4] → `khantam01_2x2`[4] ⇒ `chongkhantam_2x2`[4]  _[chongKhanTam Visual]_
  3. `nhieubongtai_1x2`[2] → `hopbongtaimo_1x2`[2] ⇒ `hopbongtaidong_1x2`[2]
  4. `binhnuocruatayto_2x2`[4] → `chairuataytrong_1x2`[2] ⇒ `chairuatayday_1x2`[2]  _[doNuocVaoBinh Visual]_
  5. `napchainuocruatay_1x2`[2] → `chairuatayday_1x2`[2] ⇒ `chairuataydong_1x2`[2]
  6. `banchai_1x2`[2] → `cocnhua_1x1`[1] ⇒ `cocdungbanchai_1x2`[2]
- **Lời giải (4 lần ghép, 24 trạng thái khả dĩ):**
  1. #1: kéo `khantam01_2x2` lên `khantam02_2x2`
  2. #3: kéo `nhieubongtai_1x2` lên `hopbongtaimo_1x2`
  3. #4: kéo `binhnuocruatayto_2x2` lên `chairuataytrong_1x2`
  4. #6: kéo `banchai_1x2` lên `cocnhua_1x1`
  → còn 9 món lên bảng: `chaidaugoi_1x2`[2], `chaidauxa_1x2`[2], `chairuatayday_1x2`[2], `chongkhantam_2x2`[4], `cocdungbanchai_1x2`[2], `cuongiay_1x1`[1], `hopbongtaidong_1x2`[2], `hoptamnhakhoa_1x2`[2], `napchainuocruatay_1x2`[2] — 19/19 ô (khít)

## L42 · roomcabinet-f — "Medical Cabinet" (Family room)
- **Bảng:** 24 ô — Grid_1 6x2; Grid_2 4x1; Grid_3 4x1; Grid_4 2x2
- **Khay 6x5:** `nhieubonggon_2x1`[2], `hopbonggonmo_1x2`[2], `hopbanggau_1x2`[2], `lothuocmo_1x2`[2], `naplothuoc_1x1`[1], `nhieuthuocgiamdau_2x1`[2], `chaicon_1x2`[2], `hopthuocgoi_2x2`[4], `goidanchanthuong_2x1`[2], `nhietke_2x1`[2], `hopdungnhietkemo_2x1`[2], `hopdungkhanuot_2x1`[2]  → tổng 25 ô
- **Công thức (4/4 dùng được):**
  1. `nhieubonggon_2x1`[2] → `hopbonggonmo_1x2`[2] ⇒ `hopbonggondong_1x2`[2]
  2. `nhieuthuocgiamdau_2x1`[2] → `lothuocmo_1x2`[2] ⇒ `lothuocday_1x2`[2]
  3. `naplothuoc_1x1`[1] → `lothuocday_1x2`[2] ⇒ `lothuocdong_1x2`[2]
  4. `nhietke_2x1`[2] → `hopdungnhietkemo_2x1`[2] ⇒ `hopdungnhietkedong_2x1`[2]  _[datvaohopvadoi Visual]_
- **Lời giải (1 lần ghép, 12 trạng thái khả dĩ):**
  1. #1: kéo `nhieubonggon_2x1` lên `hopbonggonmo_1x2`
  → còn 11 món lên bảng: `chaicon_1x2`[2], `goidanchanthuong_2x1`[2], `hopbanggau_1x2`[2], `hopbonggondong_1x2`[2], `hopdungkhanuot_2x1`[2], `hopdungnhietkemo_2x1`[2], `hopthuocgoi_2x2`[4], `lothuocmo_1x2`[2], `naplothuoc_1x1`[1], `nhietke_2x1`[2], `nhieuthuocgiamdau_2x1`[2] — 23/24 ô (dư 1)

## L43 · roomcabinet-g — "Desk drawers" (Family room)
- **Bảng:** 25 ô — Grid_1 5x5
- **Khay 7x5:** `hopbutmautrong_2x2`[4], `nhieubutmau_1x2`[2], `gotbutchi_1x1`[1], `cuctay_1x1`[1], `giaynote_1x1`[1], `butdanhdaumo_1x2`[2], `napbutdanhdau_1x1`[1], `khaydungbutdanhdauthieu_2x3`[6], `maytinhcamtay_2x3`[6], `nhieughimbangnhieumau_1x1`[1], `lodungghimbangthieu_2x2`[4], `ghimbam_2x1`[2], `butxoa_1x2`[2]  → tổng 33 ô
- **Công thức (4/4 dùng được):**
  1. `nhieubutmau_1x2`[2] → `hopbutmautrong_2x2`[4] ⇒ `hopbutmauday_2x2`[4]
  2. `napbutdanhdau_1x1`[1] ⇄ `butdanhdaumo_1x2`[2] ⇒ `butdanhdaudong_1x2`[2]  _[Nhet A vao B Visual]_
  3. `butdanhdaudong_1x2`[2] → `khaydungbutdanhdauthieu_2x3`[6] ⇒ `khaydungbutdanhdaudong_2x2`[4]  _[Nhet A vao B Visual]_
  4. `nhieughimbangnhieumau_1x1`[1] → `lodungghimbangthieu_2x2`[4] ⇒ `lodungghimbang_2x2`[4]
- **Lời giải (4 lần ghép, 12 trạng thái khả dĩ):**
  1. #1: kéo `nhieubutmau_1x2` lên `hopbutmautrong_2x2`
  2. #2: kéo `napbutdanhdau_1x1` lên `butdanhdaumo_1x2`
  3. #3: kéo `butdanhdaudong_1x2` lên `khaydungbutdanhdauthieu_2x3`
  4. #4: kéo `nhieughimbangnhieumau_1x1` lên `lodungghimbangthieu_2x2`
  → còn 9 món lên bảng: `butxoa_1x2`[2], `cuctay_1x1`[1], `ghimbam_2x1`[2], `giaynote_1x1`[1], `gotbutchi_1x1`[1], `hopbutmauday_2x2`[4], `khaydungbutdanhdaudong_2x2`[4], `lodungghimbang_2x2`[4], `maytinhcamtay_2x3`[6] — 25/25 ô (khít)

## L44 · roomcabinet-h — "Toy storage cabinet" (Family room)
- **Bảng:** 24 ô — Grid_1 6x4
- **Khay 6x5:** `tamjigsawthieu_2x2`[4], `miengjigsaw_1x1`[1], `hopdochoivuongtrontamgiac_2x2`[4], `khoitron_1x1`[1], `khoitamgiac_1x1`[1], `bupbethieu_1x2`[2], `vaybupbe_1x1`[1], `gaubong_2x2`[4], `dochoithapvongthieu_1x3`[3], `vongthap_1x1`[1], `hopdunglego_3x2`[6]  → tổng 28 ô
- **Công thức (5/5 dùng được):**
  1. `miengjigsaw_1x1`[1] → `tamjigsawthieu_2x2`[4] ⇒ `tamjigsawdu_2x2`[4]  _[Nhet A vao B Visual]_
  2. `khoitron_1x1`[1] → `hopdochoivuongtrontamgiac_2x2`[4] ⇒ `hopdochoivuongtrontamgiac_2x2`[4] giữ lại  _[Nhet A vao B Visual]_
  3. `khoitamgiac_1x1`[1] → `hopdochoivuongtrontamgiac_2x2`[4] ⇒ `hopdochoivuongtrontamgiac_2x2`[4] giữ lại  _[Nhet A vao B Visual]_
  4. `vaybupbe_1x1`[1] → `bupbethieu_1x2`[2] ⇒ `bupbemacvay_1x2`[2]
  5. `vongthap_1x1`[1] → `dochoithapvongthieu_1x3`[3] ⇒ `dochoithapvong_1x3`[3]
- **Lời giải (4 lần ghép, 32 trạng thái khả dĩ):**
  1. #1: kéo `miengjigsaw_1x1` lên `tamjigsawthieu_2x2`
  2. #2: kéo `khoitron_1x1` lên `hopdochoivuongtrontamgiac_2x2`
  3. #3: kéo `khoitamgiac_1x1` lên `hopdochoivuongtrontamgiac_2x2`
  4. #4: kéo `vaybupbe_1x1` lên `bupbethieu_1x2`
  → còn 7 món lên bảng: `bupbemacvay_1x2`[2], `dochoithapvongthieu_1x3`[3], `gaubong_2x2`[4], `hopdochoivuongtrontamgiac_2x2`[4], `hopdunglego_3x2`[6], `tamjigsawdu_2x2`[4], `vongthap_1x1`[1] — 24/24 ô (khít)

## L45 · jobskit-a — "Sewing box" (Jobs Kit)
- **Bảng:** 20 ô — Grid_1 1x3; Grid_2 3x3; Grid_3 2x1; Grid_4 2x1; Grid_5 1x2; Grid_6 1x2
- **Khay 6x5:** `nhieucucao_1x1`[1], `hopdungcucaoit_2x1`[2], `cuonchido_1x1`[1], `hopdungchixanhvang_3x1`[3], `tamvaimau01_2x2`[4], `tamvaimau02_2x2`[4], `keo_1x2`[2], `daydo_1x1`[1], `thuocgo_1x3`[3], `lodungghimcaiao_1x1`[1], `kinhcan_2x1`[2], `hopdungkinhmo_2x2`[4], `nhieukimkhau_1x1`[1], `connhimbongcamkim_1x1`[1]  → tổng 30 ô
- **Công thức (6/6 dùng được):**
  1. `cuonchido_1x1`[1] → `hopdungchixanhvang_3x1`[3] ⇒ `hopdungchixanhvangdo_3x1`[3]  _[datvaohopvadoi Visual]_
  2. `tamvaimau01_2x2`[4] → `tamvaimau02_2x2`[4] ⇒ `chongtamvai_2x2`[4]
  3. `tamvaimau02_2x2`[4] → `tamvaimau01_2x2`[4] ⇒ `chongtamvai_2x2`[4]
  4. `kinhcan_2x1`[2] → `hopdungkinhmo_2x2`[4] ⇒ `hopdungkinhdong_2x1`[2]
  5. `nhieukimkhau_1x1`[1] → `connhimbongcamkim_1x1`[1] ⇒ `connhimbongcamthemkim_1x1`[1]
  6. `nhieucucao_1x1`[1] → `hopdungcucaoit_2x1`[2] ⇒ `hopdungcucao_2x1`[2]
- **Lời giải (4 lần ghép, 32 trạng thái khả dĩ):**
  1. #1: kéo `cuonchido_1x1` lên `hopdungchixanhvang_3x1`
  2. #2: kéo `tamvaimau01_2x2` lên `tamvaimau02_2x2`
  3. #4: kéo `kinhcan_2x1` lên `hopdungkinhmo_2x2`
  4. #5: kéo `nhieukimkhau_1x1` lên `connhimbongcamkim_1x1`
  → còn 10 món lên bảng: `chongtamvai_2x2`[4], `connhimbongcamthemkim_1x1`[1], `daydo_1x1`[1], `hopdungchixanhvangdo_3x1`[3], `hopdungcucaoit_2x1`[2], `hopdungkinhdong_2x1`[2], `keo_1x2`[2], `lodungghimcaiao_1x1`[1], `nhieucucao_1x1`[1], `thuocgo_1x3`[3] — 20/20 ô (khít)

## L46 · jobskit-b — "Barista Set" (Jobs Kit)
- **Bảng:** 24 ô — Grid_1 3x4; Grid_2 3x4
- **Khay 6x5:** `binhcafethuytinhmo_2x2`[4], `napbinhcafethuytinhmo_1x1`[1], `thanmayxaycaphecamtay_1x2`[2], `demayxaycaphecamtay_1x1`[1], `miengxuccaphe_1x1`[1], `canxuccaphe_1x2`[2], `hatcaphe_2x1`[2], `amdunnuoc_2x2`[4], `pheuloccaphe_2x2`[4], `can_1x2`[2], `batinoxdongcaphe_1x1`[1], `cocthuytinh_1x1`[1]  → tổng 25 ô
- **Công thức (4/4 dùng được):**
  1. `napbinhcafethuytinhmo_1x1`[1] → `binhcafethuytinhmo_2x2`[4] ⇒ `binhcafethuytinh_2x2`[4]
  2. `thanmayxaycaphecamtay_1x2`[2] → `demayxaycaphecamtay_1x1`[1] ⇒ `mayxaycaphecamtay_1x3`[3]
  3. `miengxuccaphe_1x1`[1] ⇄ `canxuccaphe_1x2`[2] ⇒ `xuccaphe_1x3`[3]
  4. `hatcaphe_2x1`[2] → `xuccaphe_1x3`[3] ⇒ `xuccapheday_2x2`[4]
- **Lời giải (1 lần ghép, 12 trạng thái khả dĩ):**
  1. #1: kéo `napbinhcafethuytinhmo_1x1` lên `binhcafethuytinhmo_2x2`
  → còn 11 món lên bảng: `amdunnuoc_2x2`[4], `batinoxdongcaphe_1x1`[1], `binhcafethuytinh_2x2`[4], `can_1x2`[2], `cocthuytinh_1x1`[1], `demayxaycaphecamtay_1x1`[1], `hatcaphe_2x1`[2], `miengxuccaphe_1x1`[1], `pheuloccaphe_2x2`[4], `thanmayxaycaphecamtay_1x2`[2], `canxuccaphe_1x2`[2] — 24/24 ô (khít)

## L47 · jobskit-c — "First Aid Box" (Jobs Kit)
- **Bảng:** 30 ô — Grid_1 6x5
- **Khay 7x6:** `tuichuomlanh_2x2`[4], `maydohuyetap_2x2`[4], `hopdungmayhuyetapmo_2x3`[6], `binhsitphunlanh_1x2`[2], `tiemadrenaline_1x2`[2], `ongngheyte_2x2`[4], `densoi_2x1`[2], `banggac_1x1`[1], `tuidungbanggacthieu_2x1`[2], `nhip_2x1`[2], `gangtaytrai_2x2`[4], `gangtayphai_2x2`[4], `keoyte_2x1`[2]  → tổng 39 ô
- **Công thức (4/4 dùng được):**
  1. `maydohuyetap_2x2`[4] → `hopdungmayhuyetapmo_2x3`[6] ⇒ `hopdungmayhuyetap_2x2`[4]  _[hopDungMayHuyetAp Visual]_
  2. `banggac_1x1`[1] → `tuidungbanggacthieu_2x1`[2] ⇒ `tuidungbanggac_2x1`[2]
  3. `gangtaytrai_2x2`[4] → `gangtayphai_2x2`[4] ⇒ `nhieugangtay_2x2`[4]
  4. `gangtayphai_2x2`[4] → `gangtaytrai_2x2`[4] ⇒ `nhieugangtay_2x2`[4]
- **Lời giải (2 lần ghép, 8 trạng thái khả dĩ):**
  1. #1: kéo `maydohuyetap_2x2` lên `hopdungmayhuyetapmo_2x3`
  2. #3: kéo `gangtaytrai_2x2` lên `gangtayphai_2x2`
  → còn 11 món lên bảng: `banggac_1x1`[1], `binhsitphunlanh_1x2`[2], `densoi_2x1`[2], `hopdungmayhuyetap_2x2`[4], `keoyte_2x1`[2], `nhieugangtay_2x2`[4], `nhip_2x1`[2], `ongngheyte_2x2`[4], `tiemadrenaline_1x2`[2], `tuichuomlanh_2x2`[4], `tuidungbanggacthieu_2x1`[2] — 29/30 ô (dư 1)

## L48 · jobskit-d — "Painting set" (Jobs Kit)
- **Bảng:** 25 ô — Grid_1 1x3; Grid_2 3x3; Grid_3 1x3; Grid_4 2x2; Grid_5 2x2; Grid_6 1x2
- **Khay 7x6:** `naplomaunuocdo_1x1`[1], `lomaunuocdomo_1x1`[1], `lomaunuocxanh_1x1`[1], `hopdungmauvang_3x2`[6], `covenho_1x2`[2], `coveto_1x3`[3], `baytronmau_1x2`[2], `bangphamau_2x2`[4], `lonuocphamau_1x2`[2], `sovemo_4x2`[8], `nhieugiayvetay_2x2`[4], `tuypmauden_2x1`[2], `tuypmautrang_2x1`[2]  → tổng 38 ô
- **Công thức (6/6 dùng được):**
  1. `naplomaunuocdo_1x1`[1] → `lomaunuocdomo_1x1`[1] ⇒ `lomaunuocdo_1x1`[1]  _[datvaohop Visual]_
  2. `lomaunuocdo_1x1`[1] → `hopdungmauvang_3x2`[6] ⇒ `hopdungmaudovang_3x2`[6]  _[datlomau Visual]_
  3. `lomaunuocdo_1x1`[1] → `hopdungmauxanhvang_3x2`[6] ⇒ `hopdungmaudoxanhvang_3x1`[3]  _[datlomau Visual]_
  4. `lomaunuocxanh_1x1`[1] → `hopdungmauvang_3x2`[6] ⇒ `hopdungmauxanhvang_3x2`[6]  _[datlomau Visual]_
  5. `lomaunuocxanh_1x1`[1] → `hopdungmaudovang_3x2`[6] ⇒ `hopdungmaudoxanhvang_3x1`[3]  _[datlomau Visual]_
  6. `nhieugiayvetay_2x2`[4] → `sovemo_4x2`[8] ⇒ `sovedong_2x2`[4]
- **Lời giải (4 lần ghép, 14 trạng thái khả dĩ):**
  1. #1: kéo `naplomaunuocdo_1x1` lên `lomaunuocdomo_1x1`
  2. #2: kéo `lomaunuocdo_1x1` lên `hopdungmauvang_3x2`
  3. #5: kéo `lomaunuocxanh_1x1` lên `hopdungmaudovang_3x2`
  4. #6: kéo `nhieugiayvetay_2x2` lên `sovemo_4x2`
  → còn 9 món lên bảng: `bangphamau_2x2`[4], `baytronmau_1x2`[2], `covenho_1x2`[2], `coveto_1x3`[3], `hopdungmaudoxanhvang_3x1`[3], `lonuocphamau_1x2`[2], `sovedong_2x2`[4], `tuypmauden_2x1`[2], `tuypmautrang_2x1`[2] — 24/25 ô (dư 1)

## L49 · teabreak-a — "Tea Set Outside" (Tea Break)
- **Bảng:** 6 ô — Grid_1 2x3
- **Khay 6x6:** `nhieutrung_2x1`[2], `tolonkemcaydanh_2x2`[4], `chaidauan_1x2`[2], `chaisua02_1x2`[2], `batduong_1x1`[1], `chaivani_1x1`[1], `batbotmi01_2x2`[4], `noicommo01_3x3`[9] (KHÓA), `daongan_1x2`[2], `hopbanhbonglanbavi_2x2`[4], `nhieugoitratuiloc_1x1`[1], `hoptratrong_2x1`[2]  → tổng 34 ô
- **Công thức (21/21 dùng được):**
  1. `nhieutrung_2x1`[2] → `tolonkemcaydanh_2x2`[4] ⇒ `tolongdo_2x2`[4] + `tolongtrang_2x2`[4]
  2. `chaisua02_1x2`[2] → `tolongdo_2x2`[4] ⇒ `longdosua_2x2`[4]
  3. `chaidauan_1x2`[2] → `tolongdo_2x2`[4] ⇒ `longdodauan_2x2`[4]
  4. `chaivani_1x1`[1] → `tolongdo_2x2`[4] ⇒ `longdovani_2x2`[4]
  5. `chaisua02_1x2`[2] → `longdovani_2x2`[4] ⇒ `longdosuavani_2x2`[4]
  6. `chaisua02_1x2`[2] → `longdodauan_2x2`[4] ⇒ `longdosuadauan_2x2`[4]
  7. `chaisua02_1x2`[2] → `longdodauanvani_2x2`[4] ⇒ `tolongdodanh_2x2`[4]
  8. `chaivani_1x1`[1] → `longdodauan_2x2`[4] ⇒ `longdodauanvani_2x2`[4]
  9. `chaivani_1x1`[1] → `longdosua_2x2`[4] ⇒ `longdosuavani_2x2`[4]
  10. `chaivani_1x1`[1] → `longdosuadauan_2x2`[4] ⇒ `tolongdodanh_2x2`[4]
  11. `chaidauan_1x2`[2] → `longdovani_2x2`[4] ⇒ `longdodauanvani_2x2`[4]
  12. `chaidauan_1x2`[2] → `longdosua_2x2`[4] ⇒ `longdosuadauan_2x2`[4]
  13. `chaidauan_1x2`[2] → `longdosuavani_2x2`[4] ⇒ `tolongdodanh_2x2`[4]
  14. `batbotmi01_2x2`[4] → `tolongdodanh_2x2`[4] ⇒ `tolongdobotmidanh_2x2`[4]
  15. `batduong_1x1`[1] → `tolongtrang_2x2`[4] ⇒ `tolongtrangduongdanh_2x2`[4]
  16. `tolongdobotmidanh_2x2`[4] → `tolongtrangduongdanh_2x2`[4] ⇒ `khaybotbanhbonglan_2x2`[4]
  17. `tolongtrangduongdanh_2x2`[4] → `tolongdobotmidanh_2x2`[4] ⇒ `khaybotbanhbonglan_2x2`[4]
  18. `khaybotbanhbonglan_2x2`[4] → `noicommo01_3x3`[9] ⇒ `banhbonglannuong_2x2`[4]
  19. `daongan_1x2`[2] → `banhbonglannuong_2x2`[4] ⇒ `banhbonglancat_1x1`[1]
  20. `banhbonglancat_1x1`[1] → `hopbanhbonglanbavi_2x2`[4] ⇒ `hopbanhbonglan_2x2`[4]
  21. `nhieugoitratuiloc_1x1`[1] → `hoptratrong_2x1`[2] ⇒ `hoptratuiloc_2x1`[2]
- **Lời giải (11 lần ghép, 138 trạng thái khả dĩ):**
  1. #1: kéo `nhieutrung_2x1` lên `tolonkemcaydanh_2x2`
  2. #2: kéo `chaisua02_1x2` lên `tolongdo_2x2`
  3. #9: kéo `chaivani_1x1` lên `longdosua_2x2`
  4. #13: kéo `chaidauan_1x2` lên `longdosuavani_2x2`
  5. #14: kéo `batbotmi01_2x2` lên `tolongdodanh_2x2`
  6. #15: kéo `batduong_1x1` lên `tolongtrang_2x2`
  7. #16: kéo `tolongdobotmidanh_2x2` lên `tolongtrangduongdanh_2x2`
  8. #18: kéo `khaybotbanhbonglan_2x2` lên `noicommo01_3x3`
  9. #19: kéo `daongan_1x2` lên `banhbonglannuong_2x2`
  10. #20: kéo `banhbonglancat_1x1` lên `hopbanhbonglanbavi_2x2`
  11. #21: kéo `nhieugoitratuiloc_1x1` lên `hoptratrong_2x1`
  → còn 2 món lên bảng: `hopbanhbonglan_2x2`[4], `hoptratuiloc_2x1`[2] — 6/6 ô (khít)

## L50 · teabreak-b — "Royal High Tea" (Tea Break)
- _Level 94, thiết kế lại 2026-12-18 (tháp bánh 3 tầng + rót trà Earl Grey; bỏ lò khoá)_
- **Bảng:** 12 ô — Grid_1 4x3 (bàn trà phủ khăn ren viền vàng)
- **Khay 7x5:** `giathaptrong_2x3`, `bobanhmisandwich_1x3`, `banhkemvuong_2x2`, `daobac_1x2` (dùng 2 lần), `amsunuocnong_1x2`, `binhhoahong_1x2`, `diascone_1x1`, `hukemdong_1x1`, `humutdau_1x1`, `hoptraearlgrey_1x1`, `tachsucodia_1x1` ×2, `latchanh_1x1`, `binhsuasu_1x1`, `chuongbac_1x1`, `kepduongbac_1x1`
- **Công thức (11/11 dùng được, 12 lần ghép):**
  1. `daobac_1x2` → `bobanhmisandwich_1x3` ⇒ `diasandwich_1x1` + dao giữ lại
  2. `daobac_1x2` → `banhkemvuong_2x2` ⇒ `diapetitfour_1x1` + dao (hết lượt)
  3. `hukemdong_1x1` → `diascone_1x1` ⇒ `sconekem_1x1`
  4. `humutdau_1x1` → `sconekem_1x1` ⇒ `sconekemmut_1x1`
  5. `diasandwich_1x1` → `giathaptrong_2x3` ⇒ `giatangduoi_2x3`
  6. `sconekemmut_1x1` → `giatangduoi_2x3` ⇒ `giahaitang_2x3`
  7. `diapetitfour_1x1` → `giahaitang_2x3` ⇒ `thapbanhday_2x3`
  8. `hoptraearlgrey_1x1` → `amsunuocnong_1x2` ⇒ `amearlgrey_1x2` (dụng cụ, rót 2 lần)
  9. `amearlgrey_1x2` → `tachsucodia_1x1` ⇒ `tachtra_1x1` + ấm giữ lại (×2, lần 2 hết lượt)
  10. `latchanh_1x1` → `tachtra_1x1` ⇒ `trachanh_1x1`
  11. `binhsuasu_1x1` → `tachtra_1x1` ⇒ `trasua_1x1`
- **Lời giải (12 lần ghép, 18 bước):** xem `Tools/solutions/sol_050.txt`
  → tháp bánh đầy (6), bình hoa hồng (2), trà chanh, trà sữa, chuông bạc, kẹp đường — 12/12 ô (khít)

## L51 · teabreak-c — "Matcha & Croissant" (Tea Break)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 5x5:** `cocthutinh_1x1`[1], `cocthutinh_1x1`[1], `caydanhmatcha_1x1`[1], `rayloc_2x1`[2], `amgomdunnuoc_2x2`[4], `bepdunnuoc_2x2`[4], `goitramatcha_2x2`[4], `hopsuahat_1x2`[2], `binhnuoclanh_1x2`[2], `batgomdanhtra_1x1`[1], `keo02_1x2`[2]  → tổng 24 ô
- **Công thức (10/10 dùng được):**
  1. `keo02_1x2`[2] → `goitramatcha_2x2`[4] ⇒ `tuitracat_2x2`[4]
  2. `rayloc_2x1`[2] → `batgomdanhtra_1x1`[1] ⇒ `batkemrayloc_2x1`[2]
  3. `amgomdunnuoc_2x2`[4] → `bepdunnuoc_2x2`[4] ⇒ `amnuocsoi_2x2`[4]
  4. `tuitracat_2x2`[4] → `batkemrayloc_2x1`[2] ⇒ `batbottra_1x1`[1]
  5. `amnuocsoi_2x2`[4] → `batbottra_1x1`[1] ⇒ `batdonuocsoi_1x1`[1]
  6. `caydanhmatcha_1x1`[1] → `batdonuocsoi_1x1`[1] ⇒ `battradanh_1x1`[1] (dùng 2 lần)
  7. `hopsuahat_1x2`[2] → `cocthutinh_1x1`[1] ⇒ `cocsuahat_1x1`[1]
  8. `binhnuoclanh_1x2`[2] → `cocthutinh_1x1`[1] ⇒ `cocnuoclanh_1x1`[1]
  9. `battradanh_1x1`[1] → `cocsuahat_1x1`[1] ⇒ `cocmatchalatte_1x1`[1] + `battradanh_1x1`[1] giữ lại
  10. `battradanh_1x1`[1] → `cocnuoclanh_1x1`[1] ⇒ `cocmatchada_1x1`[1] + `battradanh_1x1`[1] giữ lại
- **Lời giải (6 lần ghép, 53 trạng thái khả dĩ):**
  1. #1: kéo `keo02_1x2` lên `goitramatcha_2x2`
  2. #2: kéo `rayloc_2x1` lên `batgomdanhtra_1x1`
  3. #3: kéo `amgomdunnuoc_2x2` lên `bepdunnuoc_2x2`
  4. #4: kéo `tuitracat_2x2` lên `batkemrayloc_2x1`
  5. #5: kéo `amnuocsoi_2x2` lên `batbottra_1x1`
  6. #7: kéo `hopsuahat_1x2` lên `cocthutinh_1x1`
  → còn 5 món lên bảng: `batdonuocsoi_1x1`[1], `binhnuoclanh_1x2`[2], `caydanhmatcha_1x1`[1], `cocsuahat_1x1`[1], `cocthutinh_1x1`[1] — 6/6 ô (khít)

## L52 · teabreak-d — "Mooncake Atelier" (Tea Break)
- _Level 95, thiết kế lại 2026-12-18 (bánh nướng + bánh dẻo vào hộp quà, trà sen, đèn ông sao; lò khoá 2x2 nướng 1 lần)_
- **Bảng:** 8 ô — Grid_1 2x2 | Grid_2 2x2 (khay sơn mài đỏ hai ngăn)
- **Khay 7x5:** `lonuong_2x2` (khoá, dùng 1 lần), `hopqua_2x2`, `botmi_1x2`, `khuongo_1x2` (dùng 2 lần), `amnuocnong_1x2`, `denongsao_1x2`, `hunuocduong_1x1`, `batnhansen_1x1`, `botnep_1x1`, `lonuochoabuoi_1x1`, `batnhandauxanh_1x1`, `batlongdotrung_1x1`, `goitrasen_1x1`, `nensap_1x1`
- **Công thức (12/12 dùng được, 12 lần ghép):**
  1. `hunuocduong_1x1` → `botmi_1x2` ⇒ `vobotnuong_1x1`
  2. `batnhansen_1x1` → `vobotnuong_1x1` ⇒ `vienbanhnuong_1x1`
  3. `lonuochoabuoi_1x1` → `botnep_1x1` ⇒ `vobotdeo_1x1`
  4. `batnhandauxanh_1x1` → `vobotdeo_1x1` ⇒ `vienbanhdeo_1x1`
  5. `khuongo_1x2` → `vienbanhnuong_1x1` ⇒ `banhnuongsong_1x1` + khuôn giữ lại
  6. `khuongo_1x2` → `vienbanhdeo_1x1` ⇒ `banhdeo_1x1` + khuôn (hết lượt)
  7. `batlongdotrung_1x1` → `banhnuongsong_1x1` ⇒ `banhnuongphet_1x1`
  8. `banhnuongphet_1x1` → `lonuong_2x2` (khoá) ⇒ `banhnuong_1x1`
  9. `banhnuong_1x1` → `hopqua_2x2` ⇒ `hopquamotbanh_2x2`
  10. `banhdeo_1x1` → `hopquamotbanh_2x2` ⇒ `hopquaday_2x2`
  11. `goitrasen_1x1` → `amnuocnong_1x2` ⇒ `amtrasen_1x2`
  12. `nensap_1x1` → `denongsao_1x2` ⇒ `denongsaosang_1x2`
- **Lời giải (12 lần ghép, 15 bước):** xem `Tools/solutions/sol_052.txt`
  → hộp quà đầy (4) | ấm trà sen (2) + đèn ông sao sáng (2) — 8/8 ô (khít)

## L53 · lunchbox-a — "Japanese Bento" (Lunchbox)
- **Bảng:** 24 ô — Grid_1 3x4; Grid_2 3x4 (hộp bento đỏ 2 ngăn lót xà lách, theo ảnh mẫu người dùng 2026-12-16)
- **Khay 7x5:** `chaoranvuong_2x2`[4] (khoá, dùng 2 lần), `haiquatrung_1x1`[1], `xucxich_1x1`[1], `comnamtrang_2x1`[2], `rongbien_1x1`[1], `comvien_2x2`[4], `botanhdao_1x1`[1], `rauchanvit_1x1`[1], `carosoi_1x1`[1], `karaage_2x2`[4], `cachuabi_1x1`[1], `bongcaixanh_1x1`[1], `carohoa_1x1`[1], `cahoinuong_3x1`[3], `chacahoa_1x1`[1], `edamame_1x2`[2]  → tổng 29 ô
- **Công thức (5, Level 61 Chương 11):**
  1. `haiquatrung_1x1` → `chaoranvuong_2x2` ⇒ `chaoranvuong_2x2` + `trungcuon_1x2`
  2. `xucxich_1x1` → `chaoranvuong_2x2` ⇒ `chaoranvuong_2x2` + 2× `xucxichbachtuoc_1x1`
  3. `rongbien_1x1` → `comnamtrang_2x1` ⇒ `comnamrongbien_2x1`
  4. `botanhdao_1x1` → `comvien_2x2` ⇒ `comvienhoaanhdao_2x2`
  5. `carosoi_1x1` → `rauchanvit_1x1` ⇒ `rauchanvittron_1x1`
- **Lời giải (5 lần ghép, 18 bước)**
  → 13 món lên bảng: `trungcuon_1x2`, 2× `xucxichbachtuoc_1x1`, `comnamrongbien_2x1`, `comvienhoaanhdao_2x2`, `rauchanvittron_1x1`, `karaage_2x2`, `cachuabi_1x1`, `bongcaixanh_1x1`, `carohoa_1x1`, `cahoinuong_3x1`, `chacahoa_1x1`, `edamame_1x2` — 24/24 ô (khít)

## L54 · lunchbox-b — "Cute Onigiri" (Lunchbox)
- **Bảng:** 15 ô — Grid_1 5x3 (hộp bento 1 ngăn)
- **Khay 6x5:** `comnamtrang_2x2`[4], `taigau_1x1`[1], `matrongbiengau_2x1`[2], `noidauchien_2x2`[4] (khoá, dùng 2 lần), `giatambot_2x2`[4], `korokkesong_1x1`[1], `edamame_1x1`[1], `trungcutluoc_1x1`[1], `quexien_1x1`[1], `cachuabi_1x1`[1], `duachuotcuon_2x1`[2]  → tổng 22 ô
- **Công thức (7 luật, 5 ghép; Level 62 Chương 11, reskin Neat Pack 2026-12-16):**
  1. `taigau_1x1` → `comnamtrang_2x2` ⇒ `comnamgantai_2x2`; `matrongbiengau_2x1` → `comnamgantai_2x2` ⇒ `comnamgau_2x2`
  2. `matrongbiengau_2x1` → `comnamtrang_2x2` ⇒ `comnamcomat_2x2`; `taigau_1x1` → `comnamcomat_2x2` ⇒ `comnamgau_2x2`
  3. `giatambot_2x2` → `noidauchien_2x2` ⇒ `noidauchien_2x2` + 2× `duigachien_1x2`
  4. `korokkesong_1x1` → `noidauchien_2x2` ⇒ `noidauchien_2x2` + `korokkechien_2x1`
  5. `cachuabi_1x1` → `quexien_1x1` ⇒ `xiencachua_1x1`
- **Lời giải (5 lần ghép, 13 bước)**
  → 8 món lên bảng: `comnamgau_2x2`, `korokkechien_2x1`, 2× `duigachien_1x2`, `edamame_1x1`, `trungcutluoc_1x1`, `xiencachua_1x1`, `duachuotcuon_2x1` — 15/15 ô (khít)

## L55 · lunchbox-c — "Gyoza Feast" (Lunchbox)
- **Bảng:** 15 ô — Grid_1 3x3; Grid_2 2x3 (hộp 2 ngăn)
- **Khay 7x6:** `chaogang_2x2` (khoá) (dùng 1 lần), `xunghap_2x2` (khoá) (dùng 1 lần), `daobep_1x2` (dùng 2 lần), `bapcai_2x2`, `thitbam_1x2`, `vobanh_2x1`, `tom_1x1`, `vohacao_2x1`, `duachuot_2x1`, `xidau_1x1`, `dauot_1x1`, `supmiso_1x2`, `combat_2x1`, `trabanh_1x2` → tổng 31 ô
- **Công thức (8 luật; Level 64 Chương 11, reskin Neat Pack 2026-12-16; món gyoza đúng tên, thay kimbap):**
  1. `daobep_1x2` + `bapcai_2x2` ⇒ `daobep_1x2` + `bapcaibam_1x1`
  2. `bapcaibam_1x1` + `thitbam_1x2` ⇒ `nhangyoza_1x2`
  3. `nhangyoza_1x2` + `vobanh_2x1` ⇒ `gyozasong_2x2`
  4. `gyozasong_2x2` + `chaogang_2x2` ⇒ `chaogang_2x2` + `gyozaapchao_3x1`
  5. `tom_1x1` + `vohacao_2x1` ⇒ `hacaosong_2x1`
  6. `hacaosong_2x1` + `xunghap_2x2` ⇒ `xunghap_2x2` + `hacaohap_2x2`
  7. `daobep_1x2` + `duachuot_2x1` ⇒ `daobep_1x2` + `duachuotdap_1x1`
  8. `dauot_1x1` + `xidau_1x1` ⇒ `chennuoccham_1x1`
- **Lời giải:** THẮNG sau 15 bước (8 lần ghép), bot nhanh
  → 7 món lên bảng: `gyozaapchao_3x1`, `hacaohap_2x2`, `duachuotdap_1x1`, `chennuoccham_1x1`, `supmiso_1x2`, `combat_2x1`, `trabanh_1x2` (khít)

## L56 · lunchbox-e — "Fried Box" (Lunchbox)
- **Bảng:** 16 ô — Grid_1 4x4 (khay giấy quán ăn nhanh)
- **Khay 6x5:** `chaodaukembep_2x2`[4] (khoá, dùng 3 lần), `daongan_1x2`[2] (dùng 2 lần), `batbotuotchien_2x2`[4] (dùng 2 lần), `khoaitay_1x1`[1], `gaphile_2x1`[2], `hanhtay_1x1`[1], `nuocngot_1x2`[2], `sotcachua_1x1`[1], `coleslaw_1x1`[1], `bapnuong_2x1`[2]  → tổng 20 ô
- **Công thức (7, Level 63 Chương 11, reskin Neat Pack 2026-12-16):**
  1. `daongan_1x2` → `khoaitay_1x1` ⇒ `daongan_1x2` + `khoaitaycatque_2x2`; `khoaitaycatque_2x2` → `chaodaukembep_2x2` ⇒ `chaodaukembep_2x2` + `khoaitaychien_1x2`
  2. `gaphile_2x1` → `batbotuotchien_2x2` ⇒ `batbotuotchien_2x2` + `gatambot_2x1`; `gatambot_2x1` → `chaodaukembep_2x2` ⇒ `chaodaukembep_2x2` + `hopgavien_2x2`
  3. `daongan_1x2` → `hanhtay_1x1` ⇒ `daongan_1x2` + `hanhcatvong_2x1`; `hanhcatvong_2x1` → `batbotuotchien_2x2` ⇒ `batbotuotchien_2x2` + `hanhtambot_2x1`; `hanhtambot_2x1` → `chaodaukembep_2x2` ⇒ `chaodaukembep_2x2` + `giohanhvongchien_2x2`
- **Lời giải (7 lần ghép, 14 bước)**
  → 7 món lên bảng: `khoaitaychien_1x2`, `hopgavien_2x2`, `giohanhvongchien_2x2`, `nuocngot_1x2`, `sotcachua_1x1`, `coleslaw_1x1`, `bapnuong_2x1` — 16/16 ô (khít)

## L57 · workshopspace-a — "Candle Birthday" (Workshop Space)
- **Bảng:** 9 ô — Grid_1 3x3
- **Khay 5x5:** `thoisaptrang_2x2`[4], `lomauhongnhuomnen_1x1`[1] (dùng 2 lần), `lomaunaunhuomnen_1x1`[1], `daynencotton_2x1`[2], `khuonsiliconhinhtru_3x3`[9], `khuonsilicontraitimgauthanhchoco_2x2`[4], `bepkemnoidunsap_2x2`[4]  → tổng 25 ô
- **Công thức (24/24 dùng được):**
  1. `thoisaptrang_2x2`[4] → `bepkemnoidunsap_2x2`[4] ⇒ `noidunsaptrang_2x2`[4] (dùng 2 lần)
  2. `daynencotton_2x1`[2] → `khuonsiliconhinhtru_3x3`[9] ⇒ `khuonnenday_3x3`[9]
  3. `noidunsaptrang_2x2`[4] → `khuonnenday_3x3`[9] ⇒ `khuonnendaysaptrang_3x3`[9] + `noidunsapconnua_2x2`[4] (dùng 2 lần)
  4. `noidunsapconnua_2x2`[4] → `khuonnenday_3x3`[9] ⇒ `khuonnendaysaptrang_3x3`[9] + `noidunsapconnua_2x2`[4] giữ lại
  5. `lomauhongnhuomnen_1x1`[1] → `khuonnendaysaptrang_3x3`[9] ⇒ `khuonnenkhodayhong_3x3`[9] + `lomauhongnhuomnen_1x1`[1] giữ lại
  6. `noidunsaptrang_2x2`[4] → `khuonsilicontraitimgauthanhchoco_2x2`[4] ⇒ `khuonnenhinh_2x2`[4] + `noidunsapconnua_2x2`[4] (dùng 2 lần)
  7. `noidunsapconnua_2x2`[4] → `khuonnenkhodayhong_3x3`[9] ⇒ `khuonnendebanhphukem_3x3`[9] + `noidunsapconnua_2x2`[4] giữ lại
  8. `noidunsapconnua_2x2`[4] → `khuonsilicontraitimgauthanhchoco_2x2`[4] ⇒ `khuonnenhinh_2x2`[4] + `noidunsapconnua_2x2`[4] giữ lại
  9. `lomauhongnhuomnen_1x1`[1] → `khuonnenhinh_2x2`[4] ⇒ `khuonenmauhong_2x2`[4] + `lomauhongnhuomnen_1x1`[1] giữ lại
  10. `lomaunaunhuomnen_1x1`[1] → `khuonnenhinh_2x2`[4] ⇒ `khuonenmaunau_2x2`[4]
  11. `lomauhongnhuomnen_1x1`[1] → `khuonenmaunau_2x2`[4] ⇒ `nenhinhgau_1x1`[1] + `nenhinhchoco_1x1`[1] + `nenhinhtraitim_1x1`[1] + `lomauhongnhuomnen_1x1`[1] giữ lại
  12. `lomaunaunhuomnen_1x1`[1] → `khuonenmauhong_2x2`[4] ⇒ `nenhinhgau_1x1`[1] + `nenhinhchoco_1x1`[1] + `nenhinhtraitim_1x1`[1]
  13. `nenhinhgau_1x1`[1] → `khuonnendebanhphukem_3x3`[9] ⇒ `nenbanhgau_3x3`[9]
  14. `nenhinhchoco_1x1`[1] → `khuonnendebanhphukem_3x3`[9] ⇒ `nenbanhchoco_3x3`[9]
  15. `nenhinhtraitim_1x1`[1] → `khuonnendebanhphukem_3x3`[9] ⇒ `nenbanhtraitim_3x3`[9]
  16. `nenhinhgau_1x1`[1] → `nenbanhtraitim_3x3`[9] ⇒ `nenbanhgautraitim_3x3`[9]
  17. `nenhinhgau_1x1`[1] → `nenbanhchoco_3x3`[9] ⇒ `nenbanhgauchoco_3x3`[9]
  18. `nenhinhgau_1x1`[1] → `nenbanhtraitimchoco_3x3`[9] ⇒ `nenbanhhoanthien_3x3`[9]
  19. `nenhinhtraitim_1x1`[1] → `nenbanhgau_3x3`[9] ⇒ `nenbanhgautraitim_3x3`[9]
  20. `nenhinhtraitim_1x1`[1] → `nenbanhchoco_3x3`[9] ⇒ `nenbanhtraitimchoco_3x3`[9]
  21. `nenhinhtraitim_1x1`[1] → `nenbanhgauchoco_3x3`[9] ⇒ `nenbanhhoanthien_3x3`[9]
  22. `nenhinhchoco_1x1`[1] → `nenbanhgau_3x3`[9] ⇒ `nenbanhgauchoco_3x3`[9]
  23. `nenhinhchoco_1x1`[1] → `nenbanhtraitim_3x3`[9] ⇒ `nenbanhtraitimchoco_3x3`[9]
  24. `nenhinhchoco_1x1`[1] → `nenbanhgautraitim_3x3`[9] ⇒ `nenbanhhoanthien_3x3`[9]
- **Khi thắng:** `nenbanhhoanthien_3x3` → Cooked
- **Lời giải (11 lần ghép, 85 trạng thái khả dĩ):**
  1. #1: kéo `thoisaptrang_2x2` lên `bepkemnoidunsap_2x2`
  2. #2: kéo `daynencotton_2x1` lên `khuonsiliconhinhtru_3x3`
  3. #3: kéo `noidunsaptrang_2x2` lên `khuonnenday_3x3`
  4. #5: kéo `lomauhongnhuomnen_1x1` lên `khuonnendaysaptrang_3x3`
  5. #7: kéo `noidunsapconnua_2x2` lên `khuonnenkhodayhong_3x3`
  6. #8: kéo `noidunsapconnua_2x2` lên `khuonsilicontraitimgauthanhchoco_2x2` — noidunsapconnua_2x2 hết lượt
  7. #9: kéo `lomauhongnhuomnen_1x1` lên `khuonnenhinh_2x2` — lomauhongnhuomnen_1x1 hết lượt
  8. #12: kéo `lomaunaunhuomnen_1x1` lên `khuonenmauhong_2x2`
  9. #13: kéo `nenhinhgau_1x1` lên `khuonnendebanhphukem_3x3`
  10. #19: kéo `nenhinhtraitim_1x1` lên `nenbanhgau_3x3`
  11. #24: kéo `nenhinhchoco_1x1` lên `nenbanhgautraitim_3x3`
  → còn 1 món lên bảng: `nenbanhhoanthien_3x3`[9] — 9/9 ô (khít)

## L58 · workshopspace-b — "MeowCarpet" (Workshop Space)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 7x7:** `khunggolon_4x4`[16], `cuonvaitrang_4x1`[4], `sungbanlen_2x2`[4] (dùng 4 lần), `keo02_1x2`[2] (dùng 1 lần, xoay 90°), `butchivevai_1x2`[2], `tongdo_1x2`[2], `cuonlentrang_1x1`[1], `cuonlencam_1x1`[1], `cuonlennau_1x1`[1], `cuonlenbe_1x1`[1]  → tổng 34 ô
- **Công thức (40/40 dùng được):**
  1. `cuonvaitrang_4x1`[4] → `khunggolon_4x4`[16] ⇒ `khunggovai_4x4`[16]
  2. `butchivevai_1x2`[2] → `khunggovai_4x4`[16] ⇒ `khungvaiveconmeo_4x4`[16]
  3. `cuonlentrang_1x1`[1] → `sungbanlen_2x2`[4] ⇒ `sungbanlentrang_2x2`[4]
  4. `cuonlencam_1x1`[1] → `sungbanlen_2x2`[4] ⇒ `sungbanlencam_2x2`[4]
  5. `cuonlennau_1x1`[1] → `sungbanlen_2x2`[4] ⇒ `sungbanlennau_2x2`[4]
  6. `cuonlenbe_1x1`[1] → `sungbanlen_2x2`[4] ⇒ `sungbanlenbe_2x2`[4]
  7. `sungbanlentrang_2x2`[4] → `khungvaiveconmeo_4x4`[16] ⇒ `khungvaitrang_4x4`[16] + `sungbanlen_2x2`[4]
  8. `sungbanlencam_2x2`[4] → `khungvaiveconmeo_4x4`[16] ⇒ `khungvaicam_4x4`[16] + `sungbanlen_2x2`[4]
  9. `sungbanlenbe_2x2`[4] → `khungvaiveconmeo_4x4`[16] ⇒ `khungvaibe_4x4`[16] + `sungbanlen_2x2`[4]
  10. `sungbanlennau_2x2`[4] → `khungvaiveconmeo_4x4`[16] ⇒ `khungvainau_4x4`[16] + `sungbanlen_2x2`[4]
  11. `sungbanlentrang_2x2`[4] → `khungvaicam_4x4`[16] ⇒ `khungvaitrangcam_4x4`[16] + `sungbanlen_2x2`[4]
  12. `sungbanlentrang_2x2`[4] → `khungvaibe_4x4`[16] ⇒ `khungvaitrangbe_4x4`[16] + `sungbanlen_2x2`[4]
  13. `sungbanlentrang_2x2`[4] → `khungvainau_4x4`[16] ⇒ `khungvaitrangnau_4x4`[16] + `sungbanlen_2x2`[4]
  14. `sungbanlentrang_2x2`[4] → `khungvainaube_4x4`[16] ⇒ `khungvaitrangnaube_4x4`[16] + `sungbanlen_2x2`[4]
  15. `sungbanlentrang_2x2`[4] → `khungvaicambe_4x4`[16] ⇒ `khungvaitrangcambe_4x4`[16] + `sungbanlen_2x2`[4]
  16. `sungbanlentrang_2x2`[4] → `khungvainaucam_4x4`[16] ⇒ `khungvaitrangcamnau_4x4`[16] + `sungbanlen_2x2`[4]
  17. `sungbanlentrang_2x2`[4] → `khungvainaucambe_4x4`[16] ⇒ `khungvaixongvun_4x4`[16]
  18. `sungbanlencam_2x2`[4] → `khungvaitrang_4x4`[16] ⇒ `khungvaitrangcam_4x4`[16] + `sungbanlen_2x2`[4]
  19. `sungbanlencam_2x2`[4] → `khungvaibe_4x4`[16] ⇒ `khungvaicambe_4x4`[16] + `sungbanlen_2x2`[4]
  20. `sungbanlencam_2x2`[4] → `khungvainau_4x4`[16] ⇒ `khungvainaucam_4x4`[16] + `sungbanlen_2x2`[4]
  21. `sungbanlencam_2x2`[4] → `khungvaitrangbe_4x4`[16] ⇒ `khungvaitrangcambe_4x4`[16] + `sungbanlen_2x2`[4]
  22. `sungbanlencam_2x2`[4] → `khungvaitrangnau_4x4`[16] ⇒ `khungvaitrangcamnau_4x4`[16] + `sungbanlen_2x2`[4]
  23. `sungbanlencam_2x2`[4] → `khungvainaube_4x4`[16] ⇒ `khungvainaucambe_4x4`[16] + `sungbanlen_2x2`[4]
  24. `sungbanlencam_2x2`[4] → `khungvaitrangnaube_4x4`[16] ⇒ `khungvaixongvun_4x4`[16]
  25. `sungbanlenbe_2x2`[4] → `khungvaitrang_4x4`[16] ⇒ `khungvaitrangbe_4x4`[16] + `sungbanlen_2x2`[4]
  26. `sungbanlenbe_2x2`[4] → `khungvainau_4x4`[16] ⇒ `khungvainaube_4x4`[16] + `sungbanlen_2x2`[4]
  27. `sungbanlenbe_2x2`[4] → `khungvaicam_4x4`[16] ⇒ `khungvaicambe_4x4`[16] + `sungbanlen_2x2`[4]
  28. `sungbanlenbe_2x2`[4] → `khungvaitrangnau_4x4`[16] ⇒ `khungvaitrangnaube_4x4`[16] + `sungbanlen_2x2`[4]
  29. `sungbanlenbe_2x2`[4] → `khungvainaucam_4x4`[16] ⇒ `khungvainaucambe_4x4`[16] + `sungbanlen_2x2`[4]
  30. `sungbanlenbe_2x2`[4] → `khungvaitrangcam_4x4`[16] ⇒ `khungvaitrangcambe_4x4`[16] + `sungbanlen_2x2`[4]
  31. `sungbanlenbe_2x2`[4] → `khungvaitrangcamnau_4x4`[16] ⇒ `khungvaixongvun_4x4`[16]
  32. `sungbanlennau_2x2`[4] → `khungvaitrang_4x4`[16] ⇒ `khungvaitrangnau_4x4`[16] + `sungbanlen_2x2`[4]
  33. `sungbanlennau_2x2`[4] → `khungvaicam_4x4`[16] ⇒ `khungvainaucam_4x4`[16] + `sungbanlen_2x2`[4]
  34. `sungbanlennau_2x2`[4] → `khungvaibe_4x4`[16] ⇒ `khungvainaube_4x4`[16] + `sungbanlen_2x2`[4]
  35. `sungbanlennau_2x2`[4] → `khungvaitrangcam_4x4`[16] ⇒ `khungvaitrangcamnau_4x4`[16] + `sungbanlen_2x2`[4]
  36. `sungbanlennau_2x2`[4] → `khungvaitrangbe_4x4`[16] ⇒ `khungvaitrangnaube_4x4`[16] + `sungbanlen_2x2`[4]
  37. `sungbanlennau_2x2`[4] → `khungvaicambe_4x4`[16] ⇒ `khungvainaucambe_4x4`[16] + `sungbanlen_2x2`[4]
  38. `sungbanlennau_2x2`[4] → `khungvaitrangcambe_4x4`[16] ⇒ `khungvaixongvun_4x4`[16]
  39. `keo02_1x2`[2] → `khungvaixongvun_4x4`[16] ⇒ `tamthamcattronvun_4x4`[16]
  40. `tongdo_1x2`[2] → `tamthamcattronvun_4x4`[16] ⇒ `tamthamhoanthien_4x4`[16]
- **Lời giải (12 lần ghép, 187 trạng thái khả dĩ):**
  1. #1: kéo `cuonvaitrang_4x1` lên `khunggolon_4x4`
  2. #2: kéo `butchivevai_1x2` lên `khunggovai_4x4`
  3. #3: kéo `cuonlentrang_1x1` lên `sungbanlen_2x2`
  4. #7: kéo `sungbanlentrang_2x2` lên `khungvaiveconmeo_4x4` — trả lại sungbanlen_2x2
  5. #4: kéo `cuonlencam_1x1` lên `sungbanlen_2x2`
  6. #18: kéo `sungbanlencam_2x2` lên `khungvaitrang_4x4` — trả lại sungbanlen_2x2
  7. #5: kéo `cuonlennau_1x1` lên `sungbanlen_2x2`
  8. #35: kéo `sungbanlennau_2x2` lên `khungvaitrangcam_4x4` — trả lại sungbanlen_2x2
  9. #6: kéo `cuonlenbe_1x1` lên `sungbanlen_2x2`
  10. #31: kéo `sungbanlenbe_2x2` lên `khungvaitrangcamnau_4x4`
  11. #39: kéo `keo02_1x2` lên `khungvaixongvun_4x4`
  12. #40: kéo `tongdo_1x2` lên `tamthamcattronvun_4x4`
  → còn 1 món lên bảng: `tamthamhoanthien_4x4`[16] — 16/16 ô (khít)

## L59 · workshopspace-c — "Terrarium" (Workshop Space)
- **Bảng:** 9 ô — Grid_1 3x3
- **Khay 5x6:** `lothuyvuong_3x3`[9], `tuidat_2x2`[4], `keo02_1x2`[2] (xoay 90°), `khaydungcoreu_2x1`[2], `khaydungsoi_1x1`[1], `khaydungthanhoattinh_1x1`[1], `nhieuloaicay_2x2`[4], `nhago_1x1`[1], `banghego_1x1`[1], `binhxitnuoc_1x2`[2]  → tổng 27 ô
- **Công thức (20/20 dùng được):**
  1. `keo02_1x2`[2] → `tuidat_2x2`[4] ⇒ `tudatmo_2x2`[4]
  2. `khaydungsoi_1x1`[1] → `lothuyvuong_3x3`[9] ⇒ `lothuytinhsoi_3x3`[9]
  3. `khaydungthanhoattinh_1x1`[1] → `lothuyvuong_3x3`[9] ⇒ `lothuytinhthan_3x3`[9]
  4. `khaydungthanhoattinh_1x1`[1] → `lothuytinhsoi_3x3`[9] ⇒ `lothuytinhsoithan_3x3`[9]
  5. `khaydungsoi_1x1`[1] → `lothuytinhthan_3x3`[9] ⇒ `lothuytinhsoithan_3x3`[9]
  6. `tudatmo_2x2`[4] → `lothuytinhsoithan_3x3`[9] ⇒ `lothuytinhsoithandat_3x3`[9]
  7. `khaydungcoreu_2x1`[2] → `lothuytinhsoithandat_3x3`[9] ⇒ `lothuytinhdatcoreu_3x3`[9]
  8. `nhieuloaicay_2x2`[4] → `lothuytinhdatcoreu_3x3`[9] ⇒ `lothuytinhdatcocay_3x3`[9]
  9. `nhago_1x1`[1] → `lothuytinhdatcoreu_3x3`[9] ⇒ `lothuytinhdatconha_3x3`[9]
  10. `banghego_1x1`[1] → `lothuytinhdatcoreu_3x3`[9] ⇒ `lothuytinhdatcobanghe_3x3`[9]
  11. `nhieuloaicay_2x2`[4] → `lothuytinhdatconha_3x3`[9] ⇒ `lothuytinhdatcocaynha_3x3`[9]
  12. `nhieuloaicay_2x2`[4] → `lothuytinhdatcobanghe_3x3`[9] ⇒ `lothuytinhdatcocayghe_3x3`[9]
  13. `nhago_1x1`[1] → `lothuytinhdatcocay_3x3`[9] ⇒ `lothuytinhdatcocaynha_3x3`[9]
  14. `nhago_1x1`[1] → `lothuytinhdatcobanghe_3x3`[9] ⇒ `lothuytinhdatconhaghe_3x3`[9]
  15. `banghego_1x1`[1] → `lothuytinhdatcocay_3x3`[9] ⇒ `lothuytinhdatcocayghe_3x3`[9]
  16. `banghego_1x1`[1] → `lothuytinhdatconha_3x3`[9] ⇒ `lothuytinhdatconhaghe_3x3`[9]
  17. `banghego_1x1`[1] → `lothuytinhdatcocaynha_3x3`[9] ⇒ `lothuydecorxong_3x3`[9]
  18. `nhago_1x1`[1] → `lothuytinhdatcocayghe_3x3`[9] ⇒ `lothuydecorxong_3x3`[9]
  19. `nhieuloaicay_2x2`[4] → `lothuytinhdatconhaghe_3x3`[9] ⇒ `lothuydecorxong_3x3`[9]
  20. `binhxitnuoc_1x2`[2] → `lothuydecorxong_3x3`[9] ⇒ `loterrarium_3x3`[9]
- **Lời giải (9 lần ghép, 56 trạng thái khả dĩ):**
  1. #1: kéo `keo02_1x2` lên `tuidat_2x2`
  2. #2: kéo `khaydungsoi_1x1` lên `lothuyvuong_3x3`
  3. #4: kéo `khaydungthanhoattinh_1x1` lên `lothuytinhsoi_3x3`
  4. #6: kéo `tudatmo_2x2` lên `lothuytinhsoithan_3x3`
  5. #7: kéo `khaydungcoreu_2x1` lên `lothuytinhsoithandat_3x3`
  6. #8: kéo `nhieuloaicay_2x2` lên `lothuytinhdatcoreu_3x3`
  7. #13: kéo `nhago_1x1` lên `lothuytinhdatcocay_3x3`
  8. #17: kéo `banghego_1x1` lên `lothuytinhdatcocaynha_3x3`
  9. #20: kéo `binhxitnuoc_1x2` lên `lothuydecorxong_3x3`
  → còn 1 món lên bảng: `loterrarium_3x3`[9] — 9/9 ô (khít)

## L60 · workshopspace-d — "Ceramic Space" (Workshop Space)
- **Bảng:** 1 ô — Grid_1 1x1
- **Khay 5x5:** `cucdatsettranglon_1x2`[2], `giaynham_1x1`[1] (dùng 1 lần), `quaidatsetmautrang_1x2`[2], `banxoay_2x2`[4] (KHÓA, dùng 2 lần), `lonung_2x2`[4] (KHÓA), `khaynung_2x2`[4], `xodungmenxanh_2x2`[4]  → tổng 21 ô
- **Công thức (6/6 dùng được):**
  1. `cucdatsettranglon_1x2`[2] → `banxoay_2x2`[4] ⇒ `binhnuocgommautrangnham_2x2`[4]
  2. `giaynham_1x1`[1] → `binhnuocgommautrangnham_2x2`[4] ⇒ `binhnuocgommautrang_2x2`[4]
  3. `quaidatsetmautrang_1x2`[2] → `binhnuocgommautrang_2x2`[4] ⇒ `binhnuocgomganquai_2x2`[4]
  4. `binhnuocgomganquai_2x2`[4] ⇄ `xodungmenxanh_2x2`[4] ⇒ `binhnuocgomphumenxanh_2x2`[4]
  5. `binhnuocgomphumenxanh_2x2`[4] → `khaynung_2x2`[4] ⇒ `khaydungbinh_2x2`[4]
  6. `khaydungbinh_2x2`[4] → `lonung_2x2`[4] ⇒ `binhnuocgom_2x2`[1]
- **Lời giải (6 lần ghép, 7 trạng thái khả dĩ):**
  1. #1: kéo `cucdatsettranglon_1x2` lên `banxoay_2x2`
  2. #2: kéo `giaynham_1x1` lên `binhnuocgommautrangnham_2x2`
  3. #3: kéo `quaidatsetmautrang_1x2` lên `binhnuocgommautrang_2x2`
  4. #4: kéo `binhnuocgomganquai_2x2` lên `xodungmenxanh_2x2`
  5. #5: kéo `binhnuocgomphumenxanh_2x2` lên `khaynung_2x2`
  6. #6: kéo `khaydungbinh_2x2` lên `lonung_2x2`
  → còn 1 món lên bảng: `binhnuocgom_2x2`[1] — 1/1 ô (khít)

## L61 · lunch-f — "Sweet Tea Set" (Sweet Desert)
- **Bảng:** 10 ô — Grid_1 5x2
- **Khay 6x5:** `mayepbanhwaffle_2x3`[6], `batbottrungsua_2x2`[4], `caydanhtrung_1x2`[2] (dùng 3 lần), `batdautay_1x1`[1], `batchuoicatlat_1x1`[1], `batsotsocola_1x1`[1], `batsotmatcha_1x1`[1], `binhxitkem_1x2`[2], `lytratrong_1x1`[1], `amtra_2x2`[4]  → tổng 23 ô
- **Công thức (4/4 dùng được):**
  1. `caydanhtrung_1x2`[2] ⇄ `batbottrungsua_2x2`[4] ⇒ `batbotbanhwaffle_2x2`[4]  _[batDungTrungDanh 58 Visual]_
  2. `batbotbanhwaffle_2x2`[4] ⇄ `mayepbanhwaffle_2x3`[6] ⇒ `diabanhwaffle_2x2`[4]  _[lonuong Visual]_
  3. `amtra_2x2`[4] → `lytratrong_1x1`[1] ⇒ `lytra_1x1`[1]  _[Do Nuoc Set Visual]_
  4. `binhxitkem_1x2`[2] → `diabanhwaffle_2x2`[4] ⇒ `banhwafflexitkem_2x2`[4]  _[banhxitkem Visual]_
- **Lời giải (4 lần ghép, 8 trạng thái khả dĩ):**
  1. #1: kéo `caydanhtrung_1x2` lên `batbottrungsua_2x2`
  2. #2: kéo `batbotbanhwaffle_2x2` lên `mayepbanhwaffle_2x3`
  3. #3: kéo `amtra_2x2` lên `lytratrong_1x1`
  4. #4: kéo `binhxitkem_1x2` lên `diabanhwaffle_2x2`
  → còn 6 món lên bảng: `banhwafflexitkem_2x2`[4], `batchuoicatlat_1x1`[1], `batdautay_1x1`[1], `batsotmatcha_1x1`[1], `batsotsocola_1x1`[1], `lytra_1x1`[1] — 9/10 ô (dư 1)

## L62 · foodinthedish-f — "Dessert Box" (Sweet Desert)
- **Bảng:** 29 ô — Grid_1 2x5 (9 ô); Grid_2 3x5; Grid_3 1x5
- **Khay 7x6:** `banhsinhnhat_3x3`[9], `tuypkem_1x2`[2], `nhieuquadautay_1x1`[1], `nhieuquavietquat_1x1`[1], `giaygoihoa_2x2`[4], `gaubong_2x2`[4], `hopqua_2x2`[4], `ruybang_1x1`[1], `nencay_1x2`[2], `nenthom_1x1`[1], `nenthom_1x1`[1], `losaogap_1x2`[2], `bohoa_2x2`[4]  → tổng 36 ô
- **Công thức (15/15 dùng được):**
  1. `tuypkem_1x2`[2] → `banhsinhnhat_3x3`[9] ⇒ `banhsinhnhatcokem_3x3`[9]  _[banhxitkem Visual]_
  2. `nhieuquadautay_1x1`[1] → `banhsinhnhatcokem_3x3`[9] ⇒ `banhsinhnhatcokemcoquadautay_3x3`[9]  _[banhxitkem Visual]_
  3. `nhieuquavietquat_1x1`[1] → `banhsinhnhatcokem_3x3`[9] ⇒ `banhsinhnhatcokemcoquavietquat_3x3`[9]  _[banhxitkem Visual]_
  4. `nhieuquavietquat_1x1`[1] → `banhsinhnhatcokemcoquadautay_3x3`[9] ⇒ `banhsinhnhatcokemcodautayvietquat_3x3`[9]  _[banhxitkem Visual]_
  5. `nhieuquadautay_1x1`[1] → `banhsinhnhatcokemcoquavietquat_3x3`[9] ⇒ `banhsinhnhatcokemcodautayvietquat_3x3`[9]  _[banhxitkem Visual]_
  6. `nhieuquavietquat_1x1`[1] → `banhsinhnhat_3x3`[9] ⇒ `banhsinhnhatcoquavietquat_3x3`[9]  _[banhxitkem Visual]_
  7. `nhieuquadautay_1x1`[1] → `banhsinhnhat_3x3`[9] ⇒ `banhsinhnhatcoquadautay_3x3`[9]  _[banhxitkem Visual]_
  8. `nhieuquadautay_1x1`[1] → `banhsinhnhatcoquavietquat_3x3`[9] ⇒ `banhsinhnhatcoquavietquatdautay_3x3`[9]  _[banhxitkem Visual]_
  9. `nhieuquavietquat_1x1`[1] → `banhsinhnhatcoquadautay_3x3`[9] ⇒ `banhsinhnhatcoquavietquatdautay_3x3`[9]  _[banhxitkem Visual]_
  10. `tuypkem_1x2`[2] → `banhsinhnhatcoquadautay_3x3`[9] ⇒ `banhsinhnhatcokemcoquadautay_3x3`[9]  _[banhxitkem Visual]_
  11. `tuypkem_1x2`[2] → `banhsinhnhatcoquavietquat_3x3`[9] ⇒ `banhsinhnhatcokemcoquavietquat_3x3`[9]  _[banhxitkem Visual]_
  12. `tuypkem_1x2`[2] → `banhsinhnhatcoquavietquatdautay_3x3`[9] ⇒ `banhsinhnhatcokemcodautayvietquat_3x3`[9]  _[banhxitkem Visual]_
  13. `gaubong_2x2`[4] → `hopqua_2x2`[4] ⇒ `hopquagaubong_2x2`[4]
  14. `ruybang_1x1`[1] → `hopquagaubong_2x2`[4] ⇒ `hopquagaubongcoruybang_2x2`[4]
  15. `bohoa_2x2`[4] ⇄ `giaygoihoa_2x2`[4] ⇒ `bohoadagoi_2x2`[4]  _[bohoa02 Visual]_
- **Lời giải (3 lần ghép, 96 trạng thái khả dĩ):**
  1. #1: kéo `tuypkem_1x2` lên `banhsinhnhat_3x3`
  2. #2: kéo `nhieuquadautay_1x1` lên `banhsinhnhatcokem_3x3`
  3. #13: kéo `gaubong_2x2` lên `hopqua_2x2`
  → còn 10 món lên bảng: `banhsinhnhatcokemcoquadautay_3x3`[9], `bohoa_2x2`[4], `giaygoihoa_2x2`[4], `hopquagaubong_2x2`[4], `losaogap_1x2`[2], `nencay_1x2`[2], `nenthom_1x1`[1], `nenthom_1x1`[1], `nhieuquavietquat_1x1`[1], `ruybang_1x1`[1] — 29/29 ô (khít)

## L63 · foodinthedish-a — "Sweet Pancake Breakfast" (Sweet Desert)
- **Bảng:** 20 ô — Grid_1 5x4
- **Khay 6x5:** `banhpancake_2x2`[4], `losotmatong_1x2`[2], `nhieuquadautay_2x2`[4], `nhieuquavietquat_2x2`[4], `battrong_2x2`[4], `nhieumiengthitxongkhoi_2x1`[2], `nhieumiengthitxongkhoi_2x1`[2], `nia_1x2`[2]  → tổng 24 ô
- **Công thức (5/5 dùng được):**
  1. `losotmatong_1x2`[2] → `banhpancake_2x2`[4] ⇒ `banhpancakesotmatong_2x2`[4]  _[banhxitkem Visual]_
  2. `nhieuquadautay_2x2`[4] → `battrong_2x2`[4] ⇒ `batdautay_2x2`[4]  _[quavaobat Visual]_
  3. `nhieuquavietquat_2x2`[4] → `battrong_2x2`[4] ⇒ `batvietquat_2x2`[4]  _[quavaobat Visual]_
  4. `nhieuquavietquat_2x2`[4] → `batdautay_2x2`[4] ⇒ `batdautayvietquat_2x2`[4]  _[quavaobat Visual]_
  5. `nhieuquadautay_2x2`[4] → `batvietquat_2x2`[4] ⇒ `batdautayvietquat_2x2`[4]  _[quavaobat Visual]_
- **Lời giải (1 lần ghép, 10 trạng thái khả dĩ):**
  1. #2: kéo `nhieuquadautay_2x2` lên `battrong_2x2`
  → còn 7 món lên bảng: `banhpancake_2x2`[4], `batdautay_2x2`[4], `losotmatong_1x2`[2], `nhieumiengthitxongkhoi_2x1`[2], `nhieumiengthitxongkhoi_2x1`[2], `nhieuquavietquat_2x2`[4], `nia_1x2`[2] — 20/20 ô (khít)

## L64 · sweetdesert-a — "Sunset Sweet" (Sweet Desert)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 5x3:** `ruouvangtrong_1x3`[3], `napchairuou_1x1`[1], `banhsungbo_1x2`[2], `miengbanhmi01_1x1`[1], `lomutdaumo_1x1`[1], `daophet_1x2`[2], `suadau_1x1`[1]  → tổng 11 ô
- **Công thức (3/3 dùng được):**
  1. `napchairuou_1x1`[1] → `ruouvangtrong_1x3`[3] ⇒ `ruouvangdong_1x3`[3]  _[chaidongnap Visual]_
  2. `daophet_1x2`[2] → `lomutdaumo_1x1`[1] ⇒ `daophetmut_1x2`[2] + `lomutdaumo_1x1`[1] giữ lại  _[daoPhetMut Visual]_
  3. `daophetmut_1x2`[2] → `miengbanhmi01_1x1`[1] ⇒ `miengbanhmiphetmut01_1x1`[1]  _[daoPhetMut Visual]_
- **Lời giải (0 lần ghép, 6 trạng thái khả dĩ):**
  → còn 7 món lên bảng: `banhsungbo_1x2`[2], `daophet_1x2`[2], `lomutdaumo_1x1`[1], `miengbanhmi01_1x1`[1], `napchairuou_1x1`[1], `ruouvangtrong_1x3`[3], `suadau_1x1`[1] — 11/12 ô (dư 1)

## L65 · eventbox-a — "Baby box" (Event box)
- **Bảng:** 30 ô — Grid_1 6x5 (hộp quà em bé)
- **Khay 8x6:** `hopsuatamnewborn_1x2`[2], `hopdungcombosuatamnewbornthieu_2x2`[4], `dolienthan01_2x2`[4], `dolienthan02_2x2`[4], `tatembe_1x1`[1], `hoptatembe_2x1`[2], `chuonggiotreonoichuacoday_3x2`[6], `3daychuonggio_3x1`[3], `denngukhongcopin_1x2`[2], `2vienpinnho_1x1`[1], `numvugia_1x1`[1], `dochoigamnuou_1x1`[1], `yemandamsilicon_2x2`[4], `binhsuatrong_1x2`[2], `suabot_1x1`[1], `tronglac_2x1`[2], `giokhantrong_2x2`[4], `khansua_1x1`[1]  → tổng 45 ô
- **Công thức (7, Level 53 Chương 9, reskin Neat Pack 2026-12-16):**
  1. `hopsuatamnewborn_1x2` → `hopdungcombosuatamnewbornthieu_2x2` ⇒ `hopdungcombosuatamnewborndaydu_2x2`
  2. `dolienthan01_2x2` ↔ `dolienthan02_2x2` ⇒ `dolienthandagap_2x1` (hai chiều)
  3. `tatembe_1x1` → `hoptatembe_2x1` ⇒ `hoptatembecotat_2x1`
  4. `chuonggiotreonoichuacoday_3x2` ↔ `3daychuonggio_3x1` ⇒ `chuonggiotreonoico3day_3x2` (hai chiều)
  5. `2vienpinnho_1x1` → `denngukhongcopin_1x2` ⇒ `denngucopin_1x2`
  6. `suabot_1x1` → `binhsuatrong_1x2` ⇒ `binhsua_1x2`
  7. `khansua_1x1` → `giokhantrong_2x2` ⇒ `giokhanday_2x2`
- **Lời giải (7 lần ghép, 18 bước)**
  → 11 món lên bảng: `hopdungcombosuatamnewborndaydu_2x2`, `dolienthandagap_2x1`, `hoptatembecotat_2x1`, `chuonggiotreonoico3day_3x2`, `denngucopin_1x2`, `numvugia_1x1`, `dochoigamnuou_1x1`, `yemandamsilicon_2x2`, `binhsua_1x2`, `tronglac_2x1`, `giokhanday_2x2` — 30/30 ô (khít)

## L66 · eventbox-b — "Celebration gift" (Event box)
- **Bảng:** 20 ô — Grid_1 5x4 (hộp quà chúc mừng)
- **Khay 7x6:** `thiepchucmung_2x2`[4], `khungthiepbanggo_2x2`[4], `chaucaynho_1x1`[1], `dat_1x1`[1], `caynho_1x1`[1], `notebook_2x2`[4], `but_1x2`[2], `hopdungsobut_3x2`[6], `champagnemini_1x3`[3], `ruybang_1x1`[1], `cocinchu_1x1`[1], `tuitra_1x1`[1], `hopsocola_2x2`[4], `socola_1x1`[1], `phaogiay_1x1`[1]  → tổng 35 ô
- **Công thức (10, một chiều, Level 52 Chương 9, reskin Neat Pack 2026-12-16):**
  1. `thiepchucmung_2x2` → `khungthiepbanggo_2x2` ⇒ `thiepchucmungcokhung_2x2`
  2. `dat_1x1` → `chaucaynho_1x1` ⇒ `chaucaynhocodat_1x1`; `caynho_1x1` → ⇒ `chaycaynhocodatcocay_1x1`
  3. Sổ và bút vào `hopdungsobut_3x2` theo thứ tự tuỳ ý (4 luật) ⇒ `hopdungsobutcosocobut_3x2`
  4. `ruybang_1x1` → `champagnemini_1x3` ⇒ `champagnecono_1x3`
  5. `tuitra_1x1` → `cocinchu_1x1` ⇒ `coctra_1x1`
  6. `socola_1x1` → `hopsocola_2x2` ⇒ `hopsocoladay_2x2`
- **Lời giải (8 lần ghép, 15 bước)**
  → 7 món lên bảng: `thiepchucmungcokhung_2x2`, `chaycaynhocodatcocay_1x1`, `hopdungsobutcosocobut_3x2`, `champagnecono_1x3`, `coctra_1x1`, `hopsocoladay_2x2`, `phaogiay_1x1` — 20/20 ô (khít)

## L67 · eventbox-c — "Christmas Present" (Event box)
- **Bảng:** 30 ô — Grid_1 6x5 (hộp quà Noel)
- **Khay 8x6:** `vongnguyetquegiangsinh_3x3`[9], `nodo_1x1`[1], `thiepgiangsinh_2x2`[4], `thuchucmung_2x2`[4], `gaubongnoel_1x2`[2], `mugaubongnoel_1x1`[1], `tatgiangsinh_1x2`[2], `goiquanho_1x1`[1], `hopdunggangtay_2x2`[4], `gangtaytrai_1x2`[2], `gangtayphai_1x2`[2], `quatreocaythong_1x1`[1], `hopbanhthiec_2x1`[2], `banhgung_1x1`[1], `cocsu_1x1`[1], `keodeo_1x1`[1], `denlong_1x2`[2], `nentealight_1x1`[1], `keogay_1x2`[2], `chuonggiangsinh_1x1`[1]  → tổng 44 ô
- **Công thức (11, Level 51 Chương 9, reskin Neat Pack 2026-12-16):**
  1. `nodo_1x1` → `vongnguyetquegiangsinh_3x3` ⇒ `vongnguyetquecono_3x3`
  2. `thuchucmung_2x2` ↔ `thiepgiangsinh_2x2` ⇒ `thiepgiangsinhcothu_2x2` (hai chiều)
  3. `mugaubongnoel_1x1` → `gaubongnoel_1x2` ⇒ `gaubongnoeldoimu_1x2`
  4. `goiquanho_1x1` → `tatgiangsinh_1x2` ⇒ `tatgiangsinhcogoiquanho_1x2`
  5. Găng trái/phải vào `hopdunggangtay_2x2` theo thứ tự tuỳ ý (4 luật) ⇒ `hopdunggangtayco2gangtay_2x2`
  6. `banhgung_1x1` → `hopbanhthiec_2x1` ⇒ `hopbanhgung_2x1`
  7. `keodeo_1x1` → `cocsu_1x1` ⇒ `cocacao_1x1`
  8. `nentealight_1x1` → `denlong_1x2` ⇒ `denlongsang_1x2`
- **Lời giải (9 lần ghép, 20 bước)**
  → 11 món lên bảng: `vongnguyetquecono_3x3`, `thiepgiangsinhcothu_2x2`, `gaubongnoeldoimu_1x2`, `tatgiangsinhcogoiquanho_1x2`, `hopdunggangtayco2gangtay_2x2`, `quatreocaythong_1x1`, `hopbanhgung_2x1`, `cocacao_1x1`, `denlongsang_1x2`, `keogay_1x2`, `chuonggiangsinh_1x1` — 30/30 ô (khít)

## L68 · eventbox-d — "Halloween set" (Event box)
- **Bảng:** 25 ô — Grid_1 5x5
- **Khay 7x7:** `quabingokhachinhmaa_3x3`[9], `caynento_1x3`[3], `napbingo_2x2`[4], `nenthom_1x1`[1], `mottuikeocandycorn_1x1`[1], `2caykeomuteyeball_1x2`[2], `bongmanhoibong_2x2`[4], `vongtayphatsang_1x1`[1], `figurebodyboxuong_1x2`[2], `figuredaulau_1x1`[1], `figurebase_1x1`[1], `khanhalloweenmauvangcam_3x3`[9], `khanhalloweenmauvangcam_3x3`[9]  → tổng 47 ô
- **Công thức (7/7 dùng được):**
  1. `caynento_1x3`[3] → `quabingokhachinhmaa_3x3`[9] ⇒ `quabingokhachinhmacocaynen_3x3`[9]  _[Nhet A vao B Visual]_
  2. `napbingo_2x2`[4] → `quabingokhachinhmacocaynen_3x3`[9] ⇒ `quabingokhachinhmaconap_3x3`[9]  _[Nhet A vao B Visual]_
  3. `figuredaulau_1x1`[1] → `figurebodyboxuong_1x2`[2] ⇒ `figurebodyboxuongcodaulau_1x2`[2]  _[Nhet A vao B Visual]_
  4. `figurebodyboxuong_1x2`[2] → `figurebase_1x1`[1] ⇒ `figurebodyboxuongcobase_1x2`[2]  _[Nhet A vao B Visual]_
  5. `figuredaulau_1x1`[1] → `figurebodyboxuongcobase_1x2`[2] ⇒ `figureboxuonghoanchinh_1x2`[2]  _[Nhet A vao B Visual]_
  6. `figurebodyboxuongcodaulau_1x2`[2] → `figurebase_1x1`[1] ⇒ `figureboxuonghoanchinh_1x2`[2]  _[Nhet A vao B Visual]_
  7. `khanhalloweenmauvangcam_3x3`[9] → `khanhalloweenmauvangcam_3x3`[9] ⇒ `khanhalloweenmauvangcamdagap_2x2`[4]  _[chongKhanTam Visual]_
- **Lời giải (4 lần ghép, 30 trạng thái khả dĩ):**
  1. #1: kéo `caynento_1x3` lên `quabingokhachinhmaa_3x3`
  2. #2: kéo `napbingo_2x2` lên `quabingokhachinhmacocaynen_3x3`
  3. #3: kéo `figuredaulau_1x1` lên `figurebodyboxuong_1x2`
  4. #7: kéo `khanhalloweenmauvangcam_3x3` lên `khanhalloweenmauvangcam_3x3`
  → còn 9 món lên bảng: `2caykeomuteyeball_1x2`[2], `bongmanhoibong_2x2`[4], `figurebase_1x1`[1], `figurebodyboxuongcodaulau_1x2`[2], `khanhalloweenmauvangcamdagap_2x2`[4], `mottuikeocandycorn_1x1`[1], `nenthom_1x1`[1], `quabingokhachinhmaconap_3x3`[9], `vongtayphatsang_1x1`[1] — 25/25 ô (khít)

## L69 · sushi-a — "Sushi Craft" (Sushi)
- **Bảng:** 12 ô — Grid_1 4x3 (khay gỗ)
- **Khay 6x4:** `caywasabi_1x2`, `thotbaowasabi_1x2`, `noicommo_2x2` (KHÓA), `batgao_1x1`, `batnuoc_1x1`, `batgiamtrang_1x1`, `batvungden_1x1`, `hoptrungcahoi_1x1`, `hunuoctuong_1x1`, `diachamtrong_1x1`, `doiduagacdua_2x1`, `mancuonsushi_2x1`, `diagunghong_1x1`
- **Công thức (6 ghép, Level 79 Chương 14, 2026-12-17):**
  1. `caywasabi_1x2` → `thotbaowasabi_1x2` ⇒ `diawasabi_1x1`
  2. `batgao_1x1` → `noicommo_2x2` (KHÓA) ⇒ `noicomcogao_2x2`
  3. `batnuoc_1x1` → `noicomcogao_2x2` ⇒ `khaygodungcom_2x2`
  4. `batgiamtrang_1x1` → `khaygodungcom_2x2` ⇒ `khaygodungcomgiam_2x2`
  5. `batvungden_1x1` → `khaygodungcomgiam_2x2` ⇒ `khaygodungcomvung_2x2`
  6. `hunuoctuong_1x1` → `diachamtrong_1x1` ⇒ `diachamnuoctuong_1x1` (mới)
- **Lời giải (6 lần ghép, 13 bước)**
  → 7 món lên bảng: `khaygodungcomvung_2x2`, `diawasabi_1x1`, `hoptrungcahoi_1x1`, `diachamnuoctuong_1x1`, `doiduagacdua_2x1`, `mancuonsushi_2x1`, `diagunghong_1x1` — 12/12 ô (khít)

## L70 · sushi-b — "Leaf Wrap Sushi" (Sushi)
- _Level 82, thiết kế lại 2026-12-17_
- **Bảng:** 8 ô — Grid_1 4x2 (hộp gỗ lót lá trúc)
- **Khay 6x4:** `ongtre_1x2` x2, `viencomnho_1x1` x2, `latcahoi_1x1`, `contomluoc_1x1`, `lahong_1x1`, `latruc_1x1`, `rongvuong_1x1` x2, `batcom_1x1` x2, `batbo_1x1`, `batdualeo_1x1`, `diagunghong_1x1`, `diawasabi_1x1`  → tổng 18 ô
- **Công thức (9/9 dùng được, 10 lần ghép):**
  1. `latcahoi_1x1` → `viencomnho_1x1` ⇒ `comcahoi_1x1`
  2. `lahong_1x1` → `comcahoi_1x1` ⇒ `sushilahong_1x1`
  3. `contomluoc_1x1` → `viencomnho_1x1` ⇒ `comtom_1x1`
  4. `latruc_1x1` → `comtom_1x1` ⇒ `sushilatruc_1x1`
  5. `batcom_1x1` → `rongvuong_1x1` ⇒ `rongcom_1x1` (2 lần)
  6. `batbo_1x1` → `rongcom_1x1` ⇒ `rongcombo_1x1`
  7. `batdualeo_1x1` → `rongcom_1x1` ⇒ `rongcomdualeo_1x1`
  8. `rongcombo_1x1` → `ongtre_1x2` ⇒ `ongtretemakibo_1x2`
  9. `rongcomdualeo_1x1` → `ongtre_1x2` ⇒ `ongtretemakidualeo_1x2`
- **Lời giải (simfast, 16 bước, 10 lần ghép)**
  → còn 6 món lên bảng: `ongtretemakibo_1x2`, `ongtretemakidualeo_1x2`, `sushilahong_1x1`, `sushilatruc_1x1`, `diagunghong_1x1`, `diawasabi_1x1` — 8/8 ô (khít)

## L71 · sushi-c — "Mise en place" (Sushi)
- _Level 80, thiết kế lại 2026-12-17_
- **Bảng:** 10 ô — Grid_1 5x2 (thớt gỗ dài)
- **Khay 6x4:** `khucacahoi_2x2`[4], `chaotamago_2x2`[4] (khóa), `thungcomnong_2x2`[4], `daobep_1x2`[2] (dùng 3 lần), `quabo_1x2`[2], `quadualeo_2x1`[2], `diadaitrong_2x1`[2], `battrungdanh_1x1`[1], `quatgiay_1x1`[1] (dùng 1 lần)  → tổng 22 ô
- **Công thức (6/6 dùng được):**
  1. `daobep_1x2` → `quadualeo_2x1` ⇒ `batdualeothai_1x1` + dao giữ lại
  2. `daobep_1x2` → `khucacahoi_2x2` ⇒ `dialatcahoi_2x1` + dao giữ lại
  3. `daobep_1x2` → `quabo_1x2` ⇒ `batbothai_1x1` + dao giữ lại
  4. `battrungdanh_1x1` → `chaotamago_2x2` ⇒ `chaotrungcuon_2x2`
  5. `chaotrungcuon_2x2` → `diadaitrong_2x1` ⇒ `diatrungcuon_2x1`
  6. `quatgiay_1x1` → `thungcomnong_2x2` ⇒ `thungcomnguoi_2x2` + quạt (hết lượt)
- **Lời giải (simfast, 11 bước, 6 lần ghép):** dao → cá hồi, bơ, dưa leo (dao hết lượt); trứng → chảo; chảo trứng cuộn → đĩa; quạt → thùng cơm
  → còn 5 món lên bảng: `thungcomnguoi_2x2`[4], `dialatcahoi_2x1`[2], `diatrungcuon_2x1`[2], `batdualeothai_1x1`[1], `batbothai_1x1`[1] — 10/10 ô (khít)

## L72 · sushi-d — "Sushi Platter" (Sushi)
- _Level 81, thiết kế lại 2026-12-17_
- **Bảng:** 10 ô — Grid_1 3x2 (thớt geta); Grid_2 2x2 (đĩa gốm tròn)
- **Khay 6x4:** `viencom_1x2`[2] x3, `daobep_1x2`[2] (dùng 1 lần), `tamrongbien_2x1`[2], `manhtre_2x1`[2] (dùng 1 lần), `latcahoi_1x1` x2, `lattrungcuon_1x1`, `dairongbien_1x1`, `batcom_1x1`, `batdualeo_1x1`, `diagunghong_1x1`, `diawasabi_1x1`  → tổng 20 ô
- **Công thức (7/7 dùng được, 8 lần ghép):**
  1. `latcahoi_1x1` → `viencom_1x2` ⇒ `nigiricahoi_1x2` (2 lần)
  2. `lattrungcuon_1x1` → `viencom_1x2` ⇒ `nigiritrung_1x2`
  3. `dairongbien_1x1` → `nigiritrung_1x2` ⇒ `nigiritrungrong_1x2`
  4. `batcom_1x1` → `tamrongbien_2x1` ⇒ `rongphucom_2x1`
  5. `batdualeo_1x1` → `rongphucom_2x1` ⇒ `cuondualeo_2x1`
  6. `manhtre_2x1` → `cuondualeo_2x1` ⇒ `caymaki_2x1` + mành (hết lượt)
  7. `daobep_1x2` → `caymaki_2x1` ⇒ `diamakikhoanh_2x1` + dao (hết lượt)
- **Lời giải (simfast, 14 bước, 8 lần ghép)**
  → còn 6 món lên bảng: `nigiricahoi_1x2` x2, `nigiritrungrong_1x2` (Grid_1); `diamakikhoanh_2x1`, `diagunghong_1x1`, `diawasabi_1x1` (Grid_2) — 10/10 ô (khít)

## L73 · westernfood-a — "Sizzling Steak" (Western Food)
- **Bảng:** 15 ô — Grid_1 5x3
- **Khay 5x6:** `miengbosteaksongtamgiavi_2x2`[4], `rokhoaitay_2x2`[4], `chaokembepkhongdau_3x3`[9] (KHÓA), `diabovahuongthao_2x1`[2], `daongan01_2x1`[2] (dùng 2 lần), `lonuongvuong02_2x2`[4] (KHÓA), `bomangtaysong_3x1`[3]  → tổng 28 ô
- **Công thức (6/6 dùng được):**
  1. `diabovahuongthao_2x1`[2] → `chaokembepkhongdau_3x3`[9] ⇒ `chaobohuongthao_3x3`[9] (KHÓA)
  2. `miengbosteaksongtamgiavi_2x2`[4] → `chaobohuongthao_3x3`[9] ⇒ `chaonuocthitbo_3x3`[9] (KHÓA) + `miengsteakchin_2x2`[4]
  3. `bomangtaysong_3x1`[3] → `chaonuocthitbo_3x3`[9] ⇒ `mangtaychin_3x1`[3]
  4. `daongan01_2x1`[2] → `miengsteakchin_2x2`[4] ⇒ `miengsteakchincat_3x2`[6] + `daongan01_2x1`[2] giữ lại
  5. `daongan01_2x1`[2] → `rokhoaitay_2x2`[4] ⇒ `khoaitaycatlat_2x2`[4] + `daongan01_2x1`[2] giữ lại
  6. `khoaitaycatlat_2x2`[4] → `lonuongvuong02_2x2`[4] ⇒ `khoaitaynuong_2x2`[4]
- **Lời giải (5 lần ghép, 18 trạng thái khả dĩ):**
  1. #1: kéo `diabovahuongthao_2x1` lên `chaokembepkhongdau_3x3`
  2. #2: kéo `miengbosteaksongtamgiavi_2x2` lên `chaobohuongthao_3x3`
  3. #3: kéo `bomangtaysong_3x1` lên `chaonuocthitbo_3x3`
  4. #5: kéo `daongan01_2x1` lên `rokhoaitay_2x2`
  5. #6: kéo `khoaitaycatlat_2x2` lên `lonuongvuong02_2x2`
  → còn 4 món lên bảng: `daongan01_2x1`[2], `khoaitaynuong_2x2`[4], `mangtaychin_3x1`[3], `miengsteakchin_2x2`[4] — 13/15 ô (dư 2)

## L74 · westernfood-b — "Ratatouille" (Western Food)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 6x5:** `noihamkembep_2x2`[4], `diacachualotvo_2x1`[2], `chaidauoliu_1x2`[2], `batgiavimuoitieuhuongthao_1x1`[1], `roraucucatimduachuototvangotdo_2x2`[4], `daocanngan1_1x2`[2], `lonuongvuong01_2x2`[4], `diahoavankieuy_3x2`[6]  → tổng 25 ô
- **Công thức (14/14 dùng được):**
  1. `diacachualotvo_2x1`[2] → `noihamkembep_2x2`[4] ⇒ `noihamcachua_2x2`[4] (KHÓA)
  2. `chaidauoliu_1x2`[2] → `noihamkembep_2x2`[4] ⇒ `noihamoliu_2x2`[4] (KHÓA)
  3. `batgiavimuoitieuhuongthao_1x1`[1] → `noihamkembep_2x2`[4] ⇒ `noihamgiavi_2x2`[4] (KHÓA)
  4. `batgiavimuoitieuhuongthao_1x1`[1] → `noihamoliu_2x2`[4] ⇒ `noihamoliugiavi_2x2`[4] (KHÓA)
  5. `chaidauoliu_1x2`[2] → `noihamcachua_2x2`[4] ⇒ `noihamcachuaoliu_2x2`[4] (KHÓA)
  6. `batgiavimuoitieuhuongthao_1x1`[1] → `noihamcachua_2x2`[4] ⇒ `noihamcachuagiavi_2x2`[4] (KHÓA)
  7. `chaidauoliu_1x2`[2] → `noihamgiavi_2x2`[4] ⇒ `noihamoliugiavi_2x2`[4] (KHÓA)
  8. `chaidauoliu_1x2`[2] → `noihamcachuagiavi_2x2`[4] ⇒ `noihamsotcachua_2x2`[4] (KHÓA)
  9. `batgiavimuoitieuhuongthao_1x1`[1] → `noihamcachuaoliu_2x2`[4] ⇒ `noihamsotcachua_2x2`[4] (KHÓA)
  10. `diacachualotvo_2x1`[2] → `noihamoliugiavi_2x2`[4] ⇒ `noihamsotcachua_2x2`[4] (KHÓA)
  11. `daocanngan1_1x2`[2] → `roraucucatimduachuototvangotdo_2x2`[4] ⇒ `roraucucatlat_2x2`[4]
  12. `roraucucatlat_2x2`[4] → `noihamsotcachua_2x2`[4] ⇒ `noihamratatouille_2x2`[4]
  13. `noihamratatouille_2x2`[4] → `lonuongvuong01_2x2`[4] ⇒ `noihamratatouillechinh_2x2`[4]
  14. `noihamratatouillechinh_2x2`[4] → `diahoavankieuy_3x2`[6] ⇒ `diaratatouillephucvu_3x2`[6]
- **Lời giải (7 lần ghép, 36 trạng thái khả dĩ):**
  1. #1: kéo `diacachualotvo_2x1` lên `noihamkembep_2x2`
  2. #5: kéo `chaidauoliu_1x2` lên `noihamcachua_2x2`
  3. #9: kéo `batgiavimuoitieuhuongthao_1x1` lên `noihamcachuaoliu_2x2`
  4. #11: kéo `daocanngan1_1x2` lên `roraucucatimduachuototvangotdo_2x2`
  5. #12: kéo `roraucucatlat_2x2` lên `noihamsotcachua_2x2`
  6. #13: kéo `noihamratatouille_2x2` lên `lonuongvuong01_2x2`
  7. #14: kéo `noihamratatouillechinh_2x2` lên `diahoavankieuy_3x2`
  → còn 1 món lên bảng: `diaratatouillephucvu_3x2`[6] — 6/6 ô (khít)

## L75 · westernfood-c — "Beef Wellington" (Western Food)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x5:** `miengthanloibo_2x1`[2], `batmutatvangkemcayphet_1x1`[1], `botbanhthitnamxay_2x2`[4], `diaphucvukemkhoainghienraucucat_2x2`[4], `chaokembep01_2x2`[4], `lonuongvuong01_2x2`[4], `daongan_1x2`[2], `daocatthitbo_1x2`[2]  → tổng 23 ô
- **Công thức (7/7 dùng được):**
  1. `miengthanloibo_2x1`[2] → `chaokembep01_2x2`[4] ⇒ `khaytthanloiboapchao_2x2`[4]
  2. `batmutatvangkemcayphet_1x1`[1] → `khaytthanloiboapchao_2x2`[4] ⇒ `khaybophetmutat_2x2`[4]
  3. `khaybophetmutat_2x2`[4] → `botbanhthitnamxay_2x2`[4] ⇒ `khaybowellington_2x2`[4]
  4. `daongan_1x2`[2] → `khaybowellington_2x2`[4] ⇒ `khaybowellingtonrach_2x2`[4]
  5. `khaybowellingtonrach_2x2`[4] → `lonuongvuong01_2x2`[4] ⇒ `khaybowellingtonnuong_2x2`[4]
  6. `daocatthitbo_1x2`[2] → `khaybowellingtonnuong_2x2`[4] ⇒ `miengbowellingtonnuong_1x1`[4]
  7. `miengbowellingtonnuong_1x1`[4] → `diaphucvukemkhoainghienraucucat_2x2`[4] ⇒ `diabowellingtonphuvukemkhoainghien_2x2`[4]
- **Lời giải (3 lần ghép, 8 trạng thái khả dĩ):**
  1. #1: kéo `miengthanloibo_2x1` lên `chaokembep01_2x2`
  2. #2: kéo `batmutatvangkemcayphet_1x1` lên `khaytthanloiboapchao_2x2`
  3. #3: kéo `khaybophetmutat_2x2` lên `botbanhthitnamxay_2x2`
  → còn 5 món lên bảng: `daocatthitbo_1x2`[2], `daongan_1x2`[2], `diaphucvukemkhoainghienraucucat_2x2`[4], `khaybowellington_2x2`[4], `lonuongvuong01_2x2`[4] — 16/16 ô (khít)

## L76 · westernfood-d — "Cheese Fondue" (Western Food)
- **Bảng:** 24 ô — Grid_1 6x4
- **Khay 6x6:** `rotaoxanhtaodo_2x2`[4], `robanhmibaguette_1x3`[3], `diaxucxichcat_2x1`[2], `diakhoaitaybinuong_1x2`[2], `miengthitnguoilon_2x2`[4], `daongan_1x2`[2] (dùng 3 lần), `phomaitamgiac_2x2`[4], `noisukembepnen_2x2`[4]  → tổng 25 ô
- **Công thức (4/4 dùng được):**
  1. `daongan_1x2`[2] → `miengthitnguoilon_2x2`[4] ⇒ `diathitnguoicatmiengvuong_2x1`[2] + `daongan_1x2`[2] giữ lại  _[daoBepNhat cat sushi Visual]_
  2. `daongan_1x2`[2] → `robanhmibaguette_1x3`[3] ⇒ `robanhmicatvuong_2x2`[4] + `daongan_1x2`[2] giữ lại  _[daoBepNhat cat sushi Visual]_
  3. `daongan_1x2`[2] → `rotaoxanhtaodo_2x2`[4] ⇒ `diataoxanhtaodocatmieng_2x2`[4] + `daongan_1x2`[2] giữ lại  _[daoBepNhat cat sushi Visual]_
  4. `phomaitamgiac_2x2`[4] → `noisukembepnen_2x2`[4] ⇒ `noiphomaikembep_2x2`[4]  _[bepTu 56 Visual]_
- **Lời giải (2 lần ghép, 16 trạng thái khả dĩ):**
  1. #1: kéo `daongan_1x2` lên `miengthitnguoilon_2x2`
  2. #2: kéo `daongan_1x2` lên `robanhmibaguette_1x3`
  → còn 8 món lên bảng: `daongan_1x2`[2], `diakhoaitaybinuong_1x2`[2], `diathitnguoicatmiengvuong_2x1`[2], `diaxucxichcat_2x1`[2], `noisukembepnen_2x2`[4], `phomaitamgiac_2x2`[4], `robanhmicatvuong_2x2`[4], `rotaoxanhtaodo_2x2`[4] — 24/24 ô (khít)

## L77 · fastfood-a — "Fast Pizza Box" (Fast Food)
- **Bảng:** 9 ô — Grid_1 3x3
- **Khay 7x5:** `tobotmi_2x2`[4], `batnuocmen_1x1`[1], `chaidauoliunho_1x2`[2], `batmuoi01_1x1`[1], `caylanbot_3x1`[3], `khaykimloaisotcachua_1x2`[2], `khaydungphomaibaosoi_1x2`[2], `batxucxichcat_1x1`[1], `batlathomkho_1x1`[1], `lonuonggachkieuy_4x3`[12] (KHÓA), `daocatpizza_2x1`[2]  → tổng 31 ô
- **Công thức (21/21 dùng được):**
  1. `batnuocmen_1x1`[1] → `tobotmi_2x2`[4] ⇒ `tobotmen_2x2`[4]
  2. `batmuoi01_1x1`[1] → `tobotmi_2x2`[4] ⇒ `tobotmuoi_2x2`[4]
  3. `chaidauoliunho_1x2`[2] → `tobotmi_2x2`[4] ⇒ `tobotdauoliu_2x2`[4]
  4. `batmuoi01_1x1`[1] → `tobotmen_2x2`[4] ⇒ `tobotmenmuoi_2x2`[4]
  5. `batnuocmen_1x1`[1] → `tobotmuoi_2x2`[4] ⇒ `tobotmenmuoi_2x2`[4]
  6. `chaidauoliunho_1x2`[2] → `tobotmen_2x2`[4] ⇒ `tobotmenoliu_2x2`[4]
  7. `batnuocmen_1x1`[1] → `tobotdauoliu_2x2`[4] ⇒ `tobotmenoliu_2x2`[4]
  8. `chaidauoliunho_1x2`[2] → `tobotmuoi_2x2`[4] ⇒ `tobotmuoioliu_2x2`[4]
  9. `batmuoi01_1x1`[1] → `tobotdauoliu_2x2`[4] ⇒ `tobotmuoioliu_2x2`[4]
  10. `chaidauoliunho_1x2`[2] → `tobotmenmuoi_2x2`[4] ⇒ `cucbotpizza_2x2`[4]
  11. `batmuoi01_1x1`[1] → `tobotmenoliu_2x2`[4] ⇒ `cucbotpizza_2x2`[4]
  12. `batnuocmen_1x1`[1] → `tobotmuoioliu_2x2`[4] ⇒ `cucbotpizza_2x2`[4]
  13. `caylanbot_3x1`[3] → `cucbotpizza_2x2`[4] ⇒ `debanhpizza_3x3`[9]
  14. `khaykimloaisotcachua_1x2`[2] → `debanhpizza_3x3`[9] ⇒ `pizzasotcachua_3x3`[9]
  15. `khaydungphomaibaosoi_1x2`[2] → `pizzasotcachua_3x3`[9] ⇒ `pizzasotcachuaphomai_3x3`[9]
  16. `batxucxichcat_1x1`[1] → `pizzasotcachua_3x3`[9] ⇒ `pizzasotcachuaxucxich_3x3`[9]
  17. `batxucxichcat_1x1`[1] → `pizzasotcachuaphomai_3x3`[9] ⇒ `pizzasotcachuaxucxichphomai_3x3`[9]
  18. `khaydungphomaibaosoi_1x2`[2] → `pizzasotcachuaxucxich_3x3`[9] ⇒ `pizzasotcachuaxucxichphomai_3x3`[9]
  19. `batlathomkho_1x1`[1] → `pizzasotcachuaxucxichphomai_3x3`[9] ⇒ `banhpizzachuanuong_3x3`[9]
  20. `banhpizzachuanuong_3x3`[9] → `lonuonggachkieuy_4x3`[12] ⇒ `banhpizzanuong_3x3`[9]
  21. `daocatpizza_2x1`[2] → `banhpizzanuong_3x3`[9] ⇒ `banhpizzacat_3x3`[9]
- **Lời giải (10 lần ghép, 88 trạng thái khả dĩ):**
  1. #1: kéo `batnuocmen_1x1` lên `tobotmi_2x2`
  2. #4: kéo `batmuoi01_1x1` lên `tobotmen_2x2`
  3. #10: kéo `chaidauoliunho_1x2` lên `tobotmenmuoi_2x2`
  4. #13: kéo `caylanbot_3x1` lên `cucbotpizza_2x2`
  5. #14: kéo `khaykimloaisotcachua_1x2` lên `debanhpizza_3x3`
  6. #15: kéo `khaydungphomaibaosoi_1x2` lên `pizzasotcachua_3x3`
  7. #17: kéo `batxucxichcat_1x1` lên `pizzasotcachuaphomai_3x3`
  8. #19: kéo `batlathomkho_1x1` lên `pizzasotcachuaxucxichphomai_3x3`
  9. #20: kéo `banhpizzachuanuong_3x3` lên `lonuonggachkieuy_4x3`
  10. #21: kéo `daocatpizza_2x1` lên `banhpizzanuong_3x3`
  → còn 1 món lên bảng: `banhpizzacat_3x3`[9] — 9/9 ô (khít)

## L78 · fastfood-b — "Crispy Chicken Tray" (Fast Food)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 6x6:** `tuithitganhieuphan_2x2`[4], `goibotchienga_1x2`[2], `binhsualanh_1x2`[2], `tothuytinhkhong_2x2`[4], `daongan01_1x2`[2], `noidauchienlon_2x2`[4] (KHÓA), `xogiaydungga_2x2`[4], `haicocgiaylonchong_1x1`[1], `mayphasoda_2x3`[6] (KHÓA)  → tổng 29 ô
- **Công thức (9/9 dùng được):**
  1. `daongan01_1x2`[2] → `tuithitganhieuphan_2x2`[4] ⇒ `thitgacattnhieuphan_2x2`[4] + `votuidungthitga_2x1`[2] (rác)
  2. `goibotchienga_1x2`[2] → `tothuytinhkhong_2x2`[4] ⇒ `batbotkho_2x2`[4]
  3. `binhsualanh_1x2`[2] → `tothuytinhkhong_2x2`[4] ⇒ `batsua_2x2`[4]
  4. `goibotchienga_1x2`[2] → `batsua_2x2`[4] ⇒ `batbotuot_2x2`[4]
  5. `binhsualanh_1x2`[2] → `batbotkho_2x2`[4] ⇒ `batbotuot_2x2`[4]
  6. `thitgacattnhieuphan_2x2`[4] → `batbotuot_2x2`[4] ⇒ `thitgatambotuot_2x2`[4]
  7. `thitgatambotuot_2x2`[4] → `noidauchienlon_2x2`[4] ⇒ `thitgachien_2x2`[4]
  8. `thitgachien_2x2`[4] → `xogiaydungga_2x2`[4] ⇒ `xothitgachien_2x2`[4]
  9. `haicocgiaylonchong_1x1`[1] → `mayphasoda_2x3`[6] ⇒ `cocsodalon_1x1`[1] + `cocsodalon_1x1`[1]
- **Lời giải (6 lần ghép, 32 trạng thái khả dĩ):**
  1. #1: kéo `daongan01_1x2` lên `tuithitganhieuphan_2x2` — votuidungthitga_2x1 → thùng rác
  2. #2: kéo `goibotchienga_1x2` lên `tothuytinhkhong_2x2`
  3. #5: kéo `binhsualanh_1x2` lên `batbotkho_2x2`
  4. #6: kéo `thitgacattnhieuphan_2x2` lên `batbotuot_2x2`
  5. #7: kéo `thitgatambotuot_2x2` lên `noidauchienlon_2x2`
  6. #9: kéo `haicocgiaylonchong_1x1` lên `mayphasoda_2x3`
  → còn 4 món lên bảng: `cocsodalon_1x1`[1], `cocsodalon_1x1`[1], `thitgachien_2x2`[4], `xogiaydungga_2x2`[4] — 10/12 ô (dư 2)

## L79 · fastfood-c — "Classic Burger Set" (Fast Food)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 7x6:** `phannapbanhburger_2x2`[4], `phandebanhburger_2x2`[4], `bepnuong_3x2`[6] (KHÓA, dùng 3 lần), `miengthivaitbo_2x2`[4], `mayxaythit_2x3`[6] (KHÓA), `latxalachlon_2x2`[4], `latcachualon_2x2`[4], `latphomailon_2x2`[4]  → tổng 36 ô
- **Công thức (37/37 dùng được):**
  1. `miengthivaitbo_2x2`[4] → `mayxaythit_2x3`[6] ⇒ `phanthitbobamsongburger_2x2`[4]
  2. `phanthitbobamsongburger_2x2`[4] → `bepnuong_3x2`[6] ⇒ `bepnuong_3x2`[6] giữ lại + `phanthitburgerchin_2x2`[4]
  3. `phannapbanhburger_2x2`[4] → `bepnuong_3x2`[6] ⇒ `bepnuong_3x2`[6] giữ lại + `phannapbanhnuong_2x2`[4]
  4. `phandebanhburger_2x2`[4] → `bepnuong_3x2`[6] ⇒ `bepnuong_3x2`[6] giữ lại + `phandebanhnuong_2x2`[4]
  5. `phanthitburgerchin_2x2`[4] → `phandebanhnuong_2x2`[4] ⇒ `burgerthit_2x2`[4]
  6. `latxalachlon_2x2`[4] → `phandebanhnuong_2x2`[4] ⇒ `burgerrau_2x2`[4]
  7. `latcachualon_2x2`[4] → `phandebanhnuong_2x2`[4] ⇒ `burgercachua_2x2`[4]
  8. `latphomailon_2x2`[4] → `phandebanhnuong_2x2`[4] ⇒ `burgerphomai_2x2`[4]
  9. `latxalachlon_2x2`[4] → `burgerthit_2x2`[4] ⇒ `burgerthitrau_2x2`[4]
  10. `latcachualon_2x2`[4] → `burgerthit_2x2`[4] ⇒ `burgerthitcachua_2x2`[4]
  11. `latphomailon_2x2`[4] → `burgerthit_2x2`[4] ⇒ `burgerthitphomai_2x2`[4]
  12. `phanthitburgerchin_2x2`[4] → `burgerrau_2x2`[4] ⇒ `burgerthitrau_2x2`[4]
  13. `latcachualon_2x2`[4] → `burgerrau_2x2`[4] ⇒ `burgerraucachua_2x2`[4]
  14. `latphomailon_2x2`[4] → `burgerrau_2x2`[4] ⇒ `burgerrauphomai_2x2`[4]
  15. `phanthitburgerchin_2x2`[4] → `burgercachua_2x2`[4] ⇒ `burgerthitcachua_2x2`[4]
  16. `latxalachlon_2x2`[4] → `burgercachua_2x2`[4] ⇒ `burgerraucachua_2x2`[4]
  17. `latphomailon_2x2`[4] → `burgercachua_2x2`[4] ⇒ `burgerphomaicachua_2x2`[4]
  18. `phanthitburgerchin_2x2`[4] → `burgerphomai_2x2`[4] ⇒ `burgerthitphomai_2x2`[4]
  19. `latxalachlon_2x2`[4] → `burgerphomai_2x2`[4] ⇒ `burgerrauphomai_2x2`[4]
  20. `latcachualon_2x2`[4] → `burgerphomai_2x2`[4] ⇒ `burgerphomaicachua_2x2`[4]
  21. `latcachualon_2x2`[4] → `burgerthitrau_2x2`[4] ⇒ `burgerthitraucachua_2x2`[4]
  22. `latphomailon_2x2`[4] → `burgerthitrau_2x2`[4] ⇒ `burgerthitrauphomai_2x2`[4]
  23. `latxalachlon_2x2`[4] → `burgerthitcachua_2x2`[4] ⇒ `burgerthitraucachua_2x2`[4]
  24. `latphomailon_2x2`[4] → `burgerthitcachua_2x2`[4] ⇒ `burgerthitcachuaphomai_2x2`[4]
  25. `latxalachlon_2x2`[4] → `burgerthitphomai_2x2`[4] ⇒ `burgerthitrauphomai_2x2`[4]
  26. `latcachualon_2x2`[4] → `burgerthitphomai_2x2`[4] ⇒ `burgerthitcachuaphomai_2x2`[4]
  27. `phanthitburgerchin_2x2`[4] → `burgerraucachua_2x2`[4] ⇒ `burgerthitraucachua_2x2`[4]
  28. `latphomailon_2x2`[4] → `burgerraucachua_2x2`[4] ⇒ `burgerraucachuaphomai_2x2`[4]
  29. `phanthitburgerchin_2x2`[4] → `burgerrauphomai_2x2`[4] ⇒ `burgerthitrauphomai_2x2`[4]
  30. `latcachualon_2x2`[4] → `burgerrauphomai_2x2`[4] ⇒ `burgerraucachuaphomai_2x2`[4]
  31. `phanthitburgerchin_2x2`[4] → `burgerphomaicachua_2x2`[4] ⇒ `burgerthitcachuaphomai_2x2`[4]
  32. `latxalachlon_2x2`[4] → `burgerphomaicachua_2x2`[4] ⇒ `burgerraucachuaphomai_2x2`[4]
  33. `latphomailon_2x2`[4] → `burgerthitraucachua_2x2`[4] ⇒ `burgerdunhan_2x2`[4]
  34. `latcachualon_2x2`[4] → `burgerthitrauphomai_2x2`[4] ⇒ `burgerdunhan_2x2`[4]
  35. `latxalachlon_2x2`[4] → `burgerthitcachuaphomai_2x2`[4] ⇒ `burgerdunhan_2x2`[4]
  36. `phanthitburgerchin_2x2`[4] → `burgerraucachuaphomai_2x2`[4] ⇒ `burgerdunhan_2x2`[4]
  37. `phannapbanhnuong_2x2`[4] → `burgerdunhan_2x2`[4] ⇒ `burgerhoanthien_2x2`[4]
- **Lời giải (7 lần ghép, 224 trạng thái khả dĩ):**
  1. #1: kéo `miengthivaitbo_2x2` lên `mayxaythit_2x3`
  2. #2: kéo `phanthitbobamsongburger_2x2` lên `bepnuong_3x2`
  3. #3: kéo `phannapbanhburger_2x2` lên `bepnuong_3x2`
  4. #4: kéo `phandebanhburger_2x2` lên `bepnuong_3x2` — bepnuong_3x2 hết lượt
  5. #5: kéo `phanthitburgerchin_2x2` lên `phandebanhnuong_2x2`
  6. #9: kéo `latxalachlon_2x2` lên `burgerthit_2x2`
  7. #21: kéo `latcachualon_2x2` lên `burgerthitrau_2x2`
  → còn 3 món lên bảng: `burgerthitraucachua_2x2`[4], `latphomailon_2x2`[4], `phannapbanhnuong_2x2`[4] — 12/12 ô (khít)

## L80 · fastfood-d — "Fresh Taco Plate" (Fast Food)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 6x6:** `roraucuxalachcatimcachuaban_2x2`[4], `bonnuocrua_4x2`[8] (KHÓA, dùng 2 lần), `chaokembep_2x2`[4] (KHÓA), `diaboxaytamgiavi_2x2`[4], `xengdaothit_1x2`[2], `haibanhtacochienvocung_2x2`[4], `daongan_1x2`[2] (dùng 2 lần), `haiquaboban_2x1`[2], `coichayda_2x2`[4], `batgiavitoiotraumuibam_1x1`[1]  → tổng 35 ô
- **Công thức (22/22 dùng được):**
  1. `roraucuxalachcatimcachuaban_2x2`[4] → `bonnuocrua_4x2`[8] ⇒ `dorauruasach_2x2`[4] + `bonnuocrua_4x2`[8] giữ lại
  2. `daongan_1x2`[2] → `dorauruasach_2x2`[4] ⇒ `diarauthailuu_2x2`[4] + `daongan_1x2`[2] giữ lại
  3. `diaboxaytamgiavi_2x2`[4] → `chaokembep_2x2`[4] ⇒ `chaothitboxay_2x2`[4] (KHÓA)
  4. `xengdaothit_1x2`[2] → `chaothitboxay_2x2`[4] ⇒ `diathitbochin_2x2`[4]
  5. `daongan_1x2`[2] → `haiquabo_2x1`[2] ⇒ `haiquabocat_2x1`[2] + `daongan_1x2`[2] giữ lại
  6. `batgiavitoiotraumuibam_1x1`[1] → `coichayda_2x2`[4] ⇒ `coigiavi_2x2`[4]
  7. `haiquabocat_2x1`[2] → `coichayda_2x2`[4] ⇒ `coinghienbo_2x2`[4]
  8. `haiquabocat_2x1`[2] → `coigiavi_2x2`[4] ⇒ `coisotguacamole_2x2`[4]
  9. `batgiavitoiotraumuibam_1x1`[1] → `coinghienbo_2x2`[4] ⇒ `coisotguacamole_2x2`[4]
  10. `diathitbochin_2x2`[4] → `haibanhtacochienvocung_2x2`[4] ⇒ `haitacothitbo_2x2`[4]
  11. `diarauthailuu_2x2`[4] → `haibanhtacochienvocung_2x2`[4] ⇒ `haitacorau_2x2`[4]
  12. `coisotguacamole_2x2`[4] → `haibanhtacochienvocung_2x2`[4] ⇒ `haitacosot_2x2`[4]
  13. `diarauthailuu_2x2`[4] → `haitacothitbo_2x2`[4] ⇒ `haitacothitrau_2x2`[4]
  14. `coisotguacamole_2x2`[4] → `haitacothitbo_2x2`[4] ⇒ `haitacothitsot_2x2`[4]
  15. `diathitbochin_2x2`[4] → `haitacorau_2x2`[4] ⇒ `haitacothitrau_2x2`[4]
  16. `coisotguacamole_2x2`[4] → `haitacorau_2x2`[4] ⇒ `haitacorausot_2x2`[4]
  17. `diathitbochin_2x2`[4] → `haitacosot_2x2`[4] ⇒ `haitacothitsot_2x2`[4]
  18. `diarauthailuu_2x2`[4] → `haitacosot_2x2`[4] ⇒ `haitacorausot_2x2`[4]
  19. `coisotguacamole_2x2`[4] → `haitacothitrau_2x2`[4] ⇒ `haitacohoanthien_2x2`[4]
  20. `diarauthailuu_2x2`[4] → `haitacothitsot_2x2`[4] ⇒ `haitacohoanthien_2x2`[4]
  21. `diathitbochin_2x2`[4] → `haitacorausot_2x2`[4] ⇒ `haitacohoanthien_2x2`[4]
  22. `haiquaboban_2x1`[2] → `bonnuocrua_4x2`[8] ⇒ `haiquabo_2x1`[2] + `bonnuocrua_4x2`[8] giữ lại
- **Lời giải (11 lần ghép, 207 trạng thái khả dĩ):**
  1. #1: kéo `roraucuxalachcatimcachuaban_2x2` lên `bonnuocrua_4x2`
  2. #2: kéo `daongan_1x2` lên `dorauruasach_2x2`
  3. #3: kéo `diaboxaytamgiavi_2x2` lên `chaokembep_2x2`
  4. #4: kéo `xengdaothit_1x2` lên `chaothitboxay_2x2`
  5. #6: kéo `batgiavitoiotraumuibam_1x1` lên `coichayda_2x2`
  6. #10: kéo `diathitbochin_2x2` lên `haibanhtacochienvocung_2x2`
  7. #13: kéo `diarauthailuu_2x2` lên `haitacothitbo_2x2`
  8. #22: kéo `haiquaboban_2x1` lên `bonnuocrua_4x2` — bonnuocrua_4x2 hết lượt
  9. #5: kéo `daongan_1x2` lên `haiquabo_2x1` — daongan_1x2 hết lượt
  10. #8: kéo `haiquabocat_2x1` lên `coigiavi_2x2`
  11. #19: kéo `coisotguacamole_2x2` lên `haitacothitrau_2x2`
  → còn 1 món lên bảng: `haitacohoanthien_2x2`[4] — 4/6 ô (dư 2)

## L81 · breakfastfam-a — "Sweet Breakfast" (Breakfast Family)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 5x6:** `chaorankhongdau_2x2`[4] (KHÓA), `tobotbanhkep_2x2`[4], `binhxitdauan_1x2`[2], `xenglatbanh_2x1`[2] (dùng 2 lần), `chaimatong_1x1`[1], `latbo_1x1`[1], `diatraicaycatnho_2x2`[4], `diasu_2x2`[4]  → tổng 22 ô
- **Công thức (18/18 dùng được):**
  1. `binhxitdauan_1x2`[2] → `chaorankhongdau_2x2`[4] ⇒ `chaoranxitdau_2x2`[4] (KHÓA)
  2. `tobotbanhkep_2x2`[4] → `chaoranxitdau_2x2`[4] ⇒ `chaoranbot01_2x2`[4] (KHÓA) + `batbotconnua_2x2`[4]
  3. `diatraicaycatnho_2x2`[4] → `diasu_2x2`[4] ⇒ `diatraicay_2x2`[4]
  4. `xenglatbanh_2x1`[2] → `chaoranbot01_2x2`[4] ⇒ `chaoranxitdau_2x2`[4] (KHÓA) + `latbanhpancake02_2x2`[4] + `xenglatbanh_2x1`[2] giữ lại
  5. `latbanhpancake02_2x2`[4] → `diasu_2x2`[4] ⇒ `diabpancake01_2x2`[4]
  6. `diatraicaycatnho_2x2`[4] → `diabpancake01_2x2`[4] ⇒ `diatraicaypancake01_2x2`[4]
  7. `batbotconnua_2x2`[4] → `chaoranxitdau_2x2`[4] ⇒ `chaoranbot02_2x2`[4] (KHÓA)
  8. `xenglatbanh_2x1`[2] → `chaoranbot02_2x2`[4] ⇒ `latbanhpancake02_2x2`[4]
  9. `latbanhpancake02_2x2`[4] → `diabpancake01_2x2`[4] ⇒ `diabanhpancake_2x2`[4]
  10. `latbanhpancake02_2x2`[4] → `diatraicaypancake01_2x2`[4] ⇒ `diabanhpancakehoaqua_2x2`[4]
  11. `diatraicaycatnho_2x2`[4] → `diabanhpancake_2x2`[4] ⇒ `diabanhpancakehoaqua_2x2`[4]
  12. `chaimatong_1x1`[1] → `diabanhpancake_2x2`[4] ⇒ `diabanhpancakematong_2x2`[4]
  13. `chaimatong_1x1`[1] → `diabanhpancakehoaqua_2x2`[4] ⇒ `diabanhpancakehoaquamatong_2x2`[4]
  14. `diatraicaycatnho_2x2`[4] → `diabanhpancakematong_2x2`[4] ⇒ `diabanhpancakehoaquamatong_2x2`[4]
  15. `latbo_1x1`[1] → `diabanhpancakematong_2x2`[4] ⇒ `diabanhpancakematongbo_2x2`[4]
  16. `latbo_1x1`[1] → `diabanhpancakehoaquamatong_2x2`[4] ⇒ `diabanhpancakehoanthien_2x2`[4]
  17. `diatraicaycatnho_2x2`[4] → `diabanhpancakematongbo_2x2`[4] ⇒ `diabanhpancakehoanthien_2x2`[4]
  18. `latbanhpancake02_2x2`[4] → `diatraicay_2x2`[4] ⇒ `diatraicaypancake01_2x2`[4]
- **Lời giải (8 lần ghép, 39 trạng thái khả dĩ):**
  1. #1: kéo `binhxitdauan_1x2` lên `chaorankhongdau_2x2`
  2. #2: kéo `tobotbanhkep_2x2` lên `chaoranxitdau_2x2`
  3. #3: kéo `diatraicaycatnho_2x2` lên `diasu_2x2`
  4. #4: kéo `xenglatbanh_2x1` lên `chaoranbot01_2x2` — trả lại chaoranxitdau_2x2
  5. #7: kéo `batbotconnua_2x2` lên `chaoranxitdau_2x2`
  6. #8: kéo `xenglatbanh_2x1` lên `chaoranbot02_2x2`
  7. #18: kéo `latbanhpancake02_2x2` lên `diatraicay_2x2`
  8. #10: kéo `latbanhpancake02_2x2` lên `diatraicaypancake01_2x2`
  → còn 3 món lên bảng: `chaimatong_1x1`[1], `diabanhpancakehoaqua_2x2`[4], `latbo_1x1`[1] — 6/6 ô (khít)

## L82 · breakfastfam-b — "Coffee morning" (Breakfast Family)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 5x5:** `lohatcaphe_1x1`[1], `mayxaycaphemo_2x2`[4] (KHÓA), `cocinoxkemsua_1x1`[1], `taycamcafetrong_2x1`[2], `caynencaphe_1x1`[1], `mayphacaphe_3x3`[9] (KHÓA), `lycaphekemdia_1x1`[1], `lomutdau_1x1`[1]  → tổng 20 ô
- **Công thức (6/6 dùng được):**
  1. `lohatcaphe_1x1`[1] → `mayxaycaphemo_2x2`[4] ⇒ `batborcaphexay_1x1`[1]
  2. `batborcaphexay_1x1`[1] → `taycamcafetrong_2x1`[2] ⇒ `taycamdungcapheday_1x2`[2]
  3. `caynencaphe_1x1`[1] → `taycamdungcapheday_1x2`[2] ⇒ `taycamdungcaphenen_1x2`[2]
  4. `lycaphekemdia_1x1`[1] → `mayphacaphe_3x3`[9] ⇒ `mayphacaphecolykemdia_3x3`[9] (KHÓA)
  5. `taycamdungcaphenen_1x2`[2] → `mayphacaphecolykemdia_3x3`[9] ⇒ `lycapheespressokemdia_1x1`[1]
  6. `cocinoxkemsua_1x1`[1] → `lycapheespressokemdia_1x1`[1] ⇒ `lycaphelattekemdia_1x1`[1]
- **Lời giải (5 lần ghép, 10 trạng thái khả dĩ):**
  1. #1: kéo `lohatcaphe_1x1` lên `mayxaycaphemo_2x2`
  2. #2: kéo `batborcaphexay_1x1` lên `taycamcafetrong_2x1`
  3. #3: kéo `caynencaphe_1x1` lên `taycamdungcapheday_1x2`
  4. #4: kéo `lycaphekemdia_1x1` lên `mayphacaphe_3x3`
  5. #5: kéo `taycamdungcaphenen_1x2` lên `mayphacaphecolykemdia_3x3`
  → còn 3 món lên bảng: `cocinoxkemsua_1x1`[1], `lomutdau_1x1`[1], `lycapheespressokemdia_1x1`[1] — 3/6 ô (dư 3)

## L83 · breakfastfam-c — "American Breakfast" (Breakfast Family)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 6x6:** `obanhmisandwich01_2x2`[4], `daongan_1x2`[2] (dùng 1 lần), `maynuongbanhmi_2x2`[4] (KHÓA), `chaorankembep_2x2`[4] (KHÓA, dùng 2 lần), `haiquatrung_1x1`[1], `diabaconsong_2x1`[2], `camtuoi_1x1`[1], `mayvatnuoccam_2x2`[4], `diasucosancachuabi_3x3`[9]  → tổng 31 ô
- **Công thức (17/17 dùng được):**
  1. `daongan_1x2`[2] → `obanhmisandwich01_2x2`[4] ⇒ `hailatsandwich_2x2`[4]
  2. `hailatsandwich_2x2`[4] → `maynuongbanhmi_2x2`[4] ⇒ `hailatsandwichnuong_2x2`[4]
  3. `haiquatrung_1x1`[1] → `chaorankembep_2x2`[4] ⇒ `chaorankembep_2x2`[4] giữ lại + `haiquatrungopla_2x2`[4]
  4. `diabaconsong_2x1`[2] → `chaorankembep_2x2`[4] ⇒ `chaorankembep_2x2`[4] giữ lại + `diabaconchin_2x1`[2]
  5. `camtuoi_1x1`[1] → `mayvatnuoccam_2x2`[4] ⇒ `cocnuoccam_1x1`[1] + `cocnuoccam_1x1`[1]
  6. `hailatsandwichnuong_2x2`[4] → `diasucosancachuabi_3x3`[9] ⇒ `diabanhmi_3x3`[9]
  7. `haiquatrungopla_2x2`[4] → `diasucosancachuabi_3x3`[9] ⇒ `diatrungop_3x3`[9]
  8. `diabaconchin_2x1`[2] → `diasucosancachuabi_3x3`[9] ⇒ `diabacon_3x3`[9]
  9. `haiquatrungopla_2x2`[4] → `diabanhmi_3x3`[9] ⇒ `diabanhmitrung_3x3`[9]
  10. `diabaconchin_2x1`[2] → `diabanhmi_3x3`[9] ⇒ `diabanhmibacon_3x3`[9]
  11. `hailatsandwichnuong_2x2`[4] → `diatrungop_3x3`[9] ⇒ `diabanhmitrung_3x3`[9]
  12. `diabaconchin_2x1`[2] → `diatrungop_3x3`[9] ⇒ `diatrungbacon_3x3`[9]
  13. `hailatsandwichnuong_2x2`[4] → `diabacon_3x3`[9] ⇒ `diabanhmibacon_3x3`[9]
  14. `haiquatrungopla_2x2`[4] → `diabacon_3x3`[9] ⇒ `diatrungbacon_3x3`[9]
  15. `diabaconchin_2x1`[2] → `diabanhmitrung_3x3`[9] ⇒ `diadoansangkieumy_3x3`[9]
  16. `haiquatrungopla_2x2`[4] → `diabanhmibacon_3x3`[9] ⇒ `diadoansangkieumy_3x3`[9]
  17. `hailatsandwichnuong_2x2`[4] → `diatrungbacon_3x3`[9] ⇒ `diadoansangkieumy_3x3`[9]
- **Lời giải (8 lần ghép, 96 trạng thái khả dĩ):**
  1. #1: kéo `daongan_1x2` lên `obanhmisandwich01_2x2`
  2. #2: kéo `hailatsandwich_2x2` lên `maynuongbanhmi_2x2`
  3. #3: kéo `haiquatrung_1x1` lên `chaorankembep_2x2`
  4. #4: kéo `diabaconsong_2x1` lên `chaorankembep_2x2` — chaorankembep_2x2 hết lượt
  5. #5: kéo `camtuoi_1x1` lên `mayvatnuoccam_2x2`
  6. #6: kéo `hailatsandwichnuong_2x2` lên `diasucosancachuabi_3x3`
  7. #9: kéo `haiquatrungopla_2x2` lên `diabanhmi_3x3`
  8. #15: kéo `diabaconchin_2x1` lên `diabanhmitrung_3x3`
  → còn 3 món lên bảng: `cocnuoccam_1x1`[1], `cocnuoccam_1x1`[1], `diadoansangkieumy_3x3`[9] — 11/12 ô (dư 1)

## L84 · breakfastfam-d — "Ramen Bowl" (Breakfast Family)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x6:** `nhieuconghanhla_3x1`[3], `nuaquatrunglongdao_2x1`[2] (xoay 90°), `nuaquatrunglongdao_2x1`[2] (xoay 90°), `daobep_1x2`[2] (dùng 4 lần), `cuonthitheonuong_3x3`[9], `thanhnarutomaki_3x1`[3], `nhieumiengnammocnhi_2x2`[4]  → tổng 25 ô
- **Công thức (4/4 dùng được):**
  1. `daobep_1x2`[2] ⇄ `nhieuconghanhla_3x1`[3] ⇒ `hanhlathainho_1x1`[1] + `daobep_1x2`[2] giữ lại  _[daoBepNhat cat sushi Visual]_
  2. `daobep_1x2`[2] ⇄ `cuonthitheonuong_3x3`[9] ⇒ `miengthitheonuong_2x2`[4] + `miengthitheonuong_2x2`[4] + `daobep_1x2`[2] giữ lại  _[daoBepNhat cat sushi Visual]_
  3. `daobep_1x2`[2] ⇄ `thanhnarutomaki_3x1`[3] ⇒ `narutomaki_1x1`[1] + `narutomaki_1x1`[1] + `daobep_1x2`[2] giữ lại  _[daoBepNhat cat sushi Visual]_
  4. `daobep_1x2`[2] ⇄ `nhieumiengnammocnhi_2x2`[4] ⇒ `nammocnhithaisoi_1x1`[1] + `daobep_1x2`[2] giữ lại  _[daoBepNhat cat sushi Visual]_
- **Lời giải (4 lần ghép, 16 trạng thái khả dĩ):**
  1. #1: kéo `daobep_1x2` lên `nhieuconghanhla_3x1`
  2. #2: kéo `daobep_1x2` lên `cuonthitheonuong_3x3`
  3. #3: kéo `daobep_1x2` lên `thanhnarutomaki_3x1`
  4. #4: kéo `daobep_1x2` lên `nhieumiengnammocnhi_2x2` — daobep_1x2 hết lượt
  → còn 8 món lên bảng: `hanhlathainho_1x1`[1], `miengthitheonuong_2x2`[4], `miengthitheonuong_2x2`[4], `nammocnhithaisoi_1x1`[1], `narutomaki_1x1`[1], `narutomaki_1x1`[1], `nuaquatrunglongdao_2x1`[2], `nuaquatrunglongdao_2x1`[2] — 16/16 ô (khít)

## L85 · painting-a — "Art Picnic Set" (Painting)
- **Bảng:** 20 ô — Grid_1 4x3; Grid_2 3x2; Grid_3 1x2
- **Khay 6x6:** `cuonvaidungbut_3x2`[6], `nhieubutlong_1x2`[2], `hopdungbangmau_2x2`[4], `sovemong_3x2`[6], `khaynhuaphamauban_2x1`[2], `chainuocrua_1x2`[2], `hopkhanlau_1x1`[1], `butmuccaocap_1x2`[2], `hopdungbutcaocapmo_2x2`[4]  → tổng 29 ô
- **Công thức (4/4 dùng được):**
  1. `nhieubutlong_1x2`[2] → `cuonvaidungbut_3x2`[6] ⇒ `cuonvaidungbutcuon_1x2`[2]
  2. `chainuocrua_1x2`[2] → `khaynhuaphamauban_2x1`[2] ⇒ `khaynhuaphamaudonuoc_2x1`[2]
  3. `hopkhanlau_1x1`[1] → `khaynhuaphamaudonuoc_2x1`[2] ⇒ `khaynhuaphamausach_2x1`[2] + `khanlauban_1x1`[1] (rác)
  4. `butmuccaocap_1x2`[2] → `hopdungbutcaocapmo_2x2`[4] ⇒ `hopdungbutcaocap_1x2`[2]
- **Lời giải (3 lần ghép, 12 trạng thái khả dĩ):**
  1. #1: kéo `nhieubutlong_1x2` lên `cuonvaidungbut_3x2`
  2. #2: kéo `chainuocrua_1x2` lên `khaynhuaphamauban_2x1`
  3. #3: kéo `hopkhanlau_1x1` lên `khaynhuaphamaudonuoc_2x1` — khanlauban_1x1 → thùng rác
  → còn 6 món lên bảng: `butmuccaocap_1x2`[2], `cuonvaidungbutcuon_1x2`[2], `hopdungbangmau_2x2`[4], `hopdungbutcaocapmo_2x2`[4], `khaynhuaphamausach_2x1`[2], `sovemong_3x2`[6] — 20/20 ô (khít)

## L86 · painting-b — "Painting Corner" (Painting)
- **Bảng:** 9 ô — Grid_1 3x3
- **Khay 6x4:** `thunggiaohang_4x4`[16], `daorocgiay01_1x2`[2] (dùng 2 lần)  → tổng 18 ô
- **Công thức (83/83 dùng được):**
  1. `daorocgiay01_1x2`[2] → `thunggiaohang_4x4`[16] ⇒ `hopbutdadong_2x2`[4] + `sotranhchuatonet_3x3`[9] + `daorocgiay01_1x2`[2] giữ lại
  2. `daorocgiay01_1x2`[2] → `hopbutdadong_2x2`[4] ⇒ `butdaden_1x2`[2] + `butdavang_1x2`[2] + `butdanau_1x2`[2] + `butdahong_1x2`[2] + `butdatim_1x2`[2] + `butdaxanh_1x2`[2]
  3. `butdaden_1x2`[2] → `sotranhchuatonet_3x3`[9] ⇒ `sotranhchuatomau_3x3`[9]
  4. `butdavang_1x2`[2] → `sotranhchuatomau_3x3`[9] ⇒ `sotranhvang_3x3`[9]
  5. `butdanau_1x2`[2] → `sotranhchuatomau_3x3`[9] ⇒ `sotranhnau_3x3`[9]
  6. `butdahong_1x2`[2] → `sotranhchuatomau_3x3`[9] ⇒ `sotranhhong_3x3`[9]
  7. `butdatim_1x2`[2] → `sotranhchuatomau_3x3`[9] ⇒ `sotranhtim_3x3`[9]
  8. `butdaxanh_1x2`[2] → `sotranhchuatomau_3x3`[9] ⇒ `sotranhxanh_3x3`[9]
  9. `butdanau_1x2`[2] → `sotranhvang_3x3`[9] ⇒ `sotranhvangnau_3x3`[9]
  10. `butdahong_1x2`[2] → `sotranhvang_3x3`[9] ⇒ `sotranhvanghong_3x3`[9]
  11. `butdatim_1x2`[2] → `sotranhvang_3x3`[9] ⇒ `sotranhvangtim_3x3`[9]
  12. `butdaxanh_1x2`[2] → `sotranhvang_3x3`[9] ⇒ `sotranhvangxanh_3x3`[9]
  13. `butdavang_1x2`[2] → `sotranhnau_3x3`[9] ⇒ `sotranhvangnau_3x3`[9]
  14. `butdahong_1x2`[2] → `sotranhnau_3x3`[9] ⇒ `sotranhnauhong_3x3`[9]
  15. `butdatim_1x2`[2] → `sotranhnau_3x3`[9] ⇒ `sotranhnautim_3x3`[9]
  16. `butdaxanh_1x2`[2] → `sotranhnau_3x3`[9] ⇒ `sotranhnauxanh_3x3`[9]
  17. `butdavang_1x2`[2] → `sotranhhong_3x3`[9] ⇒ `sotranhvanghong_3x3`[9]
  18. `butdanau_1x2`[2] → `sotranhhong_3x3`[9] ⇒ `sotranhnauhong_3x3`[9]
  19. `butdatim_1x2`[2] → `sotranhhong_3x3`[9] ⇒ `sotranhhongtim_3x3`[9]
  20. `butdaxanh_1x2`[2] → `sotranhhong_3x3`[9] ⇒ `sotranhhongxanh_3x3`[9]
  21. `butdavang_1x2`[2] → `sotranhtim_3x3`[9] ⇒ `sotranhvangtim_3x3`[9]
  22. `butdanau_1x2`[2] → `sotranhtim_3x3`[9] ⇒ `sotranhnautim_3x3`[9]
  23. `butdahong_1x2`[2] → `sotranhtim_3x3`[9] ⇒ `sotranhhongtim_3x3`[9]
  24. `butdaxanh_1x2`[2] → `sotranhtim_3x3`[9] ⇒ `sotranhtimxanh_3x3`[9]
  25. `butdavang_1x2`[2] → `sotranhxanh_3x3`[9] ⇒ `sotranhvangxanh_3x3`[9]
  26. `butdanau_1x2`[2] → `sotranhxanh_3x3`[9] ⇒ `sotranhnauxanh_3x3`[9]
  27. `butdahong_1x2`[2] → `sotranhxanh_3x3`[9] ⇒ `sotranhhongxanh_3x3`[9]
  28. `butdatim_1x2`[2] → `sotranhxanh_3x3`[9] ⇒ `sotranhtimxanh_3x3`[9]
  29. `butdahong_1x2`[2] → `sotranhvangnau_3x3`[9] ⇒ `sotranhvangnauhong_3x3`[9]
  30. `butdatim_1x2`[2] → `sotranhvangnau_3x3`[9] ⇒ `sotranhvangnautim_3x3`[9]
  31. `butdaxanh_1x2`[2] → `sotranhvangnau_3x3`[9] ⇒ `sotranhvangnauxanh_3x3`[9]
  32. `butdanau_1x2`[2] → `sotranhvanghong_3x3`[9] ⇒ `sotranhvangnauhong_3x3`[9]
  33. `butdatim_1x2`[2] → `sotranhvanghong_3x3`[9] ⇒ `sotranhvanghongtim_3x3`[9]
  34. `butdaxanh_1x2`[2] → `sotranhvanghong_3x3`[9] ⇒ `sotranhvanghongxanh_3x3`[9]
  35. `butdanau_1x2`[2] → `sotranhvangtim_3x3`[9] ⇒ `sotranhvangnautim_3x3`[9]
  36. `butdahong_1x2`[2] → `sotranhvangtim_3x3`[9] ⇒ `sotranhvanghongtim_3x3`[9]
  37. `butdaxanh_1x2`[2] → `sotranhvangtim_3x3`[9] ⇒ `sotranhvangtimxanh_3x3`[9]
  38. `butdanau_1x2`[2] → `sotranhvangxanh_3x3`[9] ⇒ `sotranhvangnauxanh_3x3`[9]
  39. `butdahong_1x2`[2] → `sotranhvangxanh_3x3`[9] ⇒ `sotranhvanghongxanh_3x3`[9]
  40. `butdatim_1x2`[2] → `sotranhvangxanh_3x3`[9] ⇒ `sotranhvangtimxanh_3x3`[9]
  41. `butdavang_1x2`[2] → `sotranhnauhong_3x3`[9] ⇒ `sotranhvangnauhong_3x3`[9]
  42. `butdatim_1x2`[2] → `sotranhnauhong_3x3`[9] ⇒ `sotranhnauhongtim_3x3`[9]
  43. `butdaxanh_1x2`[2] → `sotranhnauhong_3x3`[9] ⇒ `sotranhnauhongxanh_3x3`[9]
  44. `butdavang_1x2`[2] → `sotranhnautim_3x3`[9] ⇒ `sotranhvangnautim_3x3`[9]
  45. `butdahong_1x2`[2] → `sotranhnautim_3x3`[9] ⇒ `sotranhnauhongtim_3x3`[9]
  46. `butdaxanh_1x2`[2] → `sotranhnautim_3x3`[9] ⇒ `sotranhnautimxanh_3x3`[9]
  47. `butdavang_1x2`[2] → `sotranhnauxanh_3x3`[9] ⇒ `sotranhvangnauxanh_3x3`[9]
  48. `butdahong_1x2`[2] → `sotranhnauxanh_3x3`[9] ⇒ `sotranhnauhongxanh_3x3`[9]
  49. `butdatim_1x2`[2] → `sotranhnauxanh_3x3`[9] ⇒ `sotranhnautimxanh_3x3`[9]
  50. `butdavang_1x2`[2] → `sotranhhongtim_3x3`[9] ⇒ `sotranhvanghongtim_3x3`[9]
  51. `butdanau_1x2`[2] → `sotranhhongtim_3x3`[9] ⇒ `sotranhnauhongtim_3x3`[9]
  52. `butdaxanh_1x2`[2] → `sotranhhongtim_3x3`[9] ⇒ `sotranhhongtimxanh_3x3`[9]
  53. `butdavang_1x2`[2] → `sotranhhongxanh_3x3`[9] ⇒ `sotranhvanghongxanh_3x3`[9]
  54. `butdanau_1x2`[2] → `sotranhhongxanh_3x3`[9] ⇒ `sotranhnauhongxanh_3x3`[9]
  55. `butdatim_1x2`[2] → `sotranhhongxanh_3x3`[9] ⇒ `sotranhhongtimxanh_3x3`[9]
  56. `butdavang_1x2`[2] → `sotranhtimxanh_3x3`[9] ⇒ `sotranhvangtimxanh_3x3`[9]
  57. `butdanau_1x2`[2] → `sotranhtimxanh_3x3`[9] ⇒ `sotranhnautimxanh_3x3`[9]
  58. `butdahong_1x2`[2] → `sotranhtimxanh_3x3`[9] ⇒ `sotranhhongtimxanh_3x3`[9]
  59. `butdatim_1x2`[2] → `sotranhvangnauhong_3x3`[9] ⇒ `sotranhvangnauhongtim_3x3`[9]
  60. `butdaxanh_1x2`[2] → `sotranhvangnauhong_3x3`[9] ⇒ `sotranhvangnauhongxanh_3x3`[9]
  61. `butdahong_1x2`[2] → `sotranhvangnautim_3x3`[9] ⇒ `sotranhvangnauhongtim_3x3`[9]
  62. `butdaxanh_1x2`[2] → `sotranhvangnautim_3x3`[9] ⇒ `sotranhvangnautimxanh_3x3`[9]
  63. `butdahong_1x2`[2] → `sotranhvangnauxanh_3x3`[9] ⇒ `sotranhvangnauhongxanh_3x3`[9]
  64. `butdatim_1x2`[2] → `sotranhvangnauxanh_3x3`[9] ⇒ `sotranhvangnautimxanh_3x3`[9]
  65. `butdanau_1x2`[2] → `sotranhvanghongtim_3x3`[9] ⇒ `sotranhvangnauhongtim_3x3`[9]
  66. `butdaxanh_1x2`[2] → `sotranhvanghongtim_3x3`[9] ⇒ `sotranhvanghongtimxanh_3x3`[9]
  67. `butdanau_1x2`[2] → `sotranhvanghongxanh_3x3`[9] ⇒ `sotranhvangnauhongxanh_3x3`[9]
  68. `butdatim_1x2`[2] → `sotranhvanghongxanh_3x3`[9] ⇒ `sotranhvanghongtimxanh_3x3`[9]
  69. `butdanau_1x2`[2] → `sotranhvangtimxanh_3x3`[9] ⇒ `sotranhvangnautimxanh_3x3`[9]
  70. `butdahong_1x2`[2] → `sotranhvangtimxanh_3x3`[9] ⇒ `sotranhvanghongtimxanh_3x3`[9]
  71. `butdavang_1x2`[2] → `sotranhnauhongtim_3x3`[9] ⇒ `sotranhvangnauhongtim_3x3`[9]
  72. `butdaxanh_1x2`[2] → `sotranhnauhongtim_3x3`[9] ⇒ `sotranhnauhongtimxanh_3x3`[9]
  73. `butdavang_1x2`[2] → `sotranhnauhongxanh_3x3`[9] ⇒ `sotranhvangnauhongxanh_3x3`[9]
  74. `butdatim_1x2`[2] → `sotranhnauhongxanh_3x3`[9] ⇒ `sotranhnauhongtimxanh_3x3`[9]
  75. `butdavang_1x2`[2] → `sotranhnautimxanh_3x3`[9] ⇒ `sotranhvangnautimxanh_3x3`[9]
  76. `butdahong_1x2`[2] → `sotranhnautimxanh_3x3`[9] ⇒ `sotranhnauhongtimxanh_3x3`[9]
  77. `butdavang_1x2`[2] → `sotranhhongtimxanh_3x3`[9] ⇒ `sotranhvanghongtimxanh_3x3`[9]
  78. `butdanau_1x2`[2] → `sotranhhongtimxanh_3x3`[9] ⇒ `sotranhnauhongtimxanh_3x3`[9]
  79. `butdaxanh_1x2`[2] → `sotranhvangnauhongtim_3x3`[9] ⇒ `sotranhconmeongutrongvali_3x3`[9]
  80. `butdatim_1x2`[2] → `sotranhvangnauhongxanh_3x3`[9] ⇒ `sotranhconmeongutrongvali_3x3`[9]
  81. `butdahong_1x2`[2] → `sotranhvangnautimxanh_3x3`[9] ⇒ `sotranhconmeongutrongvali_3x3`[9]
  82. `butdanau_1x2`[2] → `sotranhvanghongtimxanh_3x3`[9] ⇒ `sotranhconmeongutrongvali_3x3`[9]
  83. `butdavang_1x2`[2] → `sotranhnauhongtimxanh_3x3`[9] ⇒ `sotranhconmeongutrongvali_3x3`[9]
- **Khi thắng:** `sotranhconmeongutrongvali_3x3` → None
- **Lời giải (8 lần ghép, 329 trạng thái khả dĩ):**
  1. #1: kéo `daorocgiay01_1x2` lên `thunggiaohang_4x4`
  2. #2: kéo `daorocgiay01_1x2` lên `hopbutdadong_2x2`
  3. #3: kéo `butdaden_1x2` lên `sotranhchuatonet_3x3`
  4. #4: kéo `butdavang_1x2` lên `sotranhchuatomau_3x3`
  5. #9: kéo `butdanau_1x2` lên `sotranhvang_3x3`
  6. #29: kéo `butdahong_1x2` lên `sotranhvangnau_3x3`
  7. #59: kéo `butdatim_1x2` lên `sotranhvangnauhong_3x3`
  8. #79: kéo `butdaxanh_1x2` lên `sotranhvangnauhongtim_3x3`
  → còn 1 món lên bảng: `sotranhconmeongutrongvali_3x3`[9] — 9/9 ô (khít)

## L87 · painting-c — "Little Artist" (Painting)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 5x4:** `buchinhadamchuacomaucamxanhtim_3x2`[6], `tuypmauvang_1x2`[2], `tuypmauxanhduong_1x2`[2], `bangphamauhaichomaudomotmauxanh_2x2`[4], `butlong_1x2`[2], `butlong_1x2`[2], `butlong_1x2`[2]  → tổng 20 ô
- **Công thức (19/19 dùng được):**
  1. `tuypmauvang_1x2`[2] → `bangphamauhaichomaudomotmauxanh_2x2`[4] ⇒ `bangphamaucam_2x2`[4]
  2. `tuypmauxanhduong_1x2`[2] → `bangphamauhaichomaudomotmauxanh_2x2`[4] ⇒ `bangphamautim_2x2`[4]
  3. `tuypmauvang_1x2`[2] → `bangphamautim_2x2`[4] ⇒ `bangphamaudaydu_2x2`[4]
  4. `tuypmauxanhduong_1x2`[2] → `bangphamaucam_2x2`[4] ⇒ `bangphamaudaydu_2x2`[4]
  5. `butlong_1x2`[2] → `bangphamaudaydu_2x2`[4] ⇒ `butlongmautim_2x1`[2] + `bangphamaudaydu_2x2`[4] giữ lại
  6. `butlong_1x2`[2] → `bangphamaudaydu_2x2`[4] ⇒ `butlongmauxanhla_2x1`[2] + `bangphamaudaydu_2x2`[4] giữ lại
  7. `butlong_1x2`[2] → `bangphamaudaydu_2x2`[4] ⇒ `butlongmaucam_2x1`[2]
  8. `butlongmautim_2x1`[2] → `buchinhadamchuacomaucamxanhtim_3x2`[6] ⇒ `buctranhmautim_3x2`[6]
  9. `butlongmauxanhla_2x1`[2] → `buchinhadamchuacomaucamxanhtim_3x2`[6] ⇒ `buctranhmauxanhla_3x2`[6]
  10. `butlongmaucam_2x1`[2] → `buchinhadamchuacomaucamxanhtim_3x2`[6] ⇒ `buctranhmaucam_3x2`[6]
  11. `butlongmauxanhla_2x1`[2] → `buctranhmautim_3x2`[6] ⇒ `buctranhmautimxanh_3x2`[6]
  12. `butlongmaucam_2x1`[2] → `buctranhmautim_3x2`[6] ⇒ `buctranhmautimcam_3x2`[6]
  13. `butlongmautim_2x1`[2] → `buctranhmauxanhla_3x2`[6] ⇒ `buctranhmautimxanh_3x2`[6]
  14. `butlongmaucam_2x1`[2] → `buctranhmauxanhla_3x2`[6] ⇒ `buctranhmauxanhcam_3x2`[6]
  15. `butlongmautim_2x1`[2] → `buctranhmaucam_3x2`[6] ⇒ `buctranhmautimcam_3x2`[6]
  16. `butlongmauxanhla_2x1`[2] → `buctranhmaucam_3x2`[6] ⇒ `buctranhmauxanhcam_3x2`[6]
  17. `butlongmaucam_2x1`[2] → `buctranhmautimxanh_3x2`[6] ⇒ `buctranhhoanthienadam_3x2`[6]
  18. `butlongmauxanhla_2x1`[2] → `buctranhmautimcam_3x2`[6] ⇒ `buctranhhoanthienadam_3x2`[6]
  19. `butlongmautim_2x1`[2] → `buctranhmauxanhcam_3x2`[6] ⇒ `buctranhhoanthienadam_3x2`[6]
- **Lời giải (8 lần ghép, 135 trạng thái khả dĩ):**
  1. #1: kéo `tuypmauvang_1x2` lên `bangphamauhaichomaudomotmauxanh_2x2`
  2. #4: kéo `tuypmauxanhduong_1x2` lên `bangphamaucam_2x2`
  3. #5: kéo `butlong_1x2` lên `bangphamaudaydu_2x2`
  4. #6: kéo `butlong_1x2` lên `bangphamaudaydu_2x2`
  5. #7: kéo `butlong_1x2` lên `bangphamaudaydu_2x2`
  6. #8: kéo `butlongmautim_2x1` lên `buchinhadamchuacomaucamxanhtim_3x2`
  7. #11: kéo `butlongmauxanhla_2x1` lên `buctranhmautim_3x2`
  8. #17: kéo `butlongmaucam_2x1` lên `buctranhmautimxanh_3x2`
  → còn 1 món lên bảng: `buctranhhoanthienadam_3x2`[6] — 6/6 ô (khít)

## L88 · painting-d — "Dreamy Gallery" (Painting)
- **Bảng:** 6 ô — Grid_1 2x3
- **Khay 5x5:** `butcove_1x2`[2] (dùng 3 lần), `butchi01_2x1`[2] (dùng 2 lần), `cuctay_1x1`[1], `daorocgiay01_1x2`[2], `tuidunggiaya0_2x3`[6], `bangcomau_2x2`[4] (dùng 3 lần), `cocnuocruasach_2x2`[4]  → tổng 21 ô
- **Công thức (24/24 dùng được):**
  1. `daorocgiay01_1x2`[2] → `tuidunggiaya0_2x3`[6] ⇒ `giayvetrang_2x3`[6]
  2. `butchi01_2x1`[2] → `giayvetrang_2x3`[6] ⇒ `bucvesketchsai_2x3`[6] + `butchi01_2x1`[2] giữ lại
  3. `cuctay_1x1`[1] → `bucvesketchsai_2x3`[6] ⇒ `bucvesketchxoasai_2x3`[6]
  4. `butchi01_2x1`[2] → `bucvesketchxoasai_2x3`[6] ⇒ `bucvemeowwithapearlearringsketch_2x3`[6] + `butchi01_2x1`[2] giữ lại
  5. `butcove_1x2`[2] → `bangcomau_2x2`[4] ⇒ `bangcomau_2x2`[4] giữ lại + `butcovemauxanhduong_1x2`[2]
  6. `butcove_1x2`[2] → `bangcomau_2x2`[4] ⇒ `bangcomau_2x2`[4] giữ lại + `butcovemautrang_1x2`[2]
  7. `butcove_1x2`[2] → `bangcomau_2x2`[4] ⇒ `bangcomau_2x2`[4] giữ lại + `butcovemauvang_1x2`[2]
  8. `butcovemauxanhduong_1x2`[2] → `bucvemeowwithapearlearringsketch_2x3`[6] ⇒ `bucvexanhduong_2x3`[6] + `butcovemauxanhduongdave_1x2`[2]
  9. `butcovemautrang_1x2`[2] → `bucvemeowwithapearlearringsketch_2x3`[6] ⇒ `bucvetrang_2x3`[6] + `butcovemautrangdave_1x2`[2]
  10. `butcovemauvang_1x2`[2] → `bucvemeowwithapearlearringsketch_2x3`[6] ⇒ `bucvevang_2x3`[6] + `butcovemauvangdave_1x2`[2]
  11. `butcovemautrang_1x2`[2] → `bucvexanhduong_2x3`[6] ⇒ `bucvexanhtrang_2x3`[6] + `butcovemautrangdave_1x2`[2]
  12. `butcovemauvang_1x2`[2] → `bucvexanhduong_2x3`[6] ⇒ `bucvexanhvang_2x3`[6] + `butcovemauvangdave_1x2`[2]
  13. `butcovemauxanhduong_1x2`[2] → `bucvetrang_2x3`[6] ⇒ `bucvexanhtrang_2x3`[6] + `butcovemauxanhduongdave_1x2`[2]
  14. `butcovemauvang_1x2`[2] → `bucvetrang_2x3`[6] ⇒ `bucvetrangvang_2x3`[6] + `butcovemauvangdave_1x2`[2]
  15. `butcovemauxanhduong_1x2`[2] → `bucvevang_2x3`[6] ⇒ `bucvexanhvang_2x3`[6] + `butcovemauxanhduongdave_1x2`[2]
  16. `butcovemautrang_1x2`[2] → `bucvevang_2x3`[6] ⇒ `bucvetrangvang_2x3`[6] + `butcovemautrangdave_1x2`[2]
  17. `butcovemauvang_1x2`[2] → `bucvexanhtrang_2x3`[6] ⇒ `bucvemeowwithapearlearring_2x3`[6]
  18. `butcovemautrang_1x2`[2] → `bucvexanhvang_2x3`[6] ⇒ `bucvemeowwithapearlearring_2x3`[6] + `butcovemautrangdave_1x2`[2]
  19. `butcovemauxanhduong_1x2`[2] → `bucvetrangvang_2x3`[6] ⇒ `bucvemeowwithapearlearring_2x3`[6] + `butcovemauxanhduongdave_1x2`[2]
  20. `butcovemauxanhduongdave_1x2`[2] → `cocnuocruasach_2x2`[4] ⇒ `cocnuocruaban_2x2`[4] (dùng 1 lần) + `butcove_1x2`[2]
  21. `butcovemauxanhduongdave_1x2`[2] → `cocnuocruaban_2x2`[4] ⇒ `cocnuocruaban_2x2`[4] giữ lại + `butcove_1x2`[2]
  22. `butcovemautrangdave_1x2`[2] → `cocnuocruasach_2x2`[4] ⇒ `cocnuocruaban_2x2`[4] + `butcove_1x2`[2]
  23. `butcovemautrangdave_1x2`[2] → `cocnuocruaban_2x2`[4] ⇒ `cocnuocruaban_2x2`[4] giữ lại + `butcove_1x2`[2]
  24. `butcovemauvangdave_1x2`[2] → `cocnuocruasach_2x2`[4] ⇒ `cocnuocruaban_2x2`[4] + `butcove_1x2`[2]
- **Lời giải (12 lần ghép, 63 trạng thái khả dĩ):**
  1. #1: kéo `daorocgiay01_1x2` lên `tuidunggiaya0_2x3`
  2. #2: kéo `butchi01_2x1` lên `giayvetrang_2x3`
  3. #3: kéo `cuctay_1x1` lên `bucvesketchsai_2x3`
  4. #4: kéo `butchi01_2x1` lên `bucvesketchxoasai_2x3` — butchi01_2x1 hết lượt
  5. #5: kéo `butcove_1x2` lên `bangcomau_2x2`
  6. #8: kéo `butcovemauxanhduong_1x2` lên `bucvemeowwithapearlearringsketch_2x3`
  7. #20: kéo `butcovemauxanhduongdave_1x2` lên `cocnuocruasach_2x2`
  8. #6: kéo `butcove_1x2` lên `bangcomau_2x2`
  9. #11: kéo `butcovemautrang_1x2` lên `bucvexanhduong_2x3`
  10. #23: kéo `butcovemautrangdave_1x2` lên `cocnuocruaban_2x2` — cocnuocruaban_2x2 hết lượt
  11. #7: kéo `butcove_1x2` lên `bangcomau_2x2` — bangcomau_2x2 hết lượt
  12. #17: kéo `butcovemauvang_1x2` lên `bucvexanhtrang_2x3`
  → còn 1 món lên bảng: `bucvemeowwithapearlearring_2x3`[6] — 6/6 ô (khít)

## L89 · desk-a — "Cozy Study" (Desk Decor)
- **Bảng:** 18 ô — Grid_1 6x3 (bàn học gỗ)
- **Khay 7x6:** `quyensachmo_3x2`, `tagdanhdau_1x2`, `quyenlichdeban_2x2`, `butdanhdaudo_1x2`, `hopdiem_1x1`, `nenthom04_1x1`, `hopkinhkhongnapmo_2x1`, `kinhdocsachchuagap_2x2`, `hopdungdungcuhoctap_2x1`, `tuongdeban_1x1`, `bongden_1x1`, `denbantat_1x2`, `binhtuoinho_1x1`, `chausendakho_1x1`, `cuctaymeo_1x1`
- **Công thức (6 ghép, Level 76 Chương 13, 2026-12-17):**
  1. `tagdanhdau_1x2` → `quyensachmo_3x2` ⇒ `quyensachdong_2x2`
  2. `hopdiem_1x1` → `nenthom04_1x1` ⇒ `nenthom04thap_1x1`
  3. `kinhdocsachchuagap_2x2` → `hopkinhkhongnapmo_2x1` ⇒ `hopkinhdocsachmo_2x1`
  4. `butdanhdaudo_1x2` → `quyenlichdeban_2x2` ⇒ `quuyenlichdanhdaudo_2x2`
  5. `bongden_1x1` → `denbantat_1x2` ⇒ `denbansang_1x2` (mới)
  6. `binhtuoinho_1x1` → `chausendakho_1x1` ⇒ `chausendatuoi_1x1` (mới)
- **Lời giải (6 lần ghép, 15 bước)**
  → 9 món lên bảng: `quyensachdong_2x2`, `quuyenlichdanhdaudo_2x2`, `hopkinhdocsachmo_2x1`, `hopdungdungcuhoctap_2x1`, `denbansang_1x2`, `nenthom04thap_1x1`, `chausendatuoi_1x1`, `tuongdeban_1x1`, `cuctaymeo_1x1` — 18/18 ô (khít)

## L90 · desk-b — "Sweet Corner" (Study Desk)
- **Bảng:** 20 ô — Grid_1 5x4 (bàn tròn trên thảm)
- **Khay 7x5:** `balokhoa_4x3`, `chiakhoa_2x1`, `donghohetpin_2x1`, `pin_1x1`, `stickergau_1x1`, `binhcapheden_2x2`, `cocsukemde_1x1`, `lodungbuttrong_1x1`, `goibanhquymo_2x2`, `diasu_2x1`
- **Công thức (6 ghép + rác, Level 75 Chương 13, 2026-12-17):**
  1. `chiakhoa_2x1` → `balokhoa_4x3` ⇒ `quyenvotrong_3x2` + `hopbutvai_1x2` + `quyensonhap_1x2` + `chongsach_2x2` + `nambutthuocke_1x2`
  2. `stickergau_1x1` → `quyenvotrong_3x2` ⇒ `quyenvomo_3x2`
  3. `nambutthuocke_1x2` → `lodungbuttrong_1x1` ⇒ `lodungbut_1x1`
  4. `binhcapheden_2x2` → `cocsukemde_1x1` ⇒ `coccaphekemde_1x1`
  5. `goibanhquymo_2x2` → `diasu_2x1` ⇒ `diabanhquy_2x1` + `vogoibanh_1x1` (rác)
  6. `pin_1x1` → `donghohetpin_2x1` ⇒ `donghodientu_2x1`
- **Lời giải (6 lần ghép + 1 rác, 15 bước)**
  → 8 món lên bảng: `quyenvomo_3x2`, `hopbutvai_1x2`, `donghodientu_2x1`, `coccaphekemde_1x1`, `lodungbut_1x1`, `diabanhquy_2x1`, `quyensonhap_1x2`, `chongsach_2x2` — 20/20 ô (khít)

## L91 · desk-c — "Calm Workspace" (Desk Decor)
- **Bảng:** 12 ô — Grid_1 4x3 (bàn gỗ nhỏ)
- **Khay 6x5:** `laptopdong_2x2`, `giadelaptop_2x2`, `loamarshall_2x1`, `phichcam_1x1`, `lothuytinh_1x1`, `canuoc_1x1`, `bohoatulipvang_1x2`, `khungtranhtrongdeban_1x1`, `bucanhgiadinh_1x1`, `sogiaynote_1x1`, `banditchuot_1x2`, `chuotmaytinh_1x1`, `hoptainghemo_1x1`, `haibentainghe_1x1`
- **Công thức (7 ghép, Level 77 Chương 13, 2026-12-17):**
  1. `laptopdong_2x2` → `giadelaptop_2x2` ⇒ `laptopdentrengia_2x2`
  2. `phichcam_1x1` → `loamarshall_2x1` ⇒ `loaphatnhac_2x1` (mới)
  3. `canuoc_1x1` → `lothuytinh_1x1` ⇒ `lonuoc_1x1` (mới)
  4. `bohoatulipvang_1x2` → `lonuoc_1x1` ⇒ `lohoatulip_1x1`
  5. `bucanhgiadinh_1x1` → `khungtranhtrongdeban_1x1` ⇒ `khungtranhdeban_1x1`
  6. `chuotmaytinh_1x1` → `banditchuot_1x2` ⇒ `chuotkempad_1x2` (mới)
  7. `haibentainghe_1x1` → `hoptainghemo_1x1` ⇒ `hoptainghedong_1x1`
- **Lời giải (7 lần ghép, 14 bước)**
  → 7 món lên bảng: `laptopdentrengia_2x2`, `loaphatnhac_2x1`, `chuotkempad_1x2`, `lohoatulip_1x1`, `khungtranhdeban_1x1`, `sogiaynote_1x1`, `hoptainghedong_1x1` — 12/12 ô (khít)

## L92 · desk-d — "Gaming Time" (Desk Decor)
- **Bảng:** 10 ô — Grid_1 2x2; Grid_2 1x2; Grid_3 2x1; Grid_4 2x1
- **Khay 5x5:** `banphimcochuaganphim_2x1`[2], `nhieunutphimco_1x1`[1], `giatreotainghetrong_1x1`[1], `tainghe_2x2`[4], `giasacmgasafe_1x1`[1], `dienthoaipinyeu_1x2`[2], `caidemketay_2x1`[2], `docksacmaychoigametrong_2x1`[2], `manmaychoigamecamtay_1x1`[1], `haitaycammaychoigame_1x2`[2], `tachmatchalatte_1x1`[1]  → tổng 19 ô
- **Công thức (5/5 dùng được):**
  1. `nhieunutphimco_1x1`[1] → `banphimcochuaganphim_2x1`[2] ⇒ `banphimco_2x1`[2]
  2. `tainghe_2x2`[4] → `giatreotainghetrong_1x1`[1] ⇒ `giatreotainghe_2x1`[2]
  3. `dienthoaipinyeu_1x2`[2] → `giasacmgasafe_1x1`[1] ⇒ `giasacdienthoai_1x1`[1]
  4. `haitaycammaychoigame_1x2`[2] → `manmaychoigamecamtay_1x1`[1] ⇒ `maychoigamecamtay_2x1`[2]
  5. `maychoigamecamtay_2x1`[2] → `docksacmaychoigametrong_2x1`[2] ⇒ `docksacmaychoigame_2x1`[2]
- **Lời giải (5 lần ghép, 24 trạng thái khả dĩ):**
  1. #1: kéo `nhieunutphimco_1x1` lên `banphimcochuaganphim_2x1`
  2. #2: kéo `tainghe_2x2` lên `giatreotainghetrong_1x1`
  3. #3: kéo `dienthoaipinyeu_1x2` lên `giasacmgasafe_1x1`
  4. #4: kéo `haitaycammaychoigame_1x2` lên `manmaychoigamecamtay_1x1`
  5. #5: kéo `maychoigamecamtay_2x1` lên `docksacmaychoigametrong_2x1`
  → còn 6 món lên bảng: `banphimco_2x1`[2], `caidemketay_2x1`[2], `docksacmaychoigame_2x1`[2], `giasacdienthoai_1x1`[1], `giatreotainghe_2x1`[2], `tachmatchalatte_1x1`[1] — 10/10 ô (khít)

## L93 · garden-a — "Little Garden" (Garden)
- _Level 86, thiết kế lại 2026-12-18 (bỏ thùng giấy đồ trồng cây, tránh trùng Herb Planter)_
- **Bảng:** 12 ô — Grid_1 4x3 (sân cỏ viền đá)
- **Khay 6x4:** `hotrong_2x2`, `cocbunhin_1x2`, `loididat_1x2`, `hangraongan_2x1`, `xonuoc_1x1`, `lasung_1x1`, `conech_1x1`, `aokhoacva_1x1`, `murom_1x1`, `baosoi_1x1`, `chulungnome_1x1`, `chauhoacuc_1x1`  → tổng 18 ô
- **Công thức (6/6 dùng được, 6 lần ghép):**
  1. `xonuoc_1x1` → `hotrong_2x2` ⇒ `honuoc_2x2`
  2. `lasung_1x1` → `honuoc_2x2` ⇒ `holasung_2x2`
  3. `conech_1x1` → `holasung_2x2` ⇒ `hocoech_2x2`
  4. `aokhoacva_1x1` → `cocbunhin_1x2` ⇒ `bunhinmacao_1x2`
  5. `murom_1x1` → `bunhinmacao_1x2` ⇒ `bunhin_1x2`
  6. `baosoi_1x1` → `loididat_1x2` ⇒ `loisoi_1x2`
- **Lời giải (6 lần ghép, 12 bước):** xem `Tools/solutions/sol_093.txt`
  → 6 món lên bảng: hồ có ếch (4), bù nhìn (2), lối sỏi (2), hàng rào (2), gnome, chậu cúc — 12/12 ô (khít)

## L94 · garden-b — "Blooming Corner" (Garden)
- _Level 85, thiết kế lại 2026-12-18 (bản cũ không cần ghép lần nào)_
- **Bảng:** 16 ô — Grid_1 4x4 (sàn gỗ hiên vườn)
- **Khay 6x5:** `buicayram_2x2`, `bangotron_2x2`, `chauhoaheo_1x2`, `bonhoaheo_2x1`, `khaytra_2x1`, `ghebang_2x1`, `binhtuoi_1x1` (dùng 2 lần), `keotia_1x1` (dùng 1 lần), `goinem_1x1`, `denlongvuon_1x1`, `conmeo_1x1`, `ghedaugo_1x1`  → tổng 22 ô
- **Công thức (5/5 dùng được, 5 lần ghép):**
  1. `binhtuoi_1x1` → `chauhoaheo_1x2` ⇒ `chauhoatuoi_1x2` + bình giữ lại
  2. `binhtuoi_1x1` → `bonhoaheo_2x1` ⇒ `bonhoano_2x1` + bình (hết lượt)
  3. `keotia_1x1` → `buicayram_2x2` ⇒ `buicaytiagon_2x2` (hình L 3 ô: 0,0 1,0 0,1) + kéo (hết lượt)
  4. `khaytra_2x1` → `bangotron_2x2` ⇒ `bantra_2x2`
  5. `goinem_1x1` → `ghebang_2x1` ⇒ `ghebangcogoi_2x1`
- **Lời giải (5 lần ghép, 13 bước):** xem `Tools/solutions/sol_094.txt`
  → 8 món lên bảng: bụi L (3), bàn trà (4), chậu hoa (2), bồn hoa (2), ghế băng (2), đèn, mèo, ghế đẩu — 16/16 ô (khít)

## L95 · garden-c — "Garden Time" (Garden)
- _Level 87, thiết kế lại 2026-12-18 (giờ thu hoạch vào giỏ mây)_
- **Bảng:** 15 ô — Grid_1 5x3 (giỏ mây thu hoạch)
- **Khay 7x5:** `luongcarot_2x2`, `luongcucai_2x2`, `quabingo_2x2`, `cayhuongduong_1x3`, `daycachua_1x2`, `giandauque_1x2`, `rotretrong_2x1`, `gangtay_1x1` (dùng 2 lần), `keohai_1x1` (dùng 3 lần), `soidaybuoc_1x1`, `binhtuoinho_1x1`, `mulamvuon_1x1`, `hophatgiong_1x1`  → tổng 27 ô
- **Công thức (8/8 dùng được, 8 lần ghép):**
  1. `gangtay_1x1` → `luongcarot_2x2` ⇒ `bocarot_2x1` + găng giữ lại
  2. `gangtay_1x1` → `luongcucai_2x2` ⇒ `bocucai_2x1` + găng (hết lượt)
  3. `keohai_1x1` → `daycachua_1x2` ⇒ `chumcachua_1x1` + kéo giữ lại
  4. `keohai_1x1` → `giandauque_1x2` ⇒ `namdauque_1x1` + kéo giữ lại
  5. `keohai_1x1` → `cayhuongduong_1x3` ⇒ `bohuongduong_1x2` + kéo (hết lượt)
  6. `chumcachua_1x1` → `rotretrong_2x1` ⇒ `rocachua_2x1`
  7. `namdauque_1x1` → `rocachua_2x1` ⇒ `rorauday_2x1`
  8. `soidaybuoc_1x1` → `bocucai_2x1` ⇒ `bocucaibuocno_2x1`
- **Lời giải (8 lần ghép, 16 bước):** xem `Tools/solutions/sol_095.txt`
  → 8 món lên bảng: bó cà rốt, bó củ cải buộc nơ, rổ rau đầy (2 ô mỗi món), bó hướng dương (2), bí ngô (4), bình tưới, mũ, hộp hạt — 15/15 ô (khít)

## L96 · garden-d — "Flower Stand" (Garden)
- _Level 88, thiết kế lại 2026-12-18 (sạp hoa: cắt, gói, cắm lọ, kết vòng; bỏ chuỗi gieo trồng cũ)_
- **Bảng:** 15 ô — Grid_1 5x1 (kệ trên xe hoa); Grid_2 5x2 (thùng dưới)
- **Khay 7x5:** `giaygoikraft_2x2`, `vongmaytrong_2x2`, `bohongcanhdai_1x3`, `botulipcanhdai_1x3`, `xokemtrong_1x2`, `lothuytinhtrong_1x2`, `giohoatucau_2x1`, `keocathoa_1x1` (dùng 2 lần), `binhnuoc_1x1` (dùng 2 lần), `cuonruybang_1x1`, `canhcamchuong_1x1`, `namhoakho_1x1`, `chausenda_1x1`, `chauxuongrong_1x1`, `chaulannho_1x1`  → tổng 28 ô
- **Công thức (9/9 dùng được, 9 lần ghép):**
  1. `keocathoa_1x1` → `bohongcanhdai_1x3` ⇒ `hongcatgon_1x2` + kéo giữ lại
  2. `keocathoa_1x1` → `botulipcanhdai_1x3` ⇒ `tulipcatgon_1x2` + kéo (hết lượt)
  3. `hongcatgon_1x2` → `giaygoikraft_2x2` ⇒ `bohonggoigiay_1x2`
  4. `cuonruybang_1x1` → `bohonggoigiay_1x2` ⇒ `bohongthatno_1x2`
  5. `binhnuoc_1x1` → `xokemtrong_1x2` ⇒ `xoconuoc_1x2` + bình giữ lại
  6. `binhnuoc_1x1` → `lothuytinhtrong_1x2` ⇒ `loconuoc_1x2` + bình (hết lượt)
  7. `tulipcatgon_1x2` → `xoconuoc_1x2` ⇒ `xotulip_1x2`
  8. `canhcamchuong_1x1` → `loconuoc_1x2` ⇒ `locamchuong_1x2`
  9. `namhoakho_1x1` → `vongmaytrong_2x2` ⇒ `vonghoa_2x2`
- **Lời giải (9 lần ghép, 17 bước):** xem `Tools/solutions/sol_096.txt`
  → kệ trên: giỏ tú cầu, sen đá, xương rồng, lan — 5/5; thùng dưới: bó hồng thắt nơ, vòng hoa, xô tulip, lọ cẩm chướng — 10/10 (khít)

## L97 · picnic-e — "Spring Bento" (Picnic Session)
- **Bảng:** 15 ô — Grid_1 5x3
- **Khay 6x4:** `coigobotmochihong_2x2`[4], `chaygo_2x1`[2], `daocatmochi_1x2`[2], `hopbanhmochibavi_2x2`[4], `gangtay_2x2`[4], `nhieuquego_1x2`[2], `diabanhdangobamau_2x2`[4], `khaycomnamrongbien_2x1`[2]  → tổng 24 ô
- **Công thức (5/6 dùng được):**
  1. `chaygo_2x1`[2] → `coigobotmochihong_2x2`[4] ⇒ `khaybotmichihong_2x2`[4]
  2. `daocatmochi_1x2`[2] → `khaybotmichihong_2x2`[4] ⇒ `botmichicat_2x2`[4]
  3. `gangtay_2x2`[4] → `botmichicat_2x2`[4] ⇒ `banmochihong_1x1`[1]
  4. `banmochihong_1x1`[1] → `hopbanhmochibavi_2x2`[4] ⇒ `hopbanhmochibonvi_2x2`[4]
  5. `nhieuquego_1x2`[2] → `diabanhdangobamau_2x2`[4] ⇒ `hopbanhdango_2x1`[2]
  6. ✗ `nhieularongbien_1x1`[1] → `khaycomnam_2x1`[2] ⇒ `khaycomnamrongbien_2x1`[2]
- **Lời giải (3 lần ghép, 10 trạng thái khả dĩ):**
  1. #1: kéo `chaygo_2x1` lên `coigobotmochihong_2x2`
  2. #2: kéo `daocatmochi_1x2` lên `khaybotmichihong_2x2`
  3. #3: kéo `gangtay_2x2` lên `botmichicat_2x2`
  → còn 5 món lên bảng: `banmochihong_1x1`[1], `diabanhdangobamau_2x2`[4], `hopbanhmochibavi_2x2`[4], `khaycomnamrongbien_2x1`[2], `nhieuquego_1x2`[2] — 13/15 ô (dư 2)

## L98 · picnic-f — "Summer Picnic" (Picnic Session)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 7x5:** `tobotmibanh_2x2`[4], `cucbokemdaocat_2x1`[2], `maydanhbot_2x2`[4] (KHÓA), `khaynuongtrong_2x3`[6], `lonuongvuong02_3x3`[9] (KHÓA), `nhieuchanhvang_1x1`[1], `daongan_1x2`[2], `binhvatchanh_1x1`[1], `loduongtrang_1x1`[1], `binhnuoclon_2x2`[4]  → tổng 34 ô
- **Công thức (10/10 dùng được):**
  1. `cucbokemdaocat_2x1`[2] → `tobotmibanh_2x2`[4] ⇒ `tobotmibo_2x2`[4]
  2. `tobotmibo_2x2`[4] ⇄ `maydanhbot_2x2`[4] ⇒ `tobotmidanh_2x2`[4]
  3. `tobotmidanh_2x2`[4] → `khaynuongtrong_2x3`[6] ⇒ `khaynuongbotmi_2x3`[6]
  4. `khaynuongbotmi_2x3`[6] → `lonuongvuong02_3x3`[9] ⇒ `obanhminuong_2x3`[6]
  5. `daongan_1x2`[2] → `nhieuchanhvang_1x1`[1] ⇒ `nhieuchanhvangcat_1x1`[1]
  6. `nhieuchanhvangcat_1x1`[1] → `binhvatchanh_1x1`[1] ⇒ `cocnuoccotchanh_1x1`[1]
  7. `cocnuoccotchanh_1x1`[1] → `binhnuoclon_2x2`[4] ⇒ `binhnuoccotchanh_2x2`[4]
  8. `loduongtrang_1x1`[1] → `binhnuoclon_2x2`[4] ⇒ `binhnuocduong_2x2`[4]
  9. `loduongtrang_1x1`[1] → `binhnuoccotchanh_2x2`[4] ⇒ `chainuocchanhduong_1x2`[2]
  10. `cocnuoccotchanh_1x1`[1] → `binhnuocduong_2x2`[4] ⇒ `chainuocchanhduong_1x2`[2]
- **Lời giải (6 lần ghép, 45 trạng thái khả dĩ):**
  1. #1: kéo `cucbokemdaocat_2x1` lên `tobotmibanh_2x2`
  2. #2: kéo `tobotmibo_2x2` lên `maydanhbot_2x2`
  3. #3: kéo `tobotmidanh_2x2` lên `khaynuongtrong_2x3`
  4. #4: kéo `khaynuongbotmi_2x3` lên `lonuongvuong02_3x3`
  5. #5: kéo `daongan_1x2` lên `nhieuchanhvang_1x1`
  6. #6: kéo `nhieuchanhvangcat_1x1` lên `binhvatchanh_1x1`
  → còn 4 món lên bảng: `binhnuoclon_2x2`[4], `cocnuoccotchanh_1x1`[1], `loduongtrang_1x1`[1], `obanhminuong_2x3`[6] — 12/12 ô (khít)

## L99 · picnic-g — "Autumn Basket" (Picnic Session)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x5:** `obanhmikepdai_4x1`[4], `daongan_1x2`[2] (dùng 1 lần), `cucphomaicamembert_1x1`[1], `banhsungbohlonhinhchuL_2x2`[3], `khaybotbanhcupcake_2x2`[4], `lonuongvuong_2x2`[4] (KHÓA), `tuibatsotdautay_2x1`[2], `tuibatsotvani_2x1`[2], `lodungoliungam_1x1`[1]  → tổng 23 ô
- **Công thức (6/6 dùng được):**
  1. `daongan_1x2`[2] → `obanhmikepdai_4x1`[4] ⇒ `obanhmikepcat_1x2`[2] + `obanhmikepcat_1x2`[2]
  2. `khaybotbanhcupcake_2x2`[4] → `lonuongvuong_2x2`[4] ⇒ `hopdebanhcupcakenuong_1x2`[2]
  3. `tuibatsotvani_2x1`[2] → `hopdebanhcupcakenuong_1x2`[2] ⇒ `hopdebanhcupcakekemvani_1x2`[2]
  4. `tuibatsotdautay_2x1`[2] → `hopdebanhcupcakenuong_1x2`[2] ⇒ `hopdebanhcupcakekemdau_1x2`[2]
  5. `tuibatsotvani_2x1`[2] → `hopdebanhcupcakekemdau_1x2`[2] ⇒ `hopcupcakehoanthien_1x2`[2]
  6. `tuibatsotdautay_2x1`[2] → `hopdebanhcupcakekemvani_1x2`[2] ⇒ `hopcupcakehoanthien_1x2`[2]
- **Lời giải (2 lần ghép, 12 trạng thái khả dĩ):**
  1. #1: kéo `daongan_1x2` lên `obanhmikepdai_4x1`
  2. #2: kéo `khaybotbanhcupcake_2x2` lên `lonuongvuong_2x2`
  → còn 8 món lên bảng: `banhsungbohlonhinhchuL_2x2`[3], `cucphomaicamembert_1x1`[1], `hopdebanhcupcakenuong_1x2`[2], `lodungoliungam_1x1`[1], `obanhmikepcat_1x2`[2], `obanhmikepcat_1x2`[2], `tuibatsotdautay_2x1`[2], `tuibatsotvani_2x1`[2] — 15/16 ô (dư 1)

## L100 · picnic-h — "Winter Treats" (Picnic Session)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 6x6:** `binhmokalaphinhchuL_2x1`[3], `lothuytinhtrong_1x2`[2], `rodungquacaphetrong_2x2`[4], `mayxatcaphe_3x3`[9] (KHÓA), `chaokepbepkhongdau_2x2`[4] (KHÓA), `khaybanhsukemkhongnhanrachday_2x2`[4], `tuibatnhanbanhsukem_1x2`[2], `batrayduongtrang_2x1`[2], `hopbanhchurroskemsotchocola_2x1`[2]  → tổng 32 ô
- **Công thức (5/5 dùng được):**
  1. `rodungquacaphetrong_2x2`[4] → `mayxatcaphe_3x3`[9] ⇒ `rodunghatcaphetuoi_2x2`[4]
  2. `rodunghatcaphetuoi_2x2`[4] → `chaokepbepkhongdau_2x2`[4] ⇒ `chaocapherang_2x2`[4]
  3. `chaocapherang_2x2`[4] → `lothuytinhtrong_1x2`[2] ⇒ `lothuytinhhatcaphe_1x2`[2]
  4. `tuibatnhanbanhsukem_1x2`[2] → `khaybanhsukemkhongnhanrachday_2x2`[4] ⇒ `hopbanhsukembomnhan_2x2`[4]
  5. `batrayduongtrang_2x1`[2] → `hopbanhchurroskemsotchocola_2x1`[2] ⇒ `hopbanhchurrosracduongkemsotchocola_2x1`[2]
- **Lời giải (5 lần ghép, 16 trạng thái khả dĩ):**
  1. #1: kéo `rodungquacaphetrong_2x2` lên `mayxatcaphe_3x3`
  2. #2: kéo `rodunghatcaphetuoi_2x2` lên `chaokepbepkhongdau_2x2`
  3. #3: kéo `chaocapherang_2x2` lên `lothuytinhtrong_1x2`
  4. #4: kéo `tuibatnhanbanhsukem_1x2` lên `khaybanhsukemkhongnhanrachday_2x2`
  5. #5: kéo `batrayduongtrang_2x1` lên `hopbanhchurroskemsotchocola_2x1`
  → còn 4 món lên bảng: `binhmokalaphinhchuL_2x1`[3], `hopbanhchurrosracduongkemsotchocola_2x1`[2], `hopbanhsukembomnhan_2x2`[4], `lothuytinhhatcaphe_1x2`[2] — 11/12 ô (dư 1)

## L101 · gift-d — "Graduation Gift" (Gift Box)
- **Bảng:** 20 ô — Grid_1 5x4 (hộp quà tốt nghiệp)
- **Khay 7x6:** `cocnuoc_2x2`[4], `hoanho_1x1`[1], `gaubong_2x3`[6], `mugaubongtotnghiep_2x1`[2], `sotay01_2x2`[4], `anhtotnghiep_1x1`[1], `hopdungbutmo01_2x2`[4], `butmuc_2x1`[2], `bangtotnghiep_1x2`[2], `ruybangdo_1x1`[1], `lodungsaomo01_1x2`[2], `naplodungsao01_1x1`[1], `nhieusaogap_2x2`[4]  → tổng 34 ô
- **Công thức (7, Level 54 Chương 9, reskin Neat Pack 2026-12-16):**
  1. `hoanho_1x1` → `cocnuoc_2x2` ⇒ `coccamhoa_2x2`
  2. `mugaubongtotnghiep_2x1` → `gaubong_2x3` ⇒ `gaubongtotnghiep_2x3`
  3. `anhtotnghiep_1x1` → `sotay01_2x2` ⇒ `sotaycoanh_2x2`
  4. `butmuc_2x1` → `hopdungbutmo01_2x2` ⇒ `hopdungbutdong01_2x1`
  5. `ruybangdo_1x1` → `bangtotnghiep_1x2` ⇒ `bangtotnghiepcono_1x2`
  6. `nhieusaogap_2x2` ↔ `lodungsaomo01_1x2` ⇒ `lodungsaokhong01_1x2` (hai chiều); `naplodungsao01_1x1` → ⇒ `lodungsao01_1x2`
- **Lời giải (7 lần ghép, 13 bước)**
  → 6 món lên bảng: `coccamhoa_2x2`, `gaubongtotnghiep_2x3`, `sotaycoanh_2x2`, `hopdungbutdong01_2x1`, `bangtotnghiepcono_1x2`, `lodungsao01_1x2` — 20/20 ô (khít)

## L102 · gift-b — "Lavender Stationery Box" (Gift Box)
- **Bảng:** 25 ô — Grid_1 3x5, Grid_2 2x5 (hộp quà lavender 2 ngăn)
- **Khay 8x5:** `cothomphong_1x2`[2], `hopdungmo01_3x2`[6], `naphopdungmo01_3x2`[6], `hoakho_1x3`[3], `giayep_1x3`[3], `donghobaothuc_2x2`[4], `pin_1x1`[1], `bangdeongu_2x1`[2], `lonennho01_1x1`[1], `sotay_2x2`[4], `nhandan_1x1`[1], `hopbuttrong_1x2`[2], `butmau_1x1`[1], `giawashi_2x1`[2], `cuonwashi_1x1`[1], `cucgom_1x1`[1]  → tổng 40 ô
- **Công thức (7, một chiều, Level 50 Chương 9, reskin Neat Pack 2026-12-16):**
  1. `cothomphong_1x2` → `hopdungmo01_3x2` ⇒ `hopdungcothom02_3x2`; `naphopdungmo01_3x2` → ⇒ `hopdungdong01_3x2`
  2. `hoakho_1x3` → `giayep_1x3` ⇒ `hoaep_1x3`
  3. `pin_1x1` → `donghobaothuc_2x2` ⇒ `donghochay_2x2`
  4. `nhandan_1x1` → `sotay_2x2` ⇒ `sotaytrangtri_2x2`
  5. `butmau_1x1` → `hopbuttrong_1x2` ⇒ `hopbutday_1x2`
  6. `cuonwashi_1x1` → `giawashi_2x1` ⇒ `giawashiday_2x1`
- **Lời giải (7 lần ghép, 16 bước)**
  → 9 món lên bảng: `hopdungdong01_3x2`, `hoaep_1x3`, `donghochay_2x2`, `bangdeongu_2x1` (ngăn trái); `sotaytrangtri_2x2`, `giawashiday_2x1`, `hopbutday_1x2`, `lonennho01_1x1`, `cucgom_1x1` (ngăn phải) — 25/25 ô (khít)

## L103 · gift-c — "Romantic Present" (Gift Box)
- **Bảng:** 25 ô — Grid_1 5x2; Grid_2 5x3
- **Khay 8x6:** `thutaytrang_3x2`[6], `phongbimo_3x3`[9], `bonghoa01_3x3`[9], `giaybohoa_3x3`[9], `daybuocbohoa_3x1`[3], `hopdungnenmo_2x3`[6], `nenthom_2x2`[4], `sonmoi03_2x1`[2]  → tổng 48 ô
- **Công thức (4/4 dùng được):**
  1. `thutaytrang_3x2`[6] → `phongbimo_3x3`[9] ⇒ `thutay_3x2`[6]  _[thutay Visual]_
  2. `daybuocbohoa_3x1`[3] ⇄ `giaybohoa_3x3`[9] ⇒ `giaybobuocday_3x3`[9]  _[giaybobuocday Visual]_
  3. `bonghoa01_3x3`[9] ⇄ `giaybobuocday_3x3`[9] ⇒ `bohoa02_3x3`[9]  _[bohoa02 Visual]_
  4. `nenthom_2x2`[4] → `hopdungnenmo_2x3`[6] ⇒ `hopdungnen_2x2`[4]  _[hopdungnen Visual]_
- **Lời giải (4 lần ghép, 12 trạng thái khả dĩ):**
  1. #1: kéo `thutaytrang_3x2` lên `phongbimo_3x3`
  2. #2: kéo `daybuocbohoa_3x1` lên `giaybohoa_3x3`
  3. #3: kéo `bonghoa01_3x3` lên `giaybobuocday_3x3`
  4. #4: kéo `nenthom_2x2` lên `hopdungnenmo_2x3`
  → còn 4 món lên bảng: `bohoa02_3x3`[9], `hopdungnen_2x2`[4], `sonmoi03_2x1`[2], `thutay_3x2`[6] — 21/25 ô (dư 4)

## L104 · gift-a — "Birthday Gift" (Gift Box)
- **Bảng:** 30 ô — Grid_1 3x5, Grid_2 3x5 (hộp quà 2 ngăn)
- **Khay 8x6:** `dennguhinhmattrang_2x2`[4], `dedenngumattrang_2x2`[4], `casetainghemo_1x1`[1], `tainghetrai_1x1`[1], `tainghephai_1x1`[1], `mayanhvuonginstax_2x2`[4], `phiminstax_1x1`[1], `thubongtraitim_2x2`[4], `noco_1x1`[1], `phongbi_2x1`[2], `thiepchucmung_1x1`[1], `hopbanhmo_2x2`[4], `cupcake_1x1`[1], `nensinhnhat_1x1`[1], `hubanhquy_1x2`[2], `thanhkeodeodai_1x3`[3], `quatcamtay_1x2`[2], `mockhoa_1x2`[2], `hopkeptoc_2x1`[2]  → tổng 41 ô
- **Công thức (10, một chiều, Level 49 Chương 9, reskin Neat Pack 2026-12-16):**
  1. `dennguhinhmattrang_2x2` → `dedenngumattrang_2x2` ⇒ `denngu01_2x2`
  2. Tai nghe trái/phải vào `casetainghemo_1x1` theo thứ tự tuỳ ý (4 luật) ⇒ `casetainghedong_1x1`
  3. `phiminstax_1x1` → `mayanhvuonginstax_2x2` ⇒ `mayanhcophim_2x2`
  4. `noco_1x1` → `thubongtraitim_2x2` ⇒ `thubongcono_2x2`
  5. `thiepchucmung_1x1` → `phongbi_2x1` ⇒ `phongbicothiep_2x1`
  6. `cupcake_1x1` → `hopbanhmo_2x2` ⇒ `hopcupcake_2x2`; `nensinhnhat_1x1` → `hopcupcake_2x2` ⇒ `hopcupcakenen_2x2`
- **Lời giải (8 lần ghép, 19 bước)**
  → 11 món lên bảng: `denngu01_2x2`, `casetainghedong_1x1`, `mayanhcophim_2x2`, `thubongcono_2x2`, `phongbicothiep_2x1`, `hopcupcakenen_2x2`, `hubanhquy_1x2`, `thanhkeodeodai_1x3`, `quatcamtay_1x2`, `mockhoa_1x2`, `hopkeptoc_2x1` — 30/30 ô (khít)

## L105 · thefridge-a — "Cozy Fridge" (The Fridge)
- **Bảng:** 20 ô — Grid_1 4x2; Grid_2 4x2; Grid_3 4x1
- **Khay 8x5:** `khaytrungmo_3x2`[6], `nhieutrungga_2x1`[2], `thungtraicaytrong01_2x2`[4], `chumnho_1x1`[1], `rotraicay_2x2`[4], `hoprautrong_2x2`[4], `bosalach_2x1`[2], `lotrong_1x2`[2], `duachuot_1x1`[1], `looliungam_1x2`[2], `hopsuachualon_2x2`[4], `hopbo_1x1`[1]  → tổng 33 ô
- **Công thức (5/5 dùng được, reskin Neat Pack 2026-12-15):**
  1. `chumnho_1x1`[1] ⇄ `thungtraicaytrong01_2x2`[4] ⇒ `hopnho_2x2`[4]
  2. `rotraicay_2x2`[4] ⇄ `hopnho_2x2`[4] ⇒ `thungtraicayday01_2x2`[4]
  3. `nhieutrungga_2x1`[2] ⇄ `khaytrungmo_3x2`[6] ⇒ `khaytrungdong_3x1`[3]
  4. `bosalach_2x1`[2] ⇄ `hoprautrong_2x2`[4] ⇒ `thungrauday01_2x2`[4]
  5. `duachuot_1x1`[1] ⇄ `lotrong_1x2`[2] ⇒ `loduachuotmuoi_1x2`[2]
- **Lời giải (5 lần ghép, 12 bước):**
  1. #3: kéo `khaytrungmo_3x2` lên `nhieutrungga_2x1`
  2. #1: kéo `thungtraicaytrong01_2x2` lên `chumnho_1x1`
  3. #2: kéo `hopnho_2x2` lên `rotraicay_2x2`
  4. #4: kéo `hoprautrong_2x2` lên `bosalach_2x1`
  5. #5: kéo `lotrong_1x2` lên `duachuot_1x1`
  → còn 7 món lên bảng: `hopbo_1x1`[1], `hopsuachualon_2x2`[4], `khaytrungdong_3x1`[3], `loduachuotmuoi_1x2`[2], `looliungam_1x2`[2], `thungrauday01_2x2`[4], `thungtraicayday01_2x2`[4] — 20/20 ô (khít)

## L106 · thefridge-b — "Side refrigerator" (The Fridge)
- **Bảng:** 20 ô — Grid_1 2x2; Grid_2 2x2; Grid_3 2x2; Grid_4 2x2; Grid_5 2x1; Grid_6 2x1
- **Khay 8x5:** `hopkinh01_2x2`[4], `caithaouop_2x2`[4], `tuongot_1x1`[1], `naphopkinh01_2x2`[4], `chaisotmo_1x2`[2], `napchaisot_1x1`[1], `khaydunglondo_2x1`[2], `lonnuocmaudo_1x1`[1]×2, `khaydunglonxanh_2x1`[2], `lonnuocmauxanh_1x1`[1]×2, `binhsualon01_2x2`[4], `chaidauoliu_1x2`[2], `hopnutella_2x2`[4]  → tổng 35 ô
- **Công thức (8/8 dùng được, một chiều, reskin Neat Pack 2026-12-15):**
  1. `caithaouop_2x2`[4] → `hopkinh01_2x2`[4] ⇒ `hopkinhcaithao_2x2`[4]
  2. `tuongot_1x1`[1] → `hopkinhcaithao_2x2`[4] ⇒ `hopkinhkimchi_2x2`[4]
  3. `naphopkinh01_2x2`[4] → `hopkinhkimchi_2x2`[4] ⇒ `hopkinhkimchidong_2x2`[4]
  4. `napchaisot_1x1`[1] → `chaisotmo_1x2`[2] ⇒ `chaisot_1x2`[2]
  5. `lonnuocmaudo_1x1`[1] → `khaydunglondo_2x1`[2] ⇒ `khaydunglondo1_2x1`[2]
  6. `lonnuocmaudo_1x1`[1] → `khaydunglondo1_2x1`[2] ⇒ `khaydunglonnuocdo_2x1`[2]
  7. `lonnuocmauxanh_1x1`[1] → `khaydunglonxanh_2x1`[2] ⇒ `khaydunglonxanh1_2x1`[2]
  8. `lonnuocmauxanh_1x1`[1] → `khaydunglonxanh1_2x1`[2] ⇒ `khaydunglonnuocxanh_2x1`[2]
- **Lời giải (8 lần ghép, 15 bước):** ghép #1 → #2 → #3 (chuỗi kim chi), #4, #5 → #6, #7 → #8
  → còn 7 món lên bảng: `hopkinhkimchidong_2x2`[4], `binhsualon01_2x2`[4], `hopnutella_2x2`[4], `chaisot_1x2`[2], `chaidauoliu_1x2`[2], `khaydunglonnuocdo_2x1`[2], `khaydunglonnuocxanh_2x1`[2] — 20/20 ô (khít)

## L107 · thefridge-c — "Freezer Restock" (The Fridge)
- **Bảng:** 24 ô — Grid_1 6x4
- **Khay 8x6:** `khuonlamkem_3x2`[6], `hopkemsua_1x2`[2], `nhieuquelamkem_2x2`[4], `hudauxay_1x1`[1], `khaylamdatrong_3x2`[6], `binhnuoclon_2x2`[4], `pizza_2x2`[4], `tuihutchankhong_2x2`[4], `hopkemtrong_2x2`[4], `muongkemxoai_1x1`[1], `tuiziptrong_2x1`[2], `bongcai_1x1`[1], `hopgavien_2x1`[2]  → tổng 41 ô
- **Công thức (7/7 dùng được, một chiều, reskin Neat Pack 2026-12-15):**
  1. `hopkemsua_1x2`[2] → `khuonlamkem_3x2`[6] ⇒ `khuonlamkemdokemsua_3x2`[6]
  2. `nhieuquelamkem_2x2`[4] → `khuonlamkemdokemsua_3x2`[6] ⇒ `khuonkemcoque_3x2`[6]
  3. `hudauxay_1x1`[1] → `khuonkemcoque_3x2`[6] ⇒ `khuonlamkemhoanthien_3x2`[6]
  4. `binhnuoclon_2x2`[4] → `khaylamdatrong_3x2`[6] ⇒ `khuonlamdadonuoc_3x2`[6]
  5. `pizza_2x2`[4] → `tuihutchankhong_2x2`[4] ⇒ `pizzachankhong_2x2`[4]
  6. `muongkemxoai_1x1`[1] → `hopkemtrong_2x2`[4] ⇒ `hopkem03_2x2`[4]
  7. `bongcai_1x1`[1] → `tuiziptrong_2x1`[2] ⇒ `tuibongcai_2x1`[2]
- **Lời giải (7 lần ghép, 13 bước):** ghép #1 → #2 → #3 (chuỗi kem que), #4, #5, #6, #7
  → còn 6 món lên bảng: `khuonlamkemhoanthien_3x2`[6], `khuonlamdadonuoc_3x2`[6], `pizzachankhong_2x2`[4], `hopkem03_2x2`[4], `tuibongcai_2x1`[2], `hopgavien_2x1`[2] — 24/24 ô (khít)

## L108 · thefridge-d — "Kitchen Pantry" (The Fridge)
- **Bảng:** 25 ô — Grid_1 5x2; Grid_2 5x1; Grid_3 5x1; Grid_4 5x1
- **Khay 8x5:** `hopbanhgatotrong_2x2`[4], `cotbanhtron_2x2`[4], `tuibatkem_1x1`[1], `thanhsocola_1x1`[1], `nhieudautay_2x1`[2], `nhieumiengkiwi_2x1`[2], `hopnhua01_2x1`[2], `hopnhua01_2x1`[2], `hoplontrong_3x2`[6], `thitbohutchankhong_3x1`[3], `hopdungmamxoi_2x1`[2], `hopdungvietquat_2x1`[2], `diaphomailon_3x1`[3], `humut_1x1`[1], `khaysua_3x1`[3]  → tổng 38 ô
- **Công thức (6/6 dùng được, một chiều, reskin Neat Pack 2026-12-15):**
  1. `cotbanhtron_2x2`[4] → `hopbanhgatotrong_2x2`[4] ⇒ `hopbanhtron_2x2`[4]
  2. `tuibatkem_1x1`[1] → `hopbanhtron_2x2`[4] ⇒ `hopbanhkem_2x2`[4]
  3. `thanhsocola_1x1`[1] → `hopbanhkem_2x2`[4] ⇒ `hopbanhgato_2x2`[4]
  4. `nhieudautay_2x1`[2] → `hopnhua01_2x1`[2] ⇒ `hopdungdautay_2x1`[2]
  5. `nhieumiengkiwi_2x1`[2] → `hopnhua01_2x1`[2] ⇒ `hopdungkiwi_2x1`[2]
  6. `thitbohutchankhong_3x1`[3] → `hoplontrong_3x2`[6] ⇒ `hopthit_3x2`[6]
- **Lời giải (6 lần ghép, 15 bước):** ghép #1 → #2 → #3 (chuỗi hộp bánh), #4, #5, #6
  → còn 9 món lên bảng: `hopbanhgato_2x2`[4], `hopthit_3x2`[6], `hopdungdautay_2x1`[2], `hopdungkiwi_2x1`[2], `hopdungmamxoi_2x1`[2], `hopdungvietquat_2x1`[2], `diaphomailon_3x1`[3], `khaysua_3x1`[3], `humut_1x1`[1] — 25/25 ô (khít)

## L109 · asiahotpot-a — "Sichuan Hotpot" (Asia Hotpot)
- **Thiết kế lại 2026-12-15 (Level 25):** bảng kín đúng bằng các món đã sơ chế; dao chỉ đủ lượt cho đúng số lần cắt, nên đặt đồ sống hay con dao lên bảng là thiếu chỗ. Bot (ít lần ghép trước) xác nhận không có đường tắt.
- **Thêm công thức 2026-12-15 (bớt dao, thêm kiểu mới):** cối đá (máy cố định, 1 lượt) giã ớt thành chén ớt giã, rồi mới đổ vào bát dầu mè (chuỗi 2 bước). Bot xác nhận số lần ghép ít nhất = tổng số công thức, không có đường tắt.
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x4:** `miengnambo_2x2`[4], `cusen_2x1`[2], `bapngonguyenla_1x2`[2], `daongan_1x2`[2] (dùng 5 lần), `haiquatrung_1x1`[1], `batmotquatrung_1x1`[1], `caithaonguyen_2x2`[4], `conmucnguyen_1x2`[2], `ottuoi_1x1`[1], `batdaume_1x1`[1], `dianamkimcham_1x1`[1], `coida_1x1`[1] (khoá, đứng yên trong khay, dùng 1 lần rồi mất)  → tổng 22 ô
- **Công thức (8):**
  1. `daongan_1x2`[2] → `miengnambo_2x2`[4] ⇒ `dianamganbothailat_2x1`[2] + `dianamganbothailat_2x1`[2] + `daongan_1x2`[2] giữ lại
  2. `daongan_1x2`[2] → `cusen_2x1`[2] ⇒ `diacusencatlat_1x1`[1] + `daongan_1x2`[2] giữ lại
  3. `daongan_1x2`[2] → `bapngonguyenla_1x2`[2] ⇒ `diangocatlat_1x2`[2] + `daongan_1x2`[2] giữ lại + `lango_2x1`[2] (rác)
  4. `haiquatrung_1x1`[1] → `batmotquatrung_1x1`[1] ⇒ `batbaquatrungsong_1x1`[1] + `votrungrac_1x1`[1] (rác)
  5. `daongan_1x2`[2] → `caithaonguyen_2x2`[4] ⇒ `diacaithaocat_2x2`[4] + `daongan_1x2`[2] giữ lại + `loicaithao_1x1`[1] (rác)
  6. `daongan_1x2`[2] → `conmucnguyen_1x2`[2] ⇒ `diamuccatkhoanh_2x1`[2] + `daongan_1x2`[2] giữ lại
  7. `ottuoi_1x1`[1] → `coida_1x1`[1] ⇒ `chenotgia_1x1`[1] + `coida_1x1`[1] giữ lại
  8. `chenotgia_1x1`[1] → `batdaume_1x1`[1] ⇒ `batnuocchamcay_1x1`[1]
- **Lời giải (8 lần ghép, 20 bước, `Tools/solutions/sol_109.txt`):**
  1. kéo `daongan_1x2` lên `miengnambo_2x2`
  2. kéo `daongan_1x2` lên `cusen_2x1`
  3. kéo `daongan_1x2` lên `bapngonguyenla_1x2`
  4. kéo `daongan_1x2` lên `caithaonguyen_2x2`
  5. kéo `daongan_1x2` lên `conmucnguyen_1x2`
  6. kéo `haiquatrung_1x1` lên `batmotquatrung_1x1`
  7. kéo `ottuoi_1x1` lên `coida_1x1`
  8. kéo `chenotgia_1x1` lên `batdaume_1x1`
  → bỏ rác: `votrungrac_1x1`, `lango_2x1`, `loicaithao_1x1`
  → 9 món lên bảng: `batbaquatrungsong_1x1`[1], `batnuocchamcay_1x1`[1], `diacaithaocat_2x2`[4], `diacusencatlat_1x1`[1], `diamuccatkhoanh_2x1`[2], `dianamganbothailat_2x1`[2], `dianamganbothailat_2x1`[2], `dianamkimcham_1x1`[1], `diangocatlat_1x2`[2] — 16/16 ô (khít)

## L110 · asiahotpot-b — "Twin Hotpot" (Asia Hotpot)
- **Thiết kế lại 2026-12-15 (Level 26):** bảng kín đúng bằng các món đã sơ chế; dao chỉ đủ lượt cho đúng số lần cắt, nên đặt đồ sống hay con dao lên bảng là thiếu chỗ. Bot (ít lần ghép trước) xác nhận không có đường tắt.
- **Thêm công thức 2026-12-15 (bớt dao, thêm kiểu mới):** chai xì dầu (1 lượt) rót vào chén trống ra bát xì dầu rồi mới thêm hành; bó cải cúc phải qua chậu rửa (máy cố định, 1 lượt) rồi mới cắt. Khay 6x6. Bot xác nhận số lần ghép ít nhất = tổng số công thức, không có đường tắt.
- **Bảng:** 23 ô — Grid_1 6x4 (ô tắt 5,3)
- **Khay 6x6:** `tangthitbolon_2x2`[4], `diahacao_2x1`[2], `goicavien_1x2`[2], `daocanngan_1x2`[2] (dùng 6 lần), `tuidauphunon_1x2`[2], `tuinamhuong_2x2`[4], `boicaicuc_1x2`[2], `khoaimonnguyen_2x1`[2], `hanhlacat_1x1`[1], `diamitrung_2x2`[4], `diachaca_2x1`[2], `chentrong_1x1`[1], `chaixidau_1x2`[2] (dùng 1 lần), `chaururau_2x2`[4] (khoá, đứng yên trong khay, dùng 1 lần rồi mất)  → tổng 34 ô
- **Công thức (9):**
  1. `daocanngan_1x2`[2] → `goicavien_1x2`[2] ⇒ `diacavien_2x1`[2] + `daocanngan_1x2`[2] giữ lại + `vogoicavien_1x1`[1] (rác)
  2. `daocanngan_1x2`[2] → `tangthitbolon_2x2`[4] ⇒ `diabachibo_1x2`[2] + `diabachibo_1x2`[2] + `daocanngan_1x2`[2] giữ lại
  3. `daocanngan_1x2`[2] → `tuinamhuong_2x2`[4] ⇒ `dianamhuong_2x1`[2] + `votuinamhuong_1x1`[1] (rác) + `daocanngan_1x2`[2] giữ lại
  4. `daocanngan_1x2`[2] → `tuidauphunon_1x2`[2] ⇒ `diadauphunon_1x2`[2] + `votuidauphu_1x1`[1] (rác) + `daocanngan_1x2`[2] giữ lại
  5. `daocanngan_1x2`[2] → `boicaicucsach_1x2`[2] ⇒ `diacaicuccat_2x1`[2] + `daocanngan_1x2`[2] giữ lại + `gocraucaicuc_1x1`[1] (rác)
  6. `daocanngan_1x2`[2] → `khoaimonnguyen_2x1`[2] ⇒ `diakhoaimoncat_2x1`[2] + `daocanngan_1x2`[2] giữ lại
  7. `hanhlacat_1x1`[1] → `batxidau_1x1`[1] ⇒ `batnuocchamhanh_1x1`[1]
  8. `chaixidau_1x2`[2] → `chentrong_1x1`[1] ⇒ `batxidau_1x1`[1] + `chaixidau_1x2`[2] giữ lại
  9. `boicaicuc_1x2`[2] → `chaururau_2x2`[4] ⇒ `boicaicucsach_1x2`[2] + `chaururau_2x2`[4] giữ lại
- **Lời giải (9 lần ghép, 24 bước, `Tools/solutions/sol_110.txt`):**
  1. kéo `daocanngan_1x2` lên `tangthitbolon_2x2`
  2. kéo `daocanngan_1x2` lên `goicavien_1x2`
  3. kéo `daocanngan_1x2` lên `tuidauphunon_1x2`
  4. kéo `daocanngan_1x2` lên `tuinamhuong_2x2`
  5. kéo `daocanngan_1x2` lên `khoaimonnguyen_2x1`
  6. kéo `boicaicuc_1x2` lên `chaururau_2x2`
  7. kéo `daocanngan_1x2` lên `boicaicucsach_1x2`
  8. kéo `chaixidau_1x2` lên `chentrong_1x1`
  9. kéo `hanhlacat_1x1` lên `batxidau_1x1`
  → bỏ rác: `gocraucaicuc_1x1`, `vogoicavien_1x1`, `votuidauphu_1x1`, `votuinamhuong_1x1`
  → 11 món lên bảng: `batnuocchamhanh_1x1`[1], `diabachibo_1x2`[2], `diabachibo_1x2`[2], `diacaicuccat_2x1`[2], `diacavien_2x1`[2], `diachaca_2x1`[2], `diadauphunon_1x2`[2], `diahacao_2x1`[2], `diakhoaimoncat_2x1`[2], `diamitrung_2x2`[4], `dianamhuong_2x1`[2] — 23/23 ô (khít)

## L111 · asiahotpot-c — "Hotpot Night" (Asia Hotpot)
- **Thiết kế lại 2026-12-15 (Level 29):** bảng kín đúng bằng các món đã sơ chế; dao chỉ đủ lượt cho đúng số lần cắt, nên đặt đồ sống hay con dao lên bảng là thiếu chỗ. Bot (ít lần ghép trước) xác nhận không có đường tắt.
- **Thêm công thức 2026-12-15 (bớt dao, thêm kiểu mới):** chén muối tiêu thành chuỗi 3 nguyên liệu: chanh, rồi ớt xanh. Bot xác nhận số lần ghép ít nhất = tổng số công thức, không có đường tắt.
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x5:** `tuibaduigadonglanh_2x2`[4], `daocanngan_1x2`[2] (dùng 3 lần), `diarauxanh_2x1`[2], `sotottieucay_1x1`[1], `diabovien_2x1`[2], `diathanhcua_2x1`[2], `diabapbothailat_1x2`[2], `rohauchuatachvo_2x2`[4], `tuitomdonglanh_2x2`[4], `chanhcat_1x1`[1], `batmuoitieu_1x1`[1], `diangobaby_1x1`[1], `otxanh_1x1`[1]  → tổng 27 ô
- **Công thức (6):**
  1. `daocanngan_1x2`[2] → `tuibaduigadonglanh_2x2`[4] ⇒ `diabaduiga_2x1`[2] + `daocanngan_1x2`[2] giữ lại + `votuiga_1x1`[1] (rác)
  2. `daocanngan_1x2`[2] → `rohauchuatachvo_2x2`[4] ⇒ `diahautachvotren1_1x2`[2] + `daocanngan_1x2`[2] giữ lại + `nhieuvohau_1x1`[1] (rác)
  3. `sotottieucay_1x1`[1] → `diabapbothailat_1x2`[2] ⇒ `diabapbouopsotcay_1x2`[2]
  4. `daocanngan_1x2`[2] → `tuitomdonglanh_2x2`[4] ⇒ `diatomboc_2x1`[2] + `daocanngan_1x2`[2] giữ lại + `votuitom_1x1`[1] (rác)
  5. `chanhcat_1x1`[1] → `batmuoitieu_1x1`[1] ⇒ `batmuoitieuchanh_1x1`[1]
  6. `otxanh_1x1`[1] → `batmuoitieuchanh_1x1`[1] ⇒ `batmuoiotxanh_1x1`[1]
- **Lời giải (6 lần ghép, 18 bước, `Tools/solutions/sol_111.txt`):**
  1. kéo `daocanngan_1x2` lên `tuibaduigadonglanh_2x2`
  2. kéo `daocanngan_1x2` lên `rohauchuatachvo_2x2`
  3. kéo `daocanngan_1x2` lên `tuitomdonglanh_2x2`
  4. kéo `sotottieucay_1x1` lên `diabapbothailat_1x2`
  5. kéo `chanhcat_1x1` lên `batmuoitieu_1x1`
  6. kéo `otxanh_1x1` lên `batmuoitieuchanh_1x1`
  → bỏ rác: `votuitom_1x1`, `votuiga_1x1`, `nhieuvohau_1x1`
  → 9 món lên bảng: `batmuoiotxanh_1x1`[1], `diabaduiga_2x1`[2], `diabapbouopsotcay_1x2`[2], `diabovien_2x1`[2], `diahautachvotren1_1x2`[2], `diangobaby_1x1`[1], `diarauxanh_2x1`[2], `diathanhcua_2x1`[2], `diatomboc_2x1`[2] — 16/16 ô (khít)

## L112 · asiahotpot-d — "Hotpot Family" (Asia Hotpot)
- **Thiết kế lại 2026-12-15 (Level 28):** bảng kín đúng bằng các món đã sơ chế; dao chỉ đủ lượt cho đúng số lần cắt, nên đặt đồ sống hay con dao lên bảng là thiếu chỗ. Bot (ít lần ghép trước) xác nhận không có đường tắt.
- **Thêm công thức 2026-12-15 (bớt dao, thêm kiểu mới):** que xiên (2 lượt) xiên đĩa tôm sống và đĩa nấm hương. Bot xác nhận số lần ghép ít nhất = tổng số công thức, không có đường tắt.
- **Nồi lẩu giữa khay 2026-12-15:** 4 ô giữa tắt, layout vẽ decor `noilausua_2x2` lên đó; bỏ `diathitlonbachi_2x2` (món bày sẵn 4 ô) cho bảng vẫn khít. Bot: 7 lần ghép = tổng công thức, không đường tắt.
- **Bảng:** 20 ô — Grid_1 6x4, tắt 4 ô giữa (2..3, 1..2) để đặt nồi lẩu sữa
- **Khay 6x5:** `cabasanguyencon_3x1`[3], `dauphunonnguyen_2x1`[2], `daocanngan_1x2`[2] (dùng 4 lần), `goithalau_2x2`[4], `diatomsong_1x2`[2], `diasodiepnguyenvo_1x2`[2], `dianamhuong_2x1`[2], `diarausong_2x1`[2], `boinamkimcham_1x2`[2], `toibam_1x1`[1], `batxidau_1x1`[1], `diatrungcut_1x1`[1], `quexien_1x2`[2] (dùng 2 lần)  → tổng 26 ô
- **Công thức (7):**
  1. `daocanngan_1x2`[2] → `cabasanguyencon_3x1`[3] ⇒ `diacabasathailat_2x2`[4] + `daocanngan_1x2`[2] giữ lại + `dauxuongca_1x1`[1] (rác)
  2. `daocanngan_1x2`[2] → `dauphunonnguyen_2x1`[2] ⇒ `dauphunoncat_2x1`[2] + `daocanngan_1x2`[2] giữ lại
  3. `daocanngan_1x2`[2] → `goithalau_2x2`[4] ⇒ `diavienthalau_2x1`[2] + `daocanngan_1x2`[2] giữ lại + `vogoivientha_1x1`[1] (rác)
  4. `daocanngan_1x2`[2] → `boinamkimcham_1x2`[2] ⇒ `dianamkimcham_2x1`[2] + `daocanngan_1x2`[2] giữ lại + `gocnamkimcham_1x1`[1] (rác)
  5. `toibam_1x1`[1] → `batxidau_1x1`[1] ⇒ `batnuocchamtoi_1x1`[1]
  6. `quexien_1x2`[2] → `diatomsong_1x2`[2] ⇒ `diaxientom_1x2`[2] + `quexien_1x2`[2] giữ lại
  7. `quexien_1x2`[2] → `dianamhuong_2x1`[2] ⇒ `diaxiennamhuong_2x1`[2] + `quexien_1x2`[2] giữ lại
- **Lời giải (7 lần ghép, 20 bước, `Tools/solutions/sol_112.txt`):**
  1. kéo `daocanngan_1x2` lên `cabasanguyencon_3x1`
  2. kéo `daocanngan_1x2` lên `dauphunonnguyen_2x1`
  3. kéo `daocanngan_1x2` lên `goithalau_2x2`
  4. kéo `daocanngan_1x2` lên `boinamkimcham_1x2`
  5. kéo `toibam_1x1` lên `batxidau_1x1`
  6. kéo `quexien_1x2` lên `diatomsong_1x2`
  7. kéo `quexien_1x2` lên `dianamhuong_2x1`
  → bỏ rác: `gocnamkimcham_1x1`, `dauxuongca_1x1`, `vogoivientha_1x1`
  → 10 món lên bảng: `batnuocchamtoi_1x1`[1], `dauphunoncat_2x1`[2], `diacabasathailat_2x2`[4], `dianamkimcham_2x1`[2], `diarausong_2x1`[2], `diasodiepnguyenvo_1x2`[2], `diatrungcut_1x1`[1], `diavienthalau_2x1`[2], `diaxiennamhuong_2x1`[2], `diaxientom_1x2`[2] — 20/20 ô (khít)

## L174 · asiahotpot-e — "Tom Yum Hotpot" (Asia Hotpot)
- **Level mới 2026-12-15 (Level 27, Chapter 5):** `Assets/_Game/Levels/level_174.json`. Bảng kín, dụng cụ chỉ đủ lượt; bot (ít lần ghép trước) xác nhận không có đường tắt.
- **Thêm công thức 2026-12-15 (bớt dao, thêm kiểu mới):** nước chấm Thái thành chuỗi 2 bước, đúng thứ tự: chanh vào nước mắm trước, rồi ớt hiểm. Bot xác nhận số lần ghép ít nhất = tổng số công thức, không có đường tắt.
- **Bảng:** 20 ô — Grid_1 5x4
- **Khay 6x5:** `daocanngan_1x2`[2] (dùng 2 lần), `keobep_1x2`[2] (dùng 2 lần), `cadieuhongnguyencon_3x1`[3], `caysa_1x2`[2], `tuiluoinghieu_2x2`[4], `vinamrom_2x1`[2], `muichanh_1x1`[1], `chennuocmam_1x1`[1], `diamucong_1x2`[2], `diaraumuong_2x2`[4], `diabun_2x2`[4], `othiem_1x1`[1]  → tổng 28 ô
- **Công thức (6):**
  1. `daocanngan_1x2`[2] → `cadieuhongnguyencon_3x1`[3] ⇒ `diacaphile_2x2`[4] + `daocanngan_1x2`[2] giữ lại + `xuongca_1x1`[1] (rác)
  2. `daocanngan_1x2`[2] → `caysa_1x2`[2] ⇒ `diasacatkhuc_1x1`[1] + `daocanngan_1x2`[2] giữ lại
  3. `keobep_1x2`[2] → `tuiluoinghieu_2x2`[4] ⇒ `dianghieu_2x1`[2] + `keobep_1x2`[2] giữ lại + `tuiluoirong_1x1`[1] (rác)
  4. `keobep_1x2`[2] → `vinamrom_2x1`[2] ⇒ `dianamrom_2x1`[2] + `keobep_1x2`[2] giữ lại + `mangboc_1x1`[1] (rác)
  5. `muichanh_1x1`[1] → `chennuocmam_1x1`[1] ⇒ `chennuocmamchanh_1x1`[1]
  6. `othiem_1x1`[1] → `chennuocmamchanh_1x1`[1] ⇒ `chennuocchamthai_1x1`[1]
- **Lời giải (6 lần ghép, 17 bước, `Tools/solutions/sol_174.txt`):**
  1. kéo `daocanngan_1x2` lên `cadieuhongnguyencon_3x1`
  2. kéo `daocanngan_1x2` lên `caysa_1x2`
  3. kéo `keobep_1x2` lên `tuiluoinghieu_2x2`
  4. kéo `keobep_1x2` lên `vinamrom_2x1`
  5. kéo `muichanh_1x1` lên `chennuocmam_1x1`
  6. kéo `othiem_1x1` lên `chennuocmamchanh_1x1`
  → bỏ rác: `mangboc_1x1`, `xuongca_1x1`, `tuiluoirong_1x1`
  → 8 món lên bảng: `chennuocchamthai_1x1`[1], `diabun_2x2`[4], `diacaphile_2x2`[4], `diamucong_1x2`[2], `dianamrom_2x1`[2], `dianghieu_2x1`[2], `diaraumuong_2x2`[4], `diasacatkhuc_1x1`[1] — 20/20 ô (khít)

## L175 · asiahotpot-f — "Shabu for Two" (Asia Hotpot)
- **Level mới 2026-12-15 (Level 30, Chapter 5):** `Assets/_Game/Levels/level_175.json`. Bảng kín, dụng cụ chỉ đủ lượt; bot (ít lần ghép trước) xác nhận không có đường tắt.
- **Thêm công thức 2026-12-15 (bớt dao, thêm kiểu mới):** nồi cơm điện (máy cố định, 1 lượt): bát trống thành chén cơm. Khay 6x6. Bot xác nhận số lần ghép ít nhất = tổng số công thức, không có đường tắt.
- **Bảng:** 18 ô — Grid_1 3x3 + Grid_2 3x3 (hai khay riêng, mỗi khay phải khít 9 ô)
- **Khay 6x6:** `maybaothit_2x2`[4] (khoá, đứng yên trong khay, dùng 2 lần rồi mất), `daocanngan_1x2`[2] (dùng 2 lần), `tangbodong_2x2`[4], `tangheodong_2x2`[4], `trungga_1x1`[1], `trungga_1x1`[1], `chennuoctuong_1x1`[1], `chennuoctuong_1x1`[1], `namduiga_1x2`[2], `hanhbaro_1x2`[2], `diadauhu_1x2`[2], `diacaixanh_2x1`[2], `battrong_1x1`[1], `noicomdien_2x2`[4] (khoá, đứng yên trong khay, dùng 1 lần rồi mất)  → tổng 31 ô
- **Công thức (6):**
  1. `tangbodong_2x2`[4] → `maybaothit_2x2`[4] ⇒ `diabocuon_2x1`[2] + `diabocuon_2x1`[2] + `maybaothit_2x2`[4] giữ lại
  2. `tangheodong_2x2`[4] → `maybaothit_2x2`[4] ⇒ `diaheocuon_2x1`[2] + `diaheocuon_2x1`[2] + `maybaothit_2x2`[4] giữ lại
  3. `trungga_1x1`[1] → `chennuoctuong_1x1`[1] ⇒ `chenchamtrung_1x1`[1]
  4. `daocanngan_1x2`[2] → `namduiga_1x2`[2] ⇒ `dianamduigacat_1x2`[2] + `daocanngan_1x2`[2] giữ lại
  5. `daocanngan_1x2`[2] → `hanhbaro_1x2`[2] ⇒ `diahanhbarocat_1x1`[1] + `daocanngan_1x2`[2] giữ lại + `rehanhbaro_1x1`[1] (rác)
  6. `battrong_1x1`[1] → `noicomdien_2x2`[4] ⇒ `chencom_1x1`[1] + `noicomdien_2x2`[4] giữ lại
- **Lời giải (7 lần ghép, 19 bước, `Tools/solutions/sol_175.txt`):**
  1. kéo `daocanngan_1x2` lên `namduiga_1x2`
  2. kéo `daocanngan_1x2` lên `hanhbaro_1x2`
  3. kéo `tangbodong_2x2` lên `maybaothit_2x2`
  4. kéo `tangheodong_2x2` lên `maybaothit_2x2`
  5. kéo `trungga_1x1` lên `chennuoctuong_1x1`
  6. kéo `trungga_1x1` lên `chennuoctuong_1x1`
  7. kéo `battrong_1x1` lên `noicomdien_2x2`
  → bỏ rác: `rehanhbaro_1x1`
  → 11 món lên bảng: `chenchamtrung_1x1`[1], `chenchamtrung_1x1`[1], `chencom_1x1`[1], `diabocuon_2x1`[2], `diabocuon_2x1`[2], `diacaixanh_2x1`[2], `diadauhu_1x2`[2], `diahanhbarocat_1x1`[1], `diaheocuon_2x1`[2], `diaheocuon_2x1`[2], `dianamduigacat_1x2`[2] — 18/18 ô (khít)

## L113 · lunch-b — "Italian Spaghetti" (Lunch)
- **Bảng:** 10 ô — Grid_1 5x2
- **Khay 5x5:** `nhieumiykho_1x3`[3], `noinuoc_2x2`[4], `chaokhong_2x2`[4], `batsotcachua_1x1`[1], `batphomaisatnho_1x1`[1], `thitbam_1x1`[1], `beptu_2x2`[4] (dùng 2 lần), `quatao_1x1`[1], `batbongcaixanh_2x2`[4]  → tổng 23 ô
- **Công thức (7/7 dùng được):**
  1. `noinuoc_2x2`[4] → `beptu_2x2`[4] ⇒ `noinuocsoi_2x2`[4]  _[bepTu 56 Visual]_
  2. `nhieumiykho_1x3`[3] → `noinuocsoi_2x2`[4] ⇒ `beptu_2x2`[4] + `diamiykhong_2x2`[4]  _[bepTu 56 Visual]_
  3. `chaokhong_2x2`[4] → `beptu_2x2`[4] ⇒ `chaonong_2x2`[4]  _[bepTu 56 Visual]_
  4. `batsotcachua_1x1`[1] → `chaonong_2x2`[4] ⇒ `chaosotcachua_2x2`[4]  _[bepTu 56 Visual]_
  5. `thitbam_1x1`[1] → `chaosotcachua_2x2`[4] ⇒ `beptu_2x2`[4] + `chaosotcachuathitbam_2x2`[4]  _[bepTu 56 Visual]_
  6. `chaosotcachuathitbam_2x2`[4] → `diamiykhong_2x2`[4] ⇒ `diamiysotcachua_2x2`[4]
  7. `batphomaisatnho_1x1`[1] → `diamiysotcachua_2x2`[4] ⇒ `diamiyhoanthien_2x2`[4]  _[racphomai Visual]_
- **Lời giải (6 lần ghép, 12 trạng thái khả dĩ):**
  1. #1: kéo `noinuoc_2x2` lên `beptu_2x2`
  2. #2: kéo `nhieumiykho_1x3` lên `noinuocsoi_2x2` — trả lại beptu_2x2
  3. #3: kéo `chaokhong_2x2` lên `beptu_2x2`
  4. #4: kéo `batsotcachua_1x1` lên `chaonong_2x2`
  5. #5: kéo `thitbam_1x1` lên `chaosotcachua_2x2` — beptu_2x2 hết lượt
  6. #6: kéo `chaosotcachuathitbam_2x2` lên `diamiykhong_2x2`
  → còn 4 món lên bảng: `batbongcaixanh_2x2`[4], `batphomaisatnho_1x1`[1], `diamiysotcachua_2x2`[4], `quatao_1x1`[1] — 10/10 ô (khít)

## L114 · lunch-c — "Bento Lunch Box" (Lunch)
- **Bảng:** 12 ô — Grid_1 2x2; Grid_2 2x2; Grid_3 2x1; Grid_4 2x1
- **Khay 6x7:** `batcom_2x2`[4], `khaydung_2x2`[4], `khaydung_2x2`[4], `khaydungnho_2x1`[2], `batvungden_1x1`[1], `chaovuongvabep_2x2`[4], `baquatrung_2x1`[2], `batkhong_2x2`[4], `caydanhtrung_1x2`[2], `daobepnhat_1x3`[3] (dùng 3 lần), `miengthittonkatsu_3x2`[6], `chaisotsosu_1x1`[1], `bapcainho_2x1`[2], `khaydungnho_2x1`[2]  → tổng 41 ô
- **Công thức (12/12 dùng được):**
  1. `batcom_2x2`[4] → `khaydung_2x2`[4] ⇒ `khaydungcom_2x2`[4]
  2. `batvungden_1x1`[1] → `khaydungcom_2x2`[4] ⇒ `khaydungcomvung_2x2`[4]  _[doBot Set Visual]_
  3. `daobepnhat_1x3`[3] → `miengthittonkatsu_3x2`[6] ⇒ `miengthitcat_2x2`[4] + `daobepnhat_1x3`[3] giữ lại  _[chatga Visual]_
  4. `miengthitcat_2x2`[4] → `khaydung_2x2`[4] ⇒ `khaydungthit_2x2`[4]  _[Nhet A vao B Visual]_
  5. `chaisotsosu_1x1`[1] → `khaydungthit_2x2`[4] ⇒ `khaydungthitsot_2x2`[4]  _[doSot_khayDungThit Visual]_
  6. `baquatrung_2x1`[2] → `batkhong_2x2`[4] ⇒ `batdungtrung_2x2`[4]  _[baQuaTrung 58 Visual]_
  7. `caydanhtrung_1x2`[2] → `batdungtrung_2x2`[4] ⇒ `batdungtrungdanh_2x2`[4]  _[batDungTrungDanh 58 Visual]_
  8. `batdungtrungdanh_2x2`[4] → `chaovuongvabep_2x2`[4] ⇒ `trungcuon_2x1`[2]  _[chaoRanTrungCuon Visual]_
  9. `daobepnhat_1x3`[3] → `trungcuon_2x1`[2] ⇒ `trungcuoncat_2x1`[2] + `daobepnhat_1x3`[3] giữ lại  _[daoBepNhat cat sushi Visual]_
  10. `trungcuoncat_2x1`[2] → `khaydungnho_2x1`[2] ⇒ `khaydungtrung_2x1`[2]
  11. `daobepnhat_1x3`[3] → `bapcainho_2x1`[2] ⇒ `bapcaithaisoi_2x1`[2] + `daobepnhat_1x3`[3] giữ lại  _[daoBepNhat cat sushi Visual]_
  12. `bapcaithaisoi_2x1`[2] → `khaydungnho_2x1`[2] ⇒ `khaydungbapcai_2x1`[2]
- **Lời giải (12 lần ghép, 216 trạng thái khả dĩ):**
  1. #1: kéo `batcom_2x2` lên `khaydung_2x2`
  2. #2: kéo `batvungden_1x1` lên `khaydungcom_2x2`
  3. #3: kéo `daobepnhat_1x3` lên `miengthittonkatsu_3x2`
  4. #4: kéo `miengthitcat_2x2` lên `khaydung_2x2`
  5. #5: kéo `chaisotsosu_1x1` lên `khaydungthit_2x2`
  6. #6: kéo `baquatrung_2x1` lên `batkhong_2x2`
  7. #7: kéo `caydanhtrung_1x2` lên `batdungtrung_2x2`
  8. #8: kéo `batdungtrungdanh_2x2` lên `chaovuongvabep_2x2`
  9. #9: kéo `daobepnhat_1x3` lên `trungcuon_2x1`
  10. #10: kéo `trungcuoncat_2x1` lên `khaydungnho_2x1`
  11. #11: kéo `daobepnhat_1x3` lên `bapcainho_2x1` — daobepnhat_1x3 hết lượt
  12. #12: kéo `bapcaithaisoi_2x1` lên `khaydungnho_2x1`
  → còn 4 món lên bảng: `khaydungbapcai_2x1`[2], `khaydungcomvung_2x2`[4], `khaydungthitsot_2x2`[4], `khaydungtrung_2x1`[2] — 12/12 ô (khít)

## L115 · lunch-d — "Outdoor BBQ Party" (Lunch)
- **Bảng:** 30 ô — Grid_1 6x5
- **Khay 6x6:** `daodai02_1x3`[3] (dùng 4 lần, xoay 270°), `tomhum_2x3`[6], `batsotbotoi_1x1`[1], `cayphetbo_1x2`[2] (dùng 3 lần), `nhieutomhumdat_2x2`[4], `hausong_1x1`[1], `hausong_1x1`[1], `nhieutomsong_1x2`[2], `muclato_2x3`[6], `quenuong_1x3`[3], `cuahoangde_3x2`[6]  → tổng 35 ô
- **Công thức (6/6 dùng được):**
  1. `daodai02_1x3`[3] → `tomhum_2x3`[6] ⇒ `tomhummcatdoi_1x2`[2] + `tomhummcatdoi_1x2`[2] + `daodai02_1x3`[3] giữ lại  _[daoBepNhat cat sushi Visual]_
  2. `cayphetbo_1x2`[2] → `batsotbotoi_1x1`[1] ⇒ `cayphetbotoi_1x2`[2] (dùng 2 lần) + `batsotbotoi_1x1`[1] giữ lại  _[cayPhetBoToi 59 Visual]_
  3. `cayphetbotoi_1x2`[2] → `tomhummcatdoi_1x2`[2] ⇒ `tomhumcatbotoi_1x2`[2] + `cayphetbotoi_1x2`[2] giữ lại  _[phetBo_tomHum 58 Visual]_
  4. `daodai02_1x3`[3] → `hausong_1x1`[1] ⇒ `hausongmo_1x1`[1] + `daodai02_1x3`[3] giữ lại  _[daoBepNhat cat sushi Visual]_
  5. `daodai02_1x3`[3] → `cuahoangde_3x2`[6] ⇒ `cuahoangdecang01_1x2`[2] + `cuahoangdecang02_2x1`[2] + `daodai02_1x3`[3] giữ lại  _[chatga Visual]_
  6. `nhieutomsong_1x2`[2] ⇄ `quenuong_1x3`[3] ⇒ `quenuongtom_1x3`[3]
- **Lời giải (3 lần ghép, 72 trạng thái khả dĩ):**
  1. #1: kéo `daodai02_1x3` lên `tomhum_2x3`
  2. #5: kéo `daodai02_1x3` lên `cuahoangde_3x2`
  3. #6: kéo `nhieutomsong_1x2` lên `quenuong_1x3`
  → còn 12 món lên bảng: `batsotbotoi_1x1`[1], `cayphetbo_1x2`[2], `cuahoangdecang01_1x2`[2], `cuahoangdecang02_2x1`[2], `daodai02_1x3`[3], `hausong_1x1`[1], `hausong_1x1`[1], `muclato_2x3`[6], `nhieutomhumdat_2x2`[4], `quenuongtom_1x3`[3], `tomhummcatdoi_1x2`[2], `tomhummcatdoi_1x2`[2] — 29/30 ô (dư 1)

## L116 · lunch-e — "Korean Feast" (Lunch)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x6:** `noinuocsoi02_2x2`[4], `keo_1x2`[2], `goimidong_2x2`[4], `chaodausoi_2x2`[4], `mienggacatnho_2x2`[4], `diabotchien_2x2`[4], `batsothanquoc_1x1`[1], `trungoplongdao_1x1`[1], `diarau_2x2`[4], `diakimchi_2x2`[4]  → tổng 32 ô
- **Công thức (8/8 dùng được):**
  1. `keo_1x2`[2] → `goimidong_2x2`[4] ⇒ `vatmi_2x2`[4] + `nhieugoigiavitron_1x1`[1]
  2. `vatmi_2x2`[4] → `noinuocsoi02_2x2`[4] ⇒ `diamikhong_2x2`[4]  _[noiNuocSoi 60 Visual]_
  3. `nhieugoigiavitron_1x1`[1] → `diamikhong_2x2`[4] ⇒ `diamitrongiavi_2x2`[4]
  4. `mienggacatnho_2x2`[4] → `diabotchien_2x2`[4] ⇒ `mienggalanbot_2x2`[4]
  5. `diabotchien_2x2`[4] → `mienggacatnho_2x2`[4] ⇒ `mienggalanbot_2x2`[4]
  6. `mienggalanbot_2x2`[4] → `chaodausoi_2x2`[4] ⇒ `diagaran_2x2`[4]  _[chaoDauSoi 60 Visual]_
  7. `batsothanquoc_1x1`[1] → `diagaran_2x2`[4] ⇒ `diagaransothanquoc_2x2`[4]
  8. `trungoplongdao_1x1`[1] → `diamitrongiavi_2x2`[4] ⇒ `diamitrongiavitrung_2x2`[4]  _[Nhet A vao B Visual]_
- **Lời giải (7 lần ghép, 20 trạng thái khả dĩ):**
  1. #1: kéo `keo_1x2` lên `goimidong_2x2`
  2. #2: kéo `vatmi_2x2` lên `noinuocsoi02_2x2`
  3. #3: kéo `nhieugoigiavitron_1x1` lên `diamikhong_2x2`
  4. #4: kéo `mienggacatnho_2x2` lên `diabotchien_2x2`
  5. #6: kéo `mienggalanbot_2x2` lên `chaodausoi_2x2`
  6. #7: kéo `batsothanquoc_1x1` lên `diagaran_2x2`
  7. #8: kéo `trungoplongdao_1x1` lên `diamitrongiavi_2x2`
  → còn 4 món lên bảng: `diagaransothanquoc_2x2`[4], `diakimchi_2x2`[4], `diamitrongiavitrung_2x2`[4], `diarau_2x2`[4] — 16/16 ô (khít)

## L117 · brunch-a — "Fish'n Chip" (Brunch Meal)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 5x4:** `miengphilecattuyetcat_2x1`[2], `nhieukhoaitaynguyenvo_2x1`[2], `daongan_1x2`[2] (dùng 2 lần), `daonaovo_1x2`[2], `batbotuotchien_2x2`[4], `noidauchien_2x2`[4] (dùng 2 lần), `chanhvangcat_1x1`[1]  → tổng 17 ô
- **Công thức (6/6 dùng được):**
  1. `daonaovo_1x2`[2] → `nhieukhoaitaynguyenvo_2x1`[2] ⇒ `nhieukhoaitaygotvo_2x1`[2]
  2. `daongan_1x2`[2] → `nhieukhoaitaygotvo_2x1`[2] ⇒ `nhieukhoaitaycatdoc_2x1`[2]
  3. `miengphilecattuyetcat_2x1`[2] → `batbotuotchien_2x2`[4] ⇒ `catambot_2x1`[2]
  4. `catambot_2x1`[2] → `noidauchien_2x2`[4] ⇒ `hopgiayboccachienbot_2x1`[2] + `noidauchien_2x2`[4] giữ lại
  5. `nhieukhoaitaycatdoc_2x1`[2] → `noidauchien_2x2`[4] ⇒ `hopgiaybockhoaitaycat_2x1`[2] + `noidauchien_2x2`[4] giữ lại
  6. `chanhvangcat_1x1`[1] → `hopgiayboccachienbot_2x1`[2] ⇒ `hopgiayboccachanhvang_2x1`[2]
- **Lời giải (5 lần ghép, 16 trạng thái khả dĩ):**
  1. #1: kéo `daonaovo_1x2` lên `nhieukhoaitaynguyenvo_2x1`
  2. #2: kéo `daongan_1x2` lên `nhieukhoaitaygotvo_2x1`
  3. #3: kéo `miengphilecattuyetcat_2x1` lên `batbotuotchien_2x2`
  4. #4: kéo `catambot_2x1` lên `noidauchien_2x2`
  5. #5: kéo `nhieukhoaitaycatdoc_2x1` lên `noidauchien_2x2` — noidauchien_2x2 hết lượt
  → còn 3 món lên bảng: `chanhvangcat_1x1`[1], `hopgiayboccachienbot_2x1`[2], `hopgiaybockhoaitaycat_2x1`[2] — 5/6 ô (dư 1)

## L118 · brunch-b — "Oatmeal" (Brunch Meal)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 5x6:** `tosulon_3x3`[9], `goiyenmachanlien_2x2`[4], `quachuoiconvo_1x2`[2], `nhieuquablueberry_1x1`[1], `nhieuquadautaycatdoi_1x1`[1], `hopsuachuhylap_2x1`[2], `daongan_1x2`[2]  → tổng 21 ô
- **Công thức (17/17 dùng được):**
  1. `daongan_1x2`[2] → `quachuoiconvo_1x2`[2] ⇒ `nhieuchuoicat_1x2`[2]
  2. `goiyenmachanlien_2x2`[4] → `tosulon_3x3`[9] ⇒ `toyenmach_3x3`[9]
  3. `hopsuachuhylap_2x1`[2] → `tosulon_3x3`[9] ⇒ `tosuachua_3x3`[9]
  4. `hopsuachuhylap_2x1`[2] → `toyenmach_3x3`[9] ⇒ `toyenmachsuachua_3x3`[9]
  5. `goiyenmachanlien_2x2`[4] → `tosuachua_3x3`[9] ⇒ `toyenmachsuachua_3x3`[9]
  6. `nhieuchuoicat_1x2`[2] → `toyenmachsuachua_3x3`[9] ⇒ `toyenmachsuachuoi_3x3`[9]
  7. `nhieuquablueberry_1x1`[1] → `toyenmachsuachua_3x3`[9] ⇒ `toyenmachsuaberry_3x3`[9]
  8. `nhieuquadautaycatdoi_1x1`[1] → `toyenmachsuachua_3x3`[9] ⇒ `toyenmachsuadautay_3x3`[9]
  9. `nhieuquablueberry_1x1`[1] → `toyenmachsuachuoi_3x3`[9] ⇒ `toyenmachsuachuoiberry_3x3`[9]
  10. `nhieuquadautaycatdoi_1x1`[1] → `toyenmachsuachuoi_3x3`[9] ⇒ `toyenmachsuachuoidau_3x3`[9]
  11. `nhieuchuoicat_1x2`[2] → `toyenmachsuaberry_3x3`[9] ⇒ `toyenmachsuachuoiberry_3x3`[9]
  12. `nhieuquadautaycatdoi_1x1`[1] → `toyenmachsuaberry_3x3`[9] ⇒ `toyenmachsuadauberry_3x3`[9]
  13. `nhieuchuoicat_1x2`[2] → `toyenmachsuadautay_3x3`[9] ⇒ `toyenmachsuachuoidau_3x3`[9]
  14. `nhieuquablueberry_1x1`[1] → `toyenmachsuadautay_3x3`[9] ⇒ `toyenmachsuadauberry_3x3`[9]
  15. `nhieuquadautaycatdoi_1x1`[1] → `toyenmachsuachuoiberry_3x3`[9] ⇒ `toyenmachhoanthien_3x3`[9]
  16. `nhieuquablueberry_1x1`[1] → `toyenmachsuachuoidau_3x3`[9] ⇒ `toyenmachhoanthien_3x3`[9]
  17. `nhieuchuoicat_1x2`[2] → `toyenmachsuadauberry_3x3`[9] ⇒ `toyenmachhoanthien_3x3`[9]
- **Lời giải (4 lần ghép, 48 trạng thái khả dĩ):**
  1. #1: kéo `daongan_1x2` lên `quachuoiconvo_1x2`
  2. #2: kéo `goiyenmachanlien_2x2` lên `tosulon_3x3`
  3. #4: kéo `hopsuachuhylap_2x1` lên `toyenmach_3x3`
  4. #7: kéo `nhieuquablueberry_1x1` lên `toyenmachsuachua_3x3`
  → còn 3 món lên bảng: `nhieuchuoicat_1x2`[2], `nhieuquadautaycatdoi_1x1`[1], `toyenmachsuaberry_3x3`[9] — 12/12 ô (khít)

## L119 · brunch-c — "Simple Breakfast" (Brunch Meal)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x5:** `latbanhminuong_2x2`[4], `chaokembepkieuanh_3x3`[9] (dùng 1 lần), `khaytrungsong_2x2`[4], `nhieumiengbaconsong_3x1`[3], `xucxichran_1x2`[2], `chaidauoliu_1x1`[1]  → tổng 23 ô
- **Công thức (3/3 dùng được):**
  1. `khaytrungsong_2x2`[4] → `chaorandauan_3x3`[9] ⇒ `motquatrungopla_2x2`[4] + `chaorandauan_3x3`[9] giữ lại
  2. `nhieumiengbaconsong_3x1`[3] → `chaorandauan_3x3`[9] ⇒ `nhieumiengbaconchin_2x1`[2] + `chaorandauan_3x3`[9] giữ lại
  3. `chaidauoliu_1x1`[1] → `chaokembepkieuanh_3x3`[9] ⇒ `chaorandauan_3x3`[9] (dùng 2 lần)
- **Lời giải (3 lần ghép, 5 trạng thái khả dĩ):**
  1. #3: kéo `chaidauoliu_1x1` lên `chaokembepkieuanh_3x3`
  2. #1: kéo `khaytrungsong_2x2` lên `chaorandauan_3x3`
  3. #2: kéo `nhieumiengbaconsong_3x1` lên `chaorandauan_3x3` — chaorandauan_3x3 hết lượt
  → còn 4 món lên bảng: `latbanhminuong_2x2`[4], `motquatrungopla_2x2`[4], `nhieumiengbaconchin_2x1`[2], `xucxichran_1x2`[2] — 12/16 ô (dư 4)

## L120 · brunch-d — "ColdCut" (Brunch Meal)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 4x4:** `daongan_1x2`[2] (dùng 3 lần), `binhquaoliungam_1x2`[2], `batkhong_1x1`[1], `cucphomaicheddarlon_2x1`[2], `nhieubanhcrackervuong_1x2`[2], `cayxucxichsalami_2x1`[2], `duilonmuoi_2x2`[4]  → tổng 15 ô
- **Công thức (4/4 dùng được):**
  1. `daongan_1x2`[2] → `cayxucxichsalami_2x1`[2] ⇒ `nhieumiengxucxichsalamicatlat_2x1`[2] + `daongan_1x2`[2] giữ lại
  2. `daongan_1x2`[2] → `cucphomaicheddarlon_2x1`[2] ⇒ `nhieuphomaicheddarcatvuongnho_1x1`[1] + `daongan_1x2`[2] giữ lại
  3. `daongan_1x2`[2] → `duilonmuoi_2x2`[4] ⇒ `nhieumiengthitmuoicat_2x1`[2] + `daongan_1x2`[2] giữ lại
  4. `binhquaoliungam_1x2`[2] → `batkhong_1x1`[1] ⇒ `batquaoliungam_1x1`[1]
- **Lời giải (2 lần ghép, 16 trạng thái khả dĩ):**
  1. #2: kéo `daongan_1x2` lên `cucphomaicheddarlon_2x1`
  2. #3: kéo `daongan_1x2` lên `duilonmuoi_2x2`
  → còn 7 món lên bảng: `batkhong_1x1`[1], `binhquaoliungam_1x2`[2], `cayxucxichsalami_2x1`[2], `daongan_1x2`[2], `nhieubanhcrackervuong_1x2`[2], `nhieumiengthitmuoicat_2x1`[2], `nhieuphomaicheddarcatvuongnho_1x1`[1] — 12/12 ô (khít)

## L121 · afternoonbreak-a — "Farmhouse Apple Tea" (Afternoon Break)
- _Level 93, thiết kế lại 2026-12-18 (bánh táo, bánh cuộn quế, trà táo; giữ lò nướng khoá; bản cũ dư 3 ô)_
- **Bảng:** 12 ô — Grid_1 4x3 (mặt bàn gỗ trang trại có khăn trải giữa)
- **Khay 7x5:** `lonuong_2x2` (khoá, dùng 2 lần), `rotaodo_2x2`, `khuondebanh_2x2`, `khaybotcuonque_2x2`, `dao_1x2` (dùng 2 lần), `amtranong_1x2`, `lobotque_1x1`, `quataoxanh_1x1`, `tuitraden_1x1`, `batcaramelmuoi_1x1`, `tachtrasu_1x1` ×2, `binhsuanho_1x1`, `khananggap_1x1`
- **Công thức (9/9 dùng được, 9 lần ghép):**
  1. `dao_1x2` → `rotaodo_2x2` ⇒ `battaothai_1x1` + dao giữ lại
  2. `lobotque_1x1` → `battaothai_1x1` ⇒ `nhantaoque_1x1`
  3. `nhantaoque_1x1` → `khuondebanh_2x2` ⇒ `banhtaosong_2x2`
  4. `banhtaosong_2x2` → `lonuong_2x2` ⇒ `banhtaonuong_2x2` + lò giữ lại
  5. `batcaramelmuoi_1x1` → `banhtaonuong_2x2` ⇒ `banhtaocaramel_2x2`
  6. `khaybotcuonque_2x2` → `lonuong_2x2` ⇒ `diabanhcuonque_2x1` + lò (hết lượt)
  7. `dao_1x2` → `quataoxanh_1x1` ⇒ `lattao_1x1` + dao (hết lượt)
  8. `tuitraden_1x1` → `amtranong_1x2` ⇒ `amtraden_1x2`
  9. `lattao_1x1` → `amtraden_1x2` ⇒ `amtratao_1x2`
- **Lời giải (9 lần ghép, 16 bước):** xem `Tools/solutions/sol_121.txt`
  → bánh táo caramel (4), ấm trà táo (2), bánh cuộn quế (2), 2 tách trà, bình sữa, khăn ăn — 12/12 ô (khít)

## L122 · afternoonbreak-b — "Charcuterie Board" (Afternoon Break)
- _Level 91, thiết kế lại 2026-12-18 (thớt đồ nguội phô mai; bản cũ dư 2 ô)_
- **Bảng:** 12 ô — Grid_1 4x3 (thớt gỗ có tay cầm)
- **Khay 6x4:** `banhphomaitron_2x2`, `khucsalami_1x3`, `daophomai_1x2` (dùng 2 lần), `hopbanhquygion_2x1`, `chumnho_1x2`, `humutsung_1x1`, `chensutrong_1x1`, `lomatong_1x1`, `goitamxien_1x1`, `batoliu_1x1`, `bathatoccho_1x1`, `dautay_1x1`  → tổng 20 ô
- **Công thức (5/5 dùng được, 5 lần ghép):**
  1. `daophomai_1x2` → `banhphomaitron_2x2` ⇒ `phomaicatmui_1x2` + dao giữ lại
  2. `daophomai_1x2` → `khucsalami_1x3` ⇒ `salamithailat_1x2` + dao (hết lượt)
  3. `humutsung_1x1` → `chensutrong_1x1` ⇒ `chenmutsung_1x1`
  4. `lomatong_1x1` → `phomaicatmui_1x2` ⇒ `phomairuoimat_1x2`
  5. `goitamxien_1x1` → `batoliu_1x1` ⇒ `oliuxienque_1x1`
- **Lời giải (5 lần ghép, 13 bước):** xem `Tools/solutions/sol_122.txt`
  → phô mai rưới mật, salami, bánh quy, nho (2 ô mỗi món), chén mứt, ô liu xiên, hạt óc chó, dâu tây — 12/12 ô (khít)

## L123 · afternoonbreak-c — "Matcha Cafe" (Afternoon Break)
- _Level 92, thiết kế lại 2026-12-18 (quầy cà phê: cappuccino, matcha, trà hoa nhài; giữ máy pha khoá)_
- **Bảng:** 8 ô — Grid_1 4x2 (khay gỗ phục vụ)
- **Khay 6x4:** `mayphacafe_2x2` (khoá, dùng 2 lần), `amnuocnong_1x2` (dùng 2 lần), `diabanhquymatcha_2x1`, `taypha_1x1`, `casua_1x1`, `chenchawan_1x1`, `hopbotmatcha_1x1`, `choitrechasen_1x1`, `tuitrahoanhai_1x1`, `cocthuytinhtrong_1x1`, `huduong_1x1`, `lohoanho_1x1`, `diamochi_1x1`
- **Công thức (8/8 dùng được, 8 lần ghép):**
  1. `taypha_1x1` → `mayphacafe_2x2` ⇒ `tachespresso_1x1` + máy giữ lại
  2. `casua_1x1` → `mayphacafe_2x2` ⇒ `casuadanhbot_1x1` + máy (hết lượt)
  3. `casuadanhbot_1x1` → `tachespresso_1x1` ⇒ `cappuccino_1x1`
  4. `amnuocnong_1x2` → `chenchawan_1x1` ⇒ `chennuocnong_1x1` + ấm giữ lại
  5. `hopbotmatcha_1x1` → `chennuocnong_1x1` ⇒ `chenmatcha_1x1`
  6. `choitrechasen_1x1` → `chenmatcha_1x1` ⇒ `matchadanhbot_1x1`
  7. `tuitrahoanhai_1x1` → `cocthuytinhtrong_1x1` ⇒ `coccotuitra_1x1`
  8. `amnuocnong_1x2` → `coccotuitra_1x1` ⇒ `coctrahoanhai_1x1` + ấm (hết lượt)
- **Lời giải (8 lần ghép, 15 bước):** xem `Tools/solutions/sol_123.txt`
  → cappuccino, matcha đánh bọt, trà hoa nhài, đĩa bánh quy (2), hũ đường, lọ hoa, đĩa mochi — 8/8 ô (khít)

## L124 · afternoonbreak-d — "Mini S'Mores Board" (Afternoon Break)
- **Bảng:** 9 ô — Grid_1 3x3
- **Khay 4x4:** `keo03_1x2`[2] (dùng 2 lần), `hopbanhgrahamcrackers_2x2`[4], `tuikeomarshmellowlon_2x2`[4], `diabanhoreomixvi_1x2`[2], `diathanhsocola_2x1`[2]  → tổng 14 ô
- **Công thức (2/2 dùng được):**
  1. `keo03_1x2`[2] → `hopbanhgrahamcrackers_2x2`[4] ⇒ `diabanhquygrahamcrackers_1x2`[2] + `keo03_1x2`[2] giữ lại
  2. `keo03_1x2`[2] → `tuikeomarshmellowlon_2x2`[4] ⇒ `diakeomarshmellowlon_2x1`[2] + `keo03_1x2`[2] giữ lại
- **Lời giải (2 lần ghép, 4 trạng thái khả dĩ):**
  1. #1: kéo `keo03_1x2` lên `hopbanhgrahamcrackers_2x2`
  2. #2: kéo `keo03_1x2` lên `tuikeomarshmellowlon_2x2` — keo03_1x2 hết lượt
  → còn 4 món lên bảng: `diabanhoreomixvi_1x2`[2], `diabanhquygrahamcrackers_1x2`[2], `diakeomarshmellowlon_2x1`[2], `diathanhsocola_2x1`[2] — 8/9 ô (dư 1)

## L125 · campcook-a — "Campfire Feast" (Camp Cook)
- **Bảng:** 20 ô — Grid_1 5x4
- **Khay 8x5:** `noidausoibepcamping_3x3`[9] (công cụ, 2 lượt), `tocanhgasong_2x2`[4], `khoaitaycat_2x1`[2], `chaisotcay_1x2`[2], `banhtortilla_2x2`[4], `phomaibao_1x1`[1], `coctrong_1x1`[1], `goicacao_1x1`[1], `binhgiunhiet_1x2`[2], `batsalad_2x2`[4], `xienxucxich_3x1`[3]  → tổng 33 ô
- **Công thức (5/5 dùng được, một chiều, reskin Neat Pack 2026-12-16):**
  1. `tocanhgasong_2x2` → `noidausoibepcamping_3x3` (giữ, trừ 1 lượt) ⇒ `tocanhgachien_2x2`
  2. `khoaitaycat_2x1` → `noidausoibepcamping_3x3` (giữ, hết lượt thì mất) ⇒ `khoaichien_2x1`
  3. `chaisotcay_1x2` → `tocanhgachien_2x2` ⇒ `diabuffalowings_2x2`
  4. `phomaibao_1x1` → `banhtortilla_2x2` ⇒ `dianachos_2x2`
  5. `goicacao_1x1` → `coctrong_1x1` ⇒ `coccacao_1x1`
- **Lời giải (5 lần ghép, 12 bước):** #1, #2 (bếp hết lượt), #3, #4, #5
  → còn 7 món lên bảng: `diabuffalowings_2x2`[4], `dianachos_2x2`[4], `batsalad_2x2`[4], `xienxucxich_3x1`[3], `khoaichien_2x1`[2], `binhgiunhiet_1x2`[2], `coccacao_1x1`[1] — 20/20 ô (khít)

## L126 · campcook-b — "Riverside BBQ" (Camp Cook)
- **Bảng:** 20 ô — Grid_1 5x4; `vinuongbepthan_2x2` KHOÁ sẵn ở Grid_1(0,2), dùng 3 lần
- **Khay 7x5:** `suonheo_2x1`[2], `sotbbqkemcayphet_1x1`[1], `mangtaysong_2x1`[2], `bapsong_2x1`[2], `quexientrong_2x1`[2], `raucuthai_1x1`[1], `coctra_1x1`[1], `latchanh_1x1`[1], `khoaitaybi_2x2`[4], `hopmuoitieu_1x2`[2], `banhmibaguette_3x1`[3], `diacachua_2x1`[2]  → tổng 23 ô
- **Công thức (6/6 dùng được, một chiều, reskin Neat Pack 2026-12-16):**
  1. `sotbbqkemcayphet_1x1` → `suonheo_2x1` ⇒ `suonheolonphetsot_2x1`
  2. `suonheolonphetsot_2x1` → `vinuongbepthan_2x2` (giữ, trừ lượt) ⇒ `suonheolonphetsotnuong_2x1` (hiện cạnh vỉ trên bảng)
  3. `mangtaysong_2x1` → `vinuongbepthan_2x2` ⇒ `mangtaynuong_2x1`
  4. `bapsong_2x1` → `vinuongbepthan_2x2` (lượt cuối, vỉ biến mất) ⇒ `bapnuong_2x1`
  5. `raucuthai_1x1` → `quexientrong_2x1` ⇒ `xienraucu_2x1`
  6. `latchanh_1x1` → `coctra_1x1` ⇒ `coctrachanh_1x1`
- **Lời giải (6 lần ghép, 12 bước):** #1 → #2, #3, #4 (vỉ hết lượt), #5, #6
  → 9 món trên bảng: 3 món nướng + `xienraucu_2x1`, `coctrachanh_1x1`, `khoaitaybi_2x2`, `hopmuoitieu_1x2`, `banhmibaguette_3x1`, `diacachua_2x1` — 20/20 ô (khít)

## L127 · campcook-c — "Crispy Bites" (Camp Cook)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 7x5:** `haicuhanhtay_2x1`[2], `daongan_2x1`[2] (công cụ, 2 lượt), `khoaitay_2x1`[2], `batbotuotchien_2x2`[4], `noidausoibepcamping_2x2`[4] (KHOÁ, công cụ 2 lượt), `khaychamtrong_2x1`[2], `batsottuongca_1x1`[1], `batsotmayo_1x1`[1], `diaxucxich_2x2`[4], `giobanhmitoi_2x1`[2], `haicocnuoc_2x1`[2]  → tổng 26 ô
- **Công thức (7/7 dùng được, một chiều, reskin Neat Pack 2026-12-16):**
  1. `daongan_2x1` → `haicuhanhtay_2x1` ⇒ `nhieuhanhtaycatvong_2x2` (dao giữ, trừ lượt)
  2. `daongan_2x1` → `khoaitay_2x1` ⇒ `khoaicatmui_2x1` (dao hết lượt)
  3. `nhieuhanhtaycatvong_2x2` → `batbotuotchien_2x2` ⇒ `nhieuhanhtaycatvongtambot_2x2`
  4. `nhieuhanhtaycatvongtambot_2x2` → `noidausoibepcamping_2x2` ⇒ `roonionrings_2x2` (nồi giữ, trừ lượt)
  5. `khoaicatmui_2x1` → `noidausoibepcamping_2x2` ⇒ `khoaimuichien_2x1` (nồi hết lượt)
  6. `batsottuongca_1x1` → `khaychamtrong_2x1` ⇒ `khaychamtuongca_2x1`
  7. `batsotmayo_1x1` → `khaychamtuongca_2x1` ⇒ `khaychamday_2x1`
- **Lời giải (7 lần ghép, 13 bước):** #1 → #3 → #4 (onion rings), #2 → #5 (khoai múi), #6 → #7 (khay chấm)
  → còn 6 món lên bảng: `roonionrings_2x2`[4], `diaxucxich_2x2`[4], `khoaimuichien_2x1`[2], `khaychamday_2x1`[2], `giobanhmitoi_2x1`[2], `haicocnuoc_2x1`[2] — 16/16 ô (khít)

## L128 · campcook-d — "Cozy Stew" (Camp Cook)
- **Bảng:** 20 ô — Grid_1 5x4 (bếp lửa đá chữ nhật có vỉ)
- **Khay 8x5:** `noigangnuocsoi_3x3`[9], `londaudomo_1x1`[1], `loncachuamo01_1x1`[1], `batotchuongxanhdo_2x1`[2], `diatthitbobam_2x1`[2], `chaogangtrong_2x2`[4], `botngo_2x1`[2], `bo_1x1`[1], `quexienkeo_2x1`[2], `keodeo_1x1`[1], `banhquy_1x1`[1], `amcaphe_2x1`[2], `goicaphe_1x1`[1], `chongbatmen_3x1`[3]  → tổng 32 ô
- **Công thức (37, một chiều, reskin Neat Pack 2026-12-16):**
  - Nồi chili (giữ nguyên 32 luật cũ): đậu, cà chua, ớt chuông, thịt bò băm thả vào `noigangnuocsoi_3x3` theo thứ tự tuỳ ý, qua 14 nồi trung gian ⇒ `noichilli_3x3`
  - `botngo_2x1` → `chaogangtrong_2x2` ⇒ `chaobanhngo_2x2`; `bo_1x1` → `chaobanhngo_2x2` ⇒ `banhngophetbo_2x2`
  - `keodeo_1x1` → `quexienkeo_2x1` ⇒ `xienkeodeo_2x1`; `banhquy_1x1` → `xienkeodeo_2x1` ⇒ `smores_2x1`
  - `goicaphe_1x1` → `amcaphe_2x1` ⇒ `amcapheday_2x1`
- **Lời giải (9 lần ghép, 14 bước):** đậu → cà chua → ớt → thịt vào nồi; bột ngô → bơ; kẹo dẻo → bánh quy; cà phê
  → 5 món lên bảng: `noichilli_3x3`[9], `banhngophetbo_2x2`[4], `smores_2x1`[2], `amcapheday_2x1`[2], `chongbatmen_3x1`[3] — 20/20 ô (khít)

## L129 · eventgift-a — "Event Gift A" (Event Gift)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 5x4:** `vayngucotag_3x2`[6], `lokemduongda_1x1`[1], `chainuochoa_1x2`[2], `hopquarong_1x1`[1], `daybuoctocscrunchie_1x1`[1], `daydaivayngu_2x1`[2], `keo03_1x2`[2]  → tổng 15 ô
- **Công thức (3/3 dùng được):**
  1. `keo03_1x2`[2] → `vayngucotag_3x2`[6] ⇒ `vayngudacattag_3x2`[6] + `tagvay_1x1`[1] (rác)
  2. `daydaivayngu_2x1`[2] ⇄ `vayngudacattag_3x2`[6] ⇒ `vayngudagapgon_3x2`[6]
  3. `lokemduongda_1x1`[1] → `hopquarong_1x1`[1] ⇒ `lokemduongdatronghopqua_1x1`[1]
- **Lời giải (2 lần ghép, 6 trạng thái khả dĩ):**
  1. #1: kéo `keo03_1x2` lên `vayngucotag_3x2` — tagvay_1x1 → thùng rác
  2. #3: kéo `lokemduongda_1x1` lên `hopquarong_1x1`
  → còn 5 món lên bảng: `chainuochoa_1x2`[2], `daybuoctocscrunchie_1x1`[1], `daydaivayngu_2x1`[2], `lokemduongdatronghopqua_1x1`[1], `vayngudacattag_3x2`[6] — 12/12 ô (khít)

## L130 · eventgift-b — "Event Gift D" (Event Gift)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 5x4:** `cuonlento_2x2`[4], `2quedanlen_1x2`[2], `photosheetco2tamanhdoc_1x2`[2], `keo02_1x2`[2], `bitmat_2x1`[2], `nenthom03_1x1`[1], `khung4anhcosan2anh_2x2`[4], `soiruybangbuockhan_2x1`[2]  → tổng 19 ô
- **Công thức (7/7 dùng được):**
  1. `2quedanlen_1x2`[2] ⇄ `cuonlento_2x2`[4] ⇒ `khanlendadanxong_2x3`[6]
  2. `soiruybangbuockhan_2x1`[2] ⇄ `khanlendadanxong_2x3`[6] ⇒ `khanlendabuocruybang_2x3`[6]
  3. `keo02_1x2`[2] ⇄ `photosheetco2tamanhdoc_1x2`[2] ⇒ `tamanhroi01_1x1`[1] + `tamanhroi02_1x1`[1]
  4. `tamanhroi02_1x1`[1] ⇄ `khung4anhcosan2anh_2x2`[4] ⇒ `khung4anhcosan3anh01_2x2`[4]
  5. `tamanhroi01_1x1`[1] ⇄ `khung4anhcosan2anh_2x2`[4] ⇒ `khung4anhcosan3anh02_2x2`[4]
  6. `tamanhroi02_1x1`[1] ⇄ `khung4anhcosan3anh02_2x2`[4] ⇒ `khung4anhdaydu_2x2`[4]
  7. `tamanhroi01_1x1`[1] ⇄ `khung4anhcosan3anh01_2x2`[4] ⇒ `khung4anhdaydu_2x2`[4]
- **Lời giải (2 lần ghép, 18 trạng thái khả dĩ):**
  1. #3: kéo `keo02_1x2` lên `photosheetco2tamanhdoc_1x2`
  2. #4: kéo `tamanhroi02_1x1` lên `khung4anhcosan2anh_2x2`
  → còn 7 món lên bảng: `2quedanlen_1x2`[2], `bitmat_2x1`[2], `cuonlento_2x2`[4], `khung4anhcosan3anh01_2x2`[4], `nenthom03_1x1`[1], `soiruybangbuockhan_2x1`[2], `tamanhroi01_1x1`[1] — 16/16 ô (khít)

## L131 · eventgift-c — "Event Gift C" (Event Gift)
- **Bảng:** 24 ô — Grid_1 2x3; Grid_2 2x3; Grid_3 2x2; Grid_4 2x2; Grid_5 1x4
- **Khay 6x5:** `bangphanthieu01_2x2`[4], `phanhong01_1x1`[1], `phando01_1x1`[1], `goimatna_2x2`[4], `luocgoto_1x2`[2], `chailankhumui01_1x2`[2], `damassage_1x2`[2], `bangdo_2x1`[2], `son02_1x2`[2], `kepmi_2x1`[2], `doimigia_1x1`[1], `khaydungmigiathieu_2x2`[4]  → tổng 27 ô
- **Công thức (5/5 dùng được):**
  1. `phanhong01_1x1`[1] → `bangphanthieu01_2x2`[4] ⇒ `bangphanhong01_2x2`[4]
  2. `phando01_1x1`[1] → `bangphanthieu01_2x2`[4] ⇒ `bangphando01_2x2`[4]
  3. `phando01_1x1`[1] → `bangphanhong01_2x2`[4] ⇒ `bangphandohong01_2x2`[4]
  4. `phanhong01_1x1`[1] → `bangphando01_2x2`[4] ⇒ `bangphandohong01_2x2`[4]
  5. `doimigia_1x1`[1] → `khaydungmigiathieu_2x2`[4] ⇒ `khaydungmigia_2x2`[4]
- **Lời giải (3 lần ghép, 10 trạng thái khả dĩ):**
  1. #1: kéo `phanhong01_1x1` lên `bangphanthieu01_2x2`
  2. #3: kéo `phando01_1x1` lên `bangphanhong01_2x2`
  3. #5: kéo `doimigia_1x1` lên `khaydungmigiathieu_2x2`
  → còn 9 món lên bảng: `bangdo_2x1`[2], `bangphandohong01_2x2`[4], `chailankhumui01_1x2`[2], `damassage_1x2`[2], `goimatna_2x2`[4], `kepmi_2x1`[2], `khaydungmigia_2x2`[4], `luocgoto_1x2`[2], `son02_1x2`[2] — 24/24 ô (khít)

## L132 · eventgift-d — "Event Gift B" (Event Gift)
- **Bảng:** 30 ô — Grid_1 3x5; Grid_2 3x5
- **Khay 7x7:** `aokhoacbo01_2x2`[4], `quanbo02_2x2`[4], `vaybinhan01_2x3`[6], `banla01_2x2`[4], `tattrai_1x2`[2], `tattphai_1x2`[2], `nuochoaxitquancao01_1x2`[2], `hopdepmo01_2x2`[4], `naphopdep01_2x2`[4], `thobong_2x3`[6]  → tổng 38 ô
- **Công thức (6/6 dùng được):**
  1. `aokhoacbo01_2x2`[4] → `quanbo02_2x2`[4] ⇒ `aoquanbo01_2x2`[4]
  2. `quanbo02_2x2`[4] → `aokhoacbo01_2x2`[4] ⇒ `aoquanbo01_2x2`[4]
  3. `tattrai_1x2`[2] → `tattphai_1x2`[2] ⇒ `doitat_1x2`[2]
  4. `tattphai_1x2`[2] → `tattrai_1x2`[2] ⇒ `doitat_1x2`[2]
  5. `naphopdep01_2x2`[4] → `hopdepmo01_2x2`[4] ⇒ `hopdepdong01_2x2`[4]
  6. `banla01_2x2`[4] → `vaybinhan01_2x3`[6] ⇒ `vayphanggap_2x2`[4]
- **Lời giải (2 lần ghép, 16 trạng thái khả dĩ):**
  1. #1: kéo `aokhoacbo01_2x2` lên `quanbo02_2x2`
  2. #5: kéo `naphopdep01_2x2` lên `hopdepmo01_2x2`
  → còn 8 món lên bảng: `aoquanbo01_2x2`[4], `banla01_2x2`[4], `hopdepdong01_2x2`[4], `nuochoaxitquancao01_1x2`[2], `tattphai_1x2`[2], `tattrai_1x2`[2], `thobong_2x3`[6], `vaybinhan01_2x3`[6] — 30/30 ô (khít)

## L133 · fastfood-e — "Crispy Nuggets" (Fast Food)
- **Bảng:** 8 ô — Grid_1 4x2
- **Khay 5x5:** `tuiucgacatvuong_2x2`[4], `keothucpham_2x1`[2], `tobotuot_2x2`[4], `chaodausoi01_3x3`[9] (KHÓA), `banhcheeseburger_2x2`[4]  → tổng 23 ô
- **Công thức (3/3 dùng được):**
  1. `keothucpham_2x1`[2] → `tuiucgacatvuong_2x2`[4] ⇒ `nhieumienggacatmiengvuong_2x2`[4]
  2. `nhieumienggacatmiengvuong_2x2`[4] → `tobotuot_2x2`[4] ⇒ `nhieumiengucgatambot_2x2`[4]
  3. `nhieumiengucgatambot_2x2`[4] → `chaodausoi01_3x3`[9] ⇒ `hopdungganugget_2x2`[4]
- **Lời giải (3 lần ghép, 4 trạng thái khả dĩ):**
  1. #1: kéo `keothucpham_2x1` lên `tuiucgacatvuong_2x2`
  2. #2: kéo `nhieumienggacatmiengvuong_2x2` lên `tobotuot_2x2`
  3. #3: kéo `nhieumiengucgatambot_2x2` lên `chaodausoi01_3x3`
  → còn 2 món lên bảng: `banhcheeseburger_2x2`[4], `hopdungganugget_2x2`[4] — 8/8 ô (khít)

## L134 · fastfood-f — "Cheesy Mac" (Fast Food)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 5x5:** `batnuiluoc01_2x2`[4], `noibepkhong_2x2`[4] (KHÓA), `nhieuloaiphomainguyen_2x1`[2], `caybaophomai_1x2`[2], `chaikemsua_1x1`[1], `lonuongvuong02_3x3`[9] (KHÓA)  → tổng 22 ô
- **Công thức (14/14 dùng được):**
  1. `caybaophomai_1x2`[2] ⇄ `nhieuloaiphomainguyen_2x1`[2] ⇒ `dianhieuloaiphomaibaosoi_2x1`[2]
  2. `dianhieuloaiphomaibaosoi_2x1`[2] → `noibepkhong_2x2`[4] ⇒ `noiphomai01_2x2`[4] (KHÓA)
  3. `chaikemsua_1x1`[1] → `noibepkhong_2x2`[4] ⇒ `noikemsua_2x2`[4] (KHÓA)
  4. `chaikemsua_1x1`[1] → `noiphomai01_2x2`[4] ⇒ `noisotphomaichay_2x2`[4] (KHÓA)
  5. `dianhieuloaiphomaibaosoi_2x1`[2] → `noikemsua_2x2`[4] ⇒ `noisotphomaichay_2x2`[4] (KHÓA)
  6. `batnuiluoc01_2x2`[4] → `noisotphomaichay_2x2`[4] ⇒ `khaynuisotphomai_3x2`[6]
  7. `khaynuisotphomai_3x2`[6] → `lonuongvuong02_3x3`[9] ⇒ `khaymacncheese_3x2`[6]
  8. `batnuiluoc01_2x2`[4] → `noibepkhong_2x2`[4] ⇒ `noinui_2x2`[4] (KHÓA)
  9. `chaikemsua_1x1`[1] → `noinui_2x2`[4] ⇒ `noinuisua_2x2`[4] (KHÓA)
  10. `dianhieuloaiphomaibaosoi_2x1`[2] → `noinui_2x2`[4] ⇒ `noinuiphomai_2x2`[4] (KHÓA)
  11. `chaikemsua_1x1`[1] → `noinuiphomai_2x2`[4] ⇒ `khaynuisotphomai_3x2`[6]
  12. `dianhieuloaiphomaibaosoi_2x1`[2] → `noinuisua_2x2`[4] ⇒ `khaynuisotphomai_3x2`[6]
  13. `batnuiluoc01_2x2`[4] → `noiphomai01_2x2`[4] ⇒ `noinuiphomai_2x2`[4] (KHÓA)
  14. `batnuiluoc01_2x2`[4] → `noikemsua_2x2`[4] ⇒ `noinuisua_2x2`[4] (KHÓA)
- **Lời giải (5 lần ghép, 27 trạng thái khả dĩ):**
  1. #1: kéo `caybaophomai_1x2` lên `nhieuloaiphomainguyen_2x1`
  2. #2: kéo `dianhieuloaiphomaibaosoi_2x1` lên `noibepkhong_2x2`
  3. #4: kéo `chaikemsua_1x1` lên `noiphomai01_2x2`
  4. #6: kéo `batnuiluoc01_2x2` lên `noisotphomaichay_2x2`
  5. #7: kéo `khaynuisotphomai_3x2` lên `lonuongvuong02_3x3`
  → còn 1 món lên bảng: `khaymacncheese_3x2`[6] — 6/6 ô (khít)

## L135 · fastfood-g — "Burrito Fiesta" (Fast Food)
- **Bảng:** 9 ô — Grid_1 3x3
- **Khay 6x5:** `tambanhtortilla_3x3`[9], `khaythitbonuongxesoi_2x1`[2], `khaysotguacamole_2x1`[2], `khaypicodegallo_2x1`[2], `losotsourcream_1x1`[1], `chaorankembep_3x3`[9] (KHÓA)  → tổng 25 ô
- **Công thức (29/29 dùng được):**
  1. `khaythitbonuongxesoi_2x1`[2] → `tambanhtortilla_3x3`[9] ⇒ `tambanhthit_3x3`[9]
  2. `khaysotguacamole_2x1`[2] → `tambanhtortilla_3x3`[9] ⇒ `tambanhsot_3x3`[9]
  3. `khaypicodegallo_2x1`[2] → `tambanhtortilla_3x3`[9] ⇒ `tambanhpico_3x3`[9]
  4. `losotsourcream_1x1`[1] → `tambanhtortilla_3x3`[9] ⇒ `tambanhsour_3x3`[9]
  5. `khaysotguacamole_2x1`[2] → `tambanhthit_3x3`[9] ⇒ `tambanhthitsot_3x3`[9]
  6. `khaypicodegallo_2x1`[2] → `tambanhthit_3x3`[9] ⇒ `tambanhthitpico_3x3`[9]
  7. `losotsourcream_1x1`[1] → `tambanhthit_3x3`[9] ⇒ `tambanhthitsour_3x3`[9]
  8. `khaythitbonuongxesoi_2x1`[2] → `tambanhsot_3x3`[9] ⇒ `tambanhthitsot_3x3`[9]
  9. `khaypicodegallo_2x1`[2] → `tambanhsot_3x3`[9] ⇒ `tambanhsotpico_3x3`[9]
  10. `losotsourcream_1x1`[1] → `tambanhsot_3x3`[9] ⇒ `tambanhsotsour_3x3`[9]
  11. `khaythitbonuongxesoi_2x1`[2] → `tambanhpico_3x3`[9] ⇒ `tambanhthitpico_3x3`[9]
  12. `khaysotguacamole_2x1`[2] → `tambanhpico_3x3`[9] ⇒ `tambanhsotpico_3x3`[9]
  13. `losotsourcream_1x1`[1] → `tambanhpico_3x3`[9] ⇒ `tambanhpicosour_3x3`[9]
  14. `khaythitbonuongxesoi_2x1`[2] → `tambanhsour_3x3`[9] ⇒ `tambanhthitsour_3x3`[9]
  15. `khaysotguacamole_2x1`[2] → `tambanhsour_3x3`[9] ⇒ `tambanhsotsour_3x3`[9]
  16. `khaypicodegallo_2x1`[2] → `tambanhsour_3x3`[9] ⇒ `tambanhpicosour_3x3`[9]
  17. `khaypicodegallo_2x1`[2] → `tambanhthitsot_3x3`[9] ⇒ `tambanhthitsotpico_3x3`[9]
  18. `losotsourcream_1x1`[1] → `tambanhthitsot_3x3`[9] ⇒ `tambanhthitsotsour_3x3`[9]
  19. `khaysotguacamole_2x1`[2] → `tambanhthitpico_3x3`[9] ⇒ `tambanhthitsotpico_3x3`[9]
  20. `khaysotguacamole_2x1`[2] → `tambanhthitsour_3x3`[9] ⇒ `tambanhthitsotsour_3x3`[9]
  21. `khaythitbonuongxesoi_2x1`[2] → `tambanhsotpico_3x3`[9] ⇒ `tambanhthitsotpico_3x3`[9]
  22. `losotsourcream_1x1`[1] → `tambanhsotpico_3x3`[9] ⇒ `tambanhsotpicosour_3x3`[9]
  23. `khaythitbonuongxesoi_2x1`[2] → `tambanhsotsour_3x3`[9] ⇒ `tambanhthitsotsour_3x3`[9]
  24. `khaypicodegallo_2x1`[2] → `tambanhsotsour_3x3`[9] ⇒ `tambanhsotpicosour_3x3`[9]
  25. `khaysotguacamole_2x1`[2] → `tambanhpicosour_3x3`[9] ⇒ `tambanhsotpicosour_3x3`[9]
  26. `losotsourcream_1x1`[1] → `tambanhthitsotpico_3x3`[9] ⇒ `cuonbanhburritos_3x2`[6]
  27. `khaypicodegallo_2x1`[2] → `tambanhthitsotsour_3x3`[9] ⇒ `cuonbanhburritos_3x2`[6]
  28. `khaythitbonuongxesoi_2x1`[2] → `tambanhsotpicosour_3x3`[9] ⇒ `cuonbanhburritos_3x2`[6]
  29. `cuonbanhburritos_3x2`[6] → `chaorankembep_3x3`[9] ⇒ `cuonbanhburritosapchao_3x2`[6]
- **Lời giải (5 lần ghép, 71 trạng thái khả dĩ):**
  1. #1: kéo `khaythitbonuongxesoi_2x1` lên `tambanhtortilla_3x3`
  2. #5: kéo `khaysotguacamole_2x1` lên `tambanhthit_3x3`
  3. #17: kéo `khaypicodegallo_2x1` lên `tambanhthitsot_3x3`
  4. #26: kéo `losotsourcream_1x1` lên `tambanhthitsotpico_3x3`
  5. #29: kéo `cuonbanhburritos_3x2` lên `chaorankembep_3x3`
  → còn 1 món lên bảng: `cuonbanhburritosapchao_3x2`[6] — 6/9 ô (dư 3)

## L136 · fastfood-h — "Nacho Fiesta" (Fast Food)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 6x6:** `goibanhtortillachips_1x2`[2], `khaysotphomai_2x1`[2], `khaythitbobamsong_2x2`[4], `chaorankembepcodauan_3x3`[9] (KHÓA), `khayhanhtaycachuaotchuongcat_2x1`[2], `diasu_3x3`[9], `keocat_2x1`[2]  → tổng 30 ô
- **Công thức (15/15 dùng được):**
  1. `keocat_2x1`[2] → `goibanhtortillachips_1x2`[2] ⇒ `goibanhtortillachipsmo_1x2`[2]
  2. `khaythitbobamsong_2x2`[4] → `chaorankembepcodauan_3x3`[9] ⇒ `chaothitbobam_2x2`[4]
  3. `goibanhtortillachipsmo_1x2`[2] → `diasu_3x3`[9] ⇒ `diatortillachips_3x3`[9]
  4. `chaothitbobam_2x2`[4] → `diatortillachips_3x3`[9] ⇒ `diachipbo_3x3`[9]
  5. `khayhanhtaycachuaotchuongcat_2x1`[2] → `diatortillachips_3x3`[9] ⇒ `diachiprau_3x3`[9]
  6. `khaysotphomai_2x1`[2] → `diatortillachips_3x3`[9] ⇒ `diachipphomai_3x3`[9]
  7. `khayhanhtaycachuaotchuongcat_2x1`[2] → `diachipbo_3x3`[9] ⇒ `diatortillachipborau_3x3`[9]
  8. `khaysotphomai_2x1`[2] → `diachipbo_3x3`[9] ⇒ `diatortillachipbophomai_3x3`[9]
  9. `chaothitbobam_2x2`[4] → `diachiprau_3x3`[9] ⇒ `diatortillachipborau_3x3`[9]
  10. `khaysotphomai_2x1`[2] → `diachiprau_3x3`[9] ⇒ `diatortillachiprauphomai_3x3`[9]
  11. `chaothitbobam_2x2`[4] → `diachipphomai_3x3`[9] ⇒ `diatortillachipbophomai_3x3`[9]
  12. `khayhanhtaycachuaotchuongcat_2x1`[2] → `diachipphomai_3x3`[9] ⇒ `diatortillachiprauphomai_3x3`[9]
  13. `khaysotphomai_2x1`[2] → `diatortillachipborau_3x3`[9] ⇒ `dianachos_3x3`[9]
  14. `khayhanhtaycachuaotchuongcat_2x1`[2] → `diatortillachipbophomai_3x3`[9] ⇒ `dianachos_3x3`[9]
  15. `chaothitbobam_2x2`[4] → `diatortillachiprauphomai_3x3`[9] ⇒ `dianachos_3x3`[9]
- **Lời giải (5 lần ghép, 25 trạng thái khả dĩ):**
  1. #1: kéo `keocat_2x1` lên `goibanhtortillachips_1x2`
  2. #2: kéo `khaythitbobamsong_2x2` lên `chaorankembepcodauan_3x3`
  3. #3: kéo `goibanhtortillachipsmo_1x2` lên `diasu_3x3`
  4. #4: kéo `chaothitbobam_2x2` lên `diatortillachips_3x3`
  5. #7: kéo `khayhanhtaycachuaotchuongcat_2x1` lên `diachipbo_3x3`
  → còn 2 món lên bảng: `diatortillachipborau_3x3`[9], `khaysotphomai_2x1`[2] — 11/12 ô (dư 1)

## L137 · festival-a — "Easter Joy" (Festival)
- **Bảng:** 12 ô — Grid_1 6x2
- **Khay 6x4:** `khaydungnhieucucbot_2x2`[4], `daocatbot_1x1`[1], `diakeohinhcucarot_2x2`[4], `lonuongvuong_2x2`[4] (KHÓA), `rotrungtrang_2x2`[4], `bangmauvabutmauve_2x2`[4]  → tổng 21 ô
- **Công thức (3/3 dùng được):**
  1. `daocatbot_1x1`[1] → `khaydungnhieucucbot_2x2`[4] ⇒ `khaybotbanhhinhcontho_2x2`[4]
  2. `khaybotbanhhinhcontho_2x2`[4] → `lonuongvuong_2x2`[4] ⇒ `robanhnuonghinhcontho_2x2`[4]
  3. `bangmauvabutmauve_2x2`[4] → `rotrungtrang_2x2`[4] ⇒ `rorungtrungeaster_2x2`[4]
- **Lời giải (3 lần ghép, 6 trạng thái khả dĩ):**
  1. #1: kéo `daocatbot_1x1` lên `khaydungnhieucucbot_2x2`
  2. #2: kéo `khaybotbanhhinhcontho_2x2` lên `lonuongvuong_2x2`
  3. #3: kéo `bangmauvabutmauve_2x2` lên `rotrungtrang_2x2`
  → còn 3 món lên bảng: `diakeohinhcucarot_2x2`[4], `robanhnuonghinhcontho_2x2`[4], `rorungtrungeaster_2x2`[4] — 12/12 ô (khít)

## L138 · festival-b — "Thanksgiving Dinner" (Festival)
- **Bảng:** 12 ô — Grid_1 3x4
- **Khay 6x5:** `khaythitgataynguyencon_3x2`[6], `diaraucunhoiga_2x2`[4], `batsotga_1x1`[1], `cayphetga_1x2`[2], `lonuongvuong02_3x3`[9] (KHÓA), `diabanhbingo01_2x2`[4], `tuibatkemtrang02_2x1`[2]  → tổng 28 ô
- **Công thức (7/7 dùng được):**
  1. `diaraucunhoiga_2x2`[4] → `khaythitgataynguyencon_3x2`[6] ⇒ `khaythitgataynhoi_3x2`[6]
  2. `batsotga_1x1`[1] ⇄ `cayphetga_1x2`[2] ⇒ `cayphetsotga_1x2`[2]
  3. `cayphetsotga_1x2`[2] → `khaythitgataynhoi_3x2`[6] ⇒ `khaythitgatayphet_3x2`[6]
  4. `khaythitgatayphet_3x2`[6] → `lonuongvuong02_3x3`[9] ⇒ `diagataynuongnguyencon_3x2`[6]
  5. `tuibatkemtrang02_2x1`[2] → `diabanhbingo01_2x2`[4] ⇒ `diabanhbingokem_2x2`[4]
  6. `cayphetsotga_1x2`[2] → `khaythitgataynguyencon_3x2`[6] ⇒ `khaythitgataynguyenconphet_3x2`[6]
  7. `diaraucunhoiga_2x2`[4] → `khaythitgataynguyenconphet_3x2`[6] ⇒ `khaythitgatayphet_3x2`[6]
- **Lời giải (4 lần ghép, 18 trạng thái khả dĩ):**
  1. #1: kéo `diaraucunhoiga_2x2` lên `khaythitgataynguyencon_3x2`
  2. #2: kéo `batsotga_1x1` lên `cayphetga_1x2`
  3. #3: kéo `cayphetsotga_1x2` lên `khaythitgataynhoi_3x2`
  4. #4: kéo `khaythitgatayphet_3x2` lên `lonuongvuong02_3x3`
  → còn 3 món lên bảng: `diabanhbingo01_2x2`[4], `diagataynuongnguyencon_3x2`[6], `tuibatkemtrang02_2x1`[2] — 12/12 ô (khít)

## L139 · festival-c — "Christmas Magic" (Festival)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x4:** `khungnhabanhgung_2x2`[4], `mainhabanhgung_2x2`[4], `batduongkemcayrac_2x1`[2], `khaybotbanhcandet_2x2`[4], `khuonhinhgingerbreadman_1x1`[1], `khuonhinhcaythong_1x1`[1], `lonuongvuong02_2x2`[4] (KHÓA), `tuibatkemtrang_2x1`[2]  → tổng 22 ô
- **Công thức (8/8 dùng được):**
  1. `mainhabanhgung_2x2`[4] → `khungnhabanhgung_2x2`[4] ⇒ `nhabanhgung_2x2`[4]
  2. `batduongkemcayrac_2x1`[2] → `nhabanhgung_2x2`[4] ⇒ `nhabanhgungracduong_2x2`[4]
  3. `khuonhinhgingerbreadman_1x1`[1] → `khaybotbanhcandet_2x2`[4] ⇒ `khaybanhhinhgingerbreadman_2x2`[4]
  4. `khuonhinhcaythong_1x1`[1] → `khaybotbanhcandet_2x2`[4] ⇒ `khaybanhhinhcaythong_2x2`[4]
  5. `khuonhinhcaythong_1x1`[1] → `khaybanhhinhgingerbreadman_2x2`[4] ⇒ `khaybanhgung_2x2`[4]
  6. `khuonhinhgingerbreadman_1x1`[1] → `khaybanhhinhcaythong_2x2`[4] ⇒ `khaybanhgung_2x2`[4]
  7. `khaybanhgung_2x2`[4] → `lonuongvuong02_2x2`[4] ⇒ `khaybanhgungnuong_2x2`[4]
  8. `tuibatkemtrang_2x1`[2] → `khaybanhgungnuong_2x2`[4] ⇒ `diabanhgungkemve_2x2`[4]
- **Lời giải (3 lần ghép, 27 trạng thái khả dĩ):**
  1. #3: kéo `khuonhinhgingerbreadman_1x1` lên `khaybotbanhcandet_2x2`
  2. #5: kéo `khuonhinhcaythong_1x1` lên `khaybanhhinhgingerbreadman_2x2`
  3. #7: kéo `khaybanhgung_2x2` lên `lonuongvuong02_2x2`
  → còn 5 món lên bảng: `batduongkemcayrac_2x1`[2], `khaybanhgungnuong_2x2`[4], `khungnhabanhgung_2x2`[4], `mainhabanhgung_2x2`[4], `tuibatkemtrang_2x1`[2] — 16/16 ô (khít)

## L140 · festival-d — "Spring Festival" (Festival)
- **Bảng:** 12 ô — Grid_1 2x2; Grid_2 2x2; Grid_3 2x2
- **Khay 6x6:** `noinuocsoilon_2x2`[4] (KHÓA), `ladongmo_2x2`[4] (KHÓA), `batgaonep_1x1`[1], `batdauxanh_1x1`[1], `batthitlon_1x1`[1], `noisoigacmo_2x2`[4], `khuonsoigac_2x2`[4], `daongan_1x2`[2], `chaorankembepcodau_2x2`[4] (KHÓA), `dianemchuaran_2x2`[4]  → tổng 29 ô
- **Công thức (8/8 dùng được):**
  1. `batgaonep_1x1`[1] → `ladongmo_2x2`[4] ⇒ `ladonggao_2x2`[4]
  2. `batdauxanh_1x1`[1] → `ladonggao_2x2`[4] ⇒ `ladonggaodo_2x2`[4]
  3. `batthitlon_1x1`[1] → `ladonggaodo_2x2`[4] ⇒ `banhchung_2x2`[4]
  4. `banhchung_2x2`[4] → `noinuocsoilon_2x2`[4] ⇒ `banhchungluoc_2x2`[4]
  5. `daongan_1x2`[2] → `banhchungluoc_2x2`[4] ⇒ `diabanhchungcat_2x2`[4]
  6. `khuonsoigac_2x2`[4] → `noisoigacmo_2x2`[4] ⇒ `diasoigac_2x2`[4]
  7. `noisoigacmo_2x2`[4] → `khuonsoigac_2x2`[4] ⇒ `diasoigac_2x2`[4]
  8. `dianemchuaran_2x2`[4] → `chaorankembepcodau_2x2`[4] ⇒ `dianemran_2x2`[4]
- **Lời giải (7 lần ghép, 24 trạng thái khả dĩ):**
  1. #1: kéo `batgaonep_1x1` lên `ladongmo_2x2`
  2. #2: kéo `batdauxanh_1x1` lên `ladonggao_2x2`
  3. #3: kéo `batthitlon_1x1` lên `ladonggaodo_2x2`
  4. #4: kéo `banhchung_2x2` lên `noinuocsoilon_2x2`
  5. #5: kéo `daongan_1x2` lên `banhchungluoc_2x2`
  6. #6: kéo `khuonsoigac_2x2` lên `noisoigacmo_2x2`
  7. #8: kéo `dianemchuaran_2x2` lên `chaorankembepcodau_2x2`
  → còn 3 món lên bảng: `diabanhchungcat_2x2`[4], `dianemran_2x2`[4], `diasoigac_2x2`[4] — 12/12 ô (khít)

## L141 · foodinthedish-b — "Brunch Taco Spread" (Food In The Dish)
- **Bảng:** 20 ô — Grid_1 5x4
- **Khay 6x6:** `banhtaco_2x1`[2], `banhtaco_2x1`[2], `banhtaco_2x1`[2], `dianhantaco_2x2`[4] (dùng 3 lần), `batsotsalsa_1x1`[1], `batsotguacamole_1x1`[1], `nhieuquacachuabi_2x1`[2], `rauxalach_2x2`[4], `daongan_2x1`[2] (dùng 3 lần, xoay 90°), `nhieumiengchanh_1x1`[1], `nhieumiengchanh_1x1`[1], `batotsung_1x1`[1], `battrong_1x1`[1], `battrong_1x1`[1], `miengbo_2x1`[2], `miengbo_2x1`[2], `cuhanhtay_2x2`[4], `battrong_1x1`[1]  → tổng 34 ô
- **Công thức (9/9 dùng được):**
  1. `banhtaco_2x1`[2] → `dianhantaco_2x2`[4] ⇒ `dianhantaco_2x2`[4] giữ lại + `banhtacoconhan_2x1`[2]
  2. `daongan_2x1`[2] ⇄ `nhieuquacachuabi_2x1`[2] ⇒ `cachuabicathatluu_2x1`[2] + `daongan_2x1`[2] giữ lại  _[chemdua Visual]_
  3. `daongan_2x1`[2] ⇄ `rauxalach_2x2`[4] ⇒ `rauxalachcat_2x2`[4] + `daongan_2x1`[2] giữ lại  _[banhmicat Visual Set]_
  4. `cachuabicathatluu_2x1`[2] → `battrong_1x1`[1] ⇒ `batcachuabi_1x1`[1]  _[raccachuabi Visual]_
  5. `rauxalachcat_2x2`[4] → `battrong_1x1`[1] ⇒ `batrauxalach_1x1`[1]  _[raccachuabi Visual]_
  6. `rauxalachcat_2x2`[4] → `batcachuabi_1x1`[1] ⇒ `batcachuaxalach_1x1`[1]  _[raccachuabi Visual]_
  7. `cachuabicathatluu_2x1`[2] → `batrauxalach_1x1`[1] ⇒ `batcachuaxalach_1x1`[1]  _[raccachuabi Visual]_
  8. `daongan_2x1`[2] ⇄ `cuhanhtay_2x2`[4] ⇒ `cuhanhtaycathatluu_2x2`[4] + `daongan_2x1`[2] giữ lại  _[chemdua Visual]_
  9. `cuhanhtaycathatluu_2x2`[4] → `battrong_1x1`[1] ⇒ `bathanhtay_1x1`[1]  _[raccachuabi Visual]_
- **Lời giải (8 lần ghép, 132 trạng thái khả dĩ):**
  1. #1: kéo `banhtaco_2x1` lên `dianhantaco_2x2`
  2. #1: kéo `banhtaco_2x1` lên `dianhantaco_2x2`
  3. #1: kéo `banhtaco_2x1` lên `dianhantaco_2x2` — dianhantaco_2x2 hết lượt
  4. #2: kéo `daongan_2x1` lên `nhieuquacachuabi_2x1`
  5. #3: kéo `daongan_2x1` lên `rauxalach_2x2`
  6. #5: kéo `rauxalachcat_2x2` lên `battrong_1x1`
  7. #8: kéo `daongan_2x1` lên `cuhanhtay_2x2` — daongan_2x1 hết lượt
  8. #9: kéo `cuhanhtaycathatluu_2x2` lên `battrong_1x1`
  → còn 14 món lên bảng: `banhtacoconhan_2x1`[2], `banhtacoconhan_2x1`[2], `banhtacoconhan_2x1`[2], `bathanhtay_1x1`[1], `batotsung_1x1`[1], `batrauxalach_1x1`[1], `batsotguacamole_1x1`[1], `batsotsalsa_1x1`[1], `battrong_1x1`[1], `cachuabicathatluu_2x1`[2], `miengbo_2x1`[2], `miengbo_2x1`[2], `nhieumiengchanh_1x1`[1], `nhieumiengchanh_1x1`[1] — 20/20 ô (khít)

## L142 · foodinthedish-c — "Sushi & Sashimi Platter" (Food In The Dish)
- **Bảng:** 21 ô — Grid_1 7x3
- **Khay 6x6:** `batcom_2x2`[4] (dùng 2 lần), `miengcahoi_2x2`[4], `miengsushicangucocom_2x1`[2], `miengsushicangucocom_2x1`[2], `cuoncommaki_2x1`[2], `cuoncommuramaki_2x1`[2], `batgungngam_1x1`[1], `batnuoctuong_1x1`[1], `miengsushicatrichcocom_2x1`[2], `miengsushicatrichcocom_2x1`[2], `daobepnhat_1x3`[3]  → tổng 25 ô
- **Công thức (4/4 dùng được):**
  1. `daobepnhat_1x3`[3] ⇄ `miengcahoi_2x2`[4] ⇒ `miengsushicahoi_2x1`[2] + `miengsushicahoi_2x1`[2] + `daobepnhat_1x3`[3] giữ lại  _[daoBepNhat cat sushi Visual]_
  2. `miengsushicahoi_2x1`[2] ⇄ `batcom_2x2`[4] ⇒ `miengsushicahoicocom_2x1`[2] + `batcom_2x2`[4] giữ lại  _[sushi_chebien Visual]_
  3. `daobepnhat_1x3`[3] ⇄ `cuoncommaki_2x1`[2] ⇒ `nhieumiengcommaki_1x1`[1] + `nhieumiengcommaki_1x1`[1] + `daobepnhat_1x3`[3] giữ lại  _[daoBepNhat cat sushi Visual]_
  4. `daobepnhat_1x3`[3] ⇄ `cuoncommuramaki_2x1`[2] ⇒ `nhieumiengcommuramaki_1x1`[1] + `nhieumiengcommuramaki_1x1`[1] + `daobepnhat_1x3`[3] giữ lại  _[daoBepNhat cat sushi Visual]_
- **Lời giải (3 lần ghép, 16 trạng thái khả dĩ):**
  1. #1: kéo `daobepnhat_1x3` lên `miengcahoi_2x2`
  2. #2: kéo `miengsushicahoi_2x1` lên `batcom_2x2`
  3. #2: kéo `miengsushicahoi_2x1` lên `batcom_2x2` — batcom_2x2 hết lượt
  → còn 11 món lên bảng: `batgungngam_1x1`[1], `batnuoctuong_1x1`[1], `cuoncommaki_2x1`[2], `cuoncommuramaki_2x1`[2], `daobepnhat_1x3`[3], `miengsushicahoicocom_2x1`[2], `miengsushicahoicocom_2x1`[2], `miengsushicangucocom_2x1`[2], `miengsushicangucocom_2x1`[2], `miengsushicatrichcocom_2x1`[2], `miengsushicatrichcocom_2x1`[2] — 21/21 ô (khít)

## L143 · foodinthedish-d — "Hearty Steak Dinner" (Food In The Dish)
- **Bảng:** 28 ô — Grid_1 6x5 (28 ô)
- **Khay 6x5:** `nhieumiengkhoaitaychien_2x1`[2], `jacketpotato_2x2`[4], `mangtay_2x1`[2], `nhieumiengnamapchao_3x2`[6], `miengthitbolon_3x2`[6], `daovania_2x1`[2], `chairuouvang_1x3`[3], `dungcumonapchairuou_1x1`[1], `lyruoutrong_1x2`[2]  → tổng 28 ô
- **Công thức (2/2 dùng được):**
  1. `dungcumonapchairuou_1x1`[1] → `chairuouvang_1x3`[3] ⇒ `chairuouvangmo_1x3`[3]  _[chairuouvang Visual]_
  2. `chairuouvangmo_1x3`[3] ⇄ `lyruoutrong_1x2`[2] ⇒ `lyruoucoruou_1x2`[2]  _[chairuouvang Visual]_
- **Lời giải (0 lần ghép, 3 trạng thái khả dĩ):**
  → còn 9 món lên bảng: `chairuouvang_1x3`[3], `daovania_2x1`[2], `dungcumonapchairuou_1x1`[1], `jacketpotato_2x2`[4], `lyruoutrong_1x2`[2], `mangtay_2x1`[2], `miengthitbolon_3x2`[6], `nhieumiengkhoaitaychien_2x1`[2], `nhieumiengnamapchao_3x2`[6] — 28/28 ô (khít)

## L144 · journal-a — "Nature Specimen Journal" (Study Desk)
- **Bảng:** 24 ô — Grid_1 3x4 (trang trái) + Grid_2 3x4 (trang phải), sổ nhật ký thiên nhiên
- **Khay 7x6:** `keo01_2x1` (khoá, dùng 2 lần), `anhlon_3x3`, `anhphimdangdai_1x4`, `anhhoalon_2x2`, `phongbithunho_2x2`, `bangwashi_1x1`, `laphongkho_2x2`, `no_1x1`, `hoababykho_1x2`, `buomtieuban_2x2`, `canhduongxi_1x2`, `temthu_1x1`
- **Công thức (5 ghép + rác, Level 74 Chương 13, reskin Neat Pack 2026-12-17):**
  1. `anhlon_3x3` → `keo01_2x1` ⇒ `keo01_2x1` + `anhlondacat_1x3` + `giayvun_1x1` (rác)
  2. `anhphimdangdai_1x4` → `keo01_2x1` ⇒ `keo01_2x1` + `anhphim_1x2` + `anhphim02_1x2`
  3. `anhhoalon_2x2` ⇄ `phongbithunho_2x2` ⇒ `phongbithunhocoanh_2x2`
  4. `bangwashi_1x1` → `laphongkho_2x2` ⇒ `laphongdandan_2x2`
  5. `no_1x1` → `hoababykho_1x2` ⇒ `hoababynono_1x2`
- **Lời giải (5 lần ghép + 1 rác, 15 bước)**
  → 9 món lên bảng: `anhlondacat_1x3`, `anhphim_1x2`, `anhphim02_1x2`, `phongbithunhocoanh_2x2`, `laphongdandan_2x2`, `hoababynono_1x2`, `buomtieuban_2x2`, `canhduongxi_1x2`, `temthu_1x1` — 24/24 ô (khít)

## L145 · journal-b — "Sticker Book" (Study Desk)
- **Bảng:** 28 ô — Grid_1 3x4 (trang trái) + Grid_2 4x4 (trang phải), sổ sticker
- **Khay 7x5:** `stickercogai_2x3`, `stickervay_1x2`, `stickermu_1x1`, `stickerbutterfly_2x2`, `stickerbonghoatrang_1x2`, `butmau_1x1`, `stickerquyensach_1x1`, `stickerlycafe_1x1`, `stickerlacay_2x2`, `stickergaubong_2x2`, `stickertraitim_1x1`, 2× `stickerngoisao_1x1`, `stickercauvong_2x2`
- **Công thức (4 ghép, Level 73 mở Chương 13, reskin Neat Pack 2026-12-17):**
  1. `stickervay_1x2` / `stickermu_1x1` → `stickercogai_2x3` (thứ tự nào cũng được) ⇒ `stickercogaimacvaydoimu_2x3` (qua `stickercogaimacvay_2x3` hoặc `stickercogaidoimu_2x3`)
  2. `stickertraitim_1x1` ⇄ `stickergaubong_2x2` ⇒ `stickergaubongtraitim_2x2`
  3. `butmau_1x1` → `stickerbonghoatrang_1x2` ⇒ `stickerbonghoa_1x2`
- **Lời giải (4 lần ghép, 14 bước)**
  → 10 món lên bảng: cô gái mặc váy đội mũ, gấu ôm tim, bông hoa, bướm, lá, sách, ly cà phê, 2 ngôi sao, cầu vồng — 28/28 ô (khít)

## L146 · journal-c — "Handmade Kit" (Journal)
- **Bảng:** 28 ô — Grid_1 2x4; Grid_2 2x1; Grid_3 3x3; Grid_4 3x2; Grid_5 1x3
- **Khay 8x7:** `cuonbangdinh_1x1`, `cuonruybang_2x2`, `lokeo_1x2`, `sungbankeonen_3x3` (hình Γ 5 ô), `dungcubangdinh2mat_2x2`, `lokeokho_1x2`, `caykeonen_1x3` ×4, `bonghoakho_2x1`, `nhieucanhcaykho_2x1`, `hopdungkeonen_1x3`, `keocatgiay_1x2`, `giaymautrong_3x2`
- **Công thức (7 ghép + rác, Level 78 Chương 13, 2026-12-17):**
  1. `cuonbangdinh_1x1` → `cuonruybang_2x2` ⇒ `cuonruybangcobangdinh_2x2`
  2. `caykeonen_1x3` → `hopdungkeonen_1x3` ⇒ `hopdung1caykeonen_1x3`
  3. `caykeonen_1x3` → `hopdung1caykeonen_1x3` ⇒ `hopdung2caykeonen_1x3`
  4. `caykeonen_1x3` → `hopdung2caykeonen_1x3` ⇒ `hopdung3caykeonen_1x3`
  5. `caykeonen_1x3` → `sungbankeonen_3x3` ⇒ `sungbankeonennapkeo_3x3` (mới, cùng hình Γ)
  6. `bonghoakho_2x1` → `nhieucanhcaykho_2x1` ⇒ `nhieucanhcaybonghoakho_2x1`
  7. `keocatgiay_1x2` → `giaymautrong_3x2` ⇒ `keocatgiay_1x2` + `giaycathoa_2x2` + `vungiay_1x1` (rác) (mới)
- **Lời giải (7 lần ghép + 1 rác, 17 bước)**
  → 9 món lên bảng: `cuonruybangcobangdinh_2x2`, `lokeo_1x2`, `lokeokho_1x2`, `nhieucanhcaybonghoakho_2x1`, `sungbankeonennapkeo_3x3`, `dungcubangdinh2mat_2x2`, `keocatgiay_1x2`, `giaycathoa_2x2`, `hopdung3caykeonen_1x3` — 28/28 ô (khít)

## L147 · lunch-a — "Fast-Food Combo" (Lunch)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 6x7:** `debanhamxalach_2x2`[4], `napbanhham_2x2`[4], `thitbobamsong_2x2`[4], `vinuong_2x2`[4], `miengphomai_2x2`[4], `miengcachua_2x2`[4], `noichien_2x2`[4], `nhieukhoaitaycat_2x2`[4], `batbotchien_2x2`[4], `hopthach_1x1`[1], `lonsoda_2x1`[2]  → tổng 39 ô
- **Công thức (7/7 dùng được):**
  1. `thitbobamsong_2x2`[4] → `vinuong_2x2`[4] ⇒ `thitbobamnuong_2x2`[4]  _[Nuong Do An Set Visual]_
  2. `thitbobamnuong_2x2`[4] → `debanhamxalach_2x2`[4] ⇒ `debanxlhthit_2x2`[4]  _[Nhet A vao B Visual]_
  3. `miengphomai_2x2`[4] → `debanxlhthit_2x2`[4] ⇒ `debanhxlthitphomai_2x2`[4]  _[Nhet A vao B Visual]_
  4. `miengcachua_2x2`[4] → `debanhxlthitphomai_2x2`[4] ⇒ `debanhxlthitpmcachua_2x2`[4]  _[Nhet A vao B Visual]_
  5. `napbanhham_2x2`[4] → `debanhxlthitpmcachua_2x2`[4] ⇒ `banhburger_2x2`[4]  _[Nhet A vao B Visual]_
  6. `nhieukhoaitaycat_2x2`[4] → `batbotchien_2x2`[4] ⇒ `nhieukhoaitaycatlanbot_2x2`[4]  _[Nhet A vao B Visual]_
  7. `nhieukhoaitaycatlanbot_2x2`[4] → `noichien_2x2`[4] ⇒ `khoaitaycatchien_2x2`[4]  _[noiChienKhoaiTay 56 Visual]_
- **Lời giải (7 lần ghép, 18 trạng thái khả dĩ):**
  1. #1: kéo `thitbobamsong_2x2` lên `vinuong_2x2`
  2. #2: kéo `thitbobamnuong_2x2` lên `debanhamxalach_2x2`
  3. #3: kéo `miengphomai_2x2` lên `debanxlhthit_2x2`
  4. #4: kéo `miengcachua_2x2` lên `debanhxlthitphomai_2x2`
  5. #5: kéo `napbanhham_2x2` lên `debanhxlthitpmcachua_2x2`
  6. #6: kéo `nhieukhoaitaycat_2x2` lên `batbotchien_2x2`
  7. #7: kéo `nhieukhoaitaycatlanbot_2x2` lên `noichien_2x2`
  → còn 4 món lên bảng: `banhburger_2x2`[4], `hopthach_1x1`[1], `khoaitaycatchien_2x2`[4], `lonsoda_2x1`[2] — 11/12 ô (dư 1)

## L148 · lunchbox-d — "Fried Rice Box" (Lunchbox)
- **Bảng:** 16 ô — Grid_1 4x2; Grid_2 2x2; Grid_3 2x2 (hộp giữ nhiệt 3 ngăn)
- **Khay 7x6:** `chaorangtokembep_2x2` (khoá), `noidauchiencu_2x2` (khoá) (dùng 1 lần), `daocanngan_1x2` (dùng 2 lần), `hopcomnguoi_2x2`, `batcarotdauhanh_2x2`, `battrungvunnho_2x2`, `thitthantambot_2x2`, `nuocsotthit_1x1`, `bapcai_2x2`, `rongbienkho_1x1`, `batcanh_1x2`, `latra_1x1`, `amnuocnong_1x2`, `dualeomuoi_1x1`, `kimchi_2x1` → tổng 40 ô
- **Công thức (18 luật; Level 65 Chương 11, reskin Neat Pack 2026-12-16; chảo cơm rang thứ tự tuỳ ý):**
  1. `hopcomnguoi_2x2` + `chaorangtokembep_2x2` ⇒ `chaorangcom_2x2`
  2. `batcarotdauhanh_2x2` + `chaorangtokembep_2x2` ⇒ `chaorangrau_2x2`
  3. `battrungvunnho_2x2` + `chaorangtokembep_2x2` ⇒ `chaorangtrung_2x2`
  4. `batcarotdauhanh_2x2` + `chaorangcom_2x2` ⇒ `chaorangraucom_2x2`
  5. `battrungvunnho_2x2` + `chaorangcom_2x2` ⇒ `chaorangcomtrung_2x2`
  6. `hopcomnguoi_2x2` + `chaorangrau_2x2` ⇒ `chaorangraucom_2x2`
  7. `battrungvunnho_2x2` + `chaorangrau_2x2` ⇒ `chaorangrautrung_2x2`
  8. `hopcomnguoi_2x2` + `chaorangtrung_2x2` ⇒ `chaorangcomtrung_2x2`
  9. `batcarotdauhanh_2x2` + `chaorangtrung_2x2` ⇒ `chaorangrautrung_2x2`
  10. `hopcomnguoi_2x2` + `chaorangrautrung_2x2` ⇒ `khaycomrang_2x2`
  11. `batcarotdauhanh_2x2` + `chaorangcomtrung_2x2` ⇒ `khaycomrang_2x2`
  12. `battrungvunnho_2x2` + `chaorangraucom_2x2` ⇒ `khaycomrang_2x2`
  13. `thitthantambot_2x2` + `noidauchiencu_2x2` ⇒ `noidauchiencu_2x2` + `thitchienxu_2x2`
  14. `daocanngan_1x2` + `thitchienxu_2x2` ⇒ `daocanngan_1x2` + `thitchienxucat_3x1`
  15. `nuocsotthit_1x1` + `thitchienxucat_3x1` ⇒ `tonkatsusot_3x1`
  16. `daocanngan_1x2` + `bapcai_2x2` ⇒ `daocanngan_1x2` + `bapcaithaisoi_1x2`
  17. `rongbienkho_1x1` + `batcanh_1x2` ⇒ `canhrongbien_1x2`
  18. `latra_1x1` + `amnuocnong_1x2` ⇒ `tralua_1x2`
- **Lời giải:** THẮNG sau 16 bước (9 lần ghép), bot nhanh
  → 7 món lên bảng: `khaycomrang_2x2`, `tonkatsusot_3x1`, `bapcaithaisoi_1x2`, `canhrongbien_1x2`, `tralua_1x2`, `dualeomuoi_1x1`, `kimchi_2x1` (khít)

## L149 · noodle-a — "Pasta Love" (Noodle)
- **Bảng:** 9 ô — Grid_1 3x3
- **Khay 6x6:** `noinuockhong_2x2`[4], `chaokhongkieuy_2x2`[4], `bepdien_2x2`[4] (KHÓA, dùng 2 lần), `tuimispaghettimo_1x2`[2], `cayvotmi_2x1`[2], `lonsotcachua_1x1`[1], `domolon_1x1`[1], `chaidauoliu_1x1`[1], `batthitbobam_2x2`[4], `cucphomaikemcaybao_2x1`[2], `batlabasil_1x1`[1]  → tổng 26 ô
- **Công thức (13/13 dùng được):**
  1. `chaokhongkieuy_2x2`[4] ⇄ `bepdien_2x2`[4] ⇒ `chaokembepkieuy_2x2`[4] (KHÓA)
  2. `noinuockhong_2x2`[4] ⇄ `bepdien_2x2`[4] ⇒ `noinuocdunsoi_2x2`[4] (KHÓA)
  3. `tuimispaghettimo_1x2`[2] → `noinuocdunsoi_2x2`[4] ⇒ `noiluocmi_2x2`[4] (KHÓA)
  4. `cayvotmi_2x1`[2] → `noiluocmi_2x2`[4] ⇒ `bepdien_2x2`[4] (KHÓA) + `diamiluoc_3x3`[9]
  5. `chaidauoliu_1x1`[1] → `chaokembepkieuy_2x2`[4] ⇒ `chaodauoliu_2x2`[4] (KHÓA)
  6. `domolon_1x1`[1] → `lonsotcachua_1x1`[1] ⇒ `loncachuamo_1x1`[1]
  7. `batthitbobam_2x2`[4] → `chaodauoliu_2x2`[4] ⇒ `chaothit_2x2`[4] (KHÓA)
  8. `loncachuamo_1x1`[1] → `chaodauoliu_2x2`[4] ⇒ `chaocachua_2x2`[4] (KHÓA)
  9. `loncachuamo_1x1`[1] → `chaothit_2x2`[4] ⇒ `bepdien_2x2`[4] (KHÓA) + `chaothitsotcachua_2x2`[4]
  10. `batthitbobam_2x2`[4] → `chaocachua_2x2`[4] ⇒ `bepdien_2x2`[4] (KHÓA) + `chaothitsotcachua_2x2`[4]
  11. `chaothitsotcachua_2x2`[4] → `diamiluoc_3x3`[9] ⇒ `diamisotcachua_3x3`[9]
  12. `cucphomaikemcaybao_2x1`[2] → `diamisotcachua_3x3`[9] ⇒ `diamiphomai_3x3`[9]
  13. `batlabasil_1x1`[1] → `diamiphomai_3x3`[9] ⇒ `diamispaghetti_3x3`[9]
- **Lời giải (11 lần ghép, 36 trạng thái khả dĩ):**
  1. #1: kéo `chaokhongkieuy_2x2` lên `bepdien_2x2`
  2. #5: kéo `chaidauoliu_1x1` lên `chaokembepkieuy_2x2`
  3. #6: kéo `domolon_1x1` lên `lonsotcachua_1x1`
  4. #7: kéo `batthitbobam_2x2` lên `chaodauoliu_2x2`
  5. #9: kéo `loncachuamo_1x1` lên `chaothit_2x2` — trả lại bepdien_2x2
  6. #2: kéo `noinuockhong_2x2` lên `bepdien_2x2`
  7. #3: kéo `tuimispaghettimo_1x2` lên `noinuocdunsoi_2x2`
  8. #4: kéo `cayvotmi_2x1` lên `noiluocmi_2x2` — bepdien_2x2 hết lượt
  9. #11: kéo `chaothitsotcachua_2x2` lên `diamiluoc_3x3`
  10. #12: kéo `cucphomaikemcaybao_2x1` lên `diamisotcachua_3x3`
  11. #13: kéo `batlabasil_1x1` lên `diamiphomai_3x3`
  → còn 1 món lên bảng: `diamispaghetti_3x3`[9] — 9/9 ô (khít)

## L150 · noodle-b — "Cozy Lasagna" (Noodle)
- **Bảng:** 6 ô — Grid_1 3x2
- **Khay 6x6:** `cucbotmi_1x1`[1], `daocatbot_1x1`[1], `caycanbot_2x1`[2], `noisotcachuathibokemmoi_2x2`[4] (dùng 2 lần), `batsottrangkemmoi_2x2`[4] (dùng 2 lần), `diaphomaimozzarellacatmieng_2x1`[2], `batmphomaiparmesan_1x1`[1], `lonuongvuong02_3x3`[9] (KHÓA), `tosuvuongtrong_3x2`[6], `cuongiaybac_2x1`[2]  → tổng 32 ô
- **Công thức (12/12 dùng được):**
  1. `caycanbot_2x1`[2] → `cucbotmi_1x1`[1] ⇒ `botmicandetlon_2x2`[4]
  2. `daocatbot_1x1`[1] → `botmicandetlon_2x2`[4] ⇒ `dianhieumilasagnacat_2x2`[4]
  3. `dianhieumilasagnacat_2x2`[4] → `tosuvuongtrong_3x2`[6] ⇒ `tomi_3x2`[6] + `dianhieumilasagnacat_2x2`[4] giữ lại
  4. `batsottrangkemmoi_2x2`[4] → `tomi_3x2`[6] ⇒ `tomitrang_3x2`[6] + `batsottrangkemmoi_2x2`[4] giữ lại
  5. `noisotcachuathibokemmoi_2x2`[4] → `tomitrang_3x2`[6] ⇒ `tomitrangcachua1_3x2`[6] + `noisotcachuathibokemmoi_2x2`[4] giữ lại
  6. `dianhieumilasagnacat_2x2`[4] → `tomitrangcachua1_3x2`[6] ⇒ `tomitrangcachua1mi_3x2`[6]
  7. `batsottrangkemmoi_2x2`[4] → `tomitrangcachua1mi_3x2`[6] ⇒ `tomitrangcachua1mitrang_3x2`[6]
  8. `noisotcachuathibokemmoi_2x2`[4] → `tomitrangcachua1mitrang_3x2`[6] ⇒ `tomitrangcachua1mitrangcachua2_3x2`[6]
  9. `diaphomaimozzarellacatmieng_2x1`[2] → `tomitrangcachua1mitrangcachua2_3x2`[6] ⇒ `tolasagnaphomaimieng_3x2`[6]
  10. `batmphomaiparmesan_1x1`[1] → `tolasagnaphomaimieng_3x2`[6] ⇒ `tolasagnaphomaimiengrac_3x2`[6]
  11. `cuongiaybac_2x1`[2] → `tolasagnaphomaimiengrac_3x2`[6] ⇒ `tolasagnaphomaihboc_3x2`[6]
  12. `tolasagnaphomaihboc_3x2`[6] → `lonuongvuong02_3x3`[9] ⇒ `tolasagna_3x2`[6]
- **Lời giải (12 lần ghép, 13 trạng thái khả dĩ):**
  1. #1: kéo `caycanbot_2x1` lên `cucbotmi_1x1`
  2. #2: kéo `daocatbot_1x1` lên `botmicandetlon_2x2`
  3. #3: kéo `dianhieumilasagnacat_2x2` lên `tosuvuongtrong_3x2`
  4. #4: kéo `batsottrangkemmoi_2x2` lên `tomi_3x2`
  5. #5: kéo `noisotcachuathibokemmoi_2x2` lên `tomitrang_3x2`
  6. #6: kéo `dianhieumilasagnacat_2x2` lên `tomitrangcachua1_3x2`
  7. #7: kéo `batsottrangkemmoi_2x2` lên `tomitrangcachua1mi_3x2`
  8. #8: kéo `noisotcachuathibokemmoi_2x2` lên `tomitrangcachua1mitrang_3x2`
  9. #9: kéo `diaphomaimozzarellacatmieng_2x1` lên `tomitrangcachua1mitrangcachua2_3x2`
  10. #10: kéo `batmphomaiparmesan_1x1` lên `tolasagnaphomaimieng_3x2`
  11. #11: kéo `cuongiaybac_2x1` lên `tolasagnaphomaimiengrac_3x2`
  12. #12: kéo `tolasagnaphomaihboc_3x2` lên `lonuongvuong02_3x3`
  → còn 1 món lên bảng: `tolasagna_3x2`[6] — 6/6 ô (khít)

## L151 · noodle-c — "Cozy Ramen" (Noodle)
- **Bảng:** 9 ô — Grid_1 3x3
- **Khay 7x7:** `tokieunhat_3x3`[9], `noinuocsoi_4x4`[16] (KHÓA), `batgiavi_1x1`[1], `monggiolon_2x1`[2], `cuonthitheobaoroi_2x1`[2], `daongan_2x1`[2] (dùng 2 lần), `maykholua01_1x2`[3], `diamiramentuoi_2x1`[2], `batnarutomakivahanhla_2x1`[2], `diatrungngamtuongcatdoi_1x1`[1], `dialarongbienkho_1x1`[1]  → tổng 41 ô
- **Công thức (40/41 dùng được):**
  1. `daongan_2x1`[2] → `monggiolon_2x1`[2] ⇒ `monggiocat_2x1`[2] + `daongan_2x1`[2] giữ lại
  2. `monggiocat_2x1`[2] → `noinuocsoi_4x4`[16] ⇒ `noinuocmonggio_4x4`[16] (KHÓA)
  3. `batgiavi_1x1`[1] → `noinuocmonggio_4x4`[16] ⇒ `noinuocgiavi_4x4`[16] (KHÓA)
  4. ✗ `monggiocat_2x1`[2] → `noinuocgiavi_4x4`[16] ⇒ `noinuocdungramen_4x4`[16]
  5. `diamiramentuoi_2x1`[2] → `tokieunhat_3x3`[9] ⇒ `tovatmi_3x3`[9]
  6. `tovatmi_3x3`[9] ⇄ `noinuocgiavi_4x4`[16] ⇒ `tominuoc_3x3`[9]
  7. `daongan_2x1`[2] → `cuonthitheobaoroi_2x1`[2] ⇒ `diathitheocat_2x1`[2] + `daongan_2x1`[2] giữ lại
  8. `maykholua01_1x2`[3] → `diathitheocat_2x1`[2] ⇒ `diathitheokholua_2x1`[2]
  9. `diathitheokholua_2x1`[2] → `tominuoc_3x3`[9] ⇒ `tominuocthit_3x3`[9]
  10. `diatrungngamtuongcatdoi_1x1`[1] → `tominuoc_3x3`[9] ⇒ `tominuoctrung_3x3`[9]
  11. `dialarongbienkho_1x1`[1] → `tominuoc_3x3`[9] ⇒ `tominuocrongbien_3x3`[9]
  12. `batnarutomakivahanhla_2x1`[2] → `tominuoc_3x3`[9] ⇒ `tominuochanhmaki_3x3`[9]
  13. `diatrungngamtuongcatdoi_1x1`[1] → `tominuocthit_3x3`[9] ⇒ `tominuocthittrung_3x3`[9]
  14. `dialarongbienkho_1x1`[1] → `tominuocthit_3x3`[9] ⇒ `tominuocthitrongbien_3x3`[9]
  15. `batnarutomakivahanhla_2x1`[2] → `tominuocthit_3x3`[9] ⇒ `tominuocthithanhmaki_3x3`[9]
  16. `diathitheokholua_2x1`[2] → `tominuoctrung_3x3`[9] ⇒ `tominuocthittrung_3x3`[9]
  17. `dialarongbienkho_1x1`[1] → `tominuoctrung_3x3`[9] ⇒ `tominuoctrungrongbien_3x3`[9]
  18. `batnarutomakivahanhla_2x1`[2] → `tominuoctrung_3x3`[9] ⇒ `tominuoctrunghanhmaki_3x3`[9]
  19. `diathitheokholua_2x1`[2] → `tominuocrongbien_3x3`[9] ⇒ `tominuocthitrongbien_3x3`[9]
  20. `diatrungngamtuongcatdoi_1x1`[1] → `tominuocrongbien_3x3`[9] ⇒ `tominuoctrungrongbien_3x3`[9]
  21. `batnarutomakivahanhla_2x1`[2] → `tominuocrongbien_3x3`[9] ⇒ `tominuocrongbienhanhmaki_3x3`[9]
  22. `diathitheokholua_2x1`[2] → `tominuochanhmaki_3x3`[9] ⇒ `tominuocthithanhmaki_3x3`[9]
  23. `diatrungngamtuongcatdoi_1x1`[1] → `tominuochanhmaki_3x3`[9] ⇒ `tominuoctrunghanhmaki_3x3`[9]
  24. `dialarongbienkho_1x1`[1] → `tominuochanhmaki_3x3`[9] ⇒ `tominuocrongbienhanhmaki_3x3`[9]
  25. `dialarongbienkho_1x1`[1] → `tominuocthittrung_3x3`[9] ⇒ `tominuocthittrungrongbien_3x3`[9]
  26. `batnarutomakivahanhla_2x1`[2] → `tominuocthittrung_3x3`[9] ⇒ `tominuocthittrunghanhmaki_3x3`[9]
  27. `diatrungngamtuongcatdoi_1x1`[1] → `tominuocthitrongbien_3x3`[9] ⇒ `tominuocthittrungrongbien_3x3`[9]
  28. `batnarutomakivahanhla_2x1`[2] → `tominuocthitrongbien_3x3`[9] ⇒ `tominuocthitrongbienhanhmaki_3x3`[9]
  29. `diatrungngamtuongcatdoi_1x1`[1] → `tominuocthithanhmaki_3x3`[9] ⇒ `tominuocthittrunghanhmaki_3x3`[9]
  30. `dialarongbienkho_1x1`[1] → `tominuocthithanhmaki_3x3`[9] ⇒ `tominuocthitrongbienhanhmaki_3x3`[9]
  31. `diathitheokholua_2x1`[2] → `tominuoctrungrongbien_3x3`[9] ⇒ `tominuocthittrungrongbien_3x3`[9]
  32. `batnarutomakivahanhla_2x1`[2] → `tominuoctrungrongbien_3x3`[9] ⇒ `tominuoctrungrongbienhanhmaki_3x3`[9]
  33. `diathitheokholua_2x1`[2] → `tominuoctrunghanhmaki_3x3`[9] ⇒ `tominuocthittrunghanhmaki_3x3`[9]
  34. `dialarongbienkho_1x1`[1] → `tominuoctrunghanhmaki_3x3`[9] ⇒ `tominuoctrungrongbienhanhmaki_3x3`[9]
  35. `diathitheokholua_2x1`[2] → `tominuocrongbienhanhmaki_3x3`[9] ⇒ `tominuocthitrongbienhanhmaki_3x3`[9]
  36. `diatrungngamtuongcatdoi_1x1`[1] → `tominuocrongbienhanhmaki_3x3`[9] ⇒ `tominuoctrungrongbienhanhmaki_3x3`[9]
  37. `batnarutomakivahanhla_2x1`[2] → `tominuocthittrungrongbien_3x3`[9] ⇒ `toramenhoanthien_3x3`[9]
  38. `dialarongbienkho_1x1`[1] → `tominuocthittrunghanhmaki_3x3`[9] ⇒ `toramenhoanthien_3x3`[9]
  39. `diatrungngamtuongcatdoi_1x1`[1] → `tominuocthitrongbienhanhmaki_3x3`[9] ⇒ `toramenhoanthien_3x3`[9]
  40. `diathitheokholua_2x1`[2] → `tominuoctrungrongbienhanhmaki_3x3`[9] ⇒ `toramenhoanthien_3x3`[9]
  41. `batgiavi_1x1`[1] → `noinuocmonggio_4x4`[16] ⇒ `noinuocdungramen_4x4`[16]
- **Lời giải (11 lần ghép, 127 trạng thái khả dĩ):**
  1. #1: kéo `daongan_2x1` lên `monggiolon_2x1`
  2. #2: kéo `monggiocat_2x1` lên `noinuocsoi_4x4`
  3. #3: kéo `batgiavi_1x1` lên `noinuocmonggio_4x4`
  4. #5: kéo `diamiramentuoi_2x1` lên `tokieunhat_3x3`
  5. #6: kéo `tovatmi_3x3` lên `noinuocgiavi_4x4`
  6. #7: kéo `daongan_2x1` lên `cuonthitheobaoroi_2x1` — daongan_2x1 hết lượt
  7. #8: kéo `maykholua01_1x2` lên `diathitheocat_2x1`
  8. #9: kéo `diathitheokholua_2x1` lên `tominuoc_3x3`
  9. #13: kéo `diatrungngamtuongcatdoi_1x1` lên `tominuocthit_3x3`
  10. #25: kéo `dialarongbienkho_1x1` lên `tominuocthittrung_3x3`
  11. #37: kéo `batnarutomakivahanhla_2x1` lên `tominuocthittrungrongbien_3x3`
  → còn 1 món lên bảng: `toramenhoanthien_3x3`[9] — 9/9 ô (khít)

## L152 · noodle-d — "Spicy Noodles" (Noodle)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 6x6:** `chaoganggkembep_3x3`[9] (KHÓA), `chautomtuoi_2x2`[4], `chaidauan01_1x1`[1], `khaytrunghaiqua_2x1`[2], `batgiadohe_2x1`[2], `sotpatthai_1x1`[1], `batlacnguyen_1x1`[1], `goisoipadthaikho_1x2`[2], `batnuocngam_2x2`[4], `keothucpham_2x1`[2]  → tổng 28 ô
- **Công thức (37/37 dùng được):**
  1. `keothucpham_2x1`[2] → `chautomtuoi_2x2`[4] ⇒ `diatomtuoibocvo_2x1`[2]
  2. `goisoipadthaikho_1x2`[2] → `batnuocngam_2x2`[4] ⇒ `diamidangam_2x2`[4]
  3. `chaidauan01_1x1`[1] → `chaoganggkembep_3x3`[9] ⇒ `chaogangdauan_3x3`[9] (KHÓA)
  4. `diatomtuoibocvo_2x1`[2] → `chaogangdauan_3x3`[9] ⇒ `chaogangtom_3x3`[9] (KHÓA)
  5. `khaytrunghaiqua_2x1`[2] → `chaogangtom_3x3`[9] ⇒ `chaogangtomtrung_3x3`[9] (KHÓA)
  6. `sotpatthai_1x1`[1] → `chaogangtom_3x3`[9] ⇒ `chaogangtomsot_3x3`[9] (KHÓA)
  7. `diamidangam_2x2`[4] → `chaogangtom_3x3`[9] ⇒ `chaogangtommi_3x3`[9] (KHÓA)
  8. `batgiadohe_2x1`[2] → `chaogangtom_3x3`[9] ⇒ `chaogangtomrau_3x3`[9] (KHÓA)
  9. `sotpatthai_1x1`[1] → `chaogangtomtrung_3x3`[9] ⇒ `chaogangtomtrungsot_3x3`[9] (KHÓA)
  10. `diamidangam_2x2`[4] → `chaogangtomtrung_3x3`[9] ⇒ `chaogangtomtrungmi_3x3`[9] (KHÓA)
  11. `batgiadohe_2x1`[2] → `chaogangtomtrung_3x3`[9] ⇒ `chaogangtomtrungrau_3x3`[9] (KHÓA)
  12. `khaytrunghaiqua_2x1`[2] → `chaogangtomsot_3x3`[9] ⇒ `chaogangtomtrungsot_3x3`[9] (KHÓA)
  13. `diamidangam_2x2`[4] → `chaogangtomsot_3x3`[9] ⇒ `chaogangtomsotmi_3x3`[9] (KHÓA)
  14. `batgiadohe_2x1`[2] → `chaogangtomsot_3x3`[9] ⇒ `chaogangtomsotrau_3x3`[9] (KHÓA)
  15. `khaytrunghaiqua_2x1`[2] → `chaogangtommi_3x3`[9] ⇒ `chaogangtomtrungmi_3x3`[9] (KHÓA)
  16. `sotpatthai_1x1`[1] → `chaogangtommi_3x3`[9] ⇒ `chaogangtomsotmi_3x3`[9] (KHÓA)
  17. `batgiadohe_2x1`[2] → `chaogangtommi_3x3`[9] ⇒ `chaogangtommirau_3x3`[9] (KHÓA)
  18. `khaytrunghaiqua_2x1`[2] → `chaogangtomrau_3x3`[9] ⇒ `chaogangtomtrungrau_3x3`[9] (KHÓA)
  19. `sotpatthai_1x1`[1] → `chaogangtomrau_3x3`[9] ⇒ `chaogangtomsotrau_3x3`[9] (KHÓA)
  20. `diamidangam_2x2`[4] → `chaogangtomrau_3x3`[9] ⇒ `chaogangtommirau_3x3`[9] (KHÓA)
  21. `diamidangam_2x2`[4] → `chaogangtomtrungsot_3x3`[9] ⇒ `chaogangtomtrungsotmi_3x3`[9] (KHÓA)
  22. `batgiadohe_2x1`[2] → `chaogangtomtrungsot_3x3`[9] ⇒ `chaogangtomtrungsotrau_3x3`[9] (KHÓA)
  23. `sotpatthai_1x1`[1] → `chaogangtomtrungmi_3x3`[9] ⇒ `chaogangtomtrungsotmi_3x3`[9] (KHÓA)
  24. `batgiadohe_2x1`[2] → `chaogangtomtrungmi_3x3`[9] ⇒ `chaogangtomtrungmirau_3x3`[9] (KHÓA)
  25. `sotpatthai_1x1`[1] → `chaogangtomtrungrau_3x3`[9] ⇒ `chaogangtomtrungsotrau_3x3`[9] (KHÓA)
  26. `diamidangam_2x2`[4] → `chaogangtomtrungrau_3x3`[9] ⇒ `chaogangtomtrungmirau_3x3`[9] (KHÓA)
  27. `khaytrunghaiqua_2x1`[2] → `chaogangtomsotmi_3x3`[9] ⇒ `chaogangtomtrungsotmi_3x3`[9] (KHÓA)
  28. `batgiadohe_2x1`[2] → `chaogangtomsotmi_3x3`[9] ⇒ `chaogangtomsotmirau_3x3`[9] (KHÓA)
  29. `khaytrunghaiqua_2x1`[2] → `chaogangtomsotrau_3x3`[9] ⇒ `chaogangtomtrungsotrau_3x3`[9] (KHÓA)
  30. `diamidangam_2x2`[4] → `chaogangtomsotrau_3x3`[9] ⇒ `chaogangtomsotmirau_3x3`[9] (KHÓA)
  31. `khaytrunghaiqua_2x1`[2] → `chaogangtommirau_3x3`[9] ⇒ `chaogangtomtrungmirau_3x3`[9] (KHÓA)
  32. `sotpatthai_1x1`[1] → `chaogangtommirau_3x3`[9] ⇒ `chaogangtomsotmirau_3x3`[9] (KHÓA)
  33. `batgiadohe_2x1`[2] → `chaogangtomtrungsotmi_3x3`[9] ⇒ `diapadthai_3x3`[9]
  34. `diamidangam_2x2`[4] → `chaogangtomtrungsotrau_3x3`[9] ⇒ `diapadthai_3x3`[9]
  35. `sotpatthai_1x1`[1] → `chaogangtomtrungmirau_3x3`[9] ⇒ `diapadthai_3x3`[9]
  36. `khaytrunghaiqua_2x1`[2] → `chaogangtomsotmirau_3x3`[9] ⇒ `diapadthai_3x3`[9]
  37. `batlacnguyen_1x1`[1] → `diapadthai_3x3`[9] ⇒ `diapadthaidauphong_3x3`[9]
- **Lời giải (8 lần ghép, 113 trạng thái khả dĩ):**
  1. #1: kéo `keothucpham_2x1` lên `chautomtuoi_2x2`
  2. #2: kéo `goisoipadthaikho_1x2` lên `batnuocngam_2x2`
  3. #3: kéo `chaidauan01_1x1` lên `chaoganggkembep_3x3`
  4. #4: kéo `diatomtuoibocvo_2x1` lên `chaogangdauan_3x3`
  5. #5: kéo `khaytrunghaiqua_2x1` lên `chaogangtom_3x3`
  6. #9: kéo `sotpatthai_1x1` lên `chaogangtomtrung_3x3`
  7. #21: kéo `diamidangam_2x2` lên `chaogangtomtrungsot_3x3`
  8. #33: kéo `batgiadohe_2x1` lên `chaogangtomtrungsotmi_3x3`
  → còn 2 món lên bảng: `batlacnguyen_1x1`[1], `diapadthai_3x3`[9] — 10/12 ô (dư 2)

## L153 · packagedelivery-a — "Farm Fresh Crate" (Package Delivery)
- **Bảng:** 30 ô — Grid_1 6x5
- **Khay 8x7:** `phomailon_2x2`[4], `giaybiaboc_2x2`[4], `nhieucarotconla_1x3`[3], `daongan_2x1`[2], `catim_1x2`[2], `naichuoi_2x2`[4], `thitbosong01_3x2`[6], `tuizip_3x2`[6], `miengcahoi_2x2`[4], `khayxop_2x2`[4], `bocthucpham_2x2`[4], `nhieuchanhvang_2x1`[2]  → tổng 45 ô
- **Công thức (5/5 dùng được):**
  1. `phomailon_2x2`[4] → `giaybiaboc_2x2`[4] ⇒ `giaybocphomai_2x2`[4]  _[giayBocPhoMai02 Visual]_
  2. `daongan_2x1`[2] → `nhieucarotconla_1x3`[3] ⇒ `nhieucarot_1x2`[2]  _[chemdua Visual]_
  3. `thitbosong01_3x2`[6] → `tuizip_3x2`[6] ⇒ `thitbosongtuizip_3x2`[6]
  4. `miengcahoi_2x2`[4] → `khayxop_2x2`[4] ⇒ `miengcahoikhay_2x2`[4]
  5. `bocthucpham_2x2`[4] → `miengcahoikhay_2x2`[4] ⇒ `miengcahoikhayboc_2x2`[4]
- **Lời giải (4 lần ghép, 24 trạng thái khả dĩ):**
  1. #1: kéo `phomailon_2x2` lên `giaybiaboc_2x2`
  2. #2: kéo `daongan_2x1` lên `nhieucarotconla_1x3`
  3. #4: kéo `miengcahoi_2x2` lên `khayxop_2x2`
  4. #5: kéo `bocthucpham_2x2` lên `miengcahoikhay_2x2`
  → còn 8 món lên bảng: `catim_1x2`[2], `giaybocphomai_2x2`[4], `miengcahoikhayboc_2x2`[4], `naichuoi_2x2`[4], `nhieucarot_1x2`[2], `nhieuchanhvang_2x1`[2], `thitbosong01_3x2`[6], `tuizip_3x2`[6] — 30/30 ô (khít)

## L154 · packagedelivery-b — "Clothes Box" (Package Delivery)
- **Bảng:** 30 ô — Grid_1 3x5; Grid_2 3x5
- **Khay 8x6:** `aokhoacbo_2x2`[4], `quanbo_2x3`[6], `vaybinhan_2x3`[6], `banla_2x2`[4], `tattrai_1x2`[2], `tattphai_1x2`[2], `muluoitrai_2x1`[2], `nuochoaxitquancao_1x2`[2], `thucamon_1x2`[2], `hopdepmo_2x2`[4], `naphopdep_2x2`[4], `thobong_2x3`[6]  → tổng 44 ô
- **Công thức (5/5 dùng được):**
  1. `aokhoacbo_2x2`[4] → `quanbo_2x3`[6] ⇒ `aoquanbo_2x2`[4]  _[chongQuanAo 52]_
  2. `quanbo_2x3`[6] → `aokhoacbo_2x2`[4] ⇒ `aoquanbo_2x2`[4]  _[chongKhanTam Visual]_
  3. `tattphai_1x2`[2] ⇄ `tattrai_1x2`[2] ⇒ `doitat_1x2`[2]  _[doiTat Visual]_
  4. `naphopdep_2x2`[4] → `hopdepmo_2x2`[4] ⇒ `hopdepdong_2x2`[4]
  5. `banla_2x2`[4] → `vaybinhan_2x3`[6] ⇒ `vayphanggap_2x2`[4]  _[laQuanAo Visual]_
- **Lời giải (3 lần ghép, 16 trạng thái khả dĩ):**
  1. #1: kéo `aokhoacbo_2x2` lên `quanbo_2x3`
  2. #3: kéo `tattphai_1x2` lên `tattrai_1x2`
  3. #5: kéo `banla_2x2` lên `vaybinhan_2x3`
  → còn 9 món lên bảng: `aoquanbo_2x2`[4], `doitat_1x2`[2], `hopdepmo_2x2`[4], `muluoitrai_2x1`[2], `naphopdep_2x2`[4], `nuochoaxitquancao_1x2`[2], `thobong_2x3`[6], `thucamon_1x2`[2], `vayphanggap_2x2`[4] — 30/30 ô (khít)

## L155 · packagedelivery-c — "Pink Vanity Box" (Package Delivery)
- **Bảng:** 25 ô — Grid_1 2x2; Grid_2 2x2; Grid_3 2x3; Grid_4 2x3; Grid_5 1x5
- **Khay 6x5:** `bangphanthieu_2x2`[4], `phanhong_1x1`[1], `phando_1x1`[1], `goimatna_2x2`[4], `luocgoto_1x2`[2], `chailankhumui_1x2`[2], `damassage_1x2`[2], `bangdo_2x1`[2], `son01_1x2`[2], `kepmi_2x1`[2], `doimigia_2x1`[2], `khaydungmigiathieu_2x2`[4]  → tổng 28 ô
- **Công thức (5/5 dùng được):**
  1. `phanhong_1x1`[1] → `bangphanthieu_2x2`[4] ⇒ `bangphanhong_2x2`[4]  _[BangPhan 53 Visual]_
  2. `phando_1x1`[1] → `bangphanthieu_2x2`[4] ⇒ `bangphando_2x2`[4]  _[BangPhan 53 Visual]_
  3. `phando_1x1`[1] → `bangphanhong_2x2`[4] ⇒ `bangphandohong_2x2`[4]  _[BangPhan 53 Visual]_
  4. `phanhong_1x1`[1] → `bangphando_2x2`[4] ⇒ `bangphandohong_2x2`[4]  _[BangPhan 53 Visual]_
  5. `doimigia_2x1`[2] → `khaydungmigiathieu_2x2`[4] ⇒ `khaydungmigia_2x2`[4]  _[Nhet A vao B Visual]_
- **Lời giải (2 lần ghép, 10 trạng thái khả dĩ):**
  1. #1: kéo `phanhong_1x1` lên `bangphanthieu_2x2`
  2. #5: kéo `doimigia_2x1` lên `khaydungmigiathieu_2x2`
  → còn 10 món lên bảng: `bangdo_2x1`[2], `bangphanhong_2x2`[4], `chailankhumui_1x2`[2], `damassage_1x2`[2], `goimatna_2x2`[4], `kepmi_2x1`[2], `khaydungmigia_2x2`[4], `luocgoto_1x2`[2], `phando_1x1`[1], `son01_1x2`[2] — 25/25 ô (khít)

## L156 · packagedelivery-d — "Food Delivery" (Package Delivery)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 7x6:** `sandwich_2x2`[4], `hopdungtrong_2x2`[4], `napdungsandwich_2x2`[4], `batsalad_2x2`[4], `hopgiaydungsaladthieu_2x2`[4], `napdunghopsalad_2x2`[4], `mayxay_2x3`[6], `batduahaucatmieng_2x2`[4], `chaithuytinhtrongmo_1x2`[2], `napchaithuytinh_1x1`[1], `goisotsalad_1x1`[1], `tuigiaytrong_1x2`[2], `bodaonia_1x2`[2]  → tổng 42 ô
- **Công thức (8/8 dùng được):**
  1. `sandwich_2x2`[4] → `hopdungtrong_2x2`[4] ⇒ `hopdungsandwich_2x2`[4]  _[Nhet A vao B Visual]_
  2. `napdungsandwich_2x2`[4] → `hopdungsandwich_2x2`[4] ⇒ `hopdungsandwichdong_2x2`[4]  _[Nhet A vao B Visual]_
  3. `batsalad_2x2`[4] → `hopgiaydungsaladthieu_2x2`[4] ⇒ `hopgiaydungsaladmo_2x2`[4]  _[Nhet A vao B Visual]_
  4. `napdunghopsalad_2x2`[4] → `hopgiaydungsaladmo_2x2`[4] ⇒ `hopgiaydungsaladdong_2x2`[4]  _[Nhet A vao B Visual]_
  5. `batduahaucatmieng_2x2`[4] → `mayxay_2x3`[6] ⇒ `mayxaynuocduahau_2x3`[6]  _[xaySinhToDuaHau Visual]_
  6. `mayxaynuocduahau_2x3`[6] → `chaithuytinhtrongmo_1x2`[2] ⇒ `chainuocduahaumo_1x2`[2]  _[xaySinhToDuaHau Visual]_
  7. `napchaithuytinh_1x1`[1] → `chainuocduahaumo_1x2`[2] ⇒ `chainuocduahaudong_1x2`[2]  _[Nhet A vao B Visual]_
  8. `bodaonia_1x2`[2] → `tuigiaytrong_1x2`[2] ⇒ `tuigiaydungdaonia_1x2`[2]
- **Lời giải (6 lần ghép, 72 trạng thái khả dĩ):**
  1. #1: kéo `sandwich_2x2` lên `hopdungtrong_2x2`
  2. #2: kéo `napdungsandwich_2x2` lên `hopdungsandwich_2x2`
  3. #3: kéo `batsalad_2x2` lên `hopgiaydungsaladthieu_2x2`
  4. #4: kéo `napdunghopsalad_2x2` lên `hopgiaydungsaladmo_2x2`
  5. #5: kéo `batduahaucatmieng_2x2` lên `mayxay_2x3`
  6. #6: kéo `mayxaynuocduahau_2x3` lên `chaithuytinhtrongmo_1x2`
  → còn 7 món lên bảng: `bodaonia_1x2`[2], `chainuocduahaumo_1x2`[2], `goisotsalad_1x1`[1], `hopdungsandwichdong_2x2`[4], `hopgiaydungsaladdong_2x2`[4], `napchaithuytinh_1x1`[1], `tuigiaytrong_1x2`[2] — 16/16 ô (khít)

## L157 · packagedelivery-e — "Coffee Takeaway" (Package Delivery)
- **Bảng:** 12 ô — Grid_1 4x3
- **Khay 6x5:** `chainhuakhong_1x2`[2], `coccaphepkemrayloc_2x3`[6], `batbotcaphe_1x1`[1], `amnuocsoi_2x2`[4], `cockemsua_1x2`[2], `goibanhsungbo_2x1`[2], `nhieugoiduong_1x2`[2], `batbanhqui_2x2`[4], `giaynilongboc_2x2`[4], `onghutnhua_2x1`[2]  → tổng 29 ô
- **Công thức (5/5 dùng được):**
  1. `batbotcaphe_1x1`[1] → `coccaphepkemrayloc_2x3`[6] ⇒ `cocphacaphechoaphe_2x3`[6]  _[doBot Set Visual]_
  2. `amnuocsoi_2x2`[4] → `cocphacaphechoaphe_2x3`[6] ⇒ `coccaphe_2x2`[4]  _[Do Nuoc Set Visual]_
  3. `cockemsua_1x2`[2] → `coccaphe_2x2`[4] ⇒ `coccaphesua_2x2`[4]  _[Do Nuoc Set Visual]_
  4. `coccaphesua_2x2`[4] → `chainhuakhong_1x2`[2] ⇒ `chaicaphe_1x2`[2]  _[Do Nuoc Set Visual]_
  5. `batbanhqui_2x2`[4] → `giaynilongboc_2x2`[4] ⇒ `bocbanhqui_2x2`[4]
- **Lời giải (5 lần ghép, 10 trạng thái khả dĩ):**
  1. #1: kéo `batbotcaphe_1x1` lên `coccaphepkemrayloc_2x3`
  2. #2: kéo `amnuocsoi_2x2` lên `cocphacaphechoaphe_2x3`
  3. #3: kéo `cockemsua_1x2` lên `coccaphe_2x2`
  4. #4: kéo `coccaphesua_2x2` lên `chainhuakhong_1x2`
  5. #5: kéo `batbanhqui_2x2` lên `giaynilongboc_2x2`
  → còn 5 món lên bảng: `bocbanhqui_2x2`[4], `chaicaphe_1x2`[2], `goibanhsungbo_2x1`[2], `nhieugoiduong_1x2`[2], `onghutnhua_2x1`[2] — 12/12 ô (khít)

## L158 · petspace-a — "Kitty Haven" (Pet Space)

Level 31, Chapter 6 — thiết kế lại 2026-12-15, người dùng duyệt.
- **Bảng:** 20 ô — Grid_1 5x4
- **Khay 6x5:** `ghesofatrong_3x2`[6], `giuongdemchomeo_2x2`[4], `conmeodoi_1x2`[2], `conmeobeocuontron_2x2`[4], `conmeongu_2x1`[2], `conmeotamthe_2x1`[2], `trucaomong_1x2`[2], `tuidoanchomeo_1x1`[1], `khaydoanchomeotrong_1x1`[1], `cuonlen_1x1`[1], `bongdochoi_1x1`[1], `cadochoi_1x1`[1]  → tổng 27 ô
- **Công thức (5/5 bắt buộc):**
  1. `conmeongu_2x1`[2] → `giuongdemchomeo_2x2`[4] ⇒ `giuongdemmeongu_2x2`[4]
  2. `tuidoanchomeo_1x1`[1] → `khaydoanchomeotrong_1x1`[1] ⇒ `khaydoanday_1x1`[1]
  3. `khaydoanday_1x1`[1] ⇄ `conmeodoi_1x2`[2] ⇒ `conmeoan_1x2`[2]
  4. `cuonlen_1x1`[1] → `conmeobeocuontron_2x2`[4] ⇒ `conmeocuonlen_2x2`[4]
  5. `conmeotamthe_2x1`[2] → `ghesofatrong_3x2`[6] ⇒ `ghesofacomeo_3x2`[6]
- **Lời giải (5 lần ghép, 12 bước):** ghép đủ 5 công thức (tiết kiệm 7 ô: 27 → 20), rồi đặt sofa có mèo, nệm có mèo ngủ, mèo ôm len, trụ cào móng, mèo đang ăn, bóng, cá — 20/20 ô (khít). Bỏ lần ghép nào cũng thừa ô.

## L159 · petspace-b — "Hamster Home" (Pet Space)

Level 33, Chapter 6 — thiết kế lại 2026-12-15, người dùng duyệt.
- **Bảng:** 24 ô — Grid_1 6x4
- **Khay 6x6 (xếp kín):** `sannhago_3x3`[9], `tuidoanchochuot_2x2`[4], `vongchaychochuot_2x2`[4], `chaudoanhamstertrong_2x2`[4], `chainuoc01_1x2`[2], `cauthanggo_1x2`[2], `ongchui_1x2`[2], `ongugo_2x1`[2], `khungnhachochuot_1x1`[1], `chuothamsterngu_1x1`[1], `chuothamster_1x1`[1], `binhnuochochuottrong_1x1`[1], `tuimunlot_1x1`[1], `hathuongduong_1x1`[1], `damairang_1x1`[1]  → tổng 36 ô
- **Công thức (9 công thức, 7 lần ghép bắt buộc):**
  1. `khungnhachochuot_1x1`[1] → `sannhago_3x3`[9] ⇒ `nhavasan_3x3`[9]
  2. `cauthanggo_1x2`[2] → `sannhago_3x3`[9] ⇒ `sanvacauthang_3x3`[9]
  3. `cauthanggo_1x2`[2] → `nhavasan_3x3`[9] ⇒ `nhachuothamster_3x3`[9]
  4. `khungnhachochuot_1x1`[1] → `sanvacauthang_3x3`[9] ⇒ `nhachuothamster_3x3`[9]
  5. `chuothamsterngu_1x1`[1] → `nhachuothamster_3x3`[9] ⇒ `nhacohamsterngu_3x3`[9]
  6. `chuothamster_1x1`[1] → `vongchaychochuot_2x2`[4] ⇒ `vongchaychuothamster_2x2`[4]
  7. `chainuoc01_1x2`[2] → `binhnuochochuottrong_1x1`[1] ⇒ `binhnuochochuotday_1x1`[1]
  8. `tuidoanchochuot_2x2`[4] → `chaudoanhamstertrong_2x2`[4] ⇒ `chaudoanchuotday_2x2`[4]
  9. `tuimunlot_1x1`[1] → `ongugo_2x1`[2] ⇒ `ongucolot_2x1`[2]
- **Lời giải (7 lần ghép, 15 bước):** nhà chuột lắp khung + thang (thứ tự nào cũng được) rồi cho hamster ngủ vào; ghép vòng chạy, bình nước, chậu đồ ăn, ổ ngủ (tiết kiệm 12 ô: 36 → 24); đặt nhà có hamster ngủ, vòng chạy, chậu đầy, ống chui, ổ có lót, bình đầy, hạt hướng dương, đá mài răng — 24/24 ô (khít). Bỏ lần ghép nào cũng thừa ô.

## L160 · petspace-c — "Puppy Playground" (Pet Space)

Level 32, Chapter 6 — thiết kế lại 2026-12-15, người dùng duyệt.
- **Bảng:** 20 ô — Grid_1 5x4
- **Khay 6x6:** `nhieutamgo_3x3`[9], `nemcho_2x2`[4], `bua_1x2`[2], `concholonngu_1x2`[2], `conchodoi_1x2`[2], `daydatcho_1x2`[2], `concorginamhinhchuL_2x2`[3], `thungsondo_1x1`[1], `cucxuong_1x1`[1], `conshibangoi_1x1`[1], `khanquangtamgiac_1x1`[1], `bongtennis_1x1`[1], `concuncon_1x1`[1], `batnuoccho_1x1`[1], `diafrisbee_1x1`[1]  → tổng 32 ô
- **Công thức (7/7 bắt buộc):**
  1. `bua_1x2`[2] → `nhieutamgo_3x3`[9] ⇒ `chuongsonvang_3x2`[6]
  2. `thungsondo_1x1`[1] → `chuongsonvang_3x2`[6] ⇒ `chuongchogo_3x2`[6]
  3. `concholonngu_1x2`[2] → `chuongchogo_3x2`[6] ⇒ `chuongchongu_3x2`[6]
  4. `khanquangtamgiac_1x1`[1] → `conshibangoi_1x1`[1] ⇒ `conshibangoibuockhan_1x1`[1]
  5. `cucxuong_1x1`[1] → `conchodoi_1x2`[2] ⇒ `conchogapxuong_1x2`[2]
  6. `bongtennis_1x1`[1] → `concorginamhinhchuL_2x2`[3] ⇒ `concorgiombong_2x2`[3]
  7. `concuncon_1x1`[1] → `nemcho_2x2`[4] ⇒ `nemcocun_2x2`[4]
- **Lời giải (7 lần ghép, 15 bước):** ghép đủ 7 công thức (tiết kiệm 12 ô: 32 → 20), rồi đặt chuồng có chó ngủ, nệm có cún, chó gặm xương, dây dắt, corgi ôm bóng, shiba quàng khăn, bát nước, frisbee — 20/20 ô (khít). Bỏ lần ghép nào cũng thừa ô.

## L161 · petspace-d — "Little Pond" (Pet Space)

Level 34, Chapter 6 (cuối chapter) — thiết kế lại 2026-12-15, người dùng duyệt.
- **Bảng:** 18 ô — Grid_1 6x3; `chaudalonnuoica_3x3` KHÓA đặt sẵn ở nửa trái
- **Khay 6x5 (xếp kín 28 ô):** `tuicakoi_2x2`[4], `nhieusenmotla_2x2`[4], `xodasoi_2x2`[4], `nhieucaytieucanh_2x1`[2], `khungtochimbanggo_1x2`[2], `cotgo_1x2`[2], `bechimtamtrong_1x2`[2], `dendalong_1x2`[2], `chimse_1x1`[1], `chimxanh_1x1`[1], `binhtuoinuoc_1x1`[1], `conech_1x1`[1], `tuihatgiong_1x1`[1], `chaudattrong_1x1`[1]  → tổng 28 ô
- **Công thức (19 công thức, 9 lần ghép bắt buộc):**
  1. `nhieusenmotla_2x2`[4] → `chaudalonnuoica_3x3`[9] ⇒ `chaudanhieusen_3x3`[9] (KHÓA)
  2. `nhieucaytieucanh_2x1`[2] → `chaudalonnuoica_3x3`[9] ⇒ `chaudanhieucay_3x3`[9] (KHÓA)
  3. `xodasoi_2x2`[4] → `chaudalonnuoica_3x3`[9] ⇒ `chaudanhieusoi_3x3`[9] (KHÓA)
  4. `nhieucaytieucanh_2x1`[2] → `chaudanhieusen_3x3`[9] ⇒ `chaudanhieusencay_3x3`[9] (KHÓA)
  5. `xodasoi_2x2`[4] → `chaudanhieusen_3x3`[9] ⇒ `chaudanhieusensoi_3x3`[9] (KHÓA)
  6. `nhieusenmotla_2x2`[4] → `chaudanhieucay_3x3`[9] ⇒ `chaudanhieusencay_3x3`[9] (KHÓA)
  7. `xodasoi_2x2`[4] → `chaudanhieucay_3x3`[9] ⇒ `chaudanhieucaysoi_3x3`[9] (KHÓA)
  8. `nhieusenmotla_2x2`[4] → `chaudanhieusoi_3x3`[9] ⇒ `chaudanhieusensoi_3x3`[9] (KHÓA)
  9. `nhieucaytieucanh_2x1`[2] → `chaudanhieusoi_3x3`[9] ⇒ `chaudanhieucaysoi_3x3`[9] (KHÓA)
  10. `xodasoi_2x2`[4] → `chaudanhieusencay_3x3`[9] ⇒ `chaudalonhoanthien_3x3`[9] (KHÓA)
  11. `nhieucaytieucanh_2x1`[2] → `chaudanhieusensoi_3x3`[9] ⇒ `chaudalonhoanthien_3x3`[9] (KHÓA)
  12. `nhieusenmotla_2x2`[4] → `chaudanhieucaysoi_3x3`[9] ⇒ `chaudalonhoanthien_3x3`[9] (KHÓA)
  13. `tuicakoi_2x2`[4] → `chaudalonhoanthien_3x3`[9] ⇒ `chaudalonthacakoi_3x3`[9] (KHÓA)
  14. `khungtochimbanggo_1x2`[2] → `cotgo_1x2`[2] ⇒ `tochim_1x3`[3]
  15. `cotgo_1x2`[2] → `khungtochimbanggo_1x2`[2] ⇒ `tochim_1x3`[3]
  16. `chimse_1x1`[1] → `tochim_1x3`[3] ⇒ `tochimse_1x3`[3]
  17. `binhtuoinuoc_1x1`[1] → `bechimtamtrong_1x2`[2] ⇒ `bechimtamconuoc_1x2`[2]
  18. `chimxanh_1x1`[1] → `bechimtamconuoc_1x2`[2] ⇒ `bechimtam_1x2`[2]
  19. `tuihatgiong_1x1`[1] → `chaudattrong_1x1`[1] ⇒ `chauhoano_1x1`[1]
- **Lời giải (9 lần ghép, 14 bước):** đổ sen, cây, sỏi vào chậu (thứ tự nào cũng được) rồi thả koi; ghép cột + khung tổ (chiều nào cũng được) rồi chim sẻ; bình tưới vào bể tắm rồi chim xanh; hạt giống vào chậu đất (tiết kiệm 19 ô: 28 → 9); nửa phải: tổ chim 1x3, bể tắm trên con ếch, đèn đá trên chậu hoa — 18/18 ô (khít). Bỏ lần ghép nào cũng thừa ô.

## L176 · petspace-e — "Bunny Hutch" (Pet Space)

Level mới 2026-12-15 (Level 33, Chapter 6), người dùng duyệt. `Assets/_Game/Levels/level_176.json`.
- **Bảng:** 20 ô — Grid_1 5x4 (chuồng thỏ gỗ lót rơm)
- **Khay 6x5:** `khungnhatho_2x3`[6], `giolotvai_2x2`[4], `mangcotrong_2x1`[2], `bocokho_2x1`[2], `khayvesinhtho_2x1`[2], `maichuongtho_2x1`[2], `thodoi_1x2`[2], `chaucoluamach_1x2`[2], `carot_1x1`[1], `thocon_1x1`[1], `thongu_1x1`[1], `biententho_1x1`[1], `xalach_1x1`[1], `diatrongtho_1x1`[1], `batnuoctho_1x1`[1]  → tổng 29 ô
- **Công thức (7, đều bắt buộc):**
  1. `maichuongtho_2x1`[2] → `khungnhatho_2x3`[6] ⇒ `nhatho_2x3`[6]
  2. `biententho_1x1`[1] → `nhatho_2x3`[6] ⇒ `nhathocobien_2x3`[6]
  3. `thongu_1x1`[1] → `nhathocobien_2x3`[6] ⇒ `nhacothongu_2x3`[6]
  4. `bocokho_2x1`[2] → `mangcotrong_2x1`[2] ⇒ `mangdaycokho_2x1`[2]
  5. `carot_1x1`[1] → `thodoi_1x2`[2] ⇒ `thogamcarot_1x2`[2]
  6. `thocon_1x1`[1] → `giolotvai_2x2`[4] ⇒ `giocothocon_2x2`[4]
  7. `xalach_1x1`[1] → `diatrongtho_1x1`[1] ⇒ `diaxalach_1x1`[1]
- **Lời giải (7 lần ghép, 15 bước):** ghép đủ 7 (tiết kiệm 9 ô: 29 → 20), đặt nhà có thỏ ngủ, giỏ có thỏ con, máng cỏ, thỏ gặm cà rốt, khay vệ sinh, chậu cỏ lúa mì, đĩa xà lách, bát nước — 20/20 ô (khít). Bỏ lần ghép nào cũng thừa ô.

## L177 · petspace-f — "Grooming Day" (Pet Space)

Level mới 2026-12-15 (Level 35, Chapter 6), người dùng duyệt. `Assets/_Game/Levels/level_177.json`.
- **Bảng:** 24 ô — Grid_1 6x4 (bàn chăm sóc thú cưng)
- **Khay 6x6:** `bontamtrong_3x2`[6], `cholongroi_2x2`[4], `giokhansach_2x2`[4], `voisen_1x2`[2], `meouot_1x2`[2], `poodle_1x2`[2], `binhxitthom_1x2`[2], `chobanbun_2x1`[2], `khantam_2x1`[2], `daugoi_1x1`[1], `luocchai_1x1`[1], `maysay_1x1`[1], `nothatcho_1x1`[1], `vongcomeo_1x1`[1], `meocon_1x1`[1], `keotia_1x1`[1], `kemcatmong_1x1`[1], `banchaitam_1x1`[1]  → tổng 35 ô
- **Công thức (8, đều bắt buộc):**
  1. `voisen_1x2`[2] → `bontamtrong_3x2`[6] ⇒ `bontamconuoc_3x2`[6]
  2. `daugoi_1x1`[1] → `bontamconuoc_3x2`[6] ⇒ `bontamdaybot_3x2`[6]
  3. `chobanbun_2x1`[2] → `bontamdaybot_3x2`[6] ⇒ `chotamtrongbon_3x2`[6]
  4. `khantam_2x1`[2] → `meouot_1x2`[2] ⇒ `meoquankhan_1x2`[2]
  5. `maysay_1x1`[1] → `meoquankhan_1x2`[2] ⇒ `meolongbong_1x2`[2]
  6. `luocchai_1x1`[1] → `cholongroi_2x2`[4] ⇒ `cholongmuot_2x2`[4]
  7. `nothatcho_1x1`[1] → `poodle_1x2`[2] ⇒ `poodlethatno_1x2`[2]
  8. `vongcomeo_1x1`[1] → `meocon_1x1`[1] ⇒ `meocondeovong_1x1`[1]
- **Lời giải (8 lần ghép, 18 bước):** ghép đủ 8 (tiết kiệm 11 ô: 35 → 24), đặt chó tắm trong bồn, chó lông mượt, giỏ khăn sạch, mèo lông bông, poodle thắt nơ, bình xịt thơm, mèo con đeo vòng, kéo tỉa, kềm cắt móng, bàn chải — 24/24 ô (khít). Bỏ lần ghép nào cũng thừa ô.

## L178 · thefridge-e — "Meal Prep Sunday" (The Fridge)
- **Bảng:** 24 ô — Grid_1 4x2; Grid_2 4x2; Grid_3 2x2; Grid_4 2x2
- **Khay 8x5:** `hopchiangan_3x2`[6], `comtrang_1x1`[1], `garan_1x1`[1], `bongcaixanh_1x1`[1], `binhxaytrong_1x2`[2], `dautay_1x1`[1], `suachua_1x1`[1], `hutrong_1x2`[2], `yenmach_1x1`[1], `vietquat_1x1`[1], `tuiraurong_2x2`[4], `carot_1x1`[1], `hoptrungtrong_2x2`[4], `trungluoc_1x1`[1], `chainuoccam_1x2`[2], `tuitao_2x2`[4]  → tổng 33 ô
- **Công thức (9/9 dùng được, một chiều, level mới 2026-12-16):**
  1. `comtrang_1x1`[1] → `hopchiangan_3x2`[6] ⇒ `hopcom1_3x2`[6]
  2. `garan_1x1`[1] → `hopcom1_3x2`[6] ⇒ `hopcom2_3x2`[6]
  3. `bongcaixanh_1x1`[1] → `hopcom2_3x2`[6] ⇒ `hopcomday_3x2`[6]
  4. `dautay_1x1`[1] → `binhxaytrong_1x2`[2] ⇒ `binhdau_1x2`[2]
  5. `suachua_1x1`[1] → `binhdau_1x2`[2] ⇒ `binhsinhto_1x2`[2]
  6. `yenmach_1x1`[1] → `hutrong_1x2`[2] ⇒ `huyenmach_1x2`[2]
  7. `vietquat_1x1`[1] → `huyenmach_1x2`[2] ⇒ `huoats_1x2`[2]
  8. `carot_1x1`[1] → `tuiraurong_2x2`[4] ⇒ `tuicarot_2x2`[4]
  9. `trungluoc_1x1`[1] → `hoptrungtrong_2x2`[4] ⇒ `hoptrungluoc_2x2`[4]
- **Lời giải (9 lần ghép, 16 bước):** #1 → #2 → #3 (hộp cơm), #4 → #5 (sinh tố), #6 → #7 (yến mạch), #8, #9
  → còn 7 món lên bảng: `hopcomday_3x2`[6], `binhsinhto_1x2`[2], `huoats_1x2`[2], `chainuoccam_1x2`[2], `tuicarot_2x2`[4], `hoptrungluoc_2x2`[4], `tuitao_2x2`[4] — 24/24 ô (khít)

## L179 · thefridge-f — "Party Fridge" (The Fridge)
- **Bảng:** 24 ô — Grid_1 6x2; Grid_2 6x2
- **Khay 8x5:** `binhthuytinhtrong_2x2`[4], `nuocepdua_1x1`[1], `dabien_1x1`[1], `latcam_1x1`[1], `khaycupcaketrong_3x1`[3], `cupcake_1x1`[1], `tuibatkemhong_1x1`[1], `diatrong_2x2`[4], `duahau_1x1`[1], `chumnhoxanh_1x1`[1], `lytrong_1x2`[2], `thachdo_1x1`[1], `hopkemtrong2_2x2`[4], `vienkemdau_1x1`[1], `khayxucxichtrong_3x1`[3], `xucxich_1x1`[1], `chainuocngot_1x2`[2]×2  → tổng 34 ô
- **Công thức (10/10 dùng được, một chiều, level mới 2026-12-16):**
  1. `nuocepdua_1x1` → `binhthuytinhtrong_2x2` ⇒ `binhnuocdua_2x2`
  2. `dabien_1x1` → `binhnuocdua_2x2` ⇒ `binhnuocdua_da_2x2`
  3. `latcam_1x1` → `binhnuocdua_da_2x2` ⇒ `binhpunch_2x2`
  4. `cupcake_1x1` → `khaycupcaketrong_3x1` ⇒ `khaycupcake_3x1`
  5. `tuibatkemhong_1x1` → `khaycupcake_3x1` ⇒ `khaycupcakekem_3x1`
  6. `duahau_1x1` → `diatrong_2x2` ⇒ `diaduahau_2x2`
  7. `chumnhoxanh_1x1` → `diaduahau_2x2` ⇒ `diatraicay_2x2`
  8. `thachdo_1x1` → `lytrong_1x2` ⇒ `lythach_1x2`
  9. `vienkemdau_1x1` → `hopkemtrong2_2x2` ⇒ `hopkemdau_2x2`
  10. `xucxich_1x1` → `khayxucxichtrong_3x1` ⇒ `khayxucxich_3x1`
- **Lời giải (10 lần ghép, 18 bước):** #1 → #2 → #3 (bình punch), #4 → #5 (cupcake), #6 → #7 (đĩa trái cây), #8, #9, #10
  → còn 8 món lên bảng: `binhpunch_2x2`[4], `diatraicay_2x2`[4], `hopkemdau_2x2`[4], `khaycupcakekem_3x1`[3], `khayxucxich_3x1`[3], `lythach_1x2`[2], `chainuocngot_1x2`[2]×2 — 24/24 ô (khít)

## L180 · cozycorners-e — "Reading Nook" (Cozy Corners)
- **Bảng:** 20 ô — Grid_1 2x2 (trên); Grid_2 5x2 (giữa); Grid_3 3x2 (dưới) (kệ chữ thập)
- **Khay 7x5:** `chongsachdoxanh_2x2`[4], `nuachongsachxanh_1x2`[2], `chongsachdohong_2x2`[4], `nuachongsachhong_1x2`[2], `hopnen_1x1`[1], `denen_1x1`[1], `diem_1x1`[1], `nenhu_1x1`[1], `bongden_1x1`[1], `thandendocsach_1x2`[2], `kepsach_1x1`[1], `sachmo_2x1`[2], `meocon_1x1`[1], `goitron_2x1`[2], `xuongrong_1x1`[1], `binhhoakho_1x2`[2], `donghocat_1x1`[1]  → tổng 29 ô
- **Công thức (8, level mới 2026-12-16):**
  1. `nuachongsachxanh_1x2` ⇄ `chongsachdoxanh_2x2` ⇒ `chongsachxanh_2x2`
  2. `nuachongsachhong_1x2` ⇄ `chongsachdohong_2x2` ⇒ `chongsachhong_2x2`
  3. `hopnen_1x1` → `denen_1x1` ⇒ `nentrende_1x1` + `vohopnen_1x1` (rác)
  4. `diem_1x1` → `nentrende_1x1` ⇒ `nentrendesang_1x1` + `diem_1x1`
  5. `diem_1x1` → `nenhu_1x1` ⇒ `nenhusang_1x1` + `diem_1x1`
  6. `bongden_1x1` → `thandendocsach_1x2` ⇒ `dendocsachsang_1x2`
  7. `kepsach_1x1` → `sachmo_2x1` ⇒ `sachcokep_2x1`
  8. `meocon_1x1` → `goitron_2x1` ⇒ `meongutrengoi_2x1`
- **Lời giải (8 lần ghép, 1 rác, 19 bước):** `diem_1x1` dùng 2 lần (thắp nến trên đế, nến hũ).
  → 10 món lên bảng — 20/20 ô (khít)

## L181 · cozycorners-f — "Vinyl Corner" (Cozy Corners)
- **Bảng:** 20 ô — Grid_1 4x2 (mặt trên kệ); Grid_2, Grid_3, Grid_4 2x2 (3 ngăn hàng trên; hàng dưới là decor)
- **Khay 7x5:** `diathanxanh_1x1`[1], `vodiaxanh_1x2`[2], `diathanvang_1x1`[1], `vodiavang_1x2`[2], `hopdungdiatrong_2x2`[4], `diathanhong_1x1`[1], `mayquaydia_2x2`[4], `daydenled_1x1`[1], `khungtranhphongcanh_2x2`[4], `tainghe_1x1`[1], `giatreotainghe_1x2`[2], `sapmau_1x1`[1], `binhdenlava_1x2`[2], `loanho_1x2`[2], `chaucaytrauba_1x2`[2]  → tổng 30 ô
- **Công thức (10, level mới 2026-12-16):**
  1. `diathanxanh_1x1` → `vodiaxanh_1x2` ⇒ `albumxanh_1x2`
  2. `diathanvang_1x1` → `vodiavang_1x2` ⇒ `albumvang_1x2`
  3. `albumxanh_1x2` → `hopdungdiatrong_2x2` ⇒ `hopdungdiaxanh_2x2`
  4. `albumvang_1x2` → `hopdungdiatrong_2x2` ⇒ `hopdungdiavang_2x2`
  5. `albumvang_1x2` → `hopdungdiaxanh_2x2` ⇒ `hopdungdiadaydu_2x2`
  6. `albumxanh_1x2` → `hopdungdiavang_2x2` ⇒ `hopdungdiadaydu_2x2`
  7. `diathanhong_1x1` → `mayquaydia_2x2` ⇒ `mayquaydiadangphat_2x2`
  8. `daydenled_1x1` → `khungtranhphongcanh_2x2` ⇒ `khungtranhdensang_2x2`
  9. `tainghe_1x1` → `giatreotainghe_1x2` ⇒ `giatainghe_1x2`
  10. `sapmau_1x1` → `binhdenlava_1x2` ⇒ `denlava_1x2`
- **Lời giải (8 lần ghép, 15 bước):** 2 album vào hộp đựng đĩa theo thứ tự nào cũng được.
  → 7 món lên bảng — 20/20 ô (khít)

## L182 · lunchbox-f — "Sandwich Box" (Lunchbox)
- **Bảng:** 16 ô — Grid_1 2x4; Grid_2 2x4 (hộp cơm mint 2 ngăn)
- **Khay 6x5:** `daophetbo_1x2` (khoá, dùng 4 lần), `maynuongbanh_2x2` (khoá, dùng 1 lần), `obanhmi_2x2`, `xalach_1x1`, `phomai_1x1`, `giambong_1x1`, `cachua_1x1`, `trungluoc_1x1`, `banhmigoi_1x1`, `laxalach_2x2`
- **Công thức (10, Level 66 Chương 11, level mới 2026-12-17):**
  1. `obanhmi_2x2` → `daophetbo_1x2` ⇒ `daophetbo_1x2` + 2× `latbanh_2x2`
  2. `xalach_1x1` → `latbanh_2x2` ⇒ `banhxalach_2x2` → + `phomai_1x1` ⇒ `banhxalachphomai_2x2` → + `giambong_1x1` ⇒ `banhdaynhan_2x2`
  3. `latbanh_2x2` → `banhdaynhan_2x2` ⇒ `sandwich_2x2`; `sandwich_2x2` → `daophetbo_1x2` ⇒ `daophetbo_1x2` + 2× `nuasandwich_2x2`
  4. `cachua_1x1` → `daophetbo_1x2` ⇒ `daophetbo_1x2` + `cachualat_2x1`; `trungluoc_1x1` → `daophetbo_1x2` ⇒ `daophetbo_1x2` + `trungcatdoi_2x1`
  5. `banhmigoi_1x1` → `maynuongbanh_2x2` ⇒ `maynuongbanh_2x2` + `banhnuong_2x1`; `banhnuong_2x1` → `laxalach_2x2` ⇒ `banhnuongxalach_2x2`
- **Lời giải (10 lần ghép, 15 bước)**
  → 5 món lên bảng: 2× `nuasandwich_2x2`, `cachualat_2x1`, `trungcatdoi_2x1`, `banhnuongxalach_2x2` — 16/16 ô (khít)
- Ghi chú: dao phải khoá (nếu không, bộ giải đặt thẳng dao lên hộp để bỏ qua ghép); lá xà lách lót 2x2 để ghép bánh nướng bắt buộc.

## L183 · farmproduct-e — "Orchard Juice Crate" (Farm Product)
- **Bảng:** 16 ô — Grid_1 4x4 (thùng gỗ vườn táo)
- **Khay 7x5:** `mayepgo_2x3` (khoá, dùng 2 lần), `tuitaodo_2x1`, 3× `quale_1x1`, 5× `chaithuytinhrong_1x2`, `giomayrong_2x2`, `nhieutao_1x1`
- **Công thức (8 ghép + rác, Level 71 Chương 12, level mới 2026-12-17):**
  1. `tuitaodo_2x1` → `mayepgo_2x3` ⇒ `mayepgo_2x3` + `canuoctao_1x2` (dùng 3 lần) + `loitao_1x1` (rác)
  2. `quale_1x1` → `mayepgo_2x3` ⇒ `mayepgo_2x3` + `canuocle_1x2` (dùng 2 lần)
  3. `chaithuytinhrong_1x2` → `canuoctao_1x2` ⇒ `canuoctao_1x2` + `chainuoctao_1x2` (×3)
  4. `chaithuytinhrong_1x2` → `canuocle_1x2` ⇒ `canuocle_1x2` + `chainuocle_1x2` (×2)
  5. `nhieutao_1x1` → `giomayrong_2x2` ⇒ `giotao_2x2`
- **Lời giải (8 lần ghép + 1 rác, 17 bước)**
  → 8 món lên bảng: 3× `chainuoctao_1x2`, 2× `chainuocle_1x2`, `giotao_2x2`, 2× `quale_1x1` — 16/16 ô (khít)

## L184 · farmproduct-f — "Mill & Bakery" (Farm Product)
- **Bảng:** 20 ô — Grid_1 4x5 (thùng gỗ quai da)
- **Khay 7x6:** `coixay_2x2` (khoá, dùng 2 lần), `lonuong_2x2` (khoá, dùng 1 lần), 3× `bolua_1x2`, `daygai_1x1`, `totrong_2x2`, `trungga_1x1`, 2× `thanhbo_1x1`, `khaynuongrong_2x3`, `nhieutrung_1x1`, `giorom_2x2`, `binhsua_1x2`, `humuoi_1x1`
- **Công thức (9 ghép + rác, Level 72 cuối Chương 12, level mới 2026-12-17):**
  1. `bolua_1x2` → `coixay_2x2` ⇒ `coixay_2x2` + `baobotmo_2x2` (×2)
  2. `daygai_1x1` → `baobotmo_2x2` ⇒ `baobotbuoc_2x2`
  3. `baobotmo_2x2` → `totrong_2x2` ⇒ `tobot_2x2`
  4. `trungga_1x1` → `tobot_2x2` ⇒ `tobottrung_2x2` + `votrung_1x1` (rác)
  5. `thanhbo_1x1` → `tobottrung_2x2` ⇒ `tobotnhao_2x2`
  6. `tobotnhao_2x2` → `khaynuongrong_2x3` ⇒ `khaybanhmoc_2x3`
  7. `khaybanhmoc_2x3` → `lonuong_2x2` ⇒ `khaybanhchin_2x3`
  8. `nhieutrung_1x1` → `giorom_2x2` ⇒ `giotrung_2x2`
- **Lời giải (9 lần ghép + 1 rác, 17 bước)**
  → 7 món lên bảng: `khaybanhchin_2x3`, `baobotbuoc_2x2`, `giotrung_2x2`, `bolua_1x2`, `thanhbo_1x1`, `binhsua_1x2`, `humuoi_1x1` — 20/20 ô (khít)

## L185 · sushi-e — "Nigiri Counter" (Sushi)
- _Level 83, level mới 2026-12-17_
- **Bảng:** 10 ô — Grid_1 4x2 (8 nigiri); Grid_2 1x2 (đĩa gia vị), chung một quầy gỗ hinoki
- **Khay 6x4:** `noinuocsoi_2x2` (khóa), `daonhat_1x2` (dùng 3 lần), `khoicangu_2x1`, `khoicahoi_2x1`, `khoicatrap_2x1`, `namcom_1x1` x8, `rotomsong_1x1`, `diawasabi_1x1`, `diagunghong_1x1`  → tổng 23 ô
- **Công thức (8/8 dùng được, 12 lần ghép):**
  1. `daonhat_1x2` → `khoicangu_2x1` ⇒ `latcangu_1x1` x2 + dao giữ lại
  2. `daonhat_1x2` → `khoicahoi_2x1` ⇒ `latcahoi_1x1` x2 + dao giữ lại
  3. `daonhat_1x2` → `khoicatrap_2x1` ⇒ `latcatrap_1x1` x2 + dao (hết lượt)
  4. `rotomsong_1x1` → `noinuocsoi_2x2` ⇒ `tomluoc_1x1` x2
  5. `latcangu_1x1` → `namcom_1x1` ⇒ `nigiricangu_1x1`
  6. `latcahoi_1x1` → `namcom_1x1` ⇒ `nigiricahoi_1x1`
  7. `latcatrap_1x1` → `namcom_1x1` ⇒ `nigiricatrap_1x1`
  8. `tomluoc_1x1` → `namcom_1x1` ⇒ `nigiritom_1x1`
- **Lời giải (12 lần ghép, 22 bước):** xem `Tools/solutions/sol_185.txt`
  → 8 nigiri (Grid_1) + `diawasabi_1x1`, `diagunghong_1x1` (Grid_2) — 10/10 ô (khít)

## L186 · sushi-f — "Chirashi Bowl" (Sushi)
- _Level 84, level mới 2026-12-18, cuối Chương 14_
- **Bảng:** 12 ô — Grid_1 3x3 (tô chirashi); Grid_2 1x3 (món phụ), chung một khay sơn mài đỏ
- **Khay 7x6:** `togomlon_3x3`, `thungcomnong_2x2`, `daobep_1x2` (dùng 2 lần), `khoicangu_2x1`, `cuontrung_2x1`, `chaigiam_1x1`, `diacahoithai_1x1`, `batdualeolat_1x1`, `latiato_1x1`, `hoptrungca_1x1`, `goimiso_1x1`, `batnuocdung_1x1`, `goitraxanh_1x1`, `channuocnong_1x1`, `diagungwasabi_1x1`  → tổng 31 ô
- **Công thức (12/12 dùng được, 12 lần ghép):**
  1. `chaigiam_1x1` → `thungcomnong_2x2` ⇒ `thungcomgiam_2x2`
  2. `daobep_1x2` → `khoicangu_2x1` ⇒ `canguthai_1x1` + dao giữ lại
  3. `daobep_1x2` → `cuontrung_2x1` ⇒ `trungcuonthai_1x1` + dao (hết lượt)
  4. `thungcomgiam_2x2` → `togomlon_3x3` ⇒ `tocom_3x3`
  5. `canguthai_1x1` → `tocom_3x3` ⇒ `tocomcangu_3x3`
  6. `diacahoithai_1x1` → `tocomcangu_3x3` ⇒ `tocomcahoi_3x3`
  7. `trungcuonthai_1x1` → `tocomcahoi_3x3` ⇒ `tocomtrung_3x3`
  8. `batdualeolat_1x1` → `tocomtrung_3x3` ⇒ `tocomdualeo_3x3`
  9. `latiato_1x1` → `tocomdualeo_3x3` ⇒ `tocomtiato_3x3`
  10. `hoptrungca_1x1` → `tocomtiato_3x3` ⇒ `tochirashi_3x3`
  11. `goimiso_1x1` → `batnuocdung_1x1` ⇒ `batsupmiso_1x1`
  12. `goitraxanh_1x1` → `channuocnong_1x1` ⇒ `chentraxanh_1x1`
- **Lời giải (12 lần ghép, 16 bước):** xem `Tools/solutions/sol_186.txt`
  → `tochirashi_3x3` (Grid_1) + `batsupmiso_1x1`, `chentraxanh_1x1`, `diagungwasabi_1x1` (Grid_2) — 12/12 ô (khít)

## L187 · garden-e — "Herb Planter" (Garden)
- _Level 89, level mới 2026-12-18 (bồn rau thơm trên bậu cửa sổ)_
- **Bảng:** 8 ô — Grid_1 4x2 (bồn gỗ dài trên bậu cửa)
- **Khay 6x4:** `baodat_1x2` (dùng 3 lần), `chaudaitrong_2x1` ×3, `banggotron_2x1`, `binhtuoi_1x1` (dùng 3 lần), `hathungque_1x1`, `hatbacha_1x1`, `hathuongthao_1x1`, `cosonve_1x1`  → tổng 15 ô
- **Công thức (8/8 dùng được, 10 lần ghép):**
  1. `baodat_1x2` → `chaudaitrong_2x1` ⇒ `chaudaidat_2x1` + bao giữ lại (×3, lần 3 hết lượt)
  2. `hathungque_1x1` → `chaudaidat_2x1` ⇒ `chaugieohungque_2x1`
  3. `hatbacha_1x1` → `chaudaidat_2x1` ⇒ `chaugieobacha_2x1`
  4. `hathuongthao_1x1` → `chaudaidat_2x1` ⇒ `chaugieohuongthao_2x1`
  5. `binhtuoi_1x1` → `chaugieohungque_2x1` ⇒ `chaumamhungque_2x1` + bình giữ lại
  6. `binhtuoi_1x1` → `chaugieobacha_2x1` ⇒ `chaumambacha_2x1` + bình giữ lại
  7. `binhtuoi_1x1` → `chaugieohuongthao_2x1` ⇒ `chaumamhuongthao_2x1` + bình (hết lượt)
  8. `cosonve_1x1` → `banggotron_2x1` ⇒ `bangvela_2x1`
- **Lời giải (10 lần ghép, 14 bước):** xem `Tools/solutions/sol_187.txt`
  → 3 chậu mầm (húng quế, bạc hà, hương thảo) + bảng vẽ lá — 8/8 ô (khít)

## L188 · garden-f — "Greenhouse Shelf" (Garden)
- _Level 90, level mới 2026-12-18, cuối Chương 15 (đèn trồng cây khoá, cành tỉa bỏ rác)_
- **Bảng:** 18 ô — Grid_1 3x2 (tầng trên); Grid_2 4x3 (tầng dưới), kệ gỗ nhà kính
- **Khay 7x6:** `dentrongcay_2x2` (khoá, dùng 2 lần), `buihongram_2x2`, `giotraubaram_2x2`, `chaulondat_1x2` ×2, `gianleo_1x2` ×2, `khaycaycon_2x1`, `chauluoiho_1x2`, `keocattia_1x1` (dùng 2 lần), `caynoncachua_1x1`, `caynondualeo_1x1`, `caynonot_1x1`, `chaunho_1x1`, `phanbonvien_1x1`, `chauviolet_1x1`, `chaucomeo_1x1`, `binhphunsuong_1x1`
- **Công thức (10/10 dùng được, 10 lần ghép + 2 lần bỏ rác):**
  1. `caynoncachua_1x1` → `chaulondat_1x2` ⇒ `chaucachuanon_1x2`
  2. `caynondualeo_1x1` → `chaulondat_1x2` ⇒ `chaudualeonon_1x2`
  3. `chaucachuanon_1x2` → `dentrongcay_2x2` ⇒ `caycachuaum_2x3` + đèn giữ lại
  4. `chaudualeonon_1x2` → `dentrongcay_2x2` ⇒ `caydualeoum_2x3` + đèn (hết lượt)
  5. `gianleo_1x2` → `caycachuaum_2x3` ⇒ `cachuagian_1x3`
  6. `gianleo_1x2` → `caydualeoum_2x3` ⇒ `dualeogian_1x3`
  7. `keocattia_1x1` → `buihongram_2x2` ⇒ `hongtiagon_1x2` + kéo giữ lại + `canhtia_1x1` (rác)
  8. `keocattia_1x1` → `giotraubaram_2x2` ⇒ `traubagon_2x1` + kéo (hết lượt) + `canhtia_1x1` (rác)
  9. `caynonot_1x1` → `chaunho_1x1` ⇒ `chauotnon_1x1`
  10. `phanbonvien_1x1` → `chauotnon_1x1` ⇒ `chauotraqua_1x1`
- **Lời giải (10 lần ghép, 2 rác, 22 bước):** xem `Tools/solutions/sol_188.txt`
  → cà chua giàn, dưa leo giàn (1x3), hồng tỉa, trầu bà gọn, chậu ớt, khay cây con, lưỡi hổ, violet, cỏ mèo, bình phun sương — 18/18 ô (khít)

## L162 · picnic-a — "Picnic Basket" (Picnic)
- **Bảng:** 15 ô — Grid_1 5x3
- **Khay 6x4:** `diatraicay_2x2`[4], `binhnuocrong_1x2`[2], `banhbun_2x1`[2], `diaxucxich_2x1`[2], `hopsuachua_1x1`[1], `banhsandwich_2x1`[2], `latchanh_1x1`[1], `batdautay_1x1`[1], `khoaitaychien_1x1`[1], `hopsotcachua_1x1`[1], `hopbanhquy_1x1`[1], `quatao_1x1`[1]  → tổng 19 ô
- **Công thức (3):**
  1. `diaxucxich_2x1` → `banhbun_2x1` ⇒ `hotdog_2x1`
  2. `latchanh_1x1` → `binhnuocrong_1x2` ⇒ `binhnuocchanh_1x2`
  3. `batdautay_1x1` → `hopsuachua_1x1` ⇒ `suachuadautay_1x1`
- **Lời giải (3 lần ghép, 12 bước):** xem `Tools/solutions/sol_162.txt`

## L163 · picnic-b — "Lunch Break" (Picnic)
- **Bảng:** 18 ô — Grid_1 3x3, Grid_2 3x3
- **Khay 6x5:** `osandwich_3x2`[6], `hopsalad_2x2`[4], `daongan_1x2`[2], `chainuocchanh_1x2`[2], `tuikhoaitay_1x2`[2], `chuoi_2x1`[2], `laxalach_1x1`[1], `latthitnguoi_1x1`[1], `hopnuocep_1x1`[1], `onghut_1x1`[1], `banhcupcake_1x1`[1], `trungluoc_1x1`[1], `khangiay_1x1`[1]  → tổng 25 ô
- **Công thức (6):**
  1. `daongan_1x2` → `osandwich_3x2` ⇒ `hailatsandwich_2x2`
  2. `laxalach_1x1` → `hailatsandwich_2x2` ⇒ `sandwichxalach_2x2`
  3. `latthitnguoi_1x1` → `sandwichxalach_2x2` ⇒ `sandwich_2x2`
  4. `latthitnguoi_1x1` → `hailatsandwich_2x2` ⇒ `sandwichthitnguoi_2x2`
  5. `laxalach_1x1` → `sandwichthitnguoi_2x2` ⇒ `sandwich_2x2`
  6. `onghut_1x1` → `hopnuocep_1x1` ⇒ `hopnuocepcoong_1x1`
- **Lời giải (4 lần ghép, 13 bước):** xem `Tools/solutions/sol_163.txt`

## L164 · picnic-c — "Chill Cooler" (Picnic)
- **Bảng:** 20 ô — Grid_1 5x4
- **Khay 6x5:** `hopxoaiberrydau_2x2`[4], `binhtradao_1x2`[2], `sotmayonnaise_1x2`[2], `chaisoda_1x2`[2], `chainuocsuoi_1x2`[2], `banhmixalachcachua_3x1`[3], `diajambon_2x1`[2], `diakiwicat_1x1`[1], `miengduahau_2x1`[2], `xientraicay_2x1`[2], `khayda_1x1`[1], `kemque_1x1`[1], `lonnuocngot_1x1`[1], `hopsuachuauong_1x1`[1]  → tổng 26 ô
- **Công thức (6):**
  1. `diakiwicat_1x1` → `hopxoaiberrydau_2x2` ⇒ `hopxoaiberrydaukiwi_2x2`
  2. `sotmayonnaise_1x2` → `banhmixalachcachua_3x1` ⇒ `banhmiruoisot_3x1`
  3. `diajambon_2x1` → `banhmixalachcachua_3x1` ⇒ `banhminhandaydu_3x1`
  4. `sotmayonnaise_1x2` → `banhminhandaydu_3x1` ⇒ `banhmikep_3x1`
  5. `diajambon_2x1` → `banhmiruoisot_3x1` ⇒ `banhmikep_3x1`
  6. `khayda_1x1` → `binhtradao_1x2` ⇒ `binhtradaoda_1x2`
- **Lời giải (4 lần ghép, 14 bước):** xem `Tools/solutions/sol_164.txt`

## L165 · picnic-d — "Sunset Treats" (Picnic)
- **Bảng:** 20 ô — Grid_1 5x4
- **Khay 6x6:** `lonuongvuong02_3x3`[9] (KHÓA), `banhbonglan_2x2`[4], `tuibatkem_1x2`[2], `canbot_2x1`[2], `cucbotmi_1x1`[1], `banhngotdanmach_2x2`[4], `daocatbot_2x1`[2], `nhieubanhmacaron_1x2`[2], `khaygiaytrong_1x2`[2], `amtra_1x2`[2], `tuitraloc_1x1`[1], `hopdautay_2x1`[2], `banhtart_1x1`[1], `hopmatong_1x1`[1]  → tổng 35 ô
- **Công thức (6):**
  1. `canbot_2x1` → `cucbotmi_1x1` ⇒ `botmicandet_2x2`
  2. `daocatbot_2x1` → `botmicandet_2x2` ⇒ `haibotbanhsungbo_2x1`
  3. `haibotbanhsungbo_2x1` → `lonuongvuong02_3x3` ⇒ `banhsungbo_2x1` + `banhsungbo_2x1`
  4. `nhieubanhmacaron_1x2` → `khaygiaytrong_1x2` ⇒ `khaybanhmacaron_1x2`
  5. `tuitraloc_1x1` → `amtra_1x2` ⇒ `amtrapha_1x2`
  6. `tuibatkem_1x2` → `banhbonglan_2x2` ⇒ `banhkemtrangtri_2x2`
- **Lời giải (6 lần ghép, 15 bước):** xem `Tools/solutions/sol_165.txt`

## stage_scenes_remote_scenes_assets__project_stagescenes_ab-newlevel_stage_ab-newlevel-bm.unity.bundle — "" ((ngoài lineup))
- **Bảng:** 9 ô — Grid_1 3x3
- **Khay 6x7:** `tobotmi_2x2`[4], `batnuocmen_1x1`[1], `chaidauoliunho_1x2`[2], `batmuoi01_1x1`[1], `caylanbot_3x1`[3], `khaykimloaisotcachua_1x2`[2], `khaydungphomaibaosoi_1x2`[2], `batxucxichcat_1x1`[1], `batlathomkho_1x1`[1], `lonuonggachkieuy_3x3`[9], `daocatpizza_2x1`[2]  → tổng 28 ô
- **Công thức (21/21 dùng được):**
  1. `batnuocmen_1x1`[1] → `tobotmi_2x2`[4] ⇒ `tobotmen_2x2`[4]
  2. `batmuoi01_1x1`[1] → `tobotmi_2x2`[4] ⇒ `tobotmuoi_2x2`[4]
  3. `chaidauoliunho_1x2`[2] → `tobotmi_2x2`[4] ⇒ `tobotdauoliu_2x2`[4]
  4. `batmuoi01_1x1`[1] → `tobotmen_2x2`[4] ⇒ `tobotmenmuoi_2x2`[4]
  5. `batnuocmen_1x1`[1] → `tobotmuoi_2x2`[4] ⇒ `tobotmenmuoi_2x2`[4]
  6. `chaidauoliunho_1x2`[2] → `tobotmen_2x2`[4] ⇒ `tobotmenoliu_2x2`[4]
  7. `batnuocmen_1x1`[1] → `tobotdauoliu_2x2`[4] ⇒ `tobotmenoliu_2x2`[4]
  8. `chaidauoliunho_1x2`[2] → `tobotmuoi_2x2`[4] ⇒ `tobotmuoioliu_2x2`[4]
  9. `batmuoi01_1x1`[1] → `tobotdauoliu_2x2`[4] ⇒ `tobotmuoioliu_2x2`[4]
  10. `chaidauoliunho_1x2`[2] → `tobotmenmuoi_2x2`[4] ⇒ `cucbotpizza_2x2`[4]
  11. `batmuoi01_1x1`[1] → `tobotmenoliu_2x2`[4] ⇒ `cucbotpizza_2x2`[4]
  12. `batnuocmen_1x1`[1] → `tobotmuoioliu_2x2`[4] ⇒ `cucbotpizza_2x2`[4]
  13. `caylanbot_3x1`[3] → `cucbotpizza_2x2`[4] ⇒ `debanhpizza_3x3`[9]
  14. `khaykimloaisotcachua_1x2`[2] → `debanhpizza_3x3`[9] ⇒ `pizzasotcachua_3x3`[9]
  15. `khaydungphomaibaosoi_1x2`[2] → `pizzasotcachua_3x3`[9] ⇒ `pizzasotcachuaphomai_3x3`[9]
  16. `batxucxichcat_1x1`[1] → `pizzasotcachua_3x3`[9] ⇒ `pizzasotcachuaxucxich_3x3`[9]
  17. `batxucxichcat_1x1`[1] → `pizzasotcachuaphomai_3x3`[9] ⇒ `pizzasotcachuaxucxichphomai_3x3`[9]
  18. `khaydungphomaibaosoi_1x2`[2] → `pizzasotcachuaxucxich_3x3`[9] ⇒ `pizzasotcachuaxucxichphomai_3x3`[9]
  19. `batlathomkho_1x1`[1] → `pizzasotcachuaxucxichphomai_3x3`[9] ⇒ `banhpizzachuanuong_3x3`[9]
  20. `banhpizzachuanuong_3x3`[9] → `lonuonggachkieuy_3x3`[9] ⇒ `banhpizzanuong_3x3`[9]
  21. `daocatpizza_2x1`[2] → `banhpizzanuong_3x3`[9] ⇒ `banhpizzacat_3x3`[9]
- **Lời giải (10 lần ghép, 88 trạng thái khả dĩ):**
  1. #1: kéo `batnuocmen_1x1` lên `tobotmi_2x2`
  2. #4: kéo `batmuoi01_1x1` lên `tobotmen_2x2`
  3. #10: kéo `chaidauoliunho_1x2` lên `tobotmenmuoi_2x2`
  4. #13: kéo `caylanbot_3x1` lên `cucbotpizza_2x2`
  5. #14: kéo `khaykimloaisotcachua_1x2` lên `debanhpizza_3x3`
  6. #15: kéo `khaydungphomaibaosoi_1x2` lên `pizzasotcachua_3x3`
  7. #17: kéo `batxucxichcat_1x1` lên `pizzasotcachuaphomai_3x3`
  8. #19: kéo `batlathomkho_1x1` lên `pizzasotcachuaxucxichphomai_3x3`
  9. #20: kéo `banhpizzachuanuong_3x3` lên `lonuonggachkieuy_3x3`
  10. #21: kéo `daocatpizza_2x1` lên `banhpizzanuong_3x3`
  → còn 1 món lên bảng: `banhpizzacat_3x3`[9] — 9/9 ô (khít)

## L166 · travel-a — "Makeup Box" (Travel)
- **Bảng:** 21 ô — Grid_1 5x3; Grid_2 1x2; Grid_4 1x2; Grid_5 1x2
- **Khay 6x4:** `luoc_1x2`[2], `binhxitkhoang_1x2`[2], `binhxitkhumui_1x2`[2], `chainuochoa_1x2`[2], `tuypkemnen_1x2`[2], `tuypkemtrangda_1x2`[2], `hopphanmo_1x2`[2], `bongdanhphan_1x1`[1], `bangphannhieumaudong_2x3`[6]  → tổng 21 ô
- **Công thức (1/1 dùng được):**
  1. `bongdanhphan_1x1`[1] → `hopphanmo_1x2`[2] ⇒ `hopphandong_1x1`[1]
- **Lời giải (0 lần ghép, 2 trạng thái khả dĩ):**
  → còn 9 món lên bảng: `bangphannhieumaudong_2x3`[6], `binhxitkhoang_1x2`[2], `binhxitkhumui_1x2`[2], `bongdanhphan_1x1`[1], `chainuochoa_1x2`[2], `hopphanmo_1x2`[2], `luoc_1x2`[2], `tuypkemnen_1x2`[2], `tuypkemtrangda_1x2`[2] — 21/21 ô (khít)

## L167 · travel-b — "Duck Suitcase" (Travel)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x4:** `tainghechuptai_2x2`[4], `hopdungtainghenapkinhmo_2x2`[4], `kinhram_2x1`[2], `hopdungkinhmo_2x1`[2], `gimbal_1x2`[2], `vidamo_2x1`[2], `nhieutienle_2x1`[2], `mayanhchupngay_1x1`[1], `cucsacmagsafe_1x1`[1], `chonggiaytohochieu_1x1`[1]  → tổng 21 ô
- **Công thức (3/3 dùng được):**
  1. `kinhram_2x1`[2] → `hopdungkinhmo_2x1`[2] ⇒ `hopdungkinh_2x1`[2]
  2. `nhieutienle_2x1`[2] → `vidamo_2x1`[2] ⇒ `vida_1x1`[1]
  3. `tainghechuptai_2x2`[4] → `hopdungtainghenapkinhmo_2x2`[4] ⇒ `hopdungtainghenapkinh_2x2`[4]
- **Lời giải (2 lần ghép, 8 trạng thái khả dĩ):**
  1. #1: kéo `kinhram_2x1` lên `hopdungkinhmo_2x1`
  2. #2: kéo `nhieutienle_2x1` lên `vidamo_2x1`
  → còn 8 món lên bảng: `chonggiaytohochieu_1x1`[1], `cucsacmagsafe_1x1`[1], `gimbal_1x2`[2], `hopdungkinh_2x1`[2], `hopdungtainghenapkinhmo_2x2`[4], `mayanhchupngay_1x1`[1], `tainghechuptai_2x2`[4], `vida_1x1`[1] — 16/16 ô (khít)

## L168 · suitcase-e — "Beach Day" (Suitcase)
- **Bảng:** 16 ô — Grid_1 4x4
- **Khay 6x4:** `khantamgap_2x2`[4], `tuiluoimo_2x2`[4], `muorom_2x2`[4], `deplaotrai_1x2`[2], `deplaophai_1x2`[2], `tuypkemchongnangkhongnap_1x2`[2], `binhnuoc_1x2`[2], `dotam_2x1`[2], `napkemchongnang_1x1`[1]  → tổng 23 ô
- **Công thức (4/4 dùng được, đều bắt buộc):**
  1. `dotam_2x1`[2] → `khantamgap_2x2`[4] ⇒ `chongdobien_2x2`[4]
  2. `deplaotrai_1x2`[2] ⇄ `deplaophai_1x2`[2] ⇒ `doideplao_1x2`[2] (2 chiều)
  3. `doideplao_1x2`[2] → `tuiluoimo_2x2`[4] ⇒ `tuiluoidungdep_2x2`[4] (nối tiếp #2)
  4. `napkemchongnang_1x1`[1] → `tuypkemchongnangkhongnap_1x2`[2] ⇒ `tuypkemchongnang_1x2`[2]
- **Lời giải (4 lần ghép):** #2, #3, #1, #4 (xem `Tools/solutions/sol_168.txt`)
  → còn 5 món lên bảng: `chongdobien_2x2`[4], `tuiluoidungdep_2x2`[4], `muorom_2x2`[4], `tuypkemchongnang_1x2`[2], `binhnuoc_1x2`[2] — 16/16 ô (khít)

## L169 · suitcase-f — "Winter Trip" (Suitcase)
- **Bảng:** 20 ô — Grid_1 3x4; Grid_2 2x4
- **Khay 6x5:** `khanchoangcuon_2x2`[4], `aophao_2x2`[4], `doibot_2x2`[4], `mulen_2x1`[2], `aolengap_2x1`[2], `kinhtruottuyet_2x1`[2], `hopkinhtruottuyetmo_2x1`[2], `binhgiunhietmo_1x2`[2], `sotaydulich_1x2`[2], `gangtaytrai_1x1`[1], `gangtayphai_1x1`[1], `goitra_1x1`[1], `mayanhchupngay_1x1`[1], `hopkeo_1x1`[1]  → tổng 29 ô
- **Công thức (6/6 dùng được, đều bắt buộc):**
  1. `gangtaytrai_1x1`[1] ⇄ `gangtayphai_1x1`[1] ⇒ `doigangtay_1x1`[1] (2 chiều)
  2. `doigangtay_1x1`[1] → `mulen_2x1`[2] ⇒ `mulenkemgang_2x1`[2] (nối tiếp #1)
  3. `mulenkemgang_2x1`[2] → `khanchoangcuon_2x2`[4] ⇒ `bodolen_2x2`[4] (nối tiếp #2)
  4. `aolengap_2x1`[2] → `aophao_2x2`[4] ⇒ `chongaoam_2x2`[4]
  5. `kinhtruottuyet_2x1`[2] → `hopkinhtruottuyetmo_2x1`[2] ⇒ `hopkinhtruottuyet_2x1`[2]
  6. `goitra_1x1`[1] → `binhgiunhietmo_1x2`[2] ⇒ `binhtra_1x2`[2]
- **Lời giải (6 lần ghép):** xem `Tools/solutions/sol_169.txt`
  → còn 8 món lên bảng: `bodolen_2x2`[4], `chongaoam_2x2`[4], `doibot_2x2`[4], `hopkinhtruottuyet_2x1`[2], `binhtra_1x2`[2], `sotaydulich_1x2`[2], `mayanhchupngay_1x1`[1], `hopkeo_1x1`[1] — 20/20 ô (khít)

## L170 · sweetgifts-e — "Sweet Valentine" (Sweet Gifts)
- **Bảng:** 18 ô — Grid_1 5x5 hình trái tim (inactive: 2,4; 0,1; 4,1; 0,0; 1,0; 3,0; 4,0)
- **Khay 6x4:** `khaysocolathieu_2x2`[4], `viensocola_1x1`[1], `nenthomchuathap_1x2`[2], `hopdiem_1x1`[1], `phongbithu_2x1`[2], `condausap_1x1`[1], `bohoahong_2x2`[4], `banhmacaron_2x1`[2], `thanhsocola_2x1`[2], `keongoisao_1x1`[1], `nuhoahong_1x1`[1]  → tổng 21 ô
- **Công thức (3/3 dùng được, đều bắt buộc):**
  1. `viensocola_1x1`[1] → `khaysocolathieu_2x2`[4] ⇒ `hopsocola_2x2`[4]
  2. `hopdiem_1x1`[1] → `nenthomchuathap_1x2`[2] ⇒ `nenthomdathap_1x2`[2]
  3. `condausap_1x1`[1] → `phongbithu_2x1`[2] ⇒ `phongbidaniem_2x1`[2]
- **Lời giải (3 lần ghép):** xem `Tools/solutions/sol_170.txt`
  → còn 8 món lên bảng: `hopsocola_2x2`[4], `bohoahong_2x2`[4], `nenthomdathap_1x2`[2], `phongbidaniem_2x1`[2], `banhmacaron_2x1`[2], `thanhsocola_2x1`[2], `keongoisao_1x1`[1], `nuhoahong_1x1`[1] — 18/18 ô (khít)

## L171 · sweetgifts-f — "Christmas Morning" (Sweet Gifts)
- **Bảng:** 24 ô — Grid_1 6x4
- **Khay 6x5:** `caythongnho_2x3`[6], `cuondenled_1x1`[1], `ngoisaodinh_1x1`[1], `tatnoel_2x2`[4], `keogay_1x2`[2], `vongnguyetque_2x2`[4], `chuongvang_1x1`[1], `coccacao_1x2`[2], `keodeo_1x1`[1], `munoel_2x2`[4], `daykimtuyen_2x1`[2], `quathong_1x1`[1], `quachau_1x1`[1]  → tổng 30 ô
- **Công thức (5/5 dùng được, đều bắt buộc):**
  1. `cuondenled_1x1`[1] → `caythongnho_2x3`[6] ⇒ `caythongcoden_2x3`[6]
  2. `ngoisaodinh_1x1`[1] → `caythongcoden_2x3`[6] ⇒ `caythonghoanchinh_2x3`[6] (nối tiếp #1)
  - Thứ tự ngược cho cùng kết quả: `ngoisaodinh_1x1`[1] → `caythongnho_2x3`[6] ⇒ `caythongcosao_2x3`[6], rồi `cuondenled_1x1`[1] → `caythongcosao_2x3`[6] ⇒ `caythonghoanchinh_2x3`[6] (lời giải: `Tools/solutions/sol_171b.txt`)
  3. `keogay_1x2`[2] → `tatnoel_2x2`[4] ⇒ `tatnoelcokeo_2x2`[4]
  4. `chuongvang_1x1`[1] → `vongnguyetque_2x2`[4] ⇒ `vongnguyetquecochuong_2x2`[4]
  5. `keodeo_1x1`[1] → `coccacao_1x2`[2] ⇒ `coccacaokeodeo_1x2`[2]
- **Lời giải (5 lần ghép):** xem `Tools/solutions/sol_171.txt`
  → còn 8 món lên bảng: `caythonghoanchinh_2x3`[6], `tatnoelcokeo_2x2`[4], `vongnguyetquecochuong_2x2`[4], `munoel_2x2`[4], `coccacaokeodeo_1x2`[2], `daykimtuyen_2x1`[2], `quathong_1x1`[1], `quachau_1x1`[1] — 24/24 ô (khít)

## L172 · picnic-i — "Picnic Tray" (Picnic)
- **Bảng:** 21 ô — Grid_1 6x4 (inactive: 4,3; 5,3; 5,2)
- **Khay 6x5:** `banhwaffle_2x2`[4], `banhpie_2x2`[4], `binhnuoccam_1x2`[2] (dùng 2 lần), `binhgiunhiet_1x2`[2], `diabanhquygion_2x1`[2], `chumnho_2x1`[2], `cuondaonia_1x2`[2], `coctrong_1x1`[1], `coctrong_1x1`[1], `latphomai_1x1`[1], `lomutvietquat_1x1`[1], `hopkemtuoi_1x1`[1], `quaanhdao_1x1`[1], `banhpretzel_1x1`[1], `quale_1x1`[1], `quacam_1x1`[1]  → tổng 27 ô
- **Công thức (5):**
  1. `binhnuoccam_1x2` → `coctrong_1x1` ⇒ `cocnuoccam_1x1` + `binhnuoccam_1x2`
  2. `latphomai_1x1` → `diabanhquygion_2x1` ⇒ `banhquyphomai_2x1`
  3. `lomutvietquat_1x1` → `banhwaffle_2x2` ⇒ `banhwafflemut_2x2`
  4. `hopkemtuoi_1x1` → `banhpie_2x2` ⇒ `banhpiekem_2x2`
  5. `quaanhdao_1x1` → `banhpiekem_2x2` ⇒ `banhpieanhdao_2x2`
- **Lời giải (6 lần ghép, 17 bước):** xem `Tools/solutions/sol_172.txt`

## L173 · picnic-j — "Hiking Backpack" (Picnic)
- **Bảng:** 26 ô — Grid_1 4x4, Grid_2 3x2 tag lanh, Grid_3 1x4
- **Khay 6x6:** `hopcomnam_2x2`[4], `totsalad_2x2`[4], `tuikeodeo_2x2`[4], `cuongiaybac_1x2`[2] (dùng 3 lần), `quexien_1x2`[2], `binhlacsua_1x2`[2], `binhnuocthethao_1x2`[2], `ongnhom_1x2`[2], `quaxoai_1x1`[1], `viensui_1x1`[1], `banhburrito_2x1`[2], `banhmibotoi_2x1`[2], `thanhnangluong_2x1`[2], `khoailang_1x1`[1], `quabo_1x1`[1], `laronbien_1x1`[1], `lohatme_1x1`[1], `chaisottron_1x1`[1]  → tổng 35 ô
- **Công thức (9):**
  1. `laronbien_1x1` → `hopcomnam_2x2` ⇒ `hopcomnamrongbien_2x2`
  2. `lohatme_1x1` → `hopcomnamrongbien_2x2` ⇒ `hopcomnamhoanchinh_2x2`
  - Thứ tự ngược cho cùng kết quả: `lohatme_1x1` → `hopcomnam_2x2` ⇒ `hopcomnamhatme_2x2`, rồi `laronbien_1x1` → `hopcomnamhatme_2x2` ⇒ `hopcomnamhoanchinh_2x2` (lời giải: `Tools/solutions/sol_173b.txt`)
  3. `cuongiaybac_1x2` → `banhburrito_2x1` ⇒ `burritogoi_2x1` + `cuongiaybac_1x2`
  4. `cuongiaybac_1x2` → `banhmibotoi_2x1` ⇒ `banhmibotoigoi_2x1` + `cuongiaybac_1x2`
  5. `cuongiaybac_1x2` → `khoailang_1x1` ⇒ `khoailanggoi_1x1` + `cuongiaybac_1x2`
  6. `quexien_1x2` → `tuikeodeo_2x2` ⇒ `xienkeodeo_1x2` + `xienkeodeo_1x2`
  7. `chaisottron_1x1` → `totsalad_2x2` ⇒ `totsaladtron_2x2`
  8. `quaxoai_1x1` → `binhlacsua_1x2` ⇒ `binhsinhtoxoai_1x2`
  9. `viensui_1x1` → `binhnuocthethao_1x2` ⇒ `binhnuocsui_1x2`
- **Lời giải (9 lần ghép, 21 bước):** xem `Tools/solutions/sol_173.txt`
