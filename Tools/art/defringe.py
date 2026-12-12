"""defringe.py <src.png> <dst.png> [erode=1] [iters=12]
Dọn viền trắng/sáng ở mép alpha của khung chứa đã tách nền (giữ nguyên kích thước ảnh):
 1. Bỏ alpha yếu (<40) và co mặt nạ `erode` px: lớp pixel ngoài cùng thường lẫn nền trắng.
 2. Bóc lặp các pixel mép SÁNG và NHẠT MÀU (trắng/kem sót của nền hoặc lớp lót): sáng > 150 và bão hoà < 0.35,
    hoặc sáng hơn hẳn (> +45) pixel đục phía trong. Viền nâu, mảng da nâu, kim loại vàng (bão hoà cao) được giữ.
 3. Pixel mép bán trong suốt: lấy màu của hàng xóm đục và tối nhất (khử lem sáng).
 4. Alpha bleed (hàm bleed của skill flower-art, process_asset.py): xoá RGB của pixel trong suốt rồi loang màu mép ra,
    để Unity lọc bilinear không kéo màu trắng ẩn dưới alpha 0 vào mép sprite."""
import sys, os, numpy as np
from PIL import Image
sys.path.insert(0, r'D:\Claude_Artis\skills\flower-art\scripts')
from process_asset import bleed
src, dst = sys.argv[1], sys.argv[2]
erode = int(sys.argv[3]) if len(sys.argv) > 3 else 1
iters = int(sys.argv[4]) if len(sys.argv) > 4 else 12
a = np.asarray(Image.open(src).convert('RGBA')).astype(np.float32).copy()
def nb(mask, fill):
    p = np.pad(mask, 1, constant_values=fill)
    return [p[:-2, 1:-1], p[2:, 1:-1], p[1:-1, :-2], p[1:-1, 2:], p[:-2, :-2], p[:-2, 2:], p[2:, :-2], p[2:, 2:]]
def near_clear(al):
    out = np.zeros(al.shape, bool)
    for m in nb(al <= 0, True): out |= m
    return out
a[a[..., 3] < 40, 3] = 0
for _ in range(erode): a[(a[..., 3] > 0) & near_clear(a[..., 3]), 3] = 0
rgb = a[..., :3]; lum = 0.299 * rgb[..., 0] + 0.587 * rgb[..., 1] + 0.114 * rgb[..., 2]
mx = rgb.max(axis=2); sat = (mx - rgb.min(axis=2)) / np.maximum(mx, 1)
removed = 0
for _ in range(iters):
    solid = a[..., 3] > 0; edge = solid & near_clear(a[..., 3])
    inner = solid & ~edge
    # độ sáng thấp nhất của hàng xóm phía trong
    lp = np.pad(np.where(inner, lum, 999.0), 1, constant_values=999.0)
    mn = np.minimum.reduce([lp[:-2, 1:-1], lp[2:, 1:-1], lp[1:-1, :-2], lp[1:-1, 2:], lp[:-2, :-2], lp[:-2, 2:], lp[2:, :-2], lp[2:, 2:]])
    m = edge & (((lum > 150) & (sat < 0.35)) | ((mn < 999) & (lum > mn + 45) & (sat < 0.45)))
    if not m.any(): break
    removed += int(m.sum()); a[m, 3] = 0
edge = (a[..., 3] > 0) & (a[..., 3] < 250) & near_clear(a[..., 3])
ys, xs = np.nonzero(edge); h, w = a.shape[:2]
for y, x in zip(ys, xs):
    y0, y1, x0, x1 = max(0, y - 2), min(h, y + 3), max(0, x - 2), min(w, x + 3)
    blk = a[y0:y1, x0:x1]; sc = blk[..., 3] - 0.5 * (0.299 * blk[..., 0] + 0.587 * blk[..., 1] + 0.114 * blk[..., 2])
    a[y, x, :3] = blk[np.unravel_index(np.argmax(sc), sc.shape)][:3]
a[a[..., 3] == 0, :3] = 0
im = bleed(Image.fromarray(a.astype(np.uint8), 'RGBA').copy(), passes=4)
im.save(dst); print(os.path.basename(dst), im.size, 'peeled', removed, 'recoloured', len(ys))
