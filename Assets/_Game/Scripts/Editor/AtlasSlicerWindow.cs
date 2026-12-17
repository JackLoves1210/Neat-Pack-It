using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Atlas Slicer: dò từng vật trong atlas / sticker sheet rồi cắt ra PNG riêng.
/// Cách dò: tạo mask (alpha hoặc màu nền) -> gộp mảnh gần nhau bằng dilation theo PIXEL
/// (không gộp theo bounding box nên các vật nằm sát nhau không bị dính lại thành 1 khối).
/// </summary>
public class AtlasSlicerWindow : EditorWindow
{
    enum ScanMode { Auto, Alpha, Color }

    class Item
    {
        public string name;
        public RectInt rect;                              // gốc toạ độ: góc trên-trái ảnh
        public HashSet<int> labels = new HashSet<int>();  // rỗng = khung vẽ tay
        public int pixelCount;
    }

    // ───────────── Bảng màu ─────────────
    static readonly Color Accent = new Color(0.30f, 0.52f, 1f);
    static readonly Color AccentHover = new Color(0.40f, 0.60f, 1f);
    static readonly Color Muted = new Color(0.60f, 0.60f, 0.66f);
    static readonly Color CardBg = new Color(0.5f, 0.5f, 0.5f, 0.08f);
    static readonly Color Line = new Color(0.5f, 0.5f, 0.5f, 0.30f);
    static readonly Color BoxColor = new Color(0.25f, 0.85f, 0.65f);
    static readonly Color SelColor = new Color(1f, 0.8f, 0.2f);
    static readonly Color CanvasBg = new Color(0.11f, 0.11f, 0.12f);

    // ───────────── Dữ liệu ảnh (pixels đã lật: hàng 0 là hàng trên cùng) ─────────────
    Texture2D source, preview;
    Color32[] pixels;
    int[] labelMap;      // id vùng (đã nở ra theo "gộp") cho từng pixel, 0 = ngoài mọi vùng
    bool[] maskArr;      // pixel thật sự thuộc vật (trước khi nở)
    int width, height;
    bool useAlpha;
    string baseName, saveFolder = "Assets";
    readonly List<Item> items = new List<Item>();

    // ───────────── UI ─────────────
    VisualElement canvas, checker, imageView, overlay, emptyState;
    ListView list;
    TextField nameField;
    Image previewImage;
    Label status, folderLabel, fileLabel, zoomLabel;
    EnumField modeField;
    SliderInt alphaSlider, toleranceSlider;
    IntegerField gapField, minField, paddingField;
    ColorField bgField;
    Toggle removeBgToggle, spriteToggle, containToggle;
    IVisualElementScheduledItem scanJob;

    float zoom = 1f;
    Vector2 pan, dragStart, lastPointer;
    bool drawing, panning, pendingFit;
    int hoverIndex = -1;

    [MenuItem("Tools/Atlas Slicer")]
    static void Open() => GetWindow<AtlasSlicerWindow>("Atlas Slicer").minSize = new Vector2(900, 560);

    void OnDisable()
    {
        if (source) DestroyImmediate(source);
        if (preview) DestroyImmediate(preview);
        source = preview = null;
        items.Clear();
    }

    // ═════════════════════════ UI ═════════════════════════
    void CreateGUI()
    {
        var root = rootVisualElement;
        root.style.flexDirection = FlexDirection.Column;

        root.Add(BuildHeader());

        var split = new TwoPaneSplitView(1, 340, TwoPaneSplitViewOrientation.Horizontal);
        split.style.flexGrow = 1;
        split.Add(BuildCanvas());
        split.Add(BuildSidebar());
        root.Add(split);

        root.Add(BuildStatusBar());

        root.RegisterCallback<DragUpdatedEvent>(_ => DragAndDrop.visualMode = DragAndDropVisualMode.Copy);
        root.RegisterCallback<DragPerformEvent>(_ =>
        {
            var path = DragAndDrop.paths.FirstOrDefault(IsImage);
            if (path != null) { DragAndDrop.AcceptDrag(); Load(Path.GetFullPath(path)); }
        });

        // Mở lại cửa sổ khi ảnh vẫn còn trong bộ nhớ
        if (source)
        {
            imageView.style.backgroundImage = source;
            emptyState.style.display = DisplayStyle.None;
            pendingFit = true;
            list.Rebuild();
            RefreshSelection();
        }
    }

    VisualElement BuildHeader()
    {
        var bar = Row();
        bar.style.alignItems = Align.Center;
        Pad(bar, 8, 12);
        bar.style.borderBottomWidth = 1;
        bar.style.borderBottomColor = Line;

        bar.Add(new Label("Atlas Slicer") { style = { unityFontStyleAndWeight = FontStyle.Bold, fontSize = 15 } });
        bar.Add(new Label("Cắt atlas thành từng vật") { style = { color = Muted, marginLeft = 10, fontSize = 11 } });
        bar.Add(new VisualElement { style = { flexGrow = 1 } });

        fileLabel = new Label("Chưa có ảnh") { style = { color = Muted, marginRight = 10, fontSize = 11 } };
        bar.Add(fileLabel);
        bar.Add(Btn("Mở ảnh...", Browse, true));
        return bar;
    }

