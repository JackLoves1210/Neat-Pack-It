"""Cut item (3) tray from an edited L19 sprite sheet, lengthen like khaydungthenhodong, frame 600x200, compare slots."""
import sys; from PIL import Image, ImageFilter; import numpy as np
from scipy import ndimage as ndi
src,dst,ref=sys.argv[1:4]
im=np.array(Image.open(src).convert('RGB')).astype(int)
bgc=(im.min(2)>238)&(im.max(2)-im.min(2)<12)
lab,_=ndi.label(bgc); border=set(np.unique(np.r_[lab[0],lab[-1],lab[:,0],lab[:,-1]]))-{0}
fg=ndi.binary_opening(~np.isin(lab,list(border)),iterations=1)
L,_=ndi.label(ndi.binary_dilation(fg,iterations=6)); i=L[290,850]
sl=ndi.find_objects(L)[i-1]
alpha=np.array(Image.fromarray((fg*255).astype(np.uint8)).filter(ImageFilter.GaussianBlur(0.7)))
a=np.dstack([im.astype(np.uint8),alpha])[sl].copy(); a[L[sl]!=i,3]=0
h,w=a.shape[:2]; print('cut',sl[1].start,sl[0].start,w,h)
band=a[int(h*.3):int(h*.7)].astype(int); s=band[...,:3].sum(2)
p=(s.min(0)>500)&(band[...,:3].std(0).max(1)<10)&(band[...,3].min(0)>200)
runs=[];st=None
for x in range(w):
    if p[x] and st is None: st=x
    if not p[x] and st is not None: runs.append((st,x-1)); st=None
runs=[r for r in runs if r[1]-r[0]>=3]; print('plain',runs)
inner=[min(runs,key=lambda r:abs((r[0]+r[1])/2-t)) for t in (157,281)]
add=round(h*584/184)-w; per=[add//2,add-add//2]; cols=[];prev=0
for (s0,e0),q in zip(inner,per):
    mid=(s0+e0)//2; cols+=[a[:,prev:mid],np.repeat(a[:,mid:mid+1],q,1)]; prev=mid
cols.append(a[:,prev:]); b=Image.fromarray(np.concatenate(cols,1))
m=8; k=min((600-2*m)/b.width,(200-2*m)/b.height); r=b.resize((round(b.width*k),round(b.height*k)),Image.LANCZOS)
f=Image.new('RGBA',(600,200),(0,0,0,0)); f.alpha_composite(r,((600-r.width)//2,(200-r.height)//2)); f.save(dst)
def outl(x):
    x=np.array(x); hh=x.shape[0]; s=x[int(hh*.45):int(hh*.55),:,:3].astype(int).sum(2).min(0); d=np.where(s<350)[0]
    o=[];st=pr=d[0]
    for v in d[1:]:
        if v>pr+3: o.append((int(st),int(pr))); st=v
        pr=v
    o.append((int(st),int(pr))); return o
print('new',outl(f)); print('ref',outl(Image.open(ref)))
R=np.array(Image.open(ref)).astype(int); F=np.array(f).astype(int)
print('alpha diff',np.abs(R[...,3]-F[...,3]).mean())
