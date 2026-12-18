using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

/// <summary>Một dòng trong danh mục level: số file, vị trí chơi trong game, chapter, tên, độ khó.</summary>
public class LevelEntry
{
    public int FileNumber;          // level_042 -> 42
    public string FileName;         // "level_042"
    public string JsonPath;         // Assets/_Game/Levels/level_042.json
    public int GameNumber;          // "Level 91" trong game; 0 = không nằm trong chapters.json
    public int Chapter;
    public string ChapterTitle = "";
    public int IndexInChapter;      // từ 1
    public int ChapterSize;
    public string StageId = "";
    public string Name = "";
    public float Difficulty;        // 0 = không có

    // Level dự kiến (Design/planned_levels.json): chưa có file JSON, chỉ để xem plan.
    public bool Planned;
    public double SortKey;          // thứ tự trong danh sách theo game; level dự kiến chen giữa theo độ khó
    public PlannedLevelJson Plan;
}

[Serializable]
public class PlannedLevelJson
{
    public string chapter;          // id chương trong chapters.json
    public string stageId;
    public string file;
    public string name;
    public float difficulty;
    public string status;
    public string frame;
    public string items;
    public string[] mechanics;
    public string note;
    public string demo;             // ảnh demo (đường dẫn từ gốc project, có thể nằm ngoài Assets)
}

/// <summary>Danh mục mọi level: ghép Assets/_Game/Levels/*.json với Design/chapters.json (nguồn của thứ tự chơi).</summary>
public static class LevelCatalog
{
    public const string LevelDir = "Assets/_Game/Levels";
    public const string ChaptersPath = "Design/chapters.json";
    public const string PlannedPath = "Design/planned_levels.json";
    public const string PlanDocPath = "Design/new_levels_plan.md";

    [Serializable] class ChaptersFile { public ChapterJson[] chapters; }
    [Serializable] class PlannedFile { public PlannedLevelJson[] levels; }
    [Serializable] class ChapterJson { public int chapter; public string id; public string title; public ChapterLevelJson[] levels; }
    [Serializable] class ChapterLevelJson { public string stageId; public string file; public string name; public float difficulty; }

    public static List<LevelEntry> Load(out string warning)
    {
        warning = null;
        var byFile = new Dictionary<string, LevelEntry>();
        var chapterById = new Dictionary<string, (int number, string title, int size)>();
        if (Directory.Exists(LevelDir))
        {
            foreach (var path in Directory.GetFiles(LevelDir, "level_*.json"))
            {
                var m = Regex.Match(Path.GetFileNameWithoutExtension(path), @"^level_(\d+)$");
                if (!m.Success) continue;
                byFile[m.Value] = new LevelEntry
                {
                    FileNumber = int.Parse(m.Groups[1].Value),
                    FileName = m.Value,
                    JsonPath = path.Replace('\\', '/'),
                };
            }
        }
        else warning = $"Không thấy thư mục {LevelDir}";

        if (File.Exists(ChaptersPath))
        {
            try
            {
                var data = JsonUtility.FromJson<ChaptersFile>(File.ReadAllText(ChaptersPath));
                int order = 0;
                foreach (var ch in data.chapters ?? new ChapterJson[0])
                {
                    var levels = ch.levels ?? new ChapterLevelJson[0];
                    if (!string.IsNullOrEmpty(ch.id)) chapterById[ch.id] = (ch.chapter, ch.title ?? "", levels.Length);
                    for (int i = 0; i < levels.Length; i++)
                    {
                        order++;
                        if (!byFile.TryGetValue(levels[i].file ?? "", out var e)) continue;
                        e.GameNumber = order;
                        e.Chapter = ch.chapter;
                        e.ChapterTitle = ch.title ?? "";
                        e.IndexInChapter = i + 1;
                        e.ChapterSize = levels.Length;
                        e.StageId = levels[i].stageId ?? "";
                        e.Name = levels[i].name ?? "";
                        e.Difficulty = levels[i].difficulty;
                    }
                }
            }
            catch (Exception ex) { warning = $"Không đọc được {ChaptersPath}: {ex.Message}"; }
        }
        else warning = $"Không thấy {ChaptersPath}, chỉ hiển thị được theo số file";

        foreach (var e in byFile.Values)
        {
            if (!string.IsNullOrEmpty(e.StageId)) continue;
            try { e.StageId = JsonUtility.FromJson<LevelModel>(File.ReadAllText(e.JsonPath)).stageId ?? ""; }
            catch (Exception) { /* JSON hỏng: báo khi mở level */ }
        }
        foreach (var e in byFile.Values) e.SortKey = e.GameNumber > 0 ? e.GameNumber : double.MaxValue;
        var all = byFile.Values.ToList();
        LoadPlanned(all, chapterById, ref warning);
        return all.OrderBy(e => e.FileNumber).ToList();
    }

