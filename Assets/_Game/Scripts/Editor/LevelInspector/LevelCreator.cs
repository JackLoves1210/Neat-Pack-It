using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>Thông tin để tạo một level mới (lấy từ form "Tạo level mới" ở màn level dự kiến).</summary>
public class NewLevelSpec
{
    public int FileNumber;
    public string StageId = "";
    public string Name = "";
    public float Difficulty;
    public string ChapterId = "";
    public List<Vector2Int> Boards = new List<Vector2Int>();   // mỗi phần tử = một lưới chính (rộng, cao)
    public int TrayW = 4, TrayH = 4;                           // khay (inventory)
    public bool PlaceholderArt = true;                         // vẽ sẵn ảnh nền + khung tạm
    public bool BuildScene = true;                             // gọi GameBuilder.BuildLevel(..., rebuildScene: true)
}

public class NewLevelResult
{
    public bool Ok;
    public string Error;
    public string FileName;
    public readonly List<string> Log = new List<string>();
}

/// <summary>
/// Tạo level mới từ level dự kiến: file JSON (lưới + khay, chưa có món), thư mục art + ảnh nền/khung tạm,
/// dòng trong Design/chapters.json, asset LevelItems, rồi nhờ GameBuilder dựng LevelArt và scene.
/// Phần dựng model (NewModel, ParseGrids, Validate) không đụng Unity API nặng, dễ kiểm riêng.
/// </summary>
public static class LevelCreator
{
    /// <summary>Cỡ một ô (pixel) khi vẽ ảnh khung tạm. Chỉ là ảnh giữ chỗ, thay bằng ảnh thật sau.</summary>
    public const int CellPx = 128;
    const int FramePad = 28;
    const int BgW = 1080, BgH = 1920;

    // Thư mục con tạo sẵn. 5/6/7 là chỗ để tool thêm món; 3/4/4b/8 không phải level nào cũng có nên bỏ qua.
    static readonly string[] ArtFolders = { "1_nen", "2_khung_chua", "5_mon_ban_dau", "6_mon_trung_gian", "7_mon_hoan_thanh" };

    // ------------------------------------------------------------------ Phần thuần (không đụng đĩa)

    /// <summary>"4x2; 3x3" hoặc "4x2 + 3x3" -> danh sách lưới. false nếu không có cặp WxH nào hợp lệ.</summary>
    public static bool ParseGrids(string text, out List<Vector2Int> grids, out string error)
    {
        grids = new List<Vector2Int>();
        error = null;
        foreach (Match m in Regex.Matches(text ?? "", @"(\d+)\s*[xX×*]\s*(\d+)"))
        {
            int w = int.Parse(m.Groups[1].Value), h = int.Parse(m.Groups[2].Value);
            if (w < 1 || h < 1 || w > 12 || h > 12) { error = $"Lưới {w}x{h} ngoài khoảng 1..12"; return false; }
            grids.Add(new Vector2Int(w, h));
        }
        if (grids.Count == 0) { error = "Chưa có lưới nào. Nhập dạng 4x2 hoặc 4x2; 3x3."; return false; }
        if (grids.Count > 6) { error = "Tối đa 6 lưới."; return false; }
        return true;
    }

    public static string GridsText(IEnumerable<Vector2Int> grids)
    {
        return string.Join("; ", grids.Select(g => g.x + "x" + g.y).ToArray());
    }

    public static int NextFileNumber(IEnumerable<LevelEntry> catalog)
    {
        int max = 0;
        foreach (var e in catalog) if (e.FileNumber > max) max = e.FileNumber;
        return max + 1;
    }

    /// <summary>Model rỗng: các lưới chính (Grid_1, Grid_2...) rồi khay. Chưa có món, công thức, lời giải.</summary>
    public static LevelModel NewModel(NewLevelSpec s)
    {
        var m = new LevelModel
        {
            stageId = s.StageId,
            grids = new GridModel[0],
            defs = new BlockDefModel[0],
            blocks = new BlockModel[0],
            rules = new CombineRuleModel[0],
            solution = new string[0],
        };
        foreach (var b in s.Boards) LevelOps.AddGrid(m, b.x, b.y);
        m.grids = LevelOps.Append(m.grids, new GridModel
        {
            id = LevelOps.Inventory,
            width = Mathf.Max(1, s.TrayW),
            height = Mathf.Max(1, s.TrayH),
            inactive = new string[0],
        });
        return m;
    }

