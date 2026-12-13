import numpy as np
from PIL import Image
from scipy import ndimage
im=np.asarray(Image.open('out/L2/valiconvit.png')).astype(float); rgb=im[...,:3].copy(); al=im[...,3].copy()
rgb[1138:,355:770]=rgb[1138:,300:301]; al[1138:,355:770]=al[1138:,300:301]   # bỏ quai
lum=rgb@[.3,.59,.11]; yellow=(rgb[...,2]<150)&(rgb[...,0]>220)
lab,_=ndimage.label((lum>112)&~yellow&(al>200)); inner=lab==lab[800,800]
inner=ndimage.binary_fill_holes(inner)
H,W=inner.shape; Y,X=np.mgrid[0:H,0:W].astype(float)
rects=[(92,626,1052,1120),(572,146,1052,626)]    # x0,y0,x1,y1 (đáy; kéo xuống tới vành trước)
best=np.full((H,W),1e9); DX=np.zeros((H,W)); DY=np.zeros((H,W)); infl=np.zeros((H,W),bool)
for x0,y0,x1,y1 in rects:
    cx=np.clip(X,x0,x1); cy=np.clip(Y,y0,y1); d=np.hypot(X-cx,Y-cy)
    m=d<best; best=np.where(m,d,best); DX=np.where(m,np.abs(X-cx),DX); DY=np.where(m,np.abs(Y-cy),DY)
    infl|=(X>=x0)&(X<x1)&(Y>=y0)&(Y<y1)
FLOOR=np.array([253,239,218.]); BACK=np.array([233,207,174.]); SIDE=np.array([239,216,186.]); COCOA=np.array([96,52,30.])
wall=inner&~infl
back=wall&(DY>=DX); side=wall&(DY<DX)
out=rgb.copy()
out[inner&infl]=FLOOR; out[back]=BACK; out[side]=SIDE
# bóng mềm hẹp trên đáy sát chân thành (trên + hai bên, không có ở cạnh trước)
dist=ndimage.distance_transform_edt(infl|~inner)  # khoảng cách tới tường trong vùng đáy
wallmask=wall
dw=ndimage.distance_transform_edt(~wallmask)
sh=np.clip(1-dw/14,0,1)**1.5*0.10*(inner&infl)
out=out*(1-sh[...,None])+np.array([150,110,75.])*sh[...,None]
# nét chéo mảnh nhạt ở góc trong (nơi hai thành gặp nhau)
diag=wall&(np.abs(DY-DX)<1.0)&(DX>1)&(DY>1)
dg=ndimage.gaussian_filter(diag.astype(float),0.6); dg=np.clip(dg*2.2,0,1)*0.45*wall
out=out*(1-dg[...,None])+np.array([170,135,100.])*dg[...,None]
# nét nâu mảnh sắc dọc mép trong của vành vàng
ring=inner&~ndimage.binary_erosion(inner,iterations=3)
out[ring]=COCOA
res=np.dstack([out,al]).clip(0,255).astype(np.uint8)
Image.fromarray(res).save('out/L2c/valiconvit.png'); Image.fromarray(res[1106:]).save('out/L2c/valiconvit_top.png')
o=Image.new('RGBA',(W,H),(240,200,150,255)); o.alpha_composite(Image.fromarray(res))
o.convert('RGB').resize((W//2,H//2)).save('C:/Users/ngman/AppData/Local/Temp/claude/s/232050310862/l2i.png')
o.crop((0,0,700,750)).convert('RGB').save('C:/Users/ngman/AppData/Local/Temp/claude/s/232050310862/l2iz.png')
