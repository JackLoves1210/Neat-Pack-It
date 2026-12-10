#!/usr/bin/env bash
# Compile thử code game (Assets/_Game/Scripts) với _Core + Unity DLL, KHÔNG cần mở/focus Unity.
# Dùng khi chưa có Unity MCP, hoặc để kiểm nhanh trước khi Unity import.
#
#   bash .claude/skills/unity-game-from-design/scripts/check-compile.sh [project_root] [source_dir]
#
# Cần: Unity đã mở project ít nhất một lần (có Library/ScriptAssemblies và GameCore.Editor.csproj),
# dotnet trên PATH. Không có lỗi = in "OK". Đây là kiểm tra cú pháp/kiểu, không thay Play Mode.
set -euo pipefail

ROOT="${1:-.}"
SRC="${2:-$ROOT/Assets/_Game/Scripts}"
cd "$ROOT"
ROOT_ABS="$(pwd -W 2>/dev/null || pwd)"

CSPROJ="GameCore.Editor.csproj"
[ -f "$CSPROJ" ] || { echo "Thiếu $CSPROJ — mở project bằng Unity một lần (Preferences > External Tools > Regenerate project files)." >&2; exit 2; }

EDITOR_DATA="$(grep -o '<HintPath>[^<]*UnityEngine\.dll</HintPath>' "$CSPROJ" | head -1 | sed 's#<HintPath>##; s#[\\/]Managed[\\/]UnityEngine[\\/]UnityEngine\.dll</HintPath>##')"
CSC="$EDITOR_DATA/DotNetSdkRoslyn/csc.dll"
[ -f "$CSC" ] || { echo "Không thấy csc của Unity: $CSC" >&2; exit 2; }

TMP="$(mktemp -d)"
trap 'rm -rf "$TMP"' EXIT
# dotnet trên Windows không hiểu /tmp của Git Bash -> đổi sang đường dẫn Windows.
TMPW="$TMP"
command -v cygpath >/dev/null 2>&1 && TMPW="$(cygpath -m "$TMP")"

{
  grep -o '<HintPath>[^<]*</HintPath>' "$CSPROJ" | sed 's#</\?HintPath>##g' | grep -v ScriptAssemblies
  for f in Library/ScriptAssemblies/*.dll; do
    case "$f" in *Assembly-CSharp*) ;; *) echo "$ROOT_ABS/$f" ;; esac
  done
  find Assets/Plugins -name "*.dll" -path "*Demigiant*" 2>/dev/null | sed "s#^#$ROOT_ABS/#"
  find Assets/Plugins -name "*.dll" -path "*Sirenix/Assemblies*" 2>/dev/null | sed "s#^#$ROOT_ABS/#"
} | sort -u | awk '{print "-r:\"" $0 "\""}' > "$TMP/refs.rsp"

find "$SRC" -name "*.cs" | sed 's#^#"#; s#$#"#' > "$TMP/src.rsp"
DEFINES="$(grep -o '<DefineConstants>[^<]*' "$CSPROJ" | head -1 | sed 's#<DefineConstants>##')"

OUT="$(dotnet "$CSC" -noconfig -nostdlib -nologo -langversion:9.0 -target:library \
  -nowarn:0169,0649,0414,1701,1702 -define:"$DEFINES" -out:"$TMPW/check.dll" \
  @"$TMPW/refs.rsp" @"$TMPW/src.rsp" 2>&1 || true)"

ERRORS="$(echo "$OUT" | grep -c 'error CS' || true)"
echo "$OUT" | grep 'error CS' | sed "s#$ROOT_ABS/##" | head -50 || true
if [ "$ERRORS" -gt 0 ] || [ ! -f "$TMP/check.dll" ]; then
  [ "$ERRORS" -gt 0 ] || echo "$OUT" | head -20
  echo "FAIL: $ERRORS lỗi compile"
  exit 1
fi
echo "OK: compile sạch ($(wc -l < "$TMP/src.rsp") file)"
