#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

public class TextureUsageFinder : EditorWindow
{
    class Usage
    {
        public string userPath;
        public bool direct;
        public string via;
    }

    class Result
    {
        public string texPath;
        public Texture tex;
        public List<Usage> usages = new List<Usage>();
        public bool foldout = true;
    }

    static Dictionary<string, List<string>> s_reverseMap;
    static int s_scannedPrefabs, s_scannedScenes;

    readonly List<Object> _targets = new List<Object>();
    List<Result> _results = new List<Result>();
    bool _includePrefabs = true;
    bool _includeScenes = true;
    bool _onlyUnused;
    string _search = "";
    Vector2 _scroll;

    [MenuItem("Tools/Core/Texture Usage Finder")]
    public static void Open()
    {
        GetWindow<TextureUsageFinder>("Texture Usage").Show();
    }

    [MenuItem("Assets/Find Texture Usage (Prefab & Scene)", false, 30)]
    static void FindFromSelection()
    {
        var win = GetWindow<TextureUsageFinder>("Texture Usage");
        win._targets.Clear();
        win._targets.AddRange(Selection.objects);
        win.Show();
        win.RunCheck();
    }

    [MenuItem("Assets/Find Texture Usage (Prefab & Scene)", true)]
    static bool FindFromSelectionValidate()
    {
        return Selection.objects.Any(o => o is Texture || o is Sprite || IsFolder(o));
    }

    void OnGUI()
    {
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Texture / Sprite / Folder cần kiểm tra", EditorStyles.boldLabel);

        for (int i = 0; i < _targets.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            _targets[i] = EditorGUILayout.ObjectField(_targets[i], typeof(Object), false);
            if (GUILayout.Button("X", GUILayout.Width(22)))
            {
                _targets.RemoveAt(i);
                GUIUtility.ExitGUI();
            }
            EditorGUILayout.EndHorizontal();
        }

        Object added = EditorGUILayout.ObjectField("Thêm…", null, typeof(Object), false);
        if (added != null) _targets.Add(added);

        DrawDropArea();

        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Dùng Selection hiện tại"))
        {
            _targets.Clear();
            _targets.AddRange(Selection.objects);
        }
        if (GUILayout.Button("Clear")) { _targets.Clear(); _results.Clear(); }
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.Space(4);
        EditorGUILayout.BeginHorizontal();
        _includePrefabs = EditorGUILayout.ToggleLeft("Prefab", _includePrefabs, GUILayout.Width(70));
        _includeScenes = EditorGUILayout.ToggleLeft("Scene", _includeScenes, GUILayout.Width(70));
        _onlyUnused = EditorGUILayout.ToggleLeft("Chỉ hiện texture KHÔNG dùng", _onlyUnused);
        EditorGUILayout.EndHorizontal();

        EditorGUILayout.BeginHorizontal();
        GUI.enabled = _targets.Count > 0;
        if (GUILayout.Button("Check", GUILayout.Height(26))) RunCheck();
        GUI.enabled = true;
        if (GUILayout.Button("Rescan Project", GUILayout.Height(26), GUILayout.Width(120)))
        {
            s_reverseMap = null;
            if (_targets.Count > 0) RunCheck();
            else BuildReverseMap();
        }
        EditorGUILayout.EndHorizontal();

        if (s_reverseMap != null)
        {
            EditorGUILayout.LabelField(
                $"Cache: {s_scannedPrefabs} prefab, {s_scannedScenes} scene",
                EditorStyles.miniLabel);
        }

        DrawResults();
    }

    void DrawDropArea()
    {
        Rect r = GUILayoutUtility.GetRect(0, 36, GUILayout.ExpandWidth(true));
        GUI.Box(r, "Kéo thả texture / sprite / folder vào đây", EditorStyles.helpBox);
        Event e = Event.current;
        if (!r.Contains(e.mousePosition)) return;
        if (e.type == EventType.DragUpdated)
        {
            DragAndDrop.visualMode = DragAndDropVisualMode.Copy;
            e.Use();
        }
        else if (e.type == EventType.DragPerform)
        {
            DragAndDrop.AcceptDrag();
            foreach (var o in DragAndDrop.objectReferences)
                if (!_targets.Contains(o)) _targets.Add(o);
            e.Use();
        }
    }

