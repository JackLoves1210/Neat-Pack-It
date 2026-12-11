"""Sinh level_037..048.json (nhánh levels/B) theo Design/merge_book.md.
Dùng: python Tools/levels_b.py [số level ...]   (không truyền = tất cả)"""
import os, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from mklevel import level2

ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
def P(n): return os.path.join(ROOT, 'Assets', '_Game', 'Levels', 'level_%03d.json' % n)
L = {}

L[37] = lambda: level2('roomcabinet-a',
    [('Grid_1', 4, 2), ('Grid_2', 4, 2), ('Grid_3', 2, 3), ('Grid_4', 2, 2)], (8, 6),
    ['lokinhcao_1x3', 'lokinhthap_2x2', 'lokinhnho_1x2', 'nhieuhatocchonguyenvo_2x1', 'chaydapvo_2x1',
     'lokinhbanhcracker_2x2', 'lokinhngucoc01_1x3', 'hopyenmachmo01_2x3', 'lokinhnhohanhnhan_1x2',
     'goibanhchocochipcookiesmo_2x2', 'lonngodonghop_1x2', 'londauxanhdonghop_1x2', 'hopmigoimo_2x3', 'vatmygoi_2x2'],
    ['nhieuhatochodapvo_2x1', 'lokinhhatoccho_1x2', 'lokinhcaoyenmach_1x3', 'lokinhthapcookies_2x2', 'hopmigoidong_2x2'],
    [('chaydapvo_2x1', 'nhieuhatocchonguyenvo_2x1', 'nhieuhatochodapvo_2x1', False),
     ('nhieuhatochodapvo_2x1', 'lokinhnho_1x2', 'lokinhhatoccho_1x2', False),
     ('hopyenmachmo01_2x3', 'lokinhcao_1x3', 'lokinhcaoyenmach_1x3', False),
     ('goibanhchocochipcookiesmo_2x2', 'lokinhthap_2x2', 'lokinhthapcookies_2x2', False),
     ('vatmygoi_2x2', 'hopmigoimo_2x3', 'hopmigoidong_2x2', True)], P(37))

L[38] = lambda: level2('roomcabinet-b',
    [('Grid_1', 2, 1), ('Grid_2', 3, 1), ('Grid_3', 2, 2), ('Grid_4', 2, 2), ('Grid_5', 2, 3),
     ('Grid_6', 1, 3), ('Grid_7', 1, 3), ('Grid_8', 2, 2), ('Grid_9', 2, 2)], (8, 5),
    ['muongdongto_2x1', 'bomuongdongthieu_2x2', 'daonho_2x1', 'baodaonho_2x1', 'daototrongbao_3x1', 'boduadenthieu_2x1',
     'duaden_2x1', 'boduagothieu_2x1', 'duago_2x1', 'muonggo_1x3', 'muongxao_1x3', 'thotgo_2x2', 'nhieuthia_2x2', 'nhieudia_2x2'],
    ['bomuongdongdu_2x2', 'daonhotrongbao_2x1', 'boduadendu_2x1', 'boduagodu_2x1'],
    [('muongdongto_2x1', 'bomuongdongthieu_2x2', 'bomuongdongdu_2x2', False),
     ('baodaonho_2x1', 'daonho_2x1', 'daonhotrongbao_2x1', True),
     ('duaden_2x1', 'boduadenthieu_2x1', 'boduadendu_2x1', False),
     ('duago_2x1', 'boduagothieu_2x1', 'boduagodu_2x1', False)], P(38))

# Lọ đường (3_trang_tri/Bag_38_1, ~1x2) nằm cố định ở 2 ô dư của Grid_2 (cột phải).
L[39] = lambda: level2('roomcabinet-c',
    [('Grid_1', 6, 3), ('Grid_2', 6, 2, ['5,0', '5,1'])], (7, 5),
    ['batotkho_3x2', 'bathuongthao_1x1', 'lothuytinhnho_1x2', 'lothuytinhnho_1x2', 'logiavibotnghe_1x2', 'logiavithyme_1x2',
     'logiavicarry_1x2', 'loractieubanggo_1x2', 'chaituongosrirachatmo_1x2', 'napchaisriracha_1x1', 'chaiketchup_1x2',
     'chaimutat_1x2', 'mayxaybot_2x3'],
    ['batbotot_2x1', 'logiavibotot_1x2', 'logiavihuongthao_1x2', 'chaituongosriracha_1x3'],
    [('batotkho_3x2', 'mayxaybot_2x3', ['batbotot_2x1', 'mayxaybot_2x3'], False),
     ('batbotot_2x1', 'lothuytinhnho_1x2', 'logiavibotot_1x2', False),
     ('bathuongthao_1x1', 'lothuytinhnho_1x2', 'logiavihuongthao_1x2', False),
     ('napchaisriracha_1x1', 'chaituongosrirachatmo_1x2', 'chaituongosriracha_1x3', False)], P(39))

