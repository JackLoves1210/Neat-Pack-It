using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using DG.Tweening;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Chỉnh tay decor ending (trang trí gắn cố định vào hộp lúc thắng) rồi lưu lại.
/// Cách dùng: Play một level -> thắng (hoặc Setting -> WIN) -> lúc decor đã hiện, mở cửa sổ này.
/// Kéo / xoay / phóng món ngay trong Scene view (W / E / R) hoặc sửa số trong bảng; Front + Order đổi lớp vẽ.
/// "Lưu" ghi vào decor_layout.json của level (4b_trang_tri_gan_hop) và LevelArt (winDecorFixed): không cần Build lại.
/// Bớt món: bấm "Xoá" ở dòng món (hoặc xoá / tắt GameObject trong Hierarchy) rồi Lưu: món bị gỡ khỏi json + LevelArt
/// (hỏi lại trước khi ghi; bản json cũ được chép vào _art_backup/decor_editor, file ảnh giữ nguyên).
/// </summary>
public class EndingDecorEditor : EditorWindow
{
    [MenuItem(GameInfo.MenuRoot + "/Ending Decor Editor", priority = 30)]
    static void Open() => GetWindow<EndingDecorEditor>("Ending Decor");

    const string JsonName = "decor_layout.json";
    const string BackupDir = "_art_backup/decor_editor";

    Vector2 scroll;
    string status;

    struct Data { public Vector2 pos; public float width, rotation; public bool front; public int order; }

    void OnInspectorUpdate() => Repaint();
    void OnSelectionChange() => Repaint();

