# Cắt sprite sheet popup thắng (nền trắng) -> PNG trong suốt đúng cỡ Dev cần.
import numpy as np
from PIL import Image
from scipy import ndimage
im=np.asarray(Image.open('gpt_src/win_sheet.png').convert('RGB')).astype(int)
mask=im.min(-1)<235
mask=ndimage.binary_closing(mask,iterations=3); mask=ndimage.binary_fill_holes(mask)
lab,n=ndimage.label(mask)
objs=[sl for i,sl in enumerate(ndimage.find_objects(lab)) if (lab[sl]==i+1).sum()>2500]
def name(sl):
    y=(sl[0].start+sl[0].stop)/2/1024; x=(sl[1].start+sl[1].stop)/2/1536
    if x<0.5: return 'win_card'
    if y<0.42: return 'ic_camera'
    if y<0.75: return 'ic_heart_line' if x<0.66 else 'ic_heart_fill' if x<0.82 else 'ic_comment'
    return 'btn_share' if x<0.8 else 'ic_coin'
def rgba(nm,sl):
    y0,y1=max(sl[0].start-4,0),sl[0].stop+4; x0,x1=max(sl[1].start-4,0),sl[1].stop+4
    c=im[y0:y1,x0:x1]; cs=c.sum(-1)
    l,_=ndimage.label(c.min(-1)>205)
    border=set(np.unique(np.concatenate([l[0],l[-1],l[:,0],l[:,-1]])))-{0}
    ext=np.isin(l,list(border))
    alpha=np.full(cs.shape,255.0); alpha[ext]=(np.clip((748-cs)/60.0,0,1)*255)[ext]
    win=None
    if nm=='win_card':
        g=(np.abs(c[...,0]-c[...,1])<8)&(np.abs(c[...,1]-c[...,2])<8)&(cs>560)&(cs<690)
        gl,_=ndimage.label(g); win=gl==gl[int(c.shape[0]*0.4),c.shape[1]//2]
        win=ndimage.binary_dilation(win,iterations=2); alpha[win]=0
    a=alpha[...,None]/255.0; rgb=c.astype(float)
    with np.errstate(divide='ignore',invalid='ignore'):
        un=np.where(a>0.02,(rgb-255*(1-a))/np.maximum(a,1e-3),rgb)
    rgb=np.where(ext[...,None],np.clip(un,0,255),rgb)
    return Image.fromarray(np.dstack([rgb,alpha]).astype(np.uint8)),win
def fit(img,W,H):  # giữ tỉ lệ, căn giữa trong canvas WxH
    s=min(W/img.width,H/img.height); r=img.resize((round(img.width*s),round(img.height*s)),Image.LANCZOS)
    o=Image.new('RGBA',(W,H),(0,0,0,0)); o.alpha_composite(r,((W-r.width)//2,(H-r.height)//2)); return o
size={'ic_camera':(160,140),'ic_heart_line':(80,76),'ic_heart_fill':(80,76),'ic_comment':(80,76),'btn_share':(230,84),'ic_coin':(110,110)}
for sl in objs:
    nm=name(sl); img,win=rgba(nm,sl)
    if nm=='win_card':
        # Kéo giãn theo từng trục để ô ảnh khớp đúng x 30..570, y 30..480 trên canvas 600x650.
        ys,xs=np.where(win); wx0,wx1,wy0,wy1=xs.min(),xs.max()+1,ys.min(),ys.max()+1
        sx=540/(wx1-wx0); sy=450/(wy1-wy0)
        r=img.resize((round(img.width*sx),round(img.height*sy)),Image.LANCZOS)
        o=Image.new('RGBA',(600,650),(0,0,0,0)); o.alpha_composite(r,(round(30-wx0*sx),round(30-wy0*sy)))
        a=np.asarray(o).copy(); a[30:480,30:570,3]=0   # ô ảnh trong suốt tuyệt đối
        o=Image.fromarray(a)
        print(nm,'card px',img.size,'->',r.size,'offset',(round(30-wx0*sx),round(30-wy0*sy)))
    else:
        o=fit(img,*size[nm])
    o.save(f'cut/{nm}.png'); print(nm,o.size)
