#if UNITY_EDITOR
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;

public class AndroidAstcTool : EditorWindow
{
    const string Platform = "Android";

    static readonly TextureImporterFormat[] AstcFormats =
    {
        TextureImporterFormat.ASTC_4x4,
        TextureImporterFormat.ASTC_5x5,
        TextureImporterFormat.ASTC_6x6,
        TextureImporterFormat.ASTC_8x8,
        TextureImporterFormat.ASTC_10x10,
        TextureImporterFormat.ASTC_12x12,
    };
    static readonly string[] AstcLabels = { "ASTC 4x4 (8 bpp)", "ASTC 5x5 (5.1 bpp)", "ASTC 6x6 (3.6 bpp)", "ASTC 8x8 (2 bpp)", "ASTC 10x10 (1.3 bpp)", "ASTC 12x12 (0.9 bpp)" };

    enum RowState { Change, SkipAtlas, SkipOverridden, SkipType }

    class Row
    {
        public string path;
        public int w, h;
        public string current;
        public TextureImporterFormat target;
        public bool fixNpot;
        public long curBytes, newBytes;
        public RowState state;
        public string note;
    }

    readonly List<string> _roots = new List<string> { "Assets/_Game" };
    int _defaultFmt = 2;
    int _largeFmt = 2;
    int _largeThreshold = 1500;
    bool _skipAtlasPacked = true;
    bool _forceOverridden;
    bool _fixNpotForDefault = true;
    bool _showSkipped;
    string _search = "";

    List<Row> _rows;
    Vector2 _scroll;

    [MenuItem("Tools/Core/Android ASTC Tool")]
    public static void Open() => GetWindow<AndroidAstcTool>("Android ASTC").Show();

    [MenuItem("Assets/Core/Android ASTC Tool (folder này)", false, 31)]
    static void OpenForFolder()
    {
        var win = GetWindow<AndroidAstcTool>("Android ASTC");
        win._roots.Clear();
        foreach (var o in Selection.objects)
        {
            string p = AssetDatabase.GetAssetPath(o);
            if (AssetDatabase.IsValidFolder(p)) win._roots.Add(p);
        }
        win._rows = null;
        win.Show();
        win.Scan();
    }

    [MenuItem("Assets/Core/Android ASTC Tool (folder này)", true)]
    static bool OpenForFolderValidate() =>
        Selection.objects.Any(o => AssetDatabase.IsValidFolder(AssetDatabase.GetAssetPath(o)));

    void OnGUI()
    {
        EditorGUILayout.Space(4);
        EditorGUILayout.LabelField("Folder gốc", EditorStyles.boldLabel);
        for (int i = 0; i < _roots.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            _roots[i] = EditorGUILayout.TextField(_roots[i]);
            if (GUILayout.Button("Chọn", GUILayout.Width(50)))
            {
                string abs = EditorUtility.OpenFolderPanel("Chọn folder", _roots[i], "");
                string rel = ToAssetPath(abs);
                if (rel != null) _roots[i] = rel;
            }
            if (GUILayout.Button("X", GUILayout.Width(22))) { _roots.RemoveAt(i); GUIUtility.ExitGUI(); }
            EditorGUILayout.EndHorizontal();
        }
        if (GUILayout.Button("+ Thêm folder", GUILayout.Width(110))) _roots.Add("Assets");

        EditorGUILayout.Space(6);
        EditorGUILayout.LabelField("Cài đặt", EditorStyles.boldLabel);
        _defaultFmt = EditorGUILayout.Popup("Format mặc định", _defaultFmt, AstcLabels);
        EditorGUILayout.BeginHorizontal();
        _largeFmt = EditorGUILayout.Popup("Format ảnh lớn", _largeFmt, AstcLabels);
        _largeThreshold = EditorGUILayout.IntField("cạnh dài ≥", _largeThreshold);
        EditorGUILayout.EndHorizontal();
        _skipAtlasPacked = EditorGUILayout.Toggle("Bỏ qua texture trong SpriteAtlas", _skipAtlasPacked);
        _forceOverridden = EditorGUILayout.Toggle("Ghi đè cả texture đã override", _forceOverridden);
        _fixNpotForDefault = EditorGUILayout.Toggle(new GUIContent("Tắt NPOT scale (type Default)",
            "Texture type Default (vd. Spine) đang bị scale lên lũy thừa 2 → tốn RAM vô ích. ASTC không cần POT."), _fixNpotForDefault);

        EditorGUILayout.Space(6);
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("Scan", GUILayout.Height(26))) Scan();
        GUI.enabled = _rows != null && _rows.Any(r => r.state == RowState.Change);
        if (GUILayout.Button("Apply", GUILayout.Height(26))) Apply();
        GUI.enabled = _rows != null;
        if (GUILayout.Button("Copy CSV", GUILayout.Height(26), GUILayout.Width(80))) CopyCsv();
        GUI.enabled = true;
        EditorGUILayout.EndHorizontal();

