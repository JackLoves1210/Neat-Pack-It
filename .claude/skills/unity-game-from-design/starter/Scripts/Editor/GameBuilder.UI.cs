using Crystal;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builder — prefab UI chung (Resources/UICanvases/&lt;TênClass&gt;.prefab, tên file trùng tên class để
/// UIManager.OpenUI&lt;T&gt;() tự tìm). UI riêng của game thêm ở GameBuilder.Game.cs (CreateGameUIPrefabs).
/// </summary>
public static partial class GameBuilder
{
    static void CreateUIPrefabs(Ctx ctx)
    {
        BuildHud(ctx);
        BuildPopupWin(ctx);
        BuildPopupLose(ctx);
        BuildPopupSetting(ctx);
        CreateGameUIPrefabs(ctx);   // GameBuilder.Game.cs
    }

    /// <summary>Root của một màn UI: stretch + component UICanvas + CanvasGroup.</summary>
    static T NewCanvasRoot<T>(string name) where T : UICanvas
    {
        var go = NewUI(name, null);
        Stretch((RectTransform)go.transform);
        var ui = go.AddComponent<T>();
        ui.rectTransform = (RectTransform)go.transform;
        ui.canvasGroup = go.AddComponent<CanvasGroup>();
        ui.isAnimFadeBg = true;
        return ui;
    }

    static RectTransform NewSafeArea(Transform parent)
    {
        var safe = NewUI("SafeArea", parent);
        Stretch((RectTransform)safe.transform);
        safe.AddComponent<SafeArea>();
        return (RectTransform)safe.transform;
    }

    /// <summary>Khung popup chuẩn: bg đen chặn tap -> SafeArea -> Container -> popup (panel) có title.</summary>
    static RectTransform PopupFrame(UICanvas ui, Vector2 size, string title, Ctx ctx, out TMP_Text titleText)
    {
        var bg = NewUI("bg", ui.transform);
        Stretch((RectTransform)bg.transform);
        AddImage(bg, null, ColOverlay, false);   // Raycast ON: chặn chạm xuyên xuống gameplay

        var safe = NewSafeArea(ui.transform);
        var container = NewUI("Container", safe);
        Stretch((RectTransform)container.transform);

        var popup = NewUI("popup", container.transform);
        Place(popup, Center, Center, Vector2.zero, size);
        AddImage(popup, ctx.uiSliced, ColPanel, true);
        popup.AddComponent<AnimOpenUI>();

        titleText = AddTextAt(popup.transform, "title", title, 64, ColText, TopCenter, new Vector2(0, -110),
            new Vector2(size.x - 120, 160), TextAlignmentOptions.Center, FontStyles.Bold);
        return (RectTransform)popup.transform;
    }

    #region HUD

    static void BuildHud(Ctx ctx)
    {
        var ui = NewCanvasRoot<GamePlay>("GamePlay");
        ui.isAnimFadeBg = false;

        // Vùng chạm gameplay: con ĐẦU TIÊN -> nằm dưới mọi nút
        var input = NewUI("GameInput", ui.transform);
        Stretch((RectTransform)input.transform);
        AddImage(input, null, new Color(0, 0, 0, 0), false);
        input.AddComponent<GameInput>();

        var safe = NewSafeArea(ui.transform);

        // Thanh trên
        var top = NewUI("Top", safe);
        Place(top, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0, -90), new Vector2(0, 180));

        ui.levelText = AddTextAt(top.transform, "level", "Level 1", 64, ColLight, Center, Vector2.zero, new Vector2(500, 100),
            TextAlignmentOptions.Center, FontStyles.Bold);

        var coin = NewUI("coin", top.transform);
        Place(coin, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(190, 0), new Vector2(300, 90));
        AddDecor(coin, ctx.uiSliced, new Color(0, 0, 0, 0.35f), true);
        var coinIcon = NewUI("icon", coin.transform);
        Place(coinIcon, new Vector2(0f, 0.5f), new Vector2(0f, 0.5f), new Vector2(45, 0), new Vector2(70, 70));
        AddDecor(coinIcon, ctx.uiKnob, ColYellow);
        ui.coinText = AddTextAt(coin.transform, "amount", "0", 48, ColLight, new Vector2(0f, 0.5f), new Vector2(175, 0),
            new Vector2(180, 80), TextAlignmentOptions.Left, FontStyles.Bold);

        ui.btnSetting = AddButtonAt(top.transform, "btn-setting", "♪", ColGrey, new Vector2(1f, 0.5f), new Vector2(-90, 0),
            new Vector2(120, 120), ctx, out _, 56);

        // Cheat (Editor / Development build)
        var cheat = NewUI("Cheat", safe);
        Place(cheat, new Vector2(0f, 0f), new Vector2(1f, 0f), new Vector2(0, 90), new Vector2(0, 120));
        ui.cheatGroup = cheat;
        ui.btnCheatWin = AddButtonAt(cheat.transform, "btn-cheat-win", "WIN", ColGreen, Center, new Vector2(-260, 0),
            new Vector2(220, 100), ctx, out _, 40);
        ui.btnCheatLose = AddButtonAt(cheat.transform, "btn-cheat-lose", "LOSE", ColRed, Center, new Vector2(0, 0),
            new Vector2(220, 100), ctx, out _, 40);
        ui.btnCheatReset = AddButtonAt(cheat.transform, "btn-cheat-reset", "RESET", ColGrey, Center, new Vector2(260, 0),
            new Vector2(220, 100), ctx, out _, 40);

        BuildGameHud(ui, safe, ctx);   // GameBuilder.Game.cs

        SavePrefab(ui.gameObject, UICanvasDir + "/GamePlay.prefab");
    }

    #endregion

    #region Popup

    static void BuildPopupWin(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupWin>("PopupWin");
        var popup = PopupFrame(ui, new Vector2(860, 900), "Level 1\nHOÀN THÀNH!", ctx, out ui.titleText);

        var icon = NewUI("icon", popup);
        Place(icon, Center, Center, new Vector2(-110, 20), new Vector2(110, 110));
        AddDecor(icon, ctx.uiKnob, ColYellow);
        ui.rewardText = AddTextAt(popup, "reward", "+10", 80, ColText, Center, new Vector2(85, 20), new Vector2(240, 120),
            TextAlignmentOptions.Left, FontStyles.Bold);

        ui.btnNext = AddButtonAt(popup, "btn-next", "TIẾP TỤC", ColGreen, BottomCenter, new Vector2(0, 140),
            new Vector2(520, 150), ctx, out _, 56);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupWin.prefab");
    }

    static void BuildPopupLose(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupLose>("PopupLose");
        var popup = PopupFrame(ui, new Vector2(860, 860), "Level 1\nTHẤT BẠI", ctx, out ui.titleText);

        ui.reasonText = AddTextAt(popup, "reason", "", 44, ColText, Center, new Vector2(0, 20), new Vector2(720, 200));

        ui.btnRetry = AddButtonAt(popup, "btn-retry", "CHƠI LẠI", ColYellow, BottomCenter, new Vector2(0, 140),
            new Vector2(520, 150), ctx, out _, 56);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupLose.prefab");
    }

    static void BuildPopupSetting(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupSetting>("PopupSetting");
        var popup = PopupFrame(ui, new Vector2(820, 980), "CÀI ĐẶT", ctx, out _);

        ui.btnMusic = AddButtonAt(popup, "btn-music", "Nhạc: BẬT", ColGrey, Center, new Vector2(0, 150),
            new Vector2(600, 130), ctx, out ui.musicLabel, 48);
        ui.btnSound = AddButtonAt(popup, "btn-sound", "Âm thanh: BẬT", ColGrey, Center, new Vector2(0, -10),
            new Vector2(600, 130), ctx, out ui.soundLabel, 48);
        ui.btnVibrate = AddButtonAt(popup, "btn-vibrate", "Rung: BẬT", ColGrey, Center, new Vector2(0, -170),
            new Vector2(600, 130), ctx, out ui.vibrateLabel, 48);
        ui.btnClose = AddButtonAt(popup, "btn-close", "ĐÓNG", ColRed, BottomCenter, new Vector2(0, 110),
            new Vector2(420, 130), ctx, out _, 48);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupSetting.prefab");
    }

    #endregion
}