    VisualElement BuildCanvas()
    {
        canvas = new VisualElement { focusable = true };
        canvas.style.overflow = Overflow.Hidden;
        canvas.style.backgroundColor = CanvasBg;
        canvas.style.minWidth = 300;

        checker = new VisualElement { pickingMode = PickingMode.Ignore };
        checker.StretchToParentSize();
        checker.generateVisualContent += DrawChecker;

        imageView = new VisualElement { pickingMode = PickingMode.Ignore };
        imageView.style.position = Position.Absolute;

        overlay = new VisualElement { pickingMode = PickingMode.Ignore };
        overlay.StretchToParentSize();
        overlay.generateVisualContent += DrawBoxes;

        emptyState = new Label("Kéo thả ảnh atlas vào đây\nhoặc bấm «Mở ảnh...»")
        {
            pickingMode = PickingMode.Ignore,
            style = { unityTextAlign = TextAnchor.MiddleCenter, color = Muted, fontSize = 14, whiteSpace = WhiteSpace.Normal }
        };
        emptyState.StretchToParentSize();

        canvas.Add(checker);
        canvas.Add(imageView);
        canvas.Add(overlay);
        canvas.Add(emptyState);

        // Gợi ý thao tác
        var hint = new Label("Lăn chuột: zoom  ·  Chuột phải/giữa: kéo  ·  Kéo vùng trống: vẽ khung  ·  Ctrl+Click: chọn nhiều  ·  Del: xoá  ·  F: vừa khung")
        {
            pickingMode = PickingMode.Ignore,
            style = { position = Position.Absolute, left = 10, bottom = 12, fontSize = 10, color = Muted }
        };
        canvas.Add(hint);

        // Thanh zoom nổi
        var hud = Row();
        hud.style.position = Position.Absolute;
        hud.style.right = 10;
        hud.style.bottom = 8;
        hud.style.alignItems = Align.Center;
        hud.style.backgroundColor = new Color(0.08f, 0.08f, 0.09f, 0.88f);
        Radius(hud, 6);
        hud.style.paddingLeft = hud.style.paddingRight = 3;
        hud.RegisterCallback<PointerDownEvent>(e => e.StopPropagation());
        hud.RegisterCallback<WheelEvent>(e => e.StopPropagation());
        zoomLabel = new Label("100%") { style = { minWidth = 46, unityTextAlign = TextAnchor.MiddleCenter, color = Muted, fontSize = 11 } };
        hud.Add(MiniBtn("−", () => ZoomBy(1f / 1.25f)));
        hud.Add(zoomLabel);
        hud.Add(MiniBtn("+", () => ZoomBy(1.25f)));
        hud.Add(MiniBtn("Vừa", Fit));
        hud.Add(MiniBtn("1:1", () => ZoomAt(canvas.contentRect.center, 1f)));
        canvas.Add(hud);

        canvas.RegisterCallback<PointerDownEvent>(OnPointerDown);
        canvas.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        canvas.RegisterCallback<PointerUpEvent>(OnPointerUp);
        canvas.RegisterCallback<PointerLeaveEvent>(_ => SetHover(-1));
        canvas.RegisterCallback<WheelEvent>(OnWheel);
        canvas.RegisterCallback<KeyDownEvent>(OnKeyDown);
        canvas.RegisterCallback<GeometryChangedEvent>(_ =>
        {
            if (pendingFit && canvas.layout.width > 1) { pendingFit = false; Fit(); }
            checker.MarkDirtyRepaint();
            overlay.MarkDirtyRepaint();
        });
        return canvas;
    }

