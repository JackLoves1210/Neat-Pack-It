"""split_sheet.py <sheet.png> <outdir> [merge_px=25] [pockets=0|1]
Removes white background, groups nearby parts into elements, saves e00.png.. in reading order
and a labelled preview _elements.png."""
import sys, os
import numpy as np
from PIL import Image, ImageDraw
from scipy import ndimage

src, outdir = sys.argv[1], sys.argv[2]
merge = int(sys.argv[3]) if len(sys.argv) > 3 else 25
pockets = (sys.argv[4] == '1') if len(sys.argv) > 4 else True
os.makedirs(outdir, exist_ok=True)
im = Image.open(src).convert('RGB')
a = np.asarray(im).astype(np.int16)
mn = a.min(axis=2); sat = a.max(axis=2) - mn
whiteish = (mn >= 232) & (sat <= 14)
lbl, n = ndimage.label(whiteish)
edge = set(np.unique(np.concatenate([lbl[0], lbl[-1], lbl[:, 0], lbl[:, -1]]))) - {0}
bg = np.isin(lbl, list(edge))
if pockets:
    sizes = ndimage.sum(np.ones_like(lbl), lbl, index=np.arange(1, n + 1))
    for i, s in enumerate(sizes, start=1):
        if i in edge or s < 150:
            continue
        reg = lbl == i
        if a[reg].min(axis=1).mean() >= 248:
            bg |= reg
fg = ndimage.binary_opening(~bg, iterations=1)
l0, n0 = ndimage.label(fg)
s0 = ndimage.sum(np.ones_like(l0), l0, index=np.arange(1, n0 + 1))
fg &= np.isin(l0, [i + 1 for i, s in enumerate(s0) if s >= 60])
core = ndimage.binary_erosion(fg, iterations=1)
ring = fg & ~core
alpha = np.where(core, 255, 0).astype(np.float32)
alpha[ring] = np.clip((255 - mn[ring]) / 55, 0, 1) * 255
rgba = np.dstack([np.asarray(im), alpha.astype(np.uint8)])
grp, ng = ndimage.label(ndimage.binary_dilation(fg, iterations=merge))
objs = ndimage.find_objects(grp)
els = []
for gi, sl in enumerate(objs, start=1):
    m = (grp[sl] == gi) & fg[sl]
    if m.sum() < 200:
        continue
    ys, xs = np.nonzero(m)
    y0, y1, x0, x1 = sl[0].start + ys.min(), sl[0].start + ys.max() + 1, sl[1].start + xs.min(), sl[1].start + xs.max() + 1
    els.append((y0, y1, x0, x1, gi))
# reading order: rows by vertical overlap
els.sort(key=lambda e: (e[0] + e[1]) / 2)
rows = []
for e in els:
    cy = (e[0] + e[1]) / 2
    if rows and abs(cy - rows[-1][-1][5]) < 0.5 * max(e[1] - e[0], 40) and e[0] < rows[-1][-1][1]:
        rows[-1].append(e + (cy,))
    else:
        rows.append([e + (cy,)])
order = [e for r in rows for e in sorted(r, key=lambda e: e[2])]
prev = Image.new('RGB', im.size, (70, 110, 80))
prev.paste(Image.fromarray(rgba, 'RGBA'), (0, 0), Image.fromarray(rgba, 'RGBA'))
d = ImageDraw.Draw(prev)
for k, (y0, y1, x0, x1, gi, cy) in enumerate(order):
    crop = rgba[y0:y1, x0:x1].copy()
    crop[..., 3] = np.where(grp[y0:y1, x0:x1] == gi, crop[..., 3], 0)
    Image.fromarray(crop, 'RGBA').save(f'{outdir}/e{k:02d}.png')
    d.rectangle([x0, y0, x1, y1], outline=(255, 0, 0), width=3)
    d.text((x0 + 4, y0 + 2), str(k), fill=(255, 255, 0))
    print(k, 'size', (x1 - x0, y1 - y0), 'aspect', round((x1 - x0) / (y1 - y0), 2))
prev.thumbnail((768, 1024)); prev.save(f'{outdir}/_elements.png')