    /// <summary>Trả thông báo lỗi (tiếng Việt) hoặc null nếu hợp lệ.</summary>
    public static string Validate(NewLevelSpec s, List<LevelEntry> catalog)
    {
        if (s.FileNumber < 1 || s.FileNumber > 9999) return "Số file phải từ 1 đến 9999.";
        string file = FileNameOf(s.FileNumber);
        if (File.Exists(JsonPathOf(file))) return $"{file}.json đã tồn tại.";
        if (catalog.Any(e => !e.Planned && e.FileNumber == s.FileNumber)) return $"{file} đã có trong danh sách level.";
        if (!LevelOps.IsValidName(s.StageId)) return "stageId chỉ gồm chữ không dấu, số, _ và - (không khoảng trắng).";
        if (catalog.Any(e => !e.Planned && string.Equals(e.StageId, s.StageId, StringComparison.OrdinalIgnoreCase)))
            return $"stageId \"{s.StageId}\" đã dùng cho level khác.";
        if (s.Boards == null || s.Boards.Count == 0) return "Cần ít nhất một lưới.";
        if (s.TrayW < 1 || s.TrayH < 1 || s.TrayW > 12 || s.TrayH > 12) return "Khay phải từ 1x1 đến 12x12.";
        return null;
    }

    public static string FileNameOf(int number) { return "level_" + number.ToString("000"); }
    public static string JsonPathOf(string fileName) { return LevelCatalog.LevelDir + "/" + fileName + ".json"; }

    // ------------------------------------------------------------------ Tạo level

    /// <summary>
    /// Làm lần lượt: tính trước chỗ chèn chapters.json (lỗi thì dừng, chưa ghi gì) -> JSON -> art -> chapters.json
    /// -> import -> GameBuilder.BuildLevel -> asset LevelItems -> Sync Chapters. Lỗi ở các bước sau được ghi vào Log, không huỷ phần đã tạo.
    /// </summary>
    public static NewLevelResult Create(NewLevelSpec s, LevelEntry plan, List<LevelEntry> catalog)
    {
        var r = new NewLevelResult { FileName = FileNameOf(s.FileNumber) };
        string err = Validate(s, catalog);
        if (err != null) { r.Error = err; return r; }

        try
        {
            string file = r.FileName;
            string jsonPath = JsonPathOf(file);

            // 1. Chỗ chèn trong chapters.json: tính trước, chưa ghi.
            string chaptersText = null;
            if (plan != null && plan.Chapter > 0 && !string.IsNullOrEmpty(s.ChapterId))
            {
                var reals = catalog.Where(x => !x.Planned && x.Chapter == plan.Chapter && x.GameNumber > 0).OrderBy(x => x.GameNumber).ToList();
                var before = reals.LastOrDefault(x => x.Difficulty <= s.Difficulty);   // cùng quy tắc xếp chỗ với LoadPlanned
                string afterFile = before != null ? before.FileName : null;
                string beforeFile = before == null && reals.Count > 0 ? reals[0].FileName : null;
                string name = string.IsNullOrEmpty(s.Name) ? s.StageId : s.Name;
                if (!ChaptersEditor.PlanInsert(LevelCatalog.ChaptersPath, s.ChapterId, afterFile, beforeFile,
                        s.StageId, file, name, s.Difficulty, out chaptersText, out err))
                { r.Error = "Không chèn được vào chapters.json: " + err + "\nChưa tạo gì cả."; return r; }
            }
            else r.Log.Add("Level dự kiến không thuộc chương nào trong chapters.json: bỏ qua bước thêm vào chapters.json.");

            // 2. JSON level (kiểu mở rộng, giống phần lớn file hiện có)
            var model = NewModel(s);
            Directory.CreateDirectory(LevelCatalog.LevelDir);
            File.WriteAllText(jsonPath, LevelWriter.Write(model, LevelWriter.Default), new System.Text.UTF8Encoding(false));
            AssetDatabase.ImportAsset(jsonPath, ImportAssetOptions.ForceUpdate);
            r.Log.Add($"Tạo {jsonPath}: {s.Boards.Count} lưới ({GridsText(s.Boards)}) + khay {s.TrayW}x{s.TrayH}.");

            // 3. Thư mục art (+ ảnh tạm)
            string artDir = ArtDirFor(s, plan, catalog);
            foreach (var f in ArtFolders) Directory.CreateDirectory(ArtOps.AbsPath(artDir + "/" + f));
            r.Log.Add("Tạo thư mục art " + artDir + " (1_nen, 2_khung_chua, 5_, 6_, 7_).");
            if (s.PlaceholderArt) WritePlaceholderArt(artDir, s, r);

            // 4. chapters.json
            if (chaptersText != null)
            {
                File.WriteAllText(LevelCatalog.ChaptersPath, chaptersText, new System.Text.UTF8Encoding(false));
                r.Log.Add($"Thêm {file} vào Design/chapters.json (chương {s.ChapterId}).");
            }

            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            // 5. GameBuilder: nối LevelArt (+ dựng scene nếu được chọn)
            bool scene = s.BuildScene && !EditorApplication.isPlayingOrWillChangePlaymode;
            if (s.BuildScene && !scene) r.Log.Add("Đang Play: chưa dựng scene. Thoát Play rồi bấm Rebuild scene level này.");
            string built = null;
            try { GameBuilder.BuildLevel(s.FileNumber, scene, out built); }
            catch (Exception ex) { Debug.LogException(ex); built = "GameBuilder.BuildLevel lỗi: " + ex.Message; }
            if (!string.IsNullOrEmpty(built)) r.Log.Add(built);

            // 6. Asset LevelItems: BuildLevel thường đã tạo, thiếu thì tạo rỗng để các ô thời gian riêng / scale / offset dùng được
            string cfgPath = LevelDetails.ItemConfigDir + "/" + file + ".asset";
            if (AssetDatabase.LoadAssetAtPath<LevelItemConfigSO>(cfgPath) == null)
            {
                Directory.CreateDirectory(ArtOps.AbsPath(LevelDetails.ItemConfigDir));
                AssetDatabase.CreateAsset(ScriptableObject.CreateInstance<LevelItemConfigSO>(), cfgPath);
                AssetDatabase.SaveAssets();
                r.Log.Add("Tạo asset " + cfgPath + " (rỗng, món sẽ được nối khi Build Game).");
            }
            else r.Log.Add("Asset " + cfgPath + " đã có.");

            // 7. Đồng bộ chapters vào GameConfig (menu có sẵn trong project)
            if (chaptersText != null)
            {
                bool ok = EditorApplication.ExecuteMenuItem(GameInfo.MenuRoot + "/Sync Chapters");
                r.Log.Add(ok ? "Đã chạy MakeItFit > Sync Chapters." : "Không chạy được MakeItFit > Sync Chapters, hãy bấm tay.");
            }
            r.Ok = true;
        }
        catch (Exception ex)
        {
            Debug.LogException(ex);
            r.Error = ex.Message + "\n(Phần đã tạo trước đó vẫn còn trên đĩa, xem Console.)";
        }
        return r;
    }

