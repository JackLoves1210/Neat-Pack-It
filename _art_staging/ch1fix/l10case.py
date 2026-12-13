import numpy as np
from PIL import Image
from scipy import ndimage
a=np.asarray(Image.open('gpt_src/L10_box.png').convert('RGB')).astype(float)
H,W=a.shape[:2]; C=140
xs=[0,227,507,547,823,865,1022,W]; xd=[0,227,507,547,827,867,1007,1007+(W-1022)]
yl_s=[0,299,551,588,991,H]; yl_d=[0,299,579,619,1039,1039+(H-991)]
yr_s=[0,302,818,851,991,H]; yr_d=[0,299,859,899,1039,1039+(H-991)]
Wn,Hn=int(xd[-1]),int(yl_d[-1])
X=np.interp(np.arange(Wn)+0.5,xd,xs)-0.5
YL=np.interp(np.arange(Hn)+0.5,yl_d,yl_s)-0.5; YR=np.interp(np.arange(Hn)+0.5,yr_d,yr_s)-0.5
t=np.clip((np.arange(Wn)-827)/40,0,1)
Y=YL[:,None]*(1-t[None,:])+YR[:,None]*t[None,:]
Xg=np.broadcast_to(X[None,:],Y.shape)
o=np.stack([ndimage.map_coordinates(a[...,i],[Y,Xg],order=1,mode='nearest') for i in range(3)],-1)
rects={'Grid_3':(227,507,299,579),'Grid_4':(547,827,299,579),'Grid_1':(227,507,619,1039),'Grid_2':(547,827,619,1039),'Grid_5':(867,1007,299,859),'star':(867,1007,899,1039)}
yy,xx=np.mgrid[0:Hn,0:Wn]
floor=np.zeros((Hn,Wn),bool)
for (x0,x1,y0,y1) in rects.values(): floor|=(xx>=x0)&(xx<x1)&(yy>=y0)&(yy<y1)
lum=o@[.3,.59,.11]
line=(o[...,0]-o[...,2]>45)&(o[...,0]-o[...,1]<60)&(lum<222)&(lum>140)
line&=ndimage.binary_dilation(floor,iterations=12)&~ndimage.binary_erosion(floor,iterations=10)
good=~line&(lum>200)&~floor&(o[...,0]-o[...,2]>15)
idx=ndimage.distance_transform_edt(~good,return_distances=False,return_indices=True)
m=line&~floor; o[m]=o[idx[0],idx[1]][m]
fgood=floor&~line&(lum>236)
fi=ndimage.distance_transform_edt(~fgood,return_distances=False,return_indices=True)
m=floor&~fgood; o[m]=o[fi[0],fi[1]][m]
dw=ndimage.distance_transform_edt(floor)
sh=np.clip(1-dw/16,0,1)**1.5*0.09*floor
o=o*(1-sh[...,None])+np.array([150,110,75.])*sh[...,None]
w2=o.min(-1)>238; lab,_=ndimage.label(w2); edge=set(np.unique(np.concatenate([lab[0],lab[-1],lab[:,0],lab[:,-1]])))-{0}
bg=np.isin(lab,list(edge))
al=np.where(bg,0,255).astype(float); al=ndimage.gaussian_filter(al,0.7); al[~ndimage.binary_dilation(bg,iterations=2)]=255
img=np.dstack([o,al]).clip(0,255).astype(np.uint8)
ys_,xs_=np.where(al>8); y0,x0=ys_.min(),xs_.min(); img=img[y0:ys_.max()+1,x0:xs_.max()+1]
h,w=img.shape[:2]
Image.fromarray(img).save('out/L10/hopgiay01.png')
FB=1039-y0; top=img[FB:]; Image.fromarray(top).save('out/L10/hopgiay01_top_1.png')
print('frame',w,h,'cell',C,'top',top.shape[1],top.shape[0],'img c',w/2,h/2)
for k,(a0,a1,b0,b1) in rects.items():
    cx,cy=(a0+a1)/2-x0,(b0+b1)/2-y0
    print(k,'x',a0-x0,a1-x0,'y',b0-y0,b1-y0,'c',cx,cy,'yup',cx-w/2,h/2-cy)
c=Image.new('RGBA',(w,h),(250,200,200,255)); c.alpha_composite(Image.fromarray(img))
tile=Image.open('out/L3/khung_o.png').resize((C-4,C-4))
for k,(a0,a1,b0,b1) in rects.items():
    if k=='star': continue
    for xx_ in range(a0,a1,C):
        for yy_ in range(b0,b1,C): c.alpha_composite(tile,(xx_-x0+2,yy_-y0+2))
c.alpha_composite(Image.fromarray(top),(0,FB))
c.convert('RGB').resize((w//2,h//2)).save('C:/Users/ngman/AppData/Local/Temp/claude/s/232050310862/l10fit.png')
