---
name: unity-game-from-design
description: Dựng một game Unity CHƠI ĐƯỢC từ tài liệu thiết kế gameplay (file .md) + thư mục art, trên BaseProject (thư viện Assets/_Core) — đọc GDD và xem art, chốt bản spec (luật, hằng số, thắng/thua, dữ liệu level), viết luật bằng C# thuần + bot simulator kiểm level thắng được, chép bộ starter (manager kế thừa core, Loading → GamePlay → Win/Lose, pool, popup, Editor builder dựng prefab/scene bằng code), gắn art thật (thiếu thì placeholder), kiểm compile + Play, rồi viết HANDOFF.md bàn giao. Dùng skill này khi người dùng đưa file gameplay/GDD/design .md (kèm hoặc không kèm art) và muốn "làm game từ file này", "dựng game chơi được", "làm prototype từ thiết kế", "có gameplay + art rồi, làm project đi", "tạo game mới từ GDD", hoặc muốn làm tiếp / bàn giao theo HANDOFF.md — kể cả khi họ chỉ dán mô tả luật chơi mà không nói chữ "skill".
---

# Dựng game chơi được từ GDD + art

Người dùng chỉ cần đưa **file thiết kế gameplay (.md)** và **thư mục art**. Kết quả: project mở Unity, bấm
một menu là dựng xong, bấm Play là chơi được từ Loading → level 1 → Win/Lose → level tiếp, kèm `HANDOFF.md`.

Bộ khung: BaseProject — Unity 6000.3, URP 2D, **Active Input Handling = Input System**, `Assets/_Core`
(asmdef `GameCore.Runtime`, global namespace), DOTween, TMP, Odin, NiceVibrations, Coffee.UIEffect, Unity MCP.

## Đầu vào

| Thứ | Mặc định | Ghi chú |
|---|---|---|
| Thiết kế gameplay | `Design/GDD.md` (hoặc đường dẫn người dùng đưa) | Mẫu cho designer: `templates/GDD_TEMPLATE.md`. GDD viết tự do vẫn nhận, skill tự rút ra spec. |
| Art | `Design/Art/` (png, psd đã xuất png, spritesheet) | Tên file gợi ý ở mẫu GDD; không đúng tên thì **mở ảnh ra xem** (Read đọc được ảnh) để tự map. |
| Âm thanh (tuỳ chọn) | `Design/Audio/` | `sfx_*.wav/ogg`, `bgm_*.mp3/ogg` |
| Level gốc (tuỳ chọn) | trong GDD hoặc `Design/Levels/` | Có level gốc thì dùng, không tự sinh. |

`Design/` nằm ngoài `Assets/` nên Unity không import bản gốc; skill chép art cần dùng vào `Assets/_Game/Art/`.

## Kết quả phải có (Definition of Done)

1. `Assets/_Game/` theo layout ở `references/unity-build.md`, compile sạch.
2. Menu **`<Game>/Build Game`** dựng lại toàn bộ prefab/scene/config từ code (chạy lại được, không kéo thả tay).
3. Play từ scene Loading → GamePlay → chơi level thật theo luật GDD → Win/Lose → level tiếp / chơi lại, lặp nhiều lần
   không lỗi, không rò object pool.
