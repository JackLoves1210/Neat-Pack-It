import numpy as np
from PIL import Image
d='cut/L25/'
P=Image.open(d+'e06.png').convert('RGBA'); a=np.asarray(P).astype(int)
lum=a[...,:3].mean(-1); m=(lum<130)&(a[...,3]>200)
W,H=P.size; x0,x1,y0,y1=W*0.1,W*0.94,H*0.22,H*0.8
ih=y1-y0; iw=x1-x0; print('inner',x0,x1,y0,y1)
pencil=Image.open(d+'e00.png'); eraser=Image.open(d+'e01.png'); brush=Image.open(d+'e02.png').rotate(90,expand=True)
def fit(im,h): r=h/im.height; return im.resize((max(1,int(im.width*r)),int(h)),Image.LANCZOS)
def make(parts,name):
    c=P.copy(); n=len(parts); 
    for im,fx,fy,hh,mw_ in parts:
        t=fit(im,ih*hh); 
        mw=iw*mw_
        if t.width>mw: t=t.resize((int(mw),int(t.height*mw/t.width)))
        c.alpha_composite(t,(int(x0+iw*fx-t.width/2),int(y0+ih*fy-t.height/2)))
    c.save(d+name+'.png')
make([(pencil,0.5,0.5,0.5,0.9)],'p_chi')
make([(eraser,0.17,0.5,0.75,0.3),(pencil,0.64,0.5,0.45,0.62)],'p_chitay')
make([(brush,0.5,0.5,0.9,0.9)],'p_long')
make([(eraser,0.17,0.5,0.75,0.3),(brush,0.64,0.5,0.9,0.62)],'p_taylong')
make([(eraser,0.5,0.5,0.75,0.4)],'p_tay')
make([(brush,0.5,0.62,0.75,0.9),(pencil,0.5,0.32,0.42,0.85)],'p_chilong')
