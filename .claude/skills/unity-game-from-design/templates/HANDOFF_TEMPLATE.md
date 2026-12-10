# HANDOFF — ‹Tên game›

> Bàn giao project game dựng trên BaseProject (`Assets/_Core`) bằng skill `unity-game-from-design`.
> Đặt ở gốc project. Phiên Claude Code mới: "Đọc HANDOFF.md rồi làm tiếp mục 7".
> Cập nhật: ‹ngày› · Người phụ trách: ‹tên› · Nhánh: `game/‹ten-game›` @ ‹commit›

---

## 1. Thông tin dự án

| Mục | Nội dung |
|---|---|
| Tên game / MenuRoot | ‹Tên› / `‹MenuRoot›` |
| Thể loại, core loop | ‹1–3 câu› |
| Unity | 6000.3.15f1, URP 2D, DOTween, Input System (Active Input Handling = **Input System**) |
| Bộ khung | BaseProject (`github.com/JackLoves1210/BaseProject`), core `Assets/_Core` (GameCore.Runtime) |
| Nền tảng, màn hình | ‹Android / iOS›, ‹dọc 1080x1920› |
| Thiết kế gốc | `Design/GDD.md` → bản chốt `Design/SPEC.md` |

**Mục tiêu bản này:** ‹VD: 30 level chơi được, đúng luật GDD, chưa có ads/IAP›.

## 2. Cách chạy

1. Mở project bằng Unity 6000.3.x, chờ import xong.
2. Menu **‹MenuRoot› > Build Game** — dựng GameConfig, prefab pool, prefab UI, prefab MANAGER, scene Loading + GamePlay, Build Settings.
3. Bấm Play (luôn chạy từ `Assets/_Game/Scenes/Loading.unity`; tắt/bật ở menu ‹MenuRoot› > Play Always From Loading). Game view ‹1080x1920›.
4. Xoá save: menu **‹MenuRoot› > Reset Player Data** (PlayerPrefs key `‹SAVE_KEY›`), hoặc nút RESET trên HUD (Editor/Development).
5. Cheat trên HUD (Editor/Development): WIN, LOSE, RESET ‹+ cheat riêng›.
6. Simulator: `cd Sim && dotnet run -- check` (bot chơi mọi level) · `dotnet run -- gen N` (sinh level).

**Trạng thái kiểm thử:** ‹ghi trung thực từng mục: compile sạch (Unity / check-compile.sh) · đã Play trong Unity thật tới level N · Win/Lose lặp X vòng · độ phân giải đã thử · CHƯA kiểm: …›

---

## 3. Quy trình đã dùng

```
GDD + Art → SPEC.md → Rules C# thuần → Sim (bot, kiểm/sinh level) → Unity (starter + builder) → kiểm → HANDOFF
```

## 4. Luật và dữ liệu

### 4.1 File code quan trọng
| File | Vai trò |
|---|---|
| `Scripts/Core/Rules/‹Game›Rules.cs` | Toàn bộ luật, C# thuần, dùng chung với Sim |
| `Scripts/Core/Rules/‹Game›Const.cs` | Hằng số (khớp SPEC §3) |
| `Scripts/Core/Rules/LevelModel.cs` | Model + định dạng level |
| `Scripts/GamePlay/GameController.cs` | Ván chơi: input → rules → animation → thắng/thua |
| `Scripts/Editor/GameBuilder.Game.cs` | Art, prefab pool, world, UI riêng |

### 4.2 Định dạng level
```json
‹ví dụ rút gọn + giải thích trường, hệ toạ độ, đơn vị›
```
Level ở `Assets/_Game/Levels/level_###.json` (thứ tự theo tên). Loop từ level ‹N›.

### 4.3 Luật và hằng số
Xem `Design/SPEC.md` §3 (mỗi dòng có nguồn trong GDD). Thay đổi so với GDD: ‹…›

## 5. Kiến trúc Unity

### 5.1 Luồng chính
```
Loading → GameManager.isInited → GameSceneLoader.ChangeScene(GamePlay)
  → UIManager.OpenUI<GamePlay>() → LevelManager.LoadCurrentLevel() → GameController.StartLevel(index, json)
Chạm → GameInput → GameController.OnPointerDown → Rules.TryAction → animation → Rules.IsWin/IsLose
  → LevelManager.Win (lưu level+1, coin → PopupWin → Next) / Lose (PopupLose → Retry)
```

### 5.2 Script riêng của game
| File | Vai trò |
|---|---|
| ‹…› | ‹…› |

### 5.3 Render
‹World SpriteRenderer (PPU 100, khung 10.8x19.2 unit), sortingOrder các lớp, UI Canvas Overlay 1080x1920 Expand›

## 6. Đã làm xong
- [x] ‹…›

## 7. Việc còn dở (ưu tiên từ trên xuống)
1. ‹…› — chỗ dễ lỗi: ‹…›

## 8. Quyết định quan trọng
| Quyết định | Lý do |
|---|---|
| Luật viết bằng C# thuần | Bot/simulator .NET dùng chung code, test không cần Unity |
| Prefab/scene dựng bằng Editor builder | Chạy lại được, sửa tập trung một chỗ |
| ‹…› | ‹…› |

## 9. Giới hạn đã biết
- Art placeholder: ‹liệt kê file còn thiếu (console "Chưa có art ...") — chép đè đúng tên vào Assets/_Game/Art rồi Build lại›
- ‹Font/ngôn ngữ, ads, IAP, tutorial chưa có…›

---

## 10. Quy ước code (BaseProject)

- Không sửa `Assets/_Core`; thiếu hook → ghi mục 7, tách bằng skill `unity-core-extract`.
- Manager kế thừa base của core (`Singleton<T>`, `SaveDataManagerBase`, `SoundManagerBase`, `PoolManagerBase`, `SceneLoaderBase`).
- Input System only: **không** dùng `UnityEngine.Input`; chạm gameplay qua `GameInput` (EventSystem).
- UI: `class X : UICanvas`, prefab `Resources/UICanvases/X.prefab`; reset view trong `Open()/OnInitt()`; gọi `base.`; chặn double-click bằng `isClickedBtn`.
- Pool: `PoolManager.SpawnUnder/Despawn`, không `Destroy`; `Setup()` reset state sau spawn; `DOKill` trước khi trả.
- Save: field mới trong `PlayerData` có mặc định an toàn; đổi qua hàm `DataManager` (lưu ngay).
- Global namespace, comment tiếng Việt, sửa prefab/scene qua builder rồi Build lại.

## 11. Công cụ
| Tool | Dùng để | Vị trí |
|---|---|---|
| Build Game | dựng prefab, config, UI, scene | menu ‹MenuRoot› |
| Simulator | bot chơi, win-rate, sinh level | `Sim/` — `dotnet run -- check` / `gen N` |
| check-compile | compile thử không cần mở Unity | `bash .claude/skills/unity-game-from-design/scripts/check-compile.sh` |

## 12. Checklist bàn giao
- [ ] Mục 1–2: thông tin, cách chạy, trạng thái kiểm thử thật
- [ ] Mục 4: luật, hằng số, định dạng level đủ để người sau không phải suy ra lại
- [ ] Mục 6–7: đã xong / còn dở, có thứ tự ưu tiên
- [ ] Mục 8–9: quyết định kèm lý do, giới hạn
- [ ] Commit + push nhánh `game/‹ten-game›`
