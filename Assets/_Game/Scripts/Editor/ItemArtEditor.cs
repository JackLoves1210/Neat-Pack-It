using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Chỉnh riêng ảnh từng món trong level đang chơi (phóng / dịch), lưu vào LevelItemConfigSO của level.
/// Cách dùng: Play một level -> mở cửa sổ này -> bấm tên món (hoặc click món trong Scene view) ->
/// gõ số, hoặc kéo bằng W / phóng bằng R ngay trong Scene view (chọn con "art" hoặc gốc Block#..; X và Y riêng được).
/// Mọi món cùng loại đổi theo. Cửa sổ phải đang mở thì thao tác trong Scene view mới được ghi.
/// Số ghi thẳng vào asset nên thoát Play vẫn còn; nút Lưu ghi file xuống đĩa.
/// </summary>
public class ItemArtEditor : EditorWindow
{
    [MenuItem(GameInfo.MenuRoot + "/Item Art Editor", priority = 32)]
    static void Open() => GetWindow<ItemArtEditor>("Item Art");

    Vector2 scroll;

    void OnInspectorUpdate()
    {
        if (Application.isPlaying) SyncFromGizmo();
        Repaint();
    }

    static PuzzleBoardView Board() => Object.FindAnyObjectByType<PuzzleBoardView>();

    static List<BlockView> Views(string defId)
    {
        var list = new List<BlockView>();
        foreach (var v in Object.FindObjectsByType<BlockView>(FindObjectsSortMode.None))
            if (v.isActiveAndEnabled && v.Def != null && (defId == null || v.Def.Id == defId)) list.Add(v);
        return list;
    }

    static BlockView Selected()
    {
        var go = Selection.activeGameObject;
        return go != null ? go.GetComponentInParent<BlockView>() : null;
    }

    /// <summary>Kéo / phóng ảnh món trong Scene view -> đổi số của món đó.</summary>
    static void SyncFromGizmo()
    {
        var v = Selected();
        var board = Board();
        if (v == null || board == null || v.sprite.transform == v.transform) return;
        var cfg = board.Art != null ? board.Art.itemConfig : null;
        var it = cfg != null ? cfg.Get(v.Def.Id) : null;
        if (it == null) return;
        var t = v.sprite.transform;
        // Chọn gốc món (Block#..) rồi phóng bằng R / sửa Scale: lấy scale X của gốc so với BaseScale, rồi trả gốc về như cũ.
        if (Selection.activeGameObject == v.gameObject && !DG.Tweening.DOTween.IsTweening(v.transform)
            && Mathf.Abs(v.transform.localScale.x - v.BaseScale) > 1e-4f && v.BaseScale > 0f)
        {
            float rx = v.transform.localScale.x / v.BaseScale, ry = v.transform.localScale.y / v.BaseScale;
            Undo.RecordObject(cfg, "Edit item art");
            it.scale = Round(v.ArtScale * rx);
            it.scaleY = Round(v.ArtScaleY * ry);
            EditorUtility.SetDirty(cfg);
            ApplyAll(it, board.CellPitch);
            return;
        }
        // Theo local (gốc món có thể đang nhún / phóng khi hover): localPosition * BaseScale = độ dịch world.
        Vector2 off = (Vector2)t.localPosition * v.BaseScale;
        // Con "art" lúc nghỉ có scale (1, ArtScaleY / ArtScale): lệch khỏi đó = người chỉnh đã phóng.
        float sx = t.localScale.x, sy = t.localScale.y, restY = v.ArtScaleY / v.ArtScale;
        if (Mathf.Abs(sx - 1f) < 1e-4f && Mathf.Abs(sy - restY) < 1e-4f && (off - v.ArtOffset).sqrMagnitude < 1e-8f) return;
        Undo.RecordObject(cfg, "Edit item art");
        it.scale = Round(v.ArtScale * sx);
        it.scaleY = Round(v.ArtScale * sy);
        it.offset = new Vector2(Round(off.x / board.CellPitch), Round(off.y / board.CellPitch));
        EditorUtility.SetDirty(cfg);
        ApplyAll(it, board.CellPitch);
    }

    static float Round(float x) => Mathf.Round(x * 1000f) / 1000f;

    Vector2 allOffset;

    /// <summary>Cộng (hoặc đặt) offset cho mọi món của level, áp ngay lên các món đang trên bàn.</summary>
    void OffsetAll(LevelItemConfigSO cfg, float pitch, bool set)
    {
        if (cfg.items == null) return;
        Undo.RecordObject(cfg, set ? "Set all item offsets" : "Add all item offsets");
        foreach (var it in cfg.items)
        {
            if (it == null) continue;
            var o = set ? allOffset : it.offset + allOffset;
            it.offset = new Vector2(Round(o.x), Round(o.y));
            ApplyAll(it, pitch);
        }
        EditorUtility.SetDirty(cfg);
    }

    static void ApplyAll(LevelItemConfigSO.Item it, float pitch)
    {
        foreach (var v in Views(it.defId)) v.SetArtTweak(it.scale, it.offset * pitch, it.scaleY);
    }

