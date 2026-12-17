"""mid_view.py out.png ref1.png [ref2.png ...] -> ref/_view.png side by side on dark bg, x2"""
import sys; from PIL import Image
ims=[Image.open(p).convert('RGBA') for p in sys.argv[1:]]
H=max(i.height for i in ims); W=sum(i.width+10 for i in ims)
sh=Image.new('RGBA',(W,H+10),(60,70,90,255)); x=5
for i in ims: sh.alpha_composite(i,(x,5)); x+=i.width+10
k=min(2,1500/sh.width,900/sh.height); sh=sh.resize((int(sh.width*k),int(sh.height*k))); sh.save('E:/MakeItFit/_art_staging/level_neatpack/ref/_view.png')
