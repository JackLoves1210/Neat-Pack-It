# ink.py <src> <dst> [band=7] [thr=28]: đậm nét vali theo kiểu L1, GIỮ nguyên kích thước và hình (không đổi alpha).
# 1) viền ngoài: dải `band` px phía TRONG mép alpha -> nâu cacao; 2) nét trong (tối hơn nền quanh nó `thr`) -> kéo về nâu cacao.
import sys, numpy as np
from PIL import Image
from scipy import ndimage
src,dst=sys.argv[1],sys.argv[2]; band=int(sys.argv[3]) if len(sys.argv)>3 else 7; thr=float(sys.argv[4]) if len(sys.argv)>4 else 28
COCOA=np.array([94,48,26],float)
a=np.asarray(Image.open(src).convert('RGBA')).astype(float); rgb=a[...,:3]; al=a[...,3]
solid=al>128
inner=ndimage.binary_erosion(solid,iterations=band)
edge=solid&~inner
lum=rgb@[0.3,0.59,0.11]
med=ndimage.median_filter(lum,size=15)
dark=np.clip((med-lum-thr)/25,0,1)            # nét trong
dark=ndimage.grey_dilation(dark,size=(3,3))*solid
w=np.maximum(dark,edge.astype(float))[...,None]
# viền ngoài mềm theo alpha (khử răng cưa)
out=rgb*(1-w)+COCOA*w
Image.fromarray(np.dstack([out,al]).clip(0,255).astype(np.uint8)).save(dst)
