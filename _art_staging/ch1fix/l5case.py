import numpy as np
from PIL import Image
from scipy import ndimage
a=np.asarray(Image.open('gpt_src/L5_case.png').convert('RGB')).astype(float)
H,W=a.shape[:2]; C=210
xs=[0,215,1054,W]; xd=[0,215,215+4*C,215+4*C+(W-1054)]
ys=[0,171,571,742,1138,H]; yd=[0,171,171+2*C,171+2*C+171,171+4*C+171,171+4*C+171+(H-1138)]
Wn,Hn=int(xd[-1]),int(yd[-1])
mx=np.interp(np.arange(Wn)+0.5,xd,xs)-0.5; my=np.interp(np.arange(Hn)+0.5,yd,ys)-0.5
Y,X=np.meshgrid(my,mx,indexing='ij')
o=np.stack([ndimage.map_coordinates(a[...,i],[Y,X],order=1,mode='nearest') for i in range(3)],-1)
LX0,LX1,FY0,FY1,GY0,GY1=215,215+4*C,171,171+2*C,171+2*C+171,171+4*C+171; RX0,RX1=LX0,LX1
# xoá đường kẻ nâu-be giữa thành và đáy, thay bằng màu thành; thêm bóng mềm trên đáy
lum=o@[.3,.59,.11]
line=(o[...,0]-o[...,2]>55)&(lum<210)&(lum>140)
yy,xx=np.mgrid[0:Hn,0:Wn]
floor=(xx>=LX0)&(xx<LX1)&(((yy>=FY0)&(yy<FY1))|((yy>=GY0)&(yy<GY1)))
line&=ndimage.binary_dilation(floor,iterations=10)&~ndimage.binary_erosion(floor,iterations=8)
good=~line&(lum>180)&~floor&(o[...,0]-o[...,2]>25)
idx=ndimage.distance_transform_edt(~good,return_distances=False,return_indices=True)
o[line&~floor]=o[idx[0],idx[1]][line&~floor]
fi=ndimage.distance_transform_edt(~(floor&~line),return_distances=False,return_indices=True)
o[line&floor]=o[fi[0],fi[1]][line&floor]
wall=ndimage.binary_dilation(floor,iterations=40)&~floor&(o[...,0]-o[...,2]>25)&(lum>180)
dw=ndimage.distance_transform_edt(~wall)
sh=np.clip(1-dw/16,0,1)**1.5*0.09*floor
o=o*(1-sh[...,None])+np.array([150,110,75.])*sh[...,None]
white=(a.min(-1)>238)
w2=o.min(-1)>238; lab,_=ndimage.label(w2); edge=set(np.unique(np.concatenate([lab[0],lab[-1],lab[:,0],lab[:,-1]])))-{0}
bg=np.isin(lab,list(edge))
for k in range(1,lab.max()+1):
    m=lab==k
    if m.sum()>300 and np.where(m)[1].mean()<LX0-60: bg|=m
al=np.where(bg,0,255).astype(float); al=ndimage.gaussian_filter(al,0.7); al[~ndimage.binary_dilation(bg,iterations=2)]=255
img=np.dstack([o,al]).clip(0,255).astype(np.uint8)
ys_,xs_=np.where(al>8); y0,x0=ys_.min(),xs_.min(); img=img[y0:ys_.max()+1,x0:xs_.max()+1]
LX0-=x0;LX1-=x0;FY0-=y0;FY1-=y0;GY0-=y0;GY1-=y0
Image.fromarray(img).save('out/L5/validulich2.png'); top=img[GY1:]; Image.fromarray(top).save('out/L5/validulich2_top.png')
h,w=img.shape[:2]
print('frame',w,h,'cell',C,'x',LX0,LX1,'top y',FY0,FY1,'bot y',GY0,GY1,'_top',top.shape[1],top.shape[0])
print('g1 c',(LX0+LX1)/2,(FY0+FY1)/2,'g2 c',(LX0+LX1)/2,(GY0+GY1)/2,'img c',w/2,h/2)
c=Image.new('RGBA',(w,h),(240,200,150,255)); c.alpha_composite(Image.fromarray(img))
t=Image.open('out/L1/khung_o.png').resize((C-4,C-4))
for y0_ in (FY0,GY0):
    for i in range(4):
        for j in range(2): c.alpha_composite(t,(LX0+i*C+2,y0_+j*C+2))
c.alpha_composite(Image.fromarray(top),(0,GY1))
c.convert('RGB').resize((w//2,h//2)).save('C:/Users/ngman/AppData/Local/Temp/claude/s/232050310862/l5fit.png')
