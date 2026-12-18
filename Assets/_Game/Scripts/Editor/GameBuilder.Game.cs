using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builder — phần RIÊNG của Make It Fit:
///   LoadGameArt        : nạp sprite art thật (Assets/_Game/Art/UI/...) vào ctx; thiếu file -> placeholder + cảnh báo.
///   ConfigureGameConfig: đồng bộ danh sách level (JSON) + LevelInfo từ Design/merge_book.md.
///   CreatePoolPrefabs  : object spawn nhiều lần -> prefab ở Prefabs/Pool.
///   BuildWorld         : nền bàn gỗ trong scene GamePlay.
/// Prefab UI (Home, HUD, popup) ở GameBuilder.UI.cs.
/// </summary>
public static partial class GameBuilder
{
    const string MergeBookPath = "Design/merge_book.md";

    partial class Ctx
    {
        public Material outlineFont;

        // Nền + logo + loading
        public Sprite homeBg, loadingBg, logo, loadingBarBg, loadingBarFill;

        // Home
        public Sprite cardFrame, chapterRibbon, thumbDefault;
        public Material grayMaterial;

        // Sao (tim)
        public Sprite heartOn, heartOff;

        // Popup
        public Sprite btnGreen, btnClose;
    }

    static Sprite UI(Ctx ctx, string relativePath) => Art("UI/" + relativePath, ctx.uiSliced);

    static void LoadGameArt(Ctx ctx)
    {
        ctx.outlineFont = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");

        ctx.homeBg = UI(ctx, "00_Khoi_dong_Loading/4_nen/ui_BG.png");
        ctx.loadingBg = UI(ctx, "00_Khoi_dong_Loading/4_nen/ui_loading_background.png");
        ctx.logo = UI(ctx, "00_Khoi_dong_Loading/5_chu_logo/ui_logo.png");
        ctx.loadingBarBg = UI(ctx, "00_Khoi_dong_Loading/6_hieu_ung/ui_loadingbar_1.png");
        ctx.loadingBarFill = UI(ctx, "00_Khoi_dong_Loading/6_hieu_ung/ui_loadingbar_2.png");

        // Home 6 thẻ / chapter (khung polaroid + ảnh level phía sau ô ảnh)
        ctx.cardFrame = UI(ctx, "10_Trang_chu_Home/6_home6/card_frame.png");
        ctx.chapterRibbon = UI(ctx, "10_Trang_chu_Home/6_home6/ribbon.png");
        ctx.thumbDefault = UI(ctx, "10_Trang_chu_Home/7_thumb/thumb_default.png");
        ctx.grayMaterial = GrayMaterial();

        ctx.heartOn = UI(ctx, "08_Thang_Win/2_icon/ic_heart.png");
        ctx.heartOff = UI(ctx, "08_Thang_Win/2_icon/ic_heart_grey.png");

        ctx.btnGreen = UI(ctx, "03_Popup_chung/1_nut/btn_ok.png");

        ctx.btnClose = UI(ctx, "01_Cai_dat_Setting/1_nut/btn_x.png");

    }

    const string ThumbDir = "10_Trang_chu_Home/7_thumb";
    const string GrayMaterialPath = GameRoot + "/Materials/UIGrayscale.mat";

