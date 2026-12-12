# Cắt sprite sheet Home 6 level (nền trắng) -> PNG trong suốt; khung thẻ: khoét ô ảnh xám thành trong suốt.
import numpy as np
from PIL import Image
from scipy import ndimage
names=['card_frame','card_frame_current','card_tag','badge_check','badge_play','badge_adlock','thumb_default','ribbon','tape_pink','tape_mint']
im=np.asarray(Image.open('gpt_src/home6_sheet.png').convert('RGB')).astype(int)
boxes=np.load('cut/sheet6/boxes.npy')
def key(c, window=False):
    s=c.sum(-1); mn=c.min(-1)
    light=mn>205
    lab,_=ndimage.label(light)
    border=set(np.unique(np.concatenate([lab[0],lab[-1],lab[:,0],lab[:,-1]])))-{0}
    ext=np.isin(lab,list(border))
    alpha=np.full(s.shape,255.0)
    soft=np.clip((748-s)/60.0,0,1)*255
    alpha[ext]=soft[ext]
    # viền mềm: pixel không thuộc ext nhưng giáp ext giữ nguyên
    if window:
        g=(np.abs(c[...,0]-c[...,1])<8)&(np.abs(c[...,1]-c[...,2])<8)&(s>560)&(s<690)
        gl,_=ndimage.label(g); cy,cx=int(c.shape[0]*0.4),c.shape[1]//2
        win=gl==gl[cy,cx]
        win=ndimage.binary_dilation(win,iterations=2)
        alpha[win]=0
    rgb=c.astype(float)
    a=alpha[...,None]/255.0
    # bỏ ám trắng ở viền mềm (un-premultiply trên nền trắng)
    with np.errstate(divide='ignore',invalid='ignore'):
        un=np.where(a>0.02,(rgb-255*(1-a))/np.maximum(a,1e-3),rgb)
    rgb=np.where(ext[...,None],np.clip(un,0,255),rgb)
    out=np.dstack([rgb,alpha]).astype(np.uint8)
    o=Image.fromarray(out,'RGBA'); return o.crop(o.getbbox())
for n,(y0,x0,y1,x1) in zip(names,boxes):
    p=12; c=im[max(0,y0-p):y1+p, max(0,x0-p):x1+p]
    o=key(c, window=n.startswith('card_frame'))
    o.save(f'cut/sheet6/{n}.png'); print(n,o.size)