    void OnGUI()
    {
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Vào Play, thắng một level (hoặc Setting -> WIN) và chờ decor hiện ra, rồi chỉnh ở đây.", MessageType.Info);
            return;
        }
        var tags = Tags();
        if (tags.Count == 0 || !Frame(out var c, out var W, out var ws))
        {
            EditorGUILayout.HelpBox("Chưa thấy decor ending trong màn thắng. Level này cần có 4b_trang_tri_gan_hop/decor_layout.json.", MessageType.Info);
            return;
        }
        var art = tags[0].art;
        EditorGUILayout.LabelField("Level", art != null ? art.name : "?", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("JSON", JsonPath(art) ?? "(không tìm thấy)", EditorStyles.miniLabel);
        EditorGUILayout.HelpBox("x / y / width theo bề ngang thân hộp, gốc = tâm hộp, y lên. Rotation độ, dương = ngược chiều kim đồng hồ. " +
                                "Front = vẽ đè lên hộp; Order lớn vẽ trên. Phóng bằng R thì kéo ô vuông giữa (đều 2 chiều).", MessageType.None);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("Dừng animation")) foreach (var t in tags) Freeze(t);
            if (GUILayout.Button("Về như đã lưu")) foreach (var t in tags) Apply(t, FromAsset(t), c, W, ws);
            if (GUILayout.Button("Nạp lại từ json"))
            {
                // json sửa ngoài (Art / tay) -> nạp vào LevelArt rồi xếp lại các món đang hiện.
                int before = art.winDecorFixed.Length;
                GameBuilder.ImportDecorJson(art);
                if (art.winDecorFixed.Length != before) status = "Số món trong json đã đổi: thắng lại level để thấy đủ món.";
                else { status = "Đã nạp json vào " + art.name; foreach (var t in tags) { Freeze(t); Apply(t, FromAsset(t), c, W, ws); } }
            }
            GUI.backgroundColor = new Color(0.6f, 1f, 0.6f);
            if (GUILayout.Button("Lưu (json + LevelArt)", GUILayout.Height(24))) status = Save(tags, c, W, ws);
            GUI.backgroundColor = Color.white;
        }
        if (!string.IsNullOrEmpty(status)) EditorGUILayout.HelpBox(status, MessageType.None);

        using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
        {
            GUILayout.Label("Món", GUILayout.Width(170));
            GUILayout.Label("Front", GUILayout.Width(40));
            GUILayout.Label("Order", GUILayout.Width(50));
            GUILayout.Label("x", GUILayout.Width(60));
            GUILayout.Label("y", GUILayout.Width(60));
            GUILayout.Label("width", GUILayout.Width(60));
            GUILayout.Label("rotation", GUILayout.Width(60));
        }
        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (var t in tags)
        {
            var d = Read(t, c, W, ws);
            bool sel = Selection.activeGameObject == t.gameObject;
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.backgroundColor = sel ? new Color(0.55f, 0.8f, 1f) : Color.white;
                var sr = t.GetComponentInChildren<SpriteRenderer>();
                if (GUILayout.Button($"{t.index}. {(sr != null && sr.sprite != null ? sr.sprite.name : t.name)}", EditorStyles.miniButton, GUILayout.Width(170)))
                {
                    Selection.activeGameObject = t.gameObject;
                    EditorGUIUtility.PingObject(t.gameObject);
                }
                GUI.backgroundColor = Color.white;
                EditorGUI.BeginChangeCheck();
                d.front = EditorGUILayout.Toggle(d.front, GUILayout.Width(40));
                d.order = EditorGUILayout.IntField(d.order, GUILayout.Width(50));
                d.pos.x = EditorGUILayout.FloatField(d.pos.x, GUILayout.Width(60));
                d.pos.y = EditorGUILayout.FloatField(d.pos.y, GUILayout.Width(60));
                d.width = EditorGUILayout.FloatField(d.width, GUILayout.Width(60));
                d.rotation = EditorGUILayout.FloatField(d.rotation, GUILayout.Width(60));
                if (EditorGUI.EndChangeCheck())
                {
                    Freeze(t);
                    Apply(t, d, c, W, ws);
                }
                GUI.backgroundColor = new Color(1f, 0.7f, 0.7f);
                if (GUILayout.Button("Xoá", EditorStyles.miniButton, GUILayout.Width(40)))
                {
                    t.transform.DOKill(true);
                    Object.Destroy(t.gameObject);
                    status = "Đã xoá trên màn. Bấm Lưu để gỡ món khỏi json + LevelArt.";
                    GUIUtility.ExitGUI();
                }
                GUI.backgroundColor = Color.white;
            }
        }
        EditorGUILayout.EndScrollView();
    }

    #region Đọc / ghi món trong scene

    static List<WinDecorTag> Tags()
    {
        var list = new List<WinDecorTag>(Object.FindObjectsByType<WinDecorTag>(FindObjectsSortMode.None));
        list.RemoveAll(t => t == null || t.art == null || t.index < 0);
        list.Sort((a, b) => a.index.CompareTo(b.index));
        return list;
    }

    /// <summary>Gốc toạ độ (tâm thân hộp) và bề ngang thân hộp W, như WinSequence.SpawnFixedDecor.</summary>
    static bool Frame(out Vector2 c, out float W, out WinSequence ws)
    {
        c = Vector2.zero; W = 1f;
        ws = Object.FindAnyObjectByType<WinSequence>();
        var board = Object.FindAnyObjectByType<PuzzleBoardView>();
        if (board == null) return false;
        var body = WinSequence.BoxBody(board, board.ContentBounds(false));
        c = body.center; W = Mathf.Max(0.01f, body.size.x);
        return true;
    }

    static int BackOrder(WinSequence ws) => ws != null ? ws.fixedBackOrder : -80;
    static int FrontOrder(WinSequence ws) => ws != null ? ws.fixedFrontOrder : 45;

    static void Freeze(WinDecorTag t)
    {
        DOTween.Kill(t.transform, true);
        foreach (var sr in t.GetComponentsInChildren<SpriteRenderer>())
        {
            DOTween.Kill(sr, true);
            var col = sr.color; col.a = 1f; sr.color = col;
        }
    }

    static Data Read(WinDecorTag t, Vector2 c, float W, WinSequence ws)
    {
        var sr = t.GetComponentInChildren<SpriteRenderer>();
        var d = new Data();
        if (sr == null || sr.sprite == null) return d;
        var b = sr.sprite.bounds;
        // Món thường: gốc go = tâm món. Món treo (ảnh là con): tâm ảnh = TransformPoint(tâm sprite).
        Vector2 world = sr.transform == t.transform ? (Vector2)t.transform.position : (Vector2)sr.transform.TransformPoint(b.center);
        d.pos = (world - c) / W;
        d.width = Mathf.Abs(sr.transform.lossyScale.x) * b.size.x / W;
        d.rotation = Mathf.DeltaAngle(0f, t.transform.eulerAngles.z);
        int back = BackOrder(ws), front = FrontOrder(ws);
        d.front = Mathf.Abs(sr.sortingOrder - front) < Mathf.Abs(sr.sortingOrder - back);
        d.order = sr.sortingOrder - (d.front ? front : back);
        return d;
    }

    static void Apply(WinDecorTag t, Data d, Vector2 c, float W, WinSequence ws)
    {
        var sr = t.GetComponentInChildren<SpriteRenderer>();
        if (sr == null || sr.sprite == null) return;
        var b = sr.sprite.bounds;
        float k = d.width * W / Mathf.Max(0.01f, b.size.x);
        var rot = Quaternion.Euler(0f, 0f, d.rotation);
        Vector3 pos = c + d.pos * W;
        Undo.RecordObjects(new Object[] { t.transform, sr.transform, sr }, "Edit ending decor");
        if (sr.transform == t.transform)
        {
            t.transform.localScale = new Vector3(k, k, 1f);
        }
        else
        {
            var art = t.art.winDecorFixed[t.index];
            Vector3 hookLocal = b.min + Vector3.Scale(b.size, (Vector3)art.hook) - b.center;
            pos += rot * (hookLocal * k);
            sr.transform.localPosition = -(hookLocal + b.center) * k;
            sr.transform.localScale = new Vector3(k, k, 1f);
        }
        t.transform.position = new Vector3(pos.x, pos.y, t.transform.position.z);
        t.transform.rotation = rot;
        sr.sortingOrder = (d.front ? FrontOrder(ws) : BackOrder(ws)) + d.order;
    }

    static Data FromAsset(WinDecorTag t)
    {
        var f = t.art.winDecorFixed[t.index];
        return new Data { pos = f.pos, width = f.width, rotation = f.rotation, front = f.front, order = f.order };
    }

    #endregion

    #region Lưu

    [System.Serializable] class ItemJson
    {
        public string sprite; public float x, y, width, rotation; public bool front; public int order;
        public float swing, hookX = 0.5f, hookY = 0.95f;
    }
    [System.Serializable] class FileJson { public string _note; public ItemJson[] items; }

    static string JsonPath(LevelArtSO art)
    {
        if (art == null || art.winDecorFixed == null) return null;
        foreach (var f in art.winDecorFixed)
            if (f != null && f.sprite != null)
            {
                string dir = Path.GetDirectoryName(AssetDatabase.GetAssetPath(f.sprite)).Replace('\\', '/');
                string p = $"{dir}/{JsonName}";
                if (File.Exists(p)) return p;
                p = $"{Path.GetDirectoryName(dir)}/4b_trang_tri_gan_hop/{JsonName}";
                if (File.Exists(p)) return p;
            }
        return null;
    }

    /// <summary>Lưu decor ending đang hiện (nếu có). null = không có decor trên màn.</summary>
    public static string SaveShowing()
    {
        var tags = Tags();
        if (tags.Count == 0 || !Frame(out var c, out var W, out var ws)) return null;
        return Save(tags, c, W, ws);
    }

    static string Save(List<WinDecorTag> tags, Vector2 c, float W, WinSequence ws)
    {
        var art = tags[0].art;
        string path = JsonPath(art);
        if (path == null) return "Không tìm thấy decor_layout.json của level này.";
        var file = JsonUtility.FromJson<FileJson>(File.ReadAllText(path));
        if (file?.items == null) return $"Không đọc được {path}.";

        // Món thứ k trong winDecorFixed = món thứ k trong json có ảnh (Build bỏ qua món thiếu ảnh).
        string dir = Path.GetDirectoryName(path).Replace('\\', '/');
        string levelDir = Path.GetDirectoryName(dir).Replace('\\', '/');
        var map = new List<int>();
        var sprites = new List<Sprite>();
        for (int i = 0; i < file.items.Length; i++)
        {
            var sprite = GameBuilder.LoadFixedDecorSprite(levelDir, file.items[i].sprite);
            if (sprite == null) continue;
            map.Add(i);
            sprites.Add(sprite);
        }
        if (map.Count != art.winDecorFixed.Length)
        {
            return "decor_layout.json đã khác LevelArt (số món không khớp). Build Game lại rồi chỉnh.";
        }
        for (int k = 0; k < map.Count; k++)
        {
            var f = art.winDecorFixed[k];
            if (f == null || f.sprite != sprites[k])
            {
                return $"Món {k} trong json ({file.items[map[k]].sprite}) khác LevelArt. Build Game lại rồi chỉnh.";
            }
        }

        // Món không còn trên màn (bấm Xoá / xoá hay tắt GameObject) = bỏ khỏi decor.
        var present = new HashSet<int>();
        foreach (var t in tags) if (t.art == art) present.Add(t.index);
        var removed = new List<int>();
        for (int k = 0; k < map.Count; k++) if (!present.Contains(k)) removed.Add(k);
        if (removed.Count > 0)
        {
            var names = new StringBuilder();
            foreach (int k in removed) names.Append("\n• ").Append(file.items[map[k]].sprite);
            if (!EditorUtility.DisplayDialog("Bớt decor ending",
                    $"{removed.Count} món không còn trên màn sẽ bị gỡ khỏi decor_layout.json và {art.name}:{names}\n\nBản json cũ được chép vào {BackupDir}.",
                    "Gỡ và lưu", "Huỷ"))
                return "Đã huỷ, chưa lưu gì.";
        }

        foreach (var t in tags)
        {
            if (t.art != art || t.index >= map.Count) continue;
            var d = Read(t, c, W, ws);
            d.pos.x = R(d.pos.x); d.pos.y = R(d.pos.y); d.width = R(d.width); d.rotation = Mathf.Round(d.rotation * 10f) / 10f;
            var it = file.items[map[t.index]];
            it.x = d.pos.x; it.y = d.pos.y; it.width = d.width; it.rotation = d.rotation; it.front = d.front; it.order = d.order;
            var f = art.winDecorFixed[t.index];
            f.pos = d.pos; f.width = d.width; f.rotation = d.rotation; f.front = d.front; f.order = d.order;
        }
        if (removed.Count > 0)
        {
            var drop = new HashSet<int>();
            foreach (int k in removed) drop.Add(map[k]);
            var keepItems = new List<ItemJson>();
            for (int i = 0; i < file.items.Length; i++) if (!drop.Contains(i)) keepItems.Add(file.items[i]);
            file.items = keepItems.ToArray();
            Undo.RecordObject(art, "Remove ending decor");
            var keepFixed = new List<LevelArtSO.FixedDecor>();
            var newIndex = new Dictionary<int, int>();
            for (int k = 0; k < art.winDecorFixed.Length; k++)
                if (present.Contains(k)) { newIndex[k] = keepFixed.Count; keepFixed.Add(art.winDecorFixed[k]); }
            art.winDecorFixed = keepFixed.ToArray();
            foreach (var t in tags) if (t.art == art && newIndex.TryGetValue(t.index, out int ni)) t.index = ni;
        }

        Directory.CreateDirectory(BackupDir);
        string level = Path.GetFileName(Path.GetDirectoryName(dir));
        File.Copy(path, $"{BackupDir}/{level}_{System.DateTime.Now:yyyyMMdd_HHmmss}.json", true);
        File.WriteAllText(path, ToJson(file), new UTF8Encoding(false));
        EditorUtility.SetDirty(art);
        AssetDatabase.SaveAssetIfDirty(art);
        AssetDatabase.ImportAsset(path);
        return $"Đã lưu {tags.Count} món vào {path} và {art.name}" + (removed.Count > 0 ? $" (gỡ {removed.Count} món)" : "") + $". Bản cũ: {BackupDir}/";
    }

    static float R(float v) => Mathf.Round(v * 1000f) / 1000f;
    static string F(float v) => v.ToString("0.###", CultureInfo.InvariantCulture);
    static string Q(string s) => "\"" + (s ?? "").Replace("\\", "\\\\").Replace("\"", "\\\"").Replace("\n", "\\n") + "\"";

    /// <summary>Giữ kiểu file của Art: _note trên cùng, mỗi món một dòng; swing / hook chỉ ghi khi có treo.</summary>
    static string ToJson(FileJson file)
    {
        var sb = new StringBuilder("{\n");
        if (!string.IsNullOrEmpty(file._note)) sb.Append("  \"_note\": ").Append(Q(file._note)).Append(",\n");
        sb.Append("  \"items\": [\n");
        for (int i = 0; i < file.items.Length; i++)
        {
            var it = file.items[i];
            sb.Append("    {\"sprite\": ").Append(Q(it.sprite))
              .Append(", \"x\": ").Append(F(it.x)).Append(", \"y\": ").Append(F(it.y))
              .Append(", \"width\": ").Append(F(it.width)).Append(", \"rotation\": ").Append(F(it.rotation))
              .Append(", \"front\": ").Append(it.front ? "true" : "false").Append(", \"order\": ").Append(it.order);
            if (it.swing > 0f)
                sb.Append(", \"swing\": ").Append(F(it.swing)).Append(", \"hookX\": ").Append(F(it.hookX)).Append(", \"hookY\": ").Append(F(it.hookY));
            sb.Append(i < file.items.Length - 1 ? "},\n" : "}\n");
        }
        sb.Append("  ]\n}\n");
        return sb.ToString();
    }

    #endregion
}
