"""decode_b64.py <file_chứa_base64> <dst.png>
Lấy chuỗi base64 dài nhất trong file (text thô hoặc JSON kết quả tool [{type,text}]) và ghi ra PNG.
Dùng khi ảnh ChatGPT được lấy bằng helper JS `__b64()` (xem neatpack_helpers.js)."""
import json, base64, re, sys
src, dst = sys.argv[1], sys.argv[2]
t = open(src, encoding='utf8').read()
try:
    d = json.loads(t); t = '\n'.join(x.get('text', '') for x in d) if isinstance(d, list) else t
except Exception:
    pass
s = max(re.findall(r'[A-Za-z0-9+/]{1000,}={0,2}', t), key=len)
b = base64.b64decode(s)
assert b[:8] == b'\x89PNG\r\n\x1a\n', b[:16]
open(dst, 'wb').write(b); print(dst, len(b))
