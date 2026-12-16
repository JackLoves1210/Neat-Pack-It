using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

public class AtlasSlicerWindow : EditorWindow
{
    class Item
    {
        public string name;
        public RectInt rect;          // gốc toạ độ: góc trên-trái ảnh
        public HashSet<int> labels = new HashSet<int>(); // rỗng = khung vẽ tay
        public int pixelCount;
    }

    // Dữ liệu ảnh (pixels đã lật để hàng 0 là hàng trên cùng)
    Texture2D source, preview;
    Color32[] pixels;
    int[] labelMap;
    int width, height;
    bool useAlpha;
    string baseName, saveFolder = "Assets";
    readonly List<Item> items = new List<Item>();

    // UI
    VisualElement canvas, imageView, overlay;
    ListView list;
    TextField nameField;
    Image previewImage;
    Label status, folderLabel;
    SliderInt alphaSlider, toleranceSlider;
    IntegerField gapField, minField, paddingField;
    ColorField bgField;
    Toggle removeBgToggle, spriteToggle;

    float zoom = 1f;
    Vector2 pan, dragStart, lastPointer;
    bool drawing, panning;

    [MenuItem("Tools/Atlas Slicer")]
    static void Open() => GetWindow<AtlasSlicerWindow>("Atlas Slicer").minSize = new Vector2(800, 500);

    void OnDisable()
    {
        if (source) DestroyImmediate(source);
        if (preview) DestroyImmediate(preview);
        source = preview = null;
        items.Clear();
    }

    // ───────────────────────── UI ─────────────────────────
    void CreateGUI()
    {
        var root = rootVisualElement;

        var bar = Row();
        bar.style.flexWrap = Wrap.Wrap;
        bar.Add(new Button(Browse) { text = "Browse ảnh..." });
        alphaSlider = Sized(new SliderInt("Ngưỡng alpha", 0, 254) { value = 10, showInputField = true }, 300);
        toleranceSlider = Sized(new SliderInt("Sai số màu nền", 0, 150) { value = 20, showInputField = true }, 300);
        bgField = Sized(new ColorField("Màu nền") { value = Color.white, showAlpha = false }, 220);
        gapField = Sized(new IntegerField("Gộp nếu cách ≤ px") { value = 2 }, 200);
        minField = Sized(new IntegerField("Bỏ vật < px") { value = 30 }, 200);
        foreach (var e in new VisualElement[] { alphaSlider, toleranceSlider, bgField, gapField, minField })
            bar.Add(e);
        bar.Add(new Button(Scan) { text = "Scan lại" });
        root.Add(bar);

        var split = new TwoPaneSplitView(1, 300, TwoPaneSplitViewOrientation.Horizontal);
        split.style.flexGrow = 1;
        root.Add(split);

        canvas = new VisualElement { style = { overflow = Overflow.Hidden, backgroundColor = new Color(0.16f, 0.16f, 0.16f) } };
        imageView = new VisualElement { pickingMode = PickingMode.Ignore };
        imageView.style.position = Position.Absolute;
        overlay = new VisualElement { pickingMode = PickingMode.Ignore };
        overlay.StretchToParentSize();
        overlay.generateVisualContent += DrawBoxes;
        canvas.Add(imageView);
        canvas.Add(overlay);
        canvas.RegisterCallback<PointerDownEvent>(OnPointerDown);
        canvas.RegisterCallback<PointerMoveEvent>(OnPointerMove);
        canvas.RegisterCallback<PointerUpEvent>(OnPointerUp);
        canvas.RegisterCallback<WheelEvent>(OnWheel);
        split.Add(canvas);

        var side = new VisualElement { style = { paddingLeft = 6, paddingRight = 6, minWidth = 250 } };
        split.Add(side);

        list = new ListView(items, 20, () => new Label(), (e, i) =>
            ((Label)e).text = $"{i + 1}. {items[i].name}   ({items[i].rect.width}×{items[i].rect.height})")
        { selectionType = SelectionType.Multiple };
        list.style.flexGrow = 1;
        list.selectionChanged += _ => RefreshSelection();
        side.Add(list);

        previewImage = new Image { scaleMode = ScaleMode.ScaleToFit };
        previewImage.style.height = 140;
        side.Add(previewImage);

        nameField = new TextField("Tên");
        nameField.labelElement.style.minWidth = 40;
        nameField.RegisterValueChangedCallback(e =>
        {
            if (list.selectedIndex < 0) return;
            items[list.selectedIndex].name = e.newValue;
            list.RefreshItem(list.selectedIndex);
            overlay.MarkDirtyRepaint();
        });
        // Enter: nhảy sang vật kế tiếp để đặt tên liên tục
        nameField.RegisterCallback<KeyDownEvent>(e =>
        {
            if (e.keyCode != KeyCode.Return && e.keyCode != KeyCode.KeypadEnter) return;
            int next = list.selectedIndex + 1;
            if (next < items.Count) Select(next);
            nameField.schedule.Execute(() => { nameField.Focus(); nameField.SelectAll(); });
        }, TrickleDown.TrickleDown);
        side.Add(nameField);

        var edit = Row();
        edit.Add(new Button(MergeSelected) { text = "Gộp đã chọn" });
        edit.Add(new Button(DeleteSelected) { text = "Xoá đã chọn" });
        side.Add(edit);

        paddingField = new IntegerField("Padding (px)") { value = 1 };
        removeBgToggle = new Toggle("Xoá nền màu") { value = true };
        spriteToggle = new Toggle("Import dạng Sprite") { value = true };
        side.Add(paddingField);
        side.Add(removeBgToggle);
        side.Add(spriteToggle);

        folderLabel = new Label("Lưu vào: " + saveFolder) { style = { whiteSpace = WhiteSpace.Normal } };
        side.Add(folderLabel);
        side.Add(new Button(PickFolder) { text = "Chọn thư mục trong project..." });
        var save = new Button(Save) { text = "Cắt & Lưu PNG" };
        save.style.height = 30;
        side.Add(save);

        status = new Label("Browse hoặc kéo thả ảnh vào đây. Lăn chuột: zoom, chuột phải/giữa: kéo, chuột trái kéo vùng trống: vẽ khung.");
        status.style.whiteSpace = WhiteSpace.Normal;
        root.Add(status);

        root.RegisterCallback<DragUpdatedEvent>(_ => DragAndDrop.visualMode = DragAndDropVisualMode.Copy);
        root.RegisterCallback<DragPerformEvent>(_ =>
        {
            var path = DragAndDrop.paths.FirstOrDefault(IsImage);
            if (path != null) { DragAndDrop.AcceptDrag(); Load(Path.GetFullPath(path)); }
        });
    }

