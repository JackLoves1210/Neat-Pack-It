using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// Ván chơi trong scene GamePlay (không DontDestroyOnLoad). Đây là KHUNG: viết lại theo game.
///
/// Trách nhiệm:
///   StartLevel  : dọn level cũ -> đọc dữ liệu level -> Rules.Reset -> dựng view (spawn qua pool).
///   Input       : GameInput chuyển chạm vào đây (đã lọc khi có popup / đang animation).
///   Sau mỗi thao tác: hỏi Rules kết quả -> chạy animation -> CheckEnd -> LevelManager.Win()/Lose().
/// Luật chơi KHÔNG viết ở đây — để trong Scripts/Core/Rules (C# thuần, dùng chung với simulator).
///
/// Bản khung chỉ có demo: chạm để sinh TapVfx (kiểm tra pool + input). Nút WIN/LOSE trên HUD (cheat) kết thúc level.
/// </summary>
public class GameController : Singleton<GameController>
{
    [Tooltip("Parent cho object spawn theo level (con của World trong scene)")]
    public Transform levelRoot;

    /// <summary>Đang chạy animation: chặn input cho tới khi xong.</summary>
    public bool IsBusy { get; private set; }

    readonly List<(PoolType type, GameObject go)> spawned = new List<(PoolType, GameObject)>();

    public void StartLevel(int levelIndex, TextAsset levelJson)
    {
        ClearLevel();
        IsBusy = false;
        // TODO(game): parse levelJson -> model -> Rules.Reset(model) -> dựng bàn bằng Spawn(...)
    }

    /// <summary>Chạm trong vùng chơi, toạ độ world.</summary>
    public void OnPointerDown(Vector2 worldPos)
    {
        if (!CanInput) return;
        // TODO(game): chọn object dưới ngón tay -> Rules.TryAction(...) -> animation -> CheckEnd()
        var vfx = Spawn<TapVfx>(PoolType.TapVfx, worldPos);
        if (vfx != null) vfx.Play(() => Despawn(PoolType.TapVfx, vfx.gameObject));
        SoundManager.Play(SFXType.Click);
    }

    public void OnPointerUp(Vector2 worldPos)
    {
    }

    public void OnDrag(Vector2 worldPos)
    {
    }

    /// <summary>Gọi sau khi animation của một thao tác kết thúc.</summary>
    void CheckEnd()
    {
        // TODO(game): if (rules.IsWin) LevelManager.Ins.Win(); else if (rules.IsLose) LevelManager.Ins.Lose("lý do");
    }

    bool CanInput => !IsBusy
                     && LevelManager.Ins != null && LevelManager.Ins.IsPlaying
                     && !GameCoreBindings.IsInputLocked;

    #region Pool helper — mọi object theo level đi qua đây để ClearLevel dọn được hết

    T Spawn<T>(PoolType type, Vector2 position) where T : Component
    {
        var parent = levelRoot != null ? levelRoot : transform;
        var comp = PoolManager.Ins.SpawnUnder<T>(type, parent, position, Quaternion.identity, Vector3.one);
        if (comp != null) spawned.Add((type, comp.gameObject));
        return comp;
    }

    void Despawn(PoolType type, GameObject go)
    {
        if (go == null) return;
        spawned.RemoveAll(s => s.go == go);
        PoolManager.Ins.Despawn(type, go);
    }

    void ClearLevel()
    {
        foreach (var (type, go) in spawned)
        {
            if (go != null) PoolManager.Ins.Despawn(type, go);
        }
        spawned.Clear();
    }

    #endregion
}