L[40] = lambda: level2('roomcabinet-d',
    [('Grid_1', 2, 2), ('Grid_2', 2, 2), ('Grid_3', 2, 2), ('Grid_4', 2, 2), ('Grid_5', 2, 3), ('Grid_6', 2, 1)], (7, 5),
    ['nhieugoitratuiloc_2x1', 'nhieugoicaphe_2x1', 'hopgonhohaingan_2x2', 'goimatcha_1x2', 'goicacao_1x2', 'bolydiacaphe02_2x2',
     'lycaphe_2x2', 'dia_2x2', 'batduongvien_1x1', 'lothuytinhnho_1x2', 'hoptrakieuanh_2x1', 'loduongnau_1x2'],
    ['loduongvien_1x2', 'bolydiacaphe_2x2', 'hopgodungcaphe_2x2', 'hopgodungtra_2x2', 'hopgodungday_2x2'],
    [('batduongvien_1x1', 'lothuytinhnho_1x2', 'loduongvien_1x2', False),
     ('lycaphe_2x2', 'dia_2x2', 'bolydiacaphe_2x2', False),
     ('nhieugoicaphe_2x1', 'hopgonhohaingan_2x2', 'hopgodungcaphe_2x2', False),
     ('nhieugoitratuiloc_2x1', 'hopgonhohaingan_2x2', 'hopgodungtra_2x2', False),
     ('nhieugoicaphe_2x1', 'hopgodungtra_2x2', 'hopgodungday_2x2', False),
     ('nhieugoitratuiloc_2x1', 'hopgodungcaphe_2x2', 'hopgodungday_2x2', False)], P(40))

# Grid_1 5x2 có 9 ô: ô (4,0) là chai nước hoa trang trí (3_trang_tri/Bag_40_1).
L[41] = lambda: level2('roomcabinet-e',
    [('Grid_1', 5, 2, ['4,0']), ('Grid_2', 5, 2)], (7, 5),
    ['khantam01_2x2', 'khantam02_2x2', 'chaidaugoi_1x2', 'chaidauxa_1x2', 'cuongiay_1x1', 'hopbongtaimo_1x2', 'nhieubongtai_1x2',
     'hoptamnhakhoa_1x2', 'chairuataytrong_1x2', 'napchainuocruatay_1x2', 'binhnuocruatayto_2x2', 'cocnhua_1x1', 'banchai_1x2'],
    ['chongkhantam_2x2', 'hopbongtaidong_1x2', 'chairuatayday_1x2', 'chairuataydong_1x2', 'cocdungbanchai_1x2'],
    [('khantam01_2x2', 'khantam02_2x2', 'chongkhantam_2x2', False),
     ('khantam02_2x2', 'khantam01_2x2', 'chongkhantam_2x2', False),
     ('nhieubongtai_1x2', 'hopbongtaimo_1x2', 'hopbongtaidong_1x2', False),
     ('binhnuocruatayto_2x2', 'chairuataytrong_1x2', 'chairuatayday_1x2', False),
     ('napchainuocruatay_1x2', 'chairuatayday_1x2', 'chairuataydong_1x2', False),
     ('banchai_1x2', 'cocnhua_1x1', 'cocdungbanchai_1x2', False)], P(41))

# Ô dư (3,0) của Grid_2 = lọ thuốc giảm đau trang trí (3_trang_tri/Bag_41_1).
L[42] = lambda: level2('roomcabinet-f',
    [('Grid_1', 6, 2), ('Grid_2', 4, 1, ['3,0']), ('Grid_3', 4, 1), ('Grid_4', 2, 2)], (6, 5),
    ['nhieubonggon_2x1', 'hopbonggonmo_1x2', 'hopbanggau_1x2', 'lothuocmo_1x2', 'naplothuoc_1x1', 'nhieuthuocgiamdau_2x1',
     'chaicon_1x2', 'hopthuocgoi_2x2', 'goidanchanthuong_2x1', 'nhietke_2x1', 'hopdungnhietkemo_2x1', 'hopdungkhanuot_2x1'],
    ['hopbonggondong_1x2', 'lothuocday_1x2', 'lothuocdong_1x2', 'hopdungnhietkedong_2x1'],
    [('nhieubonggon_2x1', 'hopbonggonmo_1x2', 'hopbonggondong_1x2', False),
     ('nhieuthuocgiamdau_2x1', 'lothuocmo_1x2', 'lothuocday_1x2', False),
     ('naplothuoc_1x1', 'lothuocday_1x2', 'lothuocdong_1x2', False),
     ('nhietke_2x1', 'hopdungnhietkemo_2x1', 'hopdungnhietkedong_2x1', False)], P(42))