    static VisualElement Row() => new VisualElement { style = { flexDirection = FlexDirection.Row } };

    static T Sized<T>(T e, float w) where T : VisualElement
    {
        e.style.width = w;
        return e;
    }

    static bool IsImage(string p)
    {
        var ext = Path.GetExtension(p).ToLowerInvariant();
        return ext == ".png" || ext == ".jpg" || ext == ".jpeg";
    }

    // ───────────────────────── Load & Scan ─────────────────────────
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
        source.filterMode = FilterMode.Point;
        width = tex.width;
        height = tex.height;
        pixels = FlipY(tex.GetPixels32(), width, height);
        baseName = Path.GetFileNameWithoutExtension(path);
        EditorPrefs.SetString("AtlasSlicer.Dir", Path.GetDirectoryName(path));

        // Viền ảnh đa số trong suốt -> dò theo alpha, ngược lại dò theo màu nền
        int clear = 0, total = 0;
        for (int x = 0; x < width; x++) { Count(x); Count((height - 1) * width + x); }
        for (int y = 0; y < height; y++) { Count(y * width); Count(y * width + width - 1); }
        void Count(int i) { total++; if (pixels[i].a <= alphaSlider.value) clear++; }
        useAlpha = clear > total / 2;

        Color bg = pixels[0];
        bg.a = 1;
        bgField.value = bg;
        toleranceSlider.SetEnabled(!useAlpha);
        bgField.SetEnabled(!useAlpha);
        removeBgToggle.SetEnabled(!useAlpha);
        alphaSlider.SetEnabled(useAlpha);

