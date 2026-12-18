using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Tab Lưới: xem, và (chế độ sửa) bật/tắt ô, đổi cỡ lưới/khay, đặt / dời / xoá món.</summary>
public partial class LevelInspectorWindow
{
    class PlacedPiece
    {
        public string Id;
        public int X, Y;
        public int Index = -1;   // chỉ số trong model.blocks (-1 = lấy từ lời giải, không sửa được)
    }

    int selectedBlock = -1;      // block đang chọn (chỉ số trong model.blocks)
    string paletteDef;           // món đang cầm để đặt
    bool toggleCellsMode;        // true = click ô để bật/tắt; false = đặt / dời món

    bool GridsEditable { get { return editMode && !showSolved && !showCompare && !showLayout && draft != null; } }

    /// <summary>Chế độ xem của tab Lưới: 0 = lúc vào màn, 1 = đã xếp theo lời giải, 2 = so sánh đầu và cuối, 3 = bố cục (xếp lưới lên khung).</summary>
    void SetGridView(int view)
    {
        showSolved = view == 1;
        showCompare = view == 2;
        showLayout = view == 3;
        if (view != 0) { paletteDef = null; selectedBlock = -1; }
        RenderBody();
    }

    /// <summary>Món có sẵn lúc vào màn trên lưới này (lấy từ model.blocks, sửa được qua Index).</summary>
    List<PlacedPiece> PlacedAtStart(string gridId)
    {
        var placed = new List<PlacedPiece>();
        for (int i = 0; i < details.Model.blocks.Length; i++)
        {
            var b = details.Model.blocks[i];
            if (b.grid == gridId) placed.Add(new PlacedPiece { Id = b.def, X = b.x, Y = b.y, Index = i });
        }
        return placed;
    }

    /// <summary>Món nằm trên lưới này sau khi chạy hết lời giải (các bước place).</summary>
    List<PlacedPiece> PlacedSolved(string gridId)
    {
        return details.Steps.Where(s => s.Kind == "place" && s.Grid == gridId && s.A != null)
            .Select(s => new PlacedPiece { Id = s.A, X = s.X, Y = s.Y }).ToList();
    }

    void BuildGrids()
    {
        int view = showLayout ? 3 : showCompare ? 2 : showSolved ? 1 : 0;
        var toggle = Div("li-seg li-seg--inline");
        string[] labels = { "Lúc vào màn", "Đã xếp theo lời giải", "So sánh đầu và cuối", "Bố cục (xếp lưới lên khung)" };
        for (int i = 0; i < labels.Length; i++)
        {
            int v = i;
            var b = Btn(labels[i], null, () => SetGridView(v), "li-seg-btn");
            b.EnableInClassList("li-seg-btn--on", view == i);
            toggle.Add(b);
        }
        content.Add(toggle);

        if (view == 2) { BuildCompare(); return; }
        if (view == 3) { BuildLayout(); return; }

        bool edit = GridsEditable;
        if (selectedBlock >= details.Model.blocks.Length) selectedBlock = -1;
        if (edit) AddGridToolbar();

        var wrap = Div("li-wrap");
        foreach (var g in details.Boards)
            wrap.Add(GridCard(g, g.id, showSolved ? PlacedSolved(g.id) : PlacedAtStart(g.id), edit, false));
        if (details.Tray != null)
            wrap.Add(GridCard(details.Tray, "Khay", showSolved ? new List<PlacedPiece>() : PlacedAtStart(details.Tray.id), edit, true));
        content.Add(wrap);

        if (edit) AddSelectedBlockPanel();

        if (details.Backgrounds.Count + details.Containers.Count > 0)
        {
            content.Add(Text("Nền và khung chứa", "li-section"));
            var art = Div("li-wrap");
            foreach (var s in details.Backgrounds) art.Add(ArtCard(s, "Nền"));
            foreach (var s in details.Containers) art.Add(ArtCard(s, "Khung"));
            content.Add(art);
        }
    }

