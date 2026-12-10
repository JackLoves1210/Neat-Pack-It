# Kiểm tra merge_book bằng hình học (bot Sim)

Sinh bởi `dotnet run --project Sim -- --book`. merge_book tính lời giải theo TỔNG Ô; ở đây xếp thật từng món WxH (không xoay) lên từng lưới.

| Kết quả | Số level | Ý nghĩa |
|---|---|---|
| OK | 95 | Trạng thái cuối của merge_book xếp được. |
| OK* | 15 | Xếp được, nhưng nhờ giả định (hình món tự đoán / lưới khuyết ô coi như đủ / không mô phỏng "trả lại") — cần dữ liệu gốc để chắc. |
| KHAC | 10 | Trạng thái cuối của merge_book KHÔNG xếp được, nhưng có chuỗi ghép khác xếp được. |
| LOI | 0 | Không tìm được trạng thái nào xếp được — level hỏng theo dữ liệu merge_book. |
| CHUACHAC | 0 | Không xếp được nhưng dữ liệu thiếu (hình không chữ nhật / lưới khuyết ô / trả lại / hết giới hạn duyệt). |

## Các level cần xem

### L3 · suitcase-c — "Makeup Box" → **KHAC**

- Trạng thái cuối của merge_book (0 lần ghép, 21/21 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 5x3; Grid_2 1x2; Grid_4 1x2; Grid_5 1x2
- Món cuối: bangphannhieumaudong_2x3[6], binhxitkhoang_1x2[2], binhxitkhumui_1x2[2], bongdanhphan_1x1[1], chainuochoa_1x2[2], hopphanmo_1x2[2], luoc_1x2[2], tuypkemnen_1x2[2], tuypkemtrangda_1x2[2]
- Có lời giải khác (1 lần ghép): #1 bongdanhphan_1x1→hopphanmo_1x2
- Xếp: bangphannhieumaudong_2x3@Grid_1(0,0), tuypkemtrangda_1x2@Grid_1(2,1), tuypkemnen_1x2@Grid_1(3,1), luoc_1x2@Grid_1(4,1), hopphandong_1x1@Grid_1(2,0), chainuochoa_1x2@Grid_2(0,0), binhxitkhumui_1x2@Grid_4(0,0), binhxitkhoang_1x2@Grid_5(0,0)

### L8 · sweetgifts-b — "Bunny Surprise" → **KHAC**

- Trạng thái cuối của merge_book (1 lần ghép, 30/30 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 3x5; Grid_2 3x5
- Món cuối: aoquanbo01_2x2[4], banla01_2x2[4], hopdepdong01_2x2[4], nuochoaxitquancao01_1x2[2], tattphai_1x2[2], tattrai_1x2[2], thobong_2x3[6], vaybinhan01_2x3[6]
- Có lời giải khác (2 lần ghép): #4 banla01_2x2→vaybinhan01_2x3 → #3 naphopdep01_2x2→hopdepmo01_2x2
- Xếp: vayphanggap_2x2@Grid_1(0,3), tattrai_1x2@Grid_1(2,3), hopdepdong01_2x2@Grid_1(0,1), tattphai_1x2@Grid_1(2,1), aoquanbo01_2x2@Grid_2(0,3), nuochoaxitquancao01_1x2@Grid_2(2,3), thobong_2x3@Grid_2(0,0)

### L14 · sweetbox-b — "Chocolate Workshop" → **KHAC**

- Trạng thái cuối của merge_book (6 lần ghép, 12/12 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 4x1; Grid_2 4x1; Grid_3 4x1
- Món cuối: nhanhinhla_1x1[1], nhanhinhmeo_1x1[1], nhanhinhtaymeo_1x1[1], nhanhinhtraitim_1x1[1], tosocoladenchay_2x2[4], tosocolatrangchay_2x2[4]
- Có lời giải khác (10 lần ghép): #1 daobep_1x2→nhanbanhlon_2x2 → #6 tonhieuthanhsocoladen_2x2→noinuocsoi_2x2 → #2 khuonhinhmeo_1x1→nhanbanhcat_1x1 → #9 tosocolatrangchay_2x2→nhanhinhmeo_1x1 → #3 khuonhinhla_1x1→nhanbanhcat_1x1 → #4 khuonhinhtraitim_1x1→nhanbanhcat_1x1 → #5 khuonhinhtaymeo_1x1→nhanbanhcat_1x1 → #7 tosocoladenchay_2x2→nhanhinhla_1x1 → #14 tosocolatrangchay_2x2→nhanhinhtraitim_1x1 → #12 nhanhinhtaymeo_1x1→tosocoladenchay_2x2
- Xếp: viensocolatrangtraitimhanhnhan_1x1@Grid_1(0,0), viensocolatranghinhmeo_1x1@Grid_1(1,0), viensocoladentaymeo_1x1@Grid_1(2,0), viensocoladenhinhla_1x1@Grid_1(3,0)

### L79 · fastfood-c — "Classic Burger Set" → **KHAC**

- Trạng thái cuối của merge_book (7 lần ghép, 12/12 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 4x3
- Món cuối: burgerthitraucachua_2x2[4], latphomailon_2x2[4], phannapbanhnuong_2x2[4]
- Có lời giải khác (8 lần ghép): #3 phannapbanhburger_2x2→bepnuong_3x2 → #4 phandebanhburger_2x2→bepnuong_3x2 → #1 miengthivaitbo_2x2→mayxaythit_2x3 → #6 latxalachlon_2x2→phandebanhnuong_2x2 → #13 latcachualon_2x2→burgerrau_2x2 → #28 latphomailon_2x2→burgerraucachua_2x2 → #2 phanthitbobamsongburger_2x2→bepnuong_3x2 → #36 phanthitburgerchin_2x2→burgerraucachuaphomai_2x2
- Xếp: phannapbanhnuong_2x2@Grid_1(0,1), burgerdunhan_2x2@Grid_1(2,1)

### L85 · painting-a — "Art Picnic Set" → **KHAC**

- Trạng thái cuối của merge_book (3 lần ghép, 20/20 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 4x3; Grid_2 3x2; Grid_3 1x2
- Món cuối: butmuccaocap_1x2[2], cuonvaidungbutcuon_1x2[2], hopdungbangmau_2x2[4], hopdungbutcaocapmo_2x2[4], khaynhuaphamausach_2x1[2], sovemong_3x2[6]
- Có lời giải khác (2 lần ghép): #1 nhieubutlong_1x2→cuonvaidungbut_3x2 → #4 butmuccaocap_1x2→hopdungbutcaocapmo_2x2
- Xếp: hopdungbutcaocap_1x2@Grid_1(0,1), cuonvaidungbutcuon_1x2@Grid_1(1,1), hopdungbangmau_2x2@Grid_1(2,1), hopkhanlau_1x1@Grid_1(0,0), khaynhuaphamauban_2x1@Grid_1(1,0), sovemong_3x2@Grid_2(0,0), chainuocrua_1x2@Grid_3(0,0)

### L90 · desk-b — "Sweet Corner" → **KHAC**

- Trạng thái cuối của merge_book (2 lần ghép, 20/20 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 5x4
- Món cuối: balokhoa_4x3[12], chiakhoa_2x1[2], coccaphekemde_1x1[1], diabanhquy_2x1[2], donghodientu_2x1[2], lodungbuttrong_1x1[1]
- Có lời giải khác (4 lần ghép): #1 chiakhoa_2x1→balokhoa_4x3 → #3 binhcapheden_2x2→cocsukemde_1x1 → #4 goibanhquymo_2x2→diasu_2x1 → #2 nambutthuocke_1x2→lodungbuttrong_1x1
- Xếp: chongsach_2x2@Grid_1(0,2), lodungbut_1x1@Grid_1(2,3), donghodientu_2x1@Grid_1(3,3), coccaphekemde_1x1@Grid_1(2,2), diabanhquy_2x1@Grid_1(3,2), quyensonhap_1x2@Grid_1(0,0), hopbutvai_1x2@Grid_1(1,0), quyenvomo_3x2@Grid_1(2,0)

### L102 · gift-b — "Lavender Stationery Box" → **KHAC**

- Trạng thái cuối của merge_book (2 lần ghép, 25/25 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 3x5; Grid_2 2x5
- Món cuối: bangdeongu_2x1[2], binhgiunhiet_2x3[6], donghobaothuc_2x2[4], giayep_1x3[3], hoakho_1x3[3], hopdungdong01_3x2[6], lonennho01_1x1[1]
- Có lời giải khác (3 lần ghép): #1 cothomphong_1x2→hopdungmo01_3x2 → #3 naphopdungmo01_3x2→hopdungcothom02_3x2 → #2 hoakho_1x3→giayep_1x3
- Xếp: bangdeongu_2x1@Grid_1(0,4), hoaep_1x3@Grid_1(2,2), donghobaothuc_2x2@Grid_1(0,2), hopdungdong01_3x2@Grid_1(0,0), binhgiunhiet_2x3@Grid_2(0,2), lonennho01_1x1@Grid_2(0,1)

### L104 · gift-a — "Birthday Gift" → **KHAC**

- Trạng thái cuối của merge_book (0 lần ghép, 30/30 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 3x5; Grid_2 3x5
- Món cuối: casetainghemo_1x1[1], dedenngumattrang_2x2[4], dennguhinhmattrang_2x2[4], goibanhgau_2x2[4], mayanhvuonginstax_2x2[4], mockhoa_1x2[2], quatcamtay_1x2[2], tainghephai_1x1[1], tainghetrai_1x1[1], thanhkeodeodai_1x3[3], thubongtraitim_2x2[4]
- Có lời giải khác (1 lần ghép): #1 dennguhinhmattrang_2x2→dedenngumattrang_2x2
- Xếp: tainghetrai_1x1@Grid_1(0,4), tainghephai_1x1@Grid_1(1,4), casetainghemo_1x1@Grid_1(2,4), thubongtraitim_2x2@Grid_1(0,2), quatcamtay_1x2@Grid_1(2,2), mayanhvuonginstax_2x2@Grid_1(0,0), mockhoa_1x2@Grid_1(2,0), goibanhgau_2x2@Grid_2(0,3), thanhkeodeodai_1x3@Grid_2(2,2), denngu01_2x2@Grid_2(0,1)

### L108 · thefridge-d — "Kitchen Pantry" → **KHAC**

- Trạng thái cuối của merge_book (2 lần ghép, 25/25 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 5x2; Grid_2 5x1; Grid_3 5x1; Grid_4 5x1
- Món cuối: diaphomailon_3x1[3], hopbanhgato_2x2[4], hopdungcatomthit_3x2[6], hopdungmamxoi_2x1[2], hopdungvietquat_2x1[2], hopnhua01_2x1[2], hopnhua01_2x1[2], nhieudautay_2x1[2], nhieumiengkiwi_2x1[2]
- Có lời giải khác (3 lần ghép): #1 nhieudautay_2x1→hopnhua01_2x1 → #2 nhieumiengkiwi_2x1→hopnhua01_2x1 → #3 diabanhgato_2x2→hopbanhgatotrong_2x2
- Xếp: hopbanhgato_2x2@Grid_1(0,0), hopdungcatom_3x2@Grid_1(2,0), thitbohutchankhong_3x1@Grid_2(0,0), hopdungvietquat_2x1@Grid_2(3,0), diaphomailon_3x1@Grid_3(0,0), hopdungmamxoi_2x1@Grid_3(3,0), hopdungkiwi_2x1@Grid_4(0,0), hopdungdautay_2x1@Grid_4(2,0)

### L112 · asiahotpot-d — "Hotpot Family" → **KHAC**

- Trạng thái cuối của merge_book (1 lần ghép, 24/24 ô (khít)) KHÔNG xếp được lên bảng.
- Bảng: Grid_1 6x4
- Món cuối: daocanngan_1x2[2], dauphunonnguyen_2x1[2], diacabasathailat_2x2[4], dianamhuong_2x1[2], diarausong_2x1[2], diasodiepnguyenvo_1x2[2], diathitlonbachi_2x2[4], diatomsong_1x2[2], goithalau_2x2[4]
- Có lời giải khác (0 lần ghép): không ghép
- Xếp: cabasanguyencon_3x1@Grid_1(0,3), diatomsong_1x2@Grid_1(3,2), diasodiepnguyenvo_1x2@Grid_1(4,2), daocanngan_1x2@Grid_1(5,2), diarausong_2x1@Grid_1(0,2), dianamhuong_2x1@Grid_1(0,1), goithalau_2x2@Grid_1(2,0), diathitlonbachi_2x2@Grid_1(4,0), dauphunonnguyen_2x1@Grid_1(0,0)

### L18 · kitpack-b — "Beauty Essentials" → **OK***

- Xếp được nhờ giả định: món không chữ nhật chưa rõ hình: maysaytochinhchuL_2x2[3] (bot thử mọi hình liền khối vừa khung)
- Xếp: tongdocattockhongluoi_1x2@Grid_1(0,0), hopdunglouontoc_1x2@Grid_1(1,0), chaixittoc_1x2@Grid_1(2,0), cayluoclon_1x2@Grid_1(3,0), binhxitamtoc_1x2@Grid_2(0,0), naplogom_1x1@Grid_2(1,1), luoidaotongdo_1x1@Grid_2(2,1), maysaytochinhchuL_2x2@Grid_2(2,0)[hình (0, 0) (1, 0) (1, 1)], logomtocmo_1x1@Grid_2(1,0)

### L29 · cozycorners-a — "Around World" → **OK***

- Xếp được nhờ giả định: món không chữ nhật chưa rõ hình: huoucaocodochoi_2x2[3] (bot thử mọi hình liền khối vừa khung)
- Xếp: bangtrungbaybosuutapco2slottrong_2x2@Grid_1(0,0), snowglobe_1x1@Grid_2(0,1), huyhieuluuniem02_1x1@Grid_2(1,1), huyhieuluuniem01_1x1@Grid_2(2,1), canhcuacoixaygio_1x1@Grid_2(0,0), thuyenmohinh_2x1@Grid_2(1,0), hopgodungbutmausap_2x1@Grid_3(0,1), huoucaocodochoi_2x2@Grid_3(2,0)[hình (0, 0) (1, 0) (0, 1)], thancuacoixaygio_1x2@Grid_3(4,0), chaithuytinhrong_2x1@Grid_3(0,0)

### L30 · cozycorners-d — "Kitchen Cozy" → **OK***

- Xếp được nhờ giả định: món không chữ nhật chưa rõ hình: 1caithottreo_1x2[1] (bot thử mọi hình liền khối vừa khung)
- Xếp: 3caibatconchong_2x1@Grid_1(0,0), caicoctrangtri04_1x1@Grid_1(2,0), caicoctrangtri03_1x1@Grid_1(3,0), 2caibattochong_2x2@Grid_2(0,0), caicoctrangtri02_1x1@Grid_2(2,1), lothuytinhcodenvahoa_1x2@Grid_2(3,0), caicoctrangtri01_1x1@Grid_2(2,0), 1caithottreo_1x2@Grid_3(0,0)

### L35 · farmproduct-c — "Sweet Fruit Basket" → **OK***

- Xếp được nhờ giả định: món không chữ nhật chưa rõ hình: naichuoi01_2x2[3] (bot thử mọi hình liền khối vừa khung)
- Xếp: hopboccherry_2x1@Grid_1(0,3), noimutdautay_2x2@Grid_1(2,2), khaycam_2x2@Grid_1(0,1), naichuoi01_2x2@Grid_1(1,0)[hình (0, 0) (1, 0) (1, 1)], quadua_1x2@Grid_1(3,0), lothuytinhdannhan_1x1@Grid_1(0,0)

### L41 · roomcabinet-e — "Bathroom Shelves" → **OK***

- Xếp được nhờ giả định: lưới khuyết ô không rõ vị trí: Grid_1 5x2 (9 ô) (coi như đủ ô)
- Xếp: napchainuocruatay_1x2@Grid_1(0,0), hoptamnhakhoa_1x2@Grid_1(1,0), hopbongtaidong_1x2@Grid_1(2,0), cocdungbanchai_1x2@Grid_1(3,0), chairuatayday_1x2@Grid_1(4,0), chaidauxa_1x2@Grid_2(0,0), chaidaugoi_1x2@Grid_2(1,0), chongkhantam_2x2@Grid_2(2,0), cuongiay_1x1@Grid_2(4,1)

### L58 · workshopspace-b — "MeowCarpet" → **OK***

- Xếp được nhờ giả định: có "trả lại" (lineage) — bot không mô phỏng
- Xếp: tamthamhoanthien_4x4@Grid_1(0,0)

### L60 · workshopspace-d — "Ceramic Space" → **OK***

- Xếp được nhờ giả định: món không chữ nhật chưa rõ hình: binhnuocgom_2x2[1] (bot thử mọi hình liền khối vừa khung)
- Xếp: binhnuocgom_2x2@Grid_1(0,0)

### L62 · foodinthedish-f — "Dessert Box" → **OK***

- Xếp được nhờ giả định: lưới khuyết ô không rõ vị trí: Grid_1 2x5 (9 ô) (coi như đủ ô)
- Xếp: hopquagaubong_2x2@Grid_1(0,3), giaygoihoa_2x2@Grid_1(0,1), ruybang_1x1@Grid_1(0,0), nhieuquavietquat_1x1@Grid_1(1,0), banhsinhnhatcokemcoquadautay_3x3@Grid_2(0,2), bohoa_2x2@Grid_2(0,0), nencay_1x2@Grid_2(2,0), losaogap_1x2@Grid_3(0,3), nenthom_1x1@Grid_3(0,2), nenthom_1x1@Grid_3(0,1)

### L75 · westernfood-c — "Beef Wellington" → **OK***

- Xếp được nhờ giả định: món không chữ nhật chưa rõ hình: miengbowellingtonnuong_1x1[4] (bot thử mọi hình liền khối vừa khung)
- Xếp: daongan_1x2@Grid_1(0,2), daocatthitbo_1x2@Grid_1(1,2), lonuongvuong01_2x2@Grid_1(2,2), khaybowellington_2x2@Grid_1(0,0), diaphucvukemkhoainghienraucucat_2x2@Grid_1(2,0)

### L81 · breakfastfam-a — "Sweet Breakfast" → **OK***

- Xếp được nhờ giả định: có "trả lại" (lineage) — bot không mô phỏng
- Xếp: latbo_1x1@Grid_1(0,1), diabanhpancakehoaqua_2x2@Grid_1(1,0), chaimatong_1x1@Grid_1(0,0)

### L94 · garden-b — "Blooming Corner" → **OK***

- Xếp được nhờ giả định: món không chữ nhật chưa rõ hình: chauhoalonhinhchuLramrap_2x2[3], chauhoalonhinhchuL_2x2[3] (bot thử mọi hình liền khối vừa khung)
- Xếp: bangonhococonmeongu_2x2@Grid_1(0,2), ghegonho_1x1@Grid_1(2,3), ghegonho_1x1@Grid_1(3,3), binhtuoicay_1x1@Grid_1(4,3), chaucaycanhnhoheo_1x2@Grid_1(2,1), chauhoalonhinhchuLramrap_2x2@Grid_1(3,1)[hình (0, 0) (0, 1) (1, 1)], khaytradaydu_2x1@Grid_1(0,1), cayvonmeo_1x2@Grid_1(4,0), keotiacay_2x1@Grid_1(0,0), ghegodai_2x1@Grid_1(2,0)

### L99 · picnic-g — "Autumn Basket" → **OK***

- Xếp được nhờ giả định: món không chữ nhật chưa rõ hình: banhsungbohlonhinhchuL_2x2[3] (bot thử mọi hình liền khối vừa khung)
- Xếp: banhsungbohlonhinhchuL_2x2@Grid_1(0,2)[hình (0, 0) (1, 0) (0, 1)], lodungoliungam_1x1@Grid_1(1,3), cucphomaicamembert_1x1@Grid_1(2,3), obanhmikepcat_1x2@Grid_1(3,2), obanhmikepcat_1x2@Grid_1(2,1), tuibatsotvani_2x1@Grid_1(0,1), hopdebanhcupcakenuong_1x2@Grid_1(3,0), tuibatsotdautay_2x1@Grid_1(0,0)

### L100 · picnic-h — "Winter Treats" → **OK***

- Xếp được nhờ giả định: món không chữ nhật chưa rõ hình: binhmokalaphinhchuL_2x1[3] (bot thử mọi hình liền khối vừa khung)
- Xếp: binhmokalaphinhchuL_2x1@Grid_1(0,2)[hình (0, 0) (1, 0) (2, 0)], lothuytinhhatcaphe_1x2@Grid_1(3,1), hopbanhsukembomnhan_2x2@Grid_1(0,0), hopbanhchurrosracduongkemsotchocola_2x1@Grid_1(2,0)

### L110 · asiahotpot-b — "Twin Hotpot" → **OK***

- Xếp được nhờ giả định: lưới khuyết ô không rõ vị trí: Grid_1 6x4 (23 ô) (coi như đủ ô)
- Xếp: tuidauphunon_1x2@Grid_1(0,2), goicavien_1x2@Grid_1(1,2), daocanngan_1x2@Grid_1(2,2), diahacao_2x1@Grid_1(3,3), tuinamhuong_2x2@Grid_1(3,1), tangthitbolon_2x2@Grid_1(0,0)

### L113 · lunch-b — "Italian Spaghetti" → **OK***

- Xếp được nhờ giả định: có "trả lại" (lineage) — bot không mô phỏng
- Xếp: diamiysotcachua_2x2@Grid_1(0,0), batbongcaixanh_2x2@Grid_1(2,0), quatao_1x1@Grid_1(4,1), batphomaisatnho_1x1@Grid_1(4,0)

## Ghi chú dữ liệu (cả level OK)

- L18 kitpack-b: món không chữ nhật chưa rõ hình: maysaytochinhchuL_2x2[3] (bot thử mọi hình liền khối vừa khung)
- L29 cozycorners-a: món không chữ nhật chưa rõ hình: huoucaocodochoi_2x2[3] (bot thử mọi hình liền khối vừa khung)
- L30 cozycorners-d: món không chữ nhật chưa rõ hình: 1caithottreo_1x2[1] (bot thử mọi hình liền khối vừa khung)
- L35 farmproduct-c: món không chữ nhật chưa rõ hình: naichuoi01_2x2[3] (bot thử mọi hình liền khối vừa khung)
- L41 roomcabinet-e: lưới khuyết ô không rõ vị trí: Grid_1 5x2 (9 ô) (coi như đủ ô)
- L58 workshopspace-b: có "trả lại" (lineage) — bot không mô phỏng
- L60 workshopspace-d: món không chữ nhật chưa rõ hình: binhnuocgom_2x2[1] (bot thử mọi hình liền khối vừa khung)
- L62 foodinthedish-f: lưới khuyết ô không rõ vị trí: Grid_1 2x5 (9 ô) (coi như đủ ô)
- L75 westernfood-c: miengbowellingtonnuong_1x1: [4] lớn hơn 1x1; món không chữ nhật chưa rõ hình: miengbowellingtonnuong_1x1[4] (bot thử mọi hình liền khối vừa khung)
- L81 breakfastfam-a: có "trả lại" (lineage) — bot không mô phỏng
- L94 garden-b: món không chữ nhật chưa rõ hình: chauhoalonhinhchuLramrap_2x2[3], chauhoalonhinhchuL_2x2[3] (bot thử mọi hình liền khối vừa khung)
- L99 picnic-g: món không chữ nhật chưa rõ hình: banhsungbohlonhinhchuL_2x2[3] (bot thử mọi hình liền khối vừa khung)
- L100 picnic-h: binhmokalaphinhchuL_2x1: [3] lớn hơn 2x1; món không chữ nhật chưa rõ hình: binhmokalaphinhchuL_2x1[3] (bot thử mọi hình liền khối vừa khung)
- L110 asiahotpot-b: lưới khuyết ô không rõ vị trí: Grid_1 6x4 (23 ô) (coi như đủ ô)
- L113 lunch-b: có "trả lại" (lineage) — bot không mô phỏng