    /// <summary>Vật liệu xám cho ảnh level đang khoá (shader NeatPack/UIGrayscale); tạo asset nếu chưa có.</summary>
    static Material GrayMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(GrayMaterialPath);
        if (mat != null) return mat;
        var shader = Shader.Find("NeatPack/UIGrayscale");
        if (shader == null)
        {
            Debug.LogWarning($"[{GameInfo.Name}] Chưa có shader NeatPack/UIGrayscale — ảnh level khoá sẽ không xám.");
            return null;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(GrayMaterialPath));
        mat = new Material(shader);
        AssetDatabase.CreateAsset(mat, GrayMaterialPath);
        return mat;
    }

    static void ConfigureGameConfig(Ctx ctx)
    {
        var cfg = ctx.gameConfig;
        cfg.levelInfos = SyncLevelInfos(cfg.levelInfos);
        SyncLevels(cfg);   // GameBuilder.Levels.cs: JSON + LevelArt theo số level
        cfg.levelsPerChapter = HomeCardsPerPage;
        SyncChapters(cfg);
        cfg.levelThumbs = new Sprite[cfg.levels.Length];
        for (int i = 0; i < cfg.levelThumbs.Length; i++)
        {
            cfg.levelThumbs[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/UI/{ThumbDir}/thumb_{i + 1:000}.png");
        }
        cfg.backgroundColor = ColBg;
        EditorUtility.SetDirty(cfg);
    }

    /// <summary>
    /// Đọc thứ tự stage từ merge_book.md ("## L1 · suitcase-a — "Weekend Escape" (Suitcase)").
    /// Giữ nguyên description/caption/hashtag designer đã sửa (khớp theo stageId); chỗ trống -> sinh mặc định.
    /// </summary>
    static LevelInfo[] SyncLevelInfos(LevelInfo[] old)
    {
        if (!File.Exists(MergeBookPath))
        {
            Debug.LogWarning($"[{GameInfo.Name}] Không thấy {MergeBookPath} — giữ nguyên danh sách LevelInfo.");
            return old ?? new LevelInfo[0];
        }

        var byId = new Dictionary<string, LevelInfo>();
        if (old != null)
        {
            foreach (var info in old)
            {
                if (info != null && !string.IsNullOrEmpty(info.stageId)) byId[info.stageId] = info;
            }
        }

        var re = new Regex("^## L(\\d+) · (\\S+) — \"(.+)\" \\((.+)\\)\\s*$");
        // LevelInfo đặt theo số file (## L174 -> levelInfos[173]), không theo thứ tự đọc:
        // runtime tra levelInfos[file], nên một mục đặt lệch chỗ trong merge_book sẽ làm sai tên mọi level sau nó.
        var list = new List<LevelInfo>();
        foreach (var line in File.ReadAllLines(MergeBookPath))
        {
            var m = re.Match(line);
            if (!m.Success) continue;
            int index = int.Parse(m.Groups[1].Value) - 1;
            if (index < 0) continue;
            while (list.Count <= index) list.Add(null);
            if (list[index] != null) Debug.LogWarning($"[{GameInfo.Name}] merge_book có hai mục L{index + 1} — giữ mục sau.");
            string id = m.Groups[2].Value;
            string title = m.Groups[3].Value;
            string theme = m.Groups[4].Value;

            byId.TryGetValue(id, out var keep);
            string tag = "#" + Regex.Replace(title, "[^A-Za-z0-9]", "");
            list[index] = new LevelInfo
            {
                stageId = id,
                title = title,
                theme = theme,
                description = NonEmpty(keep?.description, $"Fit everything neatly into the {theme.ToLowerInvariant()}!"),
                winCaption = NonEmpty(keep?.winCaption, "Packed with love and little dreams!"),
                winHashtags = NonEmpty(keep?.winHashtags, tag + " #NeatPack"),
            };
        }

        int missing = list.FindAll(x => x == null).Count;
        if (missing > 0) Debug.LogWarning($"[{GameInfo.Name}] merge_book thiếu {missing} mục L# (LevelInfo để trống).");
        Debug.Log($"[{GameInfo.Name}] LevelInfo: {list.Count} stage từ {MergeBookPath}.");
        return list.ToArray();
    }

    static string NonEmpty(string value, string fallback) => string.IsNullOrEmpty(value) ? fallback : value;

    #region Chapter + thứ tự chơi (Design/chapters.json)

    const string ChaptersPath = "Design/chapters.json";

    [System.Serializable] class ChaptersFile { public ChapterEntry[] chapters; }
    [System.Serializable] class ChapterEntry { public string id; public string title; public ChapterLevel[] levels; }
    [System.Serializable] class ChapterLevel { public string stageId; public string file; }

    /// <summary>Chỉ đồng bộ chapter + thứ tự chơi vào GameConfig (không dựng lại prefab / scene). Dùng sau khi sửa Design/chapters.json.</summary>
    [MenuItem(GameInfo.MenuRoot + "/Sync Chapters", priority = 6)]
    static void SyncChaptersMenu()
    {
        var cfg = AssetDatabase.LoadAssetAtPath<GameConfigSO>(GameConfigPath);
        if (cfg == null) { Debug.LogError($"[{GameInfo.Name}] Chưa có {GameConfigPath} — chạy {GameInfo.MenuRoot}/Build Game trước."); return; }
        cfg.levelsPerChapter = HomeCardsPerPage;
        if (SyncChapters(cfg))
        {
            EditorUtility.SetDirty(cfg);
            AssetDatabase.SaveAssets();
        }
    }

    /// <summary>
    /// Đọc Design/chapters.json -> cfg.chapters + cfg.playOrder. Mỗi chapter là một theme, tối đa levelsPerChapter level;
    /// level chỉ theo tên file (level_###) và được đối chiếu stageId với file JSON.
    /// Có lỗi dữ liệu thì báo hết lỗi và GIỮ NGUYÊN cấu hình cũ. Không có file -> xoá chapter (chơi theo số file).
    /// </summary>
    static bool SyncChapters(GameConfigSO cfg)
    {
        if (!File.Exists(ChaptersPath))
        {
            Debug.LogWarning($"[{GameInfo.Name}] Không thấy {ChaptersPath} — chơi theo số file, chia đều {cfg.levelsPerChapter} level mỗi chapter.");
            cfg.chapters = new ChapterInfo[0];
            cfg.playOrder = new int[0];
            return true;
        }

        var data = JsonUtility.FromJson<ChaptersFile>(File.ReadAllText(ChaptersPath));
        var errors = new List<string>();
        if (data == null || data.chapters == null || data.chapters.Length == 0) errors.Add("không có chapter nào");

        var chapters = new List<ChapterInfo>();
        var order = new List<int>();
        var used = new Dictionary<int, string>();   // index file -> chapter đã dùng
        var fileRe = new Regex(@"^level_(\d+)$");

        if (errors.Count == 0)
        {
            foreach (var ch in data.chapters)
            {
                string name = string.IsNullOrEmpty(ch.id) ? "(chapter không có id)" : ch.id;
                int n = ch.levels != null ? ch.levels.Length : 0;
                if (n == 0) { errors.Add($"chapter {name}: không có level"); continue; }
                if (n > cfg.levelsPerChapter) errors.Add($"chapter {name}: {n} level, tối đa {cfg.levelsPerChapter}");

                chapters.Add(new ChapterInfo { id = ch.id, title = NonEmpty(ch.title, ch.id), firstIndex = order.Count, count = n });
                foreach (var lv in ch.levels)
                {
                    var m = fileRe.Match(lv.file ?? "");
                    if (!m.Success) { errors.Add($"chapter {name}: file \"{lv.file}\" phải có dạng level_###"); continue; }
                    int file = int.Parse(m.Groups[1].Value) - 1;
                    if (file < 0 || file >= cfg.levels.Length || cfg.levels[file] == null)
                    {
                        errors.Add($"chapter {name}: không có {LevelDir}/{lv.file}.json");
                        continue;
                    }
                    string stageId = JsonUtility.FromJson<LevelModel>(cfg.levels[file].text).stageId;
                    if (stageId != lv.stageId) errors.Add($"chapter {name}: {lv.file} có stageId \"{stageId}\", chapters.json ghi \"{lv.stageId}\"");
                    if (used.TryGetValue(file, out string other)) errors.Add($"{lv.file} xuất hiện 2 lần (chapter {other} và {name})");
                    else used[file] = name;
                    order.Add(file);
                }
            }

            for (int file = 0; file < cfg.levels.Length; file++)
            {
                if (cfg.levels[file] != null && !used.ContainsKey(file)) errors.Add($"level_{file + 1:000} không nằm trong chapter nào");
            }
        }

        if (errors.Count > 0)
        {
            Debug.LogError($"[{GameInfo.Name}] {ChaptersPath} có {errors.Count} lỗi — GIỮ NGUYÊN chapter cũ:\n- " + string.Join("\n- ", errors));
            return false;
        }

        cfg.chapters = chapters.ToArray();
        cfg.playOrder = order.ToArray();
        Debug.Log($"[{GameInfo.Name}] Chapter: {cfg.chapters.Length} chapter, {cfg.playOrder.Length} level theo {ChaptersPath}.");
        return true;
    }

    #endregion

    static void CreatePoolPrefabs(Ctx ctx)
    {
        // Block (món đồ) của bàn chơi
        ctx.poolPrefabs[PoolType.Block] = CreateBlockPrefab().gameObject;

        // TapVfx: vòng tròn loang khi chạm (thử pool + input; bỏ khi có gameplay kéo-thả)
        var go = new GameObject("TapVfx");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = ctx.circle;
        sr.color = new Color(1f, 1f, 1f, 0.8f);
        sr.sortingOrder = 50;
        go.AddComponent<TapVfx>().sprite = sr;
        ctx.poolPrefabs[PoolType.TapVfx] = SavePrefab(go, PoolPrefabDir + "/TapVfx.prefab");
    }

    static void BuildWorld(Ctx ctx, Transform world, GameController controller)
    {
        // Nền, vali, khay và bàn chơi nằm trong scene Level_### riêng (GameBuilder.Levels.cs), load additive lúc chơi.
    }

    static void BuildGameHud(GamePlay ui, RectTransform safe, Ctx ctx)
    {
    }

    static void CreateGameUIPrefabs(Ctx ctx)
    {
    }
}
