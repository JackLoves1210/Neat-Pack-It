# Tìm frontPx cho lớp _top: dò vị trí (dx, dy) mà ảnh _top khớp nhất với phần đáy ảnh khung.
import sys; sys.stdout.reconfigure(encoding="utf-8")
#   py Tools/frontfit.py <khung.png> <khung_top.png>  -> in "frontPx (dx, dy)" (y lên, theo cách PuzzleBoardView căn đáy-giữa bằng sprite.bounds)
import sys
import numpy as np
from PIL import Image
c = np.asarray(Image.open(sys.argv[1]).convert('RGBA')).astype(np.float32)
t = np.asarray(Image.open(sys.argv[2]).convert('RGBA')).astype(np.float32)
H, W = c.shape[:2]; h, w = t.shape[:2]
m = t[..., 3] > 200
best = None
x0 = (W - w) // 2
for dy in range(0, min(H - h, 300)):
    y = H - h - dy
    for dx in range(-12, 13):
        x = x0 + dx
        if x < 0 or x + w > W: continue
        patch = c[y:y + h, x:x + w, :3]
        d = np.abs(patch - t[..., :3])[m].mean()
        if best is None or d < best[0]: best = (d, dx, dy)
# Game đặt lớp trước theo sprite.bounds (Unity cắt viền trong suốt), nên quy đổi sang hệ đó.
def trim_h(a):
    rows = np.where(a[..., 3].max(axis=1) > 0)[0]
    return rows[-1] - rows[0] + 1
hc, hf = trim_h(c), trim_h(t)
fy = (-H / 2 + best[2] + h / 2) - (-hc / 2 + hf / 2)
print(f'frontPx ({best[1]}, {fy:.0f})  diff {best[0]:.1f}  (dy={best[2]}, H {H}->{hc}, top {h}->{hf})')
