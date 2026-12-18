using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Tab Món: xem, và (chế độ sửa) thêm / sửa / xoá món, đổi id, thay ảnh, chỉnh scale + offset.</summary>
public partial class LevelInspectorWindow
{
    readonly HashSet<string> openItems = new HashSet<string>();   // món đang mở khung "Sửa món"
    bool newItemOpen;
    string selectedItemId;          // món đang chọn trong lưới ô nhỏ (hiện panel chi tiết)
    VisualElement itemPickerLayer;  // popup chọn món (nằm trên rootVisualElement)
    string newName = "";
    int newW = 1, newH = 1, newFolder;
    string newPng;
    bool newToTray = true;
    string lastPngDir = "";

    static readonly string[] FolderLabels = { "Món ban đầu (5_)", "Món trung gian (6_)", "Món hoàn thành (7_)" };

    void BuildItems()
    {
        var filters = Div("li-seg li-seg--inline");
        void Add(string label, int value)
        {
            int n = value < 0 ? details.Items.Count : details.Items.Count(i => (int)i.Role == value);
            var b = Btn($"{label}  {n}", null, () => { roleFilter = value; RenderBody(); }, "li-seg-btn");
            b.EnableInClassList("li-seg-btn--on", roleFilter == value);
            filters.Add(b);
        }
        Add("Tất cả", -1);
        Add("Ban đầu", (int)ItemRole.Initial);
        Add("Trung gian", (int)ItemRole.Intermediate);
        Add("Hoàn thành", (int)ItemRole.Final);
        content.Add(filters);

        if (editMode && draft != null)
        {
            var bar = Div("li-wrap");
            if (!newItemOpen)
                bar.Add(Btn("+ Món mới", "Khai báo món mới (và chọn ảnh PNG cho nó)", () => { newItemOpen = true; RenderBody(); }, "li-action li-action--primary"));
            var clear = Btn("Xoá hết món", "Xoá mọi món của level này, kèm món đặt sẵn, công thức, lời giải", DeleteAllItems, "li-action li-action--danger");
            clear.SetEnabled(draft.Model.defs.Length > 0);
            bar.Add(clear);
            content.Add(bar);
            if (newItemOpen) content.Add(NewItemForm());
        }

        ItemInfo sel = null;
        if (selectedItemId != null && !details.ItemById.TryGetValue(selectedItemId, out sel)) selectedItemId = null;
        if (sel != null) content.Add(ItemDetail(sel));

        var wrap = Div("li-wrap li-tiles");
        foreach (var it in details.Items)
            if (roleFilter < 0 || (int)it.Role == roleFilter) wrap.Add(ItemTile(it));
        content.Add(wrap);
        if (sel == null && details.Items.Count > 0)
            content.Add(Text("Bấm một ô món để xem chi tiết" + (editMode && draft != null ? " và sửa." : "."), "li-muted"));
    }

    // ------------------------------------------------------------------ Món mới