    /// <summary>Thêm level dự kiến chưa có file. Mỗi level chen vào chương của nó, sau level thật cuối cùng có độ khó không lớn hơn.</summary>
    static void LoadPlanned(List<LevelEntry> all, Dictionary<string, (int number, string title, int size)> chapterById, ref string warning)
    {
        if (!File.Exists(PlannedPath)) return;
        PlannedLevelJson[] planned;
        try { planned = JsonUtility.FromJson<PlannedFile>(File.ReadAllText(PlannedPath)).levels ?? new PlannedLevelJson[0]; }
        catch (Exception ex) { warning = $"Không đọc được {PlannedPath}: {ex.Message}"; return; }

        var existingFiles = new HashSet<string>(all.Select(e => e.FileName));
        var existingStages = new HashSet<string>(all.Select(e => e.StageId));
        var added = new List<LevelEntry>();
        foreach (var p in planned)
        {
            if (p == null || existingFiles.Contains(p.file ?? "") || existingStages.Contains(p.stageId ?? "")) continue;   // đã làm xong
            var m = Regex.Match(p.file ?? "", @"^level_(\d+)$");
            var e = new LevelEntry
            {
                Planned = true,
                Plan = p,
                FileNumber = m.Success ? int.Parse(m.Groups[1].Value) : 0,
                FileName = string.IsNullOrEmpty(p.file) ? $"plan:{p.stageId}" : p.file,
                StageId = p.stageId ?? "",
                Name = p.name ?? "",
                Difficulty = p.difficulty,
                SortKey = double.MaxValue,
            };
            if (chapterById.TryGetValue(p.chapter ?? "", out var ch))
            {
                e.Chapter = ch.number;
                e.ChapterTitle = ch.title;
                var real = all.Where(x => !x.Planned && x.Chapter == ch.number && x.GameNumber > 0).OrderBy(x => x.GameNumber).ToList();
                var before = real.LastOrDefault(x => x.Difficulty <= p.difficulty);
                e.SortKey = before != null ? before.GameNumber + 0.5 : real.Count > 0 ? real[0].GameNumber - 0.5 : double.MaxValue;
                e.SortKey += p.difficulty / 1000.0;   // hai level dự kiến cùng chỗ: xếp theo độ khó
            }
            added.Add(e);
        }

        // Vị trí trong chương và số level của chương tính cả level dự kiến.
        foreach (var g in all.Concat(added).Where(x => x.Chapter > 0 && x.SortKey < double.MaxValue).GroupBy(x => x.Chapter))
        {
            if (!g.Any(x => x.Planned)) continue;
            var ordered = g.OrderBy(x => x.SortKey).ToList();
            for (int i = 0; i < ordered.Count; i++) { ordered[i].IndexInChapter = i + 1; ordered[i].ChapterSize = ordered.Count; }
        }
        all.AddRange(added);
    }
}

public enum ItemRole { Initial, Intermediate, Final }

public class ItemInfo
{
    public BlockDefModel Def;
    public ItemRole Role;
    public int Count;               // số bản có sẵn lúc vào màn
    public List<string> Uses = new List<string>();
    public bool Locked;
    public int RulesAsInput, RulesAsOutput;
    public Sprite Sprite;
    public string SpritePath;
    public string SpriteFolder;
    public List<string> AllSpritePaths = new List<string>();   // mọi bản ảnh trong 5_/6_/7_ (một món có thể có nhiều bản)
    public LevelItemConfigSO.Item Tweak;
    public Cell[] Cells;
}

public class SolutionStep
{
    public string Raw;
    public string Kind;                         // combine | place | discard | khác
    public string A, B;                         // combine: A kéo lên B; place/discard: A
    public string[] Outputs = new string[0];
    public string Grid;
    public int X, Y;
}

