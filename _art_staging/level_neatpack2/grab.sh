# grab.sh <dst.png> : decode newest JS tool-result file into dst
f=$(ls -t /c/Users/ngman/.claude/projects/D--Unity-Neat-Pack-It--claude-worktrees-art-reskin-l11-25-720889/*/tool-results/mcp-Claude_Browser-javascript_tool-*.txt | head -1)
py -P ../../Tools/art/decode_b64.py "$f" "$1"