    VisualElement NewItemForm()
    {
        var card = Div("li-card li-newitem");
        card.Add(Text("Món mới", "li-card-title"));
        var row = Div("li-wrap");
        // Chọn ảnh xong vẫn tự đặt tên/id được. Tên khác tên file ảnh thì ảnh được CHÉP sang <id>.png (xem CreateItemFromForm),
        // nên nhiều món dùng chung một hình mà game vẫn tìm ảnh theo đúng <id>.png như cũ.
        bool hasPng = !string.IsNullOrEmpty(newPng);
        row.Add(Labeled("Tên (không dấu, không khoảng trắng)", StrF(newName, v => { newName = v; RenderBody(); }, 150f)));
        row.Add(Labeled("Rộng", IntF(newW, v => { newW = Mathf.Clamp(v, 1, 8); RenderBody(); }, 40f)));
        row.Add(Labeled("Cao", IntF(newH, v => { newH = Mathf.Clamp(v, 1, 8); RenderBody(); }, 40f)));
        card.Add(row);

        string name = (newName ?? "").Trim();
        string pngId = hasPng ? Path.GetFileNameWithoutExtension(newPng) : null;
        string preview = name.Length > 0 ? LevelOps.MakeId(name, newW, newH) : "(nhập tên)";
        card.Add(Text("id sẽ là: " + preview, "li-muted"));
        if (hasPng && name.Length > 0)
        {
            string want = LevelOps.MakeId(name, newW, newH);
            card.Add(Text(want == pngId
                ? "Dùng thẳng file " + pngId + ".png."
                : "Ảnh được CHÉP từ " + pngId + ".png sang " + want + ".png (hai món cùng hình nhưng là hai file riêng, thay ảnh món này không đổi ảnh món kia).", "li-muted"));
        }

        var row2 = Div("li-wrap");
        var folder = new DropdownField(new List<string>(FolderLabels), Mathf.Clamp(newFolder, 0, 2));
        folder.style.width = 180;
        folder.RegisterValueChangedCallback(_ => { newFolder = folder.index; RenderBody(); });
        var folderField = Labeled("Thư mục ảnh", folder);
        folderField.SetEnabled(!hasPng);   // đã chọn ảnh thì lấy theo thư mục chứa ảnh
        row2.Add(folderField);
        if (newFolder == 0) row2.Add(Tog("Thêm 1 bản vào khay", newToTray, v => newToTray = v));
        card.Add(row2);

        var row3 = Div("li-wrap");
        row3.Add(Btn("Chọn ảnh PNG...", "Chọn ảnh đã nằm trong thư mục 5_/6_/7_ của level. Có thể bỏ qua, thêm ảnh sau bằng nút Thay ảnh trên thẻ món", PickNewItemArt, "li-action"));
        row3.Add(Text(hasPng ? Path.GetFileName(newPng) : "Chưa chọn ảnh", "li-muted"));
        if (hasPng) row3.Add(Btn("Bỏ ảnh", null, () => { newPng = null; RenderBody(); }, "li-action"));
        card.Add(row3);

        var acts = Div("li-wrap");
        acts.Add(Btn("Tạo món", null, CreateItemFromForm, "li-action li-action--primary"));
        acts.Add(Btn("Huỷ", null, () => { newItemOpen = false; newPng = null; RenderBody(); }, "li-action"));
        card.Add(acts);
        return card;
    }

    void PickNewItemArt()
    {
        if (details.ArtDir == null) { Notify("Level này chưa có thư mục art (L###_<stageId>)"); return; }
        string start = ArtOps.AbsPath(details.ArtDir + "/" + LevelDetails.ItemFolders[Mathf.Clamp(newFolder, 0, 2)]);
        string p = EditorUtility.OpenFilePanel("Chọn ảnh PNG cho món mới", start, "png");
        if (string.IsNullOrEmpty(p)) return;

        int folderIndex;
        if (!TryFindItemArt(p, out folderIndex)) { NotifyArtOutside(); return; }

        string id = Path.GetFileNameWithoutExtension(p);
        newPng = p;
        newFolder = folderIndex;
        newName = LevelOps.NameOf(id);
        var size = System.Text.RegularExpressions.Regex.Match(id, @"_(\d+)x(\d+)$");
        int w, h;
        if (size.Success && int.TryParse(size.Groups[1].Value, out w) && int.TryParse(size.Groups[2].Value, out h))
        {
            newW = Mathf.Clamp(w, 1, 8);
            newH = Mathf.Clamp(h, 1, 8);
        }
        // Ảnh đang được món khác dùng: gợi ý tên mới (name_2, name_3...) để chép ảnh ra món thứ hai
        if (draft != null && LevelOps.FindDef(draft.Model, LevelOps.MakeId(newName, newW, newH)) != null)
        {
            string baseName = newName;
            for (int n = 2; n < 100; n++)
            {
                newName = baseName + "_" + n;
                if (LevelOps.FindDef(draft.Model, LevelOps.MakeId(newName, newW, newH)) == null) break;
            }
        }
        RenderBody();
    }

    /// <summary>Ảnh có nằm ngay trong thư mục 5_/6_/7_ của level đang mở không (tool tìm ảnh món theo đúng chỗ đó).</summary>
    bool TryFindItemArt(string file, out int folderIndex)
    {
        folderIndex = -1;
        if (details.ArtDir == null || !File.Exists(file)) return false;
        string dir = Path.GetDirectoryName(Path.GetFullPath(file)).Replace('\\', '/');
        for (int i = 0; i < LevelDetails.ItemFolders.Length; i++)
        {
            string want = Path.GetFullPath(ArtOps.AbsPath(details.ArtDir + "/" + LevelDetails.ItemFolders[i])).Replace('\\', '/');
            if (!string.Equals(dir, want, StringComparison.OrdinalIgnoreCase)) continue;
            folderIndex = i;
            return true;
        }
        return false;
    }

    void NotifyArtOutside()
    {
        Notify("Ảnh phải nằm trong thư mục 5_/6_/7_ của " + details.ArtDir);
    }

