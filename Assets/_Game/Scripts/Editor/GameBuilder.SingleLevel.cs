using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Dựng riêng 1 level (Level Inspector gọi sau khi Lưu / Tạo level mới), khỏi phải chạy Build Game cả dự án.</summary>
public static partial class GameBuilder
{
    /// <summary>Asset LevelArt của level (null nếu chưa dựng). Tool dùng để vẽ xem trước bố cục.</summary>
    public static LevelArtSO LoadLevelArtAsset(int number)
    {
        return AssetDatabase.LoadAssetAtPath<LevelArtSO>($"{LevelArtDir}/level_{number:000}.asset");
    }

    /// <summary>
    /// Nối lại LevelArt (ảnh món, layout) cho level theo số file. rebuildScene = true: dựng lại cả scene của level
    /// (mất chỉnh tay trong scene đó). Level MỚI (chưa có trong GameConfig / chưa có scene) được thêm đủ:
    /// GameConfig.levels + levelArts + levelThumbs, scene Level_###, Build Settings, Sync Chapters.
    /// Trả false nếu chưa dựng được; message luôn nói rõ kết quả.
    /// </summary>
    public static bool BuildLevel(int number, bool rebuildScene, out string message)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
        {
            message = "Đang Play nên chưa dựng level. Thoát Play rồi bấm Ctrl+S trong tool.";
            return false;
        }
        int index = number - 1;
        var cfg = AssetDatabase.LoadAssetAtPath<GameConfigSO>(GameConfigPath);
        var json = AssetDatabase.LoadAssetAtPath<TextAsset>($"{LevelDir}/level_{number:000}.json");
        string scenePath = LevelScenePath(number);
        if (cfg == null || index < 0)
        {
            message = "Chưa có GameConfig: chạy MakeItFit > Build Game một lần.";
            return false;
        }
        if (json == null)
        {
            message = $"Chưa thấy {LevelDir}/level_{number:000}.json (Unity chưa import?). Bấm Ctrl+R rồi thử lại.";
            return false;
        }
        var prefabAsset = AssetDatabase.LoadAssetAtPath<GameObject>(PoolPrefabDir + "/BlockView.prefab");
        if (prefabAsset == null)
        {
            message = "Chưa có prefab BlockView: chạy MakeItFit > Build Game một lần.";
            return false;
        }

        // Level mới: nới các mảng trong GameConfig tới đủ số level (trước đây chỗ này báo "chưa từng Build").
        bool isNew = cfg.levels == null || cfg.levelArts == null || index >= cfg.levels.Length || index >= cfg.levelArts.Length;
        if (cfg.levels == null) cfg.levels = new TextAsset[0];
        if (cfg.levelArts == null) cfg.levelArts = new LevelArtSO[0];
        if (cfg.levels.Length <= index) System.Array.Resize(ref cfg.levels, index + 1);
        if (cfg.levelArts.Length <= index) System.Array.Resize(ref cfg.levelArts, index + 1);
        int oldThumbs = cfg.levelThumbs != null ? cfg.levelThumbs.Length : 0;
        if (cfg.levelThumbs == null || cfg.levelThumbs.Length < cfg.levels.Length)
        {
            System.Array.Resize(ref cfg.levelThumbs, cfg.levels.Length);
            for (int i = oldThumbs; i < cfg.levelThumbs.Length; i++)
                cfg.levelThumbs[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/UI/{ThumbDir}/thumb_{i + 1:000}.png");
        }

        Directory.CreateDirectory(LevelArtDir);
        var model = JsonUtility.FromJson<LevelModel>(json.text);
        var art = CreateLevelArt(number, model);
        cfg.levels[index] = json;
        cfg.levelArts[index] = art;
        EditorUtility.SetDirty(cfg);
        AssetDatabase.SaveAssets();

        // Chapter + thứ tự chơi: level mới đã nằm trong chapters.json thì nối vào game ngay (khỏi bấm Sync Chapters).
        string chapterNote = "";
        if (isNew)
        {
            cfg.levelsPerChapter = HomeCardsPerPage;
            if (SyncChapters(cfg))
            {
                EditorUtility.SetDirty(cfg);
                AssetDatabase.SaveAssets();
                chapterNote = " Chapter đã đồng bộ.";
            }
            else chapterNote = " Sync Chapters báo lỗi, xem Console (level chưa vào thứ tự chơi).";
        }

        var missing = new List<string>();
        foreach (var def in model.defs)
            if (art.GetBlockSprite(def.id) == null) missing.Add(def.id);
        message = missing.Count == 0 ? "Đã dựng level, chơi được luôn." : "Đã dựng level nhưng còn thiếu ảnh: " + string.Join(", ", missing);
        if (isNew) message += " (Level mới: đã thêm vào GameConfig.)";
        message += chapterNote;

        bool sceneMissing = !File.Exists(scenePath);
        if (!rebuildScene && !sceneMissing) return true;   // scene đã có thì giữ nguyên (không mất chỉnh tay)
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            message += " Scene chưa dựng (đã huỷ).";
            return false;
        }

        Directory.CreateDirectory(LevelSceneDir);
        string previous = EditorSceneManager.GetActiveScene().path;
        var ctx = new Ctx();
        CreateSprites(ctx);
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        // NewScene(Single) dỡ asset khỏi bộ nhớ -> nạp lại từ đĩa (như BuildLevelScenes).
        art = AssetDatabase.LoadAssetAtPath<LevelArtSO>($"{LevelArtDir}/level_{number:000}.asset");
        json = AssetDatabase.LoadAssetAtPath<TextAsset>($"{LevelDir}/level_{number:000}.json");
        var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(PoolPrefabDir + "/BlockView.prefab").GetComponent<BlockView>();
        var board = NewBoard(null, ctx, prefab, false);
        board.Bake(JsonUtility.FromJson<LevelModel>(json.text), art);
        EditorSceneManager.SaveScene(scene, scenePath);

        // Scene phải có trong Build Settings thì Play / build máy mới load được.
        var list = new List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
        if (!list.Exists(x => x.path == scenePath))
        {
            list.Add(new EditorBuildSettingsScene(scenePath, true));
            EditorBuildSettings.scenes = list.ToArray();
            message += " Đã thêm scene vào Build Settings.";
        }

        if (!string.IsNullOrEmpty(previous) && previous != scenePath) EditorSceneManager.OpenScene(previous);
        return true;
    }
}
