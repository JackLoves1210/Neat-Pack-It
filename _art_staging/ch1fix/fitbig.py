import sys
from PIL import Image
# fitbig.py cut.png template_orig.png dst.png rot target_longest
src,tpl,dst=sys.argv[1:4]; rot=float(sys.argv[4]); T=float(sys.argv[5])
old=Image.open(tpl).convert('RGBA'); W,H=old.size
s=max(1.0,T/max(W,H)); NW,NH=round(W*s),round(H*s)
bx=old.getchannel('A').point(lambda v:255 if v>20 else 0).getbbox(); bx=[v*s for v in bx]
im=Image.open(src).convert('RGBA')
if rot: im=im.rotate(rot,Image.BICUBIC,expand=True)
im=im.crop(im.getbbox()); bw,bh=bx[2]-bx[0],bx[3]-bx[1]
k=min(bw/im.width,bh/im.height); r=im.resize((round(im.width*k),round(im.height*k)),Image.LANCZOS)
cx,cy=(bx[0]+bx[2])/2,(bx[1]+bx[3])/2
c=Image.new('RGBA',(NW,NH)); c.alpha_composite(r,(int(min(max(cx-r.width/2,0),NW-r.width)),int(min(max(cy-r.height/2,0),NH-r.height)))); c.save(dst)
print(dst.split('/')[-1],(W,H),'->',(NW,NH),'art',r.size)
