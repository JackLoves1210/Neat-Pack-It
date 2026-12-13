# cutfl.py <src> <out_prefix> : flood-fill white bg -> alpha, save each component (area>2000) as <prefix>_<i>.png sorted by row then col
import sys, numpy as np
from PIL import Image
from scipy import ndimage
a=np.asarray(Image.open(sys.argv[1]).convert('RGB')).astype(int)
wh=a.min(-1)>236; lab,_=ndimage.label(wh)
edge=set(np.unique(np.concatenate([lab[0],lab[-1],lab[:,0],lab[:,-1]])))-{0}
bg=np.isin(lab,list(edge))
fg=~bg; fg=ndimage.binary_closing(fg,iterations=2)
l2,n=ndimage.label(fg); objs=ndimage.find_objects(l2)
items=[(s,i+1) for i,s in enumerate(objs) if (l2[s]==i+1).sum()>2000]
H=a.shape[0]; items.sort(key=lambda t:(round((t[0][0].start+t[0][0].stop)/2/(H/3)), t[0][1].start))
soft=ndimage.gaussian_filter((~bg).astype(float),0.6)
for k,(s,i) in enumerate(items):
    m=ndimage.binary_fill_holes(l2==i) if len(sys.argv)<4 else (l2==i)
    al=np.where(m, np.maximum(soft,~bg), 0)
    al=np.where(m & ~bg,1.0,np.where(m,soft,0))
    rgba=np.dstack([a,(al*255).astype(int)])[s].clip(0,255).astype(np.uint8)
    Image.fromarray(rgba).save(f'{sys.argv[2]}_{k}.png'); print(k, s[1].start,s[0].start, rgba.shape[1],rgba.shape[0])
