"""Dò vị trí mảnh _top/_bottom trên ảnh khung (thô 1/4 rồi tinh). In center(yup) và frontPx (so với căn đáy-giữa) theo pixel.
Dùng: python Tools/fastmatch.py <khung.png> <mảnh.png> ..."""
import sys
from PIL import Image
import numpy as np
f=sys.argv[1]; im=Image.open(f).convert('RGBA'); W,H=im.size
for tf in sys.argv[2:]:
    t=Image.open(tf).convert('RGBA'); w,h=t.size
    best=None
    for s in (4,):
        A=np.array(im.resize((W//s,H//s))).astype(int); T=np.array(t.resize((w//s,h//s))).astype(int); m=T[...,3]>200
        hh,ww=T.shape[:2]
        for dy in range(0,A.shape[0]-hh+1):
            for dx in range(0,A.shape[1]-ww+1):
                d=np.abs(A[dy:dy+hh,dx:dx+ww,:3]-T[...,:3])[m].mean()
                if best is None or d<best[0]: best=(d,dx*s,dy*s)
    a=np.array(im).astype(int); T=np.array(t).astype(int); m=T[...,3]>200; _,bx,by=best; best=None
    for dy in range(max(0,by-5),min(H-h,by+5)+1):
        for dx in range(max(0,bx-5),min(W-w,bx+5)+1):
            d=np.abs(a[dy:dy+h,dx:dx+w,:3]-T[...,:3])[m].mean()
            if best is None or d<best[0]: best=(d,dx,dy)
    d,dx,dy=best
    print(tf.split('/')[-1],'err',round(d,1),'center(yup)',dx+w/2-W/2,H/2-(dy+h/2),'frontPx',dx+w/2-W/2,(H-h)-dy)
