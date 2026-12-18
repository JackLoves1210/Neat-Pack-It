using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Tab Lưới > "Bố cục": xếp các lưới (và khay) lên khung / màn chơi. Vẽ nền + khung của level theo toạ độ world (như trong game),
/// kéo chuột để dời lưới, kéo khung (kèm lưới), kéo khay (x + lệch y), hoặc gõ số. Lưu ra
/// Assets/_Game/LevelLayouts/&lt;stageId&gt;.json (xem LevelLayoutStore), GameBuilder.LayoutLevel đọc file đó khi dựng level.
/// Bố cục tách khỏi bản nháp level: có nút Lưu riêng, không nằm trong Undo của level.
/// </summary>
public partial class LevelInspectorWindow
{
    const float LayScale = 34f;                         // px trên 1 đơn vị world
    const float LayHalfW = 5.4f, LayHalfH = 9.6f;       // khung thiết kế 10.8 x 19.2, gốc giữa màn
    const float LayGap = 0.4f;                          // khoảng cách khi xếp tự động
    const float LayTrayGap = 0.3f;                      // = PuzzleBoardView.trayGap mặc định
    const float LayScreenMargin = 0.3f;                 // chừa mép khi "Đưa khay vào màn"

    class LayoutEdit
    {
        public int FileNumber;
        public string StageId;
        public LevelArtSO Art;                          // LevelArt đã Build (null nếu chưa Build)
        public float ArtPitch = 1.29f;                  // cellSize + cellGap lúc LevelArt được dựng
        public Vector2 ArtContainerCenter;
        public float CellGap = 0.04f;
        public Vector2 ContainerCenter;
        public float CellSize = 1.25f;
        public float TrayX;
        public float TrayOffsetY;                       // lệch y so với y tự tính (TightenTray)
        public Dictionary<string, Vector2> Grids = new Dictionary<string, Vector2>();
        public bool Dirty;
        public bool HasSaved;                           // đã có file Assets/_Game/LevelLayouts/<stageId>.json
    }

    LayoutEdit layoutEdit;
    string laySel = "";
    bool laySnap = true;
    bool layFollow = true;       // kéo khung thì các lưới đi theo
    float layArrangeGap = LayGap; // khoảng cách giữa các lưới khi xếp tự động (gõ được ở thanh công cụ)

    bool LayoutDirty { get { return layoutEdit != null && layoutEdit.Dirty; } }

    // ------------------------------------------------------------------ Nạp

    LayoutEdit LoadLayoutEdit()
    {
        var e = new LayoutEdit { FileNumber = details.Entry.FileNumber, StageId = details.Model.stageId };
        e.Art = GameBuilder.LoadLevelArtAsset(e.FileNumber);
        var saved = LevelLayoutStore.Load(e.StageId);
        var art = e.Art;
        e.HasSaved = saved != null;
        if (art != null)
        {
            e.CellGap = art.cellGap;
            e.ArtPitch = Mathf.Max(0.01f, art.cellSize + art.cellGap);
            e.ArtContainerCenter = art.containerCenter;
        }
        else e.ArtContainerCenter = new Vector2(0f, 2.7f);
        e.ContainerCenter = saved != null && saved.hasContainer ? saved.containerCenter : e.ArtContainerCenter;
        e.CellSize = saved != null && saved.cellSize > 0f ? saved.cellSize : art != null ? art.cellSize : 1.25f;

        foreach (var g in details.Boards)
        {
            Vector2 c = default(Vector2);
            bool found = saved != null && saved.TryGetGrid(g.id, out c);
            if (!found) found = art != null && art.TryGetGridCenter(g.id, out c);
            e.Grids[g.id] = found ? c : e.ContainerCenter;
        }

        if (details.Tray != null)
        {
            Vector2 tc = default(Vector2);
            if (saved != null && saved.hasTrayX) e.TrayX = saved.trayX;
            else if (art != null && art.TryGetGridCenter(details.Tray.id, out tc)) e.TrayX = tc.x;
            if (saved != null) e.TrayOffsetY = saved.trayOffsetY;
        }
        return e;
    }

