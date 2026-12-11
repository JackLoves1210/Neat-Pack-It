"""win_fit.py <src.png> <dst.png> [W=757] [H=730]
Ảnh thắng (8_anh_thang_that): phóng cho phủ kín W x H rồi cắt giữa (cover). Ghi thêm <dst>_prev.jpg nhỏ để xem."""
import sys
from PIL import Image
src, dst = sys.argv[1:3]
W = int(sys.argv[3]) if len(sys.argv) > 3 else 757
H = int(sys.argv[4]) if len(sys.argv) > 4 else 730
im = Image.open(src).convert('RGBA'); s = max(W / im.width, H / im.height)
im = im.resize((round(im.width * s), round(im.height * s)), Image.LANCZOS); x = (im.width - W) // 2; y = (im.height - H) // 2
im.crop((x, y, x + W, y + H)).save(dst)
im.convert('RGB').resize((im.width // 3, im.height // 3)).save(dst.rsplit('.', 1)[0] + '_prev.jpg')
