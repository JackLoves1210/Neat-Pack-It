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
/// Level Inspector: xem VÀ dựng level. Số liệu, lưới + khay, món kèm ảnh, công thức, lời giải.
/// Bật "Chế độ sửa" để thêm/sửa/xoá món, thay ảnh, sửa công thức, lưới, khay, lời giải, rồi Lưu.
/// Mọi sửa đổi nằm trong bản nháp (LevelDraft) tới khi bấm Lưu; có Undo/Redo và backup.
/// Chọn theo số level trong game (thứ tự chapters.json) hoặc theo số file level_###.
/// Menu: MakeItFit > Level Inspector. Hướng dẫn: LevelInspector/README.md.
///
/// Chia file (partial): Window (khung, header, lưu), .Grids, .Items, .Rules, .Solution.
/// </summary>
public partial class LevelInspectorWindow : EditorWindow
{
    static readonly string[] TabNames = { "Lưới", "Món", "Công thức", "Lời giải" };
    const string SessionFileKey = "LevelInspector.draftFile";
    const string SessionTextKey = "LevelInspector.draftText";

    [SerializeField] string selectedFile;
    [SerializeField] bool byFile;
    [SerializeField] int tab;
    [SerializeField] bool showSolved;
    [SerializeField] bool showCompare;   // tab Lưới: xem "So sánh đầu và cuối" (loại trừ với showSolved)
    [SerializeField] bool showLayout;    // tab Lưới: "Bố cục" xếp lưới lên khung (loại trừ với showSolved, showCompare)
    [SerializeField] int roleFilter = -1;
    [SerializeField] bool editMode;

    List<LevelEntry> catalog = new List<LevelEntry>();
    readonly List<object> rows = new List<object>();   // string = tiêu đề chapter, LevelEntry = level
    LevelDetails details;
    LevelEntry planned;      // level dự kiến đang chọn (chưa có JSON)
    readonly Dictionary<string, Texture2D> demoCache = new Dictionary<string, Texture2D>();
    LevelDraft draft;
    List<LevelIssue> issues = new List<LevelIssue>();
    string catalogWarning;
    string banner;                 // việc còn phải làm sau khi lưu
    bool externalChange;           // file JSON bị sửa ở ngoài trong lúc đang sửa dở
    string loadedGridSig = "", loadedDefSig = "";

    ListView list;
    ToolbarSearchField search;
    Button gameModeBtn, fileModeBtn;
    VisualElement main, headerHost, bodyHost;
    ScrollView mainScroll;         // cuộn cả header + stats + tab + nội dung
    VisualElement content;         // vùng nội dung của tab (không tự cuộn, đã nằm trong mainScroll)

    // Phần header cố định (không dựng lại khi sửa) để bấm Lưu không bị mất click
    Button saveBtn, revertBtn, undoBtn, redoBtn;
    Label dirtyChip, titleLabel;
    IVisualElementScheduledItem renderItem;

    [MenuItem(GameInfo.MenuRoot + "/Level Inspector", priority = 29)]
    static void Open()
    {
        var w = GetWindow<LevelInspectorWindow>();
        w.titleContent = new GUIContent("Level Inspector");
        w.minSize = new Vector2(860, 520);
    }

    // ------------------------------------------------------------------ Settings (EditorPrefs)

    [Serializable]
    class Settings
    {
        public string selectedFile;
        public bool byFile, showSolved, showCompare, showLayout, editMode, toggleCellsMode;
        public int tab, roleFilter = -1;
        public string lastPngDir;
        public float solveSeconds = 10f;
    }

    // EditorPrefs dùng chung cho cả máy, nên gắn đường dẫn project để các bản clone không đè nhau.
    static string SettingsKey { get { return "NeatPack.LevelInspector:" + Application.dataPath; } }

    void LoadSettings()
    {
        string json = EditorPrefs.GetString(SettingsKey, "");
        if (json.Length == 0) return;
        var s = new Settings();
        try { JsonUtility.FromJsonOverwrite(json, s); }
        catch (Exception ex) { Debug.LogException(ex); return; }
        selectedFile = s.selectedFile;
        byFile = s.byFile;
        showSolved = s.showSolved;
        showCompare = s.showCompare && !s.showSolved;
        showLayout = s.showLayout && !s.showSolved && !s.showCompare;
        editMode = s.editMode;
        toggleCellsMode = s.toggleCellsMode;
        tab = Mathf.Clamp(s.tab, 0, TabNames.Length - 1);
        roleFilter = Mathf.Clamp(s.roleFilter, -1, 2);
        lastPngDir = s.lastPngDir ?? "";
        solveSeconds = Mathf.Clamp(s.solveSeconds, 1f, 600f);
    }

