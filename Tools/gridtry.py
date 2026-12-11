# python Tools/gridtry.py out.png <khung.png> W H cellPx cx cy [<khung.png> W H cellPx cx cy ...]: vẽ thử lưới lên khung để chỉnh bằng mắt (cx,cy = lệch pixel so với tâm ảnh, y lên)
import sys
from PIL import Image, ImageDraw
a=sys.argv[2:]; out=sys.argv[1]; tiles=[]
while a:
    p,W,H,c,cx,cy=a[:6]; a=a[6:]; W,H=int(W),int(H); c,cx,cy=float(c),float(cx),float(cy)
    im=Image.open(p).convert('RGBA'); d=ImageDraw.Draw(im)
    ox=im.width/2+cx-W*c/2; oy=im.height/2-cy-H*c/2
    for i in range(W+1): d.line([(ox+i*c,oy),(ox+i*c,oy+H*c)],fill=(255,0,0,255),width=5)
    for j in range(H+1): d.line([(ox,oy+j*c),(ox+W*c,oy+j*c)],fill=(255,0,0,255),width=5)
    k=520/max(im.size); tiles.append(im.resize((int(im.width*k),int(im.height*k))))
o=Image.new('RGBA',(530*len(tiles),530),(80,80,80,255))
for i,t in enumerate(tiles): o.alpha_composite(t,(i*530+5,5))
o.save(out)
