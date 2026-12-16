"""Neat Pack all-level regression. Run from any directory.

    python Tools/test_all_levels.py                    # every existing level
    python Tools/test_all_levels.py --chapter 5        # only Asia Hotpot
    python Tools/test_all_levels.py --level 109 --unity # one real Unity smoke test
    python Tools/test_all_levels.py --unity            # every level in Unity (slow)

Default: validate JSON/scene/config and replay the saved solutions using the
same PuzzleRules as the game. --unity additionally runs Board.PlayMove on every
move with accelerated DOTween playback; win callbacks are suppressed in this
test's Play Mode, so no coins, stars or photos are awarded. It does not visually
inspect the artwork, simulate real touch timing, or replace the trash test.
"""
from __future__ import annotations

import argparse
import collections
import concurrent.futures
import json
import os
import pathlib
import re
import struct
import subprocess
import sys
import tempfile
import time

ROOT = pathlib.Path(__file__).resolve().parents[1]
GAME = ROOT / "Assets/_Game"
REPORT = ROOT / "Tools/out/all_levels_test_report.json"

def read(p):
    return p.read_text(encoding="utf-8-sig")

def load(p):
    return json.loads(read(p))

def meta_guid(p):
    m = re.search(r"^guid:\s*([0-9a-f]{32})", read(pathlib.Path(str(p)+".meta")), re.M)
    if not m:
        raise ValueError(f"no GUID in {p}.meta")
    return m.group(1)

def asset_array(text, field):
    m = re.search(rf"^  {field}:\s*\n((?:  - .*\n)+)", text, re.M)
    if not m:
        raise ValueError(f"GameConfig missing {field}")
    return [re.search(r"guid: ([0-9a-f]{32})", line).group(1)
            if "guid:" in line else None for line in m.group(1).splitlines()]

def embedded_steps(model):
    result = []
    for step in model.get("solution") or []:
        op, value = step.split(":", 1)
        if op == "combine":
            a, b = value.split(">", 1)
            result.append(f"ghép: kéo {a} lên {b}")
        elif op == "discard":
            result.append(f"rác: bỏ {value}")
        elif op == "place":
            item, target = value.split("@", 1)
            grid, xy = target.split(":", 1)
            x, y = xy.split(",")
            result.append(f"đặt {item} vào {grid}({int(x)},{int(y)})")
        else:
            raise ValueError(f"unsupported embedded move: {step}")
    if not result:
        raise ValueError("missing embedded solution")
    return result

def sim_check(dll, level, sol):
    p = subprocess.run(["dotnet", str(dll), "--check", str(level), str(sol)],
                       cwd=ROOT, capture_output=True, text=True, encoding="utf-8", timeout=40)
    return p.returncode == 0 and bool(re.search(r": OK\s*$", p.stdout)), (p.stdout+p.stderr).strip()

