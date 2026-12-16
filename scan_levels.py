#!/usr/bin/env python3
"""Quét level của Neat Pack và xuất bảng Markdown. Không cần cài thêm thư viện.

  python scan_levels.py                      # chạy ở gốc repo -> levels_info.md
  python scan_levels.py D:/path/Neat-Pack-It # chỉ định gốc repo
  python scan_levels.py . -o Design/levels_info.md
"""
import argparse
import json
import re
import sys
from pathlib import Path


def read_json(path):
    return json.loads(path.read_text(encoding="utf-8-sig"))


def load_meta(root):
    """stageId -> (tên, độ khó). Ưu tiên chapters.json, thiếu tên thì lấy merge_book.md."""
    meta = {}
    book = root / "Design" / "merge_book.md"
    if book.exists():
        pat = r'^## L\d+ · (\S+) — "([^"]+)"'
        for sid, name in re.findall(pat, book.read_text(encoding="utf-8"), re.M):
            meta[sid] = (name, None)
    chapters = root / "Design" / "chapters.json"
    if chapters.exists():
        for ch in read_json(chapters).get("chapters", []):
            for lv in ch.get("levels", []):
                sid = lv.get("stageId")
                if sid:
                    old = meta.get(sid, ("", None))
                    meta[sid] = (lv.get("name") or old[0], lv.get("difficulty"))
    return meta


def item(def_id):
    return re.sub(r"_\d+x\d+$", "", def_id)


def formula(rule):
    arrow = " ↔ " if rule.get("isBidirectional") else " → "
    left = arrow.join(item(x) for x in rule.get("inputs", []))
    right = " + ".join(item(x) for x in rule.get("outputs", [])) or "(không ra món)"
    return f"{left} = {right}"


def cell(value):
    return str(value).replace("|", "\\|")


def row(path, meta):
    d = read_json(path)
    num = int(re.search(r"(\d+)$", path.stem).group(1))
    sid = d.get("stageId", "")
    name, diff = meta.get(sid, ("", None))
    boards = [g for g in d["grids"] if g["id"] != "inventory"]
    tray = next((g for g in d["grids"] if g["id"] == "inventory"), None)

    sizes = "; ".join(f"{g['width']}x{g['height']}" for g in boards)
    cells = sum(g["width"] * g["height"] - len(g.get("inactive") or []) for g in boards)
    merges = sum(1 for s in d.get("solution", []) if s.startswith("combine:"))
    return [
        num, name, sid, path.stem,
        "" if diff is None else f"{diff:g}".replace(".", ","),
        sizes, cells,
        f"{tray['width']}x{tray['height']}" if tray else "",
        len(d.get("blocks", [])), merges,
        "<br>".join(cell(formula(r)) for r in d.get("rules", [])),
    ]


def main():
    ap = argparse.ArgumentParser(description=__doc__,
                                 formatter_class=argparse.RawDescriptionHelpFormatter)
    ap.add_argument("root", nargs="?", default=".", type=Path, help="gốc repo")
    ap.add_argument("-o", "--out", default=Path("levels_info.md"), type=Path)
    a = ap.parse_args()

    folder = a.root / "Assets" / "_Game" / "Levels"
    files = sorted(p for p in folder.glob("level_*.json") if re.fullmatch(r"level_\d+", p.stem))
    if not files:
        sys.exit(f"Không thấy level_*.json trong {folder.resolve()}\n"
                 "Hãy chạy ở gốc repo hoặc truyền đường dẫn repo vào.")

    meta = load_meta(a.root)
    header = ["Level", "Tên level", "Stage ID", "File", "Độ khó", "Kích thước khung",
              "Số ô khung", "Khay", "Số món ban đầu", "Số lần ghép", "Công thức ghép"]
    lines = ["# Thông tin các level", "",
             "| " + " | ".join(header) + " |",
             "|" + "---|" * len(header)]
    errors = []
    for p in files:
        try:
            r = row(p, meta)
        except Exception as e:
            errors.append(f"{p.name}: {type(e).__name__}: {e}")
            continue
        r[1] = cell(r[1])
        lines.append("| " + " | ".join(map(str, r)) + " |")

    a.out.parent.mkdir(parents=True, exist_ok=True)
    a.out.write_text("\n".join(lines) + "\n", encoding="utf-8")
    for e in errors:
        print("LỖI", e)
    print(f"OK: {len(files) - len(errors)}/{len(files)} level -> {a.out.resolve()}")


if __name__ == "__main__":
    if hasattr(sys.stdout, "reconfigure"):
        sys.stdout.reconfigure(encoding="utf-8")
    main()
