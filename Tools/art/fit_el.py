"""fit_el.py <el.png> <dst.png> <W> <H> [mode=slice|fit|stretch] [margin=2]
slice  : cut out a middle strip (keeps caps/corners) until aspect matches, then resize to WxH-margin
fit    : keep aspect, centre inside WxH
stretch: resize to WxH-margin directly"""
import sys
import numpy as np
from PIL import Image

src, dst, W, H = sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4])
mode = sys.argv[5] if len(sys.argv) > 5 else 'slice'
margin = int(sys.argv[6]) if len(sys.argv) > 6 else 2
im = Image.open(src).convert('RGBA')
im = im.crop(im.getbbox())
tw, th = W - 2 * margin, H - 2 * margin
target = tw / th
a = np.asarray(im)
h, w = a.shape[:2]
if mode == 'slice':
    cur = w / h
    if cur > target * 1.03:          # too wide: remove a vertical middle strip
        nw = round(h * target)
        cut = w - nw
        x0 = (w - cut) // 2
        a = np.concatenate([a[:, :x0], a[:, x0 + cut:]], axis=1)
    elif cur < target / 1.03:        # too tall: remove a horizontal middle strip
        nh = round(w / target)
        cut = h - nh
        y0 = (h - cut) // 2
        a = np.concatenate([a[:y0], a[y0 + cut:]], axis=0)
    im = Image.fromarray(a, 'RGBA')
    mode = 'stretch'
c = Image.new('RGBA', (W, H), (0, 0, 0, 0))
if mode == 'stretch':
    r = im.resize((tw, th), Image.LANCZOS)
    c.paste(r, (margin, margin), r)
else:
    s = min(tw / im.width, th / im.height)
    r = im.resize((max(1, round(im.width * s)), max(1, round(im.height * s))), Image.LANCZOS)
    c.paste(r, ((W - r.width) // 2, (H - r.height) // 2), r)
c.save(dst)
print('fit', dst, (W, H), mode)