    /// <summary>
    /// So sánh đầu và cuối: trái = khay (và lưới có món đặt sẵn) lúc vào màn, giữa là mũi tên,
    /// phải = các lưới đã giải với món xếp như tab "Đã xếp theo lời giải". Chỉ xem, không sửa.
    /// </summary>
    void BuildCompare()
    {
        const float span = 230f, minCell = 24f;
        var row = Div("li-compare");

        var left = Div("li-compare-col");
        left.Add(Text("Lúc vào màn", "li-section"));
        var lw = Div("li-wrap");
        if (details.Tray != null)
            lw.Add(GridCard(details.Tray, "Khay", PlacedAtStart(details.Tray.id), false, true, span, minCell));
        foreach (var g in details.Boards)
        {
            var start = PlacedAtStart(g.id);
            if (start.Count > 0) lw.Add(GridCard(g, g.id, start, false, false, span, minCell));
        }
        left.Add(lw);
        row.Add(left);

        row.Add(Text("→", "li-compare-arrow"));

        var right = Div("li-compare-col");
        right.Add(Text("Đã xếp theo lời giải", "li-section"));
        var rw = Div("li-wrap");
        foreach (var g in details.Boards) rw.Add(GridCard(g, g.id, PlacedSolved(g.id), false, false, span, minCell));
        right.Add(rw);
        if (details.Steps.Count == 0) right.Add(Text("Level này chưa có lời giải trong JSON nên các lưới còn trống.", "li-muted"));
        row.Add(right);

        content.Add(row);
    }

    void AddGridToolbar()
    {
        var bar = Div("li-card li-toolbar");
        var modes = Div("li-seg li-seg--inline");
        var place = Btn("Đặt / dời món", "Chọn món ở bảng dưới rồi bấm ô để đặt. Bấm món đã đặt để chọn, bấm ô trống để dời.", () => { toggleCellsMode = false; RenderBody(); }, "li-seg-btn");
        var cells = Btn("Bật / tắt ô", "Bấm ô để tắt (ô tắt không nhận món, tạo hình không chữ nhật)", () => { toggleCellsMode = true; paletteDef = null; selectedBlock = -1; RenderBody(); }, "li-seg-btn");
        place.EnableInClassList("li-seg-btn--on", !toggleCellsMode);
        cells.EnableInClassList("li-seg-btn--on", toggleCellsMode);
        modes.Add(place);
        modes.Add(cells);
        bar.Add(modes);
        bar.Add(Btn("+ Thêm lưới", "Thêm một lưới 3x3 vào khung", () =>
        {
            Edit(() => LevelOps.AddGrid(draft.Model, 3, 3));
        }, "li-action"));

        if (!toggleCellsMode)
        {
            bar.Add(Text(string.IsNullOrEmpty(paletteDef)
                ? "Chọn một món để đặt, hoặc bấm món đã đặt để chọn / dời."
                : $"Đang cầm {paletteDef}: bấm ô để đặt (ô bấm = góc dưới-trái của món). Bấm lại món đó để bỏ chọn.", "li-muted"));
            var pal = Div("li-wrap li-palette");
            foreach (var d in draft.Model.defs)
            {
                if (string.IsNullOrEmpty(d.id)) continue;
                string id = d.id;
                var p = Div("li-pal");
                p.EnableInClassList("li-pal--on", paletteDef == id);
                details.ItemById.TryGetValue(id, out var it);
                if (it != null && it.Sprite != null)
                {
                    var img = new Image { sprite = it.Sprite, scaleMode = ScaleMode.ScaleToFit };
                    img.AddToClassList("li-pal-img");
                    p.Add(img);
                }
                else p.Add(Text("?", "li-pal-img li-missing"));
                p.Add(Text(LevelDetails.ShortName(id), "li-pal-name"));
                p.tooltip = id;
                p.RegisterCallback<ClickEvent>(_ =>
                {
                    paletteDef = paletteDef == id ? null : id;
                    selectedBlock = -1;
                    RenderBody();
                });
                pal.Add(p);
            }
            bar.Add(pal);
        }
        else bar.Add(Text("Bấm ô để tắt / bật. Ô đang có món thì không tắt được.", "li-muted"));
        content.Add(bar);
    }

