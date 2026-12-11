# Sửa khung món khi tên sprite (name_WxH) sai so với hình thật, rồi đặt lại món đó vào chỗ trống trong khay.
#   py Tools/fixdef.py <level.json> <defId> <W>x<H>
import io, json, sys
path, did, wh = sys.argv[1], sys.argv[2], sys.argv[3]
W, H = (int(v) for v in wh.split('x'))
d = json.load(io.open(path, encoding='utf-8'))
defs = {x['id']: x for x in d['defs']}
defs[did]['width'], defs[did]['height'] = W, H
def cells(x):
    return [tuple(map(int, c.split(','))) for c in x['cells']] if x.get('cells') else [(i, j) for i in range(x['width']) for j in range(x['height'])]
inv = next(g for g in d['grids'] if g['id'] == 'inventory')
gw, gh = inv['width'], inv['height']
occ = set()
for b in d['blocks']:
    if b['grid'] == 'inventory' and b['def'] != did:
        occ |= {(b['x'] + i, b['y'] + j) for i, j in cells(defs[b['def']])}
for b in d['blocks']:
    if b['def'] != did: continue
    sh = cells(defs[did])
    spot = next(((x, y) for y in range(gh) for x in range(gw)
                 if all(0 <= x + i < gw and 0 <= y + j < gh and (x + i, y + j) not in occ for i, j in sh)), None)
    if spot is None: raise SystemExit('không còn chỗ trong khay')
    b['x'], b['y'] = spot
    occ |= {(spot[0] + i, spot[1] + j) for i, j in sh}
    print(did, '->', spot)
io.open(path, 'w', encoding='utf-8').write(json.dumps(d, indent=2, ensure_ascii=False))
