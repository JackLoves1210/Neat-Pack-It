# Neat Pack — Automated regression tests

Run from the project root in PowerShell (Python 3 and .NET SDK installed).

## Fast suite (all existing playable levels)

- `python Tools/test_all_levels.py` — discovers the levels in `Design/chapters.json`; validates chapter assignment, JSON references, dimensions, enabled Unity scenes, GameConfig GUID mappings, and LevelArt/LevelItems assets. Builds SimFast once and replays both the external and embedded solutions using the actual C# PuzzleRules. Duplicate solutions are verified once.
- `python Tools/test_all_levels.py --chapter 5` — only one chapter.
- `python Tools/test_all_levels.py --level 109` — by JSON file number, not the card number on Home.
- `python Tools/test_all_levels.py --strict-art` — fail if a reachable item definition is missing a sprite in LevelItems (default reports art warnings separately).
- `python Tools/test_all_levels.py --jobs 4` — cap parallel simulator processes.

The suite reports a non-zero exit code if any level / global consistency check fails. Reports are written to `Tools/out/all_levels_test_report*.json`, with suffixes for filtered/Unity runs. Extra stale scenes are warnings rather than failures. It does not certify visual layout, sprite edge quality or difficulty.

## Unity smoke suite (slower)

Open MakeItFit at the Loading scene in Edit Mode and start Unity MCP on localhost:8080. Save any editor work before testing; the script refuses to interrupt an existing Play Mode.

- `python Tools/test_all_levels.py --unity` — load every stage, use its embedded solution via the actual PuzzleBoardView.PlayMove path, complete DOTween sequences, assert Rules.IsWin and no new console errors.
- `python Tools/test_all_levels.py --chapter 5 --unity` — smoke test just Asia Hotpot.
- `python Tools/test_all_levels.py --level 109 --unity` — smoke test a single stage.

This runner suppresses the board's final OnWin callback in the test Play Mode to avoid awarding player progress/coins or saving victory photos. It does not test the Win popup or real-time animation timing. The script exits the Play Mode it starts.

## Trash animation integration regression (L109)

- `python Tools/test_trash.py` — real Play Mode, real level, no accelerated tweens. Normal item / tap / hint / drag / hover / missed drop / discard / auto-solve / reset during animation; assert the bin, board busy state, item removal and console errors.
- `python Tools/test_trash.py --repeat 2` — run twice to detect Play Mode domain reload state regressions.

Report: `Tools/out/trash_test_report.json`.

Tests do not modify production scenes, source, art or level JSON. They use the existing Unity MCP bridge under `.claude/skills/unity-game-from-design/scripts`.