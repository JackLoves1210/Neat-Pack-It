"""interior.py <img> [seed_x seed_y] : flood-fill interior lining from seed (default centre) and print bbox."""
import sys, numpy as np
from PIL import Image
from scipy import ndimage
im=np.asarray(Image.open(sys.argv[1]).convert('RGBA')).astype(int)
h,w=im.shape[:2]
sx,sy=(int(sys.argv[2]),int(sys.argv[3])) if len(sys.argv)>3 else (w//2,h//2)
c=im[sy,sx,:3]
m=(np.abs(im[:,:,:3]-c).max(axis=2)<int(sys.argv[4]) if len(sys.argv)>4 else np.abs(im[:,:,:3]-c).max(axis=2)<45)&(im[:,:,3]>200)
lab,_=ndimage.label(m); r=lab==lab[sy,sx]
r=ndimage.binary_fill_holes(r)
ys,xs=np.nonzero(r); print(sys.argv[1].split('/')[-1],'size',(w,h),'seed col',tuple(c),'interior x',xs.min(),xs.max(),'y',ys.min(),ys.max(),'frac',r.mean().round(3))
