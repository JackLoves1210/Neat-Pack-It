"""cut_batch.py sheet.png first_level n  — cắt lưới thumbnail (nền trắng, đọc trái->phải, trên->dưới) thành
out/10_Trang_chu_Home/7_thumb/thumb_###.png (436x368, đúng tỉ lệ ô ảnh khung thẻ). Báo lỗi nếu số ô khác n."""
import sys, os, numpy as np
from PIL import Image
from scipy import ndimage
sys.path.insert(0, os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
W, H = 436, 368
def inner(tile):
    a = np.asarray(tile.convert('RGB')).astype(int); h, w, _ = a.shape
    dark = a.sum(-1) < 330; t = 0
    while t < 60 and (dark[t, w//4:3*w//4].any() or dark[h-1-t, w//4:3*w//4].any() or dark[h//4:3*h//4, t].any() or dark[h//4:3*h//4, w-1-t].any()): t += 1
    t += 12; c = tile.crop((t, t, w-t, h-t)); cw, ch = c.size
    nh = int(cw*H/W)
    if nh <= ch: c = c.crop((0, (ch-nh)//2, cw, (ch-nh)//2+nh))
    else: nw = int(ch*W/H); c = c.crop(((cw-nw)//2, 0, (cw-nw)//2+nw, ch))
    return c.resize((W, H), Image.LANCZOS)
sheet, first, n = sys.argv[1], int(sys.argv[2]), int(sys.argv[3])
im = Image.open(sheet).convert('RGB'); a = np.asarray(im).astype(int)
lab, _ = ndimage.label(ndimage.binary_dilation((765-a.sum(-1)) > 30, iterations=3))
bx = [s for s in ndimage.find_objects(lab) if (s[0].stop-s[0].start) > 150 and (s[1].stop-s[1].start) > 150]
if len(bx) != n: sys.exit(f'FAIL {sheet}: {len(bx)} tiles, expected {n}: ' + str([(s[1].start, s[0].start, s[1].stop-s[1].start, s[0].stop-s[0].start) for s in bx]))
cy = sorted(((s[0].start+s[0].stop)/2) for s in bx); rowh = (s0 := bx[0])[0].stop - s0[0].start
bx.sort(key=lambda s: (round(((s[0].start+s[0].stop)/2 - cy[0]) / (rowh*0.6)), s[1].start))
od = 'out/10_Trang_chu_Home/7_thumb'; os.makedirs(od, exist_ok=True)
for i, s in enumerate(bx):
    inner(im.crop((s[1].start, s[0].start, s[1].stop, s[0].stop))).save(f'{od}/thumb_{first+i:03d}.png')
print('ok', first, '..', first+n-1, [ (s[1].stop-s[1].start, s[0].stop-s[0].start) for s in bx])