/// <summary>Toàn bộ thông tin đã tính của một level, sẵn để vẽ.</summary>
public class LevelDetails
{
    public LevelEntry Entry;
    public LevelModel Model;
    public string ArtDir;
    public List<GridModel> Boards = new List<GridModel>();
    public GridModel Tray;
    public int BoardCells;
    public int MergeCount;
    public float TimeLimit;
    public bool TimeIsOverride;
    public LevelItemConfigSO Config;   // ScriptableObjects/LevelItems/level_###.asset (null nếu chưa Build)
    public List<ItemInfo> Items = new List<ItemInfo>();
    public Dictionary<string, ItemInfo> ItemById = new Dictionary<string, ItemInfo>();
    public List<SolutionStep> Steps = new List<SolutionStep>();
    public List<string> Warnings = new List<string>();
    public List<Sprite> Backgrounds = new List<Sprite>();
    public List<Sprite> Containers = new List<Sprite>();

    public const string IngameArtDir = "Assets/_Game/Art/Ingame";
    public const string ItemConfigDir = "Assets/_Game/ScriptableObjects/LevelItems";
    // Cùng thứ tự tìm ảnh với GameBuilder.CreateLevelArt.
    public static readonly string[] ItemFolders = { "5_mon_ban_dau", "6_mon_trung_gian", "7_mon_hoan_thanh" };

    public static string ShortName(string defId) => Regex.Replace(defId ?? "", @"_\d+x\d+$", "");

    public static LevelDetails Load(LevelEntry entry)
    {
        return FromModel(entry, JsonUtility.FromJson<LevelModel>(File.ReadAllText(entry.JsonPath)));
    }

    /// <summary>Tính mọi thông tin từ một model có sẵn (bản nháp đang sửa hoặc vừa đọc từ đĩa).</summary>
    public static LevelDetails FromModel(LevelEntry entry, LevelModel model)
    {
        var d = new LevelDetails { Entry = entry, Model = model };
        var m = d.Model;
        m.grids = m.grids ?? new GridModel[0];
        m.defs = m.defs ?? new BlockDefModel[0];
        m.blocks = m.blocks ?? new BlockModel[0];
        m.rules = m.rules ?? new CombineRuleModel[0];
        m.solution = m.solution ?? new string[0];

        foreach (var g in m.grids)
        {
            if (g.id == "inventory") { d.Tray = g; continue; }
            d.Boards.Add(g);
            d.BoardCells += g.width * g.height - (g.inactive?.Length ?? 0);
        }
        d.MergeCount = m.solution.Count(s => s.StartsWith("combine:"));

        d.ArtDir = FindArtDir(entry.FileNumber, m.stageId);
        if (d.ArtDir == null) d.Warnings.Add($"Không thấy thư mục art L{entry.FileNumber:000}_{m.stageId}");
        else
        {
            d.Backgrounds = SpritesIn($"{d.ArtDir}/1_nen");
            d.Containers = SpritesIn($"{d.ArtDir}/2_khung_chua");
        }

        string cfgPath = $"{ItemConfigDir}/{entry.FileName}.asset";
        var cfg = AssetDatabase.LoadAssetAtPath<LevelItemConfigSO>(cfgPath);
        d.Config = cfg;
        if (cfg != null && cfg.timeToWin > 0f) { d.TimeLimit = cfg.timeToWin; d.TimeIsOverride = true; }
        else
        {
            var guid = AssetDatabase.FindAssets("t:GameConfigSO").FirstOrDefault();
            var game = guid != null ? AssetDatabase.LoadAssetAtPath<GameConfigSO>(AssetDatabase.GUIDToAssetPath(guid)) : null;
            if (game != null) d.TimeLimit = game.timeToWin;
        }

        foreach (var def in m.defs)
        {
            if (def.id == null || d.ItemById.ContainsKey(def.id)) continue;   // trùng/thiếu id: LevelValidator báo
            var it = new ItemInfo { Def = def, Locked = def.locked, Tweak = cfg != null ? cfg.Get(def.id) : null };
            try { it.Cells = BlockDef.From(def).Cells; }
            catch (Exception) { it.Cells = new Cell[0]; }   // cells sai: LevelValidator báo

            foreach (var b in m.blocks)
            {
                if (b.def != def.id) continue;
                it.Count++;
                it.Locked |= b.locked;
                int uses = b.usableTimes > 0 ? b.usableTimes : def.usableTimes;
                if (uses > 0) it.Uses.Add(uses.ToString());
            }
            if (it.Count == 0 && def.usableTimes > 0) it.Uses.Add(def.usableTimes.ToString());

            foreach (var r in m.rules)
            {
                if (r.inputs != null && r.inputs.Contains(def.id)) it.RulesAsInput++;
                if (r.outputs != null && r.outputs.Contains(def.id)) it.RulesAsOutput++;
            }
            it.Role = it.Count > 0 ? ItemRole.Initial : it.RulesAsInput > 0 ? ItemRole.Intermediate : ItemRole.Final;

            if (d.ArtDir != null)
            {
                foreach (var folder in ItemFolders)
                {
                    string p = $"{d.ArtDir}/{folder}/{def.id}.png";
                    var s = AssetDatabase.LoadAssetAtPath<Sprite>(p);
                    if (s == null) continue;
                    it.AllSpritePaths.Add(p);
                    if (it.Sprite == null) { it.Sprite = s; it.SpritePath = p; it.SpriteFolder = folder; }
                }
            }
            if (it.Sprite == null) d.Warnings.Add($"Thiếu ảnh món '{def.id}'");

            d.Items.Add(it);
            d.ItemById[def.id] = it;
        }
        d.Items = d.Items.OrderBy(i => (int)i.Role).ToList();

        d.ParseSolution();
        return d;
    }