    VisualElement BuildSidebar()
    {
        var scroll = new ScrollView(ScrollViewMode.Vertical);
        scroll.style.minWidth = 300;
        Pad(scroll.contentContainer, 10, 10);

        // ── Dò vật thể ──
        var scanCard = Card("Dò vật thể", out var scanBody);
        modeField = new EnumField("Chế độ dò", ScanMode.Auto);
        alphaSlider = new SliderInt("Ngưỡng alpha", 0, 254) { value = 10, showInputField = true };
        toleranceSlider = new SliderInt("Sai số màu nền", 0, 150) { value = 20, showInputField = true };
        bgField = new ColorField("Màu nền") { value = Color.white, showAlpha = false };
        gapField = new IntegerField("Gộp nếu cách ≤ px") { value = 3 };
        minField = new IntegerField("Bỏ mảnh nhỏ < px") { value = 40 };
        containToggle = new Toggle("Gộp mảnh nằm trong vật khác") { value = true };
        modeField.RegisterValueChangedCallback(_ => Rescan());
        alphaSlider.RegisterValueChangedCallback(_ => Rescan());
        toleranceSlider.RegisterValueChangedCallback(_ => Rescan());
        bgField.RegisterValueChangedCallback(_ => Rescan());
        gapField.RegisterValueChangedCallback(_ => Rescan());
        minField.RegisterValueChangedCallback(_ => Rescan());
        containToggle.RegisterValueChangedCallback(_ => Rescan());
        foreach (var f in new VisualElement[] { modeField, alphaSlider, toleranceSlider, bgField, gapField, minField, containToggle })
        {
            LabelWidth(f, 128);
            scanBody.Add(f);
        }
        var scanRow = Row();
        scanRow.style.marginTop = 6;
        scanRow.Add(Btn("Scan lại", Scan));
        scanRow.Add(new Label("Đổi thông số sẽ tự scan lại") { style = { color = Muted, fontSize = 10, marginLeft = 8, alignSelf = Align.Center } });
        scanBody.Add(scanRow);
        scroll.Add(scanCard);

        // ── Danh sách vật ──
        var listCard = Card("Danh sách vật", out var listBody);
        list = new ListView(items, 26, MakeRow, BindRow) { selectionType = SelectionType.Multiple };
        list.style.height = 210;
        list.showAlternatingRowBackgrounds = AlternatingRowBackground.ContentOnly;
        list.selectionChanged += _ => RefreshSelection();
        Radius(list, 4);
        list.style.borderTopWidth = list.style.borderBottomWidth = list.style.borderLeftWidth = list.style.borderRightWidth = 1;
        list.style.borderTopColor = list.style.borderBottomColor = list.style.borderLeftColor = list.style.borderRightColor = Line;
        listBody.Add(list);

        previewImage = new Image { scaleMode = ScaleMode.ScaleToFit };
        previewImage.style.height = 130;
        previewImage.style.marginTop = 8;
        previewImage.style.backgroundColor = CanvasBg;
        Radius(previewImage, 4);
        listBody.Add(previewImage);

        nameField = new TextField("Tên");
        nameField.style.marginTop = 6;
        LabelWidth(nameField, 40);
        nameField.RegisterValueChangedCallback(e =>
        {
            if (list.selectedIndex < 0 || list.selectedIndex >= items.Count) return;
            items[list.selectedIndex].name = e.newValue;
            list.RefreshItem(list.selectedIndex);
        });
        // Enter: nhảy sang vật kế tiếp để đặt tên liên tục
        nameField.RegisterCallback<KeyDownEvent>(e =>
        {
            if (e.keyCode != KeyCode.Return && e.keyCode != KeyCode.KeypadEnter) return;
            int next = list.selectedIndex + 1;
            if (next < items.Count) Select(next);
            nameField.schedule.Execute(() => { nameField.Focus(); nameField.SelectAll(); });
        }, TrickleDown.TrickleDown);
        listBody.Add(nameField);

        var editRow = Row();
        editRow.style.marginTop = 6;
        editRow.Add(Btn("Gộp đã chọn", MergeSelected));
        editRow.Add(Btn("Xoá đã chọn", DeleteSelected));
        listBody.Add(editRow);
        scroll.Add(listCard);

        // ── Xuất ──
        var exportCard = Card("Xuất PNG", out var exportBody);
        paddingField = new IntegerField("Padding (px)") { value = 1 };
        removeBgToggle = new Toggle("Xoá nền màu (chế độ màu nền)") { value = true };
        spriteToggle = new Toggle("Import dạng Sprite") { value = true };
        LabelWidth(paddingField, 128);
        exportBody.Add(paddingField);
        exportBody.Add(removeBgToggle);
        exportBody.Add(spriteToggle);

        var folderRow = Row();
        folderRow.style.alignItems = Align.Center;
        folderRow.style.marginTop = 6;
        folderLabel = new Label("Lưu vào: " + saveFolder);
        folderLabel.style.flexGrow = 1;
        folderLabel.style.flexShrink = 1;
        folderLabel.style.overflow = Overflow.Hidden;
        folderLabel.style.textOverflow = TextOverflow.Ellipsis;
        folderLabel.style.whiteSpace = WhiteSpace.NoWrap;
        folderLabel.style.color = Muted;
        folderRow.Add(folderLabel);
        folderRow.Add(Btn("Đổi...", PickFolder));
        exportBody.Add(folderRow);

        var save = Btn("Cắt & Lưu PNG", Save, true);
        save.style.height = 32;
        save.style.marginTop = 8;
        save.style.marginRight = 0;
        exportBody.Add(save);
        scroll.Add(exportCard);

        return scroll;
    }

    VisualElement BuildStatusBar()
    {
        var bar = Row();
        bar.style.alignItems = Align.Center;
        Pad(bar, 4, 12);
        bar.style.borderTopWidth = 1;
        bar.style.borderTopColor = Line;
        status = new Label("Mở ảnh hoặc kéo thả ảnh vào cửa sổ để bắt đầu.") { style = { color = Muted, fontSize = 11 } };
        bar.Add(status);
        return bar;
    }

    VisualElement MakeRow()
    {
        var row = Row();
        row.style.alignItems = Align.Center;
        row.style.paddingLeft = 4;
        row.Add(new Label { name = "idx", style = { width = 26, color = Muted, unityTextAlign = TextAnchor.MiddleRight, marginRight = 8, fontSize = 10 } });
        row.Add(new Label { name = "nm", style = { flexGrow = 1, flexShrink = 1, overflow = Overflow.Hidden, textOverflow = TextOverflow.Ellipsis, whiteSpace = WhiteSpace.NoWrap } });
        row.Add(new Label { name = "sz", style = { color = Muted, fontSize = 10, marginRight = 6 } });
        return row;
    }

    void BindRow(VisualElement e, int i)
    {
        if (i < 0 || i >= items.Count) return;
        e.Q<Label>("idx").text = (i + 1).ToString();
        e.Q<Label>("nm").text = items[i].name;
        e.Q<Label>("sz").text = $"{items[i].rect.width}×{items[i].rect.height}";
    }

    // ───────────── Helper dựng UI ─────────────
    static VisualElement Row() => new VisualElement { style = { flexDirection = FlexDirection.Row } };

    static void Pad(VisualElement e, float v, float h)
    {
        e.style.paddingTop = e.style.paddingBottom = v;
        e.style.paddingLeft = e.style.paddingRight = h;
    }

    static void Radius(VisualElement e, float r)
    {
        e.style.borderTopLeftRadius = e.style.borderTopRightRadius = r;
        e.style.borderBottomLeftRadius = e.style.borderBottomRightRadius = r;
    }

    static void LabelWidth(VisualElement field, float w)
    {
        var l = field.Q<Label>(className: "unity-base-field__label");
        if (l == null) return;
        l.style.minWidth = w;
        l.style.width = w;
    }