    void DrawResults()
    {
        if (_results.Count == 0) return;

        EditorGUILayout.Space(6);
        int unused = _results.Count(r => r.usages.Count == 0);
        EditorGUILayout.LabelField(
            $"Kết quả: {_results.Count} texture — {_results.Count - unused} đang dùng, {unused} không dùng",
            EditorStyles.boldLabel);

        EditorGUILayout.BeginHorizontal();
        _search = EditorGUILayout.TextField("Lọc tên", _search);
        GUI.enabled = unused > 0;
        if (GUILayout.Button("Select texture không dùng", GUILayout.Width(170)))
        {
            Selection.objects = _results.Where(r => r.usages.Count == 0 && r.tex != null)
                .Select(r => (Object)r.tex).ToArray();
        }
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        foreach (var res in _results)
        {
            if (_onlyUnused && res.usages.Count > 0) continue;
            if (!string.IsNullOrEmpty(_search) &&
                res.texPath.IndexOf(_search, System.StringComparison.OrdinalIgnoreCase) < 0) continue;

            EditorGUILayout.BeginVertical(EditorStyles.helpBox);
            EditorGUILayout.BeginHorizontal();

            Texture preview = AssetPreview.GetMiniThumbnail(res.tex);
            GUILayout.Label(preview, GUILayout.Width(32), GUILayout.Height(32));

            EditorGUILayout.BeginVertical();
            string status = res.usages.Count == 0
                ? "<color=#E06060>KHÔNG được dùng</color>"
                : $"<color=#60C060>Dùng ở {res.usages.Count} nơi</color>";
            var rich = new GUIStyle(EditorStyles.label) { richText = true };
            EditorGUILayout.LabelField($"<b>{Path.GetFileName(res.texPath)}</b>  {status}", rich);
            EditorGUILayout.LabelField(res.texPath, EditorStyles.miniLabel);
            if (res.usages.Count == 0 && res.texPath.Contains("/Resources/"))
            {
                EditorGUILayout.LabelField(
                    "⚠ Nằm trong Resources/ — có thể đang được load bằng code", EditorStyles.miniLabel);
            }
            EditorGUILayout.EndVertical();

            if (GUILayout.Button("Ping", GUILayout.Width(45))) EditorGUIUtility.PingObject(res.tex);
            EditorGUILayout.EndHorizontal();

            if (res.usages.Count > 0)
            {
                res.foldout = EditorGUILayout.Foldout(res.foldout, "Được dùng trong", true);
                if (res.foldout) DrawUsages(res);
            }
            EditorGUILayout.EndVertical();
        }
        EditorGUILayout.EndScrollView();
    }

    void DrawUsages(Result res)
    {
        EditorGUI.indentLevel++;
        foreach (var u in res.usages)
        {
            EditorGUILayout.BeginHorizontal();
            bool isScene = u.userPath.EndsWith(".unity");
            var icon = EditorGUIUtility.IconContent(isScene ? "SceneAsset Icon" : "Prefab Icon").image;
            GUILayout.Space(EditorGUI.indentLevel * 15);
            GUILayout.Label(icon, GUILayout.Width(18), GUILayout.Height(18));

            string label = u.userPath;
            if (!u.direct)
                label += string.IsNullOrEmpty(u.via) ? "   (gián tiếp)" : $"   (qua {Path.GetFileName(u.via)})";
            EditorGUILayout.LabelField(label);

            if (GUILayout.Button("Ping", GUILayout.Width(45)))
                EditorGUIUtility.PingObject(AssetDatabase.LoadMainAssetAtPath(u.userPath));
            if (GUILayout.Button("Open", GUILayout.Width(45)))
                OpenUser(u.userPath);
            EditorGUILayout.EndHorizontal();
        }
        EditorGUI.indentLevel--;
    }

