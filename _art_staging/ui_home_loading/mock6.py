"""mock6.py out.png — demo màn Home với 6 level / chapter (lưới 2x3 trên trang), dùng hàm vẽ của mock.py."""
import sys
src = open('mock.py', encoding='utf-8').read().split('\na, b = loading(), home()')[0]
sys.argv = [sys.argv[0], sys.argv[1], 'out']; exec(src)
P = '10_Trang_chu_Home/3_khung_popup/'
def home6():
    cv = cover('10_Trang_chu_Home/4_nen/bg_home.png')
    x, y, w, h = place(cv, S('08_Thang_Win/2_icon/ui_heart_currency.png'), 'TL', (190, -85), 1.1); text(cv, '24', 54, LIGHT, (x+w/2+42, y+h/2-2), True)
    place(cv, S('10_Trang_chu_Home/1_nut/btn_setting.png'), 'TR', (-90, -85), 1.1)
    place(cv, S('00_Khoi_dong_Loading/5_chu_logo/ui_logo.png'), 'TC', (0, -240), 0.42)
    # trang cao hơn: 0.95 ngang x 1.10 dọc
    pg = S(P + 'Ui_page_1.png'); pw, ph = int(pg.width*0.95), int(pg.height*1.10)
    px, py = int(W/2-pw/2), int(H/2+40-ph/2); cv.alpha_composite(pg.resize((pw, ph), Image.LANCZOS), (px, py))
    o = (px, py)
    place(cv, S('10_Trang_chu_Home/5_chu_logo/ui_title.png'), 'TC', (0, -110), 1.1, o, pw, ph)
    text(cv, 'Chapter 1 · Suitcase', 56, TXT, (px+pw/2, py+66)); text(cv, '1/7', 36, TXT, (px+pw/2, py+ph-48))
    states = ['done', 'done', 'current', 'locked', 'locked', 'locked']
    names = ['Weekend Escape', 'Dreamy Getaway', 'Makeup Box', 'Duck Suitcase', 'Gift With Love', 'Cozy Sleepover']
    spr = {'done': P+'ui_photo.png', 'current': P+'thumbnail_level_unlock.png', 'locked': P+'ui_lock_level_nolock.png'}
    SC = 0.88; top = py + 150; pitch = 358
    for i, st in enumerate(states):
        col, row = i % 2, i // 2
        ccx = px + pw/2 + (-195 if col == 0 else 195)
        fr = S(spr[st]); fw, fh = int(fr.width*SC), int(fr.height*SC)
        fx, fy = int(ccx-fw/2), int(top + row*pitch); cv.alpha_composite(fr.resize((fw, fh), Image.LANCZOS), (fx, fy))
        b = S(P+'ui_lv_holder.png'); bw, bh = int(b.width*.8), int(b.height*.8)
        cv.alpha_composite(b.resize((bw, bh), Image.LANCZOS), (int(fx+30-bw/2), int(fy+30-bh/2))); text(cv, str(i+1), 38, TXT, (fx+30, fy+37))
        if st == 'locked': place(cv, S('10_Trang_chu_Home/1_nut/ic_lock_btn.png'), 'C', (0, 8), 1.0, (fx, fy), fw, fh)
        else:
            for k in range(3):
                im = S('08_Thang_Win/2_icon/ic_heart.png' if (st == 'done' or k == 0) else '08_Thang_Win/2_icon/ic_heart_grey.png').resize((50, 50))
                cv.alpha_composite(im, (int(fx+fw/2+(k-1)*54-25), int(fy+fh-24-25-(6 if k == 1 else 0))))
        text(cv, names[i] if st != 'locked' else '???', 32, TXT, (ccx, fy+fh+22))
    place(cv, S('10_Trang_chu_Home/1_nut/btn_prev.png'), 'C', (-470, -40), 1)
    place(cv, S('10_Trang_chu_Home/1_nut/btn_next.png'), 'C', (470, -40), 1)
    place(cv, S('10_Trang_chu_Home/1_nut/btn_sticker.png'), 'BL', (130, 150), 0.8)
    x, y, w, h = place(cv, S('10_Trang_chu_Home/1_nut/btn_play.png'), 'BC', (40, 150), 1); text(cv, 'Level 3', 64, LIGHT, (x+w/2, y+h/2-8), True)
    return cv
h6 = home6(); h4 = Image.open('_after.png').crop((560, 0, 1100, 960))
o = Image.new('RGB', (540*2+30, 1010), 'white'); d = ImageDraw.Draw(o)
o.paste(h4, (0, 50)); o.paste(h6.convert('RGB').resize((540, 960), Image.LANCZOS), (570, 50))
d.text((270, 25), 'HIEN TAI: 4 level / chapter', font=F(26), fill=(0, 0, 0), anchor='mm'); d.text((840, 25), 'DEMO: 6 level / chapter', font=F(26), fill=(0, 0, 0), anchor='mm')
o.save(sys.argv[1]); h6.convert('RGB').save(sys.argv[1].replace('.png', '_full.png'))