    /// <summary>Lưới mới thêm (chưa có vị trí) đặt tạm ở tâm khung.</summary>
    void SyncLayoutGrids(LayoutEdit e)
    {
        foreach (var g in details.Boards)
            if (!e.Grids.ContainsKey(g.id)) e.Grids[g.id] = e.ContainerCenter;
    }

    // ------------------------------------------------------------------ Hình học (world)

    static Vector2 LayGridSize(GridModel g, float pitch, float gap)
    {
        return new Vector2(g.width * pitch - gap, g.height * pitch - gap);
    }

    /// <summary>Khung + lớp phủ co giãn theo cỡ ô so với lúc LevelArt được dựng (cùng cách GameBuilder: tỉ lệ theo pitch).</summary>
    static float LayRatio(LayoutEdit e)
    {
        return (e.CellSize + e.CellGap) / Mathf.Max(0.01f, e.ArtPitch);
    }

    static float LayContainerK(LayoutEdit e)
    {
        var cs = e.Art != null ? e.Art.container : null;
        if (cs == null) return 1f;
        return e.Art.containerWidth / Mathf.Max(0.0001f, cs.bounds.size.x) * LayRatio(e);
    }

    static Vector2 LayContainerSize(LayoutEdit e)
    {
        var cs = e.Art != null ? e.Art.container : null;
        if (cs == null) return Vector2.zero;
        return (Vector2)cs.bounds.size * LayContainerK(e);
    }

    /// <summary>Tâm khay theo y thật = y tự tính (TightenTray) + lệch y người dùng chỉnh.</summary>
    float LayTrayCenterY(LayoutEdit e)
    {
        return LayTrayAutoY(e) + e.TrayOffsetY;
    }

    /// <summary>Tâm khay theo y khi chưa lệch: kéo lên sát dưới đáy thấp nhất của lưới / khung (PuzzleBoardView.TightenTray).</summary>
    float LayTrayAutoY(LayoutEdit e)
    {
        float pitch = e.CellSize + e.CellGap;
        float bottom = float.MaxValue;
        foreach (var g in details.Boards)
        {
            Vector2 c;
            if (!e.Grids.TryGetValue(g.id, out c)) continue;
            bottom = Mathf.Min(bottom, c.y - LayGridSize(g, pitch, e.CellGap).y * 0.5f);
        }
        if (e.Art != null && e.Art.container != null)
            bottom = Mathf.Min(bottom, e.ContainerCenter.y - LayContainerSize(e).y * 0.5f);
        if (bottom == float.MaxValue) bottom = -3f;
        float h = details.Tray != null ? LayGridSize(details.Tray, pitch, e.CellGap).y : 0f;
        return bottom - LayTrayGap - h * 0.5f;
    }

    /// <summary>Mép dưới của khay (world). Dưới -LayHalfH là khay tràn ra khỏi màn.</summary>
    float LayTrayBottom(LayoutEdit e)
    {
        if (details.Tray == null) return float.MaxValue;
        float pitch = e.CellSize + e.CellGap;
        return LayTrayCenterY(e) - LayGridSize(details.Tray, pitch, e.CellGap).y * 0.5f;
    }

    /// <summary>Đặt lệch y để khay nằm gọn trong màn (chỉ dời khi đang tràn, dời đúng đủ + chừa mép).</summary>
    void LayTrayIntoScreen(LayoutEdit e)
    {
        if (details.Tray == null) return;
        float over = (-LayHalfH + LayScreenMargin) - LayTrayBottom(e);
        if (over <= 0f) return;
        e.TrayOffsetY = Mathf.Round((e.TrayOffsetY + over) * 1000f) / 1000f;
    }

    static void PlaceWorld(VisualElement el, Vector2 center, Vector2 size)
    {
        Place(el, (center.x - size.x * 0.5f + LayHalfW) * LayScale, (LayHalfH - center.y - size.y * 0.5f) * LayScale,
            size.x * LayScale, size.y * LayScale);
    }

    Vector2 LaySnap(Vector2 w)
    {
        if (laySnap) return new Vector2(Mathf.Round(w.x / 0.05f) * 0.05f, Mathf.Round(w.y / 0.05f) * 0.05f);
        return new Vector2(Mathf.Round(w.x * 1000f) / 1000f, Mathf.Round(w.y * 1000f) / 1000f);
    }

