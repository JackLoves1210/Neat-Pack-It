"""cut_fit.py <src.png> <dst.png> <maxW> <maxH>: tách nền trắng (flood từ 4 góc), co mặt nạ 2 px, cắt sát, thu vừa khung."""
import sys
from PIL import Image, ImageDraw, ImageFilter
src, dst, mw, mh = sys.argv[1], sys.argv[2], int(sys.argv[3]), int(sys.argv[4])
im = Image.open(src).convert('RGB'); w, h = im.size
m = im.copy(); key = (255, 0, 255)
for p in [(0, 0), (w - 1, 0), (0, h - 1), (w - 1, h - 1), (w // 2, 0), (w // 2, h - 1), (0, h // 2), (w - 1, h // 2)]:
    if m.getpixel(p) != key: ImageDraw.floodfill(m, p, key, thresh=40)
alpha = m.point(lambda v: v).convert('RGB')
a = Image.new('L', (w, h), 255); px = m.load(); ap = a.load()
for y in range(h):
    for x in range(w):
        if px[x, y] == key: ap[x, y] = 0
a = a.filter(ImageFilter.MinFilter(5)).filter(ImageFilter.GaussianBlur(0.8))
out = im.convert('RGBA'); out.putalpha(a)
out = out.crop(a.point(lambda v: 255 if v > 16 else 0).getbbox())
s = min(mw / out.width, mh / out.height)
out = out.resize((round(out.width * s), round(out.height * s)), Image.LANCZOS)
out.save(dst); print(dst, out.size)
