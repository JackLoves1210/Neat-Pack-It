using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

/// <summary>
/// Màn level dự kiến: nút "Tạo level mới" + form. Tạo JSON (lưới + khay), thư mục art + ảnh nền/khung tạm,
/// dòng chapters.json, asset LevelItems, rồi dựng LevelArt/scene. Logic nằm ở LevelCreator.cs.
/// </summary>
public partial class LevelInspectorWindow
{
    bool newLvOpen;
    int newLvFile, newLvTrayW = 4, newLvTrayH = 4;
    string newLvStage, newLvName, newLvGrids;
    float newLvDiff;
    bool newLvArt = true, newLvScene = true;

    /// <summary>Mở form, điền sẵn từ level dự kiến (khung chứa "4x2" trong plan thành lưới 4x2).</summary>
    void OpenNewLevelForm(LevelEntry e)
    {
        var p = e.Plan;
        newLvFile = e.FileNumber > 0 && !catalog.Any(x => !x.Planned && x.FileNumber == e.FileNumber)
            ? e.FileNumber : LevelCreator.NextFileNumber(catalog);
        newLvStage = e.StageId ?? "";
        newLvName = e.Name ?? "";
        newLvDiff = e.Difficulty;
        List<Vector2Int> boards;
        string err;
        newLvGrids = LevelCreator.ParseGrids(p != null ? p.frame : "", out boards, out err) ? LevelCreator.GridsText(boards) : "3x3";
        newLvOpen = true;
        RenderBody();
    }

    VisualElement NewLevelForm(LevelEntry e)
    {
        var card = Div("li-card li-newlevel");
        card.Add(Text("Tạo level mới từ plan", "li-card-title"));
        card.Add(Text("Điền sẵn từ plan, sửa được. Lưới đọc từ ô \"Khung chứa\" của plan (VD 4x2); sai thì sửa lại ở đây.", "li-muted"));

        var row1 = Div("li-wrap");
        row1.Add(Labeled("Số file", IntF(newLvFile, v => newLvFile = v, 60f)));
        row1.Add(Labeled("stageId", StrF(newLvStage, v => newLvStage = v.Trim(), 150f)));
        row1.Add(Labeled("Tên level", StrF(newLvName, v => newLvName = v, 190f)));
        row1.Add(Labeled("Độ khó", FloatF(newLvDiff, v => newLvDiff = v, 56f)));
        card.Add(row1);

        var row2 = Div("li-wrap");
        row2.Add(Labeled("Lưới chính (VD 4x2; 3x3)", StrF(newLvGrids, v => newLvGrids = v, 180f)));
        row2.Add(Labeled("Khay rộng", IntF(newLvTrayW, v => newLvTrayW = Mathf.Clamp(v, 1, 12), 40f)));
        row2.Add(Labeled("Khay cao", IntF(newLvTrayH, v => newLvTrayH = Mathf.Clamp(v, 1, 12), 40f)));
        card.Add(row2);

        var row3 = Div("li-wrap");
        row3.Add(Tog("Vẽ sẵn ảnh nền + khung tạm", newLvArt, v => newLvArt = v));
        row3.Add(Tog("Dựng luôn scene level", newLvScene, v => newLvScene = v));
        card.Add(row3);

        card.Add(Text("Sẽ tạo: level_###.json (lưới + khay, chưa có món), thư mục art L###_stageId, dòng trong chapters.json, asset LevelItems, LevelArt" +
                      (newLvScene ? " + scene" : "") + ". Món, công thức, lời giải thêm sau trong tool (bật Chế độ sửa).", "li-muted"));

        var acts = Div("li-wrap");
        acts.Add(Btn("Tạo level", "Tạo file và asset như mô tả ở trên", () => CreateNewLevel(e), "li-action li-action--primary"));
        acts.Add(Btn("Huỷ", null, () => { newLvOpen = false; RenderBody(); }, "li-action"));
        card.Add(acts);
        return card;
    }

    void CreateNewLevel(LevelEntry e)
    {
        List<Vector2Int> boards;
        string err;
        if (!LevelCreator.ParseGrids(newLvGrids, out boards, out err)) { EditorUtility.DisplayDialog("Lưới chưa đúng", err, "OK"); return; }
        var spec = new NewLevelSpec
        {
            FileNumber = newLvFile,
            StageId = (newLvStage ?? "").Trim(),
            Name = (newLvName ?? "").Trim(),
            Difficulty = newLvDiff,
            ChapterId = e.Plan != null ? e.Plan.chapter : "",
            Boards = boards,
            TrayW = newLvTrayW,
            TrayH = newLvTrayH,
            PlaceholderArt = newLvArt,
            BuildScene = newLvScene,
        };
        err = LevelCreator.Validate(spec, catalog);
        if (err != null) { EditorUtility.DisplayDialog("Chưa tạo được", err, "OK"); return; }

        string file = LevelCreator.FileNameOf(spec.FileNumber);
        if (!EditorUtility.DisplayDialog("Tạo level mới",
                $"{file}  ·  {spec.StageId}\nLưới: {LevelCreator.GridsText(boards)}, khay {spec.TrayW}x{spec.TrayH}\n" +
                (spec.BuildScene ? "Dựng cả scene (scene đang mở có thay đổi sẽ hỏi lưu).\n" : "") + "\nTạo?", "Tạo", "Huỷ")) return;
        if (spec.BuildScene && !EditorApplication.isPlayingOrWillChangePlaymode && !UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var r = LevelCreator.Create(spec, e, catalog);
        if (!r.Ok)
        {
            EditorUtility.DisplayDialog("Không tạo được", r.Error, "OK");
            Reload();
            return;
        }

        newLvOpen = false;
        selectedFile = r.FileName;
        editMode = true;   // vào luôn chế độ sửa để thêm món
        tab = 0;
        Reload();
        var todo = new List<string>(r.Log);
        todo.Add("Việc tiếp: tab Món > + Món mới (đặt ảnh vào 5_/6_/7_ trước), tab Công thức, tab Lời giải, rồi Lưu và Chạy kiểm thắng.");
        todo.Add("Thay ảnh nền/khung tạm bằng ảnh thật nếu đã vẽ tạm. Bố cục khung trong scene đang ước lượng, chỉnh bằng LayoutOverride nếu cần.");
        banner = "Đã tạo " + r.FileName + "\n- " + string.Join("\n- ", todo.ToArray());
        bannerGrid = false;
        RenderBody();
    }
}