    static VisualElement Card(string title, out VisualElement body)
    {
        var card = new VisualElement();
        card.style.backgroundColor = CardBg;
        card.style.marginBottom = 10;
        Radius(card, 6);
        card.style.borderTopWidth = card.style.borderBottomWidth = card.style.borderLeftWidth = card.style.borderRightWidth = 1;
        card.style.borderTopColor = card.style.borderBottomColor = card.style.borderLeftColor = card.style.borderRightColor = Line;

        var head = new Label(title.ToUpperInvariant())
        {
            style = { unityFontStyleAndWeight = FontStyle.Bold, fontSize = 10, color = Muted, paddingLeft = 10, paddingTop = 8, paddingBottom = 2 }
        };
        body = new VisualElement();
        body.style.paddingLeft = body.style.paddingRight = 10;
        body.style.paddingTop = 4;
        body.style.paddingBottom = 10;
        card.Add(head);
        card.Add(body);
        return card;
    }

    static Button Btn(string text, System.Action click, bool primary = false)
    {
        var b = new Button(click) { text = text };
        var normal = primary ? Accent : new Color(0.5f, 0.5f, 0.5f, 0.22f);
        var hover = primary ? AccentHover : new Color(0.5f, 0.5f, 0.5f, 0.38f);
        b.style.backgroundColor = normal;
        Radius(b, 5);
        b.style.borderTopWidth = b.style.borderBottomWidth = b.style.borderLeftWidth = b.style.borderRightWidth = 0;
        b.style.paddingLeft = b.style.paddingRight = 12;
        b.style.paddingTop = b.style.paddingBottom = 4;
        b.style.marginLeft = 0;
        b.style.marginRight = 6;
        if (primary)
        {
            b.style.color = Color.white;
            b.style.unityFontStyleAndWeight = FontStyle.Bold;
        }
        b.RegisterCallback<PointerEnterEvent>(_ => b.style.backgroundColor = hover);
        b.RegisterCallback<PointerLeaveEvent>(_ => b.style.backgroundColor = normal);
        return b;
    }

    static Button MiniBtn(string text, System.Action click)
    {
        var b = new Button(click) { text = text };
        b.style.backgroundColor = Color.clear;
        b.style.borderTopWidth = b.style.borderBottomWidth = b.style.borderLeftWidth = b.style.borderRightWidth = 0;
        b.style.color = new Color(0.85f, 0.85f, 0.9f);
        b.style.marginLeft = b.style.marginRight = 1;
        b.style.paddingLeft = b.style.paddingRight = 7;
        b.style.fontSize = 11;
        Radius(b, 4);
        b.RegisterCallback<PointerEnterEvent>(_ => b.style.backgroundColor = new Color(1, 1, 1, 0.12f));
        b.RegisterCallback<PointerLeaveEvent>(_ => b.style.backgroundColor = Color.clear);
        return b;
    }

    static bool IsImage(string p)
    {
        var ext = Path.GetExtension(p).ToLowerInvariant();
        return ext == ".png" || ext == ".jpg" || ext == ".jpeg";
    }

    // ═════════════════════════ Load & Scan ═════════════════════════
    void Browse()
    {
        var home = System.Environment.GetFolderPath(System.Environment.SpecialFolder.UserProfile);
        var dir = EditorPrefs.GetString("AtlasSlicer.Dir", Path.Combine(home, "Downloads"));
        var path = EditorUtility.OpenFilePanelWithFilters("Chọn atlas", dir, new[] { "Ảnh", "png,jpg,jpeg" });
        if (!string.IsNullOrEmpty(path)) Load(path);
    }

    void Load(string path)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
        if (!tex.LoadImage(File.ReadAllBytes(path)))
        {
            DestroyImmediate(tex);
            status.text = "Không đọc được ảnh: " + path;
            return;
        }
        if (source) DestroyImmediate(source);
        source = tex;
        source.filterMode = FilterMode.Bilinear;
        width = tex.width;
        height = tex.height;
        pixels = FlipY(tex.GetPixels32(), width, height);
        baseName = Path.GetFileNameWithoutExtension(path);
        EditorPrefs.SetString("AtlasSlicer.Dir", Path.GetDirectoryName(path));
        fileLabel.text = $"{Path.GetFileName(path)}  ·  {width}×{height}";

        bgField.SetValueWithoutNotify(EstimateBg());