    void AddSelectedBlockPanel()
    {
        if (selectedBlock < 0 || selectedBlock >= draft.Model.blocks.Length) return;
        int idx = selectedBlock;
        var b = draft.Model.blocks[idx];
        var card = Div("li-card li-selpanel");
        card.Add(Text($"Đang chọn: {b.def}  ·  {b.grid} ({b.x},{b.y})", "li-card-title"));
        var row = Div("li-wrap");
        row.Add(Labeled("x", IntF(b.x, v => MoveBlock(idx, b.grid, v, b.y))));
        row.Add(Labeled("y", IntF(b.y, v => MoveBlock(idx, b.grid, b.x, v))));
        row.Add(Labeled("Số lần dùng (0 = theo món)", IntF(b.usableTimes, v => EditField(() => draft.Model.blocks[idx].usableTimes = Mathf.Max(0, v)))));
        row.Add(Tog("Khoá (không kéo được)", b.locked, v => Edit(() => draft.Model.blocks[idx].locked = v)));
        card.Add(row);
        var acts = Div("li-wrap");
        acts.Add(Btn("Xoá món này", "Bỏ khỏi lưới (không xoá khai báo món)", () =>
        {
            selectedBlock = -1;
            Edit(() => LevelOps.RemoveBlocks(draft.Model, new[] { idx }));
        }, "li-action li-action--danger"));
        acts.Add(Btn("Bỏ chọn", null, () => { selectedBlock = -1; RenderBody(); }, "li-action"));
        card.Add(acts);
        content.Add(card);
    }

    void MoveBlock(int idx, string gridId, int x, int y)
    {
        if (draft == null || idx < 0 || idx >= draft.Model.blocks.Length) return;
        string why;
        if (!LevelOps.CanPlace(draft.Model, draft.Model.blocks[idx].def, gridId, x, y, idx, out why))
        {
            Notify(why);
            ScheduleBodyRender();
            return;
        }
        EditField(() => { var bb = draft.Model.blocks[idx]; bb.grid = gridId; bb.x = x; bb.y = y; });
    }

    VisualElement GridCard(GridModel g, string title, List<PlacedPiece> placed, bool interactive, bool isTray, float span = 340f, float minCell = 30f)
    {
        var card = Div("li-card li-grid-card");
        string tag = string.IsNullOrEmpty(g.tag) ? "" : $"  ·  tag: {g.tag}";
        card.Add(Text($"{title}  ·  {g.width}x{g.height}{tag}", "li-card-title"));
        if (interactive) card.Add(GridControls(g, isTray));

        float cell = Mathf.Clamp(span / Mathf.Max(1, Mathf.Max(g.width, g.height)), minCell, 62f);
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
            if (!details.ItemById.TryGetValue(p.Id, out var it)) continue;
            bool sel = p.Index >= 0 && p.Index == selectedBlock;
            foreach (var k in it.Cells)
            {
                var occ = Div("li-occ");
                if (sel) occ.AddToClassList("li-occ--sel");
                occ.pickingMode = PickingMode.Ignore;
                Place(occ, (p.X + k.x) * cell + 1, (g.height - 1 - p.Y - k.y) * cell + 1, cell - 2, cell - 2);
                board.Add(occ);
            }
            VisualElement view;
            if (it.Sprite != null) view = new Image { sprite = it.Sprite, scaleMode = ScaleMode.ScaleToFit };
            else view = Text(LevelDetails.ShortName(p.Id), "li-missing");
            view.AddToClassList("li-piece");
            view.pickingMode = PickingMode.Ignore;
            Place(view, p.X * cell, (g.height - p.Y - it.Def.height) * cell, it.Def.width * cell, it.Def.height * cell);
            // Xem trước scale / offset đã chỉnh (cùng đơn vị với Item Art Editor: offset tính theo cỡ một ô)
            if (it.Tweak != null && !it.Tweak.IsDefault)
            {
                float sx = it.Tweak.scale > 0f ? it.Tweak.scale : 1f;
                view.style.scale = new StyleScale(new Scale(new Vector3(sx, it.Tweak.ScaleY, 1f)));
                view.style.translate = new StyleTranslate(new Translate(it.Tweak.offset.x * cell, -it.Tweak.offset.y * cell));
            }
            board.Add(view);
        }

