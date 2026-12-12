# Ghép mèo vào logo: đầu + đuôi nằm SAU chữ, hai chân trước nằm TRƯỚC chữ.
# py -I logo_cat_compose.py <logo> <cat> <dst> <x> <y_line> <cat_w> [pad_top]
import sys
from PIL import Image
import numpy as np
logo=Image.open(sys.argv[1]).convert('RGBA'); cat=Image.open(sys.argv[2]).convert('RGBA')
dst=sys.argv[3]; x=int(sys.argv[4]); yline=int(sys.argv[5]); cw=int(sys.argv[6]); pad=int(sys.argv[7]) if len(sys.argv)>7 else 0
s=cw/cat.width; LINE=345          # hàng "mép tường" trong ảnh mèo gốc
a=np.asarray(cat).copy(); h,w,_=a.shape
yy,xx=np.mgrid[0:h,0:w]
paw=(yy>316)&((xx<186)|((xx>346)&(xx<484)))
paws=a.copy(); paws[~paw]=0
size=(cw,round(cat.height*s))
catS=cat.resize(size,Image.LANCZOS); pawS=Image.fromarray(paws).resize(size,Image.LANCZOS)
out=Image.new('RGBA',(logo.width,logo.height+pad),(0,0,0,0))
oy=yline+pad-round(LINE*s)
out.alpha_composite(catS,(x,oy)); out.alpha_composite(logo,(0,pad)); out.alpha_composite(pawS,(x,oy))
out.save(dst); print(out.size,'cat top',oy)
