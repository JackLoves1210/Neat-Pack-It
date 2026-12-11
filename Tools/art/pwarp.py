"""pwarp.py <src> <dst> W H "<x knots>" "<y knots>"
Kéo giãn từng đoạn (piecewise-linear, tách 2 trục) ảnh khung chứa mới lên canvas W x H của khung gốc,
để lòng hộp / vách ngăn rơi đúng chỗ lưới ô của LayoutOverride. Knot "s:d" = pixel s của ảnh nguồn -> pixel d của canvas.
Ví dụ (vali L4): pwarp.py cut/L4box/e00.png cut/L4box/warp.png 953 1041 "0:0,110:88,593:470,991:868,1102:953" "0:0,129:62,570:440,896:800,1201:1041"
Sau đó chạy box_fit.py ... --nocrop --scale 1 để cắt _top/overlay và xem preview lưới."""
import sys, numpy as np
from PIL import Image
src,dst,W,H,xk,yk=sys.argv[1:7]; W,H=int(W),int(H)
a=np.asarray(Image.open(src).convert('RGBA')).astype(np.float32)
def kn(s): p=[tuple(map(float,t.split(':'))) for t in s.split(',')]; return np.array([q[0] for q in p]),np.array([q[1] for q in p])
xs,xd=kn(xk); ys,yd=kn(yk)
# premultiply
a[...,:3]*=a[...,3:]/255
def remap(arr,axis,s,d,n):
    out_idx=np.arange(n)+0.5
    srcpos=np.interp(out_idx,d,s)-0.5
    # supersample by averaging 4 sub-samples for downscale smoothness
    sub=np.stack([np.interp(out_idx+o,d,s)-0.5 for o in (-0.375,-0.125,0.125,0.375)])
    res=0
    L=arr.shape[axis]
    for o,sp in zip((-0.375,-0.125,0.125,0.375),sub):
        sp=np.clip(sp,0,L-1); i0=np.floor(sp).astype(int); i1=np.minimum(i0+1,L-1); f=(sp-i0)
        A0=np.take(arr,i0,axis=axis); A1=np.take(arr,i1,axis=axis)
        shp=[1]*arr.ndim; shp[axis]=n; f=f.reshape(shp)
        v=A0*(1-f)+A1*f
        # zero outside source range
        valid=((out_idx+o>=d.min())&(out_idx+o<=d.max())).reshape(shp)
        res=res+v*valid
    return res/4
b=remap(a,1,xs,xd,W); b=remap(b,0,ys,yd,H)
al=np.clip(b[...,3],0,255); rgb=np.where(al[...,None]>0,b[...,:3]*255/np.maximum(al[...,None],1e-3),0)
Image.fromarray(np.dstack([np.clip(rgb,0,255),al]).astype(np.uint8),'RGBA').save(dst)
