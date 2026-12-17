using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Tab Lời giải: xem, sửa từng bước, chạy Sim kiểm thắng, ghi lời giải của bot vào level.</summary>
public partial class LevelInspectorWindow
{
    SimJob simJob;
    IVisualElementScheduledItem simPoll;
    string simOutput, simError, simFor;
    bool simWin;

    // Form thêm bước
    int addKind;            // 0 ghép, 1 đặt, 2 bỏ rác
    string addA, addB, addGrid;
    int addX, addY;

    static readonly string[] KindLabels = { "Ghép (kéo A lên B)", "Đặt món lên lưới", "Bỏ rác" };

    void BuildSolution()
    {
        bool edit = editMode && draft != null;
        content.Add(AutoSolveCard());
        content.Add(SimCard());
        if (edit) content.Add(AddStepForm());

        if (details.Steps.Count == 0)
        {
            content.Add(Text("Level này chưa có lời giải trong JSON", "li-empty"));
            if (edit) content.Add(RawEditor());
            return;
        }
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

            if (edit)
            {
                int idx = i;
                row.Add(Div("li-spacer"));
                var acts = Div("li-wrap li-rowacts");
                var up = Btn("Lên", null, () => Edit(() => LevelOps.Move(draft.Model.solution, idx, -1)), "li-action");
                var down = Btn("Xuống", null, () => Edit(() => LevelOps.Move(draft.Model.solution, idx, 1)), "li-action");
                up.SetEnabled(idx > 0);
                down.SetEnabled(idx < draft.Model.solution.Length - 1);
                acts.Add(up);
                acts.Add(down);
                acts.Add(Btn("Xoá", null, () => Edit(() => draft.Model.solution = LevelOps.RemoveAt(draft.Model.solution, idx)), "li-action li-action--danger"));
                row.Add(acts);
            }
            content.Add(row);
        }
        if (edit) content.Add(RawEditor());
    }

    // ------------------------------------------------------------------ Sim

    VisualElement SimCard()
    {
        var card = Div("li-card li-sim");
        card.Add(Text("Kiểm thắng bằng bot (Sim)", "li-card-title"));
        bool busy = simJob != null && !simJob.Done;

        var acts = Div("li-wrap");
        var run = Btn("Chạy kiểm thắng", "dotnet run --project Sim -- <json>. Sim đọc file trên đĩa nên level phải được lưu.", () => StartSim("check"), "li-action li-action--primary");
        run.SetEnabled(!busy && draft != null);
        acts.Add(run);
        bool canBake = !busy && draft != null && simWin && simFor == selectedFile;
        var bake = Btn("Ghi lời giải của bot vào level", "Ghi Tools/solutions/sol_###.txt rồi chạy Sim --bake để cập nhật \"solution\" trong JSON", () => StartSim("bake"), "li-action");
        bake.SetEnabled(canBake);
        acts.Add(bake);
        card.Add(acts);

        if (busy) card.Add(Text("Đang chạy Sim... (lần đầu phải build Sim, có thể mất cả phút; khay lớn nên chạy Tools/simfast ngoài tool)", "li-muted"));
        else if (simFor == selectedFile && (simOutput != null || simError != null))
        {
            if (!string.IsNullOrEmpty(simError)) card.Add(new HelpBox(simError, HelpBoxMessageType.Error));
            if (!string.IsNullOrEmpty(simOutput))
            {
                card.Add(new HelpBox(simWin ? "Bot tìm được lời giải: THẮNG." : "Bot không tìm thấy lời giải (hoặc đây là kết quả ghi lời giải).",
                    simWin ? HelpBoxMessageType.Info : HelpBoxMessageType.Warning));
                var box = new TextField { multiline = true, isReadOnly = true, value = simOutput.TrimEnd() };
                box.AddToClassList("li-simout");
                card.Add(box);
            }
        }
        else card.Add(Text("Chưa chạy. Bot tự tìm lời giải ngắn nhất; thắng thì ghi vào level được.", "li-muted"));
        return card;
    }

    void StartSim(string kind)
    {
        if (draft == null || details == null) return;
        if (draft.Dirty)
        {
            if (!EditorUtility.DisplayDialog("Cần lưu trước", "Sim đọc file JSON trên đĩa. Lưu level rồi chạy?", "Lưu và chạy", "Huỷ")) return;
            if (!Save()) return;
        }
        string abs = ArtOps.ProjectRoot + "/" + details.Entry.JsonPath;

        if (kind == "bake")
        {
            if (!(simWin && simFor == selectedFile && !string.IsNullOrEmpty(simOutput))) { Notify("Chạy kiểm thắng trước, bot thắng rồi mới ghi được"); return; }
            string solDir = ArtOps.ProjectRoot + "/Tools/solutions";
            Directory.CreateDirectory(solDir);
            string solPath = solDir + "/sol_" + details.Entry.FileNumber.ToString("000") + ".txt";
            File.WriteAllText(solPath, simOutput.TrimEnd() + "\n", new UTF8Encoding(false));
        }

        simJob = SimRunner.Start(kind, selectedFile, (kind == "bake" ? "--bake " : "") + SimRunner.Quote(abs));
        simFor = selectedFile;
        simOutput = null;
        simError = null;
        simWin = false;
        RenderBody();

        if (simPoll != null) simPoll.Pause();
        simPoll = rootVisualElement.schedule.Execute(PollSim).Every(300);
    }

    void PollSim()
    {
        var job = simJob;
        if (job == null || !job.Done || job.Handled) return;
        job.Handled = true;
        if (simPoll != null) simPoll.Pause();
        if (job.File != selectedFile) return;   // đã chuyển level, bỏ kết quả

        simFor = job.File;
        simOutput = job.Output;
        simError = job.Error;
        simWin = job.Kind == "check" && job.Win;

        if (job.Kind == "bake" && draft != null)
        {
            // Sim đã ghi "solution" vào file: nạp lại bản nháp từ đĩa (đã lưu trước đó nên không mất gì)
            try { draft.Revert(); }
            catch (Exception ex) { Debug.LogException(ex); }
            AssetDatabase.ImportAsset(details.Entry.JsonPath, ImportAssetOptions.ForceUpdate);
            banner = "Đã ghi lời giải của bot vào " + selectedFile + " và Tools/solutions/sol_" + details.Entry.FileNumber.ToString("000") + ".txt";
            bannerGrid = false;
        }
        Refresh();
        UpdateChrome();
        RenderBody();
    }

    // ------------------------------------------------------------------ Sửa bước

    VisualElement AddStepForm()
    {
        var m = draft.Model;
        var ids = DefIds();
        var gridIds = m.grids.Select(g => g.id).ToList();
        if (ids.Count == 0) return Text("Chưa có món để tạo bước lời giải.", "li-muted");
        if (addA == null || !ids.Contains(addA)) addA = ids[0];
        if (addB == null || !ids.Contains(addB)) addB = ids[ids.Count > 1 ? 1 : 0];
        if (addGrid == null || !gridIds.Contains(addGrid)) addGrid = gridIds.FirstOrDefault(g => g != LevelOps.Inventory) ?? (gridIds.Count > 0 ? gridIds[0] : "");

        var card = Div("li-card li-addstep");
        card.Add(Text("Thêm bước vào cuối lời giải", "li-card-title"));
        var row = Div("li-wrap");

        var kind = new DropdownField(new List<string>(KindLabels), Mathf.Clamp(addKind, 0, 2));
        kind.style.width = 170;
        kind.RegisterValueChangedCallback(_ => { addKind = kind.index; RenderBody(); });
        row.Add(Labeled("Loại", kind));

        row.Add(Labeled(addKind == 0 ? "A (kéo)" : "Món", ItemPick(addA, v => addA = v, 150f)));
        if (addKind == 0) row.Add(Labeled("B (đứng yên)", ItemPick(addB, v => addB = v, 150f)));
        if (addKind == 1)
        {
            row.Add(Labeled("Lưới", Dd(gridIds, addGrid, v => addGrid = v, 100f)));
            row.Add(Labeled("x", IntF(addX, v => addX = v, 40f)));
            row.Add(Labeled("y", IntF(addY, v => addY = v, 40f)));
        }
        card.Add(row);
        card.Add(Btn("Thêm bước", null, () =>
        {
            string step = addKind == 0 ? LevelOps.MakeCombine(addA, addB)
                : addKind == 1 ? LevelOps.MakePlace(addA, addGrid, addX, addY)
                : LevelOps.MakeDiscard(addA);
            Edit(() => draft.Model.solution = LevelOps.Append(draft.Model.solution, step));
        }, "li-action li-action--primary"));
        return card;
    }

    VisualElement RawEditor()
    {
        var fold = new Foldout { text = "Sửa dạng chữ (mỗi dòng một bước)", value = false };
        fold.AddToClassList("li-edit");
        var box = new TextField { multiline = true, value = string.Join("\n", draft.Model.solution) };
        box.AddToClassList("li-simout");
        fold.Add(box);
        fold.Add(Text("Định dạng: combine:A>B   place:A@lưới:x,y   discard:A", "li-muted"));
        fold.Add(Btn("Áp dụng", "Thay toàn bộ lời giải bằng các dòng ở trên", () =>
        {
            var lines = box.value.Split('\n').Select(l => l.Trim()).Where(l => l.Length > 0).ToArray();
            Edit(() => draft.Model.solution = lines);
        }, "li-action"));
        return fold;
    }
}