def validate_level(entry, cfg, dll, scratch, strict_art):
    name = entry["file"]
    n = int(name.rsplit("_", 1)[1])
    level = GAME / "Levels" / f"{name}.json"
    scene = GAME / "Scenes/Levels" / f"Level_{n:03}.unity"
    art = GAME / "ScriptableObjects/LevelArt" / f"{name}.asset"
    items = GAME / "ScriptableObjects/LevelItems" / f"{name}.asset"
    sol = ROOT / "Tools/solutions" / f"sol_{n:03}.txt"
    row = {"file": name, "stageId": entry["stageId"], "chapter": entry["chapter"],
           "checks": {}, "errors": [], "warnings": []}
    def check(label, ok, message=""):
        row["checks"][label] = bool(ok)
        if not ok:
            row["errors"].append(message or label)
    try:
        model = load(level)
        check("stage_id", model["stageId"] == entry["stageId"], "stageId mismatch")
        defs = [x["id"] for x in model["defs"]]
        grids = [x["id"] for x in model["grids"]]
        check("unique_definitions", len(set(defs)) == len(defs))
        check("unique_grids", len(set(grids)) == len(grids) and "inventory" in grids)
        check("grid_dimensions", all(x["width"] > 0 and x["height"] > 0 for x in model["grids"]))
        check("item_dimensions", all(x["width"] > 0 and x["height"] > 0 for x in model["defs"]))
        check("block_references", all(x["def"] in defs and x["grid"] in grids for x in model["blocks"]))
        check("recipe_references", all(len(r["inputs"]) == 2 and
              all(i in defs for i in r["inputs"] + r["outputs"]) for r in model["rules"]))
        check("scene_exists", scene.is_file(), str(scene))
        check("scene_enabled", scene.relative_to(ROOT).as_posix() in cfg["enabled"], "scene not enabled in Build Settings")
        check("art_exists", art.is_file(), str(art))
        check("items_exists", items.is_file(), str(items))
        check("config_json_guid", n <= len(cfg["levels"]) and cfg["levels"][n-1] == meta_guid(level))
        if art.is_file():
            check("config_art_guid", n <= len(cfg["arts"]) and cfg["arts"][n-1] == meta_guid(art))
            at = read(art)
            check("art_stage_id", bool(re.search(rf"^  stageId: {re.escape(entry['stageId'])}\s*$", at, re.M)))
            if items.is_file():
                check("art_item_config_guid", bool(re.search(r"^  itemConfig: .*guid: "+meta_guid(items), at, re.M)))
            if not re.search(r"^  background: .*guid: ", at, re.M):
                row["warnings"].append("missing background sprite")
        if items.is_file():
            text = read(items)
            sprites = {m.group(1).strip(): "guid:" in m.group(2)
                       for m in re.finditer(r"^  - defId: (.*?)\n    sprite: (.*)$", text, re.M)}
            # Some old levels (e.g. L120) carry a shared recipe catalog. Only
            # require art for definitions reachable from the initial inventory.
            reachable = {b["def"] for b in model["blocks"]}
            while True:
                before = len(reachable)
                for rule in model["rules"]:
                    if set(rule["inputs"]) <= reachable:
                        reachable.update(rule["outputs"])
                if len(reachable) == before:
                    break
            missing = sorted(d for d in reachable if not sprites.get(d, False))
            if missing:
                row["warnings"].append("missing item sprites: "+", ".join(missing))
                if strict_art:
                    check("item_sprites", False, "missing item sprites")
            else:
                check("item_sprites", True)
        check("saved_solution_exists", sol.is_file(), str(sol))
        if sol.is_file():
            ok, detail = sim_check(dll, level, sol)
            check("saved_solution_replay", ok, detail)
        steps = embedded_steps(model)
        # Normalization only for deciding whether the two independent sources
        # are equal; both use the same verifier when they differ.
        normalize = lambda ls: [re.sub(r"\s+", "", x) for x in ls if x.strip()]
        if sol.is_file() and normalize(read(sol).splitlines()[1:]) == normalize(steps):
            check("embedded_solution_replay", row["checks"].get("saved_solution_replay", False))
        else:
            tmp = scratch / f"{name}.txt"
            tmp.write_text("embedded solution\n" + "\n".join(steps) + "\n", encoding="utf-8")
            ok, detail = sim_check(dll, level, tmp)
            check("embedded_solution_replay", ok, detail)
    except Exception as exc:
        row["errors"].append(str(exc))
    row["passed"] = not row["errors"]
    return row

