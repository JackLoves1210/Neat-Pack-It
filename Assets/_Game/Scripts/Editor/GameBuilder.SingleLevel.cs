using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

/// <summary>Dựng riêng 1 level (Level Inspector gọi sau khi Lưu), khỏi phải chạy Build Game cả dự án.</summary>
public static partial class GameBuilder
{
    /// <summary>
    /// Nối lại LevelArt (ảnh món, layout) cho level theo số file. rebuildScene = true: dựng lại cả scene của level
    /// (mất chỉnh tay trong scene đó). Trả false nếu chưa dựng được; message luôn nói rõ kết quả.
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
        if (cfg == null || json == null || cfg.levels == null || cfg.levelArts == null
            || index < 0 || index >= cfg.levels.Length || index >= cfg.levelArts.Length || !File.Exists(scenePath))
        {
            message = "Level này chưa từng được Build: chạy MakeItFit > Build Game một lần.";
            return false;
        }

        Directory.CreateDirectory(LevelArtDir);
        var model = JsonUtility.FromJson<LevelModel>(json.text);
        var art = CreateLevelArt(number, model);
        cfg.levels[index] = json;
        cfg.levelArts[index] = art;
        EditorUtility.SetDirty(cfg);
        AssetDatabase.SaveAssets();

        var missing = new List<string>();
        foreach (var def in model.defs)
            if (art.GetBlockSprite(def.id) == null) missing.Add(def.id);
        message = missing.Count == 0 ? "Đã dựng level, chơi được luôn." : "Đã dựng level nhưng còn thiếu ảnh: " + string.Join(", ", missing);

        if (!rebuildScene) return true;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
        {
            message += " Scene chưa dựng lại (đã huỷ).";
            return false;
        }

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
        if (!string.IsNullOrEmpty(previous) && previous != scenePath) EditorSceneManager.OpenScene(previous);
        return true;
    }
}
