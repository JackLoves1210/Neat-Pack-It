using DG.Tweening;

/// <summary>Chuyển scene: luồng fade/load ở core (SceneLoaderBase), ở đây map tên scene + dọn dẹp.</summary>
public class GameSceneLoader : SceneLoaderBase<GameSceneLoader, SceneType>
{
    protected override string GetSceneName(SceneType scene) => scene.ToString();

    protected override void BeforeLoadNewScene()
    {
        // Kéo object pool về trước khi scene cũ bị huỷ (object đang nằm dưới parent của scene).
        if (PoolManager.Ins != null) PoolManager.Ins.DespawnAll();
        DOTween.KillAll();
        if (UIManager.Ins != null) UIManager.Ins.CloseAll();
    }
}
