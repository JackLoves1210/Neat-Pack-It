"""Dựng thử Home 6 thẻ đúng số liệu GameBuilder.BuildHome/BuildLevelCard (không xoay thẻ, chữ Arial)."""
import sys
src = open('mock.py', encoding='utf-8').read().split('\na, b = loading(), home()')[0]
sys.argv = [sys.argv[0], sys.argv[1], 'out']; exec(src)
from PIL import ImageOps
P = '10_Trang_chu_Home/6_home6/'; T = '10_Trang_chu_Home/7_thumb/'
CS = 0.7
cv = cover('10_Trang_chu_Home/4_nen/bg_home.png')
x, y, w, h = place(cv, S('08_Thang_Win/2_icon/ui_heart_currency.png'), 'TL', (190, -85), 1.1); text(cv, '24', 54, LIGHT, (x+w/2+42, y+h/2-2), True)
place(cv, S('10_Trang_chu_Home/1_nut/btn_setting.png'), 'TR', (-90, -85), 1.1)
place(cv, S('00_Khoi_dong_Loading/5_chu_logo/ui_logo.png'), 'TC', (0, -170), 0.4)
x, y, w, h = place(cv, S(P+'ribbon.png'), 'C', (0, 570), 0.72); text(cv, 'Chapter 1 · Suitcase', 44, TXT, (x+w/2, y+h/2-4))
names = ['WEEKEND ESCAPE', 'DREAMY GETAWAY', 'MAKEUP BOX', 'DUCK SUITCASE', 'GIFT WITH LOVE', 'COZY SLEEPOVER']
rows = [290, -85, -460]
for i in range(6):
    st = 'done' if i == 0 else 'current' if i == 1 else 'locked'
    fr = S(P + ('card_frame_current.png' if st == 'current' else 'card_frame.png'))
    fw, fh = int(fr.width*CS), int(fr.height*CS)
    cx, cy = W/2 + (-185 if i % 2 == 0 else 185), H/2 - rows[i//2]
    th = S(T + f'thumb_{i+1:03d}.png')
    if st == 'locked': th = ImageOps.grayscale(th.convert('RGB')).convert('RGBA')
    tw, thh = int(362*CS+8), int(306*CS+8)
    cv.alpha_composite(th.resize((tw, thh), Image.LANCZOS), (int(cx-tw/2), int(cy-40*CS-thh/2)))
    cv.alpha_composite(fr.resize((fw, fh), Image.LANCZOS), (int(cx-fw/2), int(cy-fh/2)))
    o = (cx-fw/2, cy-fh/2)
    place(cv, S(P + ('tape_pink.png' if i % 2 == 0 else 'tape_mint.png')), 'TC', (20, 0), 0.36, o, fw, fh)
    x, y, w, h = place(cv, S(P+'card_tag.png'), 'TL', (42, -38), 0.5, o, fw, fh); text(cv, str(i+1), 46, TXT, (x+w/2, y+h/2+2))
    bx, by = (181*CS - 20), ((40-153)*CS + 24)
    b = S(P + {'done': 'badge_check.png', 'current': 'badge_play.png', 'locked': 'badge_adlock.png'}[st])
    place(cv, b, "C", (bx, by), 0.5, o, fw, fh)
    text(cv, names[i], 26, TXT, (cx, cy + 175.5*CS))
text(cv, '1/28', 30, TXT, (W/2, H/2+672))
place(cv, S('10_Trang_chu_Home/1_nut/btn_prev.png'), 'C', (-470, -85), 1)
place(cv, S('10_Trang_chu_Home/1_nut/btn_next.png'), 'C', (470, -85), 1)
place(cv, S('10_Trang_chu_Home/1_nut/btn_sticker.png'), 'BL', (130, 150), 0.8)
x, y, w, h = place(cv, S('10_Trang_chu_Home/1_nut/btn_play.png'), 'BC', (40, 150), 1); text(cv, 'Level 2', 64, LIGHT, (x+w/2, y+h/2-8), True)
cv.convert('RGB').resize((540, 960), Image.LANCZOS).save(sys.argv[1])