    // ------------------------------------------------------------------ Dựng giao diện

    void BuildLayout()
    {
        if (layoutEdit == null || layoutEdit.FileNumber != details.Entry.FileNumber || layoutEdit.StageId != details.Model.stageId)
            layoutEdit = LoadLayoutEdit();
        var e = layoutEdit;
        SyncLayoutGrids(e);

        content.Add(Text("Xếp lưới lên khung: kéo chuột, hoặc gõ số ở bảng bên phải. Toạ độ world: gốc giữa màn, y hướng lên, màn rộng 10.8 x cao 19.2. Lưu bố cục rồi level mới nhận.", "li-muted"));
        if (e.Art == null)
            content.Add(new HelpBox("Level này chưa được Build nên chưa có ảnh nền/khung để xem trước (vẫn xếp và lưu được). Bấm Lưu bố cục sẽ dựng level.", HelpBoxMessageType.Info));
        else if (e.Art.container == null)
            content.Add(new HelpBox("Level chưa có ảnh khung chứa (2_khung_chua) nên chỉ xếp được lưới và khay.", HelpBoxMessageType.Info));

        content.Add(BuildLayoutToolbar(e));

        var row = Div("li-lay-row");
        row.Add(BuildLayoutCanvas(e));
        row.Add(BuildLayoutPanel(e));
        content.Add(row);
    }

    VisualElement BuildLayoutToolbar(LayoutEdit e)
    {
        var bar = Div("li-card li-toolbar");
        var save = Btn("Lưu bố cục", "Ghi " + LevelLayoutStore.PathFor(e.StageId) + " rồi dựng lại level", () => SaveLayout(), "li-action");
        save.SetEnabled(e.Dirty);
        bar.Add(save);
        var undo = Btn("Hoàn tác về bản đã lưu", "Bỏ các chỗ vừa kéo, quay về bố cục đang có", () => { layoutEdit = null; RenderBody(); }, "li-action");
        undo.SetEnabled(e.Dirty);
        bar.Add(undo);
        var del = Btn("Xoá bố cục đã lưu", "Xoá file bố cục, quay về bố cục trong code (LayoutOverrides) hoặc ước lượng", () => DeleteLayout(), "li-action li-action--danger");
        del.SetEnabled(e.HasSaved);
        bar.Add(del);
        bar.Add(Chip(e.Dirty ? "Bố cục chưa lưu" : e.HasSaved ? "Dùng bố cục đã lưu" : "Dùng bố cục trong code / ước lượng",
            e.Dirty ? "li-chip--danger" : e.HasSaved ? "li-chip--final" : null));

        var opts = Div("li-wrap");
        opts.Add(Tog("Bám lưới 0.05", laySnap, v => laySnap = v));
        opts.Add(Tog("Kéo khung thì lưới đi theo", layFollow, v => layFollow = v));
        opts.Add(Btn("Xếp ngang", "Các lưới đứng cạnh nhau, căn giữa theo khung", () => ArrangeLayout(0), "li-action"));
        opts.Add(Btn("Xếp dọc", "Các lưới chồng lên nhau, căn giữa theo khung", () => ArrangeLayout(1), "li-action"));
        opts.Add(Btn("Tự xếp (xuống dòng)", "Xếp các lưới từ trái sang phải, hết bề ngang khung thì xuống dòng; mỗi dòng và cả cụm căn giữa khung", () => ArrangeLayout(3), "li-action"));
        opts.Add(Labeled("Khoảng cách", FloatF(layArrangeGap, v => layArrangeGap = Mathf.Clamp(v, 0f, 3f), 50f)));
        opts.Add(Btn("Đưa về giữa khung", "Dời cả cụm lưới sao cho tâm cụm trùng tâm khung", () => ArrangeLayout(2), "li-action"));
        bar.Add(opts);
        return bar;
    }

