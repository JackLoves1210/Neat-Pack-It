# python Tools/inner.py <png> W H [seed_fx seed_fy] [tol]  -> bbox lòng hộp quanh điểm seed (tỉ lệ ảnh), cellPx, tâm lưới yup
import sys, numpy as np
from PIL import Image
from scipy import ndimage
f=sys.argv[1]; W,H=int(sys.argv[2]),int(sys.argv[3])
fx=float(sys.argv[4]) if len(sys.argv)>4 else .5; fy=float(sys.argv[5]) if len(sys.argv)>5 else .55
tol=float(sys.argv[6]) if len(sys.argv)>6 else 28
im=np.asarray(Image.open(f).convert('RGBA')).astype(float); h,w=im.shape[:2]
sx,sy=int(w*fx),int(h*fy); seed=np.median(im[sy-5:sy+5,sx-5:sx+5,:3].reshape(-1,3),0)
m=(np.abs(im[:,:,:3]-seed).max(2)<tol)&(im[:,:,3]>200)
lab,_=ndimage.label(m); r=lab==lab[sy,sx]
ys,xs=np.where(r); x0,x1,y0,y1=xs.min(),xs.max(),ys.min(),ys.max()
bw,bh=x1-x0+1,y1-y0+1; cell=min(bw/W,bh/H)
cx=(x0+x1)/2-w/2; cy=h/2-(y0+y1)/2
print(f"{f.split('/')[-1]} {w}x{h} inner x{x0}-{x1} y{y0}-{y1} ({bw}x{bh}) fill={r.sum()/(bw*bh):.2f} cellPx~{cell:.0f} grid({cx:.1f},{cy:.1f})")
