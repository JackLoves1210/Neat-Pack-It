#!/usr/bin/env bash
# Play test gộp một lệnh: làm mới Unity -> (Build) -> Play -> bot chạy từng level -> thoát Play
# -> ghép ảnh -> ghi một dòng vào Tools/playtest_log.md.
#
#   bash Tools/playtest.sh [--build] [--note "ghi chú"] <thứ tự chơi>:<số file lời giải> ...
#   bash Tools/playtest.sh ch1                      # cả chapter 1 (6 level)
#   bash Tools/playtest.sh --build 2:004 6:024      # Build trước, rồi chạy Level 2 và Level 6
#
# <thứ tự chơi> = số Level hiện trong game; <số file lời giải> = Tools/solutions/sol_###.txt.
# Cần Unity đang mở project và KHÔNG ở Play. Ảnh từng level: Tools/out/l<n>_{start,merged,before_last,decor,win}.png (1080x1920).
# Ảnh ghép: Tools/out/playtest_<giờ>_{start,before_last,decor}.png (mỗi level 540x960, 3 cột).
cd "$(dirname "$0")/.." || exit 1
M=".claude/skills/unity-game-from-design/scripts/unity_mcp.py"
BUILD=0; NOTE=""; LEVELS=()
while [ $# -gt 0 ]; do
  case "$1" in
    --build) BUILD=1;;
    --note) shift; NOTE="$1";;
    ch1) LEVELS+=(1:001 2:004 3:002 4:022 5:023 6:024);;
    *) LEVELS+=("$1");;
  esac; shift
done
[ ${#LEVELS[@]} -eq 0 ] && { echo "Thiếu level. Ví dụ: bash Tools/playtest.sh ch1"; exit 1; }

u() { timeout "$1" py $M "${@:2}" 2>&1 | tail -1; }
playing=$(u 30 code Tools/unity/run_in_background.cs)
[ "$playing" = "playing=True" ] && { echo "Unity đang ở Play: thoát Play trước."; exit 1; }
u 180 call refresh_unity '{}' >/dev/null
for i in 1 2 3 4 5 6 7 8 9 10; do r=$(u 40 code Tools/unity/editor_ready.cs); case "$r" in *compiling=False*) break;; esac; done
if [ $BUILD -eq 1 ]; then u 280 call execute_menu_item '{"menu_path":"MakeItFit/Build Game"}' >/dev/null; fi
ERR=$(u 60 call read_console '{"action":"get","types":["error"],"count":5}' | grep -o 'Retrieved [0-9]* log' | grep -o '[0-9]*')
echo "console errors: ${ERR:-?}"

u 60 call manage_editor '{"action":"play"}' >/dev/null
for i in 1 2 3 4 5 6; do [ "$(u 30 code Tools/unity/run_in_background.cs)" = "playing=True" ] && break; done
for i in $(seq 1 20); do case "$(u 30 code Tools/unity/state.cs)" in *HomeScreen*) break;; esac; sleep 2; done; sleep 3   # Home phải mở xong mới PlayLevel được

RES=""; NUMS=""
for p in "${LEVELS[@]}"; do
  n=${p%%:*}; s=${p##*:}
  out=$(SNAP=${SNAP:-1080x1920} py Tools/playsol.py "$n" "Tools/solutions/sol_$s.txt" 2>&1 | tail -3)
  case "$out" in *WinOverlay*) w=win;; *) w=FAIL;; esac
  echo "Level $n (sol_$s): $w"; RES="$RES L$n=$w"; NUMS="$NUMS $n"
  u 30 code Tools/unity/hide_win.cs >/dev/null
done
u 60 call manage_editor '{"action":"stop"}' >/dev/null
ERR2=$(u 60 call read_console '{"action":"get","types":["error"],"count":5}' | grep -o 'Retrieved [0-9]* log' | grep -o '[0-9]*')

STAMP=$(date +%Y%m%d_%H%M)
py -I - "$STAMP" $NUMS <<'EOF'
import sys, os
from PIL import Image
stamp, nums = sys.argv[1], sys.argv[2:]
for kind in ('start', 'before_last', 'decor'):
    ims = [Image.open(f'Tools/out/l{n}_{kind}.png').convert('RGB').resize((540, 960)) for n in nums if os.path.exists(f'Tools/out/l{n}_{kind}.png')]
    if not ims: continue
    cols = min(3, len(ims)); rows = (len(ims) + cols - 1) // cols
    s = Image.new('RGB', (cols * 550 - 10, rows * 970 - 10), (255, 255, 255))
    for j, im in enumerate(ims): s.paste(im, ((j % cols) * 550, (j // cols) * 970))
    s.save(f'Tools/out/playtest_{stamp}_{kind}.png')
EOF
HEAD=$(git rev-parse --short HEAD)
[ -f Tools/playtest_log.md ] || printf '# Nhật ký play test\n\nMỗi dòng = một lần chạy `bash Tools/playtest.sh`. Trước khi chạy lại, xem dòng cuối: nếu art/code của level chưa đổi từ lần đó thì dùng lại ảnh ghép.\n\n| Lúc | HEAD | Build | Kết quả | Lỗi Console (trước/sau) | Ảnh ghép | Ghi chú |\n|---|---|---|---|---|---|---|\n' > Tools/playtest_log.md
echo "| $(date '+%Y-%m-%d %H:%M') | $HEAD | $BUILD |$RES | ${ERR:-?}/${ERR2:-?} | Tools/out/playtest_${STAMP}_*.png | $NOTE |" >> Tools/playtest_log.md
echo "sheets: Tools/out/playtest_${STAMP}_{start,before_last,decor}.png"
