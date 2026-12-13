import numpy as np
from PIL import Image
from scipy import ndimage
a=np.asarray(Image.open('gpt_src/L9_box.png').convert('RGB')).astype(float)
H,W=a.shape[:2]; C=141
xs=[0,168,590,664,1086,W]; xd=[0,168,168+3*C,168+3*C+74,168+6*C+74,168+6*C+74+(W-1086)]
ys=[0,406,1052,H]; yd=[0,406,406+5*C,406+5*C+(H-1052)]
Wn,Hn=int(xd[-1]),int(yd[-1])
mx=np.interp(np.arange(Wn)+0.5,xd,xs)-0.5; my=np.interp(np.arange(Hn)+0.5,yd,ys)-0.5
Y,X=np.meshgrid(my,mx,indexing='ij')
o=np.stack([ndimage.map_coordinates(a[...,i],[Y,X],order=1,mode='nearest') for i in range(3)],-1)
LX0,LX1,RX0,RX1,FY0,FY1=168,168+3*C,168+3*C+74,168+6*C+74,406,406+5*C
# xoá đường kẻ nâu-be giữa thành và đáy, thay bằng màu thành; thêm bóng mềm trên đáy
lum=o@[.3,.59,.11]
line=(o[...,0]-o[...,2]>55)&(o[...,0]-o[...,1]<60)&(lum<210)&(lum>140)
yy,xx=np.mgrid[0:Hn,0:Wn]
floor=((xx>=LX0)&(xx<LX1)|(xx>=RX0)&(xx<RX1))&(yy>=FY0)&(yy<FY1)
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
    if m.sum()>300 and np.where(m)[0].mean()<FY0-40 and False: bg|=m
al=np.where(bg,0,255).astype(float); al=ndimage.gaussian_filter(al,0.7); al[~ndimage.binary_dilation(bg,iterations=2)]=255
img=np.dstack([o,al]).clip(0,255).astype(np.uint8)
ys_,xs_=np.where(al>8); y0,x0=ys_.min(),xs_.min(); img=img[y0:ys_.max()+1,x0:xs_.max()+1]
LX0-=x0;LX1-=x0;RX0-=x0;RX1-=x0;FY0-=y0;FY1-=y0
Image.fromarray(img).save('out/L9/hopquanao01.png'); top=img[FY1:]; Image.fromarray(top).save('out/L9/hopquanao01_top.png')
h,w=img.shape[:2]
print('frame',w,h,'cell',C,'left x',LX0,LX1,'right x',RX0,RX1,'y',FY0,FY1,'top',top.shape[1],top.shape[0])
print('left center',(LX0+LX1)/2,(FY0+FY1)/2,'right center',(RX0+RX1)/2,'img center',w/2,h/2)
c=Image.new('RGBA',(w,h),(240,200,150,255)); c.alpha_composite(Image.fromarray(img))
t=Image.open('out/L1/khung_o.png').resize((C-4,C-4))
for x0_ in (LX0,RX0):
    for i in range(3):
        for j in range(5): c.alpha_composite(t,(x0_+i*C+2,FY0+j*C+2))
c.alpha_composite(Image.fromarray(top),(0,FY1))
c.convert('RGB').resize((w//2,h//2)).save('C:/Users/ngman/AppData/Local/Temp/claude/s/232050310862/l9fit.png')
