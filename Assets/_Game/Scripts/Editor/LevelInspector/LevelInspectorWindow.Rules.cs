using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Tab Công thức: xem, và (chế độ sửa) thêm / sửa / xoá / đổi thứ tự công thức ghép.</summary>
public partial class LevelInspectorWindow
{
    void BuildRules()
    {
        bool edit = editMode && draft != null;
        var rules = details.Model.rules;

        if (edit)
        {
            var bar = Div("li-wrap");
            bar.Add(Btn("+ Công thức", "Thêm công thức mới (chọn món ở từng ô)", AddRule, "li-action li-action--primary"));
            bar.Add(Btn("Copy công thức (text)", "Chép toàn bộ công thức dạng chữ để dán vào Design/merge_book.md", () =>
            {
                GUIUtility.systemCopyBuffer = string.Join("\n", draft.Model.rules.Select(LevelOps.FormulaText).ToArray());
                Notify("Đã copy " + draft.Model.rules.Length + " công thức");
            }, "li-action"));
            var clear = Btn("Xoá hết công thức", "Xoá mọi công thức và lời giải của level này (món giữ nguyên)", DeleteAllRules, "li-action li-action--danger");
            clear.SetEnabled(rules.Length > 0);
            bar.Add(clear);
            content.Add(bar);
            content.Add(Text("Thứ tự công thức có nghĩa khi nhiều công thức cùng cặp nguyên liệu (công cụ dùng N lần): chỉ đổi thứ tự khi có chủ đích.", "li-muted"));
        }

        if (rules.Length == 0) { content.Add(Text("Level này không có công thức ghép", "li-empty")); return; }
        for (int i = 0; i < rules.Length; i++)
        {
            if (edit) { content.Add(RuleEditRow(i)); continue; }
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

    void DeleteAllRules()
    {
        var m = draft.Model;
        string msg = $"Xoá hết {m.rules.Length} công thức của {selectedFile}?\nXoá theo {m.solution.Length} bước lời giải. Món giữ nguyên.";
        if (!UnityEditor.EditorUtility.DisplayDialog("Xoá hết công thức", msg, "Xoá hết", "Huỷ")) return;
        Edit(() => LevelOps.ClearRules(draft.Model));
    }

    List<string> DefIds()
    {
        return draft.Model.defs.Where(d => !string.IsNullOrEmpty(d.id)).Select(d => d.id).ToList();
    }

    void AddRule()
    {
        var ids = DefIds();
        if (ids.Count == 0) { Notify("Chưa có món nào, thêm món ở tab Món trước"); return; }
        string a = ids[0], b = ids.Count > 1 ? ids[1] : ids[0];
        Edit(() => draft.Model.rules = LevelOps.Append(draft.Model.rules, LevelOps.NewRule(a, b)));
    }

    /// <summary>Một ô chọn món: hình + nút mở danh sách món có icon.</summary>
    VisualElement PickerCell(string current, Action<string> onPick)
    {
        var col = Div("li-picker");
        col.Add(Thumb(current));
        col.Add(ItemPick(current, onPick, 112f, false));
        return col;
    }

    VisualElement RuleEditRow(int i)
    {
        var r = draft.Model.rules[i];
        var row = Div("li-card li-formula");
        row.Add(Text($"#{i + 1}", "li-formula-index"));

        var inputs = LevelOps.Strs(r.inputs);
        string in0 = inputs.Length > 0 ? inputs[0] : "";
        string in1 = inputs.Length > 1 ? inputs[1] : "";
        row.Add(PickerCell(in0, v => SetRuleInput(i, 0, v)));
        row.Add(Btn(r.isBidirectional ? "↔" : "→",
            r.isBidirectional ? "Hai chiều: kéo món nào lên món nào cũng được. Bấm để đổi sang một chiều." : "Một chiều: chỉ kéo món trái lên món phải. Bấm để đổi sang hai chiều.",
            () => Edit(() => draft.Model.rules[i].isBidirectional = !draft.Model.rules[i].isBidirectional),
            "li-action li-arrow"));
        row.Add(PickerCell(in1, v => SetRuleInput(i, 1, v)));
        row.Add(Text("=", "li-op"));

        var outputs = LevelOps.Strs(r.outputs);
        if (outputs.Length == 0) row.Add(Text("(không ra món)", "li-muted"));
        for (int k = 0; k < outputs.Length; k++)
        {
            int kk = k;
            if (k > 0) row.Add(Text("+", "li-op"));
            var cell = PickerCell(outputs[k], v => SetRuleOutput(i, kk, v));
            cell.Add(Btn("Bỏ món này", "Bỏ món ra này khỏi công thức", () => Edit(() =>
                draft.Model.rules[i].outputs = LevelOps.RemoveAt(draft.Model.rules[i].outputs, kk)), "li-action"));
            row.Add(cell);
        }
        row.Add(Btn("+ món ra", "Thêm một món ra (ghép ra nhiều món)", () =>
        {
            var ids = DefIds();
            if (ids.Count == 0) return;
            string first = ids[0];
            Edit(() => draft.Model.rules[i].outputs = LevelOps.Append(draft.Model.rules[i].outputs, first));
        }, "li-action"));

        row.Add(Div("li-spacer"));
        var acts = Div("li-wrap li-rowacts");
        var up = Btn("Lên", "Đổi chỗ với công thức trên", () => Edit(() => LevelOps.Move(draft.Model.rules, i, -1)), "li-action");
        var down = Btn("Xuống", "Đổi chỗ với công thức dưới", () => Edit(() => LevelOps.Move(draft.Model.rules, i, 1)), "li-action");
        up.SetEnabled(i > 0);
        down.SetEnabled(i < draft.Model.rules.Length - 1);
        acts.Add(up);
        acts.Add(down);
        acts.Add(Btn("Nhân đôi", null, () => Edit(() =>
            draft.Model.rules = LevelOps.InsertAt(draft.Model.rules, i + 1, LevelOps.CloneRule(draft.Model.rules[i]))), "li-action"));
        acts.Add(Btn("Xoá", null, () => Edit(() => draft.Model.rules = LevelOps.RemoveAt(draft.Model.rules, i)), "li-action li-action--danger"));
        row.Add(acts);
        return row;
    }

    void SetRuleInput(int i, int k, string v)
    {
        Edit(() =>
        {
            var r = draft.Model.rules[i];
            var ins = LevelOps.Strs(r.inputs).ToList();
            while (ins.Count <= k) ins.Add(v);
            ins[k] = v;
            r.inputs = ins.ToArray();
        });
    }

    void SetRuleOutput(int i, int k, string v)
    {
        Edit(() =>
        {
            var r = draft.Model.rules[i];
            if (r.outputs != null && k < r.outputs.Length) r.outputs[k] = v;
        });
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
}
