# cutbox.py <sheet.png> <out.png> x0 y0 x1 y1 [pockets=0]: cắt một vùng của sheet nền trắng thành PNG trong suốt.
import sys, numpy as np
from PIL import Image
from scipy import ndimage
src,dst=sys.argv[1],sys.argv[2]; x0,y0,x1,y1=map(int,sys.argv[3:7]); pockets=len(sys.argv)>7 and sys.argv[7]=='1'
c=np.asarray(Image.open(src).convert('RGB')).astype(int)[y0:y1,x0:x1]; cs=c.sum(-1)
light=c.min(-1)>205; l,_=ndimage.label(light)
border=set(np.unique(np.concatenate([l[0],l[-1],l[:,0],l[:,-1]])))-{0}
ext=np.isin(l,list(border))
if pockets: ext|=(l>0)&(c.min(-1)>244)
alpha=np.full(cs.shape,255.0); alpha[ext]=(np.clip((748-cs)/60.0,0,1)*255)[ext]
# bỏ mảnh vụn nhỏ không dính vật chính
lab,n=ndimage.label(alpha>40)
if n>1:
    sizes=ndimage.sum(np.ones_like(lab),lab,range(1,n+1)); big=sizes.max()
    for i,s in enumerate(sizes):
        if s<big*0.01: alpha[lab==i+1]=0
a=alpha[...,None]/255.0; rgb=c.astype(float)
with np.errstate(divide='ignore',invalid='ignore'):
    un=np.where(a>0.02,(rgb-255*(1-a))/np.maximum(a,1e-3),rgb)
rgb=np.where(ext[...,None],np.clip(un,0,255),rgb)
im=Image.fromarray(np.dstack([rgb,alpha]).astype(np.uint8)); im=im.crop(im.getbbox()); im.save(dst); print(dst,im.size,'%.2f'%(im.width/im.height))
