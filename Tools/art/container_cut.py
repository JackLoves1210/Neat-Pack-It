"""Tách nền trắng cho ảnh khung chứa (vẽ nhìn từ trên xuống), có thể co ngang để ô lưới thành vuông.
py -I Tools/art/container_cut.py <src> <dst> <scaleX> <scaleY>
Xoá cả hốc trắng tinh kín (lòng quai xách). In kích thước ảnh sau khi cắt sát và độ lệch cắt (để đổi toạ độ đo)."""
import sys
import numpy as np, cv2
from PIL import Image
src, dst, sx, sy = sys.argv[1], sys.argv[2], float(sys.argv[3]), float(sys.argv[4])
img = cv2.imread(src, cv2.IMREAD_COLOR)
img = cv2.resize(img, (round(img.shape[1] * sx), round(img.shape[0] * sy)), interpolation=cv2.INTER_AREA)
H, W = img.shape[:2]
near = (img.min(axis=2) >= 240).astype(np.uint8)
ff = near.copy(); m = np.zeros((H + 2, W + 2), np.uint8)
for x in range(0, W, 6):
    for y in (0, H - 1):
        if ff[y, x] == 1: cv2.floodFill(ff, m, (x, y), 2)
for y in range(0, H, 6):
    for x in (0, W - 1):
        if ff[y, x] == 1: cv2.floodFill(ff, m, (x, y), 2)
bg = ff == 2
pure = ((img.min(axis=2) >= 251) & ~bg).astype(np.uint8)      # hốc trắng tinh kín
n, lab, st, _ = cv2.connectedComponentsWithStats(pure, 4)
for i in range(1, n):
    if st[i, cv2.CC_STAT_AREA] >= 500: bg |= lab == i
fg = (~bg).astype(np.uint8) * 255
a = cv2.GaussianBlur(cv2.erode(fg, np.ones((3, 3), np.uint8)), (0, 0), 0.7)
ys, xs = np.where(a > 16); x0, x1, y0, y1 = xs.min(), xs.max() + 1, ys.min(), ys.max() + 1
rgb = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)[y0:y1, x0:x1].copy(); a = a[y0:y1, x0:x1]
t = a == 0
blur = cv2.blur(rgb.astype(np.float32) * (a[..., None] > 0), (9, 9)); ws = cv2.blur((a > 0).astype(np.float32), (9, 9))
fill = (blur / np.maximum(ws, 1e-3)[..., None]).clip(0, 255).astype(np.uint8)
rgb[t] = np.where(ws[t][:, None] > 0, fill[t], 90)
Image.fromarray(np.dstack([rgb, a]), 'RGBA').save(dst)
print(dst, 'size', (x1 - x0, y1 - y0), 'crop offset', (x0, y0))