    // ------------------------------------------------------------------ Art

    /// <summary>
    /// Thư mục art của level mới: cùng thư mục chủ đề (NN_Theme) với level thật khác trong chương; chưa có thì tạo NN_&lt;idChương&gt;.
    /// </summary>
    static string ArtDirFor(NewLevelSpec s, LevelEntry plan, List<LevelEntry> catalog)
    {
        string leaf = "L" + s.FileNumber.ToString("000") + "_" + s.StageId;
        string theme = null;
        if (plan != null && plan.Chapter > 0)
        {
            foreach (var e in catalog.Where(x => !x.Planned && x.Chapter == plan.Chapter).OrderBy(x => x.GameNumber))
            {
                string dir = LevelDetails.FindArtDir(e.FileNumber, e.StageId);
                if (dir == null) continue;
                theme = Path.GetDirectoryName(dir).Replace('\\', '/');
                break;
            }
        }
        if (theme == null)
        {
            string slug = Regex.Replace(string.IsNullOrEmpty(s.ChapterId) ? "new" : s.ChapterId, @"[^A-Za-z0-9_\-]", "");
            int n = plan != null && plan.Chapter > 0 ? plan.Chapter : 99;
            theme = LevelDetails.IngameArtDir + "/" + n.ToString("00") + "_" + slug;
        }
        // Thư mục art đã được làm sẵn cho level này (VD hoạ sĩ giao trước): dùng lại.
        var existing = LevelDetails.FindArtDir(s.FileNumber, s.StageId);
        return existing ?? theme + "/" + leaf;
    }

    static bool HasPng(string assetDir)
    {
        string abs = ArtOps.AbsPath(assetDir);
        return Directory.Exists(abs) && Directory.GetFiles(abs, "*.png").Length > 0;
    }