    VisualElement BuildLayoutCanvas(LayoutEdit e)
    {
        float pitch = e.CellSize + e.CellGap;
        var holder = Div("li-card li-lay-holder");
        var canvas = Div("li-lay-canvas");
        canvas.style.width = 2f * LayHalfW * LayScale;
        canvas.style.height = 2f * LayHalfH * LayScale;
        holder.Add(canvas);

        var relayout = new List<Action>();
        Action refresh = () => { foreach (var a in relayout) a(); };

        AddLayoutBackground(canvas, e);

        // Trục: x = 0 và y = 0
        var ax = Div("li-lay-axis li-lay-axis--v");
        Place(ax, LayHalfW * LayScale, 0f, 1f, 2f * LayHalfH * LayScale);
        ax.pickingMode = PickingMode.Ignore;
        canvas.Add(ax);
        var ay = Div("li-lay-axis li-lay-axis--h");
        Place(ay, 0f, LayHalfH * LayScale, 2f * LayHalfW * LayScale, 1f);
        ay.pickingMode = PickingMode.Ignore;
        canvas.Add(ay);

        // Khung chứa (kéo được)
        var cs = e.Art != null ? e.Art.container : null;
        if (cs != null)
        {
            var img = new Image { sprite = cs, scaleMode = ScaleMode.StretchToFill };
            img.AddToClassList("li-lay-container");
            img.EnableInClassList("li-lay--sel", laySel == "khung");
            canvas.Add(img);
            relayout.Add(() => PlaceWorld(img, e.ContainerCenter, LayContainerSize(e)));
            AttachLayoutDrag(img, "khung", () => e.ContainerCenter, w => SetContainerCenter(e, w), refresh);
        }

        // Các lưới chính
        foreach (var g in details.Boards)
        {
            string id = g.id;
            Vector2 size = LayGridSize(g, pitch, e.CellGap);
            var el = Div("li-lay-grid");
            el.EnableInClassList("li-lay--sel", laySel == id);
            var off = new HashSet<string>((g.inactive ?? new string[0]).Select(s => s.Replace(" ", "")));
            for (int y = 0; y < g.height; y++)
            for (int x = 0; x < g.width; x++)
            {
                var c = Div("li-lay-cell");
                if (off.Contains(x + "," + y)) c.AddToClassList("li-lay-cell--off");
                c.pickingMode = PickingMode.Ignore;
                Place(c, x * pitch * LayScale, (g.height - 1 - y) * pitch * LayScale, (pitch - e.CellGap) * LayScale, (pitch - e.CellGap) * LayScale);
                el.Add(c);
            }
            var name = Text(id, "li-lay-name");
            name.pickingMode = PickingMode.Ignore;
            el.Add(name);
            canvas.Add(el);
            relayout.Add(() => PlaceWorld(el, e.Grids[id], size));
            AttachLayoutDrag(el, id, () => e.Grids[id], w => e.Grids[id] = w, refresh);
        }

        // Phần trước của khung và lớp phủ: chỉ để nhìn, nằm đè lên lưới, mờ
        if (cs != null)
        {
            var front = e.Art.containerFront;
            if (front != null)
            {
                var fi = new Image { sprite = front, scaleMode = ScaleMode.StretchToFill };
                fi.AddToClassList("li-lay-ghost");
                fi.pickingMode = PickingMode.Ignore;
                canvas.Add(fi);
                relayout.Add(() =>
                {
                    float k = LayContainerK(e);
                    float bottom = e.ContainerCenter.y - LayContainerSize(e).y * 0.5f;
                    Vector2 fs = (Vector2)front.bounds.size * k;
                    Vector2 c = new Vector2(e.ContainerCenter.x, bottom + fs.y * 0.5f) + e.Art.containerFrontOffset * LayRatio(e);
                    PlaceWorld(fi, c, fs);
                });
            }
            if (e.Art.overlays != null)
            {
                foreach (var o in e.Art.overlays)
                {
                    if (o == null || o.sprite == null) continue;
                    var oo = o;
                    var oi = new Image { sprite = oo.sprite, scaleMode = ScaleMode.StretchToFill };
                    oi.AddToClassList("li-lay-ghost");
                    oi.pickingMode = PickingMode.Ignore;
                    canvas.Add(oi);
                    relayout.Add(() =>
                    {
                        float k = LayContainerK(e);
                        float sx = oo.scale > 0f ? oo.scale : 1f;
                        float sy = oo.scaleY > 0f ? oo.scaleY : sx;
                        Vector2 sz = new Vector2(oo.sprite.bounds.size.x * k * sx, oo.sprite.bounds.size.y * k * sy);
                        Vector2 c = e.ContainerCenter + (oo.center - e.ArtContainerCenter) * LayRatio(e);
                        PlaceWorld(oi, c, sz);
                    });
                }
            }
        }

        // Khay: y tự tính, kéo ngang
        if (details.Tray != null)
        {
            var t = details.Tray;
            Vector2 tsize = LayGridSize(t, pitch, e.CellGap);
            var tel = Div("li-lay-grid li-lay-tray");
            tel.EnableInClassList("li-lay--sel", laySel == "khay");
            for (int y = 0; y < t.height; y++)
            for (int x = 0; x < t.width; x++)
            {
                var c = Div("li-lay-cell");
                c.pickingMode = PickingMode.Ignore;
                Place(c, x * pitch * LayScale, (t.height - 1 - y) * pitch * LayScale, (pitch - e.CellGap) * LayScale, (pitch - e.CellGap) * LayScale);
                tel.Add(c);
            }
            var tn = Text("Khay (kéo tự do: x + lệch y)", "li-lay-name");
            tn.pickingMode = PickingMode.Ignore;
            tel.Add(tn);
            canvas.Add(tel);
            relayout.Add(() =>
            {
                PlaceWorld(tel, new Vector2(e.TrayX, LayTrayCenterY(e)), tsize);
                tel.EnableInClassList("li-lay-tray--out", LayTrayBottom(e) < -LayHalfH);
            });
            AttachLayoutDrag(tel, "khay", () => new Vector2(e.TrayX, LayTrayCenterY(e)),
                w => { e.TrayX = w.x; e.TrayOffsetY = Mathf.Round((w.y - LayTrayAutoY(e)) * 1000f) / 1000f; }, refresh);
        }

        refresh();
        return holder;
    }

