# Xem bản gốc (backup) | bản hiện tại của các món, kèm cỡ canvas.  py -I look.py <rel_dir> <out.png> name1 name2 ...
import sys,os
from PIL import Image, ImageDraw, ImageFont
R='D:/Unity/Neat-Pack-It/'; rel,out,names=sys.argv[1],sys.argv[2],sys.argv[3:]
f=ImageFont.truetype('C:/Windows/Fonts/arial.ttf',13); T=170
o=Image.new('RGB',(4*(2*T+20),((len(names)+3)//4)*(T+22)),(245,230,205)); d=ImageDraw.Draw(o)
for i,n in enumerate(names):
    x=(i%4)*(2*T+20); y=(i//4)*(T+22)
    for j,base in enumerate(['_art_backup/Ingame_2026-12-10/','Assets/_Game/Art/Ingame/']):
        p=None
        for sub in ['5_mon_ban_dau','7_mon_hoan_thanh','6_mon_trung_gian','3_trang_tri','4_trang_tri_khi_thang','2_khung_chua','1_nen']:
            q=R+base+rel+'/'+sub+'/'+n
            if os.path.exists(q): p=q;break
        if not p: continue
        im=Image.open(p).convert('RGBA'); s=min(T/im.width,T/im.height); im=im.resize((max(1,int(im.width*s)),max(1,int(im.height*s))))
        o.paste(im,(x+j*(T+6),y),im); d.rectangle((x+j*(T+6),y,x+j*(T+6)+im.width-1,y+im.height-1),outline=(200,40,40))
    d.text((x,y+T+3),n+' %dx%d'%Image.open(p).size,font=f,fill=(0,0,0))
o.save(out)