        if (interactive)
        {
            string gridId = g.id;
            board.RegisterCallback<ClickEvent>(ev => OnBoardClick(gridId, cell, ev));
        }
        card.Add(board);
        return card;
    }

    /// <summary>Hàng ô nhập cỡ lưới, tag, nút xoá lưới (khay không xoá được).</summary>
    VisualElement GridControls(GridModel g, bool isTray)
    {
        string id = g.id;
        var row = Div("li-wrap li-gridctl");
        row.Add(Labeled("Rộng", IntF(g.width, v => ResizeGrid(id, v, g.height))));
        row.Add(Labeled("Cao", IntF(g.height, v => ResizeGrid(id, g.width, v))));
        if (!isTray)
        {
            row.Add(Labeled("tag", StrF(g.tag, v => EditField(() =>
            {
                var gg = LevelOps.FindGrid(draft.Model, id);
                if (gg != null) gg.tag = string.IsNullOrWhiteSpace(v) ? null : v.Trim();
            }), 70f)));
            row.Add(Btn("Xoá lưới", "Xoá lưới này cùng các món đặt trên nó", () => DeleteGrid(id), "li-action li-action--danger"));
        }
        return row;
    }

    void ResizeGrid(string id, int w, int h)
    {
        w = Mathf.Clamp(w, 1, 30);
        h = Mathf.Clamp(h, 1, 30);
        var outside = LevelOps.BlocksOutside(draft.Model, id, w, h);
        if (outside.Count > 0 && !EditorUtility.DisplayDialog("Đổi cỡ lưới",
                $"{outside.Count} món sẽ bị xoá vì nằm ngoài lưới {w}x{h}. Tiếp tục?", "Tiếp tục", "Huỷ"))
        {
            ScheduleBodyRender();
            return;
        }
        selectedBlock = -1;
        EditField(() =>
        {
            var gg = LevelOps.FindGrid(draft.Model, id);
            if (gg == null) return;
            LevelOps.RemoveBlocks(draft.Model, LevelOps.BlocksOutside(draft.Model, id, w, h));
            LevelOps.ResizeGrid(gg, w, h);
        });
    }

    void DeleteGrid(string id)
    {
        int n = draft.Model.blocks.Count(b => b.grid == id);
        int steps = draft.Model.solution.Count(s => LevelOps.StepGrid(s) == id);
        string msg = $"Xoá lưới '{id}'?" + (n > 0 ? $"\n{n} món đặt trên nó cũng bị xoá." : "") + (steps > 0 ? $"\n{steps} bước lời giải còn nhắc tới lưới này (sửa ở tab Lời giải)." : "");
        if (!EditorUtility.DisplayDialog("Xoá lưới", msg, "Xoá", "Huỷ")) return;
        selectedBlock = -1;
        Edit(() => LevelOps.RemoveGrid(draft.Model, id));
    }

    void OnBoardClick(string gridId, float cell, ClickEvent ev)
    {
        if (!GridsEditable) return;
        var m = draft.Model;
        var g = LevelOps.FindGrid(m, gridId);
        if (g == null) return;
        Vector2 p = ev.localPosition;
        int x = Mathf.FloorToInt(p.x / cell);
        int y = g.height - 1 - Mathf.FloorToInt(p.y / cell);
        if (x < 0 || y < 0 || x >= g.width || y >= g.height) return;

        int hit = LevelOps.BlockAt(m, gridId, x, y);
        string why;

        if (toggleCellsMode)
        {
            if (hit >= 0) { Notify($"Ô ({x},{y}) đang có món, dời món đi trước"); return; }
            Edit(() => LevelOps.ToggleInactive(LevelOps.FindGrid(draft.Model, gridId), x, y));
            return;
        }

        if (!string.IsNullOrEmpty(paletteDef))
        {
            if (hit >= 0) { selectedBlock = hit; paletteDef = null; RenderBody(); return; }
            if (!LevelOps.CanPlace(m, paletteDef, gridId, x, y, -1, out why)) { Notify(why); return; }
            string def = paletteDef;
            Edit(() => LevelOps.AddBlock(draft.Model, def, gridId, x, y));
            return;
        }

        if (hit >= 0) { selectedBlock = hit; RenderBody(); return; }

        if (selectedBlock >= 0 && selectedBlock < m.blocks.Length)
        {
            int sb = selectedBlock;
            if (!LevelOps.CanPlace(m, m.blocks[sb].def, gridId, x, y, sb, out why)) { Notify(why); return; }
            Edit(() => { var bb = draft.Model.blocks[sb]; bb.grid = gridId; bb.x = x; bb.y = y; });
        }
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
}
