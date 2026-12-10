"""Liệt kê art 1 level + ghép ảnh khung/trang trí/ảnh thắng vào Tools/out/<tag>_frame.png.
Dùng: python Tools/survey.py Assets/_Game/Art/Ingame/03_Grill/L011_grill-c L011"""
import sys,glob,os
from PIL import Image
d=sys.argv[1]; tag=sys.argv[2]
S0=None
S=os.path.join(os.path.dirname(os.path.abspath(__file__)),'out')+'/'; os.makedirs(S,exist_ok=True); os.chdir(d)
for f in sorted(glob.glob('*/*.png')):
    if '4_trang_tri_khi' in f: continue
    print(f, Image.open(f).size)
def sheet(files,out):
    if not files: return
    ims=[Image.open(f).convert('RGBA') for f in files]
    sc=[min(1, 380/max(i.size)) for i in ims]
    ims=[i.resize((int(i.size[0]*s),int(i.size[1]*s))) for i,s in zip(ims,sc)]
    W=sum(i.size[0]+10 for i in ims); H=max(i.size[1] for i in ims)
    c=Image.new('RGBA',(W,H),(90,90,90,255)); x=0
    for i in ims: c.alpha_composite(i,(x,0)); x+=i.size[0]+10
    c.save(S+out)
sheet(sorted(glob.glob('2_khung_chua/*.png'))+sorted(glob.glob('3_trang_tri/*.png'))+glob.glob('8_anh_thang_that/*.png'),tag+'_frame.png')