    /// <summary>Ảnh giữ chỗ: nền 1080x1920, khung cho từng lưới chính, khung_o (1 ô). Không đè ảnh đã có.</summary>
    static void WritePlaceholderArt(string artDir, NewLevelSpec s, NewLevelResult r)
    {
        var made = new List<string>();
        if (!HasPng(artDir + "/1_nen"))
        {
            WritePng(artDir + "/1_nen/nen.png", BackgroundTex());
            made.Add("nen.png");
        }
        if (!HasPng(artDir + "/2_khung_chua"))
        {
            for (int i = 0; i < s.Boards.Count; i++)
            {
                string name = i == 0 ? "khung.png" : "khung_" + (i + 1) + ".png";
                WritePng(artDir + "/2_khung_chua/" + name, FrameTex(s.Boards[i].x, s.Boards[i].y));
                made.Add(name);
            }
            WritePng(artDir + "/2_khung_chua/khung_o.png", CellTex());
            made.Add("khung_o.png");
        }
        r.Log.Add(made.Count > 0
            ? "Vẽ ảnh tạm: " + string.Join(", ", made.ToArray()) + " (cỡ ô " + CellPx + "px). Thay bằng ảnh thật khi có."
            : "Thư mục art đã có ảnh nền/khung, giữ nguyên.");
    }

    static void WritePng(string assetPath, Texture2D tex)
    {
        try
        {
            string abs = ArtOps.AbsPath(assetPath);
            Directory.CreateDirectory(Path.GetDirectoryName(abs));
            File.WriteAllBytes(abs, tex.EncodeToPNG());
        }
        finally { UnityEngine.Object.DestroyImmediate(tex); }
        AssetDatabase.ImportAsset(assetPath, ImportAssetOptions.ForceUpdate | ImportAssetOptions.ForceSynchronousImport);
    }

    static Texture2D ToTex(Color32[] px, int w, int h)
    {
        var t = new Texture2D(w, h, TextureFormat.RGBA32, false) { hideFlags = HideFlags.HideAndDontSave };
        t.SetPixels32(px);
        t.Apply();
        return t;
    }

    static Texture2D BackgroundTex()
    {
        var px = new Color32[BgW * BgH];
        for (int y = 0; y < BgH; y++)
        {
            float t = y / (float)(BgH - 1);   // y = 0 là đáy ảnh
            var c = new Color32((byte)Mathf.Lerp(236, 252, t), (byte)Mathf.Lerp(240, 236, t), (byte)Mathf.Lerp(255, 244, t), 255);
            for (int x = 0; x < BgW; x++) px[y * BgW + x] = c;
        }
        return ToTex(px, BgW, BgH);
    }

    static Texture2D FrameTex(int cols, int rows)
    {
        int w = cols * CellPx + FramePad * 2, h = rows * CellPx + FramePad * 2;
        var px = new Color32[w * h];   // mặc định trong suốt
        RoundRect(px, w, h, 0, 0, w, h, 40, new Color32(176, 128, 86, 255));          // viền
        RoundRect(px, w, h, 12, 12, w - 12, h - 12, 30, new Color32(255, 244, 226, 255)); // lòng khung
        for (int cy = 0; cy < rows; cy++)
            for (int cx = 0; cx < cols; cx++)
            {
                var c = (cx + cy) % 2 == 0 ? new Color32(246, 230, 204, 255) : new Color32(240, 220, 190, 255);
                FillRect(px, w, FramePad + cx * CellPx + 3, FramePad + cy * CellPx + 3, FramePad + (cx + 1) * CellPx - 3, FramePad + (cy + 1) * CellPx - 3, c);
            }
        return ToTex(px, w, h);
    }

    static Texture2D CellTex()
    {
        var px = new Color32[CellPx * CellPx];
        FillRect(px, CellPx, 0, 0, CellPx, CellPx, new Color32(176, 128, 86, 160));
        FillRect(px, CellPx, 4, 4, CellPx - 4, CellPx - 4, new Color32(255, 244, 226, 90));
        return ToTex(px, CellPx, CellPx);
    }

    static void FillRect(Color32[] px, int w, int x0, int y0, int x1, int y1, Color32 c)
    {
        for (int y = y0; y < y1; y++)
            for (int x = x0; x < x1; x++) px[y * w + x] = c;
    }

    static void RoundRect(Color32[] px, int w, int h, int x0, int y0, int x1, int y1, int radius, Color32 c)
    {
        for (int y = Mathf.Max(0, y0); y < Mathf.Min(h, y1); y++)
            for (int x = Mathf.Max(0, x0); x < Mathf.Min(w, x1); x++)
            {
                int dx = Mathf.Max(Mathf.Max(x0 + radius - x, 0), x - (x1 - 1 - radius));
                int dy = Mathf.Max(Mathf.Max(y0 + radius - y, 0), y - (y1 - 1 - radius));
                if (dx * dx + dy * dy <= radius * radius) px[y * w + x] = c;
            }
    }
}
