# Dựng phần Unity trên starter

## Layout

```
Assets/_Game/
  Scripts/
    GameInfo.cs, GameEnums.cs, GameCoreBindings.cs, Loading.cs
    Core/Rules/          luật C# thuần (dùng chung Sim/)
    Data/                PlayerData, GameConfigSO
    Manager/             DataManager, SoundManager, PoolManager, GameSceneLoader, GameManager, LevelManager
    GamePlay/            GameController, GameInput, CameraFit, view của entity (XxxView.cs), TapVfx
    UI/                  GamePlay (HUD), PopupWin, PopupLose, PopupSetting, popup riêng
    Editor/              GameBuilder(.UI/.Game).cs, ArtImportPostprocessor
  Art/<Nhóm>/            art thật (import tự động: Sprite, PPU 100)
  Art/Placeholder/       sprite builder tự sinh (square, circle)
  Levels/level_###.json
  Prefabs/Pool/          prefab spawn qua pool (builder sinh)
  Prefabs/--------MANAGER----------.prefab
  ScriptableObjects/     GameConfig.asset, ButtonClickConfig.asset
  Scenes/                Loading.unity, GamePlay.unity
Assets/Resources/UICanvases/   prefab UI (tên = tên class)
Assets/Resources/Sounds/       sfx_*.wav, bgm_main.mp3
```

## Đơn vị và thứ tự vẽ

- PPU 100: ảnh 100 px = 1 unit. Khung thiết kế 1080x1920 = **10.8 x 19.2 unit**, gốc (0,0) ở giữa màn.
  `CameraFit` luôn thấy đủ khung này trên mọi tỉ lệ (máy dài thấy thêm trên/dưới, iPad thêm hai bên).
- Đặt bàn chơi trong khoảng y ∈ [-6.5, 6.5] để chừa HUD trên/dưới (HUD ~180 px = 1.8 unit mỗi đầu + safe area).
- `sortingOrder` world: nền -100, bàn -50, entity 0..49, hiệu ứng 50..99. UI luôn đè world (Canvas Overlay).
  Cần object world đè lên UI → đổi sang Screen Space – Camera (ghi vào HANDOFF mục Render).

## GameController theo luật

```csharp
public class GameController : Singleton<GameController>
{
    public Transform levelRoot;
    public GameConfigSO config;            // builder gán (thêm field nếu cần sprite/số liệu)

    readonly XxxRules rules = new XxxRules();
    readonly List<RuleEvent> events = new List<RuleEvent>();
    readonly Dictionary<int, TileView> views = new Dictionary<int, TileView>();
    public bool IsBusy { get; private set; }

    public void StartLevel(int levelIndex, TextAsset levelJson)
    {
        ClearLevel();                                  // despawn hết view cũ
        var model = JsonUtility.FromJson<LevelModel>(levelJson.text);
        rules.Reset(model);
        BuildBoard(model);                             // SpawnUnder<TileView>(...).Setup(...)
        IsBusy = false;
    }

    public void OnPointerDown(Vector2 worldPos)
    {
        if (!CanInput) return;
        if (!TryPickCell(worldPos, out int x, out int y)) return;
        events.Clear();
        if (!rules.TryAction(x, y, events)) { /* rung nhẹ / lắc ô */ return; }
        StartCoroutine(PlayEvents());
    }

    IEnumerator PlayEvents()
    {
        IsBusy = true;
        foreach (var e in events) yield return PlayEvent(e);   // DOTween ... .WaitForCompletion()
        IsBusy = false;
        if (rules.IsWin) LevelManager.Ins.Win();
        else if (rules.IsLose) LevelManager.Ins.Lose("Hết lượt");
    }
}
```

- `LevelManager.Win/Lose` tự bỏ qua lần gọi thứ hai (`IsPlaying`), tự lưu, mở popup.
- Thêm số liệu HUD (lượt còn lại, điểm): `GameController` bắn `static event Action<int>`; HUD đăng ký trong
  `OnEnable/OnDisable` (như `GamePlay` đăng ký `LevelManager.LevelStarted`).
- **Static phải reset**: project tắt Domain Reload khi vào Play, nên mọi `static event`/field mới phải được xoá trong một
  hàm `[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]` (xem `LevelManager.ResetStatics`).
  Trạng thái suy ra được từ UI (như khoá input) thì tính trực tiếp, đừng cache vào static theo event.
- Toạ độ ô ↔ world: một hàm duy nhất `CellToWorld(x, y)` / `TryPickCell(worldPos, ...)`, dùng cho cả spawn và chạm.

