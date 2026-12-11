# gridsplit.py sheet outdir cols rows : cut each grid cell, remove border-connected white, crop to bbox
import sys, os, numpy as np
from PIL import Image
from scipy import ndimage
src,out,C,R=sys.argv[1],sys.argv[2],int(sys.argv[3]),int(sys.argv[4]); os.makedirs(out,exist_ok=True)
im=np.asarray(Image.open(src).convert('RGB')).astype(int); H,W=im.shape[:2]; k=0
for r in range(R):
  for c in range(C):
    sub=im[r*H//R:(r+1)*H//R, c*W//C:(c+1)*W//C]
    wh=sub.min(-1)>232
    lb,_=ndimage.label(wh); edge=set(np.unique(np.r_[lb[0],lb[-1],lb[:,0],lb[:,-1]]))-{0}
    bg=np.isin(lb,list(edge))
    fg=~bg; fl,n=ndimage.label(fg)
    if n==0: continue
    sz=ndimage.sum(fg,fl,range(1,n+1)); mx=sz.max(); bord=set(np.unique(np.r_[fl[0],fl[-1],fl[:,0],fl[:,-1]]))-{0}
    keep=np.isin(fl,[i+1 for i,s in enumerate(sz) if s>400 and not ((i+1) in bord and s<0.3*mx)])
    if keep.sum()<2000: continue
    a=(keep*255).astype(np.uint8); a=np.asarray(Image.fromarray(a).filter(__import__('PIL.ImageFilter',fromlist=['x']).MinFilter(3)))
    rgba=np.dstack([sub.astype(np.uint8),a]); ys,xs=np.nonzero(a)
    Image.fromarray(rgba[ys.min():ys.max()+1, xs.min():xs.max()+1]).save(f'{out}/e{k:02d}.png'); print(k,xs.max()-xs.min(),ys.max()-ys.min()); k+=1
