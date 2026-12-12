# Cắt 6 thumbnail (lưới 3x2, nền trắng) + thumbnail mặc định -> ảnh chữ nhật đúng tỉ lệ ô ảnh của khung thẻ (363x306).
import numpy as np
from PIL import Image
from scipy import ndimage
W,H=436,368
def inner(tile):
    a=np.asarray(tile.convert('RGB')).astype(int); h,w,_=a.shape
    # bỏ viền nâu: lùi vào tới khi hết pixel tối ở 4 mép
    dark=a.sum(-1)<330
    t=0
    while t<60 and (dark[t,w//4:3*w//4].any() or dark[h-1-t,w//4:3*w//4].any() or dark[h//4:3*h//4,t].any() or dark[h//4:3*h//4,w-1-t].any()): t+=1
    t+=12; c=tile.crop((t,t,w-t,h-t)); cw,ch=c.size
    nh=int(cw*H/W)
    if nh<=ch: c=c.crop((0,(ch-nh)//2,cw,(ch-nh)//2+nh))
    else: nw=int(ch*W/H); c=c.crop(((cw-nw)//2,0,(cw-nw)//2+nw,ch))
    return c.resize((W,H),Image.LANCZOS)
im=Image.open('gpt_src/home6_thumbs.png').convert('RGB'); a=np.asarray(im).astype(int)
lab,n=ndimage.label(ndimage.binary_dilation((765-a.sum(-1))>30,iterations=3))
bx=[s for s in ndimage.find_objects(lab) if (s[0].stop-s[0].start)*(s[1].stop-s[1].start)>40000]
bx.sort(key=lambda s:(s[0].start//200,s[1].start))
import os; os.makedirs('out/10_Trang_chu_Home/7_thumb',exist_ok=True)
for i,s in enumerate(bx):
    inner(im.crop((s[1].start,s[0].start,s[1].stop,s[0].stop))).save(f'out/10_Trang_chu_Home/7_thumb/thumb_{i+1:03d}.png')
inner(Image.open('cut/sheet6/thumb_default.png').convert('RGB')).save('out/10_Trang_chu_Home/7_thumb/thumb_default.png')
print(len(bx))
