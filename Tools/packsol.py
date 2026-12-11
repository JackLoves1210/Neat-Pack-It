# Lời giải cho level quá lớn với bot Sim: làm các lần ghép cho trước, bỏ rác, rồi xếp mọi món còn lại lên bảng (backtracking).
#   python Tools/packsol.py 34 "batdungthoc_1x1>oromgamai_2x2" "khayxopdungtrungtrong_2x2>oromtrungga_2x2" ...
#   Không đưa ghép nào: lấy dãy ghép từ "Lời giải" trong merge_book (--mb).  Ghi Tools/solutions/sol_###.txt
# Rule công cụ (input có trong output) và usableTimes được tính như PuzzleRules. Món rác tự sinh dòng "rác: bỏ X".
import io, json, re, sys

def load(n):
    return json.load(io.open(f'Assets/_Game/Levels/level_{n:03d}.json', encoding='utf-8'))

def mb_combos(n):
    s = io.open('Design/merge_book.md', encoding='utf-8').read()
    sec = [x for x in re.split(r'\n(?=## L\d+ )', s) if re.match(rf'## L{n} ', x)][0]
    sol = sec.split('Lời giải', 1)[1]
    return [f'{a}>{b}' for a, b in re.findall(r'kéo `([^`]+)` lên `([^`]+)`', sol)]

def cells_of(d):
    if d.get('cells'): return [tuple(int(v) for v in c.split(',')) for c in d['cells']]
    return [(x, y) for y in range(d['height']) for x in range(d['width'])]

def main():
    n = int(sys.argv[1]); combos = sys.argv[2:]
    if combos == ['--mb'] or not combos: combos = mb_combos(n)
    L = load(n); defs = {d['id']: d for d in L['defs']}
    items = []   # [def, uses]
    for b in L['blocks']:
        items.append([b['def'], b.get('usableTimes') or defs[b['def']].get('usableTimes', 0)])
    steps = []
    def take(i):
        for k, it in enumerate(items):
            if it[0] == i: return k
        raise SystemExit(f'không còn {i} để ghép')
    for c in combos:
        a, b = c.split('>')
        rule = next((r for r in L['rules'] if r['inputs'] == [a, b] or (r['isBidirectional'] and r['inputs'] == [b, a])), None)
        if not rule: raise SystemExit(f'không có rule {a} -> {b}')
        hits = [r for r in L['rules'] if r['inputs'] == rule['inputs']]
        ka, kb = take(a), take(b)
        if len(hits) > 1:   # công cụ dùng N lần: lần thứ k chọn rule thứ k
            for k in (kb, ka):
                d = defs[items[k][0]]
                if d.get('usableTimes', 0) > 0 and items[k][0] in hits[0]['outputs']:
                    rule = hits[min(d['usableTimes'] - items[k][1], len(hits) - 1)]; break
        outs = list(rule['outputs'])
        keep = {}
        for k in (kb, ka):
            nm = items[k][0]
            if nm in outs:
                outs.remove(nm)
                if items[k][1] > 0:
                    items[k][1] -= 1
                    keep[k] = items[k][1] > 0
                else: keep[k] = True
            else: keep[k] = False
        for k in sorted((ka, kb), reverse=True):
            if not keep[k]: items.pop(k)
        steps.append(f'ghép: kéo {a} lên {b}')
        for o in outs:
            if defs[o].get('trash'): steps.append(f'rác: bỏ {o}')
            else: items.append([o, defs[o].get('usableTimes', 0)])
    # xếp lên bảng
    grids = [g for g in L['grids'] if g['id'] != 'inventory']
    free = {}
    for g in grids:
        ina = {tuple(int(v) for v in c.split(',')) for c in g.get('inactive', [])}
        for y in range(g['height']):
            for x in range(g['width']):
                if (x, y) not in ina: free[(g['id'], x, y)] = g.get('tag')
    order = sorted(range(len(items)), key=lambda k: -len(cells_of(defs[items[k][0]])))
    used = set(); place = {}
    def fits(k, gid, px, py):
        d = defs[items[k][0]]
        for cx, cy in cells_of(d):
            key = (gid, px + cx, py + cy)
            if key not in free or key in used or free[key] != d.get('tag'): return None
        return [(gid, px + cx, py + cy) for cx, cy in cells_of(d)]
    def solve(i):
        if i == len(order): return True
        k = order[i]
        for g in grids:
            for py in range(-3, g['height']):
                for px in range(-3, g['width']):
                    cs = fits(k, g['id'], px, py)
                    if not cs: continue
                    used.update(cs); place[k] = (g['id'], px, py)
                    if solve(i + 1): return True
                    used.difference_update(cs)
        return False
    if not solve(0): raise SystemExit('không xếp được lên bảng: ' + ', '.join(i[0] for i in items))
    for k in sorted(place, key=lambda k: (place[k][0], place[k][2], place[k][1])):
        g, x, y = place[k]; steps.append(f'đặt {items[k][0]} vào {g}({x},{y})')
    out = f'Tools/solutions/sol_{n:03d}.txt'
    io.open(out, 'w', encoding='utf-8').write(f'level_{n:03d}.json ({L["stageId"]}): THẮNG sau {len(steps)} bước (packsol: ghép theo dãy cho trước + xếp bảng)\n' + ''.join(f'    {s}\n' for s in steps))
    print(io.open(out, encoding='utf-8').read())

main()