L[43] = lambda: level2('roomcabinet-g',
    [('Grid_1', 5, 5)], (7, 5),
    ['hopbutmautrong_2x2', 'nhieubutmau_1x2', 'gotbutchi_1x1', 'cuctay_1x1', 'giaynote_1x1', 'butdanhdaumo_1x2', 'napbutdanhdau_1x1',
     'khaydungbutdanhdauthieu_2x3', 'maytinhcamtay_2x3', 'nhieughimbangnhieumau_1x1', 'lodungghimbangthieu_2x2', 'ghimbam_2x1', 'butxoa_1x2'],
    ['hopbutmauday_2x2', 'butdanhdaudong_1x2', 'khaydungbutdanhdaudong_2x2', 'lodungghimbang_2x2'],
    [('nhieubutmau_1x2', 'hopbutmautrong_2x2', 'hopbutmauday_2x2', False),
     ('napbutdanhdau_1x1', 'butdanhdaumo_1x2', 'butdanhdaudong_1x2', True),
     ('butdanhdaudong_1x2', 'khaydungbutdanhdauthieu_2x3', 'khaydungbutdanhdaudong_2x2', False),
     ('nhieughimbangnhieumau_1x1', 'lodungghimbangthieu_2x2', 'lodungghimbang_2x2', False)], P(43))

L[44] = lambda: level2('roomcabinet-h',
    [('Grid_1', 6, 4)], (6, 5),
    ['tamjigsawthieu_2x2', 'miengjigsaw_1x1', 'hopdochoivuongtrontamgiac_2x2', 'khoitron_1x1', 'khoitamgiac_1x1', 'bupbethieu_1x2',
     'vaybupbe_1x1', 'gaubong_2x2', 'dochoithapvongthieu_1x3', 'vongthap_1x1', 'hopdunglego_3x2'],
    ['tamjigsawdu_2x2', 'bupbemacvay_1x2', 'dochoithapvong_1x3'],
    [('miengjigsaw_1x1', 'tamjigsawthieu_2x2', 'tamjigsawdu_2x2', False),
     ('khoitron_1x1', 'hopdochoivuongtrontamgiac_2x2', ['hopdochoivuongtrontamgiac_2x2'], False),
     ('khoitamgiac_1x1', 'hopdochoivuongtrontamgiac_2x2', ['hopdochoivuongtrontamgiac_2x2'], False),
     ('vaybupbe_1x1', 'bupbethieu_1x2', 'bupbemacvay_1x2', False),
     ('vongthap_1x1', 'dochoithapvongthieu_1x3', 'dochoithapvong_1x3', False)], P(44))

L[45] = lambda: level2('jobskit-a',
    [('Grid_1', 1, 3), ('Grid_2', 3, 3), ('Grid_3', 2, 1), ('Grid_4', 2, 1), ('Grid_5', 1, 2), ('Grid_6', 1, 2)], (6, 5),
    ['nhieucucao_1x1', 'hopdungcucaoit_2x1', 'cuonchido_1x1', 'hopdungchixanhvang_3x1', 'tamvaimau01_2x2', 'tamvaimau02_2x2',
     'keo_1x2', 'daydo_1x1', 'thuocgo_1x3', 'lodungghimcaiao_1x1', 'kinhcan_2x1', 'hopdungkinhmo_2x2', 'nhieukimkhau_1x1',
     'connhimbongcamkim_1x1'],
    ['hopdungchixanhvangdo_3x1', 'chongtamvai_2x2', 'hopdungkinhdong_2x1', 'connhimbongcamthemkim_1x1', 'hopdungcucao_2x1'],
    [('cuonchido_1x1', 'hopdungchixanhvang_3x1', 'hopdungchixanhvangdo_3x1', False),
     ('tamvaimau01_2x2', 'tamvaimau02_2x2', 'chongtamvai_2x2', False),
     ('tamvaimau02_2x2', 'tamvaimau01_2x2', 'chongtamvai_2x2', False),
     ('kinhcan_2x1', 'hopdungkinhmo_2x2', 'hopdungkinhdong_2x1', False),
     ('nhieukimkhau_1x1', 'connhimbongcamkim_1x1', 'connhimbongcamthemkim_1x1', False),
     ('nhieucucao_1x1', 'hopdungcucaoit_2x1', 'hopdungcucao_2x1', False)], P(45))