    void SaveSettings()
    {
        var s = new Settings
        {
            selectedFile = selectedFile, byFile = byFile, showSolved = showSolved, showCompare = showCompare, showLayout = showLayout, editMode = editMode,
            toggleCellsMode = toggleCellsMode, tab = tab, roleFilter = roleFilter, lastPngDir = lastPngDir,
            solveSeconds = solveSeconds,
        };
        EditorPrefs.SetString(SettingsKey, JsonUtility.ToJson(s));
    }

    void OnEnable()
    {
        LoadSettings();
        EditorApplication.projectChanged += Reload;
        AssemblyReloadEvents.beforeAssemblyReload += StashDraft;
        saveChangesMessage = "Level đang sửa có thay đổi chưa lưu. Lưu lại?";
    }

    void OnDisable()
    {
        SaveSettings();
        EditorApplication.projectChanged -= Reload;
        AssemblyReloadEvents.beforeAssemblyReload -= StashDraft;
        foreach (var t in demoCache.Values) if (t != null) DestroyImmediate(t);
        demoCache.Clear();
        if (renderItem != null) renderItem.Pause();
        if (simPoll != null) simPoll.Pause();
        CancelAutoSolve();
        if (autoPoll != null) autoPoll.Pause();
    }

    /// <summary>Compile / domain reload sắp xoá bản nháp trong RAM: cất lại để nạp tiếp.</summary>
    void StashDraft()
    {
        CancelAutoSolve();
        if (draft != null && draft.Dirty)
        {
            SessionState.SetString(SessionFileKey, selectedFile ?? "");
            SessionState.SetString(SessionTextKey, draft.Snapshot());
        }
    }

    public override void SaveChanges()
    {
        if (Save()) base.SaveChanges();
    }

    public override void DiscardChanges()
    {
        if (draft != null) { try { draft.Revert(); } catch (Exception ex) { Debug.LogException(ex); } }
        base.DiscardChanges();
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

        root.RegisterCallback<KeyDownEvent>(OnKeyDown, TrickleDown.TrickleDown);

        var split = new TwoPaneSplitView(0, 280, TwoPaneSplitViewOrientation.Horizontal);
        root.Add(split);
        split.Add(BuildSidebar());
        main = Div("li-main");
        headerHost = Div("li-header-host");
        bodyHost = Div("li-body-host");
        bodyHost.style.flexGrow = 1;
        // Một ScrollView bao cả header, ô số liệu, tab và nội dung: cuộn là cuộn hết.
        mainScroll = new ScrollView(ScrollViewMode.Vertical);
        mainScroll.AddToClassList("li-main-scroll");
        mainScroll.Add(headerHost);
        mainScroll.Add(bodyHost);
        main.Add(mainScroll);
        split.Add(main);
        itemPickerLayer = null;   // root.Clear() ở trên đã bỏ popup chọn món (nếu có)

        Reload();
    }

    void OnKeyDown(KeyDownEvent e)
    {
        if (e.keyCode == KeyCode.Escape && itemPickerLayer != null) { e.StopPropagation(); CloseItemPicker(); return; }
        if (draft == null || !(e.ctrlKey || e.commandKey)) return;
        if (e.keyCode == KeyCode.S)
        {
            e.StopPropagation();
            // Ô nhập kiểu "delayed" chỉ ghi khi mất focus: bỏ focus trước rồi mới lưu.
            var f = rootVisualElement.focusController.focusedElement as VisualElement;
            if (f != null) f.Blur();
            rootVisualElement.schedule.Execute(() => Save()).ExecuteLater(60);
        }
        else if (e.target is TextElement) return;   // đang gõ chữ: để Ctrl+Z của ô nhập lo
        else if (e.keyCode == KeyCode.Z) { e.StopPropagation(); if (e.shiftKey) DoRedo(); else DoUndo(); }
        else if (e.keyCode == KeyCode.Y) { e.StopPropagation(); DoRedo(); }
    }

