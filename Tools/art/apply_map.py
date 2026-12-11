"""apply_map.py <cutdir> <map.txt> <outroot>
Với mỗi dòng của map: lấy <cutdir>/<eNN>.png, fit vào đúng kích thước canvas của sprite gốc
(Assets/_Game/Art/$ART_SUB/<rel>) bằng fit_el.py, ghi ra <outroot>/<rel>.
Ghi thêm <outroot>/_compare_<map>.png: cột trái ảnh gốc, cột phải ảnh mới, để duyệt bằng mắt.
Dòng map:  <eNN> <rel path dưới Art/$ART_SUB> <mode: fit|slice|stretch> [margin_px=2]
Env: ART_SUB=Ingame (mặc định) hoặc UI."""
import sys, os, subprocess
from PIL import Image, ImageDraw
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from _paths import ART
cut, mp, outroot = sys.argv[1:4]
S = os.path.dirname(os.path.abspath(__file__))
rows = []
for line in open(mp, encoding='utf-8'):
    p = line.split()
    if not p or p[0].startswith('#'): continue
    el, rel, mode = p[0], p[1], p[2]
    margin = p[3] if len(p) > 3 else '2'
    W, H = Image.open(os.path.join(ART, rel)).size
    dst = os.path.join(outroot, rel); os.makedirs(os.path.dirname(dst), exist_ok=True)
    subprocess.run([sys.executable, '-I', os.path.join(S, 'fit_el.py'), os.path.join(cut, el + '.png'), dst, str(W), str(H), mode, margin], check=True)
    rows.append((os.path.join(ART, rel), dst, rel))
cell = 220
sheet = Image.new('RGB', (cell * 2 + 20, max(1, len(rows)) * (cell + 18)), (70, 110, 80))
d = ImageDraw.Draw(sheet)
for i, (old, new, rel) in enumerate(rows):
    for j, p in enumerate((old, new)):
        im = Image.open(p).convert('RGBA'); im.thumbnail((cell - 8, cell - 8))
        sheet.paste(im, (j * (cell + 20) + 4, i * (cell + 18) + 4), im)
    d.text((4, i * (cell + 18) + cell + 2), rel.split('/')[-1], fill=(255, 255, 255))
sheet.save(os.path.join(outroot, '_compare_' + os.path.basename(mp).replace('.txt', '.png')))