## View được pool

```csharp
public class TileView : MonoBehaviour
{
    public SpriteRenderer sprite;

    /// <summary>Gọi ngay sau spawn: đặt LẠI toàn bộ state (object tái sử dụng còn state cũ).</summary>
    public void Setup(Sprite s, int order)
    {
        transform.DOKill();
        transform.localScale = Vector3.one;
        sprite.sprite = s;
        sprite.color = Color.white;
        sprite.sortingOrder = order;
    }

    void OnDisable() => transform.DOKill();
}
```

Builder tạo prefab (GameBuilder.Game.cs → `CreatePoolPrefabs`):

```csharp
{
    var go = new GameObject("Tile");
    var sr = go.AddComponent<SpriteRenderer>();
    sr.sprite = ctx.tileSprites.Length > 0 ? ctx.tileSprites[0] : ctx.square;
    go.AddComponent<TileView>().sprite = sr;
    // collider chỉ khi cần Physics2D pick; chọn ô bằng toạ độ lưới thì không cần
    ctx.poolPrefabs[PoolType.Tile] = SavePrefab(go, PoolPrefabDir + "/Tile.prefab");
}
```

## Art

- `ArtImportPostprocessor` tự đặt Sprite/PPU 100/không mipmap cho file mới trong `Assets/_Game/Art/`.
- Builder nạp bằng `Art("Tiles/tile_red.png", ctx.square)` — chưa có file thì dùng placeholder + log cảnh báo.
  Thay art sau này: chép đè đúng tên → `Build Game` lại.
- Kích thước world của entity đặt bằng scale theo `sprite.bounds` (helper `NewSprite(..., size)`), không phụ thuộc
  kích thước pixel của art → đổi art không vỡ bố cục.
- Khung/nút co giãn: đặt border 9-slice qua `TextureImporter.spriteBorder` trong builder rồi `Image.Type.Sliced`.
- Spritesheet: `spriteImportMode = Multiple` + cắt lưới trong builder (`ISpriteEditorDataProvider`) — chỉ khi art giao dạng sheet.
- Nhìn ảnh trước khi map: mở file bằng Read để biết nó là gì, nền trong suốt không, hướng (nhìn trái/phải).

## UI riêng của game

- Class `PopupXxx : UICanvas` ở `Scripts/UI/`, field public cho builder gán; `Awake` gắn listener, `Open/OnInitt` đổ dữ liệu.
- Builder (`CreateGameUIPrefabs`): `NewCanvasRoot<PopupXxx>("PopupXxx")` → `PopupFrame(...)` → thêm nội dung bằng
  `AddTextAt`, `AddButtonAt`, `AddImage` → `SavePrefab(ui.gameObject, UICanvasDir + "/PopupXxx.prefab")`.
- Phần HUD thêm: `BuildGameHud(ui, safe, ctx)` — neo top/bottom, không toạ độ tuyệt đối từ giữa màn.
- Mở: `UIManager.Ins.OpenUI<PopupXxx>().OnInitt(data)`.

## Kiểm bằng Unity MCP (khi có)

| Việc | Tool (tên gần đúng, tìm bằng ToolSearch "unity") |
|---|---|
| Import + compile | `refresh_unity` (scope all) rồi `read_console` (lọc Error) |
| Chạy builder | `execute_menu_item` `"<MenuRoot>/Build Game"` |
| Play / Stop | `manage_editor` (play / stop) |
| Gọi code trong Play (win nhanh, đếm pool) | `execute_code` / `manage_script` |
| Xem màn hình | screenshot Game view |
| Đổi độ phân giải | Game view size / `manage_editor` |

Đếm rò pool: `PoolManager.Ins.transform.GetComponentsInChildren<Transform>(true).Length` trước/sau 3 vòng level phải
ổn định (pool lớn lên tới mức tối đa rồi dừng, không tăng mỗi vòng).

Phiên không có tool MCP nhưng server đang chạy: `python .claude/skills/unity-game-from-design/scripts/unity_mcp.py`
(`select <project>`, `call <tool> '<json>'`, `code <file.cs>`, `snapshot <w> <h> <out.png>`).

Không có MCP: `bash .claude/skills/unity-game-from-design/scripts/check-compile.sh` để kiểm compile, rồi nhờ người
dùng: focus Unity → menu `<MenuRoot>/Build Game` → Play → gửi lại lỗi console nếu có.
