"""Bot chơi lại lời giải trong Unity (Play mode, qua Unity MCP) và chụp 4 ảnh vào Tools/out/.

Dùng (từ gốc project, Unity đang mở + MCP server http://127.0.0.1:8080):
  python .claude/skills/unity-game-from-design/scripts/unity_mcp.py call manage_editor '{"action":"play"}'
  python .claude/skills/unity-game-from-design/scripts/unity_mcp.py code Tools/unity/run_in_background.cs
  python Tools/playsol.py <số level, từ 1> Tools/solutions/sol_###.txt
  python .claude/skills/unity-game-from-design/scripts/unity_mcp.py code Tools/unity/hide_win.cs   # đóng PopupWin trước level kế

File lời giải = output của bot Sim (`cd Sim && dotnet run -- ../Assets/_Game/Levels/level_###.json > ...`):
dòng 1 tiêu đề, mỗi dòng sau "ghép: kéo A lên B", "rác: bỏ A" (kéo vào thùng rác) hoặc "đặt A vào Grid_X(x,y)".
Ảnh: l<n>_start / _merged (sau lần ghép cuối) / _before_last / _decor (chờ bấm chụp) / _win.png
"""
import os,re,subprocess,sys,tempfile,time
ROOT=os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
TOOLS=os.path.join(ROOT,'Tools')
M=[sys.executable,os.path.join(ROOT,'.claude','skills','unity-game-from-design','scripts','unity_mcp.py')]
OUT=os.path.join(TOOLS,'out'); os.makedirs(OUT,exist_ok=True)
TMP=os.path.join(tempfile.gettempdir(),'neatpack_ps.cs')
tpl=open(sys.argv[3] if len(sys.argv)>3 else os.path.join(TOOLS,'unity','drag.cs'),encoding='utf-8').read()
def run(*a): return subprocess.run(M+list(a),capture_output=True,text=True,encoding='utf-8',cwd=ROOT).stdout.strip()
def code(src):
    open(TMP,'w',encoding='utf-8').write(src); return run('code',TMP)
SW,SH=os.environ.get('SNAP','540x960').split('x')
def snap(name): run('snapshot',SW,SH,os.path.join(OUT,name).replace('\\','/'))
n=int(sys.argv[1]); sol=open(sys.argv[2],encoding='utf-8').read().splitlines()[1:]
print(code(f'LevelManager.Ins.PlayLevel({n-1}); return "play";')); time.sleep(7)   # chờ intro level
# Tắt đọc chuột thật để chuột/Editor không chen vào thao tác giả lập
print(code('var bv = GameController.Ins.Board; typeof(PuzzleBoardView).GetField("pollPointer", System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public).SetValue(bv, false); return "pollPointer off";'))
snap(f'l{n}_start.png')
steps=[l.strip() for l in sol if l.strip()]
nm=sum(1 for l in steps if l.startswith('ghép'))
for i,l in enumerate(steps):
    m=re.match(r'ghép: kéo (\S+) lên (\S+)',l)
    if m: src,tgt,x,y=m[1],m[2],0,0
    elif l.startswith('rác: bỏ '): src,tgt,x,y=l.split()[-1],'TRASH',0,0
    else:
        m=re.match(r'đặt (\S+) vào (Grid_\w+)\((-?\d+), ?(-?\d+)\)',l); src,tgt,x,y=m[1],m[2],m[3],m[4]
    s=tpl.replace('SRC',src).replace('TGT',tgt).replace('XX',str(x)).replace('YY',str(y))
    print(code(s)); time.sleep(1.2)
    if i==nm-1: snap(f'l{n}_merged.png')
    if i==len(steps)-2: snap(f'l{n}_before_last.png')
time.sleep(2)
print(code(open(os.path.join(TOOLS,'unity','state.cs'),encoding='utf-8').read())[:400])
snap(f'l{n}_decor.png')   # đồ trang trí + nút máy ảnh chờ bấm
time.sleep(5); print(code(open(os.path.join(TOOLS,'unity','shoot.cs'),encoding='utf-8').read())); time.sleep(3)   # bấm chụp
snap(f'l{n}_win.png')
