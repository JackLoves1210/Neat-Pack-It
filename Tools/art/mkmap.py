"""mkmap.py <thư mục level, tương đối Art/Ingame> <out map.txt> eNN=ten_WxH.png[:mode] ...
Viết file map cho 1 level: với mỗi eNN=tên, thêm 1 dòng cho MỖI thư mục con (3_trang_tri, 5_mon_ban_dau,
6_mon_trung_gian, 7_mon_hoan_thanh) đang có file cùng tên (một món thường nằm ở cả 5_ và 7_). mode mặc định fit.
Ví dụ: py -I Tools/art/mkmap.py 02_Sweet_Gifts/L006_sweetgifts-d map_L6.txt e00=2quedanlen_1x2.png e09=xiengo_1x2.png:stretch"""
import sys, os
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from _paths import ROOT
L, out = sys.argv[1], sys.argv[2]
base = os.path.join(ROOT, 'Assets', '_Game', 'Art', 'Ingame', L)
lines = []
for spec in sys.argv[3:]:
    el, rest = spec.split('=', 1)
    name, mode = (rest.split(':', 1) + ['fit'])[:2]
    hit = False
    for sub in ('3_trang_tri', '4_trang_tri_khi_thang', '5_mon_ban_dau', '6_mon_trung_gian', '7_mon_hoan_thanh'):
        if os.path.isfile(os.path.join(base, sub, name)):
            lines.append(f'{el} {L}/{sub}/{name} {mode}'); hit = True
    if not hit: print('NOT FOUND', name, file=sys.stderr)
open(out, 'w', encoding='utf-8').write('\n'.join(lines) + '\n')
print(len(lines), 'lines ->', out)
