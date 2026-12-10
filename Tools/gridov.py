"""Phủ lưới 50/100 px lên ảnh khung để đo (out = ảnh xuất) + dò vị trí các mảnh _top/_bottom (chậm với ảnh lớn, dùng fastmatch.py).
Dùng: python Tools/gridov.py <khung.png> <out.png> [mảnh.png ...]"""
import sys
from PIL import Image, ImageDraw
import numpy as np
f,out=sys.argv[1],sys.argv[2]; tops=sys.argv[3:]
im=Image.open(f).convert('RGBA'); W,H=im.size
c=Image.new('RGBA',im.size,(60,60,60,255)); c.alpha_composite(im)
d=ImageDraw.Draw(c)
for x in range(0,W,50): d.line([(x,0),(x,H)],fill=(0,0,0,255) if x%100 else (255,0,0,255))
for y in range(0,H,50): d.line([(0,y),(W,y)],fill=(0,0,0,255) if y%100 else (255,0,0,255))
sc=min(1,900/max(W,H)); c.convert('RGB').resize((int(W*sc),int(H*sc))).save(out); print('size',W,H,'scale',sc)
a=np.array(im).astype(int)
for tf in tops:
    t=np.array(Image.open(tf).convert('RGBA')).astype(int); h,w=t.shape[:2]; m=t[...,3]>200; best=None
    for dy in range(0,H-h+1,3):
      for dx in range(0,W-w+1,3):
        dd=np.abs(a[dy:dy+h,dx:dx+w,:3]-t[...,:3])[m].mean()
        if best is None or dd<best[0]: best=(dd,dx,dy)
    _,bx,by=best
    for dy in range(max(0,by-3),min(H-h,by+3)+1):
      for dx in range(max(0,bx-3),min(W-w,bx+3)+1):
        dd=np.abs(a[dy:dy+h,dx:dx+w,:3]-t[...,:3])[m].mean()
        if dd<best[0]: best=(dd,dx,dy)
    dd,dx,dy=best
    print(tf,'err',round(dd,2),'dx,dy',dx,dy,'center(yup)',dx+w/2-W/2,H/2-(dy+h/2),'frontPx(vs bottom-center)',dx+w/2-W/2,(H-h)-dy)