    void ParseSolution()
    {
        // Nhiều rule cùng cặp input (công cụ N lần): lần ghép thứ k lấy rule thứ k theo thứ tự trong JSON.
        var seen = new Dictionary<CombineRuleModel[], int>();
        var groups = new Dictionary<string, CombineRuleModel[]>();
        foreach (var raw in Model.solution)
        {
            int colon = raw.IndexOf(':');
            var step = new SolutionStep { Raw = raw, Kind = colon > 0 ? raw.Substring(0, colon) : "?" };
            string body = colon > 0 ? raw.Substring(colon + 1) : raw;
            if (step.Kind == "combine")
            {
                var p = body.Split('>');
                if (p.Length == 2)
                {
                    step.A = p[0]; step.B = p[1];
                    string key = body;
                    if (!groups.TryGetValue(key, out var rules))
                    {
                        rules = Model.rules.Where(r => Matches(r, step.A, step.B)).ToArray();
                        groups[key] = rules;
                    }
                    if (rules.Length > 0)
                    {
                        seen.TryGetValue(rules, out int k);
                        step.Outputs = rules[Math.Min(k, rules.Length - 1)].outputs ?? new string[0];
                        seen[rules] = k + 1;
                    }
                }
            }
            else if (step.Kind == "place")
            {
                var match = Regex.Match(body, @"^(.+)@(.+):(-?\d+),(-?\d+)$");
                if (match.Success)
                {
                    step.A = match.Groups[1].Value;
                    step.Grid = match.Groups[2].Value;
                    step.X = int.Parse(match.Groups[3].Value);
                    step.Y = int.Parse(match.Groups[4].Value);
                }
            }
            else if (step.Kind == "discard") step.A = body;
            Steps.Add(step);
        }
    }

    static bool Matches(CombineRuleModel r, string a, string b)
    {
        if (r.inputs == null || r.inputs.Length != 2) return false;
        return (r.inputs[0] == a && r.inputs[1] == b) || (r.isBidirectional && r.inputs[0] == b && r.inputs[1] == a);
    }

    public static string FindArtDir(int number, string stageId)
    {
        if (!Directory.Exists(IngameArtDir)) return null;
        foreach (var dir in Directory.GetDirectories(IngameArtDir, $"L{number:000}_{stageId}", SearchOption.AllDirectories))
            return dir.Replace('\\', '/');
        return null;
    }

    static List<Sprite> SpritesIn(string dir)
    {
        var list = new List<Sprite>();
        if (!Directory.Exists(dir)) return list;
        foreach (var f in Directory.GetFiles(dir, "*.png").OrderBy(f => f, StringComparer.Ordinal))
        {
            var s = AssetDatabase.LoadAssetAtPath<Sprite>(f.Replace('\\', '/'));
            if (s != null) list.Add(s);
        }
        return list;
    }
}
