"""Integration regression test for the trash bin in the real Unity Play Mode.

Start Unity with MakeItFit open at Loading (not in Play Mode) and MCP running.
    python Tools/test_trash.py
    python Tools/test_trash.py --repeat 2   # domain reload disabled regression

Uses L109 (Chapter 5 / Sichuan Hotpot), never finishes the level, never writes
art/scenes or resets player data. Stops Play Mode after the test it started.
Result: Tools/out/trash_test_report.json; non-zero process exit on failure.
"""
from __future__ import annotations

import argparse
import collections
import json
import pathlib
import subprocess
import sys
import tempfile
import time

ROOT = pathlib.Path(__file__).resolve().parents[1]
MCP = ROOT / ".claude/skills/unity-game-from-design/scripts/unity_mcp.py"
REPORT = ROOT / "Tools/out/trash_test_report.json"

# C# snippets execute in the active Unity editor using the existing MCP bridge.
BOARD = """
var gc = GameController.Ins; var bv = gc.Board;
var t = typeof(PuzzleBoardView);
var f = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
System.Func<string,int> uid = id => {
    foreach (var lookupBlock in bv.Rules.Blocks.Values) if (lookupBlock.Def.Id == id) return lookupBlock.Uid;
    return -1;
};
System.Func<int,UnityEngine.Vector2> center = lookupUid => {
    var centerBlock = bv.Rules.Blocks[lookupUid];
    return (UnityEngine.Vector3)t.GetMethod("BlockCenter",f).Invoke(bv,new object[]{centerBlock.GridId,centerBlock.Pos,centerBlock.Def});
};
System.Func<UnityEngine.Transform> root = () => (UnityEngine.Transform)t.GetField("trashRoot",f).GetValue(bv);
System.Func<UnityEngine.Vector2> anchor = () => (UnityEngine.Vector3)t.GetField("trashAnchor",f).GetValue(bv);
System.Func<bool> hidden = () => root()==null || !root().gameObject.activeSelf;
System.Func<bool> pending = () => t.GetField("discardingBlock",f).GetValue(bv)!=null;
System.Func<bool> hovered = () => (bool)t.GetField("trashHovered",f).GetValue(bv);
System.Func<bool> shown = () => (bool)t.GetField("trashVisible",f).GetValue(bv);
System.Func<float> lidProgress = () => (float)t.GetField("trashLidProgress",f).GetValue(bv);
System.Func<bool> hasLid = () => t.GetField("trashLidOpen",f).GetValue(bv)!=null && t.GetField("trashLidClosed",f).GetValue(bv)!=null;
System.Func<string,UnityEngine.Vector2> pickup = id => center(uid(id))+new UnityEngine.Vector2(.03f,.02f);
"""
FIRST = "votrungrac_1x1"
SECOND = "lango_2x1"
THIRD = "loicaithao_1x1"

def literal(s: str) -> str:
    return json.dumps(s, ensure_ascii=True)

