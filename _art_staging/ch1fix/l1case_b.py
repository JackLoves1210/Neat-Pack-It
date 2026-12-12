import numpy as np, colorsys
from PIL import Image
from scipy import ndimage
a=np.asarray(Image.open('gpt_src/L1_case2.png').convert('RGB')).astype(float)
# 1) kéo dọc dải 220..640 để đáy (y 192..690) thành 2:1
F0,F1,X0,X1=192,690,162,1376
W=X1-X0; H=F1-F0; add=W//2-H
s0,s1=220,640
band=Image.fromarray(a[s0:s1].astype(np.uint8)).resize((a.shape[1],s1-s0+add),Image.LANCZOS)
a=np.concatenate([a[:s0],np.asarray(band).astype(float),a[s1:]],0)
F1+=add
# 2) đổi da nâu -> xanh mint; vàng -> vàng nhạt
r,g,b=a[...,0]/255,a[...,1]/255,a[...,2]/255
mx=np.max(a,-1)/255; mn=np.min(a,-1)/255; sat=(mx-mn)/np.maximum(mx,1e-6)
hue=np.zeros_like(mx)
with np.errstate(all='ignore'):
    d=mx-mn; hr=((g-b)/d)%6; hue=np.where(mx==r,hr,np.where(mx==g,(b-r)/d+2,(r-g)/d+4))*60
hue=np.nan_to_num(hue)
leather=(hue<32)&(sat>0.45)&(mx>0.5)
gold=(hue>=35)&(hue<60)&(sat>0.35)&(mx>0.6)
MINT=np.array([196,180,232.])  # lavender pastel
k=((mx/0.82)**0.7)[...,None]
out=a.copy()
# vùng lót bên trong (trong viền nâu trong): không đổi màu da ở đây; xoá đường kẻ mép đáy
yy0,xx0=np.mgrid[0:a.shape[0],0:a.shape[1]]
lin=(yy0>=128)&(yy0<F1-2)&(xx0>=116)&(xx0<=1420)
leather&=~lin; gold&=~lin
line=lin&(hue<40)&(sat>0.25)&(mx<0.80)&(mx>0.35)
line=ndimage.binary_dilation(line,iterations=2)&lin&(mx<0.97)&((a.min(-1))<235)
known=~line
for _ in range(40):
    if not line.any(): break
    acc=np.zeros_like(a); cnt=np.zeros(a.shape[:2])
    for dy,dx in [(-1,0),(1,0),(0,-1),(0,1)]:
        k2=np.roll(known,(dy,dx),(0,1)); acc+=np.roll(out,(dy,dx),(0,1))*k2[...,None]; cnt+=k2
    fill=line&(cnt>0)
    out[fill]=acc[fill]/cnt[fill][:,None]; known|=fill; line&=~fill
out[leather]=np.clip(MINT*k,0,255)[leather]
out[gold]=a[gold]*0.8+255*0.2
# chuyển mượt ở mép (khử răng cưa vùng da)
# 3) bóng nhẹ chân thành trên đáy
yy,xx=np.mgrid[0:a.shape[0],0:a.shape[1]]
inF=(yy>=F0)&(yy<F1)&(xx>=X0)&(xx<X1)
dist=np.minimum(np.minimum(yy-F0,xx-X0),X1-xx)
sh=np.clip(1-dist/28,0,1)*0.10*inF
out=out*(1-sh[...,None])+np.array([150,100,70])*sh[...,None]
# 4) nền trắng -> trong suốt (flood từ mép)
white=(a.min(-1)>238)
lab,_=ndimage.label(white)
edge=set(np.unique(np.concatenate([lab[0],lab[-1],lab[:,0],lab[:,-1]])))-{0}
bg=np.isin(lab,list(edge))
al=np.where(bg,0,255).astype(float)
al=ndimage.gaussian_filter(al,0.7); al[~ndimage.binary_dilation(bg,iterations=2)]=255
img=np.dstack([out,al]).clip(0,255).astype(np.uint8)
ys,xs=np.where(al>8); y0,y1,x0,x1=ys.min(),ys.max()+1,xs.min(),xs.max()+1
img=img[y0:y1,x0:x1]
F0-=y0;F1-=y0;X0-=x0;X1-=x0
Image.fromarray(img).save('out/L1b/valivintage.png')
# 5) _top: hàng từ chân đáy-60 trở xuống, bỏ vùng đáy
top=img.copy(); T0=F1-70
m=np.zeros(top.shape[:2],bool); m[T0:]=True; m[:F1+1,X0:X1]=False
top[...,3]=np.where(m,top[...,3],0)
top=top[T0:]
Image.fromarray(top).save('out/L1b/valivintage_top.png')
print('frame',img.shape[1],img.shape[0],'floor x',X0,X1,'y',F0,F1,'ratio',(X1-X0)/(F1-F0),'top',top.shape[1],top.shape[0])