    void CreateItemFromForm()
    {
        string name = (newName ?? "").Trim();
        int w = newW, h = newH;
        bool hasPng = !string.IsNullOrEmpty(newPng);
        // id luôn do người dùng đặt (tên + _WxH). Có ảnh mà id trùng tên file thì dùng thẳng file đó;
        // id khác tên file thì chép ảnh sang <id>.png cùng thư mục (game tìm ảnh theo <id>.png nên không cần đổi code game).
        string id = LevelOps.MakeId(name, w, h);
        if (!LevelOps.IsValidName(name)) { Notify("Tên chỉ gồm chữ không dấu, số, _ và -"); return; }
        if (LevelOps.FindDef(draft.Model, id) != null) { Notify("Đã có món " + id); return; }

        if (hasPng)
        {
            int folderIndex;
            if (!TryFindItemArt(newPng, out folderIndex)) { NotifyArtOutside(); return; }
            newFolder = folderIndex;
            string pngId = Path.GetFileNameWithoutExtension(newPng);
            string assetPath = details.ArtDir + "/" + LevelDetails.ItemFolders[folderIndex] + "/" + Path.GetFileName(newPng);
            if (id != pngId)
            {
                // Không để trùng tên ở bất kỳ thư mục 5_/6_/7_ nào (game tìm theo thứ tự 5 -> 6 -> 7, trùng sẽ lấy nhầm)
                foreach (var f in LevelDetails.ItemFolders)
                {
                    string clash = details.ArtDir + "/" + f + "/" + id + ".png";
                    if (File.Exists(ArtOps.AbsPath(clash))) { Notify("Đã có file ảnh " + clash + ", chọn tên khác"); return; }
                }
                string copyErr;
                if (!ArtOps.InstallNew(details.ArtDir, LevelDetails.ItemFolders[folderIndex], id, newPng, out copyErr)) { Notify("Không chép được ảnh: " + copyErr); return; }
            }
            else
            {
                AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
                if (AssetDatabase.LoadAssetAtPath<Sprite>(assetPath) == null) { Notify("Unity chưa nhận ảnh này là Sprite: " + assetPath); return; }
            }
        }
        bool toTray = newToTray && newFolder == 0;
        bool noRoom = false;
        Edit(() =>
        {
            var def = LevelOps.NewDef(name, w, h);
            def.id = id;
            draft.Model.defs = LevelOps.Append(draft.Model.defs, def);
            if (!toTray) return;
            int fx, fy;
            if (LevelOps.FindFreeSpot(draft.Model, id, LevelOps.Inventory, out fx, out fy)) LevelOps.AddBlock(draft.Model, id, LevelOps.Inventory, fx, fy);
            else noRoom = true;
        });
        if (noRoom) Notify("Khay hết chỗ cho " + id + ", tăng cỡ khay ở tab Lưới");
        newItemOpen = false;
        newName = "";
        newPng = null;
        RenderBody();
    }

    // ------------------------------------------------------------------ Thẻ món

    static string RoleLabel(ItemRole r)
    {
        return r == ItemRole.Initial ? "Ban đầu" : r == ItemRole.Intermediate ? "Trung gian" : "Hoàn thành";
    }

    static string RoleClass(ItemRole r)
    {
        return r == ItemRole.Initial ? "initial" : r == ItemRole.Intermediate ? "mid" : "final";
    }

    /// <summary>Kéo file PNG từ Explorer hoặc Project vào phần tử để thay ảnh món (chỉ khi đang ở chế độ sửa).</summary>
    void HookArtDrop(VisualElement target, ItemInfo it)
    {
        if (!(editMode && draft != null)) return;
        target.RegisterCallback<DragUpdatedEvent>(ev =>
        {
            if (DragAndDrop.paths != null && DragAndDrop.paths.Length > 0) DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
        });
        target.RegisterCallback<DragPerformEvent>(ev =>
        {
            DragAndDrop.AcceptDrag();
            string png = DroppedPng();
            if (png == null) { Notify("Chỉ nhận file PNG"); return; }
            ReplaceArt(it, png);
        });
    }