    /// <summary>Nền giống PuzzleBoardView.BuildStage: 1 mảnh phủ màn, hoặc 2 mảnh ghép dọc.</summary>
    void AddLayoutBackground(VisualElement canvas, LayoutEdit e)
    {
        var art = e.Art;
        if (art == null || art.background == null) return;
        if (art.backgroundBottom != null)
        {
            Vector2 ts = art.background.bounds.size, bs = art.backgroundBottom.bounds.size;
            float kt = 10.8f / ts.x, kb = 10.8f / bs.x;
            float total = ts.y * kt + bs.y * kb;
            float s = Mathf.Max(1f, 19.6f / total);
            float top = total * s * 0.5f;
            LayStaticImage(canvas, art.background, new Vector2(0f, top - ts.y * kt * s * 0.5f), new Vector2(ts.x * kt * s, ts.y * kt * s));
            LayStaticImage(canvas, art.backgroundBottom, new Vector2(0f, top - ts.y * kt * s - bs.y * kb * s * 0.5f), new Vector2(bs.x * kb * s, bs.y * kb * s));
        }
        else
        {
            Vector2 bs = art.background.bounds.size;
            float s = Mathf.Max(10.8f / bs.x, 24f / bs.y);
            LayStaticImage(canvas, art.background, Vector2.zero, bs * s);
        }
    }

    static void LayStaticImage(VisualElement canvas, Sprite sp, Vector2 center, Vector2 size)
    {
        var img = new Image { sprite = sp, scaleMode = ScaleMode.StretchToFill };
        img.pickingMode = PickingMode.Ignore;
        PlaceWorld(img, center, size);
        canvas.Add(img);
    }

    void SetContainerCenter(LayoutEdit e, Vector2 w)
    {
        Vector2 d = w - e.ContainerCenter;
        e.ContainerCenter = w;
        if (!layFollow) return;
        foreach (var k in e.Grids.Keys.ToList()) e.Grids[k] = e.Grids[k] + d;
    }

