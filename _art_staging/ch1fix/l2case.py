import numpy as np
from PIL import Image
from scipy import ndimage
a=np.asarray(Image.open('gpt_src/L2_case.png').convert('RGB')).astype(float)
H,W=a.shape[:2]
xL,xM,xR=149,644,1097; yT,yM,yB=197,647,1005; C=240
def axis_map(n,k0,k1,k2,c):
    # nguồn -> đích: [0,k0] giữ, [k0,k1]->2c, [k1,k2]->2c, [k2,n] giữ
    src=[0,k0,k1,k2,n]; dst=[0,k0,k0+2*c,k0+4*c,k0+4*c+(n-k2)]
    out=int(dst[-1]); t=np.arange(out)+0.5
    return np.interp(t,dst,src)-0.5, out
mx,Wn=axis_map(W,xL,xM,xR,C); my,Hn=axis_map(H,yT,yM,yB,C)
Y,X=np.meshgrid(my,mx,indexing='ij')
o=np.stack([ndimage.map_coordinates(a[...,i],[Y,X],order=1,mode='nearest') for i in range(3)],-1)
X0,X1,XM=xL,xL+4*C,xL+2*C; Y0,YM,Y1=yT,yT+2*C,yT+4*C
white=(o.min(-1)>238)
lab,_=ndimage.label(white); edge=set(np.unique(np.concatenate([lab[0],lab[-1],lab[:,0],lab[:,-1]])))-{0}
bg=np.isin(lab,list(edge))
al=np.where(bg,0,255).astype(float); al=ndimage.gaussian_filter(al,0.7); al[~ndimage.binary_dilation(bg,iterations=2)]=255
img=np.dstack([o,al]).clip(0,255).astype(np.uint8)
ys,xs=np.where(al>8); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1
img=img[y0:y1,x0:x1]; X0-=x0;X1-=x0;XM-=x0;Y0-=y0;YM-=y0;Y1-=y0
Image.fromarray(img).save('out/L2/valiconvit.png')
top=img[Y1:].copy()
Image.fromarray(top).save('out/L2/valiconvit_top.png')
h,w=img.shape[:2]
print('frame',w,h,'cell',C,'lower 4x2 x',X0,X1,'y',YM,Y1,'upper 2x2 x',XM,X1,'y',Y0,YM,'top',top.shape[1],top.shape[0])
print('floor bbox center',(X0+X1)/2,(Y0+Y1)/2,'img center',w/2,h/2)