    /// <summary>Ô món nhỏ: chỉ hình, tên, cỡ. Mọi thông tin khác nằm ở tooltip và panel chi tiết khi bấm vào.</summary>
    VisualElement ItemTile(ItemInfo it)
    {
        string id = it.Def.id;
        var tile = Div("li-tile");
        tile.EnableInClassList("li-tile--sel", id == selectedItemId);
        tile.Add(Div("li-tile-role li-tile-role--" + RoleClass(it.Role)));

        var stage = Div("li-tile-stage");
        if (it.Sprite != null)
        {
            var img = new Image { sprite = it.Sprite, scaleMode = ScaleMode.ScaleToFit };
            img.AddToClassList("li-tile-img");
            img.pickingMode = PickingMode.Ignore;
            stage.Add(img);
        }
        else stage.Add(Text("Thiếu ảnh", "li-missing"));
        if (it.Count > 1) stage.Add(Text("×" + it.Count, "li-tile-badge"));
        if (it.Locked) stage.Add(Text("Khoá", "li-tile-flag"));
        else if (it.Def.trash) stage.Add(Text("Rác", "li-tile-flag"));
        tile.Add(stage);

        tile.Add(Text(LevelDetails.ShortName(id), "li-tile-name"));
        int cells = it.Cells != null ? it.Cells.Length : it.Def.width * it.Def.height;
        tile.Add(Text(cells != it.Def.width * it.Def.height ? $"{it.Def.width}x{it.Def.height} · {cells} ô" : $"{it.Def.width}x{it.Def.height}", "li-tile-sub"));

        tile.tooltip = $"{id}\n{RoleLabel(it.Role)} · {it.Def.width}x{it.Def.height} · chiếm {cells} ô"
            + $"\nNguyên liệu trong {it.RulesAsInput} công thức · ra từ {it.RulesAsOutput} công thức"
            + (it.Count > 0 ? $"\nCó sẵn lúc vào màn: {it.Count}" : "");
        tile.RegisterCallback<ClickEvent>(_ =>
        {
            selectedItemId = selectedItemId == id ? null : id;
            RenderBody();
        });
        HookArtDrop(tile, it);
        return tile;
    }

    /// <summary>Panel chi tiết của món đang chọn: ảnh lớn, id, vai trò, số liệu, nút thay ảnh và khung sửa.</summary>
    VisualElement ItemDetail(ItemInfo it)
    {
        var card = Div("li-card li-item-detail");
        var top = Div("li-item-detail-top");

        var stage = Div("li-item-stage");
        if (it.Sprite != null)
        {
            var img = new Image { sprite = it.Sprite, scaleMode = ScaleMode.ScaleToFit };
            img.AddToClassList("li-item-img");
            img.pickingMode = PickingMode.Ignore;
            stage.Add(img);
        }
        else stage.Add(Text("Thiếu ảnh", "li-missing"));
        if (editMode && draft != null) stage.tooltip = "Kéo file PNG vào đây để thay ảnh";
        HookArtDrop(stage, it);
        top.Add(stage);

        var info = Div("li-item-detail-info");
        var head = Div("li-item-detail-head");
        head.Add(Text(LevelDetails.ShortName(it.Def.id), "li-item-name"));
        head.Add(Div("li-spacer"));
        head.Add(Btn("Đóng", "Bỏ chọn món", () => { selectedItemId = null; RenderBody(); }, "li-action"));
        info.Add(head);
        var id = Text(it.Def.id, "li-muted");
        id.selection.isSelectable = true;
        info.Add(id);

        var chips = Div("li-wrap");
        chips.Add(Chip(RoleLabel(it.Role), "li-chip--" + RoleClass(it.Role)));
        if (it.Count > 1) chips.Add(Chip($"×{it.Count}", null));
        foreach (var u in it.Uses.Distinct()) chips.Add(Chip($"Dùng {u} lần", null));
        if (it.Locked) chips.Add(Chip("Khoá", "li-chip--danger"));
        if (it.Def.trash) chips.Add(Chip("Rác", "li-chip--danger"));
        if (!string.IsNullOrEmpty(it.Def.tag)) chips.Add(Chip($"tag: {it.Def.tag}", null));
        info.Add(chips);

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
        info.Add(spec);

        if (it.SpritePath != null)
        {
            string where = it.AllSpritePaths.Count > 1 ? $"{it.SpriteFolder} (+{it.AllSpritePaths.Count - 1} bản)" : it.SpriteFolder;
            info.Add(Text(where, "li-muted"));
            info.Add(Btn("Chọn ảnh trong Project", it.SpritePath, () => Ping(it.SpritePath), "li-action"));
        }
        top.Add(info);
        card.Add(top);

        if (editMode && draft != null)
        {
            var acts = Div("li-wrap");
            acts.Add(Btn("Thay ảnh...", "Chọn file PNG để thay (tự backup vào _art_backup)", () => PickAndReplaceArt(it), "li-action"));
            acts.Add(Btn("+ vào khay", "Thêm 1 bản vào chỗ trống đầu tiên của khay", () => AddToTray(it.Def.id), "li-action"));
            card.Add(acts);
            card.Add(ItemEditor(it));
        }
        return card;
    }

