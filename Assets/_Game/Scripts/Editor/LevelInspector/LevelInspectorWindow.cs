using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Xem toàn bộ thông tin một level: số liệu, lưới + khay, món kèm ảnh, công thức, lời giải.
/// Chỉ đọc, không sửa data. Chọn theo số level trong game (thứ tự chapters.json) hoặc theo số file level_###.
/// Menu: MakeItFit > Level Inspector.
/// </summary>
public class LevelInspectorWindow : EditorWindow
{
    static readonly string[] TabNames = { "Lưới", "Món", "Công thức", "Lời giải" };

    [SerializeField] string selectedFile;
    [SerializeField] bool byFile;
    [SerializeField] int tab;
    [SerializeField] bool showSolved;
    [SerializeField] int roleFilter = -1;

    List<LevelEntry> catalog = new List<LevelEntry>();
    readonly List<object> rows = new List<object>();   // string = tiêu đề chapter, LevelEntry = level
    LevelDetails details;
    LevelEntry planned;      // level dự kiến đang chọn (chưa có JSON)
    readonly Dictionary<string, Texture2D> demoCache = new Dictionary<string, Texture2D>();
    string catalogWarning;

    ListView list;
    ToolbarSearchField search;
    Button gameModeBtn, fileModeBtn;
    VisualElement main;
    ScrollView content;

    [MenuItem(GameInfo.MenuRoot + "/Level Inspector", priority = 29)]
    static void Open()
    {
        var w = GetWindow<LevelInspectorWindow>();
        w.titleContent = new GUIContent("Level Inspector");
        w.minSize = new Vector2(820, 480);
    }

    void OnEnable() => EditorApplication.projectChanged += Reload;
    void OnDisable()
    {
        EditorApplication.projectChanged -= Reload;
        foreach (var t in demoCache.Values) if (t != null) DestroyImmediate(t);
        demoCache.Clear();
    }

    void CreateGUI()
    {
        var root = rootVisualElement;
        root.Clear();
        root.AddToClassList("li-root");

        // USS nằm cạnh script này, chuyển cả thư mục đi đâu cũng chạy.
        string scriptPath = AssetDatabase.GetAssetPath(MonoScript.FromScriptableObject(this));
        string ussPath = Path.ChangeExtension(scriptPath, ".uss").Replace('\\', '/');
        var uss = AssetDatabase.LoadAssetAtPath<StyleSheet>(ussPath);
        if (uss != null) root.styleSheets.Add(uss);
        else Debug.LogWarning($"Level Inspector: không thấy {ussPath}");

        var split = new TwoPaneSplitView(0, 280, TwoPaneSplitViewOrientation.Horizontal);
        root.Add(split);
        split.Add(BuildSidebar());
        main = Div("li-main");
        split.Add(main);

        Reload();
    }

    VisualElement BuildSidebar()
    {
        var side = Div("li-side");

        var brand = Div("li-brand");
        brand.Add(Text("NEAT PACK", "li-brand-title"));
        brand.Add(Text("Level Inspector", "li-brand-sub"));
        side.Add(brand);

        var seg = Div("li-seg");
        gameModeBtn = new Button(() => SetMode(false)) { text = "Số trong game" };
        fileModeBtn = new Button(() => SetMode(true)) { text = "Số file" };
        gameModeBtn.AddToClassList("li-seg-btn");
        fileModeBtn.AddToClassList("li-seg-btn");
        seg.Add(gameModeBtn);
        seg.Add(fileModeBtn);
        side.Add(seg);

        search = new ToolbarSearchField();
        search.AddToClassList("li-search");
        search.tooltip = "Số level, tên, stageId hoặc tên chapter. Enter = mở kết quả đầu.";
        search.RegisterValueChangedCallback(_ => RebuildRows());
        search.RegisterCallback<KeyDownEvent>(e =>
        {
            if (e.keyCode != KeyCode.Return && e.keyCode != KeyCode.KeypadEnter) return;
            var first = rows.OfType<LevelEntry>().FirstOrDefault();
            if (first != null) Select(first);
        }, TrickleDown.TrickleDown);
        side.Add(search);

        list = new ListView
        {
            itemsSource = rows,
            fixedItemHeight = 42,
            selectionType = SelectionType.Single,
            makeItem = MakeRow,
            bindItem = BindRow,
        };
        list.AddToClassList("li-list");
        list.selectionChanged += sel =>
        {
            var e = sel.FirstOrDefault() as LevelEntry;
            if (e != null && e.FileName != selectedFile) Select(e);
        };
        side.Add(list);
        return side;
    }