    /// <summary>Kéo một phần tử trên canvas. get/set theo toạ độ world; refresh vẽ lại mọi lớp (không dựng lại cả tab khi đang kéo).</summary>
    void AttachLayoutDrag(VisualElement el, string key, Func<Vector2> get, Action<Vector2> set, Action refresh)
    {
        bool drag = false;
        Vector2 p0 = Vector2.zero, w0 = Vector2.zero;
        el.RegisterCallback<PointerDownEvent>(ev =>
        {
            if (ev.button != 0) return;
            drag = true;
            p0 = new Vector2(ev.position.x, ev.position.y);
            w0 = get();
            laySel = key;
            el.CapturePointer(ev.pointerId);
            ev.StopPropagation();
        });
        el.RegisterCallback<PointerMoveEvent>(ev =>
        {
            if (!drag) return;
            Vector2 d = new Vector2(ev.position.x, ev.position.y) - p0;
            set(LaySnap(w0 + new Vector2(d.x / LayScale, -d.y / LayScale)));
            layoutEdit.Dirty = true;
            refresh();
            ev.StopPropagation();
        });
        el.RegisterCallback<PointerUpEvent>(ev =>
        {
            if (!drag) return;
            drag = false;
            if (el.HasPointerCapture(ev.pointerId)) el.ReleasePointer(ev.pointerId);
            ev.StopPropagation();
            ScheduleBodyRender();   // cập nhật ô số + chip "chưa lưu"
        });
        el.RegisterCallback<PointerCaptureOutEvent>(_ => drag = false);
    }

    // ------------------------------------------------------------------ Bảng số

    VisualElement BuildLayoutPanel(LayoutEdit e)
    {
        var panel = Div("li-card li-lay-panel");
        panel.Add(Text("Vị trí tâm (world)", "li-card-title"));

        panel.Add(LayoutLine("khung", "Khung", e.ContainerCenter, true, true, v =>
        {
            SetContainerCenter(e, v);
            LayoutTouched();
        }));
        foreach (var g in details.Boards)
        {
            string id = g.id;
            panel.Add(LayoutLine(id, id + "  " + g.width + "x" + g.height, e.Grids[id], true, true, v =>
            {
                e.Grids[id] = v;
                LayoutTouched();
            }));
        }
        if (details.Tray != null)
        {
            panel.Add(LayoutLine("khay", "Khay", new Vector2(e.TrayX, LayTrayCenterY(e)), true, false, v =>
            {
                e.TrayX = v.x;
                LayoutTouched();
            }));
            panel.Add(Labeled("Khay lệch y", FloatF(e.TrayOffsetY, v =>
            {
                e.TrayOffsetY = v;
                LayoutTouched();
            }, 60f)));
            panel.Add(Text("Khay vẫn tự kéo lên sát dưới khung lúc chơi (y ở trên là y thật), rồi cộng thêm \"lệch y\": + lên, - xuống. Cỡ ô to lên làm khay trôi xuống thì gõ lệch y dương, hoặc kéo khay trên canvas.", "li-muted"));
            var trayRow = Div("li-wrap");
            trayRow.Add(Btn("Đưa khay vào màn", "Tự đặt lệch y để đáy khay nằm trong màn (chỉ dời khi đang tràn)", () => { LayTrayIntoScreen(e); LayoutTouched(); }, "li-action"));
            var resetOff = Btn("Lệch y = 0", "Bỏ lệch, khay về y tự tính", () => { e.TrayOffsetY = 0f; LayoutTouched(); }, "li-action");
            resetOff.SetEnabled(Mathf.Abs(e.TrayOffsetY) > 0.0001f);
            trayRow.Add(resetOff);
            panel.Add(trayRow);
            float trayBottom = LayTrayBottom(e);
            if (trayBottom < -LayHalfH)
                panel.Add(new HelpBox("Khay đang tràn xuống dưới màn " + (-LayHalfH - trayBottom).ToString("0.##") + " đơn vị. Bấm \"Đưa khay vào màn\" hoặc tăng lệch y.", HelpBoxMessageType.Warning));
        }

        panel.Add(Labeled("Cỡ ô (world)", FloatF(e.CellSize, v =>
        {
            e.CellSize = Mathf.Clamp(v, 0.3f, 3f);
            LayoutTouched();
        }, 60f)));
        panel.Add(Text("Đổi cỡ ô thì khung co giãn theo, vị trí các lưới giữ nguyên.", "li-muted"));
        return panel;
    }

