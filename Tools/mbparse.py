# Sinh level_###.json từ Design/merge_book.md (bảng, khay, công thức), rồi vá những gì merge_book không ghi rõ.
#   python Tools/mbparse.py 31                       -> ghi Assets/_Game/Levels/level_031.json
#   python Tools/mbparse.py 29 --cells huoucaocodochoi_2x2=0,0:1,0:0,1 --tray 5x4
# Tự hiểu: (dùng N lần) trên món khay -> blocks[].usableTimes, trên món ra -> defs[].usableTimes; (KHÓA) -> locked;
# (rác) -> defs[].trash; (tag X) trên món và "GridId WxH tag X" trên bảng -> tag. Rule ✗ (thiếu món) vẫn ghi, vô hại.
# Món có [số ô] < W*H thì BẮT BUỘC truyền --cells (x,y với y lên, (0,0) = dưới-trái), không thì báo lỗi.
# Lưới có ô tắt ("(9 ô)") thì truyền --inactive Grid_1=4,1:... ; khay mặc định theo merge_book, đổi bằng --tray WxH.
import io, json, re, sys, os
sys.path.insert(0, os.path.dirname(__file__))
from mklevel import level2

ITEM = r'`([^`]+)`\[(\d+)\]((?: giữ lại)?)(?: \(([^)]*)\))?'

def section(n):
    s = io.open('Design/merge_book.md', encoding='utf-8').read()
    for sec in re.split(r'\n(?=## L\d+ )', s):
        if re.match(rf'## L{n} ', sec): return sec
    raise SystemExit(f'không thấy L{n} trong merge_book')

def wh(x): a = x.rsplit('_', 1)[1].split('x'); return int(a[0]), int(a[1])

def parse(n):
    sec = section(n)
    stage = re.match(r'## L\d+ · (\S+)', sec)[1]
    grids = []
    for g in re.search(r'\*\*Bảng:\*\*[^—]*— (.*)', sec)[1].split(';'):
        m = re.match(r'\s*(\S+) (\d+)x(\d+)(?: \((\d+) ô\))?(?: tag (\S+))?', g)
        grids.append(dict(id=m[1], w=int(m[2]), h=int(m[3]), cells=int(m[4]) if m[4] else None, tag=m[5]))
    km = re.search(r'\*\*Khay (\d+)x(\d+):\*\* (.*?)  →', sec)
    tray = (int(km[1]), int(km[2]))
    blocks = []
    for name, cnt, _, ann in re.findall(ITEM, km[3]):
        blocks.append(dict(name=name, cells=int(cnt), ann=ann or ''))
    rules = []
    for line in sec.splitlines():
        m = re.match(r'\s+\d+\. (✗ )?' + ITEM + r' (→|⇄) ' + ITEM + r' ⇒ (.*)', line)
        if not m: continue
        a, b, bidir = m[2], m[7], m[6] == '⇄'
        outs = [dict(name=o[0], cells=int(o[1]), ann=o[3] or '') for o in re.findall(ITEM, m[11])]
        rules.append(dict(a=a, b=b, bidir=bidir, outs=outs))
    return stage, grids, tray, blocks, rules

def build(n, cells_patch=None, inactive=None, tray=None, out=None):
    stage, grids, mtray, blocks, rules = parse(n)
    cells_patch = cells_patch or {}; inactive = inactive or {}
    tray = tray or mtray
    uses, defuses, locked, tags, trash, sizes, deflocked = {}, {}, set(), {}, set(), {}, set()
    for b in blocks:
        sizes[b['name']] = b['cells']
        u = re.search(r'dùng (\d+) lần', b['ann'])
        if u: uses[b['name']] = int(u[1])
        if 'KHÓA' in b['ann']: locked.add(b['name'])
        t = re.search(r'tag (\S+)', b['ann'])
        if t: tags[b['name']] = t[1]
    for r in rules:
        for o in r['outs']:
            sizes.setdefault(o['name'], o['cells'])
            u = re.search(r'dùng (\d+) lần', o['ann'])
            if u: defuses[o['name']] = int(u[1])
            if 'rác' in o['ann']: trash.add(o['name'])
            if 'KHÓA' in o['ann']: deflocked.add(o['name'])   # thiết bị đổi trạng thái: vẫn khoá
    names = [b['name'] for b in blocks]
    extra = [x for r in rules for x in [r['a'], r['b']] + [o['name'] for o in r['outs']]]
    g2 = []
    for g in grids:
        ina = inactive.get(g['id'], [])
        if g['cells'] is not None and g['w'] * g['h'] - len(ina) != g['cells']:
            raise SystemExit(f"{g['id']}: merge_book ghi {g['cells']} ô, cần --inactive {g['id']}=x,y:...")
        g2.append((g['id'], g['w'], g['h'], ina))
    path = out or f'Assets/_Game/Levels/level_{n:03d}.json'
    level2(stage, g2, tray, names, extra,
           [(r['a'], r['b'], [o['name'] for o in r['outs']], r['bidir']) for r in rules],
           path, locked=locked, uses=uses, defuses=defuses)
    d = json.load(io.open(path, encoding='utf-8'))
    for g, src in zip(d['grids'], grids):
        if src['tag']: g['tag'] = src['tag']
    for x in d['defs']:
        w, h = x['width'], x['height']
        if x['id'] in cells_patch: x['cells'] = cells_patch[x['id']]
        elif sizes.get(x['id'], w * h) != w * h:
            raise SystemExit(f"{x['id']}: {sizes[x['id']]} ô trong khung {w}x{h}, cần --cells")
        if x['id'] in tags: x['tag'] = tags[x['id']]
        if x['id'] in trash: x['trash'] = True
        if x['id'] in deflocked: x['locked'] = True
    io.open(path, 'w', encoding='utf-8').write(json.dumps(d, indent=2, ensure_ascii=False))
    print(f'L{n} {stage}: {len(d["blocks"])} món, {len(d["rules"])} rule, uses={uses} defuses={defuses} locked={sorted(locked)} tags={tags} trash={sorted(trash)} deflocked={sorted(deflocked)}')

if __name__ == '__main__':
    args = sys.argv[1:]
    n = int(args.pop(0)); cells = {}; ina = {}; tray = None
    while args:
        k = args.pop(0); v = args.pop(0)
        if k == '--cells':
            name, c = v.split('='); cells[name] = c.split(':')
        elif k == '--inactive':
            gid, c = v.split('='); ina[gid] = c.split(':')
        elif k == '--tray':
            tray = tuple(int(x) for x in v.split('x'))
    build(n, cells, ina, tray)
