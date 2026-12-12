# win_card.png 600x650: vẽ lại theo màu của thẻ ChatGPT (gpt_src/win_sheet.png) để ô ảnh khớp đúng x 30..570, y 30..480.
# Thẻ ChatGPT có viền 54-63 px nên không co về 30 px mà không làm mảnh viền; vẽ lại cùng màu, nét, bóng đáy.
from PIL import Image, ImageDraw, ImageFilter
K=4; W,H=600,650
OUT=(104,50,27); CREAM=(254,240,221); SHADE=(249,215,175)
im=Image.new('RGBA',(W*K,H*K),(0,0,0,0)); d=ImageDraw.Draw(im)
R=34
d.rounded_rectangle((0,0,W*K-1,H*K-1),R*K,fill=OUT)
d.rounded_rectangle((10*K,10*K,(W-10)*K,(H-10)*K),(R-9)*K,fill=SHADE)          # bóng đáy (lộ ra dưới)
d.rounded_rectangle((10*K,10*K,(W-10)*K,(H-24)*K),(R-9)*K,fill=CREAM)
d.rectangle((10*K,(H-60)*K,(W-10)*K,(H-24)*K),fill=CREAM)
d.rounded_rectangle((24*K,24*K,576*K,486*K),16*K,fill=OUT)                    # viền ô ảnh 6 px
d.rounded_rectangle((30*K,30*K,570*K,480*K),11*K,fill=(0,0,0,0))
o=im.resize((W,H),Image.LANCZOS)
import numpy as np
a=np.asarray(o).copy(); a[30:480,30:570,3]=0   # ô ảnh trong suốt tuyệt đối (ảnh chụp đè lên)
# giấy: chút nhiễu rất nhẹ cho khỏi phẳng lì
rng=np.random.default_rng(3); n=rng.normal(0,1.6,a.shape[:2])
m=a[...,3]==255; a[...,:3][m]=np.clip(a[...,:3][m]+n[m][:,None],0,255)
Image.fromarray(a).save('cut/win_card.png'); print('ok')
