# dim_grill.py src dst x0 y0 x1 y1 rad : inside rounded rect (inner rim of grill bed) turn glowing coals into unlit charcoal,
# keeping light grate bars and cocoa outline pixels.
import sys, numpy as np
from PIL import Image
im=Image.open(sys.argv[1]).convert('RGBA'); a=np.asarray(im).astype(np.float32)/255
x0,y0,x1,y1,rad=map(int,sys.argv[3:8])
H,W=a.shape[:2]; yy,xx=np.mgrid[0:H,0:W]
cx=np.clip(xx,x0+rad,x1-rad); cy=np.clip(yy,y0+rad,y1-rad)
bed=((xx-cx)**2+(yy-cy)**2<=rad*rad)&(xx>=x0)&(xx<=x1)&(yy>=y0)&(yy<=y1)
rgb=a[...,:3]; mx=rgb.max(-1); mn=rgb.min(-1); sat=(mx-mn)/(mx+1e-6); L=rgb@np.array([.3,.59,.11])
bar=(L>0.66)&(sat<0.28)
cocoa=np.linalg.norm(rgb-np.array([0x5a,0x40,0x38])/255,axis=-1)<float(sys.argv[8] if len(sys.argv)>8 else 0.12)
coal=bed&~bar&~cocoa
g=0.20+0.30*np.clip((L-0.3)/0.6,0,1)
out=a.copy()
out[...,0]=np.where(coal,g*1.06,rgb[...,0]); out[...,1]=np.where(coal,g*0.99,rgb[...,1]); out[...,2]=np.where(coal,g*0.96,rgb[...,2])
Image.fromarray((np.clip(out,0,1)*255).astype(np.uint8)).save(sys.argv[2]); print('coal px',coal.sum())