    void LayoutTouched()
    {
        if (layoutEdit != null) layoutEdit.Dirty = true;
        ScheduleBodyRender();
    }

    VisualElement LayoutLine(string key, string label, Vector2 value, bool editX, bool editY, Action<Vector2> onChange)
    {
        var row = Div("li-wrap li-lay-line");
        row.EnableInClassList("li-lay-line--on", laySel == key);
        var name = Text(label, "li-lay-linename");
        name.RegisterCallback<ClickEvent>(_ => { laySel = key; RenderBody(); });
        row.Add(name);
        Vector2 cur = value;
        row.Add(Labeled("x", FloatF(cur.x, v => onChange(new Vector2(v, cur.y)), 60f)));
        if (editY) row.Add(Labeled("y", FloatF(cur.y, v => onChange(new Vector2(cur.x, v)), 60f)));
        else row.Add(Labeled("y", Text(cur.y.ToString("0.##"), "li-muted")));
        return row;
    }

    // ------------------------------------------------------------------ Xếp tự động

    /// <summary>mode 0 = ngang, 1 = dọc, 2 = đưa cả cụm về giữa khung, 3 = xuống dòng theo bề ngang khung. Giữ thứ tự lưới trong level.</summary>
    void ArrangeLayout(int mode)
    {
        var e = layoutEdit;
        if (e == null || details.Boards.Count == 0) return;
        float pitch = e.CellSize + e.CellGap;
        var sizes = details.Boards.Select(g => LayGridSize(g, pitch, e.CellGap)).ToList();

        if (mode == 2)
        {
            float minX = float.MaxValue, maxX = float.MinValue, minY = float.MaxValue, maxY = float.MinValue;
            for (int i = 0; i < sizes.Count; i++)
            {
                Vector2 c = e.Grids[details.Boards[i].id];
                minX = Mathf.Min(minX, c.x - sizes[i].x * 0.5f); maxX = Mathf.Max(maxX, c.x + sizes[i].x * 0.5f);
                minY = Mathf.Min(minY, c.y - sizes[i].y * 0.5f); maxY = Mathf.Max(maxY, c.y + sizes[i].y * 0.5f);
            }
            Vector2 d = e.ContainerCenter - new Vector2((minX + maxX) * 0.5f, (minY + maxY) * 0.5f);
            foreach (var g in details.Boards) e.Grids[g.id] = LaySnap(e.Grids[g.id] + d);
        }
        else if (mode == 3)
        {
            // Xếp xuống dòng: bề ngang tối đa = 92% bề ngang khung (không có khung thì màn trừ lề).
            float maxW = e.Art != null && e.Art.container != null ? LayContainerSize(e).x * 0.92f : 2f * LayHalfW - 0.8f;
            var rows = new List<List<int>>();
            var cur = new List<int>();
            float curW = 0f;
            for (int i = 0; i < sizes.Count; i++)
            {
                float add = sizes[i].x + (cur.Count > 0 ? layArrangeGap : 0f);
                if (cur.Count > 0 && curW + add > maxW) { rows.Add(cur); cur = new List<int>(); curW = 0f; add = sizes[i].x; }
                cur.Add(i); curW += add;
            }
            if (cur.Count > 0) rows.Add(cur);

            var rowH = rows.Select(r => r.Max(i => sizes[i].y)).ToList();
            float totalH = rowH.Sum() + layArrangeGap * (rows.Count - 1);
            float y = e.ContainerCenter.y + totalH * 0.5f;
            for (int r = 0; r < rows.Count; r++)
            {
                float rowW = rows[r].Sum(i => sizes[i].x) + layArrangeGap * (rows[r].Count - 1);
                float x = e.ContainerCenter.x - rowW * 0.5f;
                foreach (int i in rows[r])
                {
                    e.Grids[details.Boards[i].id] = LaySnap(new Vector2(x + sizes[i].x * 0.5f, y - rowH[r] * 0.5f));
                    x += sizes[i].x + layArrangeGap;
                }
                y -= rowH[r] + layArrangeGap;
            }
        }
        else if (mode == 0)
        {
            float total = sizes.Sum(s => s.x) + layArrangeGap * (sizes.Count - 1);
            float x = e.ContainerCenter.x - total * 0.5f;
            for (int i = 0; i < sizes.Count; i++)
            {
                e.Grids[details.Boards[i].id] = LaySnap(new Vector2(x + sizes[i].x * 0.5f, e.ContainerCenter.y));
                x += sizes[i].x + layArrangeGap;
            }
        }
        else
        {
            float total = sizes.Sum(s => s.y) + layArrangeGap * (sizes.Count - 1);
            float y = e.ContainerCenter.y + total * 0.5f;
            for (int i = 0; i < sizes.Count; i++)
            {
                e.Grids[details.Boards[i].id] = LaySnap(new Vector2(e.ContainerCenter.x, y - sizes[i].y * 0.5f));
                y -= sizes[i].y + layArrangeGap;
            }
        }
        LayoutTouched();
    }

