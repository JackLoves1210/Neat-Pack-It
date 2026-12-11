import numpy as np
from PIL import Image
from scipy import ndimage as ndi
im=np.array(Image.open('gpt_src/L26_easel.png').convert('RGB')).astype(float)
H,W,_=im.shape; s=1024/600
rect=np.zeros((H,W),bool); rect[int(180*s):int(700*s),int(74*s):int(530*s)]=True
out=np.array([97,53,38.]); cream=np.array([250,238,214.])
refs={'blue':np.array([142,175,209.]),'yellow':np.array([254,208,103.]),'cocoa':np.array([123,73,53.])}
T={}; R={}
for k,f in refs.items():
    v=f-out; t=((im-out)@v)/(v@v); proj=out+t[...,None]*v
    R[k]=np.linalg.norm(im-proj,axis=2); T[k]=t
def member(k):
    lo=0.35 if k=='cocoa' else 0.15
    return rect&(R[k]<22)&(T[k]>lo)&(T[k]<1.3)
M={k:member(k) for k in refs}
def render(keep):
    res=im.copy()
    for k in refs:
        if k in keep: continue
        m=M[k]; t=T[k][m]
        if k=='cocoa': t=np.clip((t-0.35)/0.6,0,1)
        else: t=np.clip(t,0,1)
        res[m]=out+t[:,None]*(cream-out)
    return res
paint=M['blue']|M['yellow']|M['cocoa']
inner=ndi.binary_fill_holes(ndi.binary_closing(paint,iterations=8))&rect
states={'sketch':set(),'vang':{'yellow'},'xanh':{'blue'},'den':{'cocoa'},'vangden':{'yellow','cocoa'},'xanhden':{'blue','cocoa'},'xanhvang':{'blue','yellow'},'full':{'blue','yellow','cocoa'}}
imgs={}
for k,keep in states.items(): imgs[k]=render(keep)
b=imgs['sketch'].copy(); lum=im.mean(2)
inn=ndi.binary_erosion(inner,iterations=3); inn[:int(206*s),:]=False
b[inn]=cream; imgs={'blank':b,**imgs}
names=list(imgs)
sheet=Image.new('RGB',(len(names)*(W+200),H),'white')
for i,k in enumerate(names):
    g=Image.fromarray(imgs[k].clip(0,255).astype(np.uint8)); g.save(f'work/L26_{k}.png'); sheet.paste(g,(i*(W+200),0))
sheet.save('work/L26_states_sheet.png'); print(names)