def unity_smoke(rows, instance, timeout):
    # Reuse the tested bridge/lifecycle from the trash integration test.
    from test_trash import TrashTest
    bridge = TrashTest(instance, timeout, 1)
    selected = json.loads(bridge.mcp("select", instance))
    if not selected.get("success"):
        raise RuntimeError(f"Unity selection failed: {selected}")
    bridge.check("Editor ready at Loading", bridge.code(
        'return !UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode && '
        'UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="Loading";'))
    bridge.call("manage_editor", action="play")
    try:
        bridge.wait("UnityEngine.Application.runInBackground=true; "
                    "return LevelManager.Ins!=null && UnityEditor.EditorApplication.isPlaying && GameSceneLoader.Ins!=null && GameSceneLoader.Ins.currentSceneType==SceneType.Home && UIManager.Ins!=null && UIManager.Ins.GetUI<HomeScreen>()!=null && UIManager.Ins.GetUI<HomeScreen>().gameObject.activeInHierarchy && !ScreenWipe.Busy;",
                    "game initialized", board=False)
        for row in rows:
            if not row["passed"]:
                row["unity"] = "skipped: static validation failed"
                continue
            stage = json.dumps(row["stageId"])
            baseline = bridge.errors()
            try:
                result = bridge.code(f"int i=LevelManager.Ins.IndexOfStage({stage}); "
                                     "if(i<0)return false; LevelManager.Ins.PlayLevel(i); return true;")
                if result != "True":
                    raise RuntimeError("cannot open level: "+result)
                bridge.wait("var g=GameController.Ins; return g!=null && g.HasBoard && !g.IsBusy && "
                            f"LevelManager.Ins.IsPlaying && !ScreenWipe.Busy && g.Info.stageId=={stage};", f"{row['file']} loaded", board=False)
                actual = bridge.code("""
var gc=GameController.Ins; var bv=gc.Board; gc.ClockPaused=true;
var f=System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic;
// This test owns this Play Mode. Suppress only the final gameplay win callback,
// not rules / animation completion, so no save progress, coins or photo is written.
var win=typeof(PuzzleBoardView).GetField("OnWin",f);
if(win==null)return "missing win event";
win.SetValue(bv,null);
var lv=UnityEngine.JsonUtility.FromJson<LevelModel>(
    LevelManager.Ins.GetLevelJson(LevelManager.Ins.PlayingIndex).text);
var plan=PuzzleSolver.FollowSolution(bv.Rules,lv.solution);
if(plan==null)return "no valid embedded solution";
int moves=0;
foreach(var move in plan) {
    if(!bv.PlayMove(move))return "move failed "+moves+" "+move;
    DG.Tweening.DOTween.Complete(bv,true);
    if(bv.IsBusy)return "board busy after move "+moves;
    moves++;
}
return bv.Rules.IsWin ? "OK "+moves : "not win";
""")
                row["unity"] = actual
                if not actual.startswith("OK "):
                    raise RuntimeError(actual)
                if bridge.errors() - baseline:
                    raise RuntimeError("new Unity console error")
                print("[UNITY PASS]", row["file"], actual, flush=True)
            except Exception as exc:
                row["unity"] = "FAIL: "+str(exc)
                row["errors"].append(row["unity"])
                row["passed"] = False
                print("[UNITY FAIL]", row["file"], exc, flush=True)
    finally:
        bridge.call("manage_editor", action="stop")