        if (_rows == null) return;

        var change = _rows.Where(r => r.state == RowState.Change).ToList();
        long cur = change.Sum(r => r.curBytes), neu = change.Sum(r => r.newBytes);
        EditorGUILayout.HelpBox(
            $"Sẽ đổi: {change.Count} texture   |   ước tính GPU: {Mb(cur)} → {Mb(neu)} (giảm {Mb(cur - neu)})\n" +
            $"Bỏ qua: atlas {Count(RowState.SkipAtlas)}, đã override {Count(RowState.SkipOverridden)}, type {Count(RowState.SkipType)}",
            MessageType.Info);

        EditorGUILayout.BeginHorizontal();
        _showSkipped = EditorGUILayout.ToggleLeft("Hiện cả texture bị bỏ qua", _showSkipped, GUILayout.Width(180));
        _search = EditorGUILayout.TextField(_search, EditorStyles.toolbarSearchField);
        EditorGUILayout.EndHorizontal();

        var view = _rows.Where(r => (_showSkipped || r.state == RowState.Change) &&
                                    (string.IsNullOrEmpty(_search) || r.path.IndexOf(_search, System.StringComparison.OrdinalIgnoreCase) >= 0))
                        .OrderByDescending(r => r.curBytes - r.newBytes).ToList();

