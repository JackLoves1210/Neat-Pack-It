"""bg_fit.py <src> <dst> W H : scale src to height H (or cover if wider), centre it, mirror-pad the sides to W.
The game scales level backgrounds to cover 10.8 x 24 units, so only the central part shows; side padding is off-screen."""
import sys
from PIL import Image, ImageOps
src, dst, W, H = sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4])
im = Image.open(src).convert('RGBA')
s = H / im.height
if im.width * s > W:
    s = max(W / im.width, H / im.height)
r = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
out = Image.new('RGBA', (W, H))
x0 = (W - r.width) // 2; y0 = (H - r.height) // 2
out.paste(r, (x0, y0))
if x0 > 0:
    m = ImageOps.mirror(r)
    out.paste(m.crop((m.width - x0, 0, m.width, r.height)), (0, y0))
    rest = W - x0 - r.width
    out.paste(m.crop((0, 0, rest, r.height)), (x0 + r.width, y0))
out.save(dst)
# preview of the on-screen region (9:16 centre, height = 80% of bg)
vh = round(H * 19.2 / 24); vw = round(vh * 10.8 / 19.2)
vw = min(vw, W)
p = out.crop(((W - vw) // 2, (H - vh) // 2, (W + vw) // 2, (H + vh) // 2)).convert('RGB'); p.thumbnail((400, 700))
p.save(dst.replace('.png', '_screen.jpg'))
print('bg', (W, H), 'content', r.size)
