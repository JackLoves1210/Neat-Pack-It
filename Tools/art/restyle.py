"""restyle.py <src.png> <dst.png> [k=6] [edge_lum=28] [smooth=2]
Đổi một ảnh art cũ sang style Neat Pack mà GIỮ NGUYÊN hình học (dùng cho khung chứa có vị trí ô cố định,
ví dụ hộp kẹo tròn L16): gom màu thành k mảng phẳng (k-means), làm dịu màu về tông pastel ấm,
vẽ viền nâu cacao ở mép alpha và ở ranh giới giữa các mảng có độ sáng khác nhau rõ.
Ví dụ: py -I Tools/art/restyle.py <Art>/.../2_khung_chua/hopkeo.png out/.../hopkeo.png 6"""
import sys, numpy as np
from PIL import Image, ImageFilter
from scipy import ndimage
from scipy.cluster.vq import kmeans2
src, dst = sys.argv[1:3]
k = int(sys.argv[3]) if len(sys.argv) > 3 else 6
elum = float(sys.argv[4]) if len(sys.argv) > 4 else 28
sm = int(sys.argv[5]) if len(sys.argv) > 5 else 2
im = Image.open(src).convert('RGBA')
rgb = np.array(im.convert('RGB').filter(ImageFilter.MedianFilter(2 * sm + 1))).astype(float)
al = np.array(im)[..., 3]
op = al > 40
np.random.seed(1)
cen, lab = kmeans2(rgb[op], k, minit='++', seed=1)
L = np.full(al.shape, -1); L[op] = lab
L = ndimage.median_filter(L, size=2 * sm + 3)
def soften(c):
    c = np.array(c, float); lum = c.mean()
    c = c * 0.72 + lum * 0.28           # bớt bão hoà
    c = c * 0.85 + 255 * 0.15           # sáng lên một chút
    warm = np.array([10, 4, -8.])       # ấm hơn
    return np.clip(c + warm, 0, 255)
pal = np.array([soften(c) for c in cen])
out = np.zeros(rgb.shape)
for i in range(k): out[L == i] = pal[i]
lumk = pal.mean(1)
# viền giữa các mảng
edge = np.zeros(al.shape, bool)
for dy, dx in ((0, 1), (1, 0)):
    a = L; b = np.roll(L, -1, axis=0) if dy else np.roll(L, -1, axis=1)
    m = (a >= 0) & (b >= 0) & (a != b)
    m &= np.abs(lumk[np.clip(a, 0, k - 1)] - lumk[np.clip(b, 0, k - 1)]) > elum
    edge |= m
edge = ndimage.binary_dilation(edge, iterations=1)
d = ndimage.distance_transform_edt(np.pad(op, 1))[1:-1, 1:-1]
cocoa = np.array([122, 82, 60.])
out[edge] = cocoa
out[(d < 5) & op] = cocoa
res = np.zeros((*al.shape, 4), np.uint8); res[..., :3] = np.clip(out, 0, 255); res[..., 3] = al
Image.fromarray(res).save(dst); print('restyled', dst, im.size, 'k', k)
