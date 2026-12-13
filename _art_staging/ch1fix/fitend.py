import sys
from PIL import Image
# usage: fitend.py cut.png target.png [rotate_deg]
src,dst=sys.argv[1],sys.argv[2]; rot=float(sys.argv[3]) if len(sys.argv)>3 else 0
old=Image.open(dst).convert('RGBA'); W,H=old.size; bx=old.getchannel('A').point(lambda v:255 if v>20 else 0).getbbox()
im=Image.open(src).convert('RGBA')
if rot: im=im.rotate(rot,Image.BICUBIC,expand=True)
im=im.crop(im.getbbox()); bw,bh=bx[2]-bx[0],bx[3]-bx[1]
s=min(bw/im.width,bh/im.height,(W-2)/im.width,(H-2)/im.height); r=im.resize((max(1,round(im.width*s)),max(1,round(im.height*s))),Image.LANCZOS)
cx,cy=(bx[0]+bx[2])/2,(bx[1]+bx[3])/2
x=int(min(max(cx-r.width/2,0),W-r.width)); y=int(min(max(cy-r.height/2,0),H-r.height))
c=Image.new('RGBA',(W,H)); c.alpha_composite(r,(x,y)); c.save(dst); print(dst.split('/')[-1],(W,H),'bbox',bw,bh,'new',r.size)
