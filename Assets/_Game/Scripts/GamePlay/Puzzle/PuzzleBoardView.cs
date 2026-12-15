using System;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

/// <summary>
/// Bàn chơi Make It Fit: dựng lưới + block từ PuzzleRules, xử lý kéo–thả (GDD 2.2) và ghép (GDD 2.3), chạy animation
/// theo sự kiện của luật. Không tự tính thắng/thua: hỏi Rules.IsWin rồi bắn OnWin.
///
/// Bố cục + art lấy từ LevelArtSO (nền, khung chứa, tâm từng lưới, sprite block).
/// Scene level (Level_###.unity): builder gọi Bake() lúc dựng -> nền/khung/khay/gốc lưới nằm sẵn trong scene (chỉnh tay được),
/// lúc chạy Load() dùng các anchor đó thay vì tự dựng.
/// Input: pollPointer = true thì tự đọc Pointer.current (scene thử); false thì nhận PointerDown/Drag/Up từ GameInput.
/// </summary>
public class PuzzleBoardView : MonoBehaviour
{
    [Serializable]
    public class GridAnchor
    {
        public string gridId;
        [Tooltip("Góc dưới-trái của ô (0,0)")]
        public Transform origin;
    }

    [Header("Bố cục đã bake trong scene level (trống = tự dựng theo LevelArt)")]
    public List<GridAnchor> anchors = new List<GridAnchor>();
    public bool IsBaked => anchors != null && anchors.Count > 0;

    [Header("Input")]
    [Tooltip("true: tự đọc Pointer.current (scene thử). false: GameController chuyển chạm từ GameInput vào.")]
    public bool pollPointer = true;

    [Header("Art chung")]
    public BlockView blockPrefab;
    public Sprite cellSprite;
    public bool showTrayPanel = false;
    [Tooltip("Khay đặt sát ngay dưới hộp, cách mép dưới hộp bấy nhiêu (world). Âm = giữ vị trí trong LevelArt.")]
    public float trayGap = 0.3f;
    public Sprite trayPanelSprite;
    public Color trayPanelColor = new Color(1f, 0.97f, 0.9f, 0.85f);
    public Sprite wrongMarkSprite;
    [Tooltip("Bề ngang bong bóng báo sai, tính theo số ô")]
    public float wrongMarkCells = 0.85f;
    [Tooltip("Vị trí đầu đuôi bong bóng trong ảnh (0..1 từ góc dưới-trái): bong bóng nảy ra từ điểm này")]
    public Vector2 wrongMarkTail = new Vector2(0.065f, 0.095f);
    public Color cellColor = new Color(1f, 1f, 1f, 0.18f);
    [Tooltip("Màu ô trống trong hộp: khối bo góc tối mờ. Trường mới, scene level cũ chưa lưu nên lấy giá trị này.")]
    public Color slotColor = new Color(0.32f, 0.27f, 0.22f, 0.3f);
    [Tooltip("Phần cạnh ô thu vào (tỉ lệ cạnh ô) để giữa các ô có khe rõ")]
    [Range(0f, 0.2f)] public float slotInset = 0.01f;
    [Tooltip("Rê món lại gần món ghép được thì món đích phồng/phát sáng. Tắt = không gợi ý, người chơi tự tìm cặp ghép")]
    public bool showCombineHint = false;

    const string SlotSpritePath = "Board/cell_slot";
    static Sprite slotSprite;
    static bool slotLoaded;

