using System;
using System.Linq;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>Tab Lời giải: nút "Tự giải" chạy LevelAutoSolver ở thread nền trên bản nháp (không cần Lưu trước).</summary>
public partial class LevelInspectorWindow
{
    class AutoJob
    {
        public string File, Snapshot, Error;
        public float Limit;
        public DateTime Started = DateTime.Now;
        public volatile bool Cancel, Done;
        public AutoSolveResult Result;
    }

    [SerializeField] float solveSeconds = 10f;
    AutoJob autoJob;
    IVisualElementScheduledItem autoPoll;
    Label autoProgress;

    void CancelAutoSolve()
    {
        if (autoJob != null) autoJob.Cancel = true;
    }

    void StartAutoSolve()
    {
        if (draft == null) return;
        if (issues.Any(i => i.Error)) { Notify("Sửa hết lỗi đỏ trước rồi mới tự giải được"); return; }

        var job = new AutoJob { File = selectedFile, Snapshot = draft.Snapshot(), Limit = solveSeconds };
        var rules = new PuzzleRules();
        // Dựng từ bản sao của bản nháp, để sửa tiếp trong lúc đang giải không đụng dữ liệu của thread nền.
        try { rules.Reset(JsonUtility.FromJson<LevelModel>(job.Snapshot)); }
        catch (Exception ex) { Debug.LogException(ex); Notify("Data level lỗi: " + ex.Message); return; }

        CancelAutoSolve();
        autoJob = job;
        Task.Run(() =>
        {
            try { job.Result = LevelAutoSolver.Solve(rules, job.Limit, () => job.Cancel); }
            catch (Exception ex) { job.Error = ex.Message; }
            job.Done = true;
        });

        if (autoPoll != null) autoPoll.Pause();
        autoPoll = rootVisualElement.schedule.Execute(PollAutoSolve).Every(200);
        RenderBody();
    }

    void PollAutoSolve()
    {
        var job = autoJob;
        if (job == null) { autoPoll.Pause(); return; }
        if (!job.Done)
        {
            if (autoProgress != null) autoProgress.text = $"Đang giải... {(DateTime.Now - job.Started).TotalSeconds:0.0}s / {job.Limit:0}s";
            return;
        }
        autoPoll.Pause();
        RenderBody();
    }

    VisualElement AutoSolveCard()
    {
        var card = Div("li-card li-sim");
        card.Add(Text("Tự giải (nhanh, chạy ngay trong tool)", "li-card-title"));
        var job = autoJob != null && autoJob.File == selectedFile ? autoJob : null;
        bool busy = job != null && !job.Done;
        autoProgress = null;

        var acts = Div("li-wrap");
        var run = Btn("Tự giải", "Tự ghép theo công thức rồi xếp lên bảng tới khi thắng. Chạy trên bản đang sửa.", StartAutoSolve, "li-action li-action--primary");
        run.SetEnabled(!busy && draft != null);
        acts.Add(run);
        if (busy) acts.Add(Btn("Dừng", null, CancelAutoSolve, "li-action li-action--danger"));
        acts.Add(Labeled("Giới hạn (giây)", FloatF(solveSeconds, v => { solveSeconds = Mathf.Clamp(v, 1f, 600f); SaveSettings(); ScheduleBodyRender(); })));
        card.Add(acts);

        if (job == null)
        {
            card.Add(Text("Chưa chạy.", "li-muted"));
            return card;
        }
        if (busy)
        {
            autoProgress = Text("Đang giải...", "li-muted");
            card.Add(autoProgress);
            return card;
        }
        if (job.Error != null)
        {
            card.Add(new HelpBox("Solver lỗi: " + job.Error, HelpBoxMessageType.Error));
            return card;
        }

        var r = job.Result;
        bool stale = draft == null || draft.Snapshot() != job.Snapshot;
        if (stale) card.Add(new HelpBox("Level đã đổi sau lần giải này, bấm Tự giải lại.", HelpBoxMessageType.Warning));
        switch (r.Status)
        {
            case AutoSolveStatus.Solved:
                card.Add(new HelpBox($"THẮNG ĐƯỢC: tìm ra sau {r.Seconds:0.00}s ({r.Steps.Count} bước).", HelpBoxMessageType.Info));
                if (!r.Replayable)
                    card.Add(new HelpBox("Game không đi lại được theo đúng chuỗi bước này (thường do nhiều món cùng id), nên không dùng làm lời giải gợi ý được.", HelpBoxMessageType.Warning));
                var box = new TextField { multiline = true, isReadOnly = true, value = string.Join("\n", r.Steps) };
                box.AddToClassList("li-simout");
                card.Add(box);
                if (editMode)
                {
                    var use = Btn("Dùng làm lời giải của level", "Thay \"solution\" trong bản nháp, bấm Lưu để ghi file", () => Edit(() => draft.Model.solution = r.Steps.ToArray()), "li-action");
                    use.SetEnabled(!stale && r.Replayable);
                    card.Add(use);
                }
                break;
            case AutoSolveStatus.Timeout:
                card.Add(new HelpBox($"NGUY CƠ STUCK: hết {job.Limit:0}s mà chưa tìm ra cách thắng (đã thử {r.States} trạng thái). Chưa chắc là không thắng được, có thể tăng giới hạn rồi chạy lại.", HelpBoxMessageType.Warning));
                break;
            case AutoSolveStatus.NoSolution:
                card.Add(new HelpBox($"KHÔNG THẮNG ĐƯỢC: đã thử hết cách ghép và xếp ({r.States} trạng thái) mà không có cách nào dọn sạch khay.", HelpBoxMessageType.Error));
                break;
            default:
                card.Add(Text("Đã dừng.", "li-muted"));
                break;
        }
        return card;
    }
}
