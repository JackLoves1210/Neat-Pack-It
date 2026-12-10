using System.Collections;
using DG.Tweening;
using UnityEngine;

/// <summary>Khởi tạo app. isInited = true khi dữ liệu và các manager đã sẵn sàng (Loading chờ cờ này).</summary>
public class GameManager : Singleton<GameManager>
{
    public bool isInited;

    void Start()
    {
        Application.targetFrameRate = 60;
        DOTween.SetTweensCapacity(1000, 200);
        StartCoroutine(IEInit());
    }

    IEnumerator IEInit()
    {
        yield return new WaitUntil(() => DataManager.Ins != null && DataManager.Ins.isLoaded);
        if (VibrationManager.Ins != null) VibrationManager.Ins.Init();

        if (LevelManager.Ins == null || LevelManager.Ins.config == null)
            Debug.LogError($"[{GameInfo.Name}] Thiếu LevelManager hoặc GameConfig trong prefab MANAGER — chạy menu {GameInfo.MenuRoot}/Build Game.");

        isInited = true;
    }
}