    /// <summary>Sprite ô bo góc (Resources/Board/cell_slot). Nạp từ Resources để khỏi dựng lại 167 scene level.</summary>
    static Sprite SlotSprite
    {
        get
        {
            if (!slotLoaded) { slotSprite = Resources.Load<Sprite>(SlotSpritePath); slotLoaded = true; }
            return slotSprite;
        }
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSlotSprite() { slotSprite = null; slotLoaded = false; }
    public Color validColor = new Color(0.45f, 0.9f, 0.45f, 0.55f);
    public Color invalidColor = new Color(0.95f, 0.35f, 0.35f, 0.55f);

    [Header("Thùng rác (GDD isTrash)")]
    [Tooltip("ui_trashcan: chỉ hiện khi đang cầm món rác, đặt giữa vùng bảng")]
    public Sprite trashBinSprite;
    public float trashBinSize = 1.8f;

    [Header("FX ghép")]
    [Tooltip("Quầng sáng mềm (glow1)")]
    public Sprite fxGlowSprite;
    [Tooltip("Hạt lấp lánh (sparkle)")]
    public Sprite fxSparkleSprite;
    public Color mergeFlashColor = new Color(1f, 0.96f, 0.78f, 0.95f);
    public Color hoverGlowColor = new Color(1f, 0.85f, 0.3f, 1f);
    public Color[] sparkleColors = { new Color(1f, 1f, 1f), new Color(1f, 0.9f, 0.5f), new Color(1f, 0.75f, 0.85f) };

    [Header("Kéo (PuzzleBlockParametersSO)")]
    public float liftScale = 1.1f;
    public float liftHeight = 0.3f;
    public float maxTilt = 6f;
    public float snapDuration = 0.2f;
    public float hoverScale = 1.04f;
    [Tooltip("Di chuyển quá khoảng này (world) mới tính là kéo; nhỏ hơn = tap")]
    public float dragThreshold = 0.15f;

    /// <summary>Bắn khi khay trống (thắng).</summary>
    public event Action OnWin;
    /// <summary>Bắn khi kéo ngược chiều công thức (merge_fail).</summary>
    public event Action OnWrongCombine;
    /// <summary>Thả một món đè lên món không có luật ghép (không tính là ghép sai).</summary>
    public event Action OnWrongDrop;
    /// <summary>Bắn đúng lúc 2 món chạm nhau khi ghép (cho âm thanh / rung).</summary>
    public event Action OnMerged;
    /// <summary>Bắn khi nhấc một món lên / đặt xuống lưới.</summary>
    public event Action OnPicked, OnPlaced;
    /// <summary>Một món bay về khay: thả hụt về chỗ cũ, hoặc bị món khác đẩy ra khỏi bảng.</summary>
    public event Action OnReturned;
    int droppedUid;   // món người chơi vừa thả (để phân biệt với món bị đẩy ra)
    /// <summary>Trả true để chặn input (popup đang mở...).</summary>
    public Func<bool> InputLocked;

    /// <summary>Lấy BlockView (pool). Mặc định Instantiate blockPrefab.</summary>
    public Func<BlockView> SpawnBlock;
    /// <summary>Trả BlockView (pool). Mặc định Destroy.</summary>
    public Action<BlockView> DespawnBlock;

    public PuzzleRules Rules { get; } = new PuzzleRules();
    public LevelArtSO Art { get; private set; }
    public bool IsBusy => busyCount > 0;

    readonly Dictionary<int, BlockView> views = new Dictionary<int, BlockView>();
    readonly Dictionary<string, Transform> origins = new Dictionary<string, Transform>();
    float cellSize = 1.25f, cellGap = 0.04f;
    readonly List<SpriteRenderer> previewCells = new List<SpriteRenderer>();
    readonly List<GameObject> staticObjects = new List<GameObject>();
    // Ô xám của bảng (không tính khay): ẩn khi có món nằm trên, hiện lại khi món được nhấc đi.
    readonly Dictionary<(string grid, Cell cell), (SpriteRenderer sr, float alpha)> slotCells = new Dictionary<(string, Cell), (SpriteRenderer, float)>();
    readonly HashSet<(string grid, Cell cell)> coveredSlots = new HashSet<(string, Cell)>();
    readonly HashSet<(string grid, Cell cell)> hiddenSlots = new HashSet<(string, Cell)>();
    readonly List<PuzzleRules.RuleEvent> events = new List<PuzzleRules.RuleEvent>();
    SpriteRenderer wrongMark;
    Transform wrongPivot;   // đặt ở đầu đuôi bong bóng; ảnh là con, lệch lên trên-phải
    Camera cam;
    int busyCount;

    // Trạng thái kéo
    BlockView held;
    bool pressed, dragging;
    Vector2 pressWorld, grabOffset, lastPointer;
    BlockView hoverTarget;
    float tilt;

    float Pitch => cellSize + cellGap;
    /// <summary>Cỡ một ô kể cả khe (world).</summary>
    public float CellPitch => Pitch;

    #region Dựng

    public float CellSize => cellSize;
    public float CellGap => cellGap;

    public void Load(LevelModel level, LevelArtSO art)
    {
        Clear();
        cam = Camera.main;
        Art = art;
        cellSize = art != null ? art.cellSize : 1.25f;
        cellGap = art != null ? art.cellGap : 0.04f;

        Rules.Reset(level);
        if (IsBaked)
        {
            foreach (var a in anchors) if (a.origin != null) origins[a.gridId] = a.origin;
            foreach (var g in Rules.Grids.Values)
                if (!origins.ContainsKey(g.Id)) Debug.LogError($"[Puzzle] Scene level thiếu anchor lưới {g.Id}", this);
        }
        else BuildStage(art);
        TightenTray();
        foreach (var g in Rules.Grids.Values) BuildGridCells(g);
        foreach (var b in Rules.Blocks.Values) CreateView(b).PopIn();

        if (wrongMark == null && wrongMarkSprite != null)
        {
            wrongPivot = new GameObject("WrongMark").transform;
            wrongPivot.SetParent(transform, false);
            var go = new GameObject("bubble");
            go.transform.SetParent(wrongPivot, false);
            wrongMark = go.AddComponent<SpriteRenderer>();
            wrongMark.sprite = wrongMarkSprite;
            wrongMark.sortingOrder = 90;
            wrongPivot.gameObject.SetActive(false);
        }
        if (wrongMark != null)
        {
            // Cỡ theo ô; dời ảnh để đầu đuôi trùng gốc pivot.
            var b = wrongMark.sprite.bounds;
            float k = wrongMarkCells * Pitch / b.size.x;
            wrongMark.transform.localScale = Vector3.one * k;
            wrongMark.transform.localPosition = -(b.min + new Vector3(b.size.x * wrongMarkTail.x, b.size.y * wrongMarkTail.y)) * k;
        }
    }

    public void Clear()
    {
        HideHint();
        DOTween.Kill(this);
        foreach (var v in views.Values) if (v != null) Release(v);
        views.Clear();
        ClearSlots();
        foreach (var go in staticObjects) if (go != null) Destroy(go);
        staticObjects.Clear();
        origins.Clear();
        HidePreview();
        HideHoverGlow();
        if (trashBin != null) { trashBin.transform.DOKill(); trashBin.gameObject.SetActive(false); }
        foreach (var fx in fxPool) if (fx != null) { fx.transform.DOKill(); fx.DOKill(); fx.gameObject.SetActive(false); }
        if (wrongPivot != null) wrongPivot.gameObject.SetActive(false);
        held = null; hoverTarget = null; pressed = dragging = false; busyCount = 0;
        Art = null;
    }

    /// <summary>Dựng sẵn nền/khung/khay/gốc lưới thành object trong scene (gọi từ Editor builder).</summary>
    public void Bake(LevelModel level, LevelArtSO art)
    {
        cellSize = art != null ? art.cellSize : 1.25f;
        cellGap = art != null ? art.cellGap : 0.04f;
        anchors.Clear();
        Rules.Reset(level);
        BuildStage(art);
        foreach (var kv in origins) anchors.Add(new GridAnchor { gridId = kv.Key, origin = kv.Value });
        staticObjects.Clear();
        origins.Clear();
    }

    /// <summary>Nền, khung chứa, khay và gốc toạ độ của từng lưới.</summary>
    void BuildStage(LevelArtSO art)
    {
        if (art != null && art.background != null && art.backgroundBottom != null)
        {
            // Nền 2 mảnh cùng bề rộng: ghép dọc, phủ bề rộng 10.8, căn giữa theo tổng chiều cao.
            Vector2 ts = art.background.bounds.size, bs2 = art.backgroundBottom.bounds.size;
            float kt = 10.8f / ts.x, kb = 10.8f / bs2.x;
            float total = ts.y * kt + bs2.y * kb;
            float s = Mathf.Max(1f, 19.6f / total);
            float top = total * s * 0.5f;
            var bgT = NewStatic("Background", art.background, -100, new Vector2(0f, top - ts.y * kt * s * 0.5f));
            bgT.transform.localScale = Vector3.one * kt * s;
            var bgB = NewStatic("BackgroundBottom", art.backgroundBottom, -100,
                new Vector2(0f, top - ts.y * kt * s - bs2.y * kb * s * 0.5f));
            bgB.transform.localScale = Vector3.one * kb * s;
        }
        else if (art != null && art.background != null)
        {
            var bg = NewStatic("Background", art.background, -100, Vector2.zero);
            Vector2 bs = art.background.bounds.size;
            bg.transform.localScale = Vector3.one * Mathf.Max(10.8f / bs.x, 24f / bs.y);
        }

        if (art != null && art.container != null)
        {
            float k = art.containerWidth / art.container.bounds.size.x;
            var c = NewStatic("Container", art.container, -60, art.containerCenter);
            c.transform.localScale = Vector3.one * k;
            if (art.containerFront != null)
            {
                float bottom = art.containerCenter.y - art.container.bounds.size.y * k * 0.5f;
                var f = NewStatic("ContainerFront", art.containerFront, 40,
                    new Vector2(art.containerCenter.x, bottom + art.containerFront.bounds.size.y * k * 0.5f) + art.containerFrontOffset);
                f.transform.localScale = Vector3.one * k;
            }
            if (art.overlays != null)
            {
                foreach (var o in art.overlays)
                {
                    if (o.sprite == null) continue;
                    var ov = NewStatic(o.sprite.name, o.sprite, o.sortingOrder, o.center);
                    ov.transform.localScale = Vector3.one * k * (o.scale > 0f ? o.scale : 1f);
                    if (o.ghostAlpha > 0f) ov.gameObject.AddComponent<WinRevealDecor>().ghostAlpha = o.ghostAlpha;
                }
            }
        }

        float defaultY = 2.7f;
        foreach (var g in Rules.Grids.Values)
        {
            Vector2 size = new Vector2(g.Width * Pitch - cellGap, g.Height * Pitch - cellGap);
            Vector2 center;
            if (art == null || !art.TryGetGridCenter(g.Id, out center))
            {
                center = g.IsInventory ? new Vector2(0f, -4.3f) : new Vector2(0f, defaultY);
                if (!g.IsInventory) defaultY -= size.y + 0.4f;
                Debug.LogWarning($"[Puzzle] LevelArt thiếu vị trí lưới {g.Id} — dùng mặc định {center}");
            }

            var origin = new GameObject(g.Id).transform;
            origin.SetParent(transform, false);
            origin.position = center - size * 0.5f;
            origins[g.Id] = origin;
            staticObjects.Add(origin.gameObject);

            // Khay không có tấm nền: món nằm thẳng trên bàn như bản gốc (bật lại bằng showTrayPanel).
            if (g.IsInventory && showTrayPanel && trayPanelSprite != null)
            {
                var panel = NewStatic("TrayPanel", trayPanelSprite, -50, center);
                panel.color = trayPanelColor;
                panel.drawMode = SpriteDrawMode.Sliced;
                panel.size = size + new Vector2(0.5f, 0.5f);
            }
        }
    }

    SpriteRenderer NewStatic(string name, Sprite sprite, int order, Vector2 pos)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        go.transform.position = pos;
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        staticObjects.Add(go);
        return sr;
    }

    BlockView Acquire()
    {
        var v = SpawnBlock != null ? SpawnBlock() : Instantiate(blockPrefab, transform);
        v.gameObject.SetActive(true);
        return v;
    }

    void Release(BlockView v)
    {
        v.transform.DOKill();
        if (DespawnBlock != null) DespawnBlock(v);
        else Destroy(v.gameObject);
    }

