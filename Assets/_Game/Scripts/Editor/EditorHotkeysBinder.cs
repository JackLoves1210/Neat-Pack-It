using UnityEditor;
using UnityEngine;

/// <summary>Gán phần lưu cho phím Ctrl+S lúc Play (EditorHotkeys): cấu hình đồ của level + decor ending nếu đang hiện.</summary>
[InitializeOnLoad]
static class EditorHotkeysBinder
{
    static EditorHotkeysBinder() => EditorHotkeys.SaveHandler = SaveAll;

    static string SaveAll()
    {
        var parts = new System.Collections.Generic.List<string>();
        var board = Object.FindAnyObjectByType<PuzzleBoardView>();
        var cfg = board != null && board.Art != null ? board.Art.itemConfig : null;
        if (cfg != null)
        {
            // Nền đã kéo / phóng lúc Play (object Background) -> lưu phóng / dịch vào cấu hình level.
            if (board.TryReadBackgroundTweak(out float bgScale, out Vector2 bgOff))
            {
                cfg.backgroundScale = Mathf.Round(bgScale * 1000f) / 1000f;
                cfg.backgroundOffset = new Vector2(Mathf.Round(bgOff.x * 1000f) / 1000f, Mathf.Round(bgOff.y * 1000f) / 1000f);
            }
            EditorUtility.SetDirty(cfg);
            AssetDatabase.SaveAssetIfDirty(cfg);
            parts.Add("Đã lưu cấu hình đồ " + cfg.name);
        }
        if (board != null && SaveOverlayLayout(board) > 0) parts.Add("Da luu cau hinh overlay va Win Reveal " + board.Art.name);
        string decor = EndingDecorEditor.SaveShowing();
        if (decor != null) parts.Add(decor);
        string msg = parts.Count > 0 ? string.Join(" | ", parts) : "Không có gì để lưu (chưa vào level).";
        var gameView = EditorWindow.focusedWindow;
        if (gameView != null) gameView.ShowNotification(new GUIContent(parts.Count > 0 ? "Đã lưu" : "Không có gì để lưu"), 1.5f);
        return msg;
    }

    static int SaveOverlayLayout(PuzzleBoardView board)
    {
        var art = board.Art;
        if (art == null || art.container == null || art.containerWidth <= 0f) return 0;
        float factor = art.containerWidth / art.container.bounds.size.x;
        int changed = 0;
        foreach (var (overlay, visual) in board.OverlayViews())
        {
            Vector2 center = visual.position;
            float scale = visual.localScale.x / factor;
            float scaleY = visual.localScale.y / factor;
            if (scale <= 0f || scaleY <= 0f) continue;
            float oldScale = overlay.scale > 0f ? overlay.scale : 1f;
            float oldScaleY = overlay.scaleY > 0f ? overlay.scaleY : oldScale;
            var reveal = visual.GetComponent<WinRevealDecor>();
            bool revealOnWin = reveal != null && reveal.enabled;
            float ghostAlpha = revealOnWin ? Mathf.Clamp01(reveal.ghostAlpha) : 0f;
            bool revealChanged = revealOnWin != (overlay.revealOnWin || overlay.ghostAlpha > 0f) ||
                                 !Mathf.Approximately(ghostAlpha, overlay.ghostAlpha);
            if ((center - overlay.center).sqrMagnitude < 0.00000001f &&
                Mathf.Approximately(scale, oldScale) && Mathf.Approximately(scaleY, oldScaleY) && !revealChanged) continue;
            if (changed == 0) Undo.RecordObject(art, "Save level overlay layout");
            overlay.center = center;
            overlay.scale = scale;
            overlay.scaleY = Mathf.Approximately(scale, scaleY) ? 0f : scaleY;
            overlay.revealOnWin = revealOnWin;
            overlay.ghostAlpha = ghostAlpha;
            if (revealChanged && !board.Rules.IsWin)
            {
                if (revealOnWin) reveal.ResetOpacity();
                else if (visual.TryGetComponent<SpriteRenderer>(out var renderer))
                {
                    var color = renderer.color;
                    color.a = 1f;
                    renderer.color = color;
                }
            }
            changed++;
        }
        if (changed > 0)
        {
            EditorUtility.SetDirty(art);
            AssetDatabase.SaveAssetIfDirty(art);
        }
        return changed;
    }
}
