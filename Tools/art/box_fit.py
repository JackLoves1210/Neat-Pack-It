"""box_fit.py <new_box.png> <old_container.png> <out_container.png> <cellPx> <grids> [--top old_top.png out_top.png fx fy]
            [--overlay old_ov.png out_ov.png cx cy] [--scale s] [--dy px] [--tol t] [--preview p.png]
grids: "cx,cy,w,h;..." in container pixels (origin = container centre, y up), w/h in cells.
Fits the new box uniformly into the old canvas (centred, then shifted by --dy, y down),
cuts the front piece(s) from the fitted box at the same place the builder draws them, with the
interior lining (flood-filled from each grid centre) made transparent, and writes a preview with grid rects."""
import sys, numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage

a = sys.argv[1:]
new_p, old_p, out_p, cellpx, grids = a[:5]
cellpx = float(cellpx)
opts = a[5:]
def opt(name, n):
    if name in opts:
        i = opts.index(name); return opts[i + 1:i + 1 + n]
    return None
W, H = Image.open(old_p).size
im = Image.open(new_p).convert('RGBA')
if '--nocrop' not in opts: im = im.crop(im.getbbox())
s = float(opt('--scale', 1)[0]) if opt('--scale', 1) else min(W / im.width, H / im.height)
dy = int(opt('--dy', 1)[0]) if opt('--dy', 1) else 0
tol = int(opt('--tol', 1)[0]) if opt('--tol', 1) else 40
sxy = opt('--sxy', 4)
box = Image.new('RGBA', (W, H), (0, 0, 0, 0))
if sxy:
    sx, sy, ox, oy = map(float, sxy)
    r = im.resize((round(im.width * sx), round(im.height * sy)), Image.LANCZOS)
    box.alpha_composite(r, (int(round(ox)), int(round(oy))))
else:
    r = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
    box.alpha_composite(r, ((W - r.width) // 2, (H - r.height) // 2 + dy))
box.save(out_p)
arr = np.asarray(box).astype(int)

G = []
for g in grids.split(';'):
    cx, cy, gw, gh = map(float, g.split(','))
    G.append((W / 2 + cx, H / 2 - cy, gw * cellpx, gh * cellpx))

# interior mask: flood from every grid centre
interior = np.zeros((H, W), bool)
for (x, y, gw, gh) in G:
    c = arr[int(y), int(x), :3]
    m = (np.abs(arr[:, :, :3] - c).max(axis=2) < tol) & (arr[:, :, 3] > 200)
    lab, _ = ndimage.label(m)
    if lab[int(y), int(x)]:
        interior |= lab == lab[int(y), int(x)]
interior = ndimage.binary_fill_holes(interior)
interior = ndimage.binary_dilation(interior, iterations=2)

def cut(old_piece, out_piece, x0, y0):
    tw, th = Image.open(old_piece).size
    x0, y0 = int(round(x0)), int(round(y0))
    piece = np.zeros((th, tw, 4), np.uint8)
    ys0, ys1 = max(0, y0), min(H, y0 + th); xs0, xs1 = max(0, x0), min(W, x0 + tw)
    sub = arr[ys0:ys1, xs0:xs1].copy()
    sub[interior[ys0:ys1, xs0:xs1], 3] = 0
    piece[ys0 - y0:ys1 - y0, xs0 - x0:xs1 - x0] = sub
    Image.fromarray(piece, 'RGBA').save(out_piece)
    return (x0, y0, tw, th)

pieces = []
t = opt('--top', 4)
if t:
    tw, th = Image.open(t[0]).size
    fx, fy = float(t[2]), float(t[3])
    pieces.append(cut(t[0], t[1], (W - tw) / 2 + fx, H - th - fy))
for i, tok in enumerate(opts):
    if tok != '--overlay': continue
    o = opts[i + 1:i + 5]
    ow, oh = Image.open(o[0]).size
    pieces.append(cut(o[0], o[1], W / 2 + float(o[2]) - ow / 2, H / 2 - float(o[3]) - oh / 2))

pv = opt('--preview', 1)
if pv:
    p = Image.new('RGBA', (W, H), (70, 110, 80, 255)); p.alpha_composite(box)
    d = ImageDraw.Draw(p)
    for (x, y, gw, gh) in G:
        d.rectangle([x - gw / 2, y - gh / 2, x + gw / 2, y + gh / 2], outline=(255, 0, 0, 255), width=4)
    for (x0, y0, tw, th) in pieces:
        d.rectangle([x0, y0, x0 + tw, y0 + th], outline=(0, 120, 255, 255), width=3)
    p.thumbnail((900, 900)); p.save(pv[0])
print('scale', round(s, 3), 'fitted', r.size, 'canvas', (W, H), 'interior frac', round(interior.mean(), 3))
