using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Prefab chữ dùng chung Prefabs/UI/UIText.prefab: mọi chữ TMP trong UI là bản (instance) của prefab này.
/// Sửa font / material / thiết lập chung trên UIText.prefab thì mọi chữ chưa ghi đè thuộc tính đó đổi theo.
/// Mỗi chữ vẫn giữ riêng nội dung, cỡ, màu, căn lề... (lưu dạng override của instance).
/// </summary>
public static partial class GameBuilder
{
    const string TextPrefabPath = PrefabDir + "/UI/UIText.prefab";

    static GameObject textPrefab;

    /// <summary>Tạo UIText.prefab nếu chưa có (đã có thì giữ nguyên để không mất chỉnh tay). Gọi sau EnsureFont.</summary>
    static GameObject EnsureTextPrefab()
    {
        textPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(TextPrefabPath);
        if (textPrefab != null) return textPrefab;

        string dir = System.IO.Path.GetDirectoryName(TextPrefabPath).Replace('\\', '/');
        if (!AssetDatabase.IsValidFolder(dir))
            AssetDatabase.CreateFolder(System.IO.Path.GetDirectoryName(dir).Replace('\\', '/'), System.IO.Path.GetFileName(dir));

        var go = new GameObject("UIText", typeof(RectTransform));
        go.layer = LayerMask.NameToLayer("UI");
        ((RectTransform)go.transform).sizeDelta = new Vector2(300, 80);
        var tmp = go.AddComponent<TextMeshProUGUI>();
        if (gameFont != null) tmp.font = gameFont;
        tmp.text = "Text";
        tmp.fontSize = 48;
        tmp.color = ColText;
        tmp.alignment = TextAlignmentOptions.Center;
        tmp.raycastTarget = false;
        tmp.textWrappingMode = TextWrappingModes.Normal;
        tmp.overflowMode = TextOverflowModes.Overflow;
        textPrefab = PrefabUtility.SaveAsPrefabAsset(go, TextPrefabPath);
        Object.DestroyImmediate(go);
        return textPrefab;
    }

    /// <summary>Chữ mới trong builder: bản của UIText.prefab (thiếu prefab thì GameObject thường như cũ).</summary>
    static TextMeshProUGUI NewTextObject(Transform parent, string name)
    {
        if (textPrefab == null) textPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(TextPrefabPath);
        if (textPrefab == null)
        {
            var plain = NewUI(name, parent);
            return plain.AddComponent<TextMeshProUGUI>();
        }
        var go = (GameObject)PrefabUtility.InstantiatePrefab(textPrefab, parent);
        go.name = name;
        return go.GetComponent<TextMeshProUGUI>();
    }

    /// <summary>
    /// Prefab UI đã có (không dựng lại) có thể còn chữ TMP thường: đổi từng chữ thành bản của UIText.prefab,
    /// giữ nguyên mọi giá trị hiện tại (ghi thành override). Chữ đã là bản prefab thì bỏ qua. Chạy lại nhiều lần vô hại.
    /// HomeLevelCard đi trước HomeScreen vì Home chứa các bản của thẻ.
    /// </summary>
    static void LinkUITexts()
    {
        if (textPrefab == null) return;
        var paths = new System.Collections.Generic.List<string> { HomeCardPrefabPath };
        foreach (var f in System.IO.Directory.GetFiles(UICanvasDir, "*.prefab")) paths.Add(f.Replace('\\', '/'));

        var settings = new ConvertToPrefabInstanceSettings
        {
            recordPropertyOverridesOfMatches = true,
            componentsNotMatchedBecomesOverride = true,
            gameObjectsNotMatchedBecomesOverride = true,
            changeRootNameToAssetName = false,
            logInfo = false,
            objectMatchMode = ObjectMatchMode.ByHierarchy,
        };
        int total = 0;
        foreach (var path in paths)
        {
            if (!System.IO.File.Exists(path)) continue;
            var root = PrefabUtility.LoadPrefabContents(path);
            int n = 0;
            try
            {
                foreach (var tmp in root.GetComponentsInChildren<TextMeshProUGUI>(true))
                {
                    var go = tmp.gameObject;
                    // Chữ thuộc prefab lồng (thẻ level, chính UIText) thì để prefab gốc lo.
                    if (PrefabUtility.IsPartOfPrefabInstance(go)) continue;
                    PrefabUtility.ConvertToPrefabInstance(go, textPrefab, settings, InteractionMode.AutomatedAction);
                    n++;
                }
                if (n > 0) PrefabUtility.SaveAsPrefabAsset(root, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(root); }
            total += n;
        }
        if (total > 0) Debug.Log($"[{GameInfo.Name}] Đã gắn {total} chữ UI vào {TextPrefabPath}.");
    }
}
