# l1gpt.py <src> <outdir>: căn bản ChatGPT tô lại về đúng hình học của L1_case2 rồi dựng valivintage (1415x1001, đáy x102..1316 y122..729) + _top.
import sys, numpy as np
from PIL import Image
from scipy import ndimage
src,od=sys.argv[1],sys.argv[2]
def bbox(a):
    m=a.min(-1)<235; m=ndimage.binary_opening(m,iterations=2)
    ys,xs=np.where(m); return xs.min(),ys.min(),xs.max()+1,ys.max()+1
ref=np.asarray(Image.open('gpt_src/L1_case2.png').convert('RGB'))
s=Image.open(src).convert('RGB'); s=s.resize(ref.shape[1::-1],Image.LANCZOS) if s.size!=ref.shape[1::-1] else s
a=np.asarray(s)
rb=bbox(ref); sb=bbox(a); print('ref bbox',rb,'src bbox',sb)
crop=s.crop(sb).resize((rb[2]-rb[0],rb[3]-rb[1]),Image.LANCZOS)
c=Image.new('RGB',s.size,'white'); c.paste(crop,rb[:2]); a=np.asarray(c).astype(float)
F0,F1,X0,X1=192,690,162,1376
add=(X1-X0)//2-(F1-F0); s0,s1=220,640
band=Image.fromarray(a[s0:s1].astype(np.uint8)).resize((a.shape[1],s1-s0+add),Image.LANCZOS)
a=np.concatenate([a[:s0],np.asarray(band).astype(float),a[s1:]],0); F1+=add
white=(a.min(-1)>238); lab,_=ndimage.label(white)
edge=set(np.unique(np.concatenate([lab[0],lab[-1],lab[:,0],lab[:,-1]])))-{0}
bg=np.isin(lab,list(edge))
al=np.where(bg,0,255).astype(float); al=ndimage.gaussian_filter(al,0.7); al[~ndimage.binary_dilation(bg,iterations=2)]=255
img=np.dstack([a,al]).clip(0,255).astype(np.uint8)
y0,x0=70,60
img=img[y0:y0+1001,x0:x0+1415]; F0-=y0;F1-=y0;X0-=x0;X1-=x0
Image.fromarray(img).save(od+'/valivintage.png')
top=img.copy(); T0=F1-70
m=np.zeros(top.shape[:2],bool); m[T0:]=True; m[:F1+1,X0:X1]=False
top[...,3]=np.where(m,top[...,3],0); top=top[T0:]
Image.fromarray(top).save(od+'/valivintage_top.png')
print('frame',img.shape[1],img.shape[0],'floor',X0,X1,F0,F1,'top',top.shape[1],top.shape[0])
