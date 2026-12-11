# noeye.py img [x0 x1 y0 y1 as fractions] : erase small dark blobs (eyes) in region, fill with ring median colour. In-place.
import sys, numpy as np
from PIL import Image
from scipy import ndimage
p=sys.argv[1]; fx0,fx1,fy0,fy1=map(float,sys.argv[2:6]) if len(sys.argv)>5 else (0,0.3,0.2,0.7)
im=Image.open(p).convert('RGBA'); a=np.asarray(im).copy(); H,W=a.shape[:2]
L=a[...,:3].astype(float)@[.3,.59,.11]/255
reg=np.zeros((H,W),bool); reg[int(fy0*H):int(fy1*H),int(fx0*W):int(fx1*W)]=True
dark=(L<0.45)&(a[...,3]>200)&reg
lb,n=ndimage.label(dark); cnt=0
for i in range(1,n+1):
    m=lb==i; s=m.sum()
    if s>0.006*H*W or s<6: continue
    ys,xs=np.where(m); h=np.ptp(ys)+1; w=np.ptp(xs)+1
    if max(h,w)>2.2*min(h,w): continue   # elongated -> outline/gill line, keep
    big=ndimage.binary_dilation(m,iterations=4); ring=ndimage.binary_dilation(big,iterations=3)&~big&(a[...,3]>200)&(L>0.45)
    if ring.sum()<5: continue
    col=np.median(a[ring][:,:3],axis=0)
    a[big&(a[...,3]>200),:3]=col; cnt+=1
Image.fromarray(a).save(p); print(p,'erased',cnt)