        imageView.style.backgroundImage = source;
        emptyState.style.display = DisplayStyle.None;
        pan = Vector2.zero;
        pendingFit = true;
        if (canvas.layout.width > 1) { pendingFit = false; Fit(); }
        else UpdateView();
        Scan();
    }

    static Color32[] FlipY(Color32[] src, int w, int h)
    {
        var dst = new Color32[src.Length];
        for (int y = 0; y < h; y++) System.Array.Copy(src, y * w, dst, (h - 1 - y) * w, w);
        return dst;
    }

    IEnumerable<int> BorderIndices()
    {
        for (int x = 0; x < width; x++) { yield return x; yield return (height - 1) * width + x; }
        for (int y = 1; y < height - 1; y++) { yield return y * width; yield return y * width + width - 1; }
    }

    // Màu nền = màu xuất hiện nhiều nhất ở viền ảnh (không phụ thuộc đúng 1 pixel góc)
    Color32 EstimateBg()
    {
        var counts = new Dictionary<int, int>();
        var sample = new Dictionary<int, Color32>();
        foreach (int i in BorderIndices())
        {
            var c = pixels[i];
            int k = ((c.r >> 3) << 10) | ((c.g >> 3) << 5) | (c.b >> 3);
            counts.TryGetValue(k, out int n);
            counts[k] = n + 1;
            sample[k] = c;
        }
        var best = counts.OrderByDescending(kv => kv.Value).First().Key;
        var bg = sample[best];
        bg.a = 255;
        return bg;
    }

    bool ResolveAlphaMode()
    {
        switch ((ScanMode)modeField.value)
        {
            case ScanMode.Alpha: return true;
            case ScanMode.Color: return false;
        }
        // Auto: viền ảnh đa số trong suốt -> dò theo alpha, ngược lại dò theo màu nền
        int clear = 0, total = 0;
        foreach (int i in BorderIndices()) { total++; if (pixels[i].a <= alphaSlider.value) clear++; }
        return clear > total / 2;
    }

    bool[] BuildMask()
    {
        var mask = new bool[pixels.Length];
        if (useAlpha)
        {
            for (int i = 0; i < mask.Length; i++) mask[i] = pixels[i].a > alphaSlider.value;
            return mask;
        }

        // Loang nền từ viền vào, để vùng cùng màu nền nằm bên trong vật không bị thủng
        Color32 bg = bgField.value;
        int tol = toleranceSlider.value;
        for (int i = 0; i < mask.Length; i++) mask[i] = true;
        var stack = new int[mask.Length];
        int sp = 0;
        void Visit(int i)
        {
            if (!mask[i]) return;
            var c = pixels[i];
            if (c.a > 10 && (Mathf.Abs(c.r - bg.r) > tol || Mathf.Abs(c.g - bg.g) > tol || Mathf.Abs(c.b - bg.b) > tol)) return;
            mask[i] = false;
            stack[sp++] = i;
        }
        foreach (int i in BorderIndices()) Visit(i);
        while (sp > 0)
        {
            int i = stack[--sp], x = i % width;
            if (x > 0) Visit(i - 1);
            if (x < width - 1) Visit(i + 1);
            if (i >= width) Visit(i - width);
            if (i < mask.Length - width) Visit(i + width);
        }
        return mask;
    }

    // Nở mask ra r pixel (ô vuông), 2 lượt tách ngang/dọc, O(n)
    static bool[] Dilate(bool[] src, int w, int h, int r)
    {
        const int Far = 1000000;
        var tmp = new bool[src.Length];
        var dst = new bool[src.Length];
        for (int y = 0; y < h; y++)
        {
            int row = y * w, last = -Far;
            for (int x = 0; x < w; x++)
            {
                if (src[row + x]) last = x;
                if (x - last <= r) tmp[row + x] = true;
            }
            last = Far;
            for (int x = w - 1; x >= 0; x--)
            {
                if (src[row + x]) last = x;
                if (last - x <= r) tmp[row + x] = true;
            }
        }
        for (int x = 0; x < w; x++)
        {
            int last = -Far;
            for (int y = 0; y < h; y++)
            {
                if (tmp[y * w + x]) last = y;
                if (y - last <= r) dst[y * w + x] = true;
            }
            last = Far;
            for (int y = h - 1; y >= 0; y--)
            {
                if (tmp[y * w + x]) last = y;
                if (last - y <= r) dst[y * w + x] = true;
            }
        }
        return dst;
    }

    void Rescan()
    {
        if (!source) return;
        if (scanJob == null) scanJob = rootVisualElement.schedule.Execute(Scan);
        scanJob.ExecuteLater(180);
    }

    void Scan()
    {
        if (!source) return;

        useAlpha = ResolveAlphaMode();
        alphaSlider.SetEnabled(useAlpha);
        toleranceSlider.SetEnabled(!useAlpha);
        bgField.SetEnabled(!useAlpha);
        removeBgToggle.SetEnabled(!useAlpha);

        int n = pixels.Length;
        var mask = BuildMask();
        maskArr = mask;

        // Gộp mảnh gần nhau theo PIXEL: nở mask, rồi dán nhãn connected components trên vùng đã nở.
        // Hai vật chỉ dính nhau khi thật sự có pixel nằm gần nhau, chứ không phải khung bao chạm nhau.
        int gap = Mathf.Max(0, gapField.value);
        int r = (gap + 1) / 2;
        var grown = r > 0 ? Dilate(mask, width, height, r) : mask;

        labelMap = new int[n];
        var found = new List<Item>();
        var stack = new int[n];
        int label = 0;

        for (int start = 0; start < n; start++)
        {
            if (!grown[start] || labelMap[start] != 0) continue;
            int id = ++label, sp = 0, count = 0;
            int minX = width, minY = height, maxX = 0, maxY = 0;
            labelMap[start] = id;
            stack[sp++] = start;
            while (sp > 0)
            {
                int i = stack[--sp], x = i % width, y = i / width;
                if (mask[i])
                {
                    count++;
                    if (x < minX) minX = x;
                    if (x > maxX) maxX = x;
                    if (y < minY) minY = y;
                    if (y > maxY) maxY = y;
                }
                for (int ny = Mathf.Max(0, y - 1); ny <= Mathf.Min(height - 1, y + 1); ny++)
                for (int nx = Mathf.Max(0, x - 1); nx <= Mathf.Min(width - 1, x + 1); nx++)
                {
                    int k = ny * width + nx;
                    if (!grown[k] || labelMap[k] != 0) continue;
                    labelMap[k] = id;
                    stack[sp++] = k;
                }
            }
            var item = new Item { rect = new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1), pixelCount = count };
            item.labels.Add(id);
            found.Add(item);
        }

        // Mảnh nhỏ nằm trọn trong khung của vật khác (mắt, tia sáng, chi tiết rời...) thì gộp vào vật đó
        if (containToggle.value)
        {
            found.Sort((a, b) => Area(a).CompareTo(Area(b)));
            for (int a = 0; a < found.Count; a++)
            {
                Item host = null;
                for (int b = a + 1; b < found.Count; b++)
                    if (Contains(found[b].rect, found[a].rect)) { host = found[b]; break; }
                if (host == null) continue;
                host.labels.UnionWith(found[a].labels);
                host.pixelCount += found[a].pixelCount;
                found.RemoveAt(a--);
            }
        }

        // Sắp theo hàng (trên -> dưới), trong hàng thì trái -> phải
        var pending = found.Where(f => f.pixelCount >= minField.value).OrderBy(f => f.rect.y).ToList();
        items.Clear();
        while (pending.Count > 0)
        {
            float rowLimit = pending[0].rect.center.y;
            var row = pending.Where(f => f.rect.y <= rowLimit).OrderBy(f => f.rect.x).ToList();
            items.AddRange(row);
            pending.RemoveAll(row.Contains);
        }
        for (int i = 0; i < items.Count; i++) items[i].name = $"{baseName}_{i + 1:00}";

        hoverIndex = -1;
        list.ClearSelection();
        list.Rebuild();
        RefreshSelection();
        status.text = $"{width}×{height}  ·  tìm được {items.Count} vật  ·  dò theo {(useAlpha ? "alpha" : "màu nền")}";
    }

    static long Area(Item i) => (long)i.rect.width * i.rect.height;

    static bool Contains(RectInt outer, RectInt inner) =>
        inner.xMin >= outer.xMin && inner.xMax <= outer.xMax && inner.yMin >= outer.yMin && inner.yMax <= outer.yMax;

    static void Absorb(Item a, Item b)
    {
        var min = Vector2Int.Min(a.rect.min, b.rect.min);
        var max = Vector2Int.Max(a.rect.max, b.rect.max);
        a.rect = new RectInt(min, max - min);
        a.labels.UnionWith(b.labels);
        a.pixelCount += b.pixelCount;
    }

    // ═════════════════════════ Chọn / sửa khung ═════════════════════════
    void Select(int index)
    {
        list.SetSelection(index);
        list.ScrollToItem(index);
    }

    void RefreshSelection()
    {
        int i = list.selectedIndex;
        bool has = i >= 0 && i < items.Count;
        nameField.SetValueWithoutNotify(has ? items[i].name : "");
        nameField.SetEnabled(has);
        if (preview) DestroyImmediate(preview);
        preview = has ? Crop(items[i]) : null;
        previewImage.image = preview;
        overlay.MarkDirtyRepaint();
    }

    void MergeSelected()
    {
        var sel = list.selectedIndices.OrderBy(i => i).Select(i => items[i]).ToList();
        if (sel.Count < 2) return;
        // Nếu có khung vẽ tay thì kết quả cũng là khung thường (lấy hết pixel)
        bool manual = sel.Any(s => s.labels.Count == 0);
        foreach (var other in sel.Skip(1)) { Absorb(sel[0], other); items.Remove(other); }
        if (manual) sel[0].labels.Clear();
        list.Rebuild();
        Select(items.IndexOf(sel[0]));
        RefreshSelection();
    }

    void DeleteSelected()
    {
        foreach (var i in list.selectedIndices.OrderByDescending(i => i).ToList()) items.RemoveAt(i);
        hoverIndex = -1;
        list.ClearSelection();
        list.Rebuild();
        RefreshSelection();
    }

    // ═════════════════════════ Canvas ═════════════════════════
    Vector2 ToImage(Vector2 p) => (p - pan) / zoom;

    void UpdateView()
    {
        imageView.style.left = pan.x;
        imageView.style.top = pan.y;
        imageView.style.width = width * zoom;
        imageView.style.height = height * zoom;
        if (source) source.filterMode = zoom >= 3f ? FilterMode.Point : FilterMode.Bilinear;
        zoomLabel.text = Mathf.RoundToInt(zoom * 100) + "%";
        checker.MarkDirtyRepaint();
        overlay.MarkDirtyRepaint();
    }

    void Fit()
    {
        if (!source) return;
        const float margin = 24f;
        float cw = canvas.layout.width, ch = canvas.layout.height;
        if (cw <= 1 || ch <= 1) { pendingFit = true; return; }
        zoom = Mathf.Clamp(Mathf.Min((cw - margin * 2) / width, (ch - margin * 2) / height), 0.02f, 4f);
        pan = new Vector2((cw - width * zoom) * 0.5f, (ch - height * zoom) * 0.5f);
        UpdateView();
    }

    void ZoomAt(Vector2 screenPoint, float newZoom)
    {
        if (!source) return;
        var before = ToImage(screenPoint);
        zoom = Mathf.Clamp(newZoom, 0.02f, 32f);
        pan = screenPoint - before * zoom;
        UpdateView();
    }

    void ZoomBy(float factor) => ZoomAt(canvas.contentRect.center, zoom * factor);

    Item HitTest(Vector2 imagePoint)
    {
        // Khung chồng nhau thì ưu tiên khung nhỏ nhất
        return items.Where(it => new Rect(it.rect.x, it.rect.y, it.rect.width, it.rect.height).Contains(imagePoint))
                    .OrderBy(it => it.rect.width * it.rect.height).FirstOrDefault();
    }

    void SetHover(int index)
    {
        if (hoverIndex == index) return;
        hoverIndex = index;
        overlay.MarkDirtyRepaint();
    }

    void OnPointerDown(PointerDownEvent e)
    {
        canvas.Focus();
        if (!source) return;
        Vector2 p = e.localPosition;
        lastPointer = p;
        if (e.button != 0) panning = true;
        else
        {
            var point = ToImage(p);
            var hit = HitTest(point);
            if (hit != null)
            {
                int index = items.IndexOf(hit);
                if (e.ctrlKey || e.commandKey)
                {
                    if (list.selectedIndices.Contains(index)) list.RemoveFromSelection(index);
                    else list.AddToSelection(index);
                }
                else Select(index);
                return;
            }
            drawing = true;
            dragStart = point;
        }
        canvas.CapturePointer(e.pointerId);
    }

    void OnPointerMove(PointerMoveEvent e)
    {
        Vector2 p = e.localPosition;
        if (panning) { pan += p - lastPointer; UpdateView(); }
        lastPointer = p;
        if (drawing) overlay.MarkDirtyRepaint();
        else if (!panning && source)
        {
            var hit = HitTest(ToImage(p));
            SetHover(hit == null ? -1 : items.IndexOf(hit));
        }
    }

    void OnPointerUp(PointerUpEvent e)
    {
        if (drawing)
        {
            var end = ToImage(e.localPosition);
            var min = Vector2Int.Max(Vector2Int.FloorToInt(Vector2.Min(dragStart, end)), Vector2Int.zero);
            var max = Vector2Int.Min(Vector2Int.CeilToInt(Vector2.Max(dragStart, end)), new Vector2Int(width, height));
            drawing = false;
            if (max.x - min.x > 2 && max.y - min.y > 2)
            {
                items.Add(new Item { name = $"{baseName}_{items.Count + 1:00}", rect = new RectInt(min, max - min) });
                list.Rebuild();
                Select(items.Count - 1);
            }
            else list.ClearSelection();
            overlay.MarkDirtyRepaint();
        }
        panning = false;
        if (canvas.HasPointerCapture(e.pointerId)) canvas.ReleasePointer(e.pointerId);
    }

    void OnWheel(WheelEvent e)
    {
        if (!source) return;
        ZoomAt(e.localMousePosition, zoom * (e.delta.y > 0 ? 0.87f : 1.15f));
        e.StopPropagation();
    }

    void OnKeyDown(KeyDownEvent e)
    {
        if (e.keyCode == KeyCode.Delete || e.keyCode == KeyCode.Backspace) { DeleteSelected(); e.StopPropagation(); }
        else if (e.keyCode == KeyCode.F) { Fit(); e.StopPropagation(); }
    }

    // Nền caro chỉ vẽ phần giao giữa ảnh và khung nhìn nên zoom lớn vẫn nhẹ
    void DrawChecker(MeshGenerationContext ctx)
    {
        if (!source) return;
        var p = ctx.painter2D;
        var cr = canvas.contentRect;
        float x0 = Mathf.Max(0, pan.x), y0 = Mathf.Max(0, pan.y);
        float x1 = Mathf.Min(cr.width, pan.x + width * zoom), y1 = Mathf.Min(cr.height, pan.y + height * zoom);
        if (x1 <= x0 || y1 <= y0) return;

        void Quad(float ax, float ay, float bx, float by)
        {
            p.MoveTo(new Vector2(ax, ay));
            p.LineTo(new Vector2(bx, ay));
            p.LineTo(new Vector2(bx, by));
            p.LineTo(new Vector2(ax, by));
            p.ClosePath();
        }

        p.fillColor = new Color(0.20f, 0.20f, 0.22f);
        p.BeginPath();
        Quad(x0, y0, x1, y1);
        p.Fill();

        const float cell = 12f;
        int ix0 = Mathf.FloorToInt((x0 - pan.x) / cell), ix1 = Mathf.CeilToInt((x1 - pan.x) / cell);
        int iy0 = Mathf.FloorToInt((y0 - pan.y) / cell), iy1 = Mathf.CeilToInt((y1 - pan.y) / cell);
        p.fillColor = new Color(0.26f, 0.26f, 0.29f);
        p.BeginPath();
        for (int iy = iy0; iy < iy1; iy++)
        for (int ix = ix0; ix < ix1; ix++)
        {
            if (((ix + iy) & 1) != 0) continue;
            float ax = Mathf.Max(x0, pan.x + ix * cell), ay = Mathf.Max(y0, pan.y + iy * cell);
            float bx = Mathf.Min(x1, pan.x + (ix + 1) * cell), by = Mathf.Min(y1, pan.y + (iy + 1) * cell);
            if (bx > ax && by > ay) Quad(ax, ay, bx, by);
        }
        p.Fill();
    }

    void DrawBoxes(MeshGenerationContext ctx)
    {
        if (!source) return;
        var painter = ctx.painter2D;

        void Path(Vector2 a, Vector2 b)
        {
            painter.BeginPath();
            painter.MoveTo(a);
            painter.LineTo(new Vector2(b.x, a.y));
            painter.LineTo(b);
            painter.LineTo(new Vector2(a.x, b.y));
            painter.ClosePath();
        }

        var selected = new HashSet<int>(list.selectedIndices);
        for (int i = 0; i < items.Count; i++)
        {
            var r = items[i].rect;
            var a = pan + (Vector2)r.min * zoom;
            var b = pan + (Vector2)r.max * zoom;
            bool sel = selected.Contains(i), hov = i == hoverIndex;
            var color = sel ? SelColor : hov ? Color.white : BoxColor;

            if (sel || hov)
            {
                painter.fillColor = new Color(color.r, color.g, color.b, sel ? 0.16f : 0.10f);
                Path(a, b);
                painter.Fill();
            }
            painter.strokeColor = color;
            painter.lineWidth = sel ? 2.5f : 1.5f;
            Path(a, b);
            painter.Stroke();

            // Nhãn số thứ tự
            string label = (i + 1).ToString();
            float bw = 8f + label.Length * 7f;
            painter.fillColor = color;
            painter.BeginPath();
            painter.MoveTo(a);
            painter.LineTo(new Vector2(a.x + bw, a.y));
            painter.LineTo(new Vector2(a.x + bw, a.y + 15));
            painter.LineTo(new Vector2(a.x, a.y + 15));
            painter.ClosePath();
            painter.Fill();
            ctx.DrawText(label, a + new Vector2(4, 1), 11, new Color(0.08f, 0.08f, 0.1f));
        }

        if (drawing)
        {
            var a = pan + dragStart * zoom;
            painter.fillColor = new Color(0.3f, 0.8f, 1f, 0.12f);
            Path(a, lastPointer);
            painter.Fill();
            painter.strokeColor = new Color(0.3f, 0.8f, 1f);
            painter.lineWidth = 1.5f;
            Path(a, lastPointer);
            painter.Stroke();
        }
    }

    // ═════════════════════════ Cắt & Lưu ═════════════════════════
    Texture2D Crop(Item item)
    {
        int pad = Mathf.Max(0, paddingField.value);
        int w = item.rect.width + pad * 2, h = item.rect.height + pad * 2;
        var output = new Color32[w * h];
        bool removeBg = !useAlpha && removeBgToggle.value;

        for (int y = 0; y < h; y++)
        for (int x = 0; x < w; x++)
        {
            int sx = item.rect.x + x - pad, sy = item.rect.y + y - pad;
            if (sx < 0 || sy < 0 || sx >= width || sy >= height) continue;
            int i = sy * width + sx;

            if (item.labels.Count > 0)
            {
                int label = labelMap[i];
                bool owned = label != 0 && item.labels.Contains(label);
                if (label != 0 && !owned) continue;                        // pixel của vật khác lọt vào khung
                if (label == 0 && (useAlpha || removeBg)) continue;        // ngoài mọi vùng: coi như nền / alpha rác
                if (owned && removeBg && !maskArr[i]) continue;            // viền nở ra nhưng thực chất là nền
            }
            output[y * w + x] = pixels[i];
        }

        var tex = new Texture2D(w, h, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
        tex.SetPixels32(FlipY(output, w, h));
        tex.Apply();
        return tex;
    }

    void PickFolder()
    {
        var path = EditorUtility.OpenFolderPanel("Chọn thư mục lưu", Application.dataPath, "");
        if (string.IsNullOrEmpty(path)) return;
        path = path.Replace('\\', '/');
        if (path != Application.dataPath && !path.StartsWith(Application.dataPath + "/"))
        {
            EditorUtility.DisplayDialog("Atlas Slicer", "Hãy chọn thư mục nằm trong Assets.", "OK");
            return;
        }
        saveFolder = "Assets" + path.Substring(Application.dataPath.Length);
        folderLabel.text = "Lưu vào: " + saveFolder;
    }

    void Save()
    {
        if (items.Count == 0) return;
        if (!AssetDatabase.IsValidFolder(saveFolder)) { status.text = "Thư mục lưu không tồn tại."; return; }

        // Làm sạch tên và chống trùng tên trong cùng đợt
        var used = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        var paths = new List<string>();
        foreach (var item in items)
        {
            var clean = string.Join("_", (item.name ?? "").Split(Path.GetInvalidFileNameChars())).Trim();
            if (clean.Length == 0) clean = baseName;
            var unique = clean;
            for (int n = 1; !used.Add(unique); n++) unique = $"{clean}_{n}";
            paths.Add($"{saveFolder}/{unique}.png");
        }

        int existing = paths.Count(File.Exists);
        int choice = existing == 0 ? 0 : EditorUtility.DisplayDialogComplex("File đã tồn tại",
            $"Có {existing} file trùng tên.", "Ghi đè", "Huỷ", "Giữ cả hai");
        if (choice == 1) return;

        var written = new List<string>();
        try
        {
            for (int i = 0; i < items.Count; i++)
            {
                EditorUtility.DisplayProgressBar("Atlas Slicer", $"Đang cắt {i + 1}/{items.Count}", (i + 1f) / items.Count);
                var path = paths[i];
                if (choice == 2) path = AssetDatabase.GenerateUniqueAssetPath(path);
                var tex = Crop(items[i]);
                File.WriteAllBytes(path, tex.EncodeToPNG());
                DestroyImmediate(tex);
                written.Add(path);
            }
            AssetDatabase.Refresh();

            if (spriteToggle.value)
            {
                AssetDatabase.StartAssetEditing();
                try
                {
                    foreach (var path in written)
                    {
                        if (!(AssetImporter.GetAtPath(path) is TextureImporter importer)) continue;
                        importer.textureType = TextureImporterType.Sprite;
                        importer.spriteImportMode = SpriteImportMode.Single;
                        importer.alphaIsTransparency = true;
                        importer.mipmapEnabled = false;
                        importer.SaveAndReimport();
                    }
                }
                finally { AssetDatabase.StopAssetEditing(); }
            }
        }
        finally { EditorUtility.ClearProgressBar(); }

        status.text = $"Đã lưu {written.Count} PNG vào {saveFolder}";
        EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<Object>(saveFolder));
    }
}