    void BuildGridCells(PuzzleRules.Grid g)
    {
        if (g.IsInventory && !showTrayPanel) return;   // khay không vẽ ô
        // Khe có tag: level cũ vẽ sẵn hình khe trong art -> không lát ô. Level có ảnh ô riêng (khung_o) thì vẫn lát ô như lưới thường.
        if (g.Tag != null && (Art == null || Art.slotSprite == null)) return;
        var origin = Origin(g.Id);
        if (origin == null) { Debug.LogWarning($"[Puzzle] Thiếu anchor cho lưới {g.Id}"); return; }
        for (int x = 0; x < g.Width; x++)
        for (int y = 0; y < g.Height; y++)
        {
            if (!g.Active[x, y]) continue;
            var go = new GameObject($"cell_{g.Id}_{x}_{y}");
            go.transform.SetParent(origin, false);
            go.transform.position = CellCenter(g.Id, new Cell(x, y));
            var sr = go.AddComponent<SpriteRenderer>();
            var slot = SlotSprite;
            var custom = Art != null ? Art.slotSprite : null;   // level có ảnh ô riêng (khung_o)
            sr.sprite = GridCellSprite;
            sr.color = custom != null ? Color.white : slot != null ? slotColor : cellColor;
            sr.sortingOrder = -40;
            FitSprite(sr, GridCellSize);
            if (!g.IsInventory) slotCells[(g.Id, new Cell(x, y))] = (sr, sr.color.a);
            staticObjects.Add(go);
        }
    }

    BlockView CreateView(PuzzleRules.Block b)
    {
        var v = Acquire();
        var art = Art != null ? Art.GetBlockSprite(b.Def.Id) : null;
        if (art == null) Debug.LogWarning($"[Puzzle] Thiếu sprite cho block {b.Def.Id}");
        float bs = Art != null && Art.blockScale > 0f ? Art.blockScale : 1f;
        v.Setup(b.Uid, b.Def, art, new Vector2(b.Def.Width * Pitch - cellGap, b.Def.Height * Pitch - cellGap) * bs, OrderFor(b));
        var it = Art != null && Art.itemConfig != null ? Art.itemConfig.Get(b.Def.Id) : null;
        if (it != null && !it.IsDefault) v.SetArtTweak(it.scale, it.offset * Pitch, it.scaleY);
        if (!string.IsNullOrEmpty(b.Def.Tag) && Art != null && Art.tagBadge != null)
            v.SetBadge(Art.tagBadge, new Vector2(b.Def.Width * Pitch - cellGap, b.Def.Height * Pitch - cellGap));
        v.transform.position = BlockCenter(b.GridId, b.Pos, b.Def);
        views[b.Uid] = v;
        return v;
    }

    static void FitSprite(SpriteRenderer sr, float size)
    {
        if (sr.sprite == null) return;
        Vector2 s = sr.sprite.bounds.size;
        sr.transform.localScale = new Vector3(size / s.x, size / s.y, 1f);
    }

    #endregion

    #region Toạ độ

