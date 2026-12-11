import numpy as np
from PIL import Image
from scipy import ndimage as ndi
im=np.array(Image.open('gpt_src/L28_frame.png').convert('RGB')).astype(float)
H,W,_=im.shape
out=np.array([108,54,31.])
# interior rect: scan centre row/col for wood->interior transitions
def is_wood(p): return p[0]>200 and 120<p[1]<200 and p[2]<110
cy,cx=H//2,W//2
row=im[cy]; col=im[:,cx]
xs=[x for x in range(W) if is_wood(row[x])]; ys=[y for y in range(H) if is_wood(col[y])]
L=max(x for x in xs if x<cx); R=min(x for x in xs if x>cx); T=max(y for y in ys if y<cy); B=min(y for y in ys if y>cy)
# step inward past the inner outline
def inward(a,step):
    while True:
        a+=step
        yield a
x0=L+1
while im[cy,x0].mean()<200 or is_wood(im[cy,x0]): x0+=1
x1=R-1
while im[cy,x1].mean()<200 or is_wood(im[cy,x1]): x1-=1
y0=T+1
while im[y0,cx].sum()<300 or is_wood(im[y0,cx]): y0+=1
y1=B-1
while im[y1,cx].sum()<300 or is_wood(im[y1,cx]): y1-=1
x0,x1,y0,y1=157,1379,157,862
print('interior',x0,x1,y0,y1)
rect=np.zeros((H,W),bool); rect[y0:y1+1,x0:x1+1]=True
inner=im[rect]
refs={'dark':np.array([88,134,194.]),'aqua':np.array([154,211,224.]),'sand':np.array([249,210,132.])}
# foam = brightest
br=inner[inner.sum(1)>700]; refs['foam']=np.median(br,0); print('foam',refs['foam'])
T={};Rr={}
for k,f in refs.items():
    v=f-out; t=((im-out)@v)/(v@v); Rr[k]=np.linalg.norm(im-(out+t[...,None]*v),axis=2); T[k]=t
M={k:rect&(Rr[k]<24)&(T[k]>0.15)&(T[k]<1.3) for k in refs}
def render(mapping, flat=None):
    res=im.copy()
    for k,tgt in mapping.items():
        if tgt==k: continue
        m=M[k]; t=np.clip(T[k][m],0,1)
        res[m]=out+t[:,None]*(refs[tgt]-out)
    if flat is not None:
        r2=ndi.binary_erosion(rect,iterations=2); res[r2]=flat
    return res
st={
 'docat':{'dark':'sand','aqua':'sand','foam':'sand'},
 'dokeo':None,
 'vaitrang':None,
 'xanhdam':{'aqua':'sand','foam':'sand'},
 'xanhnhat':{'dark':'aqua','foam':'sand'},
 'xanhnhatdam':{'foam':'sand'},
 'xanhtrang':{'aqua':'dark'},
 'resin':{},
}
imgs={}
for k,mp in st.items():
    if k=='vaitrang': imgs[k]=render({},flat=np.array([244,232,208.]))
    elif k=='dokeo':
        refs['glue']=np.array([252,249,240.])
        imgs[k]=render({'dark':'glue','aqua':'glue','foam':'glue','sand':'glue'})
    else: imgs[k]=render(mp)
np.save('work/L28_rect.npy',np.array([x0,x1,y0,y1]))
for k,v in imgs.items(): Image.fromarray(v.clip(0,255).astype(np.uint8)).save(f'work/L28_{k}.png')
