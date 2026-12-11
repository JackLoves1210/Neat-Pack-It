"""wedge_tray.py <orig_tray.png> <fill.png> <dst.png> [rim_px=auto]
Vẽ lại khay có hình bất kỳ (khay nan quạt L16) theo style Neat Pack mà GIỮ NGUYÊN hình bao alpha của bản gốc:
viền nâu cacao, vành kem, lòng khay lấp bằng ảnh nhân (fill.png, cover + cắt theo lòng), bóng nhẹ ở mép trong.
Ví dụ: py -I Tools/art/wedge_tray.py <Art>/.../7_mon_hoan_thanh/nhieukeohinhmiengcam_2x2.png cut/L16fill/f2.png out/.../nhieukeohinhmiengcam_2x2.png"""
import sys, numpy as np
from PIL import Image
from scipy import ndimage
src, fill_p, dst = sys.argv[1:4]
o = Image.open(src).convert('RGBA'); W, H = o.size
al = np.array(o)[..., 3] > 60
al = ndimage.binary_fill_holes(ndimage.binary_opening(al, iterations=4))
d = ndimage.distance_transform_edt(np.pad(al, 1))[1:-1, 1:-1]   # mép canvas cũng là mép khay
rim = float(sys.argv[4]) if len(sys.argv) > 4 else max(8.0, min(W, H) * 0.06)
inner = d > rim
f = Image.open(fill_p).convert('RGB')
ys, xs = np.nonzero(inner); bw, bh = xs.max() - xs.min() + 1, ys.max() - ys.min() + 1
s = max(bw / f.width, bh / f.height) * 1.02
f = f.resize((max(1, round(f.width * s)), max(1, round(f.height * s))), Image.LANCZOS)
fa = np.zeros((H, W, 3)); x0 = xs.min() + (bw - f.width) // 2; y0 = ys.min() + (bh - f.height) // 2
fl = np.array(f).astype(float)
sx0, sy0 = max(0, -x0), max(0, -y0); dx0, dy0 = max(0, x0), max(0, y0)
w = min(W - dx0, f.width - sx0); h = min(H - dy0, f.height - sy0)
fa[dy0:dy0 + h, dx0:dx0 + w] = fl[sy0:sy0 + h, sx0:sx0 + w]
cocoa = np.array([122, 82, 60.]); cream = np.array([246, 232, 210.]); creamd = np.array([226, 204, 176.])
col = np.where((d < rim * 0.55)[..., None], cream, creamd)          # vành: mặt trên sáng, thành trong tối hơn
col = np.where(inner[..., None], fa, col)
di = ndimage.distance_transform_edt(inner)
sh = np.clip(1 - di / (rim * 0.5), 0, 1)[..., None] * 0.25 * inner[..., None]
col = col * (1 - sh)
col = np.where(((d < 4.5) | (np.abs(d - rim) < 1.8))[..., None], cocoa, col)
out = np.zeros((H, W, 4), np.uint8); out[..., :3] = np.clip(col, 0, 255)
out[..., 3] = (np.clip(d, 0, 1.5) / 1.5 * 255).astype(np.uint8)
Image.fromarray(out).save(dst); print('wedge', dst, (W, H), 'rim', round(rim, 1))
