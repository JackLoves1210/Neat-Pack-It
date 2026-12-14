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
            EditorUtility.SetDirty(cfg);
            AssetDatabase.SaveAssetIfDirty(cfg);
            parts.Add("Đã lưu cấu hình đồ " + cfg.name);
        }
        string decor = EndingDecorEditor.SaveShowing();
        if (decor != null) parts.Add(decor);
        string msg = parts.Count > 0 ? string.Join(" | ", parts) : "Không có gì để lưu (chưa vào level).";
        var gameView = EditorWindow.focusedWindow;
        if (gameView != null) gameView.ShowNotification(new GUIContent(parts.Count > 0 ? "Đã lưu" : "Không có gì để lưu"), 1.5f);
        return msg;
    }
}
