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

    const string FrameSpritePath = "Board/cell_frame";
    static Sprite frameSprite;
    static bool frameLoaded;

    /// <summary>Khung ô dùng chung cho lưới bảng ở mọi chapter (Resources/Board/cell_frame, bản khung_o chuẩn).</summary>
    static Sprite FrameSprite
    {
        get
        {
            if (!frameLoaded) { frameSprite = Resources.Load<Sprite>(FrameSpritePath); frameLoaded = true; }
            return frameSprite;
        }
    }

    [Tooltip("Mọi lưới dùng chung khung ô Resources/Board/cell_frame. Tắt = mỗi level dùng khung_o riêng hoặc ô bo góc mặc định")]
    public bool useSharedCellFrame = true;

    Sprite SharedFrame => useSharedCellFrame ? FrameSprite : null;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetSlotSprite() { slotSprite = null; slotLoaded = false; frameSprite = null; frameLoaded = false; }
    public Color validColor = new Color(0.45f, 0.9f, 0.45f, 0.55f);
    public Color invalidColor = new Color(0.95f, 0.35f, 0.35f, 0.55f);

    [Header("Thùng rác (GDD isTrash)")]
    [Tooltip("ui_trashcan: chỉ hiện khi đang cầm món rác, góc dưới phải màn hình")]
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
    readonly HashSet<BlockView> pendingKnifeInputs = new HashSet<BlockView>();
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
            foreach (var (overlay, visual) in OverlayViews())
            {
                ApplyOverlayLayout(overlay, visual, art.containerWidth / art.container.bounds.size.x);
                ApplyOverlayReveal(overlay, visual.gameObject);
            }
            foreach (var g in Rules.Grids.Values)
                if (!origins.ContainsKey(g.Id)) Debug.LogError($"[Puzzle] Scene level thiếu anchor lưới {g.Id}", this);
        }
        else BuildStage(art);
        if (IsBaked) LayoutBackground(art, true);
        foreach (var decor in GetComponentsInChildren<WinRevealDecor>(false))
            if (decor.enabled) decor.ResetOpacity();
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
        RestoreMortar();
        ReleasePendingKnifeInputs();
        foreach (var v in views.Values) if (v != null) Release(v);
        views.Clear();
        ClearSlots();
        foreach (var go in staticObjects) if (go != null) Destroy(go);
        staticObjects.Clear();
        origins.Clear();
        HidePreview();
        HideHoverGlow();
        ResetTrashBin();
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

    // ---- Nền: sprite theo thư mục 1_nen (LevelArt) hoặc LevelItemConfigSO.background, cộng phóng / dịch đã lưu ----
    SpriteRenderer bgTopSr, bgBottomSr;
    Vector2 bgTopBasePos;
    float bgTopBaseScale;

    /// <summary>Đặt sprite + vị trí + cỡ nền. reuse = dùng lại object Background có sẵn trong scene level (đã bake).</summary>
    void LayoutBackground(LevelArtSO art, bool reuse)
    {
        var cfg = art != null ? art.itemConfig : null;
        bool custom = cfg != null && cfg.background != null;
        Sprite top = custom ? cfg.background : art != null ? art.background : null;
        Sprite bottom = custom ? cfg.backgroundBottom : art != null ? art.backgroundBottom : null;
        bgTopSr = reuse ? ChildRenderer("Background") : null;
        bgBottomSr = reuse ? ChildRenderer("BackgroundBottom") : null;
        bgTopBaseScale = 0f;
        bgFollowing = false;
        if (top == null)
        {
            if (bgTopSr != null) bgTopSr.gameObject.SetActive(false);
            if (bgBottomSr != null) bgBottomSr.gameObject.SetActive(false);
            return;
        }
        float k = cfg != null ? cfg.BackgroundScale : 1f;
        Vector2 off = cfg != null ? cfg.backgroundOffset : Vector2.zero;
        Vector2 posT = Vector2.zero, posB = Vector2.zero;
        float scaleT, scaleB = 1f;
        if (bottom != null)
        {
            // Nền 2 mảnh cùng bề rộng: ghép dọc, phủ bề rộng 10.8, căn giữa theo tổng chiều cao.
            Vector2 ts = top.bounds.size, bs2 = bottom.bounds.size;
            float kt = 10.8f / ts.x, kb = 10.8f / bs2.x;
            float total = ts.y * kt + bs2.y * kb;
            float s = Mathf.Max(1f, 19.6f / total);
            float topY = total * s * 0.5f;
            posT = new Vector2(0f, topY - ts.y * kt * s * 0.5f);
            posB = new Vector2(0f, topY - ts.y * kt * s - bs2.y * kb * s * 0.5f);
            scaleT = kt * s; scaleB = kb * s;
        }
        else
        {
            Vector2 bs = top.bounds.size;
            scaleT = Mathf.Max(10.8f / bs.x, 24f / bs.y);
        }
        if (bgTopSr == null) bgTopSr = NewStatic("Background", top, -100, Vector2.zero);
        bgTopSr.sprite = top;
        bgTopSr.gameObject.SetActive(true);
        bgTopSr.transform.position = posT * k + off;
        bgTopSr.transform.localScale = Vector3.one * scaleT * k;
        bgTopBasePos = posT; bgTopBaseScale = scaleT;
        bgTopDesign = (bgTopSr.transform.position, scaleT * k);
        if (bottom != null)
        {
            if (bgBottomSr == null) bgBottomSr = NewStatic("BackgroundBottom", bottom, -100, Vector2.zero);
            bgBottomSr.sprite = bottom;
            bgBottomSr.gameObject.SetActive(true);
            bgBottomSr.transform.position = posB * k + off;
            bgBottomSr.transform.localScale = Vector3.one * scaleB * k;
            bgBottomDesign = (bgBottomSr.transform.position, scaleB * k);
        }
        else if (bgBottomSr != null) bgBottomSr.gameObject.SetActive(false);
    }

    // Vị trí / cỡ nền ở khung thiết kế (camera chưa zoom); nền bám camera thì quy đổi theo camera mỗi khung hình.
    (Vector3 pos, float scale) bgTopDesign, bgBottomDesign;
    bool bgFollowing;
    CameraFit camFit;

    bool BackgroundFollows => Art != null && Art.itemConfig != null && Art.itemConfig.backgroundFollowCamera;

    void FollowCameraBackground()
    {
        if (bgTopSr == null || bgTopBaseScale <= 0f) return;
        bool follow = BackgroundFollows;
        if (!follow && !bgFollowing) return;
        var c = Camera.main;
        if (camFit == null && c != null) camFit = c.GetComponent<CameraFit>();
        if (c == null || camFit == null || camFit.HomeSize <= 0f) return;
        float f = follow ? c.orthographicSize / camFit.HomeSize : 1f;
        Vector2 d = follow ? (Vector2)(c.transform.position - camFit.HomePosition) : Vector2.zero;
        Vector2 home = camFit.HomePosition;
        Place(bgTopSr, bgTopDesign);
        if (bgBottomSr != null && bgBottomSr.gameObject.activeSelf) Place(bgBottomSr, bgBottomDesign);
        bgFollowing = follow;

        void Place(SpriteRenderer sr, (Vector3 pos, float scale) design)
        {
            Vector2 p = home + d + ((Vector2)design.pos - home) * f;
            sr.transform.position = new Vector3(p.x, p.y, design.pos.z);
            sr.transform.localScale = Vector3.one * design.scale * f;
        }
    }

    SpriteRenderer ChildRenderer(string name)
    {
        var t = transform.Find(name);
        return t != null ? t.GetComponent<SpriteRenderer>() : null;
    }

    /// <summary>Đọc phóng / dịch nền đang hiện so với nền gốc (để lưu vào LevelItemConfigSO). false = chưa có nền.</summary>
    public bool TryReadBackgroundTweak(out float scale, out Vector2 offset)
    {
        scale = 1f; offset = Vector2.zero;
        // Nền đang bám camera thì vị trí trên scene không phải số đã lưu: không đọc (giữ số cũ).
        if (bgTopSr == null || bgTopBaseScale <= 0f || bgFollowing) return false;
        scale = bgTopSr.transform.localScale.x / bgTopBaseScale;
        offset = (Vector2)bgTopSr.transform.position - bgTopBasePos * scale;
        return true;
    }

    /// <summary>Nền, khung chứa, khay và gốc toạ độ của từng lưới.</summary>
    void BuildStage(LevelArtSO art)
    {
        LayoutBackground(art, false);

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
                    ApplyOverlayLayout(o, ov.transform, k);
                    ApplyOverlayReveal(o, ov.gameObject);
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

    public IEnumerable<(LevelArtSO.Overlay overlay, Transform visual)> OverlayViews()
    {
        if (Art == null || Art.container == null || Art.overlays == null) yield break;
        var matched = new HashSet<Transform>();
        foreach (var overlay in Art.overlays)
        {
            if (overlay == null || overlay.sprite == null) continue;
            foreach (Transform child in transform)
            {
                if (child.name != overlay.sprite.name || matched.Contains(child)) continue;
                if (!child.TryGetComponent<SpriteRenderer>(out var renderer) || renderer.sprite != overlay.sprite) continue;
                matched.Add(child);
                yield return (overlay, child);
                break;
            }
        }
    }

    static void ApplyOverlayReveal(LevelArtSO.Overlay overlay, GameObject visual)
    {
        var reveal = visual.GetComponent<WinRevealDecor>();
        if (overlay.revealOnWin || overlay.ghostAlpha > 0f)
        {
            if (reveal == null) reveal = visual.AddComponent<WinRevealDecor>();
            reveal.ghostAlpha = Mathf.Clamp01(overlay.ghostAlpha);
            reveal.enabled = true;
            reveal.ResetOpacity();
        }
        else if (reveal != null)
        {
            reveal.enabled = false;
            var renderer = visual.GetComponent<SpriteRenderer>();
            var color = renderer.color;
            color.a = 1f;
            renderer.color = color;
        }
    }

    static void ApplyOverlayLayout(LevelArtSO.Overlay overlay, Transform visual, float factor)
    {
        float x = overlay.scale > 0f ? overlay.scale : 1f;
        float y = overlay.scaleY > 0f ? overlay.scaleY : x;
        visual.position = new Vector3(overlay.center.x, overlay.center.y, visual.position.z);
        visual.localScale = new Vector3(factor * x, factor * y, factor * x);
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
            sr.sprite = GridCellSprite;
            sr.color = UsesFrameSprite ? Color.white : slot != null ? slotColor : cellColor;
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
        if (Art != null && Art.itemConfig != null) bs *= Art.itemConfig.ItemScale;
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
        if (camera == null || BackgroundFollows) return;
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
        FollowCameraBackground();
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
        if (Rules.Blocks[v.Uid].Locked) return;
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
        if (held.Def.Trash)
        {
            bool over = OverTrashBin(held);
            SetTrashHover(over);
            if (over) HidePreview();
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

    /// <summary>Sprite ô của lưới bảng: khung chung (cell_frame) > ảnh ô riêng của level (khung_o) > ô bo góc mặc định > ô vuông cũ.</summary>
    Sprite GridCellSprite
    {
        get
        {
            if (SharedFrame != null) return SharedFrame;
            var custom = Art != null ? Art.slotSprite : null;
            return custom != null ? custom : SlotSprite != null ? SlotSprite : cellSprite;
        }
    }

    /// <summary>Ô đang dùng ảnh khung (khung chung hoặc khung_o của level): vẽ màu gốc, cỡ phủ cả khe.</summary>
    bool UsesFrameSprite => SharedFrame != null || (Art != null && Art.slotSprite != null);

    /// <summary>Cỡ ô của lưới bảng, khớp với sprite ở GridCellSprite.</summary>
    float GridCellSize => UsesFrameSprite ? cellSize + cellGap * 0.5f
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
    SpriteRenderer trashLidOpen, trashLidClosed;
    Sprite trashBodySprite;
    Transform trashMouth, trashInside, trashHinge;
    Vector3 trashBodyBaseScale = Vector3.one;
    Vector3 trashOpenPos, trashClosedPos, trashOpenScale, trashClosedScale;
    Color trashBodyTint = Color.white, trashOpenTint = Color.white, trashClosedTint = Color.white;
    float trashAlpha, trashLidProgress;
    Tween trashLidTween;
    Transform trashRoot;                 // reveal / hide / squash độc lập với scale hover của sprite con
    Tween trashVisibility, trashHoverTween;
    Vector3 trashAnchor;
    bool trashVisible, trashHovered;
    BlockView discardingBlock;           // đã bỏ khỏi rules/views, vẫn phải trả pool nếu reset giữa tween

    [Tooltip("Khoảng cách (world unit) từ mép phải / mép dưới màn hình tới viền thùng rác")]
    public float trashBinMargin = 0.35f;
    const float TrashRevealDuration = 0.24f;
    const float TrashHideDuration = 0.19f;
    const float TrashSlide = 0.5f;
    const float TrashLidDuration = 0.18f;

    // The visual prefab is loaded from Resources, keeping existing baked scenes
    // compatible. Edit Body / LidOpen / LidClosed and the three markers in Prefab Mode.
    bool TryCreateTrashPrefab()
    {
        var prefab = Resources.Load<GameObject>("Board/TrashBin");
        if (prefab == null) return false;
        var instance = Instantiate(prefab, transform, false);
        var visual = instance.transform.Find("Body");
        var body = visual != null ? visual.GetComponent<SpriteRenderer>() : null;
        var openPose = visual != null ? visual.Find("LidOpen") : null;
        var closedPose = visual != null ? visual.Find("LidClosed") : null;
        var open = openPose != null ? openPose.GetComponent<SpriteRenderer>() : null;
        var closed = closedPose != null ? closedPose.GetComponent<SpriteRenderer>() : null;
        if (body == null || body.sprite == null || open == null || open.sprite == null || closed == null || closed.sprite == null)
        {
            Debug.LogWarning("TrashBin prefab missing required Body, LidOpen or LidClosed; using fallback art.");
            Destroy(instance);
            return false;
        }
        trashRoot = instance.transform;
        trashBin = body;
        trashLidOpen = open;
        trashLidClosed = closed;
        trashBodySprite = body.sprite;
        trashMouth = visual.Find("Mouth");
        trashInside = visual.Find("Inside");
        trashHinge = visual.Find("Hinge");
        // LidOpen can be inactive in the prefab for a clean closed-pose preview.
        open.gameObject.SetActive(true);
        closed.gameObject.SetActive(true);
        return true;
    }

    void CacheTrashVisual()
    {
        trashBodyBaseScale = trashBin.transform.localScale;
        trashBodyTint = trashBin.color;
        if (trashLidOpen == null || trashLidClosed == null) return;
        trashOpenPos = trashLidOpen.transform.localPosition;
        trashClosedPos = trashLidClosed.transform.localPosition;
        trashOpenScale = trashLidOpen.transform.localScale;
        trashClosedScale = trashLidClosed.transform.localScale;
        trashOpenTint = trashLidOpen.color;
        trashClosedTint = trashLidClosed.color;
    }

    Vector3 TrashBodyScale(float multiplier = 1f) =>
        trashBodyBaseScale * (ScaleFor(trashBinSprite, trashBinSize) * multiplier);

    static Color TrashWithAlpha(Color tint, float alpha) => new Color(tint.r, tint.g, tint.b, tint.a * alpha);

    Vector3 TrashMarkerPosition(Transform marker, float defaultOffset)
    {
        if (marker == null) return trashAnchor + Vector3.up * trashBinSize * defaultOffset;
        // Compute the resting position, independent of the current hover/reveal scale.
        Vector3 local = trashBin.transform.localPosition +
            trashBin.transform.localRotation * Vector3.Scale(TrashBodyScale(), marker.localPosition);
        return trashAnchor + trashRoot.parent.TransformVector(trashRoot.localRotation * local);
    }

    // Sprite layers retain the original full canvas and pivot. Only the two
    // lid poses move/fade, so the bottom of the bin never shifts.
    void LoadTrashLid()
    {
        trashBodySprite = Resources.Load<Sprite>("Board/trash_bin_body");
        var open = Resources.Load<Sprite>("Board/trash_bin_lid_open");
        var closed = Resources.Load<Sprite>("Board/trash_bin_lid_closed");
        if (trashBodySprite == null || open == null || closed == null)
        {
            trashBodySprite = null; // fall back to existing combined art
            return;
        }
        trashLidOpen = NewFxRenderer("lid-open");
        trashLidOpen.transform.SetParent(trashBin.transform, false);
        trashLidOpen.sprite = open;
        trashLidOpen.sortingOrder = 59;
        trashLidClosed = NewFxRenderer("lid-closed");
        trashLidClosed.transform.SetParent(trashBin.transform, false);
        trashLidClosed.sprite = closed;
        trashLidClosed.sortingOrder = 59;
    }

    void SetTrashAlpha(float alpha)
    {
        trashAlpha = alpha;
        if (trashBin == null) return;
        trashBin.color = TrashWithAlpha(trashBodyTint, alpha);
        SetTrashLidPose(trashLidProgress);
    }

    void SetTrashLidPose(float progress)
    {
        trashLidProgress = Mathf.Clamp01(progress);
        if (trashLidOpen == null || trashLidClosed == null) return;
        float t = trashLidProgress;
        float blend = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.25f, 0.75f, t));
        // Compress around the hinge, not around the sprite centre. Both
        // views overlap briefly at the nearly-flat intermediate position.
        float hinge = trashHinge != null ? trashHinge.localPosition.y : 1.55f;
        float openY = Mathf.Lerp(0.40f, 1f, t);
        float closedY = Mathf.Lerp(1f, 0.38f, t);
        trashLidOpen.transform.localScale = Vector3.Scale(trashOpenScale, new Vector3(1f, openY, 1f));
        trashLidOpen.transform.localPosition = trashOpenPos + Vector3.up * (hinge - trashOpenPos.y) * (1f - openY);
        trashLidClosed.transform.localScale = Vector3.Scale(trashClosedScale, new Vector3(1f, closedY, 1f));
        trashLidClosed.transform.localPosition = trashClosedPos + Vector3.up * (hinge - trashClosedPos.y) * (1f - closedY);
        trashLidOpen.color = TrashWithAlpha(trashOpenTint, trashAlpha * blend);
        trashLidClosed.color = TrashWithAlpha(trashClosedTint, trashAlpha * (1f - blend));
    }

    Tween TrashFade(float alpha, float duration) =>
        DOTween.To(() => trashAlpha, SetTrashAlpha, alpha, duration);

    Tween TrashLid(float open, float duration) =>
        DOTween.To(() => trashLidProgress, SetTrashLidPose, open, duration);

    void AnimateTrashLid(bool open)
    {
        trashLidTween?.Kill();
        trashLidTween = TrashLid(open ? 1f : 0f, TrashLidDuration)
            .SetEase(open ? Ease.OutCubic : Ease.InOutSine).SetTarget(this);
    }

    /// <summary>Trượt nhẹ từ dưới lên + fade, không tranh scale với hiệu ứng hover.</summary>
    void ShowTrashBin()
    {
        if (trashBinSprite == null) return;
        if (trashBin == null)
        {
            if (!TryCreateTrashPrefab())
            {
                trashRoot = new GameObject("TrashBin").transform;
                trashRoot.SetParent(transform, false);
                trashBin = NewFxRenderer("bin-sprite");
                trashBin.transform.SetParent(trashRoot, false);
                trashBin.sortingOrder = 58;
                LoadTrashLid();
            }
            CacheTrashVisual();
            trashRoot.localScale = Vector3.zero;
            SetTrashLidPose(0f);
            SetTrashAlpha(0f);
            trashRoot.gameObject.SetActive(false);
        }
        trashVisibility?.Kill();
        trashHoverTween?.Kill();
        trashLidTween?.Kill();
        bool wasActive = trashRoot.gameObject.activeSelf && trashVisible;
        trashAnchor = TrashBinCorner();
        trashBin.sprite = trashBodySprite != null ? trashBodySprite : trashBinSprite;
        trashBin.transform.localScale = TrashBodyScale();
        trashHovered = false;
        trashVisible = true;
        trashRoot.gameObject.SetActive(true);
        if (!wasActive)
        {
            // Nếu hint vừa tắt hoặc kéo lại nhanh, tiếp tục từ trạng thái đang chạy thay vì reset giữa chừng.
            if (trashBin.color.a <= 0.01f || trashRoot.localScale.x <= 0.01f)
            {
                trashRoot.position = trashAnchor - Vector3.up * TrashSlide;
                trashRoot.localScale = Vector3.one * 0.82f;
                SetTrashAlpha(0f);
                SetTrashLidPose(0f);
            }
        }
        trashVisibility = DOTween.Sequence().SetTarget(this)
            .Append(trashRoot.DOMove(trashAnchor, TrashRevealDuration).SetEase(Ease.OutCubic))
            .Join(trashRoot.DOScale(1f, TrashRevealDuration).SetEase(Ease.OutBack))
            .Join(TrashFade(1f, 0.17f).SetEase(Ease.OutSine));
        AnimateTrashLid(false);
    }

    /// <summary>Vùng thả ổn định trong lúc thùng đang trượt; tính cả chiều cao thật để không cắt đáy ảnh.</summary>
    Vector3 TrashBinCorner()
    {
        var cam = Camera.main;
        if (cam == null || !cam.orthographic) return Vector3.zero;
        float h = cam.orthographicSize, w = h * cam.aspect;
        Vector3 c = cam.transform.position;
        float k = ScaleFor(trashBinSprite, trashBinSize);
        float height = trashBinSprite != null ? trashBinSprite.bounds.size.y * k : trashBinSize;
        return new Vector3(c.x + w - trashBinSize * 0.5f - trashBinMargin,
            c.y - h + height * 0.5f + trashBinMargin, 0f);
    }

    void SetTrashHover(bool over)
    {
        if (!trashVisible || trashBin == null || trashHovered == over) return;
        trashHovered = over;
        trashHoverTween?.Kill();
        trashHoverTween = trashBin.transform.DOScale(TrashBodyScale(over ? 1.12f : 1f), 0.14f)
            .SetEase(Ease.OutCubic).SetTarget(this);
        AnimateTrashLid(over);
    }

    void HideTrashBin()
    {
        if (!trashVisible || trashRoot == null) return;
        trashVisible = trashHovered = false;
        trashVisibility?.Kill();
        trashHoverTween?.Kill();
        trashLidTween?.Kill();
        trashVisibility = DOTween.Sequence().SetTarget(this)
            .Append(trashRoot.DOMove(trashAnchor - Vector3.up * TrashSlide, TrashHideDuration).SetEase(Ease.InCubic))
            .Join(trashRoot.DOScale(0.82f, TrashHideDuration).SetEase(Ease.InQuad))
            .Join(TrashFade(0f, TrashHideDuration).SetEase(Ease.InSine))
            .Join(TrashLid(0f, TrashHideDuration).SetEase(Ease.InOutSine))
            .OnComplete(() => trashRoot.gameObject.SetActive(false));
    }

    bool OverTrashBin(BlockView v) => trashVisible && trashRoot != null && trashRoot.gameObject.activeSelf
        && Vector2.Distance(v.transform.position, trashAnchor) <= trashBinSize * 0.75f;

    void ResetTrashBin()
    {
        trashVisibility?.Kill(); trashVisibility = null;
        trashHoverTween?.Kill(); trashHoverTween = null;
        trashLidTween?.Kill(); trashLidTween = null;
        trashVisible = trashHovered = false;
        if (trashRoot != null)
        {
            trashRoot.gameObject.SetActive(false);
            trashRoot.localScale = Vector3.zero;
            SetTrashAlpha(0f);
            SetTrashLidPose(0f);
        }
        if (discardingBlock != null)
        {
            Release(discardingBlock);
            discardingBlock = null;
            busyCount = Mathf.Max(0, busyCount - 1);
        }
    }

    /// <summary>Món rác lướt qua miệng thùng, thu nhỏ và chìm vào trong; thùng nhún nhận rác rồi trượt xuống.</summary>
    void PlayDiscard(BlockView v)
    {
        views.Remove(v.Uid);
        discardingBlock = v;
        busyCount++;
        trashVisible = trashHovered = false;
        trashVisibility?.Kill();
        trashHoverTween?.Kill();
        trashLidTween?.Kill();
        v.transform.DOKill();
        v.SetOrder(60);
        Vector3 mouth = TrashMarkerPosition(trashMouth, 0.09f);
        Vector3 inside = TrashMarkerPosition(trashInside, 0.03f);
        float travel = Mathf.Clamp(Vector3.Distance(v.transform.position, mouth) * 0.055f, 0.12f, 0.24f);
        var seq = DOTween.Sequence().SetTarget(this);
        // Kể cả thả ngay khi thùng đang xuất hiện, cả hai vẫn đi tiếp từ trạng thái hiện tại.
        seq.Append(v.transform.DOMove(mouth, travel).SetEase(Ease.OutCubic));
        seq.Join(v.transform.DOScale(v.BaseScale * 0.58f, travel).SetEase(Ease.OutQuad));
        seq.Join(v.transform.DORotate(Vector3.zero, travel).SetEase(Ease.OutQuad));
        seq.Join(trashRoot.DOMove(trashAnchor, travel).SetEase(Ease.OutCubic));
        seq.Join(trashRoot.DOScale(1f, travel).SetEase(Ease.OutCubic));
        seq.Join(trashBin.transform.DOScale(TrashBodyScale(), travel).SetEase(Ease.OutCubic));
        seq.Join(TrashFade(1f, travel));
        seq.Join(TrashLid(1f, travel).SetEase(Ease.OutCubic));
        seq.Append(v.transform.DOMove(inside, 0.14f).SetEase(Ease.InQuad));
        seq.Join(v.transform.DOScale(0.05f, 0.14f).SetEase(Ease.InQuad));
        seq.Join(v.sprite.DOFade(0f, 0.14f).SetEase(Ease.InQuad));
        seq.AppendCallback(() =>
        {
            Release(v);
            discardingBlock = null;
            OnPlaced?.Invoke();
            PlayTrashSparkles(mouth);
        });
        // Một nhịp squash & stretch nhỏ thay vì phóng to thùng đột ngột.
        seq.Append(trashRoot.DOScale(new Vector3(1.08f, 0.90f, 1f), 0.07f).SetEase(Ease.OutQuad));
        seq.Join(TrashLid(0f, TrashLidDuration).SetEase(Ease.InOutSine));
        seq.Append(trashRoot.DOScale(1f, 0.13f).SetEase(Ease.OutBack));
        seq.Append(trashRoot.DOMove(trashAnchor - Vector3.up * TrashSlide, TrashHideDuration).SetEase(Ease.InCubic));
        seq.Join(trashRoot.DOScale(0.82f, TrashHideDuration).SetEase(Ease.InQuad));
        seq.Join(TrashFade(0f, TrashHideDuration).SetEase(Ease.InSine));
        seq.OnComplete(() =>
        {
            trashRoot.gameObject.SetActive(false);
            busyCount--;
            if (Rules.IsWin) OnWin?.Invoke();
        });
    }

    /// <summary>Ba hạt nhỏ, dùng lại FX pool sẵn có; chỉ bay vào trong màn hình.</summary>
    void PlayTrashSparkles(Vector3 mouth)
    {
        if (fxSparkleSprite == null) return;
        for (int i = 0; i < 3; i++)
        {
            var sp = GetFx(fxSparkleSprite, 70);
            sp.color = new Color(1f, 0.94f, 0.68f, 0.9f);
            sp.transform.position = mouth;
            sp.transform.localScale = Vector3.one * ScaleFor(fxSparkleSprite, 0.21f);
            Vector3 offset = new Vector3(-0.14f - i * 0.22f, 0.48f + (i % 2) * 0.18f, 0f);
            sp.transform.DOMove(mouth + offset, 0.29f).SetEase(Ease.OutCubic);
            sp.transform.DOScale(0.03f, 0.29f).SetEase(Ease.InQuad);
            sp.DOFade(0f, 0.29f).SetEase(Ease.InQuad).OnComplete(() => sp.gameObject.SetActive(false));
        }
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

    bool IsHotpotKnife(BlockView v) => Art != null && !string.IsNullOrEmpty(Art.stageId) &&
        Art.stageId.StartsWith("asiahotpot-", StringComparison.OrdinalIgnoreCase) &&
        (v.Def.Id == "daongan_1x2" || v.Def.Id == "daocanngan_1x2");

    void ReleaseKnifeInput(BlockView v)
    {
        pendingKnifeInputs.Remove(v);
        Release(v);
    }

    void ReleasePendingKnifeInputs()
    {
        foreach (var v in pendingKnifeInputs) if (v != null) Release(v);
        pendingKnifeInputs.Clear();
    }

    enum KnifeMaterialAction
    {
        MeatSlice, FishFillet, CrossCut, StemCut, LeafCut, TrimRoot, OpenPack, PryShell, PeelCorn
    }

    // Explicit recipe targets: the object name alone (e.g. "tui") is not
    // enough to determine what the player is doing. Unknown new foods use a safe chop.
    KnifeMaterialAction GetKnifeMaterialAction(string defId)
    {
        switch (defId)
        {
            case "miengnambo_2x2":
            case "tangthitbolon_2x2": return KnifeMaterialAction.MeatSlice;
            case "cadieuhongnguyencon_3x1":
            case "cabasanguyencon_3x1": return KnifeMaterialAction.FishFillet;
            case "conmucnguyen_1x2":
            case "caysa_1x2":
            case "namduiga_1x2": return KnifeMaterialAction.StemCut;
            case "caithaonguyen_2x2": return KnifeMaterialAction.LeafCut;
            case "boicaicucsach_1x2":
            case "boinamkimcham_1x2":
            case "hanhbaro_1x2": return KnifeMaterialAction.TrimRoot;
            case "goicavien_1x2":
            case "tuinamhuong_2x2":
            case "tuidauphunon_1x2":
            case "goithalau_2x2":
            case "tuibaduigadonglanh_2x2":
            case "tuitomdonglanh_2x2": return KnifeMaterialAction.OpenPack;
            case "rohauchuatachvo_2x2": return KnifeMaterialAction.PryShell;
            case "bapngonguyenla_1x2": return KnifeMaterialAction.PeelCorn;
            // Lotus root, taro, tofu, and other solid ingredients.
            default: return KnifeMaterialAction.CrossCut;
        }
    }

    /// <summary>Chọn đường đi lưỡi dao theo nguyên liệu. Tất cả các nhát cắt
    /// chạy trong cùng sequence merge; chỉ sinh output sau khi thao tác kết thúc.</summary>
    float AppendKnifeCut(Sequence seq, BlockView knife, BlockView food, Vector3 center)
    {
        var action = GetKnifeMaterialAction(food.Def.Id);
        float w = food.Def.Width * Pitch, h = food.Def.Height * Pitch;
        float reach = Mathf.Clamp(FootprintSize(knife) * 0.30f, 0.35f, 0.85f);
        float lift = Mathf.Clamp(Pitch * 0.22f, 0.16f, 0.32f);
        bool first = true;

        // Rotate about the actual contact point: the upright sprite's blade
        // points along +Y, so its pivot is offset opposite the blade direction.
        Vector3 Pivot(Vector3 contact, float angle, float height) =>
            contact - Quaternion.Euler(0f, 0f, angle) * Vector3.up * reach + Vector3.up * height;
        Vector3 At(float x, float y) => center + new Vector3(x * w, y * h, 0f);

        void Aim(Vector3 point, float angle)
        {
            float t = first ? 0.13f : 0.07f;
            seq.Append(knife.transform.DOMove(Pivot(point, angle, lift), t).SetEase(Ease.OutCubic));
            seq.Join(knife.transform.DORotate(new Vector3(0f, 0f, angle), t).SetEase(Ease.OutCubic));
            if (first) seq.Join(knife.transform.DOScale(knife.BaseScale * 1.04f, t).SetEase(Ease.OutSine));
            first = false;
        }

        void Land(Vector3 point, float angle, float seconds, Vector3 squash)
        {
            seq.Append(knife.transform.DOMove(Pivot(point, angle, 0f), seconds).SetEase(Ease.InQuad));
            seq.Join(knife.transform.DORotate(new Vector3(0f, 0f, angle), seconds).SetEase(Ease.InQuad));
            seq.Join(food.transform.DOScale(Vector3.Scale(Vector3.one * food.BaseScale, squash), seconds).SetEase(Ease.OutQuad));
        }

        void Recover(Vector3 point, float angle, float seconds = 0.065f)
        {
            seq.Append(knife.transform.DOMove(Pivot(point, angle, lift), seconds).SetEase(Ease.OutQuad));
            seq.Join(knife.transform.DORotate(new Vector3(0f, 0f, angle), seconds).SetEase(Ease.OutQuad));
            seq.Join(food.transform.DOScale(food.BaseScale, seconds).SetEase(Ease.OutSine));
        }

        void Sweep(Vector3 from, Vector3 to, float angle, float seconds, Vector3 squash)
        {
            Aim(from, angle - 18f);
            Land(from, angle, 0.055f, squash);
            seq.Append(knife.transform.DOMove(Pivot(to, angle + 5f, 0f), seconds).SetEase(Ease.InOutSine));
            seq.Join(knife.transform.DORotate(new Vector3(0f, 0f, angle + 5f), seconds).SetEase(Ease.InOutSine));
            // Contact feedback halfway along the cut, not a generic flash after the movement.
            seq.InsertCallback(seq.Duration(false) - seconds * 0.45f, () => PlayContactSparkle(Vector3.Lerp(from, to, 0.55f)));
            Recover(to, angle - 14f);
        }

        void Chops(Vector3 axis, int count, float spread)
        {
            for (int i = 0; i < count; i++)
            {
                Vector3 point = center + axis * Mathf.Lerp(-spread, spread, i / (float)(count - 1));
                Aim(point, 112f);
                Land(point, 132f, 0.065f, new Vector3(1.06f, 0.92f, 1f));
                seq.AppendCallback(() => PlayContactSparkle(point));
                Recover(point, 112f, 0.06f);
            }
        }

        switch (action)
        {
            case KnifeMaterialAction.MeatSlice:
                // Long, smooth draw cuts across the meat slab.
                Sweep(At(-0.18f, 0.21f), At(-0.12f, -0.20f), 130f, 0.125f, new Vector3(1.025f, 0.97f, 1f));
                Sweep(At(0.14f, 0.20f), At(0.20f, -0.21f), 130f, 0.125f, new Vector3(1.025f, 0.97f, 1f));
                break;
            case KnifeMaterialAction.FishFillet:
                // Head-to-tail passes along the horizontal fish, rather than chopping across the plate.
                Sweep(At(-0.30f, 0.08f), At(0.31f, 0.06f), 115f, 0.19f, new Vector3(1.02f, 0.96f, 1f));
                Sweep(At(-0.24f, -0.07f), At(0.25f, -0.06f), 115f, 0.16f, new Vector3(1.02f, 0.96f, 1f));
                break;
            case KnifeMaterialAction.OpenPack:
                // One clean cut along the bag's top seam. Avoid cutting into the food inside.
                Sweep(At(-0.28f, 0.31f), At(0.28f, 0.31f), 123f, 0.19f, new Vector3(1.02f, 0.96f, 1f));
                break;
            case KnifeMaterialAction.TrimRoot:
                // Bok choy, enoki and scallion have roots at the lower end.
                Sweep(At(-0.16f, -0.32f), At(0.16f, -0.32f), 137f, 0.12f, new Vector3(1.04f, 0.94f, 1f));
                break;
            case KnifeMaterialAction.PryShell:
                // Prying a shell: short pivoting tip action, a slight rocking cut on each side.
                for (int i = 0; i < 2; i++)
                {
                    Vector3 point = At(i == 0 ? -0.19f : 0.18f, i == 0 ? 0.10f : -0.10f);
                    Aim(point, 111f);
                    Land(point, 125f, 0.075f, new Vector3(1.02f, 0.97f, 1f));
                    seq.Append(knife.transform.DOMove(Pivot(point + Vector3.up * h * 0.055f, 154f, 0f), 0.11f).SetEase(Ease.InOutSine));
                    seq.Join(knife.transform.DORotate(new Vector3(0f, 0f, 154f), 0.11f).SetEase(Ease.InOutSine));
                    seq.AppendCallback(() => PlayContactSparkle(point));
                    Recover(point, 112f);
                }
                break;
            case KnifeMaterialAction.PeelCorn:
                // Trace both long husk edges, then reveal the cleaned corn.
                Sweep(At(-0.13f, 0.26f), At(-0.16f, -0.27f), 130f, 0.15f, new Vector3(1.03f, 0.96f, 1f));
                Sweep(At(0.13f, 0.25f), At(0.16f, -0.27f), 130f, 0.15f, new Vector3(1.03f, 0.96f, 1f));
                break;
            case KnifeMaterialAction.StemCut:
                // Squid rings, lemongrass, and mushrooms are long upright ingredients.
                Chops(Vector3.up, 3, Mathf.Min(h * 0.22f, Pitch * 0.43f));
                break;
            case KnifeMaterialAction.LeafCut:
                // Match the diagonal cabbage silhouette.
                Chops(new Vector3(0.7f, 0.7f, 0f), 3, Mathf.Min(Mathf.Max(w, h) * 0.20f, Pitch * 0.42f));
                break;
            default:
                // Lotus root, taro and tofu: spaced transverse cuts through solid food.
                Chops(w >= h ? Vector3.right : Vector3.up,
                    food.Def.Width * food.Def.Height >= 4 || w >= Pitch * 1.8f ? 3 : 2,
                    Mathf.Min(Mathf.Max(w, h) * 0.20f, Pitch * 0.40f));
                break;
        }
        return seq.Duration(false);
    }

    void PlayContactSparkle(Vector3 point)
    {
        // Small, pooled feedback for a precise contact point.
        SoundManager.Play(SFXType.Place);
        if (fxSparkleSprite == null) return;
        var sp = GetFx(fxSparkleSprite, 66);
        sp.color = new Color(1f, 0.98f, 0.83f, 0.88f);
        sp.transform.position = point;
        float scale = ScaleFor(fxSparkleSprite, Pitch * 0.24f);
        sp.transform.localScale = new Vector3(scale * 0.55f, scale * 1.25f, scale);
        sp.transform.localRotation = Quaternion.Euler(0f, 0f, -32f);
        sp.transform.DOMove(point + Vector3.up * (Pitch * 0.12f), 0.18f).SetEase(Ease.OutQuad);
        sp.transform.DOScale(scale * 0.18f, 0.18f).SetEase(Ease.InSine);
        sp.DOFade(0f, 0.18f).SetEase(Ease.InSine).OnComplete(() => sp.gameObject.SetActive(false));
    }


    enum HotpotMergeAction
    {
        None, EggCrack, Grind, Pour, Garnish, Wash, Scissors, Squeeze, Skewer, MachineSlice, ScoopRice
    }

    Sprite hotpotDropSprite, hotpotRippleSprite;
    BlockView activeMortarTarget;
    Sprite activeMortarOriginal;
    SpriteRenderer activePestle;

    HotpotMergeAction GetHotpotMergeAction(string source, string target)
    {
        if (Art == null || string.IsNullOrEmpty(Art.stageId) ||
            !Art.stageId.StartsWith("asiahotpot-", StringComparison.OrdinalIgnoreCase)) return HotpotMergeAction.None;
        switch (source)
        {
            case "haiquatrung_1x1":
            case "trungga_1x1": return HotpotMergeAction.EggCrack;
            case "ottuoi_1x1" when target == "coida_1x1": return HotpotMergeAction.Grind;
            case "chenotgia_1x1":
            case "chaixidau_1x2":
            case "sotottieucay_1x1": return HotpotMergeAction.Pour;
            case "hanhlacat_1x1":
            case "othiem_1x1":
            case "toibam_1x1":
            case "otxanh_1x1": return HotpotMergeAction.Garnish;
            case "boicaicuc_1x2" when target == "chaururau_2x2" && Art.stageId != "asiahotpot-b": return HotpotMergeAction.Wash;
            case "keobep_1x2": return HotpotMergeAction.Scissors;
            case "muichanh_1x1":
            case "chanhcat_1x1": return HotpotMergeAction.Squeeze;
            case "quexien_1x2": return HotpotMergeAction.Skewer;
            case "tangbodong_2x2":
            case "tangheodong_2x2": return HotpotMergeAction.MachineSlice;
            case "battrong_1x1" when target == "noicomdien_2x2": return HotpotMergeAction.ScoopRice;
            default: return HotpotMergeAction.None;
        }
    }

    // Small droplets are pooled with the existing board FX; sequences are
    // owned by their renderer/transform so Clear can kill them immediately.
    void HotpotDrops(Vector3 from, Vector3 to, Color tint, int count = 4, float size = 0.13f)
    {
        if (hotpotDropSprite == null) hotpotDropSprite = Resources.Load<Sprite>("Board/hotpot_fx_drop");
        if (hotpotDropSprite == null) return;
        for (int i = 0; i < count; i++)
        {
            var sr = GetFx(hotpotDropSprite, 64);
            var tr = sr.transform;
            float k = ScaleFor(hotpotDropSprite, Pitch * size);
            Vector3 delta = Vector3.right * ((i % 3 - 1) * Pitch * 0.075f);
            Vector3 start = from + delta * 0.25f, end = to + delta;
            tr.position = start;
            tr.localScale = Vector3.one * k;
            tr.localRotation = Quaternion.Euler(0f, 0f, Vector2.SignedAngle(Vector2.down, (Vector2)(end - start)));
            sr.color = new Color(tint.r, tint.g, tint.b, 0f);
            float d = 0.18f + (i % 2) * 0.035f;
            var seq = DOTween.Sequence().SetTarget(tr);
            seq.AppendInterval(i * 0.035f);
            seq.Append(sr.DOFade(tint.a, 0.035f));
            seq.Join(tr.DOMove(end, d).SetEase(Ease.InQuad));
            seq.Insert(i * 0.035f + d * 0.65f, sr.DOFade(0f, d * 0.35f));
            seq.OnComplete(() => sr.gameObject.SetActive(false));
        }
    }

    void HotpotRipple(Vector3 center, float width, Color tint, float duration = 0.28f)
    {
        if (hotpotRippleSprite == null) hotpotRippleSprite = Resources.Load<Sprite>("Board/hotpot_fx_ripple");
        if (hotpotRippleSprite == null) return;
        var sr = GetFx(hotpotRippleSprite, 63);
        float k = ScaleFor(hotpotRippleSprite, width);
        sr.transform.position = center;
        sr.transform.localScale = new Vector3(k * 0.28f, k * 0.16f, 1f);
        sr.color = tint;
        sr.transform.DOScale(new Vector3(k, k * 0.54f, 1f), duration).SetEase(Ease.OutQuad);
        sr.DOFade(0f, duration).SetEase(Ease.InSine).OnComplete(() => sr.gameObject.SetActive(false));
    }

    /// <summary>Chỉ một nhịp lấp lánh nhỏ trên các đĩa đã xếp, không che ảnh thắng.</summary>
    public void PlayHotpotWinGlints()
    {
        if (Art == null || !Rules.IsWin || fxSparkleSprite == null ||
            string.IsNullOrEmpty(Art.stageId) || !Art.stageId.StartsWith("asiahotpot-", StringComparison.OrdinalIgnoreCase)) return;
        int n = 0;
        foreach (var block in Rules.Blocks.Values)
        {
            if (block.GridId == PuzzleRules.InventoryId || !views.TryGetValue(block.Uid, out var v)) continue;
            string id = block.Def.Id;
            if (!id.StartsWith("dia", StringComparison.Ordinal) && !id.StartsWith("bat", StringComparison.Ordinal)
                && !id.StartsWith("chen", StringComparison.Ordinal)) continue;
            var sr = GetFx(fxSparkleSprite, 72);
            var b = v.sprite.bounds;
            sr.transform.position = b.center + new Vector3(b.extents.x * .40f, b.extents.y * .48f, 0f);
            sr.transform.localScale = Vector3.zero;
            sr.color = new Color(1f,.96f,.78f,0f);
            float k = ScaleFor(fxSparkleSprite, Pitch*.22f);
            var seq = DOTween.Sequence().SetTarget(sr.transform);
            seq.AppendInterval(n*.10f);
            seq.Append(sr.transform.DOScale(k,.13f).SetEase(Ease.OutBack));
            seq.Join(sr.DOFade(.85f,.10f));
            seq.Append(sr.transform.DOScale(k*.35f,.23f).SetEase(Ease.InSine));
            seq.Join(sr.DOFade(0f,.23f));
            seq.OnComplete(() => sr.gameObject.SetActive(false));
            if (++n >= 5) break;
        }
    }

    void RestoreMortar()
    {
        if (activeMortarTarget != null && activeMortarOriginal != null)
            activeMortarTarget.sprite.sprite = activeMortarOriginal;
        if (activePestle != null)
        {
            activePestle.transform.DOKill();
            activePestle.DOKill();
            activePestle.gameObject.SetActive(false);
        }
        activeMortarTarget = null; activeMortarOriginal = null; activePestle = null;
    }

    /// <summary>Recipe-specific preparation; only visual transforms and FX are changed.
    /// The normal merge sequence still owns consumption, spawning and tool returns.</summary>
    float AppendHotpotAction(Sequence seq, BlockView source, BlockView target, Vector3 center, HotpotMergeAction action)
    {
        float w = target.Def.Width * Pitch, h = target.Def.Height * Pitch;
        Vector3 At(float x, float y) => center + new Vector3(x * w, y * h, 0f);
        Vector3 liquid = At(0f, 0.12f);
        Color water = new Color(0.51f, 0.88f, 1f, 0.9f);
        Color lime = new Color(0.86f, 0.94f, 0.35f, 0.95f);
        Color egg = new Color(1f, 0.80f, 0.22f, 0.95f);
        Color rice = new Color(1f, 0.98f, 0.88f, 0.95f);

        void Move(Vector3 to, float angle, float scale, float time, Ease ease = Ease.OutQuad)
        {
            seq.Append(source.transform.DOMove(to, time).SetEase(ease));
            seq.Join(source.transform.DORotate(new Vector3(0f, 0f, angle), time).SetEase(ease));
            seq.Join(source.transform.DOScale(source.BaseScale * scale, time).SetEase(ease));
        }
        void PulseTarget(float x, float y, float time)
        {
            seq.Join(target.transform.DOScale(new Vector3(x, y, 1f) * target.BaseScale, time).SetEase(Ease.OutSine));
        }
        void ResetTarget(float time)
        {
            seq.Join(target.transform.DOScale(target.BaseScale, time).SetEase(Ease.OutSine));
        }
        void Tap() => SoundManager.Play(SFXType.Place);

        switch (action)
        {
            case HotpotMergeAction.EggCrack:
            {
                Vector3 lip = At(0.27f, 0.23f), raised = At(0.32f, 0.55f);
                Move(raised, -12f, 1f, 0.13f);
                for (int i = 0; i < 2; i++)
                {
                    Move(lip, -27f, 0.94f, 0.07f, Ease.InQuad); PulseTarget(1.035f, 0.96f, 0.07f);
                    seq.AppendCallback(Tap);
                    Move(raised, -8f, 1f, 0.07f); ResetTarget(0.07f);
                }
                Vector3 crack = raised - Vector3.up * (Pitch * 0.12f);
                seq.AppendCallback(() => HotpotDrops(crack, liquid, egg, 3, 0.19f));
                Move(crack, -34f, 0.84f, 0.14f, Ease.OutSine);
                seq.Join(source.sprite.DOFade(0f, 0.14f).SetEase(Ease.InSine));
                seq.AppendCallback(() => HotpotRipple(liquid, w * 0.65f, new Color(1f, .92f, .45f, .65f)));
                break;
            }
            case HotpotMergeAction.Grind:
            {
                var baseArt = Resources.Load<Sprite>("Board/hotpot_mortar_base");
                var pestleArt = Resources.Load<Sprite>("Board/hotpot_pestle");
                SpriteRenderer pestle = null;
                Vector3 pestleHome = target.sprite.transform.position;
                if (baseArt != null && pestleArt != null)
                {
                    RestoreMortar();
                    activeMortarTarget = target;
                    activeMortarOriginal = target.sprite.sprite;
                    pestle = activePestle = GetFx(pestleArt, 66);
                    pestle.transform.position = target.sprite.transform.position;
                    var worldScale = target.sprite.transform.lossyScale;
                    var parentScale = pestle.transform.parent.lossyScale;
                    pestle.transform.localScale = new Vector3(worldScale.x / Mathf.Max(.001f,parentScale.x), worldScale.y / Mathf.Max(.001f,parentScale.y), 1f);
                    pestle.color = new Color(1f,1f,1f,0f);
                }
                Move(liquid + Vector3.up * Pitch * .16f, -12f, 0.92f, 0.13f);
                if (pestle != null)
                {
                    seq.AppendCallback(() => { target.sprite.sprite = baseArt; pestle.color = Color.white; });
                }
                for (int i = 0; i < 3; i++)
                {
                    float lift = Pitch * .16f;
                    Move(liquid + Vector3.up * lift, i%2==0 ? 9f : -9f, 0.77f, 0.065f);
                    if (pestle != null) seq.Join(pestle.transform.DOMove(pestleHome + Vector3.up * lift, 0.065f).SetEase(Ease.OutQuad));
                    Move(liquid, 0f, 0.53f, 0.065f, Ease.InQuad);
                    if (pestle != null) seq.Join(pestle.transform.DOMove(pestleHome, 0.065f).SetEase(Ease.InQuad));
                    PulseTarget(1.035f, 0.96f, 0.065f);
                    seq.AppendCallback(() => { Tap(); HotpotDrops(liquid, liquid + Vector3.up * Pitch * .15f, new Color(.96f,.37f,.18f,.8f), 2, .09f); });
                }
                seq.Append(target.transform.DOScale(target.BaseScale, 0.07f));
                seq.AppendCallback(RestoreMortar);
                break;
            }
            case HotpotMergeAction.Pour:
            {
                bool bottle = source.Def.Id == "chaixidau_1x2";
                Color tint = bottle ? new Color(.48f,.24f,.10f,.95f) : new Color(1f,.39f,.15f,.95f);
                Vector3 raised = liquid + new Vector3(w * .30f, h * .47f,0f);
                Move(raised, bottle ? 90f : 32f, 1f, .16f);
                Move(raised + Vector3.left * w * .07f, bottle ? 121f : 52f, .94f, .095f);
                seq.AppendCallback(() =>
                {
                    Vector3 spout = liquid + Vector3.up * h * .28f;
                    HotpotDrops(spout, liquid, tint, 6, .14f);
                    HotpotRipple(liquid, w * .72f, new Color(1f,.78f,.48f,.72f), .35f);
                    Tap();
                });
                seq.AppendInterval(.22f);
                Move(liquid + Vector3.up * h * .20f, bottle ? 58f : 22f, .85f, .10f);
                break;
            }
            case HotpotMergeAction.Garnish:
            {
                Color tint = source.Def.Id == "toibam_1x1" ? rice : source.Def.Id == "othiem_1x1" ? new Color(1f,.32f,.19f,.95f) : new Color(.51f,.83f,.31f,.95f);
                Vector3 above = liquid + Vector3.up * h * .46f;
                Move(above, -13f, 1f, .13f);
                Move(above + Vector3.right * w * .12f, 18f, .85f, .08f);
                seq.AppendCallback(() => { HotpotDrops(above, liquid, tint, 5, .10f); HotpotRipple(liquid,w*.55f,new Color(1f,.95f,.72f,.55f)); Tap(); });
                Move(above + Vector3.left * w * .09f, -14f, .7f, .08f);
                Move(liquid, 0f, .42f, .14f, Ease.InQuad);
                break;
            }
            case HotpotMergeAction.Squeeze:
            {
                Vector3 above = liquid + Vector3.up * h * .44f;
                Move(above, -12f, 1f, .13f);
                for(int i=0;i<2;i++)
                {
                    Move(above - Vector3.up * h * .09f, i==0 ? 14f : -14f, .79f, .085f);
                    seq.AppendCallback(() => { HotpotDrops(above, liquid, lime, 3,.12f); HotpotRipple(liquid,w*.6f,new Color(.92f,1f,.6f,.66f)); });
                    Move(above, 0f, .95f, .075f);
                }
                Move(liquid, 0f, .47f, .11f, Ease.InQuad);
                break;
            }
            case HotpotMergeAction.Wash:
            {
                Vector3 above = At(0f,.48f);
                Move(above, -8f, 1f, .13f);
                for(int i=0;i<2;i++)
                {
                    Move(liquid + Vector3.right * w * (i==0?-.10f:.10f), i==0?15f:-15f, .76f, .09f, Ease.InQuad);
                    seq.AppendCallback(() =>
                    {
                        HotpotDrops(liquid, liquid + new Vector3(-w*.31f,h*.32f,0f), water, 3,.15f);
                        HotpotDrops(liquid, liquid + new Vector3(w*.31f,h*.32f,0f), water, 3,.15f);
                        HotpotRipple(liquid,w*.72f,water,.32f); Tap();
                    });
                    Move(above, 0f, .96f, .10f);
                }
                break;
            }
            case HotpotMergeAction.Scissors:
            {
                float reach = Mathf.Clamp(FootprintSize(source)*.28f,.25f,.8f);
                Vector3 offset = new Vector3(reach*.74f,reach*.67f,0f);
                for(int i=0;i<2;i++)
                {
                    Vector3 contact = At(Mathf.Lerp(-.23f,.23f,i),.22f);
                    Move(contact+offset+Vector3.up*Pitch*.12f,112f,1f,i==0?.13f:.08f);
                    seq.Append(source.transform.DOMove(contact+offset,.075f).SetEase(Ease.InQuad));
                    seq.Join(source.transform.DORotate(new Vector3(0f,0f,135f),.075f).SetEase(Ease.InQuad));
                    // Squeeze the handle silhouette on each snip, then spring open.
                    seq.Join(source.transform.DOScale(new Vector3(.80f,1.04f,1f)*source.BaseScale,.075f));
                    seq.AppendCallback(() => PlayContactSparkle(contact));
                    Move(contact+offset+Vector3.up*Pitch*.10f,112f,1f,.08f);
                }
                break;
            }
            case HotpotMergeAction.Skewer:
            {
                float reach = Mathf.Clamp(FootprintSize(source)*.30f,.3f,.85f);
                Vector3 offset = new Vector3(reach*.64f,reach*.77f,0f);
                for(int i=0;i<2;i++)
                {
                    Vector3 contact = At(i==0?-.12f:.12f,i==0?.12f:-.12f);
                    Move(contact+offset+Vector3.up*Pitch*.17f,140f,1f,i==0?.13f:.07f);
                    Move(contact+offset,140f,.92f,.10f,Ease.InQuad); PulseTarget(1.03f,.96f,.10f);
                    seq.AppendCallback(() => PlayContactSparkle(contact));
                    Move(contact+offset+Vector3.up*Pitch*.14f,128f,1f,.07f); ResetTarget(.07f);
                }
                break;
            }
            case HotpotMergeAction.MachineSlice:
            {
                Vector3 tray = At(-.25f,-.09f), blade = At(.18f,.02f);
                Move(tray, 0f, .90f, .15f);
                for(int i=0;i<3;i++)
                {
                    Move(blade, i%2==0?3f:-3f, .82f-i*.11f, .08f,Ease.InQuad);
                    seq.Join(target.transform.DORotate(new Vector3(0f,0f,i%2==0?2.5f:-2.5f),.08f));
                    seq.AppendCallback(() => PlayContactSparkle(blade));
                    Move(tray, 0f, .81f-i*.11f, .065f);
                    seq.Join(target.transform.DORotate(Vector3.zero,.065f));
                }
                break;
            }
            case HotpotMergeAction.ScoopRice:
            {
                Vector3 bowl = At(.28f,.34f);
                Move(bowl, -12f, 1f, .15f);
                Move(liquid, -18f, .92f, .10f,Ease.InQuad);
                seq.AppendCallback(() => { HotpotDrops(liquid, bowl, rice, 7,.10f); Tap(); });
                Move(bowl, 0f, 1.08f, .18f);
                seq.AppendInterval(.08f);
                break;
            }
        }
        return seq.Duration(false);
    }

    void PlayMemoryCardInsert(BlockView card, BlockView tray)
    {
        busyCount++;
        views.Remove(card.Uid);
        views.Remove(tray.Uid);
        pendingKnifeInputs.Add(card);
        pendingKnifeInputs.Add(tray);
        card.transform.DOKill();
        tray.transform.DOKill();
        tray.transform.localScale = Vector3.one * tray.BaseScale;
        tray.transform.localRotation = Quaternion.identity;
        card.SetOrder(65);

        // Slot centers measured on the 600 x 200 tray sprites, from the lower left.
        float slotX = tray.Def.Id == "khaydungthenho1_3x1" ? 0.503f : 0.854f;
        var trayBounds = tray.sprite.sprite.bounds;
        Vector3 slot = tray.sprite.transform.TransformPoint(new Vector3(
            Mathf.Lerp(trayBounds.min.x, trayBounds.max.x, slotX),
            Mathf.Lerp(trayBounds.min.y, trayBounds.max.y, 0.508f), 0f));
        // The visible card occupies 74% of the loose card sprite's width.
        float seatedScale = card.BaseScale * (tray.sprite.bounds.size.x * 0.136f) /
            (card.sprite.sprite.bounds.size.x * card.BaseScale * 0.74f);
        Vector3 seatedPosition = slot - (Vector3)card.ArtOffset * (seatedScale / card.BaseScale);
        Vector3 hover = seatedPosition + Vector3.up * (0.24f * Pitch);

        var seq = DOTween.Sequence().SetTarget(this);
        seq.Append(card.transform.DOMove(hover, 0.23f).SetEase(Ease.OutCubic));
        seq.Join(card.transform.DOScale(seatedScale, 0.23f).SetEase(Ease.OutCubic));
        seq.Join(card.transform.DOLocalRotate(new Vector3(0f, 0f, -9f), 0.15f).SetEase(Ease.OutSine));
        seq.Append(card.transform.DOMove(seatedPosition, 0.13f).SetEase(Ease.InQuad));
        seq.Join(card.transform.DOLocalRotate(Vector3.zero, 0.13f).SetEase(Ease.OutQuad));

        float landing = seq.Duration(false);
        seq.AppendCallback(() =>
        {
            ReleaseKnifeInput(card);
            ReleaseKnifeInput(tray);
            PlayContactSparkle(slot + Vector3.up * (0.12f * Pitch));
        });
        foreach (var e in events)
        {
            if (e.Type == PuzzleRules.EventType.Removed) continue;
            var block = Rules.Blocks[e.Uid];
            Vector3 destination = BlockCenter(block.GridId, block.Pos, block.Def);
            if (e.Type == PuzzleRules.EventType.Moved)
            {
                if (views.TryGetValue(e.Uid, out var moved))
                    seq.Insert(landing, moved.MoveTo(destination, snapDuration));
                continue;
            }

            var result = CreateView(block);
            result.transform.position = tray.transform.position;
            result.sprite.color = Color.clear;
            seq.InsertCallback(landing, () => result.sprite.color = Color.white);
            if ((destination - result.transform.position).sqrMagnitude > 0.0001f)
                seq.Insert(landing, result.transform.DOMove(destination, snapDuration).SetEase(Ease.OutQuad));
            if (block.Def.Id == "khaydungthenhodong_3x1")
                seq.Insert(landing, result.transform.DOPunchRotation(new Vector3(0f, 0f, 3f), 0.24f, 5, 0.55f));
        }

        seq.InsertCallback(landing, () => OnMerged?.Invoke());
        seq.OnComplete(() =>
        {
            busyCount--;
            if (Rules.IsWin) OnWin?.Invoke();
        });
    }

    /// <summary>
    /// Ghép (~0.75s, bản nhẹ nhàng): món kéo TRÔI vào món đích (ease mềm, xoay ít, thu nhỏ vừa) trong lúc món đích nén nhẹ
    /// -> chạm: quầng sáng dịu + vài hạt lấp lánh trôi chậm -> món đích phồng nhẹ rồi tan -> món mới nở ra êm (vượt cỡ ít, đung đưa nhẹ).
    /// Món mới không vừa chỗ cũ thì nảy ra từ chỗ ghép rồi bay vòng cung về khay.
    /// </summary>
    void PlayCombine(BlockView dragged, BlockView target)
    {
        if (Art != null && Art.stageId == "kitpack-c")
        {
            var card = dragged.Def.Id == "thenho_1x1" ? dragged : target;
            var tray = card == dragged ? target : dragged;
            if (card.Def.Id == "thenho_1x1" && card.sprite.sprite != null && tray.sprite.sprite != null &&
                (tray.Def.Id == "khaydungthenho1_3x1" || tray.Def.Id == "khaydungthenho2_3x1"))
            {
                PlayMemoryCardInsert(card, tray);
                return;
            }
        }

        busyCount++;
        Vector3 center = target.transform.position;
        float size = Mathf.Max(FootprintSize(target), FootprintSize(dragged));
        float absorb = 0.28f;
        bool knifeCut = IsHotpotKnife(dragged);
        var specialAction = GetHotpotMergeAction(dragged.Def.Id, target.Def.Id);
        bool special = knifeCut || specialAction != HotpotMergeAction.None;
        bool peelCorn = knifeCut && target.Def.Id == "bapngonguyenla_1x2";
        bool crackEgg = specialAction == HotpotMergeAction.EggCrack;

        // Công cụ giữ lại (GDD 2.3): block vẫn còn trong Rules sau TryCombine.
        bool keepDrag = Rules.Blocks.ContainsKey(dragged.Uid);
        bool keepTarget = Rules.Blocks.ContainsKey(target.Uid);
        if (!keepDrag) views.Remove(dragged.Uid);
        if (!keepTarget) views.Remove(target.Uid);
        if (special)
        {
            if (!keepDrag) pendingKnifeInputs.Add(dragged);
            if (!keepTarget) pendingKnifeInputs.Add(target);
        }
        dragged.transform.DOKill();
        target.transform.DOKill();
        target.transform.localScale = Vector3.one * target.BaseScale;
        dragged.SetOrder(65);

        var seq = DOTween.Sequence().SetTarget(this);
        // 1) Hút vào + nén đón (công cụ giữ lại: chỉ "chấm" vào món đích rồi về chỗ)
        if (knifeCut) absorb = AppendKnifeCut(seq, dragged, target, center);
        else if (specialAction != HotpotMergeAction.None) absorb = AppendHotpotAction(seq, dragged, target, center, specialAction);
        else
        {
            Vector3 dip = keepDrag ? Vector3.Lerp(dragged.transform.position, center, 0.75f) : center;
            seq.Append(dragged.transform.DOMove(dip, absorb).SetEase(Ease.InOutSine));
            if (!keepDrag)
            {
                seq.Join(dragged.transform.DOScale(dragged.BaseScale * 0.7f, absorb).SetEase(Ease.InSine));
                seq.Join(dragged.transform.DORotate(new Vector3(0f, 0f, -8f), absorb));
            }
            else seq.Join(dragged.transform.DORotate(new Vector3(0f, 0f, -12f), absorb));
            seq.Join(target.transform.DOScale(new Vector3(target.BaseScale * 1.05f, target.BaseScale * 0.95f, 1f), absorb).SetEase(Ease.OutSine));
        }

        // 2) Chạm
        seq.AppendCallback(() =>
        {
            if (!keepDrag) ReleaseKnifeInput(dragged);
            Burst(center, size);
            OnMerged?.Invoke();
        });
        if (keepDrag)
        {
            var kb = Rules.Blocks[dragged.Uid];
            seq.Insert(absorb + 0.02f, dragged.transform.DORotate(Vector3.zero, 0.2f).SetEase(Ease.OutQuad));
            if (special)
            {
                // All return tweens belong to this sequence; don't reset the knife rotation while building it.
                seq.Insert(absorb + 0.02f, dragged.transform.DOMove(BlockCenter(kb.GridId, kb.Pos, kb.Def), snapDuration).SetEase(Ease.OutQuad));
                seq.Insert(absorb + 0.02f, dragged.transform.DOScale(dragged.BaseScale, snapDuration).SetEase(Ease.OutQuad));
            }
            else seq.Insert(absorb + 0.02f, dragged.MoveTo(BlockCenter(kb.GridId, kb.Pos, kb.Def), snapDuration));
            seq.InsertCallback(absorb + 0.02f + snapDuration, () => dragged.SetOrder(OrderFor(kb)));
        }
        if (keepTarget)
        {
            seq.Append(target.transform.DOScale(target.BaseScale * 1.06f, 0.14f).SetEase(Ease.OutSine));
            seq.Append(target.transform.DOScale(target.BaseScale, 0.26f).SetEase(Ease.InOutSine));
        }
        else
        {
            float fadeTime = peelCorn || crackEgg ? 0.09f : 0.16f;
            seq.Append(target.transform.DOScale(target.BaseScale * 1.1f, fadeTime).SetEase(Ease.OutSine));
            seq.Join(target.sprite.DOFade(0f, fadeTime));
            seq.AppendCallback(() => ReleaseKnifeInput(target));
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
                if (special && e.Uid == dragged.Uid && keepDrag) continue;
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
            bool husk = peelCorn && b.Def.Id == "lango_2x1";
            bool shell = crackEgg && b.Def.Id == "votrungrac_1x1";
            if (husk || shell)
            {
                Vector3 towardSlot = dest - center;
                float side = towardSlot.x < 0f ? -1f : 1f;
                Vector3 split = center + (husk
                    ? new Vector3(side * 0.32f, -0.15f, 0f)
                    : new Vector3(0.27f, 0.43f, 0f)) * Pitch;
                t.position = split;
                t.localRotation = Quaternion.Euler(0f, 0f, -side * (husk ? 20f : 30f));
                seq.Insert(spawnAt, t.DOJump(dest, Pitch * (husk ? 0.28f : 0.40f), 1, 0.32f).SetEase(Ease.OutQuad));
                seq.Insert(spawnAt, t.DOScale(v.BaseScale, 0.18f).SetEase(Ease.OutQuad));
                seq.Insert(spawnAt, t.DOLocalRotate(Vector3.zero, 0.32f).SetEase(Ease.OutQuad));
            }
            else if ((peelCorn || crackEgg) && inPlace)
            {
                seq.Insert(spawnAt, t.DOScale(v.BaseScale * 1.06f, 0.12f).SetEase(Ease.OutQuad));
                seq.Insert(spawnAt + 0.12f, t.DOScale(v.BaseScale, 0.14f).SetEase(Ease.OutSine));
            }
            else if (inPlace)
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
                if (hintShowsBin) AnimateTrashLid(true);
                to = hintShowsBin ? trashAnchor : from + Vector3.up * Pitch;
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
                if (trashVisible && trashBin != null) PlayDiscard(v); else PlayEvents();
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
        RestoreMortar();
        ReleasePendingKnifeInputs();
        ResetTrashBin();
        if (wrongPivot != null) wrongPivot.DOKill();
    }
}
