# holes.py img [y0=0] [thr=235] : make enclosed near-white regions (below y0) transparent (in-place)
import sys, numpy as np
from PIL import Image
from scipy import ndimage
p=sys.argv[1]; y0=int(sys.argv[2]) if len(sys.argv)>2 else 0; thr=int(sys.argv[3]) if len(sys.argv)>3 else 235
a=np.asarray(Image.open(p).convert('RGBA')).copy()
w=(a[...,:3].min(-1)>thr)&(a[...,3]>0); w[:y0]=False
lb,n=ndimage.label(w); c=0
for i in range(1,n+1):
    m=lb==i
    if m.sum()>200: a[ndimage.binary_dilation(m,iterations=1)&(a[...,:3].min(-1)>200),3]=0; c+=1
Image.fromarray(a).save(p); print('holes',c)
