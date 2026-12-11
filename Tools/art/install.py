"""install.py <staged.png> <rel path dưới Assets/_Game/Art/$ART_SUB>
Thay 1 sprite: sao lưu bản gốc MỘT lần vào _art_backup/<ART_SUB>_<ART_BACKUP_TAG>/<rel> (không ghi đè bản sao lưu đã có),
kiểm tra ảnh mới cùng kích thước ảnh cũ, rồi ghi đè file .png (RGBA). File .meta (GUID, import settings) giữ nguyên.
Env: ART_SUB=Ingame|UI (mặc định Ingame), ART_BACKUP_TAG (mặc định 2026-12-10)."""
import sys, os, shutil
from PIL import Image
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from _paths import ART, BACKUP
src, rel = sys.argv[1], sys.argv[2]
dst = os.path.join(ART, rel); bak = os.path.join(BACKUP, rel)
old = Image.open(dst); new = Image.open(src)
assert old.size == new.size, f'size mismatch {old.size} vs {new.size} for {rel}'
os.makedirs(os.path.dirname(bak), exist_ok=True)
if not os.path.exists(bak):
    shutil.copy2(dst, bak)
new.convert('RGBA').save(dst)
print('installed', rel, new.size)