    // ------------------------------------------------------------------ Lưu / xoá

    bool SaveLayout()
    {
        var e = layoutEdit;
        if (e == null || details == null) return false;
        var d = new LevelLayoutData
        {
            hasContainer = true,
            containerCenter = e.ContainerCenter,
            cellSize = e.CellSize,
            hasTrayX = details.Tray != null,
            trayX = e.TrayX,
            trayOffsetY = e.TrayOffsetY,
        };
        foreach (var g in details.Boards) d.SetGrid(g.id, e.Grids[g.id]);
        try { LevelLayoutStore.Save(e.StageId, d); }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            EditorUtility.DisplayDialog("Không lưu được bố cục", ex.Message, "OK");
            return false;
        }
        e.Dirty = false;
        e.HasSaved = true;
        AfterLayoutChange("Đã lưu bố cục " + LevelLayoutStore.PathFor(e.StageId));
        return true;
    }

    void DeleteLayout()
    {
        var e = layoutEdit;
        if (e == null || !e.HasSaved) return;
        if (!EditorUtility.DisplayDialog("Xoá bố cục đã lưu", "Xoá " + LevelLayoutStore.PathFor(e.StageId) + "?\nLevel quay về bố cục trong code (LayoutOverrides) hoặc ước lượng.", "Xoá", "Huỷ")) return;
        LevelLayoutStore.Delete(e.StageId);
        e.Dirty = false;
        AfterLayoutChange("Đã xoá bố cục đã lưu");
    }

    /// <summary>Dựng lại level để LevelArt nhận bố cục; hỏi dựng lại scene vì vị trí lưới được bake trong scene.</summary>
    void AfterLayoutChange(string headline)
    {
        int number = details.Entry.FileNumber;
        bool playing = EditorApplication.isPlayingOrWillChangePlaymode;
        bool rebuild = !playing && EditorUtility.DisplayDialog("Dựng lại scene level?",
            "Vị trí lưới được bake trong scene Level_" + number.ToString("000") + ".\nDựng lại scene để áp bố cục? Chỉnh tay trong scene đó sẽ mất.", "Dựng lại", "Để sau");
        string built;
        bool ok = GameBuilder.BuildLevel(number, rebuild, out built);
        bool stale = !(rebuild && ok);
        banner = headline + "\n- " + built
            + (stale ? "\n- Scene Level_" + number.ToString("000") + " vẫn là bố cục cũ: bấm \"Rebuild scene level này\" (hoặc MakeItFit > Rebuild This Level Scene) để áp." : "");
        bannerGrid = stale;
        layoutEdit = null;   // nạp lại từ LevelArt vừa dựng
        RenderBody();
    }

    /// <summary>Hỏi khi rời level mà bố cục còn dở. true = được rời đi.</summary>
    bool ConfirmLeaveLayout()
    {
        if (!LayoutDirty) return true;
        int r = EditorUtility.DisplayDialogComplex("Bố cục chưa lưu",
            selectedFile + " có bố cục lưới chưa lưu.", "Lưu bố cục", "Huỷ", "Bỏ thay đổi");
        if (r == 0) return SaveLayout();
        if (r == 1) return false;
        layoutEdit = null;
        return true;
    }
}
