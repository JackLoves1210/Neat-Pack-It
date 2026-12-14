#if UNITY_EDITOR
using System;
using UnityEngine;
using UnityEngine.InputSystem;

/// <summary>
/// Phím tắt khi Play trong Editor (bấm lúc Game view đang focus):
///   Ctrl+S  lưu cấu hình đồ của level (LevelItemConfigSO) + decor ending nếu đang hiện
///   Ctrl+R  chơi lại level
///   ← / →   level trước / level sau
/// Phần lưu nằm ở Editor (EditorHotkeysBinder gán SaveHandler). Chỉ có trong Editor, không vào bản build.
/// </summary>
public class EditorHotkeys : MonoBehaviour
{
    /// <summary>Editor gán: lưu rồi trả về thông báo.</summary>
    public static Func<string> SaveHandler;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Create()
    {
        var go = new GameObject("[EditorHotkeys]");
        DontDestroyOnLoad(go);
        go.AddComponent<EditorHotkeys>();
    }

    static bool InLevel => LevelManager.Ins != null && GameController.Ins != null && GameSceneLoader.Ins != null
                           && GameSceneLoader.Ins.currentSceneType == SceneType.GamePlay;

    void Update()
    {
        var k = Keyboard.current;
        if (k == null) return;
        bool ctrl = k.ctrlKey.isPressed;
        if (ctrl && k.sKey.wasPressedThisFrame)
        {
            Debug.Log("[Hotkey] " + (SaveHandler != null ? SaveHandler() : "Chưa có phần lưu (Editor chưa nạp)."));
        }
        else if (ctrl && k.rKey.wasPressedThisFrame)
        {
            if (InLevel) LevelManager.Ins.RetryLevel();
        }
        else if (!ctrl && (k.leftArrowKey.wasPressedThisFrame || k.rightArrowKey.wasPressedThisFrame))
        {
            if (!InLevel) return;
            int step = k.rightArrowKey.wasPressedThisFrame ? 1 : -1;
            int target = LevelManager.Ins.PlayingIndex + step;
            if (target < 0 || target >= LevelManager.Ins.LevelCount) return;
            LevelManager.Ins.CheatJumpToLevel(target);
        }
    }
}
#endif