class TrashTest:
    def __init__(self, instance: str, timeout: float, repeat: int):
        self.instance = instance
        self.timeout = timeout
        self.repeat = repeat
        self.results = []
        self.started_play = False
        self.run = 0

    def mcp(self, *args: str) -> str:
        p = subprocess.run([sys.executable, str(MCP), *args], cwd=ROOT,
                           text=True, encoding="utf-8", capture_output=True,
                           timeout=max(45, self.timeout))
        if p.returncode:
            raise RuntimeError(f"MCP command failed: {p.stderr or p.stdout}")
        return p.stdout.strip()

    def call(self, name: str, **args):
        raw = self.mcp("call", name, json.dumps(args))
        data = json.loads(raw)
        if not data.get("success"):
            raise RuntimeError(f"{name}: {raw}")
        return data

    def code(self, source: str, *, board: bool = False) -> str:
        # Use a unique temp file to avoid conflicting with other editor scripts.
        with tempfile.TemporaryDirectory(prefix="neatpack-trash-") as tmp:
            path = pathlib.Path(tmp) / "step.cs"
            path.write_text((BOARD if board else "") + source, encoding="utf-8")
            raw = self.mcp("code", str(path))
        if raw.startswith("{"):
            try:
                error = json.loads(raw)
            except json.JSONDecodeError:
                error = {}
            if error.get("success") is False:
                raise RuntimeError(f"Unity code failed: {raw}")
        return raw

    def check(self, label: str, actual: str, expected: str = "True"):
        passed = actual == expected
        self.results.append(dict(run=self.run, test=label, passed=passed,
                                 expected=expected, actual=actual))
        print(f"[{'PASS' if passed else 'FAIL'}] {label}: {actual}", flush=True)
        if not passed:
            raise AssertionError(f"{label}: expected {expected!r}, got {actual!r}")

    def wait(self, source: str, label: str, *, board: bool = True):
        end = time.monotonic() + self.timeout
        actual = ""
        while time.monotonic() < end:
            try:
                actual = self.code(source, board=board)
            except RuntimeError as exc:
                # Editor may be between scene loads / entering Play Mode.
                if '"message":null' not in str(exc):
                    raise
                actual = str(exc)
            if actual == "True":
                break
            time.sleep(.25)
        self.check(label, actual)

    def errors(self):
        raw = self.call("read_console", types=["error"], count=100)
        entries = raw.get("data", [])
        # Preserve existing logs: compare multisets rather than clearing the console.
        if not isinstance(entries, list):
            raise RuntimeError(f"Unexpected read_console payload: {raw}")
        def signature(x):
            if isinstance(x, dict):
                return str(x.get("message", x.get("log", x.get("condition", x))))
            return str(x)
        return collections.Counter(signature(x) for x in entries)

    def combine(self, src: str, dst: str):
        self.check(f"fixture merge {src} > {dst}", self.code(
            f'int a=uid({literal(src)}), b=uid({literal(dst)}); '
            'return a>=0 && b>=0 && bv.PlayMove(new PuzzleSolver.Move'
            '{Kind=PuzzleSolver.MoveKind.Combine,Uid=a,TargetUid=b});', board=True))
        self.wait("return !bv.IsBusy;", f"fixture merge completes {dst}")

    def drag(self, item: str):
        return f'var from=pickup({literal(item)}); bv.PointerDown(from); bv.PointerDrag(from+new UnityEngine.Vector2(.4f,.4f)); '

    def drag_to_bin(self, item: str):
        return self.drag(item) + """
var dest=anchor()-UnityEngine.Vector2.up*bv.liftHeight;
for(int i=1;i<=12;i++) bv.PointerDrag(UnityEngine.Vector2.Lerp(from,dest,i/12f));
"""

    def settle(self, label: str):
        self.wait("return !bv.IsBusy && hidden() && !pending();", label)

    def test_once(self):
        # Do not hijack Play Mode already being used by a human, or switch scenes
        # (which could discard the user's unsaved editor changes).
        self.check("Editor ready at Loading", self.code(
            'return !UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode && '
            '!UnityEditor.EditorApplication.isCompiling && '
            'UnityEngine.SceneManagement.SceneManager.GetActiveScene().name=="Loading";'))
        baseline = self.errors()
        self.call("manage_editor", action="play")
        self.started_play = True
        try:
            self.wait("UnityEngine.Application.runInBackground=true; "
                      "return UnityEditor.EditorApplication.isPlaying && LevelManager.Ins!=null && GameSceneLoader.Ins!=null && GameSceneLoader.Ins.currentSceneType==SceneType.Home && UIManager.Ins!=null && UIManager.Ins.GetUI<HomeScreen>()!=null && UIManager.Ins.GetUI<HomeScreen>().gameObject.activeInHierarchy && !ScreenWipe.Busy;",
                      "game initialized", board=False)
            self.check("open Chapter 5 L109", self.code(
                'int i=LevelManager.Ins.IndexOfStage("asiahotpot-a"); if(i<0)return false; '
                'LevelManager.Ins.PlayLevel(i); return true;'))
            self.wait("var g=GameController.Ins; return g!=null && g.HasBoard && !g.IsBusy && "
                      "LevelManager.Ins.IsPlaying && !ScreenWipe.Busy && g.Info.stageId==\"asiahotpot-a\";",
                      "L109 ready", board=False)
            self.check("pause timer for test", self.code("gc.ClockPaused=true; return gc.ClockPaused;", board=True))

            self.check("normal item does not reveal trash bin", self.code(
                self.drag("miengnambo_2x2") + "return hidden() && !shown();", board=True))
            self.code('bv.PointerUp(pickup("miengnambo_2x2")); return true;', board=True)
            self.settle("normal item released")
            for src, dst in [
                ("daongan_1x2", "miengnambo_2x2"), ("daongan_1x2", "cusen_2x1"),
                ("daongan_1x2", "bapngonguyenla_1x2"), ("daongan_1x2", "caithaonguyen_2x2"),
                ("daongan_1x2", "conmucnguyen_1x2"), ("haiquatrung_1x1", "batmotquatrung_1x1"),
            ]:
                self.combine(src, dst)
            self.check("three trash items generated", self.code(
                f"return uid({literal(FIRST)})>=0 && uid({literal(SECOND)})>=0 && uid({literal(THIRD)})>=0;", board=True))

            # A tap should not spawn the bin; the hint may reveal it then hide.
            self.check("tap trash does not reveal bin", self.code(
                f"var at=pickup({literal(FIRST)}); bv.PointerDown(at); bv.PointerUp(at); return hidden() && !shown();", board=True))
            self.check("discard hint reveals bin", self.code(
                f"bv.ShowHint(new PuzzleSolver.Move{{Kind=PuzzleSolver.MoveKind.Discard,Uid=uid({literal(FIRST)})}}); return shown() && !hidden();", board=True))
            self.wait("return hasLid() && lidProgress()>.99f;", "hint opens animated lid")
            self.code("bv.HideHint(); return true;", board=True)
            self.settle("hide hint clears bin")
            self.check("hint dismissal closes lid", self.code("return lidProgress()<.01f;", board=True))

            self.check("drag trash reveals bin", self.code(
                self.drag(FIRST) + """
var away=anchor()+UnityEngine.Vector2.left*3f;
for(int i=0;i<12;i++)bv.PointerDrag(away);
return shown() && !hidden() && !hovered();
""", board=True))
            self.wait("return root()!=null && UnityEngine.Vector2.Distance(root().position,anchor())<.02f && "
                      "UnityEngine.Mathf.Abs(root().localScale.x-1)<.02f;", "reveal tween reaches final position")
            self.wait("return hasLid() && lidProgress()<.01f && !hovered();", "bin is closed before hover")
            self.check("missed drop keeps trash", self.code(
                f"int u=uid({literal(FIRST)}); bv.PointerUp(pickup({literal(FIRST)})); return bv.Rules.Blocks.ContainsKey(u);", board=True))
            self.settle("missed drop hides bin and unlocks input")

            self.check("hover activates", self.code(self.drag_to_bin(FIRST) + "return hovered();", board=True))
            self.wait("var sr=(UnityEngine.SpriteRenderer)t.GetField(\"trashBin\",f).GetValue(bv); "
                      "float baseScale=bv.trashBinSize/sr.sprite.bounds.size.x; "
                      "return hovered() && sr.transform.localScale.x>baseScale*1.10f;", "hover scales smoothly")
            self.wait("return lidProgress()>.99f;", "hover opens lid fully")
            self.check("manual discard removes exactly one item and locks input", self.code(
                f"int u=uid({literal(FIRST)}); int n=bv.Rules.Blocks.Count; "
                "bv.PointerUp(anchor()-UnityEngine.Vector2.up*bv.liftHeight); "
                "return !bv.Rules.Blocks.ContainsKey(u) && bv.Rules.Blocks.Count==n-1 && bv.IsBusy && pending();",
                board=True))
            self.settle("manual discard finishes, pools item, hides bin")
            self.check("successful discard closes lid", self.code("return lidProgress()<.01f;", board=True))

            self.check("auto-solve discard uses same animation path", self.code(
                f"int u=uid({literal(SECOND)}); "
                "bool ok=bv.PlayMove(new PuzzleSolver.Move{Kind=PuzzleSolver.MoveKind.Discard,Uid=u}); "
                "return ok && !bv.Rules.Blocks.ContainsKey(u) && bv.IsBusy && pending();", board=True))
            self.settle("auto-solve discard finishes")
            self.check("auto-solve closes lid", self.code("return lidProgress()<.01f;", board=True))

            # Reset before the tween finishes: this is deliberately the last test.
            self.check("reset mid-discard clears pending item and animation", self.code(
                f"int u=uid({literal(THIRD)}); "
                "bool ok=bv.PlayMove(new PuzzleSolver.Move{Kind=PuzzleSolver.MoveKind.Discard,Uid=u}); "
                "bool wasPending=pending(); bv.Clear(); "
                "return ok && wasPending && !pending() && hidden() && !bv.IsBusy && !shown() && lidProgress()<.01f;", board=True))
            self.settle("no delayed callback after reset")
            time.sleep(.4)
            self.check("no new Unity console errors", str(not (self.errors() - baseline)))
        finally:
            self.call("manage_editor", action="stop")
            self.started_play = False

    def execute(self):
        selected = json.loads(self.mcp("select", self.instance))
        if not selected.get("success"):
            raise RuntimeError(f"Unity selection failed: {selected}")
        for i in range(self.repeat):
            self.run = i + 1
            print(f"\n--- Trash regression run {self.run}/{self.repeat} ---", flush=True)
            self.test_once()
            if self.run < self.repeat:
                time.sleep(1.0)


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--instance", default="MakeItFit", help="Unity MCP editor name/hash")
    parser.add_argument("--timeout", type=float, default=20, help="Seconds to wait for each animation/state")
    parser.add_argument("--repeat", type=int, default=1, choices=(1, 2))
    args = parser.parse_args()
    test = TrashTest(args.instance, args.timeout, args.repeat)
    failure = None
    try:
        test.execute()
    except Exception as exc:
        failure = str(exc)
        print(f"FAILED: {failure}", file=sys.stderr, flush=True)
    finally:
        if test.started_play:
            try:
                test.call("manage_editor", action="stop")
            except Exception as exc:
                failure = f"{failure or 'Cleanup failed'}; stop Play Mode: {exc}"
        REPORT.parent.mkdir(parents=True, exist_ok=True)
        REPORT.write_text(json.dumps({"passed": failure is None, "error": failure,
                                      "checks": test.results}, indent=2, ensure_ascii=False),
                          encoding="utf-8")
        n = sum(x["passed"] for x in test.results)
        print(f"{n}/{len(test.results)} checks passed. Report: {REPORT}", flush=True)
    return 1 if failure is not None else 0

if __name__ == "__main__":
    raise SystemExit(main())