    // ------------------------------------------------------------------ Chọn món bằng danh sách có icon

    /// <summary>
    /// Ô chọn món thay cho dropdown: bấm mở danh sách món có icon + ô tìm. Tự cập nhật hình/tên khi chọn,
    /// rồi gọi onPick. icon = false thì chỉ hiện tên (dùng khi bên cạnh đã có hình lớn).
    /// </summary>
    VisualElement ItemPick(string current, Action<string> onPick, float width = 140f, bool icon = true)
    {
        var btn = Div("li-itempick");
        btn.style.width = width;
        var img = new Image { scaleMode = ScaleMode.ScaleToFit };
        img.AddToClassList("li-itempick-img");
        img.pickingMode = PickingMode.Ignore;
        var name = Text("", "li-itempick-name");
        if (icon) btn.Add(img);
        btn.Add(name);
        btn.Add(Text("▾", "li-itempick-caret"));

        string cur = current;
        Action show = () =>
        {
            ItemInfo it;
            details.ItemById.TryGetValue(cur ?? "", out it);
            img.sprite = it != null ? it.Sprite : null;
            name.text = string.IsNullOrEmpty(cur) ? "(chọn món)" : LevelDetails.ShortName(cur);
            btn.tooltip = cur;
        };
        show();
        btn.RegisterCallback<ClickEvent>(_ => OpenItemPicker(btn, cur, v => { cur = v; show(); onPick(v); }));
        return btn;
    }

    void OpenItemPicker(VisualElement anchor, string current, Action<string> onPick)
    {
        CloseItemPicker();
        var root = rootVisualElement;
        var ids = DefIds();

        var layer = Div("li-popup-layer");
        layer.RegisterCallback<PointerDownEvent>(e =>
        {
            if (e.target != layer) return;
            e.StopPropagation();
            CloseItemPicker();
        });

        var panel = Div("li-popup");
        panel.Add(Text("Chọn món", "li-card-title"));
        var search = new TextField { value = "" };
        search.AddToClassList("li-popup-search");
        panel.Add(search);

        var scroll = new ScrollView(ScrollViewMode.Vertical);
        scroll.AddToClassList("li-popup-list");
        scroll.contentContainer.style.flexDirection = FlexDirection.Row;
        scroll.contentContainer.style.flexWrap = Wrap.Wrap;
        var cells = new List<KeyValuePair<string, VisualElement>>();
        foreach (var defId in ids)
        {
            string pick = defId;
            var cell = Div("li-pal");
            cell.EnableInClassList("li-pal--on", pick == current);
            ItemInfo it;
            details.ItemById.TryGetValue(pick, out it);
            if (it != null && it.Sprite != null)
            {
                var img = new Image { sprite = it.Sprite, scaleMode = ScaleMode.ScaleToFit };
                img.AddToClassList("li-pal-img");
                img.pickingMode = PickingMode.Ignore;
                cell.Add(img);
            }
            else cell.Add(Text("?", "li-pal-img li-missing"));
            cell.Add(Text(LevelDetails.ShortName(pick), "li-pal-name"));
            cell.tooltip = pick;
            cell.RegisterCallback<ClickEvent>(_ =>
            {
                CloseItemPicker();
                onPick(pick);
            });
            scroll.Add(cell);
            cells.Add(new KeyValuePair<string, VisualElement>(pick, cell));
        }
        if (ids.Count == 0) scroll.Add(Text("Chưa có món nào, thêm món ở tab Món trước", "li-muted"));
        search.RegisterValueChangedCallback(ev =>
        {
            string q = (ev.newValue ?? "").Trim().ToLowerInvariant();
            foreach (var kv in cells)
                kv.Value.style.display = q.Length == 0 || kv.Key.ToLowerInvariant().Contains(q) ? DisplayStyle.Flex : DisplayStyle.None;
        });
        panel.Add(scroll);

        const float pw = 340f, ph = 330f;
        Vector2 a = root.WorldToLocal(anchor.worldBound.position);
        float left = Mathf.Clamp(a.x, 8f, Mathf.Max(8f, root.layout.width - pw - 8f));
        float top = a.y + anchor.worldBound.height + 4f;
        if (top + ph > root.layout.height) top = Mathf.Max(8f, a.y - ph - 4f);
        panel.style.left = left;
        panel.style.top = top;

        layer.Add(panel);
        root.Add(layer);
        itemPickerLayer = layer;
        search.schedule.Execute(() => search.Focus()).ExecuteLater(30);
    }