        _scroll = EditorGUILayout.BeginScrollView(_scroll);
        int shown = 0;
        foreach (var r in view)
        {
            if (++shown > 500) { EditorGUILayout.LabelField($"... còn {view.Count - 500} dòng (dùng ô tìm kiếm để lọc)"); break; }
            EditorGUILayout.BeginHorizontal();
            if (GUILayout.Button("→", GUILayout.Width(22)))
                EditorGUIUtility.PingObject(AssetDatabase.LoadMainAssetAtPath(r.path));
            string action = r.state == RowState.Change
                ? $"{r.current} → {Short(r.target)}{(r.fixNpot ? " +NPOT" : "")}   {Mb(r.curBytes)} → {Mb(r.newBytes)}"
                : $"[{r.note}] {r.current}";
            EditorGUILayout.LabelField($"{r.w}x{r.h}", GUILayout.Width(80));
            EditorGUILayout.LabelField(action, GUILayout.Width(330));
            EditorGUILayout.LabelField(r.path);
            EditorGUILayout.EndHorizontal();
        }
        EditorGUILayout.EndScrollView();
    }

    int Count(RowState s) => _rows.Count(r => r.state == s);

    void Scan()
    {
        var roots = _roots.Where(AssetDatabase.IsValidFolder).Distinct().ToArray();
        if (roots.Length == 0) { _rows = new List<Row>(); return; }

        var packed = _skipAtlasPacked ? CollectAtlasPackables() : (new HashSet<string>(), new List<string>());
        string[] guids = AssetDatabase.FindAssets("t:Texture2D", roots);
        var rows = new List<Row>(guids.Length);
        try
        {
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                if (i % 50 == 0 && EditorUtility.DisplayCancelableProgressBar("Scan texture", path, (float)i / guids.Length)) break;
                if (!(AssetImporter.GetAtPath(path) is TextureImporter imp)) continue;
                rows.Add(BuildRow(path, imp, packed.Item1, packed.Item2));
            }
        }
        finally { EditorUtility.ClearProgressBar(); }
        _rows = rows;
    }

    Row BuildRow(string path, TextureImporter imp, HashSet<string> packedFiles, List<string> packedFolders)
    {
        imp.GetSourceTextureWidthAndHeight(out int w, out int h);
        var android = imp.GetPlatformTextureSettings(Platform);
        var curFmt = android.overridden ? android.format : imp.GetAutomaticFormat(Platform);
        int maxSize = android.overridden ? android.maxTextureSize : imp.maxTextureSize;

        var row = new Row { path = path, w = w, h = h, current = (android.overridden ? "" : "auto:") + Short(curFmt) };

        bool npot = imp.npotScale != TextureImporterNPOTScale.None && imp.textureType == TextureImporterType.Default;
        row.curBytes = EstimateBytes(w, h, maxSize, npot, imp.mipmapEnabled, curFmt);

        if (imp.textureType == TextureImporterType.Lightmap || imp.textureType == TextureImporterType.DirectionalLightmap ||
            imp.textureType == TextureImporterType.Shadowmask || imp.textureType == TextureImporterType.Cookie ||
            imp.textureShape != TextureImporterShape.Texture2D)
        {
            row.state = RowState.SkipType; row.note = "type " + imp.textureType; return row;
        }
        if (IsPacked(path, packedFiles, packedFolders))
        {
            row.state = RowState.SkipAtlas; row.note = "atlas"; return row;
        }
        if (android.overridden && IsCompressed(android.format) && !_forceOverridden)
        {
            row.state = RowState.SkipOverridden; row.note = "đã override"; return row;
        }

        row.state = RowState.Change;
        row.target = AstcFormats[Mathf.Max(w, h) >= _largeThreshold ? _largeFmt : _defaultFmt];
        row.fixNpot = _fixNpotForDefault && npot;
        row.newBytes = EstimateBytes(w, h, maxSize, npot && !row.fixNpot, imp.mipmapEnabled, row.target);
        return row;
    }

    void Apply()
    {
        var change = _rows.Where(r => r.state == RowState.Change).ToList();
        if (!EditorUtility.DisplayDialog("Android ASTC",
                $"Đổi format Android cho {change.Count} texture và reimport.\n\nNên commit trước để có thể revert bằng git.",
                "Apply", "Hủy")) return;

        int done = 0;
        AssetDatabase.StartAssetEditing();
        try
        {
            foreach (var r in change)
            {
                if (done % 20 == 0 && EditorUtility.DisplayCancelableProgressBar("Áp ASTC", r.path, (float)done / change.Count)) break;
                if (!(AssetImporter.GetAtPath(r.path) is TextureImporter imp)) continue;

                var s = imp.GetPlatformTextureSettings(Platform);
                if (!s.overridden) s.maxTextureSize = imp.maxTextureSize;
                s.overridden = true;
                s.format = r.target;
                s.compressionQuality = (int)TextureCompressionQuality.Normal;
                s.crunchedCompression = false;
                imp.SetPlatformTextureSettings(s);
                if (r.fixNpot) imp.npotScale = TextureImporterNPOTScale.None;
                imp.SaveAndReimport();
                done++;
            }
        }
        finally
        {
            AssetDatabase.StopAssetEditing();
            EditorUtility.ClearProgressBar();
        }
        Debug.Log($"[AndroidAstcTool] Đã áp ASTC cho {done}/{change.Count} texture.");
        Scan();
    }

    static (HashSet<string>, List<string>) CollectAtlasPackables()
    {
        var files = new HashSet<string>();
        var folders = new List<string>();
        var guidRx = new Regex(@"guid:\s*([0-9a-f]{32})");
        var atlasGuids = AssetDatabase.FindAssets("t:SpriteAtlas")
            .Concat(AssetDatabase.FindAssets("glob:\"*.spriteatlasv2\""))
            .Distinct();
        foreach (var g in atlasGuids)
        {
            string atlasPath = AssetDatabase.GUIDToAssetPath(g);
            if (string.IsNullOrEmpty(atlasPath) || !File.Exists(atlasPath)) continue;
            string text = File.ReadAllText(atlasPath);
            int idx = text.IndexOf("packables:");
            if (idx < 0) continue;
            foreach (string line in text.Substring(idx).Split('\n').Skip(1))
            {
                string t = line.Trim();
                if (!t.StartsWith("- {")) break;
                var m = guidRx.Match(t);
                if (!m.Success) continue;
                string p = AssetDatabase.GUIDToAssetPath(m.Groups[1].Value);
                if (string.IsNullOrEmpty(p)) continue;
                if (AssetDatabase.IsValidFolder(p)) folders.Add(p.TrimEnd('/') + "/");
                else files.Add(p);
            }
        }
        return (files, folders);
    }

    static bool IsPacked(string path, HashSet<string> files, List<string> folders) =>
        files.Contains(path) || folders.Any(f => path.StartsWith(f, System.StringComparison.OrdinalIgnoreCase));

    static bool IsCompressed(TextureImporterFormat f) => Bpp(f) < 16f;

    static float Bpp(TextureImporterFormat f)
    {
        switch (f)
        {
            case TextureImporterFormat.ASTC_4x4: case TextureImporterFormat.ASTC_HDR_4x4: return 8f;
            case TextureImporterFormat.ASTC_5x5: case TextureImporterFormat.ASTC_HDR_5x5: return 5.12f;
            case TextureImporterFormat.ASTC_6x6: case TextureImporterFormat.ASTC_HDR_6x6: return 3.56f;
            case TextureImporterFormat.ASTC_8x8: case TextureImporterFormat.ASTC_HDR_8x8: return 2f;
            case TextureImporterFormat.ASTC_10x10: case TextureImporterFormat.ASTC_HDR_10x10: return 1.28f;
            case TextureImporterFormat.ASTC_12x12: case TextureImporterFormat.ASTC_HDR_12x12: return 0.89f;
            case TextureImporterFormat.ETC2_RGBA8: case TextureImporterFormat.ETC2_RGBA8Crunched:
            case TextureImporterFormat.DXT5: case TextureImporterFormat.BC7: return 8f;
            case TextureImporterFormat.ETC2_RGB4: case TextureImporterFormat.ETC_RGB4:
            case TextureImporterFormat.ETC2_RGB4_PUNCHTHROUGH_ALPHA: case TextureImporterFormat.DXT1:
            case TextureImporterFormat.ETC_RGB4Crunched: case TextureImporterFormat.DXT1Crunched: return 4f;
            case TextureImporterFormat.R8: case TextureImporterFormat.Alpha8: return 8f;
            case TextureImporterFormat.RGB24: return 24f;
            case TextureImporterFormat.RGBA16: case TextureImporterFormat.RGB16: case TextureImporterFormat.ARGB16: return 16f;
            case TextureImporterFormat.RGBAHalf: return 64f;
            case TextureImporterFormat.RGBAFloat: return 128f;
            default: return 32f;
        }
    }

    static long EstimateBytes(int w, int h, int maxSize, bool toPot, bool mips, TextureImporterFormat fmt)
    {
        if (w <= 0 || h <= 0) return 0;
        if (toPot) { w = Mathf.NextPowerOfTwo(w); h = Mathf.NextPowerOfTwo(h); }
        if (maxSize > 0)
        {
            float scale = Mathf.Min(1f, (float)maxSize / Mathf.Max(w, h));
            w = Mathf.Max(1, Mathf.RoundToInt(w * scale));
            h = Mathf.Max(1, Mathf.RoundToInt(h * scale));
        }
        double bytes = (double)w * h * Bpp(fmt) / 8.0;
        if (mips) bytes *= 4.0 / 3.0;
        return (long)bytes;
    }

    static string Short(TextureImporterFormat f) => f.ToString().Replace("ASTC_", "ASTC ").Replace("Automatic", "auto");

    static string Mb(long bytes) => (bytes / 1048576.0).ToString("0.0") + "MB";

    static string ToAssetPath(string abs)
    {
        if (string.IsNullOrEmpty(abs)) return null;
        abs = abs.Replace('\\', '/');
        string data = Application.dataPath.Replace('\\', '/');
        if (abs == data) return "Assets";
        return abs.StartsWith(data + "/") ? "Assets" + abs.Substring(data.Length) : null;
    }

    void CopyCsv()
    {
        var sb = new StringBuilder("path,width,height,current,target,state,curMB,newMB\n");
        foreach (var r in _rows)
            sb.AppendLine($"\"{r.path}\",{r.w},{r.h},{r.current},{(r.state == RowState.Change ? Short(r.target) : "")},{r.state}," +
                          $"{r.curBytes / 1048576.0:0.00},{r.newBytes / 1048576.0:0.00}");
        EditorGUIUtility.systemCopyBuffer = sb.ToString();
        ShowNotification(new GUIContent("Đã copy CSV"));
    }
}
#endif