    /// <summary>Kéo khay lên sát dưới hộp (như bản gốc) để camera zoom gần được. Chỉ dịch dọc, không đổi x.</summary>
    void TightenTray()
    {
        if (trayGap < 0f) return;
        var tray = Origin(PuzzleRules.InventoryId);
        if (tray == null || !Rules.Grids.TryGetValue(PuzzleRules.InventoryId, out var inv)) return;
        float bottom = float.MaxValue;
        foreach (var g in Rules.Grids.Values)
        {
            if (g.IsInventory) continue;
            var o = Origin(g.Id);
            if (o != null) bottom = Mathf.Min(bottom, o.position.y);
        }
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(false))
            if (sr.sprite != null && sr.sortingOrder == -60) bottom = Mathf.Min(bottom, sr.bounds.min.y);
        if (bottom == float.MaxValue) return;
        float height = inv.Height * Pitch - cellGap;
        float top = bottom - trayGap;
        var p = tray.position; p.y = top - height; tray.position = p;
    }

    /// <summary>Vùng nội dung để camera focus: mọi lưới (cả khay) + hình hộp/nắp/overlay (không tính nền).</summary>
    public Bounds ContentBounds() => ContentBounds(true);

    /// <summary>Như ContentBounds nhưng có thể bỏ khay: phần "bức ảnh" (hộp + lưới) dùng cho màn thắng.</summary>
    public Bounds ContentBounds(bool includeTray)
    {
        bool has = false;
        var result = new Bounds();
        void Add(Bounds b) { if (!has) { result = b; has = true; } else result.Encapsulate(b); }
        foreach (var g in Rules.Grids.Values)
        {
            if (!includeTray && g.IsInventory) continue;
            var o = Origin(g.Id);
            if (o == null) continue;
            var size = new Vector3(g.Width * Pitch - cellGap, g.Height * Pitch - cellGap, 0f);
            Add(new Bounds(o.position + size * 0.5f, size));
        }
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(false))
            if (sr.sprite != null && (sr.sortingOrder == -60 || sr.sortingOrder == 40) && sr.name != "TrayPanel")
                Add(sr.bounds);
        return result;
    }

    /// <summary>
    /// Giãn nền (sortingOrder -100, 1 hoặc 2 mảnh) quanh tâm của nó cho phủ kín khung nhìn camera.
    /// Cần khi CameraFit zoom ra vì khay to; nền vừa sẵn thì không đổi gì.
    /// </summary>
    public void CoverView(Camera camera)
    {
        if (camera == null) return;
        var bgs = new List<SpriteRenderer>();
        foreach (var sr in GetComponentsInChildren<SpriteRenderer>(false))
            if (sr.sprite != null && sr.sortingOrder == -100) bgs.Add(sr);
        if (bgs.Count == 0) return;
        var u = bgs[0].bounds;
        foreach (var sr in bgs) u.Encapsulate(sr.bounds);
        float halfH = camera.orthographicSize, halfW = halfH * camera.aspect;
        Vector2 c = u.center, v = camera.transform.position;
        float s = 1f;
        if (u.extents.x > 0f) s = Mathf.Max(s, (Mathf.Abs(v.x - c.x) + halfW) / u.extents.x);
        if (u.extents.y > 0f) s = Mathf.Max(s, (Mathf.Abs(v.y - c.y) + halfH) / u.extents.y);
        if (s <= 1.0001f) return;
        foreach (var sr in bgs)
        {
            var t = sr.transform;
            Vector2 p = t.position;
            t.position = new Vector3(c.x + (p.x - c.x) * s, c.y + (p.y - c.y) * s, t.position.z);
            t.localScale *= s;
        }
    }

    Transform Origin(string gridId) => origins.TryGetValue(gridId, out var t) ? t : null;

    Vector3 CellCenter(string gridId, Cell c)
    {
        var o = Origin(gridId).position;
        return o + new Vector3((c.x + 0.5f) * Pitch - cellGap * 0.5f, (c.y + 0.5f) * Pitch - cellGap * 0.5f, 0f);
    }

    Vector3 BlockCenter(string gridId, Cell pos, BlockDef def)
    {
        var o = Origin(gridId).position;
        return o + new Vector3(pos.x * Pitch + (def.Width * Pitch - cellGap) * 0.5f,
                               pos.y * Pitch + (def.Height * Pitch - cellGap) * 0.5f, 0f);
    }

    /// <summary>Hàng thấp vẽ đè hàng cao (đồ phía trước che đồ phía sau). Khay dưới bảng.</summary>
    int OrderFor(PuzzleRules.Block b) => (b.GridId == PuzzleRules.InventoryId ? 0 : 20) + 10 - Math.Min(9, b.Pos.y);

    /// <summary>Ô gần nhất để đặt block đang kéo (theo góc dưới-trái khung WxH của nó).</summary>
    Cell SnapPos(string gridId, Vector3 blockCenter, BlockDef def)
    {
        var o = Origin(gridId).position;
        Vector3 corner = blockCenter - new Vector3((def.Width * Pitch - cellGap) * 0.5f, (def.Height * Pitch - cellGap) * 0.5f, 0f);
        return new Cell(Mathf.RoundToInt((corner.x - o.x) / Pitch), Mathf.RoundToInt((corner.y - o.y) / Pitch));
    }

    BlockView ViewAt(Vector2 world, BlockView ignore = null)
    {
        BlockView best = null;
        int bestOrder = int.MinValue;
        foreach (var b in Rules.Blocks.Values)
        {
            if (!views.TryGetValue(b.Uid, out var v) || v == ignore || Origin(b.GridId) == null) continue;
            foreach (var c in b.Cells())
            {
                Vector3 cc = CellCenter(b.GridId, c);
                if (Mathf.Abs(world.x - cc.x) <= Pitch * 0.5f && Mathf.Abs(world.y - cc.y) <= Pitch * 0.5f
                    && v.sprite.sortingOrder > bestOrder)
                {
                    best = v; bestOrder = v.sprite.sortingOrder;
                }
            }
        }
        return best;
    }

    #endregion

    #region Ô xám dưới món

    void ClearSlots()
    {
        foreach (var s in slotCells.Values) if (s.sr != null) s.sr.DOKill();
        slotCells.Clear();
        coveredSlots.Clear();
        hiddenSlots.Clear();
    }

    /// <summary>Ô có món đặt lên thì mờ đi hẳn; món đang được nhấc lên không tính, nên ô cũ hiện lại ngay khi nhấc.</summary>
    void LateUpdate()
    {
        if (Rules == null || slotCells.Count == 0) return;
        coveredSlots.Clear();
        foreach (var b in Rules.Blocks.Values)
        {
            if (b.GridId == PuzzleRules.InventoryId) continue;
            if (dragging && held != null && b.Uid == held.Uid) continue;
            foreach (var c in b.Cells()) coveredSlots.Add((b.GridId, c));
        }
        foreach (var kv in slotCells)
        {
            bool hide = coveredSlots.Contains(kv.Key);
            if (hide == hiddenSlots.Contains(kv.Key) || kv.Value.sr == null) continue;
            if (hide) hiddenSlots.Add(kv.Key); else hiddenSlots.Remove(kv.Key);
            kv.Value.sr.DOKill();
            kv.Value.sr.DOFade(hide ? 0f : kv.Value.alpha, 0.12f);
        }
    }

    #endregion

    #region Input

    void Update()
    {
        if (!pollPointer) return;
        var pointer = Pointer.current;
        if (pointer == null || cam == null) return;
        Vector2 world = cam.ScreenToWorldPoint(pointer.position.ReadValue());

        if (pointer.press.wasPressedThisFrame) PointerDown(world);
        else if (pointer.press.isPressed && pressed) PointerDrag(world);
        else if (pointer.press.wasReleasedThisFrame && pressed) PointerUp(world);
    }

    bool CanInput => !IsBusy && (InputLocked == null || !InputLocked())
                     && !(pollPointer && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject());

    public void PointerDown(Vector2 world)
    {
        if (cam == null) cam = Camera.main;
        if (!CanInput) return;
        HideHint();   // người chơi bắt đầu thao tác: tắt gợi ý
        var v = ViewAt(world);
        if (v == null) return;
        if (Rules.Blocks[v.Uid].Locked) { ShakeNo(v); return; }   // thiết bị cố định: không nhấc lên được
        held = v;
        pressed = true;
        dragging = false;
        pressWorld = lastPointer = world;
        grabOffset = (Vector2)v.transform.position - world;
    }

    public void PointerDrag(Vector2 world)
    {
        if (held == null) return;
        if (!dragging)
        {
            if (Vector2.Distance(world, pressWorld) < dragThreshold) return;
            dragging = true;
            held.transform.DOKill();
            held.SetOrder(60);
            held.transform.DOScale(held.BaseScale * liftScale, 0.12f);
            OnPicked?.Invoke();
            if (held.Def.Trash) ShowTrashBin();
        }

        Vector3 target = world + grabOffset + Vector2.up * liftHeight;
        held.transform.position = Vector3.Lerp(held.transform.position, target, 0.6f);

        // Nghiêng theo vận tốc kéo (tối đa maxTilt độ)
        float vx = (world.x - lastPointer.x) / Mathf.Max(Time.deltaTime, 0.001f);
        tilt = Mathf.Lerp(tilt, Mathf.Clamp(-vx * 1.5f, -maxTilt, maxTilt), 0.25f);
        held.transform.localRotation = Quaternion.Euler(0, 0, tilt);
        lastPointer = world;

        UpdateHover();
        if (hoverTarget == null) UpdatePreview(); else HidePreview();
        if (held.Def.Trash && trashBin != null && trashBin.gameObject.activeSelf)
        {
            bool over = OverTrashBin(held);
            float k = ScaleFor(trashBinSprite, trashBinSize) * (over ? 1.18f : 1f);
            trashBin.transform.localScale = Vector3.Lerp(trashBin.transform.localScale, Vector3.one * k, 0.35f);
        }
    }

    public void PointerUp(Vector2 world)
    {
        pressed = false;
        var v = held;
        held = null;
        if (v == null) return;

        if (!dragging)
        {
            // Tap: block trên bảng về khay (GDD 2.2 — người chơi không xoay được)
            events.Clear();
            if (Rules.Blocks[v.Uid].GridId != PuzzleRules.InventoryId && Rules.ReturnToInventory(v.Uid, events)) PlayEvents();
            return;
        }

        dragging = false;
        tilt = 0f;
        HidePreview();
        SetHover(null);
        // Món chạy theo tay có độ trễ (lerp): tính chỗ thả theo vị trí NGÓN TAY, không theo vị trí đang trễ.
        v.transform.position = (Vector3)(world + grabOffset + Vector2.up * liftHeight) + Vector3.forward * v.transform.position.z;

        // 0) Rác thả vào thùng: bỏ đi
        if (v.Def.Trash && OverTrashBin(v))
        {
            events.Clear();
            if (Rules.TryDiscard(v.Uid, events)) { PlayDiscard(v); return; }
        }
        HideTrashBin();

        bool wrongShown = false;
        droppedUid = v.Uid;
        // 1) Ghép nếu đang trỏ vào món khác
        var target = FindCombineTarget(v);
        if (target != null)
        {
            events.Clear();
            var result = Rules.TryCombine(v.Uid, target.Uid, events);
            if (result == PuzzleRules.CombineResult.Combined) { PlayCombine(v, target); return; }
            if (result == PuzzleRules.CombineResult.WrongDirection) { ShowWrongMark(target, true); ShakeNo(target); wrongShown = true; }
        }

        // 2) Đặt vào lưới
        if (TryFindDrop(v, out string gridId, out Cell pos))
        {
            events.Clear();
            if (Rules.TryPlace(v.Uid, gridId, pos, events)) { OnPlaced?.Invoke(); PlayEvents(); return; }
        }

        // 3) Không hợp lệ: về chỗ cũ. Thả đè lên một món không ghép được thì báo bong bóng X trên món đó.
        if (!wrongShown)
        {
            var over = FindOverlapTarget(v);
            if (over != null) { ShowWrongMark(over, false); ShakeNo(over); wrongShown = true; }
        }
        if (!wrongShown) OnReturned?.Invoke();
        var b = Rules.Blocks[v.Uid];
        busyCount++;
        v.MoveTo(BlockCenter(b.GridId, b.Pos, b.Def), snapDuration).OnComplete(() =>
        {
            busyCount--;
            v.SetOrder(OrderFor(b));
        });
    }

    #endregion

    #region Ghép + preview

    /// <summary>Ô thả (def đặt tại pos trên lưới gridId) có trùng ô nào của món đích không.</summary>
    static bool DropTouches(BlockDef def, string gridId, Cell pos, PuzzleRules.Block target)
    {
        if (target.GridId != gridId) return false;
        foreach (var c in def.Cells)
        {
            var cell = pos + c;
            foreach (var t in target.Cells()) if (t.Equals(cell)) return true;
        }
        return false;
    }

    /// <summary>Món gần nhất đang bị món kéo đè lên (cùng bán kính với vùng ghép), không xét có luật ghép hay không.</summary>
    BlockView FindOverlapTarget(BlockView dragged)
    {
        BlockView best = null;
        float bestDist = float.MaxValue;
        foreach (var v in views.Values)
        {
            if (v == dragged) continue;
            float size = Mathf.Max(v.Def.Width, v.Def.Height) * Pitch;
            float radius = 0.2f * Pitch + 0.5f * size;
            float d = Vector2.Distance(dragged.transform.position, v.transform.position);
            if (d <= radius && d < bestDist) { best = v; bestDist = d; }
        }
        return best;
    }

    /// <summary>Vùng nhận diện bán kính (0.2 + 0.5 x kích thước) quanh tâm món đích (GDD 2.3).</summary>
    BlockView FindCombineTarget(BlockView dragged)
    {
        BlockView best = null;
        float bestDist = float.MaxValue;
        // Chỗ thả hợp lệ trên bảng (nếu có): món đích nào không bị ô thả này chạm tới thì coi là "đặt cạnh", không ghép.
        bool hasDrop = TryFindDrop(dragged, out string dropGrid, out Cell dropPos)
            && dropGrid != PuzzleRules.InventoryId && Rules.CanPlace(dragged.Uid, dropGrid, dropPos);
        foreach (var v in views.Values)
        {
            if (v == dragged) continue;
            if (Rules.ProbeCombine(dragged.Uid, v.Uid, out _) == PuzzleRules.CombineResult.None) continue;
            if (hasDrop && !DropTouches(dragged.Def, dropGrid, dropPos, Rules.Blocks[v.Uid])) continue;
            float size = Mathf.Max(v.Def.Width, v.Def.Height) * Pitch;
            float radius = 0.2f * Pitch + 0.5f * size;
            float d = Vector2.Distance(dragged.transform.position, v.transform.position);
            if (d <= radius && d < bestDist) { best = v; bestDist = d; }
        }
        return best;
    }

    void UpdateHover() => SetHover(FindCombineTarget(held));

    /// <summary>
    /// Món đích khi rê tới: ghép đúng chiều -> nhịp phồng + quầng sáng phía sau (gợi ý "thả vào đây");
    /// sai chiều -> chỉ phóng nhẹ như cũ (không lộ đáp án, thả xuống mới báo X).
    /// </summary>
    void SetHover(BlockView v)
    {
        if (hoverTarget == v) return;
        if (hoverTarget != null)
        {
            hoverTarget.transform.DOKill();
            hoverTarget.transform.DOScale(hoverTarget.BaseScale, 0.1f);
        }
        HideHoverGlow();
        if (fadedHeld != null) { fadedHeld.sprite.DOKill(); fadedHeld.sprite.DOFade(1f, 0.1f); fadedHeld = null; }
        hoverTarget = v;
        if (v == null || !showCombineHint) return;   // vẫn nhớ món đích để thả là ghép, chỉ bỏ hiệu ứng gợi ý

        bool valid = held != null && Rules.ProbeCombine(held.Uid, v.Uid, out _) == PuzzleRules.CombineResult.Combined;
        v.transform.DOKill();
        if (!valid)
        {
            v.transform.DOScale(v.BaseScale * hoverScale, 0.1f);
            return;
        }
        // Món đang kéo hơi trong để thấy món đích "đáp lại"
        fadedHeld = held;
        held.sprite.DOKill();
        held.sprite.DOFade(0.6f, 0.1f);
        v.transform.localScale = Vector3.one * v.BaseScale;
        v.transform.DOScale(v.BaseScale * (hoverScale + 0.05f), 0.35f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        if (fxGlowSprite != null)
        {
            if (hoverGlow == null) hoverGlow = NewFxRenderer("HoverGlow");
            hoverGlow.sprite = fxGlowSprite;
            hoverGlow.sortingOrder = v.sprite.sortingOrder - 1;
            hoverGlow.transform.position = v.transform.position;
            float size = FootprintSize(v) * 2.4f;
            hoverGlow.color = new Color(hoverGlowColor.r, hoverGlowColor.g, hoverGlowColor.b, 0f);
            hoverGlow.gameObject.SetActive(true);
            hoverGlow.transform.DOKill(); hoverGlow.DOKill();
            hoverGlow.transform.localScale = Vector3.one * ScaleFor(fxGlowSprite, size * 0.8f);
            hoverGlow.DOFade(hoverGlowColor.a, 0.15f);
            hoverGlow.transform.DOScale(ScaleFor(fxGlowSprite, size), 0.35f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        }
    }

    void HideHoverGlow()
    {
        if (hoverGlow == null) return;
        hoverGlow.transform.DOKill(); hoverGlow.DOKill();
        hoverGlow.gameObject.SetActive(false);
    }

    bool TryFindDrop(BlockView v, out string gridId, out Cell pos)
    {
        // Ưu tiên lưới bảng, rồi tới khay; lấy lưới mà block nằm gọn trong ô bật.
        string bestGrid = null; Cell bestPos = default;
        foreach (var g in Rules.Grids.Values)
        {
            if (Origin(g.Id) == null) continue;
            var p = SnapPos(g.Id, v.transform.position - Vector3.up * liftHeight, v.Def);
            if (!Rules.FitsShape(v.Def, g, p)) continue;
            if (bestGrid == null || !g.IsInventory) { bestGrid = g.Id; bestPos = p; }
        }
        gridId = bestGrid; pos = bestPos;
        return bestGrid != null;
    }

    void UpdatePreview()
    {
        HidePreview();
        if (!TryFindDrop(held, out string gridId, out Cell pos)) return;
        if (gridId == PuzzleRules.InventoryId) return;   // chỉ gợi ý chỗ thả trên bảng, không vẽ ô dưới món khi còn ở khay
        bool ok = Rules.CanPlace(held.Uid, gridId, pos);
        int i = 0;
        foreach (var c in held.Def.Cells)
        {
            var sr = PreviewCell(i++);
            sr.sprite = GridCellSprite;   // level đổi ảnh ô thì bóng đổi theo
            FitSprite(sr, PreviewSize);
            sr.transform.position = CellCenter(gridId, pos + c);
            sr.color = ok ? validColor : invalidColor;
            sr.gameObject.SetActive(true);
        }
    }

    /// <summary>Sprite ô của lưới bảng: ảnh ô riêng của level (khung_o) > ô bo góc mặc định > ô vuông cũ.</summary>
    Sprite GridCellSprite
    {
        get
        {
            var custom = Art != null ? Art.slotSprite : null;
            return custom != null ? custom : SlotSprite != null ? SlotSprite : cellSprite;
        }
    }

    /// <summary>Cỡ ô của lưới bảng, khớp với sprite ở GridCellSprite.</summary>
    float GridCellSize => Art != null && Art.slotSprite != null ? cellSize + cellGap * 0.5f
        : SlotSprite != null ? cellSize * (1f - slotInset * 2f) : cellSize;

    /// <summary>Ô gợi ý chỗ thả (bóng dưới món đang kéo): cùng sprite, cùng cỡ với ô lưới của vali, chỉ khác màu.</summary>
    float PreviewSize => GridCellSize;

    SpriteRenderer PreviewCell(int index)
    {
        while (previewCells.Count <= index)
        {
            var go = new GameObject("preview");
            go.transform.SetParent(transform, false);
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = GridCellSprite;   // giống ô lưới của vali
            sr.sortingOrder = -30;   // trên ô xám (-40), dưới mọi món (>= 1): bóng không đè lên món đang nằm trên bàn
            FitSprite(sr, PreviewSize);
            previewCells.Add(sr);
        }
        return previewCells[index];
    }

    void HidePreview()
    {
        foreach (var c in previewCells) c.gameObject.SetActive(false);
    }

    #region Thùng rác

    SpriteRenderer trashBin;

    [Tooltip("Khoảng cách (world unit) từ mép phải / mép dưới màn hình tới viền thùng rác")]
    public float trashBinMargin = 0.35f;

    /// <summary>Hiện thùng rác ở góc phải dưới cùng màn hình (tính theo camera lúc hiện, nên đúng cả khi CameraFit zoom).</summary>
    void ShowTrashBin()
    {
        if (trashBinSprite == null) return;
        if (trashBin == null) trashBin = NewFxRenderer("TrashBin");
        trashBin.sprite = trashBinSprite;
        trashBin.sortingOrder = 58;
        trashBin.color = Color.white;
        trashBin.transform.position = TrashBinCorner();
        trashBin.transform.DOKill();
        trashBin.gameObject.SetActive(true);
        trashBin.transform.localScale = Vector3.zero;
        trashBin.transform.DOScale(ScaleFor(trashBinSprite, trashBinSize), 0.2f).SetEase(Ease.OutBack);
    }

    /// <summary>Tâm thùng rác: góc phải dưới vùng camera nhìn thấy, lùi vào nửa cỡ thùng + lề.</summary>
    Vector3 TrashBinCorner()
    {
        var cam = Camera.main;
        if (cam == null || !cam.orthographic) return Vector3.zero;
        float h = cam.orthographicSize, w = h * cam.aspect;
        Vector3 c = cam.transform.position;
        float half = trashBinSize * 0.5f + trashBinMargin;
        return new Vector3(c.x + w - half, c.y - h + half, 0f);
    }

    void HideTrashBin()
    {
        if (trashBin == null || !trashBin.gameObject.activeSelf) return;
        trashBin.transform.DOKill();
        trashBin.transform.DOScale(0f, 0.15f).SetEase(Ease.InBack).OnComplete(() => trashBin.gameObject.SetActive(false));
    }

    bool OverTrashBin(BlockView v) => trashBin != null && trashBin.gameObject.activeSelf
        && Vector2.Distance(v.transform.position, trashBin.transform.position) <= trashBinSize * 0.75f;

    /// <summary>Món rác bay vào thùng, thu nhỏ rồi biến mất; thùng nảy lên rồi ẩn.</summary>
    void PlayDiscard(BlockView v)
    {
        views.Remove(v.Uid);
        busyCount++;
        v.transform.DOKill();
        float k = ScaleFor(trashBinSprite, trashBinSize);
        var seq = DOTween.Sequence().SetTarget(this);
        seq.Append(v.transform.DOMove(trashBin.transform.position, 0.18f).SetEase(Ease.InQuad));
        seq.Join(v.transform.DOScale(0f, 0.22f).SetEase(Ease.InBack));
        seq.Append(trashBin.transform.DOScale(k * 1.25f, 0.08f));
        seq.Append(trashBin.transform.DOScale(k, 0.15f).SetEase(Ease.OutBack));
        seq.AppendInterval(0.1f);
        seq.OnComplete(() =>
        {
            Release(v);
            HideTrashBin();
            busyCount--;
            OnPlaced?.Invoke();
            if (Rules.IsWin) OnWin?.Invoke();
        });
    }

    #endregion

    /// <summary>Bong bóng dấu X nảy lên ở góc trên của món đích (đuôi bong bóng chỉ vào món), giữ một nhịp rồi thu lại.</summary>
    /// <param name="countAsWrong">true: tính là ghép sai (đếm sao). false: chỉ là thả nhầm chỗ, vẫn phát tiếng báo.</param>
    void ShowWrongMark(BlockView target, bool countAsWrong)
    {
        if (countAsWrong) OnWrongCombine?.Invoke();
        else OnWrongDrop?.Invoke();
        if (wrongPivot == null || target == null) return;
        var t = wrongPivot;
        t.DOKill();
        // Đầu đuôi chạm góc trên-phải của món, bong bóng nằm chếch ra ngoài nên không che món.
        float w = target.Def.Width * Pitch, h = target.Def.Height * Pitch;
        Vector3 tip = target.transform.position + new Vector3(w * 0.22f, h * 0.5f - Pitch * 0.2f, -0.1f);
        // Sát mép phải khung hình thì lật điểm bám sang trái để bong bóng không tràn ra ngoài.
        float bubble = wrongMarkCells * Pitch;
        if (cam != null)
        {
            float right = cam.transform.position.x + cam.orthographicSize * cam.aspect - 0.1f;
            if (tip.x + bubble > right) tip.x = right - bubble;
        }
        t.position = tip;
        t.localScale = Vector3.zero;
        t.localRotation = Quaternion.Euler(0f, 0f, -10f);
        t.gameObject.SetActive(true);
        DOTween.Sequence().SetTarget(t)
            .Append(t.DOScale(1f, 0.22f).SetEase(Ease.OutBack))
            .Join(t.DOLocalRotate(Vector3.zero, 0.3f).SetEase(Ease.OutBack))
            .AppendInterval(0.55f)
            .Append(t.DOScale(0f, 0.15f).SetEase(Ease.InSine))
            .OnComplete(() => t.gameObject.SetActive(false));
    }

    #endregion

    #region Animation ghép

    SpriteRenderer hoverGlow;
    BlockView fadedHeld;
    readonly List<SpriteRenderer> fxPool = new List<SpriteRenderer>();

    SpriteRenderer NewFxRenderer(string name)
    {
        var go = new GameObject(name);
        go.transform.SetParent(transform, false);
        return go.AddComponent<SpriteRenderer>();
    }

    SpriteRenderer GetFx(Sprite sprite, int order)
    {
        SpriteRenderer sr = null;
        foreach (var f in fxPool) if (f != null && !f.gameObject.activeSelf) { sr = f; break; }
        if (sr == null) { sr = NewFxRenderer("fx"); fxPool.Add(sr); }
        sr.transform.DOKill(); sr.DOKill();
        sr.sprite = sprite;
        sr.sortingOrder = order;
        sr.transform.rotation = Quaternion.identity;
        sr.gameObject.SetActive(true);
        return sr;
    }

    static float ScaleFor(Sprite s, float worldSize) => s != null && s.bounds.size.x > 0f ? worldSize / s.bounds.size.x : 1f;

    float FootprintSize(BlockView v) => Mathf.Max(v.Def.Width, v.Def.Height) * Pitch;

    /// <summary>
    /// Ghép (~0.75s, bản nhẹ nhàng): món kéo TRÔI vào món đích (ease mềm, xoay ít, thu nhỏ vừa) trong lúc món đích nén nhẹ
    /// -> chạm: quầng sáng dịu + vài hạt lấp lánh trôi chậm -> món đích phồng nhẹ rồi tan -> món mới nở ra êm (vượt cỡ ít, đung đưa nhẹ).
    /// Món mới không vừa chỗ cũ thì nảy ra từ chỗ ghép rồi bay vòng cung về khay.
    /// </summary>
    void PlayCombine(BlockView dragged, BlockView target)
    {
        busyCount++;
        Vector3 center = target.transform.position;
        float size = Mathf.Max(FootprintSize(target), FootprintSize(dragged));
        const float absorb = 0.28f;

        // Công cụ giữ lại (GDD 2.3): block vẫn còn trong Rules sau TryCombine.
        bool keepDrag = Rules.Blocks.ContainsKey(dragged.Uid);
        bool keepTarget = Rules.Blocks.ContainsKey(target.Uid);
        if (!keepDrag) views.Remove(dragged.Uid);
        if (!keepTarget) views.Remove(target.Uid);
        dragged.transform.DOKill();
        target.transform.DOKill();
        target.transform.localScale = Vector3.one * target.BaseScale;
        dragged.SetOrder(65);

        var seq = DOTween.Sequence().SetTarget(this);
        // 1) Hút vào + nén đón (công cụ giữ lại: chỉ "chấm" vào món đích rồi về chỗ)
        Vector3 dip = keepDrag ? Vector3.Lerp(dragged.transform.position, center, 0.75f) : center;
        seq.Append(dragged.transform.DOMove(dip, absorb).SetEase(Ease.InOutSine));
        if (!keepDrag)
        {
            seq.Join(dragged.transform.DOScale(dragged.BaseScale * 0.7f, absorb).SetEase(Ease.InSine));
            seq.Join(dragged.transform.DORotate(new Vector3(0f, 0f, -8f), absorb));
        }
        else seq.Join(dragged.transform.DORotate(new Vector3(0f, 0f, -12f), absorb));
        seq.Join(target.transform.DOScale(new Vector3(target.BaseScale * 1.05f, target.BaseScale * 0.95f, 1f), absorb).SetEase(Ease.OutSine));

        // 2) Chạm
        seq.AppendCallback(() =>
        {
            if (!keepDrag) Release(dragged);
            Burst(center, size);
            OnMerged?.Invoke();
        });
        if (keepDrag)
        {
            var kb = Rules.Blocks[dragged.Uid];
            seq.Insert(absorb + 0.02f, dragged.transform.DORotate(Vector3.zero, 0.2f));
            seq.Insert(absorb + 0.02f, dragged.MoveTo(BlockCenter(kb.GridId, kb.Pos, kb.Def), snapDuration));
            seq.InsertCallback(absorb + 0.02f + snapDuration, () => dragged.SetOrder(OrderFor(kb)));
        }
        if (keepTarget)
        {
            seq.Append(target.transform.DOScale(target.BaseScale * 1.06f, 0.14f).SetEase(Ease.OutSine));
            seq.Append(target.transform.DOScale(target.BaseScale, 0.26f).SetEase(Ease.InOutSine));
        }
        else
        {
            seq.Append(target.transform.DOScale(target.BaseScale * 1.1f, 0.16f).SetEase(Ease.OutSine));
            seq.Join(target.sprite.DOFade(0f, 0.16f));
            seq.AppendCallback(() => Release(target));
        }

        // 3) Món mới
        float spawnAt = absorb + 0.05f;
        foreach (var e in events)
        {
            if (e.Type == PuzzleRules.EventType.Removed) continue;
            var b = Rules.Blocks[e.Uid];
            Vector3 dest = BlockCenter(b.GridId, b.Pos, b.Def);
            if (e.Type == PuzzleRules.EventType.Moved)
            {
                if (views.TryGetValue(e.Uid, out var mv)) seq.Insert(spawnAt, mv.MoveTo(dest, snapDuration));
                continue;
            }

            var v = CreateView(b);
            var t = v.transform;
            t.localScale = Vector3.zero;
            t.position = center;
            bool inPlace = (dest - center).sqrMagnitude < 0.01f;
            v.SetOrder(62);
            int finalOrder = OrderFor(b);
            if (inPlace)
            {
                seq.Insert(spawnAt, t.DOScale(v.BaseScale * 1.08f, 0.24f).SetEase(Ease.OutSine));
                seq.Insert(spawnAt + 0.24f, t.DOScale(v.BaseScale, 0.26f).SetEase(Ease.InOutSine));
                seq.Insert(spawnAt + 0.05f, t.DOPunchRotation(new Vector3(0f, 0f, 4f), 0.5f, 4, 0.5f));
            }
            else
            {
                seq.Insert(spawnAt, t.DOScale(v.BaseScale * 1.1f, 0.16f).SetEase(Ease.OutBack));
                seq.Insert(spawnAt + 0.12f, t.DOJump(dest, 1.2f, 1, 0.45f).SetEase(Ease.InOutQuad));
                seq.Insert(spawnAt + 0.45f, t.DOScale(v.BaseScale, 0.12f));
            }
            seq.InsertCallback(spawnAt + 0.55f, () => v.SetOrder(finalOrder));
        }

        seq.OnComplete(() =>
        {
            busyCount--;
            if (Rules.IsWin) OnWin?.Invoke();
        });
    }

    /// <summary>Quầng sáng dịu nở chậm + vài hạt lấp lánh trôi nhẹ ra quanh tâm.</summary>
    void Burst(Vector3 center, float size)
    {
        if (fxGlowSprite != null)
        {
            var flash = GetFx(fxGlowSprite, 70);
            flash.transform.position = center;
            flash.color = new Color(mergeFlashColor.r, mergeFlashColor.g, mergeFlashColor.b, mergeFlashColor.a * 0.6f);
            flash.transform.localScale = Vector3.one * ScaleFor(fxGlowSprite, size * 0.5f);
            flash.transform.DOScale(ScaleFor(fxGlowSprite, size * 1.6f), 0.55f).SetEase(Ease.OutSine);
            flash.DOFade(0f, 0.55f).SetEase(Ease.InSine).OnComplete(() => flash.gameObject.SetActive(false));

            // Quầng ấm còn đọng lại phía sau món mới
            var under = GetFx(fxGlowSprite, 15);
            under.transform.position = center;
            under.color = new Color(hoverGlowColor.r, hoverGlowColor.g, hoverGlowColor.b, 0.55f);
            under.transform.localScale = Vector3.one * ScaleFor(fxGlowSprite, size * 1.2f);
            under.transform.DOScale(ScaleFor(fxGlowSprite, size * 1.7f), 0.7f).SetEase(Ease.OutQuad);
            under.DOFade(0f, 0.7f).SetEase(Ease.InQuad).OnComplete(() => under.gameObject.SetActive(false));
        }
        if (fxSparkleSprite == null) return;
        const int count = 6;
        float start = UnityEngine.Random.Range(0f, 360f);
        for (int i = 0; i < count; i++)
        {
            var sp = GetFx(fxSparkleSprite, 71);
            float ang = (start + i * 360f / count + UnityEngine.Random.Range(-12f, 12f)) * Mathf.Deg2Rad;
            var dir = new Vector3(Mathf.Cos(ang), Mathf.Sin(ang), 0f);
            float dist = size * UnityEngine.Random.Range(0.45f, 0.75f);
            float s = size * UnityEngine.Random.Range(0.12f, 0.2f);
            var c = sparkleColors.Length > 0 ? sparkleColors[i % sparkleColors.Length] : Color.white;
            sp.color = c;
            sp.transform.position = center + dir * size * 0.15f;
            sp.transform.localScale = Vector3.zero;
            float dur = UnityEngine.Random.Range(0.6f, 0.8f);
            sp.transform.DOMove(center + dir * dist, dur).SetEase(Ease.OutSine);
            sp.transform.DORotate(new Vector3(0f, 0f, UnityEngine.Random.Range(-60f, 60f)), dur, RotateMode.FastBeyond360);
            DOTween.Sequence().SetTarget(sp.transform)
                .Append(sp.transform.DOScale(ScaleFor(fxSparkleSprite, s), dur * 0.4f).SetEase(Ease.OutSine))
                .Append(sp.transform.DOScale(0f, dur * 0.6f).SetEase(Ease.InSine))
                .OnComplete(() => sp.gameObject.SetActive(false));
        }
    }

    /// <summary>Lắc "không" cho món đích khi ghép sai chiều.</summary>
    void ShakeNo(BlockView v)
    {
        var t = v.transform;
        t.DOKill(true);
        t.localScale = Vector3.one * v.BaseScale;
        var b = Rules.Blocks[v.Uid];
        Vector3 home = BlockCenter(b.GridId, b.Pos, b.Def);
        t.position = home;
        t.DOPunchPosition(Vector3.right * 0.18f, 0.4f, 14, 0.6f).OnComplete(() => t.position = home);
        t.DOPunchRotation(new Vector3(0f, 0f, 6f), 0.4f, 10, 0.6f);
    }

    #endregion

    #region Hint + tự chơi (PuzzleSolver)

    [Header("Hint")]
    [Tooltip("Màu ô đích khi gợi ý đặt món")]
    public Color hintCellColor = new Color(1f, 0.85f, 0.3f, 0.6f);
    [Tooltip("Độ đậm bóng món chạy từ chỗ cũ tới đích")]
    [Range(0f, 1f)] public float hintGhostAlpha = 0.75f;

    SpriteRenderer hintGhost;
    readonly List<SpriteRenderer> hintCells = new List<SpriteRenderer>();
    readonly List<BlockView> hintPulsed = new List<BlockView>();
    bool hintShowsBin;

    public bool HasHint => hintGhost != null && hintGhost.gameObject.activeSelf;

    /// <summary>Người chơi đang chạm / kéo món (hướng dẫn chờ thả tay rồi mới hiện gợi ý tiếp).</summary>
    public bool IsHolding => pressed || dragging || held != null;

    SpriteRenderer hintHand;
    /// <summary>Cỡ bàn tay hướng dẫn theo đơn vị world.</summary>
    const float HintHandSize = 2.2f;
    /// <summary>Góc nghiêng bàn tay hướng dẫn (độ, dương = ngược chiều kim đồng hồ: ngón chỉ chéo lên-trái).</summary>
    const float HintHandAngle = 30f;
    /// <summary>Đầu ngón trỏ trong ảnh tut_hand (tỉ lệ từ góc dưới-trái): ảnh 400x520, ngón chỉ thẳng lên, đầu ngón ~(158, 30) px từ góc trên-trái.</summary>
    static readonly Vector2 HintHandTip = new Vector2(0.395f, 0.94f);

    /// <summary>
    /// Gợi ý một nước: bóng mờ của món chạy lặp từ chỗ cũ tới đích, món (và món đích khi ghép) nhịp nhẹ,
    /// đặt món thì tô các ô đích. Tắt khi người chơi chạm bàn, khi tự chơi hoặc khi dọn level.
    /// </summary>
    public void ShowHint(PuzzleSolver.Move m) => ShowHint(m, null);

    /// <summary>Như ShowHint, kèm bàn tay (hand != null) chạy theo bóng mờ — dùng cho hướng dẫn Level 1.</summary>
    public void ShowHint(PuzzleSolver.Move m, Sprite hand)
    {
        HideHint();
        if (!views.TryGetValue(m.Uid, out var src)) return;
        Vector3 from = src.transform.position, to;
        switch (m.Kind)
        {
            case PuzzleSolver.MoveKind.Combine:
                if (!views.TryGetValue(m.TargetUid, out var target)) return;
                to = target.transform.position;
                Pulse(target);
                break;
            case PuzzleSolver.MoveKind.Place:
                if (Origin(m.GridId) == null) return;
                to = BlockCenter(m.GridId, m.Pos, src.Def);
                int i = 0;
                foreach (var c in src.Def.Cells)
                {
                    var sr = HintCell(i++);
                    sr.sprite = GridCellSprite;
                    FitSprite(sr, PreviewSize);
                    sr.transform.position = CellCenter(m.GridId, m.Pos + c);
                    sr.color = hintCellColor;
                    sr.gameObject.SetActive(true);
                    sr.DOKill();
                    sr.DOFade(hintCellColor.a * 0.35f, 0.5f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
                }
                break;
            case PuzzleSolver.MoveKind.Return:
            {
                var probe = Rules.Clone();
                if (!probe.ReturnToInventory(m.Uid, null)) return;
                var b = probe.Blocks[m.Uid];
                to = BlockCenter(b.GridId, b.Pos, b.Def);
                break;
            }
            default:
                ShowTrashBin();
                hintShowsBin = trashBin != null;
                to = hintShowsBin ? trashBin.transform.position : from + Vector3.up * Pitch;
                break;
        }

        // Bóng mờ: cùng sprite, cùng cỡ thật với món (tính trước khi món bắt đầu nhịp).
        if (hintGhost == null) hintGhost = NewFxRenderer("HintGhost");
        hintGhost.sprite = src.sprite.sprite;
        hintGhost.sortingOrder = 62;
        Vector3 ws = src.transform.lossyScale, ps = transform.lossyScale;
        hintGhost.transform.localScale = new Vector3(ws.x / ps.x, ws.y / ps.y, 1f);
        hintGhost.transform.rotation = Quaternion.identity;
        hintGhost.gameObject.SetActive(true);
        Pulse(src);

        // Bàn tay: con của bóng mờ (chạy cùng), đầu ngón trỏ ở tâm món, luôn rõ (không mờ theo bóng).
        if (hand != null)
        {
            if (hintHand == null)
            {
                hintHand = new GameObject("HintHand").AddComponent<SpriteRenderer>();
                hintHand.sortingOrder = 63;
            }
            hintHand.transform.SetParent(hintGhost.transform, false);
            hintHand.sprite = hand;
            hintHand.color = Color.white;
            Vector3 gs = hintGhost.transform.localScale;
            float k = HintHandSize / Mathf.Max(hand.bounds.size.x, hand.bounds.size.y);
            hintHand.transform.localScale = new Vector3(k / gs.x, k / gs.y, 1f);
            // Dời để đầu ngón trỏ (HintHandTip, tính theo tỉ lệ ảnh từ góc dưới-trái) trùng tâm bóng mờ.
            var hb = hand.bounds;
            // Nghiêng tay HintHandAngle độ quanh đầu ngón (ngón chỉ chéo lên-trái, cổ tay xuống-phải).
            Vector3 tip = hb.min + Vector3.Scale(hb.size, (Vector3)HintHandTip);
            var rot = Quaternion.Euler(0f, 0f, HintHandAngle);
            Vector3 off = rot * (tip * k);
            hintHand.transform.localRotation = rot;
            hintHand.transform.localPosition = new Vector3(-off.x / gs.x, -off.y / gs.y, -0.05f);
            hintHand.gameObject.SetActive(true);
        }
        else if (hintHand != null) hintHand.gameObject.SetActive(false);

        Color baseCol = new Color(1f, 1f, 1f, 0f);
        hintGhost.transform.DOKill(); hintGhost.DOKill();
        DOTween.Sequence().SetTarget(hintGhost)
            .AppendCallback(() => { hintGhost.transform.position = from + Vector3.back * 0.1f; hintGhost.color = baseCol; })
            .Append(hintGhost.DOFade(hintGhostAlpha, 0.2f))
            .Append(hintGhost.transform.DOMove(to + Vector3.back * 0.1f, 0.75f).SetEase(Ease.InOutSine))
            .AppendInterval(0.25f)
            .Append(hintGhost.DOFade(0f, 0.25f))
            .AppendInterval(0.35f)
            .SetLoops(-1);
    }

    public void HideHint()
    {
        if (hintGhost != null)
        {
            DOTween.Kill(hintGhost); hintGhost.transform.DOKill(); hintGhost.DOKill();
            hintGhost.gameObject.SetActive(false);
        }
        foreach (var c in hintCells) { c.DOKill(); c.gameObject.SetActive(false); }
        if (hintHand != null) hintHand.gameObject.SetActive(false);
        foreach (var v in hintPulsed)
        {
            if (v == null || !views.ContainsValue(v)) continue;
            v.transform.DOKill();
            v.transform.localScale = Vector3.one * v.BaseScale;
        }
        hintPulsed.Clear();
        if (hintShowsBin) { hintShowsBin = false; HideTrashBin(); }
    }

    void Pulse(BlockView v)
    {
        v.transform.DOKill();
        v.transform.localScale = Vector3.one * v.BaseScale;
        v.transform.DOScale(v.BaseScale * 1.08f, 0.4f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
        hintPulsed.Add(v);
    }

    SpriteRenderer HintCell(int index)
    {
        while (hintCells.Count <= index)
        {
            var sr = NewFxRenderer("hint-cell");
            sr.sortingOrder = -29;   // như bóng chỗ thả: trên ô lưới, dưới mọi món
            hintCells.Add(sr);
        }
        return hintCells[index];
    }

    /// <summary>
    /// Làm một nước của bộ giải kèm animation như người chơi tự làm (Complete Level). Bàn bận cho tới khi animation xong;
    /// nước cuối làm khay trống thì bàn tự báo OnWin. false nếu luật không cho (không làm gì).
    /// </summary>
    public bool PlayMove(PuzzleSolver.Move m)
    {
        HideHint();
        if (!views.TryGetValue(m.Uid, out var v)) return false;
        events.Clear();
        droppedUid = m.Uid;
        switch (m.Kind)
        {
            case PuzzleSolver.MoveKind.Combine:
                if (!views.TryGetValue(m.TargetUid, out var target)) return false;
                if (Rules.TryCombine(m.Uid, m.TargetUid, events) != PuzzleRules.CombineResult.Combined) return false;
                OnPicked?.Invoke();
                PlayCombine(v, target);
                return true;
            case PuzzleSolver.MoveKind.Place:
                if (!Rules.TryPlace(m.Uid, m.GridId, m.Pos, events)) return false;
                OnPlaced?.Invoke();
                PlayEvents();
                return true;
            case PuzzleSolver.MoveKind.Return:
                if (!Rules.ReturnToInventory(m.Uid, events)) return false;
                PlayEvents();
                return true;
            default:
                ShowTrashBin();
                if (!Rules.TryDiscard(m.Uid, events)) { HideTrashBin(); return false; }
                if (trashBin != null) PlayDiscard(v); else PlayEvents();
                return true;
        }
    }

    #endregion

    #region Animation theo sự kiện luật

    void PlayEvents()
    {
        busyCount++;
        var seq = DOTween.Sequence().SetTarget(this);
        foreach (var e in events)
        {
            switch (e.Type)
            {
                case PuzzleRules.EventType.Moved:
                {
                    var b = Rules.Blocks[e.Uid];
                    var v = views[e.Uid];
                    v.SetOrder(60);
                    if (e.Uid != droppedUid && b.GridId == PuzzleRules.InventoryId) OnReturned?.Invoke();
                    seq.Join(v.MoveTo(BlockCenter(b.GridId, b.Pos, b.Def), snapDuration)
                        .OnComplete(() => { v.SetOrder(OrderFor(b)); v.Land(); }));
                    break;
                }
                case PuzzleRules.EventType.Removed:
                {
                    if (!views.TryGetValue(e.Uid, out var v)) break;
                    views.Remove(e.Uid);
                    v.transform.DOKill();
                    seq.Join(v.transform.DOScale(0f, 0.18f).SetEase(Ease.InBack).OnComplete(() => Release(v)));
                    break;
                }
                case PuzzleRules.EventType.Spawned:
                {
                    var b = Rules.Blocks[e.Uid];
                    var v = CreateView(b);
                    v.transform.localScale = Vector3.zero;
                    seq.Insert(0.15f, v.transform.DOScale(v.BaseScale, 0.3f).SetEase(Ease.OutBack));
                    break;
                }
            }
        }
        seq.OnComplete(() =>
        {
            busyCount--;
            if (Rules.IsWin) OnWin?.Invoke();
        });
    }

    #endregion

    void OnDisable()
    {
        DOTween.Kill(this);
        if (wrongPivot != null) wrongPivot.DOKill();
    }
}
