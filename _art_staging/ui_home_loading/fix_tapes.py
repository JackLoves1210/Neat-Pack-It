# Bỏ 2 băng washi ở góc trên trang (đè tiêu đề chương dài), dựng lại mép trên bằng mép dưới lật dọc,
# rồi dán lại băng nhỏ hơn, gần dọc, trên mép trái/phải bên dưới dải tiêu đề.
import sys, numpy as np
from PIL import Image
src, dst = sys.argv[1], sys.argv[2]
im = Image.open(src).convert('RGBA'); W, H = im.size
a = np.asarray(im).astype(np.int16)
TOP = 38                      # mép trên của trang (hàng có viền)
S = 230                       # chiều cao dải dựng lại
bot = np.asarray(im.crop((0, H - S, W, H))).astype(np.int16)[::-1]   # mép dưới lật dọc: viền ở hàng 0
new = a.copy()
new[:TOP] = 0
new[TOP:TOP + S] = bot
# hoà dải mới vào phần cũ ở 30 hàng cuối để không lộ đường nối
for i in range(30):
    t = i / 29
    y = TOP + S - 30 + i
    new[y] = (bot[S - 30 + i] * (1 - t) + a[y] * t).astype(np.int16)
# tách băng: pixel khác nhiều giữa ảnh gốc và bản dựng lại, chỉ trong 2 vùng băng
diff = np.abs(a - new)[..., :3].sum(-1) + np.abs(a[..., 3] - new[..., 3])
tapes = []
for x0, x1 in ((0, 230), (630, W)):
    m = np.zeros((H, W), bool); m[:140, x0:x1] = diff[:140, x0:x1] > 60
    ys, xs = np.nonzero(m)
    box = (xs.min(), ys.min(), xs.max() + 1, ys.max() + 1)
    t = a.copy().astype(np.uint8); t[..., 3] = np.where(m, a[..., 3], 0)
    tapes.append(Image.fromarray(t).crop(box))
out = Image.fromarray(np.clip(new, 0, 255).astype(np.uint8))
# băng gốc nằm nghiêng ~20°; giảm nghiêng, thu nhỏ, dán vắt qua mép trên ở 2 góc, cao hơn đỉnh chữ tiêu đề
import os
ANG = float(os.environ.get('ANG', '-12')); SC = float(os.environ.get('SC', '0.55')); CY = int(os.environ.get('CY', '26')); CX = int(os.environ.get('CX', '88'))
for tape, angle, cx in ((tapes[0], ANG, CX), (tapes[1], -ANG, W - CX)):
    t = tape.resize((int(tape.width * SC), int(tape.height * SC)), Image.LANCZOS).rotate(angle, expand=True, resample=Image.BICUBIC)
    bb = t.getbbox(); t = t.crop(bb)
    out.alpha_composite(t, (int(cx - t.width / 2), max(0, int(CY - t.height / 2))))
out.save(dst)
print('tapes', [t.size for t in tapes], 'pasted ok')