    // ------------------------------------------------------------------ Sidebar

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
        RenderAll();
    }

    // ------------------------------------------------------------------ Nạp / chọn level

    /// <summary>Đọc lại danh mục (và file nếu bản nháp không có gì đáng giữ). Gọi khi Project đổi.</summary>
    void Reload()
    {
        if (list == null) return;
        foreach (var t in demoCache.Values) if (t != null) DestroyImmediate(t);
        demoCache.Clear();
        catalog = LevelCatalog.Load(out catalogWarning);
        var entry = catalog.FirstOrDefault(e => e.FileName == selectedFile) ?? Ordered().FirstOrDefault();
        bool keep = draft != null && entry != null && entry.FileName == selectedFile && (draft.Dirty || draft.DiskUnchanged() || LayoutDirty);
        if (keep)
        {
            externalChange = draft.Dirty && !draft.DiskUnchanged();
            details = null;
            Refresh(entry);
        }
        else LoadDetails(entry);
        RebuildRows();
        RenderAll();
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

    /// <summary>Hỏi lưu/bỏ/huỷ khi bản nháp đang dở. true = được rời đi.</summary>
    bool ConfirmLeave()
    {
        if (!ConfirmLeaveLayout()) return false;
        if (draft == null || !draft.Dirty) return true;
        int r = EditorUtility.DisplayDialogComplex("Level chưa lưu",
            $"{selectedFile} có thay đổi chưa lưu.", "Lưu", "Huỷ", "Bỏ thay đổi");
        if (r == 0) return Save();
        if (r == 1) return false;
        return true;
    }

    void Select(LevelEntry e)
    {
        if (e.FileName != selectedFile && !ConfirmLeave()) { SyncListSelection(); return; }
        roleFilter = -1;
        LoadDetails(e);
        SyncListSelection();
        RenderAll();
    }

    void LoadDetails(LevelEntry e)
    {
        if (e == null || e.FileName != selectedFile) CancelAutoSolve();
        details = null;
        draft = null;
        planned = null;
        banner = null;
        layoutEdit = null;
        externalChange = false;
        selectedBlock = -1;
        paletteDef = null;
        selectedItemId = null;
        CloseItemPicker();
        newItemOpen = false;
        newLvOpen = false;
        if (e == null) return;
        selectedFile = e.FileName;
        if (e.Planned) { planned = e; return; }
        try
        {
            draft = LevelDraft.Load(e.JsonPath);
            loadedGridSig = GridSig(draft.Model);
            loadedDefSig = DefSig(draft.Model);
            string stashed = SessionState.GetString(SessionFileKey, "");
            if (stashed == e.FileName)
            {
                string text = SessionState.GetString(SessionTextKey, "");
                SessionState.EraseString(SessionFileKey);
                SessionState.EraseString(SessionTextKey);
                if (text.Length > 0) { try { draft.Adopt(text); } catch (Exception ex) { Debug.LogException(ex); } }
            }
            Refresh(e);
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            draft = null;
            catalogWarning = $"Không đọc được {e.JsonPath}: {ex.Message}";
        }
    }

    /// <summary>Tính lại details + danh sách lỗi từ bản nháp (không đọc đĩa).</summary>
    void Refresh(LevelEntry entry = null)
    {
        if (draft == null) { details = null; return; }
        var e = entry ?? (details != null ? details.Entry : catalog.FirstOrDefault(x => x.FileName == selectedFile));
        if (e == null) { details = null; return; }
        details = LevelDetails.FromModel(e, draft.Model);
        issues = LevelValidator.Validate(draft.Model);
    }

    void Step(int delta)
    {
        var all = Ordered().ToList();
        int i = all.FindIndex(e => e.FileName == selectedFile);
        if (i < 0 || all.Count == 0) return;
        Select(all[(i + delta + all.Count) % all.Count]);
    }

    static string GridSig(LevelModel m)
    {
        return string.Join("|", m.grids.Select(g => g.id + ":" + g.width + "x" + g.height + ":" + string.Join(";", g.inactive ?? new string[0]) + ":" + g.tag));
    }

    static string DefSig(LevelModel m)
    {
        return string.Join("|", m.defs.Select(d => d.id + ":" + d.width + "x" + d.height + ":" + string.Join(";", d.cells ?? new string[0])));
    }

    // ------------------------------------------------------------------ Sửa / lưu / hoàn tác

    /// <summary>Sửa bản nháp rồi dựng lại ngay. Dùng cho nút bấm, dropdown, toggle.</summary>
    void Edit(Action change)
    {
        if (draft == null) return;
        draft.Edit(change);
        Refresh();
        UpdateChrome();
        RenderBody();
    }

    /// <summary>
    /// Sửa từ ô nhập "delayed" (ghi khi mất focus). Dựng lại bị hoãn một chút để cú bấm nút ở ngay sau đó
    /// (VD bấm Lưu) không bị mất do cây UI bị thay giữa lúc nhấn và nhả chuột.
    /// </summary>
    void EditField(Action change)
    {
        if (draft == null) return;
        draft.Edit(change);
        Refresh();
        UpdateChrome();
        ScheduleBodyRender();
    }

    void ScheduleBodyRender()
    {
        if (renderItem != null) renderItem.Pause();
        renderItem = rootVisualElement.schedule.Execute(() => RenderBody());
        renderItem.ExecuteLater(220);
    }

    void DoUndo()
    {
        if (draft == null || !draft.Undo()) return;
        selectedBlock = -1;
        Refresh();
        UpdateChrome();
        RenderBody();
    }

    void DoRedo()
    {
        if (draft == null || !draft.Redo()) return;
        selectedBlock = -1;
        Refresh();
        UpdateChrome();
        RenderBody();
    }

    void RevertDraft()
    {
        if (draft == null) return;
        if (draft.Dirty && !EditorUtility.DisplayDialog("Huỷ thay đổi", "Bỏ mọi thay đổi chưa lưu của " + selectedFile + " và đọc lại từ đĩa?", "Bỏ thay đổi", "Giữ lại")) return;
        try { draft.Revert(); }
        catch (Exception ex) { Debug.LogException(ex); Notify("Không đọc lại được: " + ex.Message); return; }
        externalChange = false;
        selectedBlock = -1;
        Refresh();
        UpdateChrome();
        RenderBody(false);
    }

    bool Save()
    {
        if (draft == null) return false;
        var errs = issues.Where(i => i.Error).ToList();
        if (errs.Count > 0)
        {
            string msg = $"Level còn {errs.Count} lỗi:\n- " + string.Join("\n- ", errs.Take(6).Select(i => i.Message));
            if (errs.Count > 6) msg += "\n- ...";
            if (!EditorUtility.DisplayDialog("Level còn lỗi", msg + "\n\nVẫn lưu?", "Vẫn lưu", "Huỷ")) return false;
        }

        string newGrid = GridSig(draft.Model), newDef = DefSig(draft.Model);
        bool gridChanged = newGrid != loadedGridSig;
        string backup;
        try { backup = draft.Save(); }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            EditorUtility.DisplayDialog("Không lưu được", ex.Message, "OK");
            return false;
        }
        loadedGridSig = newGrid;
        loadedDefSig = newDef;
        externalChange = false;
        AssetDatabase.ImportAsset(draft.Path, ImportAssetOptions.ForceUpdate);

        // Dựng luôn level này. Đổi lưới/khay thì scene cũng phải dựng lại, hỏi trước vì mất chỉnh tay.
        int number = details.Entry.FileNumber;
        bool rebuild = gridChanged && !EditorApplication.isPlayingOrWillChangePlaymode
            && EditorUtility.DisplayDialog("Dựng lại scene level?",
                "Lưới/khay đã đổi. Dựng lại scene Level_" + number.ToString("000") + "?\nChỉnh tay trong scene đó sẽ mất.", "Dựng lại", "Để sau");
        string built;
        bool builtOk = GameBuilder.BuildLevel(number, rebuild, out built);
        bool sceneStale = gridChanged && !(rebuild && builtOk);
        if (layoutEdit != null && !layoutEdit.Dirty) layoutEdit = null;   // LevelArt vừa dựng lại: nạp lại bố cục khi mở tab

        var todo = new List<string>();
        todo.Add(built);
        if (sceneStale) todo.Add("Đổi lưới/khay: mở scene level rồi MakeItFit > Rebuild This Level Scene (Build Game không ghi đè scene đã có).");
        todo.Add("Chạy kiểm thắng ở tab Lời giải, rồi ghi lời giải của bot nếu thắng.");
        todo.Add("Cập nhật Design/merge_book.md (nút \"Copy công thức\" ở tab Công thức) và chạy python scan_levels.py nếu cần bảng levels_info.md.");
        banner = "Đã lưu " + selectedFile + (backup != null ? " (backup: " + backup + ")" : "") + "\n- " + string.Join("\n- ", todo);
        bannerGrid = sceneStale;

        Refresh();
        UpdateChrome();
        RenderBody();
        return true;
    }

    bool bannerGrid;

    void Notify(string msg)
    {
        ShowNotification(new GUIContent(msg));
        Debug.Log("[Level Inspector] " + msg);
    }

    // ------------------------------------------------------------------ Dựng giao diện

    void RenderAll(bool keepScroll = false)
    {
        if (headerHost == null) return;
        if (!keepScroll && mainScroll != null) mainScroll.scrollOffset = Vector2.zero;
        RenderHeader();
        RenderBody(keepScroll);
    }

    void UpdateChrome()
    {
        bool dirty = draft != null && draft.Dirty;
        hasUnsavedChanges = dirty;
        if (saveBtn != null) saveBtn.SetEnabled(dirty);
        if (revertBtn != null) revertBtn.SetEnabled(dirty);
        if (undoBtn != null) undoBtn.SetEnabled(draft != null && draft.CanUndo);
        if (redoBtn != null) redoBtn.SetEnabled(draft != null && draft.CanRedo);
        if (dirtyChip != null)
        {
            dirtyChip.text = dirty ? "Chưa lưu" : "Đã lưu";
            dirtyChip.EnableInClassList("li-chip--danger", dirty);
            dirtyChip.EnableInClassList("li-chip--final", !dirty);
        }
    }

    void RenderHeader()
    {
        headerHost.Clear();
        saveBtn = revertBtn = undoBtn = redoBtn = null;
        dirtyChip = titleLabel = null;
        if (details == null) return;
        headerHost.Add(BuildHeader());
        UpdateChrome();
    }

    /// <summary>
    /// Dựng lại phần thân (stats + tab + nội dung). keepScroll = giữ vị trí cuộn của cả trang (mainScroll).
    /// Dựng lại làm thân ngắn đi một nhịp nên giữ tạm chiều cao cũ, nếu không offset bị kẹp rồi nhảy lên đầu.
    /// </summary>
    void RenderBody(bool keepScroll = true)
    {
        if (bodyHost == null) return;
        SaveSettings();   // mọi lần đổi level / tab / bộ lọc / chế độ đều đi qua đây
        Vector2 off = keepScroll && mainScroll != null ? mainScroll.scrollOffset : Vector2.zero;
        float oldH = bodyHost.layout.height;
        bodyHost.Clear();
        content = null;
        if (keepScroll && off != Vector2.zero && oldH > 0f && !float.IsNaN(oldH)) bodyHost.style.minHeight = oldH;
        else bodyHost.style.minHeight = StyleKeyword.Null;

        FillBody();

        if (mainScroll == null) return;
        var sv = mainScroll;
        var host = bodyHost;
        if (keepScroll && off != Vector2.zero)
        {
            sv.schedule.Execute(() => sv.scrollOffset = off).ExecuteLater(10);
            host.schedule.Execute(() => host.style.minHeight = StyleKeyword.Null).ExecuteLater(90);
        }
    }

    void FillBody()
    {
        if (!string.IsNullOrEmpty(catalogWarning)) bodyHost.Add(new HelpBox(catalogWarning, HelpBoxMessageType.Warning));
        if (planned != null)
        {
            RenderPlanned(planned);
            return;
        }
        if (details == null)
        {
            bodyHost.Add(Text("Chọn một level ở danh sách bên trái", "li-empty"));
            return;
        }
        if (externalChange)
            bodyHost.Add(new HelpBox("File JSON vừa bị sửa ở ngoài tool trong lúc bạn đang sửa dở. Bấm Lưu sẽ ghi đè thay đổi đó (có backup trong Library/LevelInspectorBackup).", HelpBoxMessageType.Warning));
        if (banner != null) bodyHost.Add(BuildBanner());
        bodyHost.Add(BuildStats());

        var tabs = Div("li-tabs");
        int[] counts = { details.Model.grids.Length, details.Items.Count, details.Model.rules.Length, details.Steps.Count };
        for (int i = 0; i < TabNames.Length; i++)
        {
            int t = i;
            var b = new Button(() => { tab = t; RenderBody(); }) { text = $"{TabNames[i]}  {counts[i]}" };
            b.AddToClassList("li-tab");
            b.EnableInClassList("li-tab--on", tab == i);
            tabs.Add(b);
        }
        bodyHost.Add(tabs);

        content = Div("li-content");
        bodyHost.Add(content);

        AddIssues();
        switch (tab)
        {
            case 1: BuildItems(); break;
            case 2: BuildRules(); break;
            case 3: BuildSolution(); break;
            default: BuildGrids(); break;
        }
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
        actions.Add(Btn("Tạo level mới", "Tạo file JSON, thư mục art, chapters.json, asset và scene cho level này", () => OpenNewLevelForm(e), "li-action li-action--primary"));
        actions.Add(Btn("Mở plan", LevelCatalog.PlanDocPath, () => OpenFile(LevelCatalog.PlanDocPath), "li-action"));
        var demoBtn = Btn("Mở ảnh demo", p.demo, () => OpenFile(p.demo), "li-action");
        demoBtn.SetEnabled(!string.IsNullOrEmpty(p.demo) && File.Exists(p.demo));
        actions.Add(demoBtn);
        actions.Add(Btn("Mở danh sách dự kiến", LevelCatalog.PlannedPath, () => OpenFile(LevelCatalog.PlannedPath), "li-action"));
        actions.Add(Btn("Tải lại", "Đọc lại data từ đĩa", Reload, "li-action"));
        header.Add(actions);
        bodyHost.Add(header);

        var stats = Div("li-stats");
        stats.Add(Stat("Độ khó mục tiêu", e.Difficulty > 0 ? $"~{e.Difficulty:0.#}" : "–"));
        stats.Add(Stat("Vị trí trong chương", e.Chapter > 0 ? $"{e.IndexInChapter}/{e.ChapterSize}" : "–"));
        bodyHost.Add(stats);

        content = Div("li-content");
        bodyHost.Add(content);
        content.Add(new HelpBox("Level chưa có file JSON. Đây là ý tưởng trong plan; món và công thức sẽ chốt khi làm level.", HelpBoxMessageType.Info));
        if (newLvOpen) content.Add(NewLevelForm(e));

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

    VisualElement BuildBanner()
    {
        var box = Div("li-card li-banner");
        foreach (var line in banner.Split('\n')) box.Add(Text(line, "li-line"));
        var acts = Div("li-wrap");
        bool playing = EditorApplication.isPlayingOrWillChangePlaymode;
        var build = Btn("Build Game", GameInfo.MenuRoot + "/Build Game", () => EditorApplication.ExecuteMenuItem(GameInfo.MenuRoot + "/Build Game"), "li-action");
        build.SetEnabled(!playing);
        acts.Add(build);
        string scenePath = $"Assets/_Game/Scenes/Levels/Level_{details.Entry.FileNumber:000}.unity";
        var rebuild = Btn("Rebuild scene level này", "Mở " + scenePath + " rồi chạy Rebuild This Level Scene (chỉnh tay trong scene đó sẽ mất)", () =>
        {
            if (!OpenScene(scenePath)) return;
            EditorApplication.ExecuteMenuItem(GameInfo.MenuRoot + "/Rebuild This Level Scene");
        }, "li-action");
        rebuild.SetEnabled(!playing && File.Exists(scenePath) && bannerGrid);
        acts.Add(rebuild);
        acts.Add(Btn("Đóng", null, () => { banner = null; RenderBody(); }, "li-action"));
        box.Add(acts);
        return box;
    }

    VisualElement BuildHeader()
    {
        var e = details.Entry;
        var header = Div("li-header");

        var top = Div("li-header-top");
        var titles = Div("li-header-titles");
        string big = byFile || e.GameNumber == 0 ? $"File {e.FileNumber:000}" : $"Level {e.GameNumber}";
        titles.Add(Text(big, "li-kicker"));
        titleLabel = Text(string.IsNullOrEmpty(e.Name) ? e.StageId : e.Name, "li-title");
        titles.Add(titleLabel);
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
        actions.Add(Btn("Copy info", "Chép 1 dòng thông tin level (cột như levels_info.md) để dán vào Google Sheet", CopyInfo, "li-action"));
        actions.Add(Btn("Tải lại", "Đọc lại data từ đĩa (bỏ thay đổi chưa lưu nếu có)", ReloadFromDisk, "li-action"));
        actions.Add(Btn(editMode ? "Chế độ sửa: BẬT" : "Chế độ sửa: tắt", "Bật để thêm/sửa món, ảnh, công thức, lưới, lời giải", ToggleEditMode,
            editMode ? "li-action li-action--on" : "li-action"));
        header.Add(actions);

        if (editMode)
        {
            var bar = Div("li-wrap li-editbar");
            saveBtn = Btn("Lưu", "Ghi vào JSON (Ctrl+S). Có backup file cũ.", () => Save(), "li-action li-action--primary");
            revertBtn = Btn("Huỷ thay đổi", "Bỏ mọi thay đổi chưa lưu", RevertDraft, "li-action");
            undoBtn = Btn("Undo", "Ctrl+Z", DoUndo, "li-action");
            redoBtn = Btn("Redo", "Ctrl+Y", DoRedo, "li-action");
            dirtyChip = Chip("", null);
            bar.Add(saveBtn);
            bar.Add(revertBtn);
            bar.Add(undoBtn);
            bar.Add(redoBtn);
            bar.Add(dirtyChip);
            header.Add(bar);
            header.Add(BuildInfoRow());
        }
        return header;
    }

    /// <summary>
    /// Chép 1 dòng, các cột ngăn bằng Tab, dán thẳng vào Google Sheet:
    /// Level, Tên level, Stage ID, File, Độ khó, Kích thước khung, Số ô khung, Khay, Số món ban đầu, Số lần ghép, Công thức ghép.
    /// Công thức mỗi cái một dòng trong cùng một ô (ô được bọc dấu ") nên Sheet không tách thành nhiều hàng.
    /// Lấy từ bản nháp hiện tại, nên có cả thay đổi chưa lưu.
    /// </summary>
    void CopyInfo()
    {
        if (details == null) return;
        var d = details;
        var e = d.Entry;
        var vi = CultureInfo.GetCultureInfo("vi-VN");
        Func<string, string> clean = s => (s ?? "").Replace("\t", " ").Replace("\r", " ").Replace("\n", " ").Trim();

        string formulas = string.Join("\n", d.Model.rules.Select(LevelOps.FormulaText).ToArray());
        string formulaCell = formulas.Length == 0 ? "" : "\"" + formulas.Replace("\"", "\"\"") + "\"";

        var cols = new List<string>
        {
            e.GameNumber > 0 ? e.GameNumber.ToString() : "",
            clean(e.Name),
            clean(d.Model.stageId),
            e.FileName,
            e.Difficulty > 0 ? e.Difficulty.ToString("0.##", vi) : "",
            string.Join(" + ", d.Boards.Select(g => $"{g.width}x{g.height}").ToArray()),
            d.BoardCells.ToString(),
            d.Tray != null ? $"{d.Tray.width}x{d.Tray.height}" : "",
            d.Model.blocks.Length.ToString(),
            d.MergeCount.ToString(),
            formulaCell,
        };
        GUIUtility.systemCopyBuffer = string.Join("\t", cols.ToArray());
        Notify("Đã copy info " + e.FileName + (draft != null && draft.Dirty ? " (gồm thay đổi chưa lưu)" : ""));
    }

    void ToggleEditMode()
    {
        editMode = !editMode;
        selectedBlock = -1;
        paletteDef = null;
        RenderAll();
    }

    void ReloadFromDisk()
    {
        if (draft != null && draft.Dirty && !EditorUtility.DisplayDialog("Tải lại", "Bỏ thay đổi chưa lưu và đọc lại từ đĩa?", "Tải lại", "Huỷ")) return;
        var e = details != null ? details.Entry : planned;
        draft = null;
        foreach (var t in demoCache.Values) if (t != null) DestroyImmediate(t);
        demoCache.Clear();
        catalog = LevelCatalog.Load(out catalogWarning);
        LoadDetails(catalog.FirstOrDefault(x => e != null && x.FileName == e.FileName) ?? Ordered().FirstOrDefault());
        RebuildRows();
        RenderAll();
    }

    /// <summary>Tên, độ khó (ghi thẳng Design/chapters.json) và thời gian riêng (ghi thẳng asset LevelItems).</summary>
    VisualElement BuildInfoRow()
    {
        var e = details.Entry;
        var row = Div("li-wrap li-inforow");
        bool inChapters = e.GameNumber > 0;

        var nameF = new TextField { value = e.Name ?? "", isDelayed = true };
        nameF.style.width = 190;
        var diffF = new FloatField { value = e.Difficulty, isDelayed = true };
        diffF.style.width = 56;
        nameF.SetEnabled(inChapters);
        diffF.SetEnabled(inChapters);
        string tip = inChapters ? "Ghi thẳng vào Design/chapters.json" : "Level không nằm trong chapters.json";
        nameF.tooltip = tip;
        diffF.tooltip = tip;
        Action commit = () => SaveChapterInfo(nameF.value, diffF.value);
        nameF.RegisterValueChangedCallback(_ => commit());
        diffF.RegisterValueChangedCallback(_ => commit());
        row.Add(Labeled("Tên", nameF));
        row.Add(Labeled("Độ khó", diffF));

        var cfg = details.Config;
        var timeF = new FloatField { value = cfg != null ? cfg.timeToWin : 0f, isDelayed = true };
        timeF.style.width = 56;
        timeF.SetEnabled(cfg != null);
        timeF.tooltip = cfg != null ? "Giây. 0 = dùng thời gian chung của GameConfig. Ghi thẳng vào asset LevelItems." : "Chưa có asset LevelItems, chạy Build Game.";
        timeF.RegisterValueChangedCallback(ev =>
        {
            if (details == null || details.Config == null) return;
            ArtOps.SetTime(details.Config, ev.newValue);
            Refresh();
            ScheduleBodyRender();
        });
        row.Add(Labeled("Thời gian riêng (s)", timeF));
        row.Add(Text("Tên, độ khó, thời gian ghi thẳng vào file, không qua nút Lưu", "li-muted"));
        return row;
    }

    void SaveChapterInfo(string name, float difficulty)
    {
        if (details == null) return;
        var e = details.Entry;
        string err;
        if (!ChaptersEditor.TrySet(LevelCatalog.ChaptersPath, e.FileName, name, difficulty, out err)) { Notify(err); return; }
        e.Name = name;
        e.Difficulty = difficulty;
        if (titleLabel != null) titleLabel.text = string.IsNullOrEmpty(name) ? e.StageId : name;
        if (list != null) list.RefreshItems();
        Notify("Đã ghi Design/chapters.json");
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

    /// <summary>Lỗi và cảnh báo (data + ảnh). Mỗi dòng có nút nhảy tới tab liên quan.</summary>
    void AddIssues()
    {
        var all = new List<LevelIssue>(issues);
        foreach (var w in details.Warnings) all.Add(new LevelIssue { Error = false, Tab = 1, Message = w });
        if (all.Count == 0) return;

        int errs = all.Count(i => i.Error);
        var fold = new Foldout { text = $"{errs} lỗi  ·  {all.Count - errs} cảnh báo", value = errs > 0 };
        fold.AddToClassList("li-warnings");
        const int shown = 40;
        foreach (var it in all.OrderByDescending(i => i.Error).Take(shown))
        {
            var r = Div("li-issue");
            r.Add(Chip(it.Error ? "Lỗi" : "Cảnh báo", it.Error ? "li-chip--danger" : "li-chip--mid"));
            var msg = Text(it.Message, "li-issue-text");
            r.Add(msg);
            int t = it.Tab;
            r.Add(Btn("Tới tab", null, () => { tab = t; RenderBody(); }, "li-action"));
            fold.Add(r);
        }
        if (all.Count > shown) fold.Add(Text($"… và {all.Count - shown} mục nữa", "li-muted"));
        content.Add(fold);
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

    static VisualElement Labeled(string label, VisualElement field)
    {
        var row = Div("li-field");
        row.Add(Text(label, "li-field-label"));
        row.Add(field);
        return row;
    }

    static IntegerField IntF(int value, Action<int> onChange, float width = 46f)
    {
        var f = new IntegerField { value = value, isDelayed = true };
        f.style.width = width;
        f.RegisterValueChangedCallback(ev => onChange(ev.newValue));
        return f;
    }

    static FloatField FloatF(float value, Action<float> onChange, float width = 52f)
    {
        var f = new FloatField { value = value, isDelayed = true };
        f.style.width = width;
        f.RegisterValueChangedCallback(ev => onChange(ev.newValue));
        return f;
    }

    static TextField StrF(string value, Action<string> onChange, float width = 120f)
    {
        var f = new TextField { value = value ?? "", isDelayed = true };
        f.style.width = width;
        f.RegisterValueChangedCallback(ev => onChange(ev.newValue));
        return f;
    }

    static Toggle Tog(string label, bool value, Action<bool> onChange)
    {
        var t = new Toggle(label) { value = value };
        t.RegisterValueChangedCallback(ev => onChange(ev.newValue));
        return t;
    }

    /// <summary>Dropdown chọn một chuỗi trong danh sách. Giá trị hiện tại không có trong danh sách vẫn được hiện.</summary>
    static DropdownField Dd(List<string> choices, string current, Action<string> onPick, float width = 140f)
    {
        var list = new List<string>(choices);
        if (current != null && !list.Contains(current)) list.Add(current);
        int idx = current == null ? 0 : list.IndexOf(current);
        var d = new DropdownField(list, Mathf.Max(0, idx));
        d.style.width = width;
        d.RegisterValueChangedCallback(ev => onPick(ev.newValue));
        return d;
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

    static bool OpenScene(string path)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return false;
        EditorSceneManager.OpenScene(path);
        return true;
    }

    /// <summary>File PNG đầu tiên trong thứ vừa kéo thả (đường dẫn tuyệt đối từ Explorer hoặc tương đối từ Project).</summary>
    static string DroppedPng()
    {
        var paths = DragAndDrop.paths;
        if (paths == null) return null;
        foreach (var p in paths)
        {
            if (!p.EndsWith(".png", StringComparison.OrdinalIgnoreCase)) continue;
            if (File.Exists(p)) return p;
            string abs = ArtOps.AbsPath(p);
            if (File.Exists(abs)) return abs;
        }
        return null;
    }
}
