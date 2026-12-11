"""mock.py out.png [override_dir]  — dựng thử màn Loading + Home (1080x1920) theo GameBuilder (vị trí/scale),
lấy sprite từ override_dir (cùng đường dẫn tương đối dưới Art/UI) nếu có, không thì từ Assets."""
import sys, os
from PIL import Image, ImageDraw, ImageFont
A = '../../Assets/_Game/Art/UI/'; OV = sys.argv[2] if len(sys.argv) > 2 else None
W, H = 1080, 1920
def S(rel):
    p = os.path.join(OV, rel) if OV and os.path.exists(os.path.join(OV, rel)) else A + rel
    return Image.open(p).convert('RGBA')
try: F = lambda s: ImageFont.truetype('C:/Windows/Fonts/arialbd.ttf', s)
except Exception: F = lambda s: ImageFont.load_default()
TXT = (107, 61, 33); LIGHT = (255, 250, 235)
def anchor_xy(anc, pw, ph): return {'C': (pw/2, ph/2), 'TC': (pw/2, 0), 'TL': (0, 0), 'TR': (pw, 0), 'BC': (pw/2, ph), 'BL': (0, ph)}[anc]
def place(cv, im, anc, pos, scale, origin=(0, 0), pw=W, ph=H):
    w, h = int(im.width*scale), int(im.height*scale); im = im.resize((w, h), Image.LANCZOS)
    ax, ay = anchor_xy(anc, pw, ph); cx, cy = origin[0]+ax+pos[0], origin[1]+ay-pos[1]
    x, y = int(cx-w/2), int(cy-h/2); cv.alpha_composite(im, (x, y)); return (x, y, w, h)
def text(cv, s, size, col, center, outline=False):
    d = ImageDraw.Draw(cv); f = F(size)
    if outline: d.text(center, s, font=f, fill=col, anchor='mm', stroke_width=max(2, size//12), stroke_fill=(110, 60, 30))
    else: d.text(center, s, font=f, fill=col, anchor='mm')
def cover(rel):
    bg = S(rel); s = max(W/bg.width, H/bg.height); bg = bg.resize((int(bg.width*s), int(bg.height*s)), Image.LANCZOS)
    cv = Image.new('RGBA', (W, H)); cv.alpha_composite(bg, ((W-bg.width)//2, (H-bg.height)//2)); return cv
def loading():
    cv = cover('00_Khoi_dong_Loading/4_nen/ui_BG.png')
    place(cv, S('00_Khoi_dong_Loading/5_chu_logo/ui_logo.png'), 'C', (0, 330), 0.95)
    text(cv, 'Loading...', 76, LIGHT, (W/2, H/2+480), True)
    x, y, w, h = place(cv, S('00_Khoi_dong_Loading/6_hieu_ung/ui_loadingbar_1.png'), 'C', (0, -580), 1)
    fill = S('00_Khoi_dong_Loading/6_hieu_ung/ui_loadingbar_2.png'); fill = fill.crop((0, 0, int(fill.width*0.62), fill.height))
    cv.alpha_composite(fill, (int(W/2-S('00_Khoi_dong_Loading/6_hieu_ung/ui_loadingbar_2.png').width/2), int(H/2+580-fill.height/2)))
    text(cv, '62%', 48, TXT, (W/2, H/2+660)); return cv
def home():
    hb = '10_Trang_chu_Home/4_nen/bg_home.png'
    has = (OV and os.path.exists(os.path.join(OV, hb))) or os.path.exists(A + hb)
    cv = cover(hb if has else '00_Khoi_dong_Loading/4_nen/ui_BG.png')
    x, y, w, h = place(cv, S('08_Thang_Win/2_icon/ui_heart_currency.png'), 'TL', (190, -85), 1.1); text(cv, '24', 54, LIGHT, (x+w/2+42, y+h/2-2), True)
    place(cv, S('10_Trang_chu_Home/1_nut/btn_setting.png'), 'TR', (-90, -85), 1.1)
    place(cv, S('00_Khoi_dong_Loading/5_chu_logo/ui_logo.png'), 'TC', (0, -265), 0.5)
    px, py, pw, ph = place(cv, S('10_Trang_chu_Home/3_khung_popup/Ui_page_1.png'), 'C', (0, -50), 0.95)
    o = (px, py)
    place(cv, S('10_Trang_chu_Home/5_chu_logo/ui_title.png'), 'TC', (0, -110), 1.1, o, pw, ph)
    text(cv, 'Chapter 1', 56, TXT, (px+pw/2, py+62)); text(cv, '1/5', 36, TXT, (px+pw/2, py+ph-60))
    states = ['done', 'done', 'current', 'locked']; names = ['Weekend Escape', 'Beach Day', 'Road Trip', 'Camping']
    spr = {'done': '10_Trang_chu_Home/3_khung_popup/ui_photo.png', 'current': '10_Trang_chu_Home/3_khung_popup/thumbnail_level_unlock.png', 'locked': '10_Trang_chu_Home/3_khung_popup/ui_lock_level_nolock.png'}
    for i, ((sx, sy), st) in enumerate(zip([(-190, 185), (190, 185), (-190, -265), (190, -265)], states)):
        ccx, ccy = px+pw/2+sx, py+ph/2-sy  # card root centre (300x420)
        fr = S(spr[st]); fw, fh = int(fr.width*1.05), int(fr.height*1.05)
        fx, fy = int(ccx-fw/2), int(ccy-30-fh/2); cv.alpha_composite(fr.resize((fw, fh), Image.LANCZOS), (fx, fy))
        b = S('10_Trang_chu_Home/3_khung_popup/ui_lv_holder.png'); bw, bh = int(b.width*.9), int(b.height*.9)
        cv.alpha_composite(b.resize((bw, bh), Image.LANCZOS), (int(fx+40-bw/2), int(fy+40-bh/2))); text(cv, str(i+1), 46, TXT, (fx+40, fy+48))
        if st == 'locked': place(cv, S('10_Trang_chu_Home/1_nut/ic_lock_btn.png'), 'C', (0, 10), 1.2, (fx, fy), fw, fh)
        else:
            for k in range(3):
                st_im = S('08_Thang_Win/2_icon/ic_heart.png' if (st == 'done' or k == 0) else '08_Thang_Win/2_icon/ic_heart_grey.png').resize((62, 62))
                cv.alpha_composite(st_im, (int(fx+fw/2+(k-1)*68-31), int(fy+fh-30-31-(7 if k == 1 else 0))))
        text(cv, names[i], 38, TXT, (ccx, ccy+210-26))
    place(cv, S('10_Trang_chu_Home/1_nut/btn_prev.png'), 'C', (-470, -50), 1)
    place(cv, S('10_Trang_chu_Home/1_nut/btn_next.png'), 'C', (470, -50), 1)
    place(cv, S('10_Trang_chu_Home/1_nut/btn_sticker.png'), 'BL', (130, 190), 0.8)
    x, y, w, h = place(cv, S('10_Trang_chu_Home/1_nut/btn_play.png'), 'BC', (40, 190), 1); text(cv, 'Level 3', 64, LIGHT, (x+w/2, y+h/2-8), True)
    return cv
a, b = loading(), home()
o = Image.new('RGB', (W*2+40, H), 'white'); o.paste(a, (0, 0)); o.paste(b, (W+40, 0)); o.resize((o.width//2, o.height//2), Image.LANCZOS).save(sys.argv[1])
