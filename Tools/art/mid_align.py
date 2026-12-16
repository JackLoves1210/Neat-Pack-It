"""mid_align.py <key> <gpt.png> <dst.png> [--meta] [--robust]
Align a ChatGPT edit of mid_in/<key>.png (sprite on magenta) back to the original sprite canvas,
using only uniform scale + translation, then key out the magenta background.
Writes dst (RGBA, same size as the source sprite) and prints fit stats."""
import sys, json, numpy as np
from PIL import Image, ImageFilter
from scipy import ndimage as ndi
key, gpt, dst = sys.argv[1:4]
R = 'E:/MakeItFit/_art_staging/level_neatpack/mid_in/'
meta = json.load(open(R + 'meta.json'))[key]
src = Image.open('E:/MakeItFit/Assets/_Game/Art/Ingame/' + meta['src'] + '.png').convert('RGBA')
w, h = meta['size']; s0 = meta['scale']; ox, oy = meta['off']
P = 400
G0 = Image.open(gpt).convert('RGB'); G = Image.new('RGB', (G0.width + 2 * P, G0.height + 2 * P), (255, 0, 255)); G.paste(G0, (P, P)); g = np.array(G).astype(np.float32)
def magenta(a):  # distance to magenta small
    return (a[..., 0] > 170) & (a[..., 2] > 170) & (a[..., 1] < 110)
# object bbox in gpt
mg = magenta(g); lab, _ = ndi.label(mg); border = set(np.unique(np.r_[lab[0], lab[-1], lab[:, 0], lab[:, -1]])) - {0}
sizes = ndi.sum(mg, lab, range(1, lab.max() + 1)); big = {i + 1 for i, s in enumerate(sizes) if s > 150}
bgG = np.isin(lab, list(border | big)); bgG = ndi.binary_dilation(bgG, iterations=1) & (np.abs(g[..., 0] - g[..., 2]) < 60) & (g[..., 1] < g[..., 0] - 40) | bgG; fgG = ~bgG
ys, xs = np.where(fgG); gb = (xs.min(), ys.min(), xs.max() + 1, ys.max() + 1)
sa = np.array(src)[..., 3] > 128; ys2, xs2 = np.where(sa); sb = (xs2.min(), ys2.min(), xs2.max() + 1, ys2.max() + 1)
# initial: map src bbox -> gpt bbox (uniform scale from mean of w/h ratios)
k = ((gb[2] - gb[0]) / (sb[2] - sb[0]) + (gb[3] - gb[1]) / (sb[3] - sb[1])) / 2
tx = (gb[0] + gb[2]) / 2 - k * (sb[0] + sb[2]) / 2; ty = (gb[1] + gb[3]) / 2 - k * (sb[1] + sb[3]) / 2
MI = Image.open(R + key + '.png').size
if '--meta' in sys.argv:  # silhouette changed: start from the known placement in the input canvas instead
    f = G0.width / MI[0]; k = s0 * f; tx = P + ox * f; ty = P + oy * f
ROB = '--robust' in sys.argv  # score only the best-matching 60% of pixels (content inside changed)
def sample(k, tx, ty):
    # crop gpt region corresponding to src canvas, resample to (w,h)
    box = (tx, ty, tx + k * w, ty + k * h)
    return np.array(G.resize((w, h), Image.LANCZOS, box=box)).astype(np.float32), np.array(Image.fromarray(fgG.astype(np.uint8) * 255).resize((w, h), Image.BILINEAR, box=box)).astype(np.float32) / 255
srgb = np.array(src)[..., :3].astype(np.float32); sal = np.array(src)[..., 3] > 200
inner = ndi.binary_erosion(sal, iterations=4)
def err(p):
    r, _ = sample(*p); d = np.abs(r - srgb)[inner].mean(1)
    return np.mean(np.sort(d)[:int(len(d) * 0.6)]) if ROB else np.mean(d)
best = (err((k, tx, ty)), (k, tx, ty))
for step in (4, 2, 1, 0.5, 0.25):
    improved = True
    while improved:
        improved = False
        k0, x0, y0 = best[1]
        for dk in (-0.004 * step, 0, 0.004 * step):
            for dx in (-step * k0, 0, step * k0):
                for dy in (-step * k0, 0, step * k0):
                    p = (k0 * (1 + dk), x0 + dx, y0 + dy); e = err(p)
                    if e < best[0] - 1e-3: best = (e, p); improved = True
k, tx, ty = best[1]
rgb, fg = sample(k, tx, ty)
alpha = np.clip(fg, 0, 1)
# decontaminate magenta fringe: where partially transparent, pull colour toward nearest opaque
a8 = (alpha * 255).astype(np.uint8)
a8 = np.array(Image.fromarray(a8).filter(ImageFilter.GaussianBlur(0.6)))
a8[np.array(Image.fromarray(a8)) < 8] = 0
solid = a8 > 230
idx = ndi.distance_transform_edt(~solid, return_distances=False, return_indices=True)
rgb2 = rgb.copy(); edge = (a8 > 0) & ~solid; rgb2[edge] = rgb[idx[0][edge], idx[1][edge]]
out = np.dstack([np.clip(rgb2, 0, 255).astype(np.uint8), a8])
Image.fromarray(out).save(dst)
sa_new = a8 > 128
print(f'{key}: scale {k:.4f} shift ({tx:.1f},{ty:.1f}) err {best[0]:.1f}  alpha IoU {np.logical_and(sa,sa_new).sum()/np.logical_or(sa,sa_new).sum():.3f}  outside-orig px {(sa_new&~sa).sum()}  lost px {(sa&~sa_new).sum()}')
