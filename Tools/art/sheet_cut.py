"""Cắt một bảng món đồ (nền trắng, lưới cols x rows) thành từng sprite đúng tỉ lệ ô.
py -I Tools/art/sheet_cut.py <sheet.png> <cols> <rows> <outdir> <ten_WxH | -> ...   (theo thứ tự đọc; "-" = bỏ ô đó)
Mỗi sprite: khung (W*PX) x (H*PX), món nằm giữa, chừa lề 5%. Cần numpy + opencv + Pillow."""
import sys, os
import numpy as np, cv2
from PIL import Image
PX = 160
src, cols, rows, out = sys.argv[1], int(sys.argv[2]), int(sys.argv[3]), sys.argv[4]
names = sys.argv[5:]
os.makedirs(out, exist_ok=True)
img = cv2.imread(src, cv2.IMREAD_COLOR); H, W = img.shape[:2]
# nền = vùng gần trắng nối với mép ảnh
near = (img.min(axis=2) >= 238).astype(np.uint8)
ff = near.copy(); mask = np.zeros((H + 2, W + 2), np.uint8)
for x in range(0, W, 8):
    for y in (0, H - 1):
        if ff[y, x] == 1: cv2.floodFill(ff, mask, (x, y), 2)
for y in range(0, H, 8):
    for x in (0, W - 1):
        if ff[y, x] == 1: cv2.floodFill(ff, mask, (x, y), 2)
fg = (ff != 2).astype(np.uint8)
n, lab, stats, cent = cv2.connectedComponentsWithStats(cv2.dilate(fg, np.ones((9, 9), np.uint8)), 8)
boxes = {}
for i in range(1, n):
    x, y, w, h, area = stats[i]
    if area < 900: continue
    c = min(cols - 1, int(cent[i][0] / (W / cols))); r = min(rows - 1, int(cent[i][1] / (H / rows)))
    b = boxes.get((r, c)); x1, y1 = x + w, y + h
    boxes[(r, c)] = (x, y, x1, y1) if b is None else (min(b[0], x), min(b[1], y), max(b[2], x1), max(b[3], y1))
rgb = cv2.cvtColor(img, cv2.COLOR_BGR2RGB)
alpha = cv2.GaussianBlur(cv2.erode(fg * 255, np.ones((3, 3), np.uint8)), (0, 0), 0.7)
for idx, name in enumerate(names):
    if name == '-': continue
    r, c = divmod(idx, cols)
    if (r, c) not in boxes: print('THIEU o', r, c, name); continue
    x0, y0, x1, y1 = boxes[(r, c)]; x0 = max(0, x0); y0 = max(0, y0)
    a = alpha[y0:y1, x0:x1]; ys, xs = np.where(a > 16)
    crop = np.dstack([rgb[y0:y1, x0:x1], a])[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    # màu nền trắng dưới pixel trong suốt -> lấy màu viền (tránh viền trắng khi Unity lọc ảnh)
    im = Image.fromarray(crop, 'RGBA')
    wc, hc = (int(v) for v in name.rsplit('_', 1)[1].split('x'))
    fw, fh = wc * PX, hc * PX; s = min(fw * 0.90 / im.width, fh * 0.90 / im.height)
    im = im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)
    canvas = Image.new('RGBA', (fw, fh), (0, 0, 0, 0)); canvas.paste(im, ((fw - im.width) // 2, (fh - im.height) // 2))
    arr = np.array(canvas); t = arr[..., 3] == 0
    blur = cv2.blur(arr[..., :3].astype(np.float32) * (arr[..., 3:4] > 0), (9, 9)); wsum = cv2.blur((arr[..., 3] > 0).astype(np.float32), (9, 9))
    fill = (blur / np.maximum(wsum, 1e-3)[..., None]).clip(0, 255).astype(np.uint8)
    arr[..., :3][t] = np.where(wsum[t][:, None] > 0, fill[t], 90)
    Image.fromarray(arr, 'RGBA').save(os.path.join(out, name + '.png')); print(name, (fw, fh), 'fill %.0f%%' % (100 * im.width * im.height / (fw * fh)))
