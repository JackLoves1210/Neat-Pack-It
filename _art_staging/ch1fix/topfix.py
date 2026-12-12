# topfix.py <frame_old> <top_old> <frame_inked> <top_out>
# _top là phần trước cắt ra từ khung. Tìm vị trí của _top trong khung cũ (khớp màu), rồi lấy màu từ khung ĐÃ đậm nét
# ở đúng chỗ đó, giữ alpha của _top -> mép cắt trùng khung, không có nét nâu thừa.
import sys, numpy as np
from PIL import Image
fo,to,fi,out=sys.argv[1:5]
F=np.asarray(Image.open(fo).convert('RGBA')).astype(float); T=np.asarray(Image.open(to).convert('RGBA')).astype(float)
FI=np.asarray(Image.open(fi).convert('RGBA')).astype(float)
th,tw=T.shape[:2]; fh,fw=F.shape[:2]
m=T[...,3]>250
ys,xs=np.where(m); idx=np.random.default_rng(0).choice(len(ys),min(4000,len(ys)),replace=False); ys,xs=ys[idx],xs[idx]
tv=T[ys,xs,:3]
best=None
for oy in range(0,fh-th+1):
    for ox in range(0,fw-tw+1,1):
        d=np.abs(F[ys+oy,xs+ox,:3]-tv).mean()
        if best is None or d<best[0]: best=(d,ox,oy)
d,ox,oy=best; print('offset',ox,oy,'diff %.2f'%d)
rgb=FI[oy:oy+th,ox:ox+tw,:3]
Image.fromarray(np.dstack([rgb,T[...,3]]).astype(np.uint8)).save(out)