4. Luật nằm ở `Scripts/Core/Rules` (C# thuần), có simulator/bot; mọi level đưa vào game đã được bot thắng.
5. Art thật đã gắn; thiếu art thì placeholder có tên rõ ràng + liệt kê trong HANDOFF.
6. `HANDOFF.md` ở gốc project (mẫu `templates/HANDOFF_TEMPLATE.md`) ghi **trung thực** trạng thái kiểm thử.
7. Commit trên nhánh `game/<tên-game>` (không commit thẳng `main` của BaseProject).

## Quy trình

Làm theo thứ tự — bước sau dựa trên bước trước. Ghi tiến độ vào task list.

### Bước 0 — Chuẩn bị

- Kiểm `Assets/_Core/Runtime/GameCore.Runtime.asmdef` tồn tại. Không có → dừng, báo người dùng (đây không phải BaseProject).
- `git status` sạch; tạo nhánh `game/<ten-game>` (hỏi trước nếu đang có thay đổi chưa commit).
- **Unity MCP**: tìm tool bằng ToolSearch từ khoá `unity` (các tool kiểu `read_console`, `refresh_unity`,
  `execute_menu_item`, `manage_editor`, `manage_scene`, screenshot...). Có → AI tự refresh/compile/chạy menu/Play.
  Không có tool nhưng Unity đang mở project và server MCP for Unity đang chạy (`curl http://127.0.0.1:8080/health`)
  → dùng `python .claude/skills/unity-game-from-design/scripts/unity_mcp.py` (gọi thẳng server HTTP: `select`, `call`,
  `code`, `snapshot` — xem đầu file). Không có cả hai → kiểm compile bằng `scripts/check-compile.sh`, nhờ người dùng
  bấm menu Build + Play ở bước 6, và ghi rõ trong HANDOFF là chưa tự chạy Play Mode.
- Nếu `Assets/_Game` đã có (làm tiếp game cũ): đọc `HANDOFF.md` trước, **không** chép đè starter.

### Bước 1 — Đọc thiết kế, chốt spec

1. Đọc **toàn bộ** GDD. Liệt kê thư mục art/audio; mở từng ảnh (hoặc mẫu đại diện nếu nhiều) để biết nó là gì.
2. Viết `Design/SPEC.md` theo `references/spec-template.md`: core loop, entity, **bảng luật + hằng số có nguồn**
   (trích dòng/mục GDD), state machine, điều kiện thắng/thua, định dạng level, màn UI, input, bảng map art → entity,
   âm thanh, và mục **Chưa rõ → Giả định**.
3. Chỗ mơ hồ ảnh hưởng tới luật (thắng/thua, cách tính điểm, thao tác chính) mà GDD không trả lời: gom lại, hỏi người
   dùng **một lần** (AskUserQuestion, tối đa 4 câu, có phương án đề xuất). Chi tiết nhỏ (màu, timing, số phụ) → tự chọn
   mặc định hợp lý, ghi vào Giả định. Người dùng nói "cứ làm" → không hỏi, ghi hết vào Giả định.
4. Tóm tắt spec cho người dùng trong vài dòng rồi đi tiếp (không chờ duyệt trừ khi đã hỏi ở trên).

Lý do: sửa luật trên giấy rẻ hơn nhiều so với sửa code + prefab; và mỗi hằng số có nguồn thì người sau tra được.

### Bước 2 — Chép starter

```bash
mkdir -p Assets/_Game
cp -r .claude/skills/unity-game-from-design/starter/Scripts Assets/_Game/Scripts
```

- Sửa `GameInfo.cs`: `Name`, `MenuRoot` (không dấu, không dấu cách — dùng làm menu), `SaveKey` (`<TEN>_PLAYER_DATA`),
  `RefWidth/RefHeight/IsPortrait` theo GDD.
- Sửa `GameEnums.cs` (`PoolType`, `SFXType`) theo spec. **Giữ `PoolType.TapVfx`** nếu còn dùng hiệu ứng chạm.
- Kiểm compile (bước 6 mục 1). Starter tự chạy được ngay (chạm sinh vòng tròn, nút WIN/LOSE cheat) — dùng để thử
  vòng Loading → GamePlay trước khi viết gameplay.

Starter gồm (đã compile thử với `_Core` thật): `DataManager`, `SoundManager`, `PoolManager`, `GameSceneLoader`,
`GameManager`, `LevelManager` (vòng level + loop + lưu khi thắng), `GameController` (khung ván chơi), `GameInput`
(chạm qua EventSystem), `CameraFit`, `GameCoreBindings`, `Loading`, UI `GamePlay`/`PopupWin`/`PopupLose`/`PopupSetting`,
Editor `GameBuilder` (+ `.UI.cs`, `.Game.cs`) và `ArtImportPostprocessor`.

### Bước 3 — Luật bằng C# thuần

Viết ở `Assets/_Game/Scripts/Core/Rules/` theo `references/rules-and-sim.md`:
- **Không** `using UnityEngine` (dùng `System.Random` có seed, struct toạ độ riêng) — để simulator .NET dùng chung file.
- Một class `<Game>Rules`: `Reset(LevelModel)`, các thao tác `TryXxx(...)` trả kết quả/sự kiện (để view chạy animation),
  `IsWin`, `IsLose`, `Clone()` cho bot.
- Một class `<Game>Const`: mọi hằng số, tên khớp bảng trong SPEC.
- `LevelModel` + parse JSON (dùng `[Serializable]` + field public để cả `JsonUtility` lẫn `System.Text.Json` đọc được).

### Bước 4 — Simulator + level

Theo `references/rules-and-sim.md`:
- Project console `Sim/` (ngoài `Assets/`) link file trong `Core/Rules`; `dotnet run` chạy bot.
- **Có level gốc** → chuyển sang JSON `Assets/_Game/Levels/level_001.json...`, cho bot chơi từng level, báo level nào
  bot không thắng (có thể do bot yếu hoặc level lỗi — ghi rõ).
- **Không có level** → bộ sinh level + bot, giữ level theo dải win-rate (1–5: 85–100%, 6–15: 60–95%, 16–30: 45–85%,
  31+: 35–75%), tối thiểu 20 level (hoặc số GDD yêu cầu).
- Level **phải** được bot thắng ít nhất một lần trước khi vào game.

### Bước 5 — Dựng Unity

Theo `references/unity-build.md`:
1. Chép art cần dùng từ `Design/Art` → `Assets/_Game/Art/<Nhóm>/` (giữ tên gốc hoặc đổi theo bảng map trong SPEC);
   audio → `Assets/Resources/Sounds/` đúng tên trong `SoundManager.ClipFiles`. Import tự động do `ArtImportPostprocessor`.
2. Viết view/component gameplay (`Scripts/GamePlay/`), đổi `GameController`: StartLevel → parse level → `Rules.Reset`
   → spawn view qua pool; input → `Rules.TryXxx` → animation (DOTween) → `CheckEnd` → `LevelManager.Win/Lose`.
3. HUD + popup riêng (`Scripts/UI/`), mỗi màn một class `: UICanvas`.
4. Viết lại `Editor/GameBuilder.Game.cs`: nạp art (`Art(path, placeholder)`), prefab pool, world, HUD/popup riêng.
5. Thêm số liệu chỉnh được vào `GameConfigSO` (tooltip ghi tên hằng số GDD).

### Bước 6 — Dựng và kiểm tra

1. **Compile**: Unity MCP (`refresh_unity` → `read_console` lọc Error) hoặc
   `bash .claude/skills/unity-game-from-design/scripts/check-compile.sh` (không cần focus Unity). Sạch mới đi tiếp.
2. **Build**: chạy menu `<MenuRoot>/Build Game` (MCP `execute_menu_item`) — hoặc nhờ người dùng bấm. Đọc console:
   cảnh báo "Chưa có art" là danh sách placeholder.
3. **Play** (MCP `manage_editor` play, rồi đọc console + chụp màn hình): Loading → GamePlay, level 1 hiện đúng.
   Unity không được focus thì Play gần như đứng frame: ngay sau khi vào Play chạy code
   `UnityEngine.Application.runInBackground = true;`. Chụp màn hình khi Unity ở nền dùng `unity_mcp.py snapshot`
   (tự hoàn tất tween fade popup, render cả UI Overlay).
4. Chơi hết level bằng bot/cheat hoặc gọi thao tác qua code; Win → Next → level 2; Lose → Retry. Lặp ≥3 vòng: không
   lỗi console, số con dưới `PoolManager` không tăng mãi. **Play thêm lần thứ hai** (BaseProject tắt Domain Reload
   nên static giữ giá trị từ lần trước — lỗi static chỉ lộ ra ở lần Play thứ hai).
5. Đổi Game view 1080x1920, 1080x2400, 1536x2048: bàn chơi và HUD không bị cắt.
6. **MCP đột nhiên không trả lời** (mọi lệnh treo, log có `[WebSocket] Connection closed` lặp lại) mà Unity vẫn chạy:
   thường là **hộp thoại modal** trong Editor đang chờ bấm, hay gặp nhất là "scene đã đổi trên đĩa, reload?". Nó hiện
   khi file `.unity` của scene ĐANG MỞ bị đổi từ ngoài: `git restore`/`git checkout`/`git stash`/`git merge` lên scene
   đó, hoặc tool khác ghi đè. Đừng chẩn là mất kết nối MCP và đừng tự tắt server MCP: nhờ người dùng nhìn Unity, bấm
   Reload (hoặc Ignore). Phòng tránh: sau Build Game **không `git restore` scene/prefab đang mở**, cứ để thay đổi đó
   nằm ngoài commit; muốn bỏ hẳn thì làm khi Unity đã đóng.
7. Không tự kiểm được bước nào → ghi đúng vào HANDOFF "chưa kiểm", không viết "đã chạy".

### Bước 7 — Bàn giao

- `HANDOFF.md` ở gốc project theo `templates/HANDOFF_TEMPLATE.md` — điền đủ mục 1–9, 11; bỏ hướng dẫn trong ngoặc.
- Cập nhật `Design/SPEC.md` nếu luật đổi trong lúc làm.
- Commit (theo thứ tự hợp lý: spec + rules + sim → unity → art → handoff), báo người dùng: chơi được tới đâu, cái gì là
  placeholder, cái gì chưa kiểm, việc tiếp theo.

## Quy tắc kiến trúc (BaseProject)

- **Không sửa `Assets/_Core`.** Core thiếu hook → ghi vào HANDOFF mục Việc còn dở, đề xuất tách bằng skill `unity-core-extract`.
- Manager = subclass mỏng của base core (`Singleton<T>`, `SaveDataManagerBase`, `SoundManagerBase`, `PoolManagerBase`,
  `SceneLoaderBase`). Không đặt tên class trùng type Unity (`SceneManager`, `Input`...).
- **Input**: project chỉ bật Input System — **không dùng `UnityEngine.Input`** (`Input.GetMouseButton`, `Input.touches`...
  sẽ ném lỗi lúc chạy). Chạm gameplay đi qua `GameInput` (EventSystem); cần bàn phím/chuột trực tiếp thì dùng
  `UnityEngine.InputSystem` (`Pointer.current`, `Keyboard.current`).
- **Pool**: object xuất hiện nhiều lần → `PoolManager.SpawnUnder/Despawn`, không `Destroy`; reset toàn bộ state trong
  hàm `Setup/Play` sau spawn (Awake chỉ chạy lần đầu); `DOKill` trước khi trả pool; `GameController` giữ list đã spawn
  và dọn ở `StartLevel`.
- **UI**: mỗi màn `class X : UICanvas`, prefab `Assets/Resources/UICanvases/X.prefab` (tên trùng class). Reset view
  trong `Open()`/`OnInitt()`, không trong `Awake`. Gọi `base.` khi override `Awake/Open/CloseDirectly`. Chặn bấm 2 lần
  bằng `isClickedBtn`. Popup tự khoá input gameplay (`GameCoreBindings.IsInputLocked`).
- **Save**: thêm field vào `PlayerData` với mặc định an toàn; đổi dữ liệu qua hàm của `DataManager` (lưu ngay).
  Thưởng/tiến trình lưu **trước** khi mở popup.
- **Luật** chỉ ở `Core/Rules`; `GameController`/view không tự tính thắng thua.
- Builder là nguồn sự thật cho prefab/scene: sửa builder rồi build lại, không sửa tay prefab sinh ra.
  `GameConfig.asset` không bị ghi đè khi build lại (trừ danh sách level đồng bộ theo `Assets/_Game/Levels`).
- Delay dùng coroutine/DOTween; tween luôn `DOKill` khi despawn/disable.
- Comment tiếng Việt, global namespace, `public` field cho tham chiếu builder gán.

## Lỗi hay gặp

| Triệu chứng | Nguyên nhân / cách sửa |
|---|---|
| `InvalidOperationException ... Input System package` | Code dùng `UnityEngine.Input` — đổi sang `GameInput` / `UnityEngine.InputSystem`. |
| Chạm không ăn | Thiếu EventSystem (chỉ có ở prefab MANAGER — luôn Play từ Loading), hoặc một Image phủ màn có Raycast Target bật nằm trên `GameInput`. |
| Popup không mở / `NullReference` ở OpenUI | Prefab không ở `Resources/UICanvases` hoặc tên file ≠ tên class. |
| Object level mất / lỗi sau khi đổi scene | Spawn không có parent hoặc không `DespawnAll` trước khi load (đã có trong `GameSceneLoader`). |
| Mở popup lần 2 còn state cũ | Reset trong Awake — chuyển sang `Open()`/`OnInitt()`. |
| Chữ thành ô vuông | Font TMP thiếu glyph — dùng font có tiếng Việt / thêm fallback font. |
| Build Game xong nhưng type chưa có | Phải compile sạch trước khi builder `AddComponent` type mới. |

## Liên quan

- Responsive nâng cao, banner: `unity-responsive-layout`. Popup phức tạp: `unity-ui-canvas`. Level tool/A-B:
  `unity-level-pipeline`. Booster/tutorial: `unity-booster-tutorial`. Ads/IAP: `unity-monetization`.
  Các skill này (bộ Unity_Design_Patterns) cài bằng `unity-skills-setup` nếu cần.
