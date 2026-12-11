# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

**Make It Fit: Packing Puzzle** is a Unity 6 (6000.3.15f1) 2D mobile puzzle game in portrait orientation. It is built on top of the in-house **BaseProject** template. Players drag polyomino items from a tray (inventory grid) onto a board, combine items (drag A onto B, and direction matters) and fill the board to win within a 180 s timer. Design docs are in Vietnamese.

Current state: the game is renamed **Neat Pack** and levels 1–25 are playable, each verified by a bot in Unity. Game code is in `Assets/_Game/Scripts`, level data in `Assets/_Game/Levels/level_###.json`, one baked scene per level in `Assets/_Game/Scenes/Levels`. **Read `HANDOFF.md` first**: it holds the per-level workflow, the tools (`Sim/`, `Tools/`), the rule features and the open tasks. The repo is https://github.com/JackLoves1210/Neat-Pack-It.

## Key documents

- `Design/GDD.md` is the gameplay spec. It was reverse-engineered from an existing implementation, so it cites original class names (`StageController`, `PuzzleDragHandler`, `CombineRule`, `CombineLineage`…) and the data format. It covers board/inventory grids, forced-tag cells, displacement, combine rules (directional or `isBidirectional`, multi-output, tools with `usableTimes`, lineage "swallow then return", `isLocked` devices, trash), win/lose/stars, helpers, meta and the level data format.
- `Design/merge_book.md` lists the per-level recipes and the shortest combine solution for each level (lineup AB1). The GDD and merge_book mention `tools/merge_book.py`, `levels/stages.json` and `reports/*.csv`, but **those files are not in this repo**.
- `.claude/skills/unity-game-from-design/` is the project skill for building the playable game from the GDD. It contains the workflow, starter scripts to copy into `Assets/_Game/Scripts`, references (`unity-build.md` for layout, units and sorting, `rules-and-sim.md` for pure-C# rules and the bot simulator) and the SPEC/HANDOFF templates. Follow it when building or continuing the game. If a `HANDOFF.md` exists at the root, read it first.

## Commands

There is no CLI build. Work happens in the Unity Editor, driven by:

- **Compile check without focusing Unity.** This compiles `Assets/_Game/Scripts` against `_Core`, the Unity DLLs and the plugins, using Unity's bundled Roslyn. It needs `dotnet` on PATH and needs Unity to have opened the project once.
  ```
  bash .claude/skills/unity-game-from-design/scripts/check-compile.sh [project_root] [source_dir]
  ```
- **Unity MCP** (package `com.coplaydev.unity-mcp`): use the MCP tools if they are present (`refresh_unity`, `read_console`, `execute_menu_item`, `manage_editor`…). Otherwise, when Unity is open with the MCP server on `http://127.0.0.1:8080`, use `python .claude/skills/unity-game-from-design/scripts/unity_mcp.py` (`select`, `call`, `code`, `snapshot`; see the file header).
- **Scene/prefab building** is code-driven. The starter's Editor `GameBuilder` exposes a `<MenuRoot>/Build Game` menu that regenerates all prefabs, scenes and configs. Don't hand-wire scenes.
- **Rules simulator** (once created): a .NET console project in `Sim/` (outside `Assets/`) links the pure-C# rule files and is run with `dotnet run`.
- Tests: `com.unity.test-framework` is installed. Tests run via the Unity Test Runner, and no test assemblies exist yet.

## Architecture (BaseProject conventions)

- `Assets/_Core` is the shared library (asmdef `GameCore.Runtime` / `GameCore.Editor`, **global namespace**). **Do not modify it.** Game managers are thin subclasses of its bases: `Singleton<T>`, `SaveDataManagerBase`, `SoundManagerBase`, `PoolManagerBase`, `SceneLoaderBase`. UI screens are `class X : UICanvas`, with the prefab at `Assets/Resources/UICanvases/X.prefab` (name must match the class) and managed by `UIManager`.
- `CoreServices` (`_Core/Runtime/Services`) is the seam between core and game. The game assigns `IUserSettings` and `IUIAudio` at startup (starter `GameCoreBindings`). Otherwise core falls back to defaults.
- `Assets/_Game` holds all game-specific code and assets: `Scripts/Core/Rules` (pure C#, **no `using UnityEngine`**, shared with `Sim/`), `Manager/`, `GamePlay/`, `UI/`, `Editor/`, plus `Levels/level_###.json`, `Prefabs/`, `ScriptableObjects/`, `Scenes/` (Loading → GamePlay). The flow is: input → `Rules.TryXxx` → events → DOTween animation → win/lose check → `LevelManager`.
- Art is under `Assets/_Game/Art/Ingame/<NN_Theme>/` (one folder per level theme, e.g. `01_Suitcase`) and `Assets/_Game/Art/UI/<NN_Screen>/`. Item sprite names follow `name_WxH`, matching the block definitions in the GDD and merge_book.
- World units: PPU 100, with the design frame 1080×1920 = 10.8×19.2 units centred at the origin (`CameraFit`). Keep the board within y ∈ [-6.5, 6.5]. sortingOrder: background -100, board -50, entities 0–49, FX 50–99. UI is a Screen Space Overlay canvas.

## Gotchas

- **Input System only.** `UnityEngine.Input.*` throws at runtime. Use the EventSystem-based `GameInput` or `UnityEngine.InputSystem` (`Pointer.current`, `Keyboard.current`).
- **Domain reload is disabled** (Enter Play Mode Options on), so statics survive between Play sessions. Reset them with `[RuntimeInitializeOnLoadMethod(SubsystemRegistration)]`, and test a second Play run.
- **Pooling:** spawn through `PoolManager.SpawnUnder/Despawn`, never `Destroy`. Reset state in `Setup()` and not in `Awake`. Call `DOKill` before despawning.
- **UI:** reset in `Open()`/`OnInitt()`. Call `base.` in `Awake/Open/CloseDirectly` overrides. Guard double taps with `isClickedBtn`.
- Don't name classes after Unity types (`SceneManager`, `Input`…).
- When Play mode runs with Unity unfocused it nearly freezes. Set `Application.runInBackground = true` after entering Play.
- The root `*.csproj`/`*.sln` files, `Library/`, `Temp/` and `Logs/` are Unity-generated. Don't edit them.

Third-party packages available: DOTween (`Assets/Plugins/Demigiant`), Odin Inspector (`Sirenix`), NiceVibrations, Coffee.UIEffect, ParticleImage, TextMesh Pro and URP 2D.

## graphify

This project has a knowledge graph at graphify-out/ with god nodes, community structure, and cross-file relationships.

Rules:
- When graphify-out/graph.json exists, run `graphify query "<question>"` before your first grep, search or source-file read for a codebase question, and put this rule in every subagent prompt that explores code. Read raw files only for lines the graph or an earlier read already located. Use `graphify path "<A>" "<B>"` for relationships and `graphify explain "<concept>"` for focused concepts. When the answer is under a Markdown heading, `graphify section "<heading>"` prints that section's text, so the .md need not be opened. These return a scoped subgraph, usually much smaller than GRAPH_REPORT.md or raw grep output.
- If graphify-out/wiki/index.md exists, use it for broad navigation instead of raw source browsing.
- Read graphify-out/GRAPH_REPORT.md only for broad architecture review or when query/path/explain do not surface enough context.
- After modifying code, run `graphify update .` to keep the graph current (AST-only, no API cost).
- A committed graphify-out/graph.json is rewritten whole on every build, so a large diff to it in a pull request is expected. Do not flag it as churn or suggest skipping the graph rebuild or its hooks.
