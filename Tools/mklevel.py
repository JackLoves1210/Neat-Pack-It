
import io,json,sys
def level(stage, grids, defs, blocks, rules, path):
    d={"stageId":stage,
       "grids":[{"id":g[0],"width":g[1],"height":g[2],"inactive":g[3] if len(g)>3 else []} for g in grids],
       "defs":[{"id":x,"width":int(x.rsplit('_',1)[1].split('x')[0]),"height":int(x.rsplit('_',1)[1].split('x')[1]),"cells":[]} for x in defs],
       "blocks":[{"def":b[0],"grid":"inventory","x":b[1],"y":b[2]} for b in blocks],
       "rules":[{"inputs":[r[0],r[1]],"outputs":[r[2]],"isBidirectional":r[3]} for r in rules]}
    io.open(path,'w',encoding='utf-8').write(json.dumps(d,indent=2,ensure_ascii=False))

def pack(W,H,names,locked=()):
    items=[(n,int(n.rsplit('_',1)[1].split('x')[0]),int(n.rsplit('_',1)[1].split('x')[1])) for n in names]
    order=sorted(range(len(items)),key=lambda i:-items[i][1]*items[i][2])
    g=[[0]*W for _ in range(H)]; res={}
    def fits(x,y,w,h): return x+w<=W and y+h<=H and all(g[y+j][x+i]==0 for i in range(w) for j in range(h))
    def put(x,y,w,h,v):
        for i in range(w):
            for j in range(h): g[y+j][x+i]=v
    def solve(k):
        if k==len(order): return True
        i=order[k]; n,w,h=items[i]
        for y in range(H-h,-1,-1):
            for x in range(W-w+1):
                if fits(x,y,w,h):
                    put(x,y,w,h,1); res[i]=(x,y)
                    if solve(k+1): return True
                    put(x,y,w,h,0)
        return False
    assert solve(0), ("no pack",W,H)
    return [(items[i][0],)+res[i] for i in range(len(items))]

def level2(stage, grids, tray, names, extra_defs, rules, path, locked=(), uses=None, defuses=None):
    uses=uses or {}; defuses=defuses or {}
    blocks=pack(tray[0],tray[1],names)
    alld=[]
    for x in list(names)+list(extra_defs):
        if x not in alld: alld.append(x)
    def wh(x): a=x.rsplit('_',1)[1].split('x'); return int(a[0]),int(a[1])
    d={"stageId":stage,
       "grids":[{"id":g[0],"width":g[1],"height":g[2],"inactive":g[3] if len(g)>3 else []} for g in grids]+[{"id":"inventory","width":tray[0],"height":tray[1],"inactive":[]}],
       "defs":[dict(id=x,width=wh(x)[0],height=wh(x)[1],cells=[],usableTimes=defuses.get(x,0)) for x in alld],
       "blocks":[],
       "rules":[{"inputs":[r[0],r[1]],"outputs":list(r[2]) if isinstance(r[2],(list,tuple)) else [r[2]],"isBidirectional":r[3]} for r in rules]}
    seen={}
    for (n,x,y) in blocks:
        k=seen.get(n,0); seen[n]=k+1
        b={"def":n,"grid":"inventory","x":x,"y":y}
        u=uses.get(n)
        if u: b["usableTimes"]=u
        if n in locked: b["locked"]=True
        d["blocks"].append(b)
    io.open(path,'w',encoding='utf-8').write(json.dumps(d,indent=2,ensure_ascii=False))
    print(path, blocks)
