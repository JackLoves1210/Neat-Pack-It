"""meshify.py new.png old.png out.png ycut ymesh Lhole Lline [dilate] [x0,y0,x1,y1 vùng khoá giữ nguyên]
Túi lưới _top: bỏ phần trên ycut, cắt theo silhouette bản cũ (giãn `dilate` px; 0 = không cắt),
lấp lỗ kín (khoá bị thủng) bằng màu viền, rồi dưới ymesh làm mắt lưới nhìn xuyên (alpha theo độ sáng)."""
import sys, numpy as np
from PIL import Image
from scipy import ndimage
new, old, out, ycut, ymesh, Lh, Ll = sys.argv[1:8]; ycut, ymesh, Lh, Ll = int(ycut), int(ymesh), float(Lh), float(Ll)
dil = int(sys.argv[8]) if len(sys.argv) > 8 else 0
prot = [int(v) for v in sys.argv[9].split(',')] if len(sys.argv) > 9 else None  # x0,y0,x1,y1 giữ nguyên (khoá)
a = np.asarray(Image.open(new).convert('RGBA')).astype(float); h, w = a.shape[:2]
al = a[..., 3]
# fill enclosed holes (e.g. clasp punched by holes.py)
solid = al > 128; enc = ndimage.binary_fill_holes(solid) & ~solid
if enc.any():
    lb, n = ndimage.label(enc)
    for i in range(1, n + 1):
        m = lb == i
        ring = ndimage.binary_dilation(m, iterations=6) & solid & ~m
        L = a[..., :3].mean(-1)
        col = np.median(a[ring & (L > 200)][:, :3], 0) if (ring & (L > 200)).any() else np.array([250, 235, 215.])
        a[m, :3] = col; al[m] = 255
al[:ycut] = 0
if dil:
    om = np.asarray(Image.open(old).convert('RGBA'))[..., 3] > 40
    om = ndimage.binary_dilation(om, iterations=dil)
    al[~om] = 0
L = a[..., 0] * .299 + a[..., 1] * .587 + a[..., 2] * .114
t = np.clip((L - Lh) / (Ll - Lh), 0, 1)
k = 25 + 230 * t**1.5
k[L < Lh - 40] = 255  # outline
reg = np.zeros((h, w), bool); reg[ymesh:] = True
if prot: reg[prot[1]:prot[3], prot[0]:prot[2]] = False
al[reg] = np.minimum(al[reg], k[reg])
a[..., 3] = al
Image.fromarray(a.clip(0, 255).astype(np.uint8)).save(out)
print(out, 'alpha>40 cover %.0f%%' % (100 * (al > 40).mean()), 'opaque>200 %.0f%%' % (100 * (al > 200).mean()))