def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument("--chapter", type=int)
    p.add_argument("--level", type=int, help="JSON file number (not play-order index)")
    p.add_argument("--jobs", type=int, default=min(4, os.cpu_count() or 1))
    p.add_argument("--strict-art", action="store_true")
    p.add_argument("--unity", action="store_true")
    p.add_argument("--instance", default="MakeItFit")
    p.add_argument("--timeout", type=float, default=40)
    args = p.parse_args()
    suffix = (f"_chapter_{args.chapter}" if args.chapter is not None else "") + (f"_level_{args.level:03}" if args.level is not None else "") + ("_unity" if args.unity else "")
    report_path = REPORT.with_name(REPORT.stem + suffix + REPORT.suffix)
    rows = []; errors = []; warnings = []
    started = time.monotonic()
    try:
        chapter_data = load(ROOT / "Design/chapters.json")
        chapters = chapter_data["chapters"]
        slots = chapter_data.get("levelsPerChapter", 6)
        entries = [dict(e, chapter=c["chapter"]) for c in chapters for e in c["levels"]]
        files = {x.stem for x in (GAME/"Levels").glob("level_*.json")}
        names = [e["file"] for e in entries]
        stages = [e["stageId"] for e in entries]
        if len(names) != len(set(names)) or len(stages) != len(set(stages)):
            errors.append("duplicate chapter level or stageId")
        if files != set(names):
            errors.append(f"chapter/JSON mismatch: unassigned={sorted(files-set(names))}, missing={sorted(set(names)-files)}")
        for c in chapters:
            if c["missing"] + len(c["levels"]) != slots:
                errors.append(f"chapter {c['chapter']} slot count mismatch")
        project_cfg = read(GAME/"ScriptableObjects/GameConfig.asset")
        hex_order = re.search(r"^  playOrder: ([0-9a-f]+)$", project_cfg, re.M).group(1)
        raw = bytes.fromhex(hex_order)
        order = [x[0] for x in struct.iter_unpack("<i", raw)]
        if order != [int(name.split("_")[-1])-1 for name in names]:
            errors.append("GameConfig playOrder does not match Design/chapters.json")
        build = read(ROOT/"ProjectSettings/EditorBuildSettings.asset")
        cfg = dict(levels=asset_array(project_cfg,"levels"), arts=asset_array(project_cfg,"levelArts"),
                   enabled=set(re.findall(r"^  - enabled: 1\n    path: (.+)$", build, re.M)))
        extras = sorted(x.name for x in (GAME/"Scenes/Levels").glob("Level_*.unity")
                        if "level_"+x.stem.split("_")[-1] not in files)
        if extras:
            warnings.append("Extra scenes without JSON: "+", ".join(extras))
        selected = [e for e in entries if (args.chapter is None or e["chapter"]==args.chapter)
                    and (args.level is None or int(e["file"].split("_")[-1])==args.level)]
        if not selected:
            raise ValueError("no levels match filter")
        print(f"Testing {len(selected)} of {len(files)} levels across {len(chapters)} chapters", flush=True)
        project = ROOT/"Tools/simfast/simfast.csproj"
        subprocess.run(["dotnet","build",str(project),"-v","quiet"], cwd=ROOT, check=True, timeout=120)
        dll = project.parent/"bin/Debug/net8.0/SimFast.dll"
        if not dll.is_file():
            raise FileNotFoundError(dll)
        with tempfile.TemporaryDirectory(prefix="neatpack-sim-") as tmp:
            with concurrent.futures.ThreadPoolExecutor(max_workers=max(1,args.jobs)) as pool:
                future = [pool.submit(validate_level,e,cfg,dll,pathlib.Path(tmp),args.strict_art) for e in selected]
                for i, f in enumerate(future, 1):
                    row=f.result();rows.append(row)
                    print(f"[{'PASS' if row['passed'] else 'FAIL'}] {i}/{len(selected)} {row['file']} {row['stageId']}"
                          + (f" | {len(row['warnings'])} warning(s)" if row["warnings"] else "")
                          + (f" | {'; '.join(row['errors'])}" if row["errors"] else ""), flush=True)
        if args.unity:
            unity_smoke(rows,args.instance,args.timeout)
    except Exception as exc:
        errors.append(str(exc))
        print("ERROR:",exc,file=sys.stderr,flush=True)
    passed = sum(r["passed"] for r in rows)
    success = not errors and len(rows)>0 and passed==len(rows)
    report_path.parent.mkdir(parents=True,exist_ok=True)
    report = dict(passed=success, total=len(rows), passed_levels=passed,
                  failed_levels=len(rows)-passed, duration_seconds=round(time.monotonic()-started,2),
                  unity=args.unity, errors=errors,warnings=warnings,levels=rows)
    report_path.write_text(json.dumps(report,ensure_ascii=False,indent=2),encoding="utf-8")
    print(f"\n{passed}/{len(rows)} levels passed. Global errors: {len(errors)}. Report: {report_path}",flush=True)
    for e in errors: print("ERROR:",e)
    for w in warnings: print("WARNING:",w)
    return 0 if success else 1

if __name__=="__main__":
    raise SystemExit(main())
