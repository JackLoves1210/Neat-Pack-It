using TMPro;
using UnityEngine;

/// <summary>
/// Builder — phần RIÊNG của game. Skill unity-game-from-design viết lại file này theo GDD + art:
///   LoadGameArt        : nạp sprite art thật (Art("Items/apple.png", placeholder)) vào ctx.
///   ConfigureGameConfig: điền GameConfig lần đầu (level json, tham chiếu sprite) — không ghi đè số designer đã chỉnh.
///   CreatePoolPrefabs  : mọi object spawn nhiều lần -> prefab ở Prefabs/Pool + ctx.poolPrefabs[PoolType.X].
///   BuildWorld         : nền, bàn chơi tĩnh trong scene GamePlay, gán tham chiếu cho GameController.
///   BuildGameHud / CreateGameUIPrefabs: HUD và popup riêng.
/// Bản khung chỉ có TapVfx để thử pool + input.
/// </summary>
public static partial class GameBuilder
{
    partial class Ctx
    {
        // Sprite art của game, VD: public Sprite background; public Sprite[] items;
    }

    static void LoadGameArt(Ctx ctx)
    {
        // VD: ctx.background = Art("Backgrounds/bg_main.png", ctx.square);
    }

    static void ConfigureGameConfig(Ctx ctx)
    {
        var cfg = ctx.gameConfig;
        // Level: luôn đồng bộ theo file trong Assets/_Game/Levels (thứ tự theo tên file).
        cfg.levels = LoadLevelJsons();
        UnityEditor.EditorUtility.SetDirty(cfg);
    }

    static void CreatePoolPrefabs(Ctx ctx)
    {
        // TapVfx: vòng tròn loang khi chạm
        {
            var go = new GameObject("TapVfx");
            var sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = ctx.circle;
            sr.color = new Color(1f, 1f, 1f, 0.8f);
            sr.sortingOrder = 50;
            go.AddComponent<TapVfx>().sprite = sr;
            ctx.poolPrefabs[PoolType.TapVfx] = SavePrefab(go, PoolPrefabDir + "/TapVfx.prefab");
        }
    }

    static void BuildWorld(Ctx ctx, Transform world, GameController controller)
    {
        // Khung vùng chơi 1080x1920 (world 10.8 x 19.2) để thấy rõ trên mọi tỉ lệ màn hình. Thay bằng nền art thật.
        NewSprite("PlayArea", world, ctx.square, new Color(1f, 1f, 1f, 0.04f), -100, Vector2.zero,
            new Vector2(GameInfo.RefWidth / 100f, GameInfo.RefHeight / 100f));
    }

    static void BuildGameHud(GamePlay ui, RectTransform safe, Ctx ctx)
    {
        AddTextAt(safe, "hint", "Chạm để thử input · WIN/LOSE để thử vòng level", 36, new Color(1f, 1f, 1f, 0.6f),
            Center, new Vector2(0, 0), new Vector2(900, 120), TextAlignmentOptions.Center);
    }

    static void CreateGameUIPrefabs(Ctx ctx)
    {
    }
}