    VisualElement MakeRow()
    {
        var row = Div("li-row");
        row.Add(Text("", "li-row-num"));
        var texts = Div("li-row-texts");
        texts.Add(Text("", "li-row-name"));
        texts.Add(Text("", "li-row-sub"));
        row.Add(texts);
        return row;
    }

    void BindRow(VisualElement row, int i)
    {
        var num = row.Q<Label>(className: "li-row-num");
        var name = row.Q<Label>(className: "li-row-name");
        var sub = row.Q<Label>(className: "li-row-sub");
        var header = rows[i] as string;
        row.EnableInClassList("li-row--header", header != null);
        num.style.display = header != null ? DisplayStyle.None : DisplayStyle.Flex;
        sub.style.display = header != null ? DisplayStyle.None : DisplayStyle.Flex;
        if (header != null) { name.text = header; return; }

        var e = (LevelEntry)rows[i];
        row.EnableInClassList("li-row--planned", e.Planned);
        if (e.Planned)
        {
            num.text = "+";
            name.text = e.Name;
            sub.text = $"Dự kiến  ·  độ khó ~{e.Difficulty:0.#}  ·  {e.FileName}";
            return;
        }
        num.text = byFile ? e.FileNumber.ToString("000") : e.GameNumber > 0 ? e.GameNumber.ToString() : "–";
        name.text = string.IsNullOrEmpty(e.Name) ? e.StageId : e.Name;
        sub.text = byFile
            ? (e.GameNumber > 0 ? $"Level {e.GameNumber} trong game  ·  {e.StageId}" : e.StageId)
            : $"{e.FileName}  ·  {e.StageId}";
    }

    void SetMode(bool file)
    {
        byFile = file;
        RebuildRows();
        Render();
    }

    void Reload()
    {
        if (list == null) return;
        foreach (var t in demoCache.Values) if (t != null) DestroyImmediate(t);
        demoCache.Clear();
        catalog = LevelCatalog.Load(out catalogWarning);
        var entry = catalog.FirstOrDefault(e => e.FileName == selectedFile) ?? Ordered().FirstOrDefault();
        LoadDetails(entry);
        RebuildRows();
        Render();
    }

    IEnumerable<LevelEntry> Ordered() => byFile
        ? catalog.OrderBy(e => e.FileNumber)
        : catalog.OrderBy(e => e.SortKey).ThenBy(e => e.FileNumber);

    void RebuildRows()
    {
        gameModeBtn.EnableInClassList("li-seg-btn--on", !byFile);
        fileModeBtn.EnableInClassList("li-seg-btn--on", byFile);

        rows.Clear();
        string q = (search.value ?? "").Trim();
        if (q.Length == 0)
        {
            int lastChapter = int.MinValue;
            foreach (var e in Ordered())
            {
                if (!byFile && e.Chapter != lastChapter)
                {
                    lastChapter = e.Chapter;
                    rows.Add(e.Chapter > 0 ? $"CHAPTER {e.Chapter}  ·  {e.ChapterTitle}" : "NGOÀI CHAPTER");
                }
                rows.Add(e);
            }
        }
        else if (int.TryParse(q, out int n))
        {
            Func<LevelEntry, int> key = e => byFile ? e.FileNumber : e.GameNumber;
            rows.AddRange(Ordered()
                .Where(e => key(e) > 0 && key(e).ToString().StartsWith(n.ToString()))
                .OrderBy(e => key(e) == n ? 0 : 1));
        }
        else
        {
            rows.AddRange(Ordered().Where(e =>
                Has(e.Name, q) || Has(e.StageId, q) || Has(e.ChapterTitle, q) || Has(e.FileName, q)));
        }

        list.RefreshItems();
        SyncListSelection();
    }

    static bool Has(string s, string q) => s != null && s.IndexOf(q, StringComparison.OrdinalIgnoreCase) >= 0;

    void SyncListSelection()
    {
        int idx = rows.FindIndex(r => r is LevelEntry e && e.FileName == selectedFile);
        if (idx < 0) { list.ClearSelection(); return; }
        list.SetSelectionWithoutNotify(new[] { idx });
        list.schedule.Execute(() => { if (idx < rows.Count) list.ScrollToItem(idx); });
    }