        imageView.style.backgroundImage = source;
        zoom = Mathf.Min(1f, canvas.layout.width / width, canvas.layout.height / height);
        pan = Vector2.zero;
        UpdateView();
        Scan();
    }

    static Color32[] FlipY(Color32[] src, int w, int h)
    {
        var dst = new Color32[src.Length];
        for (int y = 0; y < h; y++) System.Array.Copy(src, y * w, dst, (h - 1 - y) * w, w);
        return dst;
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
        var stack = new Stack<int>();
        void Visit(int i)
        {
            var c = pixels[i];
            if (!mask[i]) return;
            if (c.a > 10 && (Mathf.Abs(c.r - bg.r) > tol || Mathf.Abs(c.g - bg.g) > tol || Mathf.Abs(c.b - bg.b) > tol)) return;
            mask[i] = false;
            stack.Push(i);
        }
        for (int x = 0; x < width; x++) { Visit(x); Visit((height - 1) * width + x); }
        for (int y = 0; y < height; y++) { Visit(y * width); Visit(y * width + width - 1); }
        while (stack.Count > 0)
        {
            int i = stack.Pop(), x = i % width;
            if (x > 0) Visit(i - 1);
            if (x < width - 1) Visit(i + 1);
            if (i >= width) Visit(i - width);
            if (i < mask.Length - width) Visit(i + width);
        }
        return mask;
    }

    void Scan()
    {
        if (!source) return;
        var mask = BuildMask();
        labelMap = new int[pixels.Length];
        var found = new List<Item>();
        var stack = new Stack<int>();
        int label = 0;

        // Connected components (8 hướng)
        for (int start = 0; start < mask.Length; start++)
        {
            if (!mask[start] || labelMap[start] != 0) continue;
            labelMap[start] = ++label;
            stack.Push(start);
            int minX = width, minY = height, maxX = 0, maxY = 0, count = 0;
            while (stack.Count > 0)
            {
                int i = stack.Pop(), x = i % width, y = i / width;
                count++;
                minX = Mathf.Min(minX, x); maxX = Mathf.Max(maxX, x);
                minY = Mathf.Min(minY, y); maxY = Mathf.Max(maxY, y);
                for (int ny = Mathf.Max(0, y - 1); ny <= Mathf.Min(height - 1, y + 1); ny++)
                for (int nx = Mathf.Max(0, x - 1); nx <= Mathf.Min(width - 1, x + 1); nx++)
                {
                    int n = ny * width + nx;
                    if (!mask[n] || labelMap[n] != 0) continue;
                    labelMap[n] = label;
                    stack.Push(n);
                }
            }
            var item = new Item { rect = new RectInt(minX, minY, maxX - minX + 1, maxY - minY + 1), pixelCount = count };
            item.labels.Add(label);
            found.Add(item);
        }

        // Gộp các mảnh ở gần nhau
        int gap = Mathf.Max(0, gapField.value);
        bool merged = true;
        while (merged)
        {
            merged = false;
            for (int a = 0; a < found.Count; a++)
            for (int b = found.Count - 1; b > a; b--)
            {
                var r = found[a].rect;
                var o = found[b].rect;
                if (o.xMin > r.xMax + gap || r.xMin > o.xMax + gap || o.yMin > r.yMax + gap || r.yMin > o.yMax + gap) continue;
                Absorb(found[a], found[b]);
                found.RemoveAt(b);
                merged = true;
            }
        }

        // Sắp theo hàng (trên -> dưới), trong hàng thì trái -> phải
        var pending = found.Where(f => f.pixelCount >= minField.value).OrderBy(f => f.rect.y).ToList();
        items.Clear();
        while (pending.Count > 0)
        {
            float rowLimit = pending[0].rect.center.y + pending[0].rect.height * 0.5f;
            var row = pending.Where(f => f.rect.center.y <= rowLimit).OrderBy(f => f.rect.x).ToList();
            items.AddRange(row);
            pending.RemoveAll(row.Contains);
        }
        for (int i = 0; i < items.Count; i++) items[i].name = $"{baseName}_{i + 1:00}";

        list.ClearSelection();
        list.Rebuild();
        RefreshSelection();
        status.text = $"{width}×{height}, tìm được {items.Count} vật (dò theo {(useAlpha ? "alpha" : "màu nền")}).";
    }

    static void Absorb(Item a, Item b)
    {
        var min = Vector2Int.Min(a.rect.min, b.rect.min);
        var max = Vector2Int.Max(a.rect.max, b.rect.max);
        a.rect = new RectInt(min, max - min);
        a.labels.UnionWith(b.labels);
        a.pixelCount += b.pixelCount;
    }

    // ───────────────────────── Chọn / sửa khung ─────────────────────────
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
        list.ClearSelection();
        list.Rebuild();
        RefreshSelection();
    }

    // ───────────────────────── Canvas ─────────────────────────
    Vector2 ToImage(Vector2 p) => (p - pan) / zoom;

    void UpdateView()
    {
        imageView.style.left = pan.x;
        imageView.style.top = pan.y;
        imageView.style.width = width * zoom;
        imageView.style.height = height * zoom;
        overlay.MarkDirtyRepaint();
    }

    void OnPointerDown(PointerDownEvent e)
    {
        if (!source) return;
        Vector2 p = e.localPosition;
        lastPointer = p;
        if (e.button != 0) panning = true;
        else
        {
            var point = ToImage(p);
            // Khung chồng nhau thì ưu tiên khung nhỏ nhất
            var hit = items.Where(it => new Rect(it.rect.x, it.rect.y, it.rect.width, it.rect.height).Contains(point))
                           .OrderBy(it => it.rect.width * it.rect.height).FirstOrDefault();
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
        canvas.ReleasePointer(e.pointerId);
    }

    void OnWheel(WheelEvent e)
    {
        if (!source) return;
        var before = ToImage(e.localMousePosition);
        zoom = Mathf.Clamp(zoom * (e.delta.y > 0 ? 0.87f : 1.15f), 0.05f, 32f);
        pan = e.localMousePosition - before * zoom;
        UpdateView();
        e.StopPropagation();
    }

    void DrawBoxes(MeshGenerationContext ctx)
    {
        if (!source) return;
        var painter = ctx.painter2D;
        void Box(Vector2 a, Vector2 b, Color color, float line)
        {
            painter.strokeColor = color;
            painter.lineWidth = line;
            painter.BeginPath();
            painter.MoveTo(a);
            painter.LineTo(new Vector2(b.x, a.y));
            painter.LineTo(b);
            painter.LineTo(new Vector2(a.x, b.y));
            painter.ClosePath();
            painter.Stroke();
        }
        var selected = new HashSet<int>(list.selectedIndices);
        for (int i = 0; i < items.Count; i++)
        {
            var r = items[i].rect;
            var a = pan + (Vector2)r.min * zoom;
            var color = selected.Contains(i) ? Color.yellow : Color.green;
            Box(a, pan + (Vector2)r.max * zoom, color, selected.Contains(i) ? 3 : 1);
            ctx.DrawText((i + 1).ToString(), a + new Vector2(2, 0), 11, color);
        }
        if (drawing) Box(pan + dragStart * zoom, lastPointer, Color.cyan, 1);
    }

    // ───────────────────────── Cắt & Lưu ─────────────────────────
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
            int i = sy * width + sx, label = labelMap[i];
            if (item.labels.Count > 0)
            {
                // Không lấy pixel của vật khác lọt vào khung
                if (label != 0 && !item.labels.Contains(label)) continue;
                if (label == 0 && removeBg) continue;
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
            var clean = string.Join("_", item.name.Split(Path.GetInvalidFileNameChars())).Trim();
            if (clean.Length == 0) clean = baseName;
            var unique = clean;
            for (int n = 1; !used.Add(unique); n++) unique = $"{clean}_{n}";
            paths.Add($"{saveFolder}/{unique}.png");
        }

        int existing = paths.Count(File.Exists);
        int choice = existing == 0 ? 0 : EditorUtility.DisplayDialogComplex("File đã tồn tại",
            $"Có {existing} file trùng tên.", "Ghi đè", "Huỷ", "Giữ cả hai");
        if (choice == 1) return;

        for (int i = 0; i < items.Count; i++)
        {
            var path = paths[i];
            if (choice == 2) path = AssetDatabase.GenerateUniqueAssetPath(path);
            var tex = Crop(items[i]);
            File.WriteAllBytes(path, tex.EncodeToPNG());
            DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path);

            if (spriteToggle.value && AssetImporter.GetAtPath(path) is TextureImporter importer)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.alphaIsTransparency = true;
                importer.mipmapEnabled = false;
                importer.SaveAndReimport();
            }
        }

        status.text = $"Đã lưu {items.Count} PNG vào {saveFolder}";
        EditorGUIUtility.PingObject(AssetDatabase.LoadAssetAtPath<Object>(saveFolder));
    }
}
