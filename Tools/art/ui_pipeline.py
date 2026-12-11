"""Neat Pack UI pipeline: remove white background, fit into a target canvas.

usage:
  py -I ui_pipeline.py cut  <src.png> <dst.png> [bbox x0,y0,x1,y1]
  py -I ui_pipeline.py fit  <src_rgba.png> <dst.png> <W> <H> [margin_px]
"""
import sys
import numpy as np
from PIL import Image
from scipy import ndimage


def cut(src, dst, bbox=None):
    im = Image.open(src).convert('RGB')
    if bbox:
        im = im.crop(bbox)
    a = np.asarray(im).astype(np.int16)
    mn = a.min(axis=2)
    sat = a.max(axis=2) - mn
    whiteish = (mn >= 232) & (sat <= 14)          # background + anti-alias halo
    lbl, n = ndimage.label(whiteish)
    edge = set(np.unique(np.concatenate([lbl[0], lbl[-1], lbl[:, 0], lbl[:, -1]]))) - {0}
    bg = np.isin(lbl, list(edge))
    # enclosed pure-white pockets (gaps between letters), not cream highlights
    sizes = ndimage.sum(np.ones_like(lbl), lbl, index=np.arange(1, n + 1))
    for i, s in enumerate(sizes, start=1):
        if i in edge or s < 150:
            continue
        reg = lbl == i
        if a[reg].min(axis=1).mean() >= 248:
            bg |= reg
    fg = ~bg
    fg = ndimage.binary_opening(fg, iterations=1)
    # keep components that are reasonably large (drop specks)
    l2, n2 = ndimage.label(fg)
    if n2:
        s2 = ndimage.sum(np.ones_like(l2), l2, index=np.arange(1, n2 + 1))
        keep = np.isin(l2, [i + 1 for i, s in enumerate(s2) if s >= 400])
        fg &= keep
    # soft alpha on the boundary: shrink 1px, feather from whiteness
    core = ndimage.binary_erosion(fg, iterations=1)
    ring = fg & ~core
    alpha = np.where(core, 255, 0).astype(np.float32)
    w = np.clip((255 - mn[ring]) / (255 - 200), 0, 1)
    alpha[ring] = w * 255
    rgba = np.dstack([np.asarray(im), alpha.astype(np.uint8)])
    out = Image.fromarray(rgba, 'RGBA')
    out = out.crop(out.getbbox())
    out.save(dst)
    print('cut', dst, out.size, 'components', n2)


def fit(src, dst, W, H, margin=0):
    im = Image.open(src).convert('RGBA')
    im = im.crop(im.getbbox())
    s = min((W - 2 * margin) / im.width, (H - 2 * margin) / im.height)
    nw, nh = max(1, round(im.width * s)), max(1, round(im.height * s))
    im = im.resize((nw, nh), Image.LANCZOS)
    c = Image.new('RGBA', (W, H), (0, 0, 0, 0))
    c.paste(im, ((W - nw) // 2, (H - nh) // 2), im)
    c.save(dst)
    print('fit', dst, (W, H), 'art', (nw, nh))


if __name__ == '__main__':
    cmd = sys.argv[1]
    if cmd == 'cut':
        bb = tuple(int(v) for v in sys.argv[4].split(',')) if len(sys.argv) > 4 else None
        cut(sys.argv[2], sys.argv[3], bb)
    elif cmd == 'fit':
        fit(sys.argv[2], sys.argv[3], int(sys.argv[4]), int(sys.argv[5]),
            int(sys.argv[6]) if len(sys.argv) > 6 else 0)


def cover(src, dst, W, H, mode='RGBA'):
    im = Image.open(src).convert('RGB')
    s = max(W / im.width, H / im.height)
    im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS)
    x, y = (im.width - W) // 2, (im.height - H) // 2
    im.crop((x, y, x + W, y + H)).convert(mode).save(dst)
    print('cover', dst, (W, H))


def preview(src, dst, maxside=512, bg=(70, 110, 80)):
    im = Image.open(src).convert('RGBA')
    im.thumbnail((maxside, maxside))
    c = Image.new('RGBA', im.size, bg + (255,)); c.alpha_composite(im); c.convert('RGB').save(dst)


if __name__ == '__main__' and sys.argv[1] in ('cover', 'preview'):
    if sys.argv[1] == 'cover':
        cover(sys.argv[2], sys.argv[3], int(sys.argv[4]), int(sys.argv[5]))
    else:
        preview(sys.argv[2], sys.argv[3], int(sys.argv[4]) if len(sys.argv) > 4 else 512)