L[46] = lambda: level2('jobskit-b',
    [('Grid_1', 3, 4), ('Grid_2', 3, 4)], (6, 5),
    ['binhcafethuytinhmo_2x2', 'napbinhcafethuytinhmo_1x1', 'thanmayxaycaphecamtay_1x2', 'demayxaycaphecamtay_1x1', 'amdunnuoc_2x2',
     'pheuloccaphe_2x2', 'can_2x2', 'batinoxdongcaphe_1x1', 'cocthuytinh_1x1', 'miengxuccaphe_1x1', 'canxuccaphe_1x2'],
    ['binhcafethuytinh_2x2', 'mayxaycaphecamtay_1x3', 'xuccaphe_1x3'],
    [('napbinhcafethuytinhmo_1x1', 'binhcafethuytinhmo_2x2', 'binhcafethuytinh_2x2', False),
     ('thanmayxaycaphecamtay_1x2', 'demayxaycaphecamtay_1x1', 'mayxaycaphecamtay_1x3', True),
     ('miengxuccaphe_1x1', 'canxuccaphe_1x2', 'xuccaphe_1x3', True)], P(46))

L[47] = lambda: level2('jobskit-c',
    [('Grid_1', 6, 5)], (7, 6),
    ['tuichuomlanh_2x2', 'maydohuyetap_2x2', 'hopdungmayhuyetapmo_2x3', 'binhsitphunlanh_1x2', 'tiemadrenaline_1x2', 'ongngheyte_2x2',
     'densoi_2x1', 'banggac_1x1', 'tuidungbanggacthieu_2x1', 'nhip_2x1', 'gangtaytrai_2x2', 'gangtayphai_2x2', 'keoyte_2x1'],
    ['hopdungmayhuyetap_2x2', 'tuidungbanggac_2x1', 'nhieugangtay_2x2'],
    [('maydohuyetap_2x2', 'hopdungmayhuyetapmo_2x3', 'hopdungmayhuyetap_2x2', False),
     ('banggac_1x1', 'tuidungbanggacthieu_2x1', 'tuidungbanggac_2x1', False),
     ('gangtaytrai_2x2', 'gangtayphai_2x2', 'nhieugangtay_2x2', False),
     ('gangtayphai_2x2', 'gangtaytrai_2x2', 'nhieugangtay_2x2', False)], P(47))

# Ô dư (0,2) của Grid_3 (trên cùng cột phải) = khăn tay trang trí (3_trang_tri/Bag_47_1).
L[48] = lambda: level2('jobskit-d',
    [('Grid_1', 1, 3), ('Grid_2', 3, 3), ('Grid_3', 1, 3, ['0,2']), ('Grid_4', 2, 2), ('Grid_5', 2, 2), ('Grid_6', 1, 2)], (7, 6),
    ['naplomaunuocdo_1x1', 'lomaunuocdomo_1x1', 'lomaunuocxanh_1x1', 'hopdungmauvang_3x2', 'covenho_1x2', 'coveto_1x3',
     'baytronmau_1x2', 'bangphamau_2x2', 'lonuocphamau_1x2', 'sovemo_4x2', 'nhieugiayvetay_2x2', 'tuypmauden_2x1', 'tuypmautrang_2x1'],
    ['lomaunuocdo_1x1', 'hopdungmaudovang_3x2', 'hopdungmauxanhvang_3x2', 'hopdungmaudoxanhvang_3x1', 'sovedong_2x2'],
    [('naplomaunuocdo_1x1', 'lomaunuocdomo_1x1', 'lomaunuocdo_1x1', False),
     ('lomaunuocdo_1x1', 'hopdungmauvang_3x2', 'hopdungmaudovang_3x2', False),
     ('lomaunuocdo_1x1', 'hopdungmauxanhvang_3x2', 'hopdungmaudoxanhvang_3x1', False),
     ('lomaunuocxanh_1x1', 'hopdungmauvang_3x2', 'hopdungmauxanhvang_3x2', False),
     ('lomaunuocxanh_1x1', 'hopdungmaudovang_3x2', 'hopdungmaudoxanhvang_3x1', False),
     ('nhieugiayvetay_2x2', 'sovemo_4x2', 'sovedong_2x2', False)], P(48))

if __name__ == '__main__':
    for n in ([int(a) for a in sys.argv[1:]] or sorted(L)):
        L[n]()
