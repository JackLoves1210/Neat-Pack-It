# compare.py out.png <level rel dir under Ingame> ... : before (Assets now/backup) | after (out/) pairs, all PNG in out/ for these levels
import os,sys
from PIL import Image, ImageDraw
ROOT='../../'; ART=ROOT+'Assets/_Game/Art/Ingame/'; BAK=ROOT+'_art_backup/Ingame_2026-12-10/'
out=sys.argv[1]; files=[]
for lv in sys.argv[2:]:
    for r,_,fs in os.walk('out/'+lv):
        for f in sorted(fs):
            if f.endswith('.png') and not f.endswith('_prev.png'): files.append(os.path.relpath(os.path.join(r,f),'out').replace('\\','/'))
C=170; cols=4; cw=2*C+10; rows=(len(files)+cols-1)//cols
W=Image.new('RGB',(cols*cw,rows*(C+26)),(245,240,230)); d=ImageDraw.Draw(W)
for i,rel in enumerate(files):
    x=(i%cols)*cw; y=(i//cols)*(C+26)
    old=BAK+rel if os.path.exists(BAK+rel) else ART+rel
    for k,p in enumerate([old,'out/'+rel]):
        im=Image.open(p).convert('RGBA'); im.thumbnail((C-6,C-6))
        bg=Image.new('RGBA',(C,C),(214,228,214,255) if k else (228,218,228,255)); bg.alpha_composite(im,((C-im.width)//2,(C-im.height)//2))
        W.paste(bg.convert('RGB'),(x+k*C,y))
    d.text((x+2,y+C+3),rel.split('/')[-2][:1]+' '+rel.split('/')[-1][:-4][:40],fill=(60,40,30))
W.save(out); print(len(files),W.size)
