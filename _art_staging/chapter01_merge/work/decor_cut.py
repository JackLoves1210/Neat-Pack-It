"""Cắt bảng đồ trang trí L1 (4x3) thành 11 sprite, giữ đúng khung ảnh cũ trong 4_trang_tri_khi_thang."""
import os
from PIL import Image, ImageDraw, ImageFilter
SRC='gpt_src/L1_decor_sheet.png'; OLD='../../Assets/_Game/Art/Ingame/01_Suitcase/L001_suitcase-a/4_trang_tri_khi_thang'; OUT='out_decor'
os.makedirs(OUT,exist_ok=True)
sheet=Image.open(SRC).convert('RGB'); W,H=sheet.size
xs=[0,400,760,1160,W]; ys=[0,362,686,H]
def cut(i):
    r,c=divmod(i,4); im=sheet.crop((xs[c],ys[r],xs[c+1],ys[r+1])); w,h=im.size
    m=im.copy(); key=(255,0,255)
    for p in [(0,0),(w-1,0),(0,h-1),(w-1,h-1),(w//2,0),(w//2,h-1),(0,h//2),(w-1,h//2)]:
        if m.getpixel(p)!=key: ImageDraw.floodfill(m,p,key,thresh=40)
    # lỗ trắng kín (lòng vòng khoá, vòng ngọc, chun buộc tóc): vùng trắng thuần >= 600 px
    for yy in range(4,h-4,6):
        for xx in range(4,w-4,6):
            q=m.getpixel((xx,yy))
            if q!=key and min(q)>=246:
                t=m.copy(); ImageDraw.floodfill(t,(xx,yy),(254,0,254),thresh=22)
                n=sum(1 for v in t.getdata() if v==(254,0,254))
                if n>=600:
                    m=t.point(lambda v:v); pm=m.load()
                    for y2 in range(h):
                        for x2 in range(w):
                            if pm[x2,y2]==(254,0,254): pm[x2,y2]=key
    a=Image.new('L',(w,h),255); px=m.load(); ap=a.load()
    for y in range(h):
        for x in range(w):
            if px[x,y]==key: ap[x,y]=0
    a=a.filter(ImageFilter.MinFilter(3)).filter(ImageFilter.GaussianBlur(0.6))
    o=im.convert('RGBA'); o.putalpha(a); return o.crop(a.point(lambda v:255 if v>16 else 0).getbbox())
def fit(im,mw,mh):
    s=min(mw/im.width,mh/im.height); return im.resize((max(1,round(im.width*s)),max(1,round(im.height*s))),Image.LANCZOS)
el=[cut(i) for i in range(12)]
mp={1:0,2:1,3:2,4:3,5:4,7:6,8:7,9:8,10:9,11:10}
for n in range(1,12):
    name=f'E_suitcase-a_{n}.png'; cw,ch=Image.open(f'{OLD}/{name}').size; c=Image.new('RGBA',(cw,ch),(0,0,0,0))
    if n==6:
        a=fit(el[5],cw,ch*0.5); b=fit(el[11],cw*0.9,ch*0.46)
        c.paste(a,((cw-a.width)//2,0),a); c.paste(b,((cw-b.width)//2,ch-b.height),b)
    else:
        a=fit(el[mp[n]],cw,ch); c.paste(a,((cw-a.width)//2,(ch-a.height)//2),a)
    c.save(f'{OUT}/{name}')
fs=[f'{OUT}/E_suitcase-a_{n}.png' for n in range(1,12)]
sh=Image.new('RGB',(6*200,2*220),(245,226,200))
for i,f in enumerate(fs):
    im=Image.open(f); im.thumbnail((180,180)); sh.paste(im,((i%6)*200+10,(i//6)*220+10),im)
sh.save('work/decor_new.png')