    static void OpenUser(string path)
    {
        if (path.EndsWith(".unity"))
        {
            if (UnityEditor.SceneManagement.EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                UnityEditor.SceneManagement.EditorSceneManager.OpenScene(path);
        }
        else
        {
            AssetDatabase.OpenAsset(AssetDatabase.LoadMainAssetAtPath(path));
        }
    }

    void RunCheck()
    {
        if (s_reverseMap == null && !BuildReverseMap()) return;

        var texPaths = CollectTexturePaths();
        _results = new List<Result>();
        foreach (var texPath in texPaths)
        {
            var res = new Result
            {
                texPath = texPath,
                tex = AssetDatabase.LoadAssetAtPath<Texture>(texPath),
            };

            if (s_reverseMap.TryGetValue(texPath, out var users))
            {
                foreach (var user in users)
                {
                    bool isScene = user.EndsWith(".unity");
                    if (isScene && !_includeScenes) continue;
                    if (!isScene && !_includePrefabs) continue;
                    res.usages.Add(MakeUsage(user, texPath));
                }
            }
            res.usages.Sort((a, b) => string.CompareOrdinal(a.userPath, b.userPath));
            res.foldout = res.usages.Count <= 10;
            _results.Add(res);
        }

        _results = _results.OrderBy(r => r.usages.Count > 0).ThenBy(r => r.texPath).ToList();
        Repaint();
    }

    static Usage MakeUsage(string userPath, string texPath)
    {
        var direct = AssetDatabase.GetDependencies(userPath, false);
        if (direct.Contains(texPath))
            return new Usage { userPath = userPath, direct = true };

        foreach (var d in direct)
        {
            if (d == userPath) continue;
            if (AssetDatabase.GetDependencies(d, true).Contains(texPath))
                return new Usage { userPath = userPath, direct = false, via = d };
        }
        return new Usage { userPath = userPath, direct = false };
    }

    HashSet<string> CollectTexturePaths()
    {
        var result = new HashSet<string>();
        foreach (var o in _targets)
        {
            if (o == null) continue;
            string path = AssetDatabase.GetAssetPath(o);
            if (string.IsNullOrEmpty(path)) continue;

            if (AssetDatabase.IsValidFolder(path))
            {
                foreach (var guid in AssetDatabase.FindAssets("t:Texture", new[] { path }))
                {
                    string p = AssetDatabase.GUIDToAssetPath(guid);
                    if (AssetDatabase.GetMainAssetTypeAtPath(p) != null &&
                        typeof(Texture).IsAssignableFrom(AssetDatabase.GetMainAssetTypeAtPath(p)))
                        result.Add(p);
                }
            }
            else if (o is Texture || o is Sprite)
            {
                result.Add(path);
            }
        }
        return result;
    }

    static bool BuildReverseMap()
    {
        var map = new Dictionary<string, List<string>>();
        var users = AssetDatabase.FindAssets("t:Prefab t:Scene", new[] { "Assets" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.EndsWith(".prefab") || p.EndsWith(".unity"))
            .Distinct()
            .ToArray();

        s_scannedPrefabs = 0;
        s_scannedScenes = 0;
        try
        {
            for (int i = 0; i < users.Length; i++)
            {
                string user = users[i];
                if (i % 20 == 0 && EditorUtility.DisplayCancelableProgressBar(
                        "Texture Usage Finder", $"Đang quét {Path.GetFileName(user)}", (float)i / users.Length))
                {
                    return false;
                }

                if (user.EndsWith(".unity")) s_scannedScenes++;
                else s_scannedPrefabs++;

                foreach (var dep in AssetDatabase.GetDependencies(user, true))
                {
                    if (dep == user) continue;
                    var type = AssetDatabase.GetMainAssetTypeAtPath(dep);
                    if (type == null || !typeof(Texture).IsAssignableFrom(type)) continue;

                    if (!map.TryGetValue(dep, out var list))
                    {
                        list = new List<string>();
                        map[dep] = list;
                    }
                    list.Add(user);
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        s_reverseMap = map;
        return true;
    }

    static bool IsFolder(Object o)
    {
        return o != null && AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(o));
    }
}
#endif