    void CloseItemPicker()
    {
        if (itemPickerLayer == null) return;
        itemPickerLayer.RemoveFromHierarchy();
        itemPickerLayer = null;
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

    // ------------------------------------------------------------------ Khung "Sửa món"

    VisualElement ItemEditor(ItemInfo it)
    {
        string id = it.Def.id;
        var fold = new Foldout { text = "Sửa món", value = openItems.Contains(id) };
        fold.AddToClassList("li-edit");
        fold.RegisterValueChangedCallback(ev =>
        {
            if (ev.target != fold) return;   // sự kiện của ô con nổi lên thì bỏ qua
            if (ev.newValue) openItems.Add(id); else openItems.Remove(id);
        });

        fold.Add(Labeled("id", StrF(id, v => RenameItem(id, (v ?? "").Trim()), 150f)));
        var size = Div("li-wrap");
        size.Add(Labeled("Rộng", IntF(it.Def.width, v => SetItemSize(id, v, it.Def.height), 40f)));
        size.Add(Labeled("Cao", IntF(it.Def.height, v => SetItemSize(id, it.Def.width, v), 40f)));
        fold.Add(size);

        string wantId = LevelOps.MakeId(LevelOps.NameOf(id), it.Def.width, it.Def.height);
        if (wantId != id)
            fold.Add(Btn("Đổi đuôi id thành _" + it.Def.width + "x" + it.Def.height, "Đổi " + id + " -> " + wantId + " (kéo theo tên file ảnh)", () => RenameItem(id, wantId), "li-action"));

        fold.Add(Text("Hình dạng (bấm ô để bỏ / thêm ô chiếm):", "li-muted"));
        fold.Add(ShapeEditor(it));

        var extra = Div("li-wrap");
        extra.Add(Labeled("Số lần dùng (0 = không giới hạn)", IntF(it.Def.usableTimes, v => EditField(() =>
        {
            var d = LevelOps.FindDef(draft.Model, id);
            if (d != null) d.usableTimes = Mathf.Max(0, v);
        }), 40f)));
        extra.Add(Labeled("tag", StrF(it.Def.tag, v => EditField(() =>
        {
            var d = LevelOps.FindDef(draft.Model, id);
            if (d != null) d.tag = string.IsNullOrWhiteSpace(v) ? null : v.Trim();
        }), 80f)));
        fold.Add(extra);
        fold.Add(Tog("Rác (phải kéo vào thùng rác)", it.Def.trash, v => Edit(() =>
        {
            var d = LevelOps.FindDef(draft.Model, id);
            if (d != null) d.trash = v;
        })));
        fold.Add(Tog("Khoá (món ra từ ghép vẫn khoá)", it.Def.locked, v => Edit(() =>
        {
            var d = LevelOps.FindDef(draft.Model, id);
            if (d != null) d.locked = v;
        })));

        AddTweakEditor(fold, it);

        fold.Add(Btn("Xoá món", "Xoá khai báo, và mọi chỗ dùng nó. File ảnh giữ nguyên.", () => DeleteItem(id), "li-action li-action--danger"));
        return fold;
    }

    VisualElement ShapeEditor(ItemInfo it)
    {
        string id = it.Def.id;
        const float s = 22f;
        var shape = Div("li-shape-edit");
        var on = new HashSet<Cell>(it.Cells);
        for (int y = it.Def.height - 1; y >= 0; y--)
        {
            var row = Div("li-shape-row");
            for (int x = 0; x < it.Def.width; x++)
            {
                int cx = x, cy = y;
                var b = new Button(() =>
                {
                    bool changed = false;
                    Edit(() =>
                    {
                        var d = LevelOps.FindDef(draft.Model, id);
                        if (d != null) changed = LevelOps.ToggleDefCell(d, cx, cy);
                    });
                    if (!changed) Notify("Món phải còn ít nhất 1 ô");
                });
                b.AddToClassList(on.Contains(new Cell(x, y)) ? "li-shape-btn--on" : "li-shape-btn--off");
                b.style.width = s;
                b.style.height = s;
                b.tooltip = $"({x},{y})";
                row.Add(b);
            }
            shape.Add(row);
        }
        return shape;
    }

    void AddTweakEditor(VisualElement fold, ItemInfo it)
    {
        var cfg = details.Config;
        if (cfg == null) { fold.Add(Text("Chưa có asset LevelItems của level này, chạy Build Game để chỉnh scale/offset.", "li-muted")); return; }
        var tw = it.Tweak;
        if (tw == null) { fold.Add(Text("Món chưa có trong asset LevelItems, chạy Build Game để thêm.", "li-muted")); return; }

        fold.Add(Text("Ảnh trong game (ghi thẳng vào asset LevelItems, không qua nút Lưu):", "li-muted"));
        Action<float, float, Vector2> apply = (sc, scY, off) =>
        {
            ArtOps.SetTweak(cfg, tw, sc, scY, off);
            Refresh();
            ScheduleBodyRender();
        };
        float curScale = tw.scale > 0f ? tw.scale : 1f;
        var r1 = Div("li-wrap");
        r1.Add(Labeled("Scale X", FloatF(curScale, v => apply(v, tw.scaleY, tw.offset))));
        r1.Add(Labeled("Scale Y (0 = bằng X)", FloatF(tw.scaleY, v => apply(tw.scale, v, tw.offset))));
        fold.Add(r1);
        var r2 = Div("li-wrap");
        r2.Add(Labeled("Offset X (ô)", FloatF(tw.offset.x, v => apply(tw.scale, tw.scaleY, new Vector2(v, tw.offset.y)))));
        r2.Add(Labeled("Offset Y (ô)", FloatF(tw.offset.y, v => apply(tw.scale, tw.scaleY, new Vector2(tw.offset.x, v)))));
        fold.Add(r2);
        fold.Add(Btn("Đặt lại scale/offset", null, () => apply(1f, 0f, Vector2.zero), "li-action"));
    }

    // ------------------------------------------------------------------ Thao tác

    void SetItemSize(string id, int w, int h)
    {
        w = Mathf.Clamp(w, 1, 8);
        h = Mathf.Clamp(h, 1, 8);
        EditField(() =>
        {
            var d = LevelOps.FindDef(draft.Model, id);
            if (d != null) LevelOps.SetDefSize(d, w, h);
        });
    }

    void AddToTray(string defId)
    {
        int fx, fy;
        if (!LevelOps.FindFreeSpot(draft.Model, defId, LevelOps.Inventory, out fx, out fy))
        {
            Notify("Khay hết chỗ cho " + defId + ", tăng cỡ khay ở tab Lưới");
            return;
        }
        Edit(() => LevelOps.AddBlock(draft.Model, defId, LevelOps.Inventory, fx, fy));
    }

    void RenameItem(string oldId, string newId)
    {
        if (newId == oldId) return;
        if (!LevelOps.IsValidName(newId)) { Notify("id chỉ gồm chữ không dấu, số, _ và -"); ScheduleBodyRender(); return; }
        if (LevelOps.FindDef(draft.Model, newId) != null) { Notify("Đã có món " + newId); ScheduleBodyRender(); return; }

        details.ItemById.TryGetValue(oldId, out var it);
        var sprites = it != null ? new List<string>(it.AllSpritePaths) : new List<string>();
        var usages = LevelOps.UsagesOf(draft.Model, oldId);
        string msg = $"Đổi id {oldId} -> {newId}.\nCập nhật {usages.Count} chỗ dùng (món đặt sẵn, công thức, lời giải)."
            + (sprites.Count > 0 ? $"\nĐổi tên {sprites.Count} file ảnh (đổi tên ảnh KHÔNG hoàn tác được bằng Undo)." : "");
        if (!EditorUtility.DisplayDialog("Đổi id món", msg, "Đổi", "Huỷ")) { ScheduleBodyRender(); return; }

        foreach (var p in sprites)
        {
            string err = ArtOps.RenameSprite(p, newId);
            if (err != null) { Notify("Không đổi tên được ảnh: " + err); ScheduleBodyRender(); return; }
        }
        ArtOps.RenameConfigItem(details.Config, oldId, newId);
        if (openItems.Remove(oldId)) openItems.Add(newId);
        if (selectedItemId == oldId) selectedItemId = newId;
        EditField(() => LevelOps.RenameDef(draft.Model, oldId, newId));
    }

    void DeleteItem(string id)
    {
        var usages = LevelOps.UsagesOf(draft.Model, id);
        string msg = usages.Count == 0
            ? $"Xoá món {id}?"
            : $"Món {id} đang được dùng ở:\n- " + string.Join("\n- ", usages.Take(8)) + (usages.Count > 8 ? "\n- ..." : "")
              + "\n\nXoá món sẽ xoá luôn các chỗ đó. Tiếp tục?";
        if (!EditorUtility.DisplayDialog("Xoá món", msg + "\n(File ảnh giữ nguyên.)", "Xoá", "Huỷ")) return;
        openItems.Remove(id);
        if (selectedItemId == id) selectedItemId = null;
        selectedBlock = -1;
        Edit(() => LevelOps.RemoveDefCascade(draft.Model, id));
    }

    void DeleteAllItems()
    {
        var m = draft.Model;
        string msg = $"Xoá hết {m.defs.Length} món của {selectedFile}?\nXoá theo: {m.blocks.Length} món đặt sẵn, {m.rules.Length} công thức, {m.solution.Length} bước lời giải."
            + "\n(File ảnh giữ nguyên. Undo được khi chưa rời level.)";
        if (!EditorUtility.DisplayDialog("Xoá hết món", msg, "Xoá hết", "Huỷ")) return;
        openItems.Clear();
        selectedItemId = null;
        selectedBlock = -1;
        paletteDef = null;
        Edit(() => LevelOps.ClearDefs(draft.Model));
    }

    // ------------------------------------------------------------------ Thay ảnh

    void PickAndReplaceArt(ItemInfo it)
    {
        string p = EditorUtility.OpenFilePanel("Chọn ảnh PNG cho " + it.Def.id, lastPngDir, "png");
        if (string.IsNullOrEmpty(p)) return;
        lastPngDir = Path.GetDirectoryName(p);
        ReplaceArt(it, p);
    }

    void ReplaceArt(ItemInfo it, string src)
    {
        int nw, nh;
        if (!ArtOps.TryReadPngSize(src, out nw, out nh)) { Notify("Không phải file PNG hợp lệ"); return; }
        string id = it.Def.id;

        // Món chưa có ảnh: cài mới vào thư mục hợp với vai trò
        if (it.AllSpritePaths.Count == 0)
        {
            string folder = LevelDetails.ItemFolders[it.Role == ItemRole.Initial ? 0 : it.Role == ItemRole.Intermediate ? 1 : 2];
            string err;
            if (!ArtOps.InstallNew(details.ArtDir, folder, id, src, out err)) { Notify(err); return; }
            AfterArtChange("Đã thêm ảnh cho " + id + " (" + folder + ")");
            return;
        }

        var paths = new List<string>(it.AllSpritePaths);
        var notes = new List<string>();
        int ow, oh;
        if (ArtOps.TryReadPngSize(ArtOps.AbsPath(paths[0]), out ow, out oh) && (ow != nw || oh != nh))
            notes.Add($"Khác kích thước: ảnh cũ {ow}x{oh}, ảnh mới {nw}x{nh}. Món có thể bị méo hoặc lệch ô.");
        float want = (float)it.Def.width / it.Def.height, got = (float)nw / nh;
        if (Mathf.Abs(want - got) / want > 0.1f)
            notes.Add($"Tỉ lệ ảnh {nw}:{nh} lệch tỉ lệ ô {it.Def.width}:{it.Def.height}.");
        if (notes.Count > 0 && !EditorUtility.DisplayDialog("Thay ảnh " + id, string.Join("\n", notes) + "\n\nVẫn thay?", "Thay", "Huỷ")) return;

        if (paths.Count > 1)
        {
            int c = EditorUtility.DisplayDialogComplex("Thay ảnh " + id,
                $"Món có {paths.Count} bản ảnh (thư mục 5_/6_/7_). Thay bản nào?", "Tất cả", "Huỷ", "Chỉ " + it.SpriteFolder);
            if (c == 1) return;
            if (c == 2) paths = new List<string> { it.SpritePath };
        }
        foreach (var p in paths)
        {
            string err;
            if (!ArtOps.Replace(p, src, out err)) { Notify(err); return; }
        }
        AfterArtChange($"Đã thay ảnh {id} ({paths.Count} file). Bản gốc nằm trong _art_backup.");
    }

    void AfterArtChange(string msg)
    {
        string built;
        if (!GameBuilder.BuildLevel(details.Entry.FileNumber, false, out built)) msg += " " + built;
        Refresh();
        RenderBody();
        Notify(msg);
    }
}