    void Select(LevelEntry e)
    {
        roleFilter = -1;
        LoadDetails(e);
        SyncListSelection();
        Render();
    }

    void LoadDetails(LevelEntry e)
    {
        details = null;
        planned = null;
        if (e == null) return;
        selectedFile = e.FileName;
        if (e.Planned) { planned = e; return; }
        try { details = LevelDetails.Load(e); }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            catalogWarning = $"Không đọc được {e.JsonPath}: {ex.Message}";
        }
    }

    void Step(int delta)
    {
        var all = Ordered().ToList();
        int i = all.FindIndex(e => e.FileName == selectedFile);
        if (i < 0 || all.Count == 0) return;
        Select(all[(i + delta + all.Count) % all.Count]);
    }

    // ------------------------------------------------------------------ Khung phải

    void Render()
    {
        main.Clear();
        if (!string.IsNullOrEmpty(catalogWarning)) main.Add(new HelpBox(catalogWarning, HelpBoxMessageType.Warning));
        if (planned != null)
        {
            RenderPlanned(planned);
            return;
        }
        if (details == null)
        {
            main.Add(Text("Chọn một level ở danh sách bên trái", "li-empty"));
            return;
        }

        main.Add(BuildHeader());
        main.Add(BuildStats());

        var tabs = Div("li-tabs");
        int[] counts = { details.Model.grids.Length, details.Items.Count, details.Model.rules.Length, details.Steps.Count };
        for (int i = 0; i < TabNames.Length; i++)
        {
            int t = i;
            var b = new Button(() => { tab = t; Render(); }) { text = $"{TabNames[i]}  {counts[i]}" };
            b.AddToClassList("li-tab");
            b.EnableInClassList("li-tab--on", tab == i);
            tabs.Add(b);
        }
        main.Add(tabs);

        content = new ScrollView(ScrollViewMode.Vertical);
        content.AddToClassList("li-content");
        main.Add(content);

        AddWarnings();
        switch (tab)
        {
            case 1: BuildItems(); break;
            case 2: BuildRules(); break;
            case 3: BuildSolution(); break;
            default: BuildGrids(); break;
        }
    }

    void AddWarnings()
    {
        var w = details.Warnings;
        if (w.Count <= 4)
        {
            foreach (var s in w) content.Add(new HelpBox(s, HelpBoxMessageType.Warning));
            return;
        }
        // Có level thiếu hàng trăm ảnh: gộp thành một hộp để không che hết nội dung.
        const int shown = 12;
        var fold = new Foldout { text = $"{w.Count} cảnh báo", value = false };
        fold.AddToClassList("li-warnings");
        string body = string.Join("\n", w.Take(shown));
        if (w.Count > shown) body += $"\n… và {w.Count - shown} cảnh báo nữa";
        fold.Add(new HelpBox(body, HelpBoxMessageType.Warning));
        content.Add(fold);
    }

    VisualElement BuildHeader()
    {
        var e = details.Entry;
        var header = Div("li-header");

        var top = Div("li-header-top");
        var titles = Div("li-header-titles");
        string big = byFile || e.GameNumber == 0 ? $"File {e.FileNumber:000}" : $"Level {e.GameNumber}";
        titles.Add(Text(big, "li-kicker"));
        titles.Add(Text(string.IsNullOrEmpty(e.Name) ? e.StageId : e.Name, "li-title"));
        top.Add(titles);

        var nav = Div("li-nav");
        nav.Add(Btn("‹", "Level trước", () => Step(-1), "li-nav-btn"));
        nav.Add(Btn("›", "Level sau", () => Step(1), "li-nav-btn"));
        top.Add(nav);
        header.Add(top);

        var chips = Div("li-wrap");
        if (e.GameNumber > 0)
        {
            chips.Add(Chip($"Level {e.GameNumber} trong game", "li-chip--accent"));
            chips.Add(Chip($"Chapter {e.Chapter} · {e.ChapterTitle} · {e.IndexInChapter}/{e.ChapterSize}", null));
        }
        else chips.Add(Chip("Không nằm trong chapters.json", "li-chip--danger"));
        chips.Add(Chip(e.FileName, null));
        chips.Add(Chip(details.Model.stageId, null));
        header.Add(chips);

        var actions = Div("li-wrap");
        actions.Add(Btn("Mở JSON", e.JsonPath, () => OpenAsset(e.JsonPath), "li-action"));
        actions.Add(Btn("Chọn JSON trong Project", null, () => Ping(e.JsonPath), "li-action"));
        var art = Btn("Thư mục art", details.ArtDir, () => Ping(details.ArtDir), "li-action");
        art.SetEnabled(details.ArtDir != null);
        actions.Add(art);
        string scenePath = $"Assets/_Game/Scenes/Levels/Level_{e.FileNumber:000}.unity";
        var scene = Btn("Mở scene", scenePath, () => OpenScene(scenePath), "li-action");
        scene.SetEnabled(File.Exists(scenePath) && !EditorApplication.isPlayingOrWillChangePlaymode);
        actions.Add(scene);
        actions.Add(Btn("Tải lại", "Đọc lại data từ đĩa", Reload, "li-action"));
        header.Add(actions);
        return header;
    }

    VisualElement BuildStats()
    {
        var d = details;
        var stats = Div("li-stats");
        var vi = CultureInfo.GetCultureInfo("vi-VN");
        stats.Add(Stat("Độ khó", d.Entry.Difficulty > 0 ? d.Entry.Difficulty.ToString("0.##", vi) : "–"));
        stats.Add(Stat("Kích thước khung", d.Boards.Count > 0 ? string.Join("; ", d.Boards.Select(g => $"{g.width}x{g.height}")) : "–"));
        stats.Add(Stat("Số ô khung", d.BoardCells.ToString()));
        stats.Add(Stat("Khay", d.Tray != null ? $"{d.Tray.width}x{d.Tray.height}" : "–"));
        stats.Add(Stat("Món ban đầu", d.Model.blocks.Length.ToString()));
        stats.Add(Stat("Số lần ghép", d.MergeCount.ToString()));
        stats.Add(Stat("Công thức", d.Model.rules.Length.ToString()));
        stats.Add(Stat(d.TimeIsOverride ? "Thời gian (riêng)" : "Thời gian (chung)", d.TimeLimit > 0 ? $"{d.TimeLimit:0}s" : "–"));
        return stats;
    }

    // ------------------------------------------------------------------ Level dự kiến

    void RenderPlanned(LevelEntry e)
    {
        var p = e.Plan;
        var header = Div("li-header");
        var top = Div("li-header-top");
        var titles = Div("li-header-titles");
        titles.Add(Text(e.FileNumber > 0 ? $"Dự kiến · File {e.FileNumber:000}" : "Dự kiến", "li-kicker"));
        titles.Add(Text(e.Name, "li-title"));
        top.Add(titles);
        var nav = Div("li-nav");
        nav.Add(Btn("‹", "Level trước", () => Step(-1), "li-nav-btn"));
        nav.Add(Btn("›", "Level sau", () => Step(1), "li-nav-btn"));
        top.Add(nav);
        header.Add(top);

        var chips = Div("li-wrap");
        chips.Add(Chip(string.IsNullOrEmpty(p.status) ? "Chưa làm" : p.status, "li-chip--mid"));
        if (e.Chapter > 0) chips.Add(Chip($"Chapter {e.Chapter} · {e.ChapterTitle} · {e.IndexInChapter}/{e.ChapterSize}", null));
        else chips.Add(Chip($"Không thấy chương \"{p.chapter}\" trong chapters.json", "li-chip--danger"));
        chips.Add(Chip(e.FileName, null));
        chips.Add(Chip(e.StageId, null));
        header.Add(chips);

        var actions = Div("li-wrap");
        actions.Add(Btn("Mở plan", LevelCatalog.PlanDocPath, () => OpenFile(LevelCatalog.PlanDocPath), "li-action"));
        var demoBtn = Btn("Mở ảnh demo", p.demo, () => OpenFile(p.demo), "li-action");
        demoBtn.SetEnabled(!string.IsNullOrEmpty(p.demo) && File.Exists(p.demo));
        actions.Add(demoBtn);
        actions.Add(Btn("Mở danh sách dự kiến", LevelCatalog.PlannedPath, () => OpenFile(LevelCatalog.PlannedPath), "li-action"));
        actions.Add(Btn("Tải lại", "Đọc lại data từ đĩa", Reload, "li-action"));
        header.Add(actions);
        main.Add(header);

        var stats = Div("li-stats");
        stats.Add(Stat("Độ khó mục tiêu", e.Difficulty > 0 ? $"~{e.Difficulty:0.#}" : "–"));
        stats.Add(Stat("Vị trí trong chương", e.Chapter > 0 ? $"{e.IndexInChapter}/{e.ChapterSize}" : "–"));
        main.Add(stats);

        content = new ScrollView(ScrollViewMode.Vertical);
        content.AddToClassList("li-content");
        main.Add(content);
        content.Add(new HelpBox("Level chưa có file JSON. Đây là ý tưởng trong plan; món và công thức sẽ chốt khi làm level.", HelpBoxMessageType.Info));

        var body = Div("li-plan-body");
        var demo = LoadDemo(p.demo);
        if (demo != null)
        {
            var card = Div("li-card li-plan-demo");
            card.Add(Text("Ảnh demo", "li-card-title"));
            var img = new Image { image = demo, scaleMode = ScaleMode.ScaleToFit, tooltip = p.demo };
            img.AddToClassList("li-plan-demo-img");
            img.RegisterCallback<ClickEvent>(_ => OpenFile(p.demo));
            card.Add(img);
            body.Add(card);
        }
        else if (!string.IsNullOrEmpty(p.demo))
            content.Add(new HelpBox($"Không thấy ảnh demo {p.demo}", HelpBoxMessageType.Warning));
        var texts = Div("li-plan-texts");
        body.Add(texts);
        content.Add(body);

        PlanSection(texts, "Khung chứa", p.frame);
        PlanSection(texts, "Món", p.items);
        if (p.mechanics != null && p.mechanics.Length > 0)
        {
            texts.Add(Text("Cơ chế", "li-section"));
            foreach (var m in p.mechanics) texts.Add(Text("•  " + m, "li-line"));
        }
        PlanSection(texts, "Ghi chú", p.note);
    }

    static void PlanSection(VisualElement parent, string title, string body)
    {
        if (string.IsNullOrEmpty(body)) return;
        parent.Add(Text(title, "li-section"));
        parent.Add(Text(body, "li-line"));
    }

    /// <summary>Ảnh demo có thể nằm ngoài Assets (Design/ref/...), nên đọc thẳng file PNG thay vì qua AssetDatabase.</summary>
    Texture2D LoadDemo(string path)
    {
        if (string.IsNullOrEmpty(path) || !File.Exists(path)) return null;
        if (demoCache.TryGetValue(path, out var cached) && cached != null) return cached;
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
        if (!tex.LoadImage(File.ReadAllBytes(path))) { DestroyImmediate(tex); return null; }
        demoCache[path] = tex;
        return tex;
    }

    static void OpenFile(string path)
    {
        if (File.Exists(path)) EditorUtility.OpenWithDefaultApp(Path.GetFullPath(path));
    }

    // ------------------------------------------------------------------ Tab: Lưới

    void BuildGrids()
    {
        var toggle = Div("li-seg li-seg--inline");
        var empty = Btn("Lúc vào màn", null, () => { showSolved = false; Render(); }, "li-seg-btn");
        var solved = Btn("Đã xếp theo lời giải", null, () => { showSolved = true; Render(); }, "li-seg-btn");
        empty.EnableInClassList("li-seg-btn--on", !showSolved);
        solved.EnableInClassList("li-seg-btn--on", showSolved);
        toggle.Add(empty);
        toggle.Add(solved);
        content.Add(toggle);

        var wrap = Div("li-wrap");
        foreach (var g in details.Boards)
        {
            var placed = new List<(string id, int x, int y)>();
            if (showSolved)
                placed.AddRange(details.Steps.Where(s => s.Kind == "place" && s.Grid == g.id && s.A != null).Select(s => (s.A, s.X, s.Y)));
            else
                placed.AddRange(details.Model.blocks.Where(b => b.grid == g.id).Select(b => (b.def, b.x, b.y)));
            wrap.Add(GridCard(g, g.id, placed));
        }
        if (details.Tray != null)
        {
            var placed = new List<(string id, int x, int y)>();
            if (!showSolved)
                placed.AddRange(details.Model.blocks.Where(b => b.grid == details.Tray.id).Select(b => (b.def, b.x, b.y)));
            wrap.Add(GridCard(details.Tray, "Khay", placed));
        }
        content.Add(wrap);

        if (details.Backgrounds.Count + details.Containers.Count > 0)
        {
            content.Add(Text("Nền và khung chứa", "li-section"));
            var art = Div("li-wrap");
            foreach (var s in details.Backgrounds) art.Add(ArtCard(s, "Nền"));
            foreach (var s in details.Containers) art.Add(ArtCard(s, "Khung"));
            content.Add(art);
        }
    }

    VisualElement GridCard(GridModel g, string title, List<(string id, int x, int y)> placed)
    {
        var card = Div("li-card li-grid-card");
        string tag = string.IsNullOrEmpty(g.tag) ? "" : $"  ·  tag: {g.tag}";
        card.Add(Text($"{title}  ·  {g.width}x{g.height}{tag}", "li-card-title"));

        float cell = Mathf.Clamp(340f / Mathf.Max(1, Mathf.Max(g.width, g.height)), 30f, 62f);
        var board = Div("li-board");
        board.style.width = g.width * cell;
        board.style.height = g.height * cell;

        var off = new HashSet<string>((g.inactive ?? new string[0]).Select(s => s.Replace(" ", "")));
        for (int y = 0; y < g.height; y++)
        for (int x = 0; x < g.width; x++)
        {
            var c = Div("li-cell");
            if (off.Contains($"{x},{y}")) c.AddToClassList("li-cell--off");
            Place(c, x * cell + 1, (g.height - 1 - y) * cell + 1, cell - 2, cell - 2);
            c.tooltip = off.Contains($"{x},{y}") ? $"({x},{y}) ô tắt" : $"({x},{y})";
            board.Add(c);
        }

        foreach (var p in placed)
        {
            if (!details.ItemById.TryGetValue(p.id, out var it)) continue;
            foreach (var k in it.Cells)
            {
                var occ = Div("li-occ");
                occ.pickingMode = PickingMode.Ignore;
                Place(occ, (p.x + k.x) * cell + 1, (g.height - 1 - p.y - k.y) * cell + 1, cell - 2, cell - 2);
                board.Add(occ);
            }
            VisualElement view;
            if (it.Sprite != null) view = new Image { sprite = it.Sprite, scaleMode = ScaleMode.ScaleToFit };
            else view = Text(LevelDetails.ShortName(p.id), "li-missing");
            view.AddToClassList("li-piece");
            view.tooltip = $"{p.id}  @ ({p.x},{p.y})";
            Place(view, p.x * cell, (g.height - p.y - it.Def.height) * cell, it.Def.width * cell, it.Def.height * cell);
            board.Add(view);
        }
        card.Add(board);
        return card;
    }

    VisualElement ArtCard(Sprite s, string kind)
    {
        var card = Div("li-card li-art-card");
        var img = new Image { sprite = s, scaleMode = ScaleMode.ScaleToFit };
        img.AddToClassList("li-art-img");
        card.Add(img);
        card.Add(Text(s.name, "li-art-name"));
        card.Add(Text(kind, "li-muted"));
        string path = AssetDatabase.GetAssetPath(s);
        card.tooltip = path;
        card.RegisterCallback<ClickEvent>(_ => Ping(path));
        return card;
    }

    // ------------------------------------------------------------------ Tab: Món

    void BuildItems()
    {
        var filters = Div("li-seg li-seg--inline");
        void Add(string label, int value)
        {
            int n = value < 0 ? details.Items.Count : details.Items.Count(i => (int)i.Role == value);
            var b = Btn($"{label}  {n}", null, () => { roleFilter = value; Render(); }, "li-seg-btn");
            b.EnableInClassList("li-seg-btn--on", roleFilter == value);
            filters.Add(b);
        }
        Add("Tất cả", -1);
        Add("Ban đầu", (int)ItemRole.Initial);
        Add("Trung gian", (int)ItemRole.Intermediate);
        Add("Hoàn thành", (int)ItemRole.Final);
        content.Add(filters);

        var wrap = Div("li-wrap");
        foreach (var it in details.Items)
            if (roleFilter < 0 || (int)it.Role == roleFilter) wrap.Add(ItemCard(it));
        content.Add(wrap);
    }

    VisualElement ItemCard(ItemInfo it)
    {
        var card = Div("li-card li-item");

        var stage = Div("li-item-stage");
        if (it.Sprite != null)
        {
            var img = new Image { sprite = it.Sprite, scaleMode = ScaleMode.ScaleToFit };
            img.AddToClassList("li-item-img");
            stage.Add(img);
        }
        else stage.Add(Text("Thiếu ảnh", "li-missing"));
        card.Add(stage);

        card.Add(Text(LevelDetails.ShortName(it.Def.id), "li-item-name"));
        var id = Text(it.Def.id, "li-muted");
        id.selection.isSelectable = true;
        card.Add(id);

        var chips = Div("li-wrap");
        switch (it.Role)
        {
            case ItemRole.Initial: chips.Add(Chip("Ban đầu", "li-chip--initial")); break;
            case ItemRole.Intermediate: chips.Add(Chip("Trung gian", "li-chip--mid")); break;
            default: chips.Add(Chip("Hoàn thành", "li-chip--final")); break;
        }
        if (it.Count > 1) chips.Add(Chip($"×{it.Count}", null));
        foreach (var u in it.Uses.Distinct()) chips.Add(Chip($"Dùng {u} lần", null));
        if (it.Locked) chips.Add(Chip("Khoá", "li-chip--danger"));
        if (it.Def.trash) chips.Add(Chip("Rác", "li-chip--danger"));
        if (!string.IsNullOrEmpty(it.Def.tag)) chips.Add(Chip($"tag: {it.Def.tag}", null));
        card.Add(chips);

        var spec = Div("li-item-spec");
        spec.Add(Shape(it));
        var lines = Div("li-item-lines");
        lines.Add(Text($"Kích thước  {it.Def.width}x{it.Def.height}", "li-line"));
        lines.Add(Text($"Chiếm  {it.Cells.Length} ô", "li-line"));
        lines.Add(Text($"Nguyên liệu trong  {it.RulesAsInput} công thức", "li-line"));
        lines.Add(Text($"Ra từ  {it.RulesAsOutput} công thức", "li-line"));
        if (it.Sprite != null)
            lines.Add(Text($"Ảnh  {it.Sprite.rect.width:0}x{it.Sprite.rect.height:0} px", "li-line"));
        if (it.Tweak != null && !it.Tweak.IsDefault)
            lines.Add(Text($"Scale {it.Tweak.scale:0.###} / {it.Tweak.ScaleY:0.###}   Offset {it.Tweak.offset.x:0.###}, {it.Tweak.offset.y:0.###}", "li-line"));
        spec.Add(lines);
        card.Add(spec);

        if (it.SpritePath != null)
        {
            card.Add(Text(it.SpriteFolder, "li-muted"));
            card.Add(Btn("Chọn ảnh trong Project", it.SpritePath, () => Ping(it.SpritePath), "li-action"));
        }
        return card;
    }

    VisualElement Shape(ItemInfo it)
    {
        const float s = 14f;
        var shape = Div("li-shape");
        shape.style.width = it.Def.width * s;
        shape.style.height = it.Def.height * s;
        var on = new HashSet<Cell>(it.Cells);
        for (int y = 0; y < it.Def.height; y++)
        for (int x = 0; x < it.Def.width; x++)
        {
            var c = Div(on.Contains(new Cell(x, y)) ? "li-shape-on" : "li-shape-off");
            Place(c, x * s + 1, (it.Def.height - 1 - y) * s + 1, s - 2, s - 2);
            shape.Add(c);
        }
        return shape;
    }

    // ------------------------------------------------------------------ Tab: Công thức

    void BuildRules()
    {
        var rules = details.Model.rules;
        if (rules.Length == 0) { content.Add(Text("Level này không có công thức ghép", "li-empty")); return; }
        for (int i = 0; i < rules.Length; i++)
        {
            var r = rules[i];
            var row = Div("li-card li-formula");
            row.Add(Text($"#{i + 1}", "li-formula-index"));
            string arrow = r.isBidirectional ? "↔" : "→";
            var inputs = r.inputs ?? new string[0];
            for (int k = 0; k < inputs.Length; k++)
            {
                if (k > 0) row.Add(Text(arrow, "li-op"));
                row.Add(Thumb(inputs[k]));
            }
            row.Add(Text("=", "li-op"));
            var outputs = r.outputs ?? new string[0];
            if (outputs.Length == 0) row.Add(Text("(không ra món)", "li-muted"));
            for (int k = 0; k < outputs.Length; k++)
            {
                if (k > 0) row.Add(Text("+", "li-op"));
                row.Add(Thumb(outputs[k]));
            }
            row.Add(Div("li-spacer"));
            row.Add(Chip(r.isBidirectional ? "Hai chiều" : "Một chiều", null));
            content.Add(row);
        }
    }

    VisualElement Thumb(string defId)
    {
        var t = Div("li-thumb");
        details.ItemById.TryGetValue(defId ?? "", out var it);
        if (it != null && it.Sprite != null)
        {
            var img = new Image { sprite = it.Sprite, scaleMode = ScaleMode.ScaleToFit };
            img.AddToClassList("li-thumb-img");
            t.Add(img);
        }
        else t.Add(Text("?", "li-thumb-img li-missing"));
        t.Add(Text(LevelDetails.ShortName(defId), "li-thumb-name"));
        t.tooltip = defId;
        if (it != null && it.SpritePath != null) t.RegisterCallback<ClickEvent>(_ => Ping(it.SpritePath));
        return t;
    }

    // ------------------------------------------------------------------ Tab: Lời giải

    void BuildSolution()
    {
        if (details.Steps.Count == 0) { content.Add(Text("Level này chưa có lời giải trong JSON", "li-empty")); return; }
        for (int i = 0; i < details.Steps.Count; i++)
        {
            var s = details.Steps[i];
            var row = Div("li-card li-formula");
            row.Add(Text($"{i + 1:00}", "li-formula-index"));
            if (s.Kind == "combine" && s.A != null)
            {
                row.Add(Chip("Ghép", "li-chip--mid li-chip--fixed"));
                row.Add(Thumb(s.A));
                row.Add(Text("→", "li-op"));
                row.Add(Thumb(s.B));
                row.Add(Text("=", "li-op"));
                if (s.Outputs.Length == 0) row.Add(Text("(không khớp rule nào)", "li-muted"));
                for (int k = 0; k < s.Outputs.Length; k++)
                {
                    if (k > 0) row.Add(Text("+", "li-op"));
                    row.Add(Thumb(s.Outputs[k]));
                }
            }
            else if (s.Kind == "place" && s.A != null)
            {
                row.Add(Chip("Đặt", "li-chip--final li-chip--fixed"));
                row.Add(Thumb(s.A));
                row.Add(Text("→", "li-op"));
                row.Add(Text($"{s.Grid}  ô ({s.X},{s.Y})", "li-line"));
            }
            else if (s.Kind == "discard")
            {
                row.Add(Chip("Bỏ rác", "li-chip--danger li-chip--fixed"));
                row.Add(Thumb(s.A));
            }
            else row.Add(Text(s.Raw, "li-line"));
            content.Add(row);
        }
    }

    // ------------------------------------------------------------------ Helpers

    static VisualElement Div(string classes)
    {
        var e = new VisualElement();
        AddClasses(e, classes);
        return e;
    }

    static Label Text(string text, string classes)
    {
        var l = new Label(text);
        AddClasses(l, classes);
        return l;
    }

    static void AddClasses(VisualElement e, string classes)
    {
        if (string.IsNullOrEmpty(classes)) return;
        foreach (var c in classes.Split(' ')) e.AddToClassList(c);
    }

    static Button Btn(string text, string tooltip, Action onClick, string classes)
    {
        var b = new Button(onClick) { text = text, tooltip = tooltip };
        AddClasses(b, classes);
        return b;
    }

    static Label Chip(string text, string extra)
    {
        var l = Text(text, "li-chip");
        AddClasses(l, extra);
        return l;
    }

    static VisualElement Stat(string label, string value)
    {
        var s = Div("li-stat");
        s.Add(Text(value, "li-stat-value"));
        s.Add(Text(label, "li-stat-label"));
        return s;
    }

    static void Place(VisualElement e, float left, float top, float width, float height)
    {
        e.style.position = Position.Absolute;
        e.style.left = left;
        e.style.top = top;
        e.style.width = width;
        e.style.height = height;
    }

    static void Ping(string path)
    {
        var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
        if (obj == null) return;
        EditorUtility.FocusProjectWindow();
        Selection.activeObject = obj;
        EditorGUIUtility.PingObject(obj);
    }

    static void OpenAsset(string path)
    {
        var obj = AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(path);
        if (obj != null) AssetDatabase.OpenAsset(obj);
    }

    static void OpenScene(string path)
    {
        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(path);
    }
}