    void OnGUI()
    {
        if (!Application.isPlaying)
        {
            EditorGUILayout.HelpBox("Vào Play một level rồi chỉnh ở đây. Ngoài Play thì sửa thẳng file ScriptableObjects/LevelItems/level_###.asset trong Inspector.", MessageType.Info);
            return;
        }
        var board = Board();
        var cfg = board != null && board.Art != null ? board.Art.itemConfig : null;
        if (cfg == null)
        {
            EditorGUILayout.HelpBox("Level này chưa có LevelItemConfig. Chạy Build Game để tạo.", MessageType.Warning);
            return;
        }
        var live = Views(null);
        if (live.Count > 0 && live[0].sprite.transform == live[0].transform)
            EditorGUILayout.HelpBox("Prefab BlockView còn bản cũ (ảnh nằm ở gốc): phóng được nhưng chưa dịch được. Chạy Build Game.", MessageType.Warning);

        using (new EditorGUILayout.HorizontalScope())
        {
            EditorGUILayout.ObjectField(cfg, typeof(LevelItemConfigSO), false);
            if (GUILayout.Button("Lưu", GUILayout.Width(60))) AssetDatabase.SaveAssetIfDirty(cfg);
        }
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Label(new GUIContent("Phóng chung (itemScale)", "Nhân cho ảnh mọi món trong level, trước scale riêng từng món"), GUILayout.Width(200));
            float old = cfg.ItemScale;
            float g = EditorGUILayout.FloatField(old, GUILayout.Width(60));
            if (g > 0.09f && !Mathf.Approximately(g, old))
            {
                Undo.RecordObject(cfg, "Edit item scale");
                cfg.itemScale = Round(g);
                EditorUtility.SetDirty(cfg);
                foreach (var v in Views(null)) v.RescaleFit(cfg.ItemScale / old);
            }
        }
        using (new EditorGUILayout.HorizontalScope())
        {
            GUILayout.Label(new GUIContent("Offset cho tất cả món", "Cộng / đặt offset x, y (theo cỡ một ô) cho mọi món trong level"), GUILayout.Width(200));
            GUILayout.Label("x", GUILayout.Width(12));
            allOffset.x = EditorGUILayout.FloatField(allOffset.x, GUILayout.Width(50));
            GUILayout.Label("y", GUILayout.Width(12));
            allOffset.y = EditorGUILayout.FloatField(allOffset.y, GUILayout.Width(50));
            if (GUILayout.Button(new GUIContent("Cộng", "offset từng món += (x, y)"), GUILayout.Width(55))) OffsetAll(cfg, board.CellPitch, false);
            if (GUILayout.Button(new GUIContent("Đặt", "offset từng món = (x, y)"), GUILayout.Width(55))) OffsetAll(cfg, board.CellPitch, true);
        }
        EditorGUILayout.HelpBox("scale X / Y nhân thêm vào cỡ khớp ô (1 = như cũ). offset theo cỡ một ô, x phải, y lên. " +
                                "Chọn món rồi W để kéo, R để phóng (kéo ô vuông giữa). Chỉ ảnh đổi, ô logic giữ nguyên.", MessageType.None);

        using (new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
        {
            GUILayout.Label("Món", GUILayout.Width(200));
            GUILayout.Label("scale X", GUILayout.Width(60));
            GUILayout.Label("scale Y", GUILayout.Width(60));
            GUILayout.Label("offset x", GUILayout.Width(60));
            GUILayout.Label("offset y", GUILayout.Width(60));
        }
        var sel = Selected();
        var present = new HashSet<string>();
        foreach (var v in live) present.Add(v.Def.Id);

        scroll = EditorGUILayout.BeginScrollView(scroll);
        foreach (var it in cfg.items)
        {
            if (it == null) continue;
            bool here = present.Contains(it.defId);
            using (new EditorGUILayout.HorizontalScope())
            {
                GUI.backgroundColor = sel != null && sel.Def.Id == it.defId ? new Color(0.55f, 0.8f, 1f) : Color.white;
                GUI.enabled = here;
                if (GUILayout.Button(it.defId + (here ? "" : "  (chưa có trên bàn)"), EditorStyles.miniButton, GUILayout.Width(200)))
                {
                    var vs = Views(it.defId);
                    if (vs.Count > 0) { Selection.activeGameObject = vs[0].sprite.gameObject; EditorGUIUtility.PingObject(vs[0].gameObject); }
                }
                GUI.enabled = true;
                GUI.backgroundColor = Color.white;
                EditorGUI.BeginChangeCheck();
                float s = EditorGUILayout.FloatField(it.scale, GUILayout.Width(60));
                float sy = EditorGUILayout.FloatField(it.ScaleY, GUILayout.Width(60));
                float x = EditorGUILayout.FloatField(it.offset.x, GUILayout.Width(60));
                float y = EditorGUILayout.FloatField(it.offset.y, GUILayout.Width(60));
                if (GUILayout.Button("Reset", EditorStyles.miniButton, GUILayout.Width(50))) { s = 1f; sy = 1f; x = 0f; y = 0f; GUI.changed = true; }
                if (EditorGUI.EndChangeCheck())
                {
                    Undo.RecordObject(cfg, "Edit item art");
                    it.scale = s > 0f ? s : 1f;
                    it.scaleY = sy > 0f ? sy : it.scale;
                    it.offset = new Vector2(x, y);
                    EditorUtility.SetDirty(cfg);
                    ApplyAll(it, board.CellPitch);
                }
            }
        }
        EditorGUILayout.EndScrollView();
    }
}
