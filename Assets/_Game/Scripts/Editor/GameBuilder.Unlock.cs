using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builder — popup mở khoá sớm level bằng xem quảng cáo (art: Art/UI/10_Trang_chu_Home/8_unlock).</summary>
public static partial class GameBuilder
{
    const string UnlockArtDir = "10_Trang_chu_Home/8_unlock/";
    const float UnlockPanelScale = 1.2f;
    // Ô ảnh trong suốt của unlock_frame.png (516x426): tâm lệch (-2, +2.5) px so với tâm ảnh, cỡ 423x342 px.
    static readonly Vector2 UnlockWindowOffsetPx = new Vector2(-2f, 2.5f);
    static readonly Vector2 UnlockWindowPx = new Vector2(423f, 342f);
    const float ThumbAspect = 436f / 368f;

    static void BuildPopupUnlock(Ctx ctx)
    {
        Sprite panel = UI(ctx, UnlockArtDir + "unlock_panel.png");
        Sprite title = UI(ctx, UnlockArtDir + "unlock_title.png");
        Sprite close = UI(ctx, UnlockArtDir + "unlock_close.png");
        Sprite button = UI(ctx, UnlockArtDir + "unlock_button.png");
        Sprite video = UI(ctx, UnlockArtDir + "unlock_video.png");
        Sprite frame = UI(ctx, UnlockArtDir + "unlock_frame.png");
        Sprite padlock = UI(ctx, UnlockArtDir + "unlock_padlock.png");

        var ui = NewCanvasRoot<PopupUnlock>("PopupUnlock");
        ui.defaultThumb = ctx.thumbDefault;
        var popup = ArtPopup(ui, panel, UnlockPanelScale, new Vector2(0, 0));   // 774 x 1051

        // Ảnh level nằm SAU khung: phủ kín ô ảnh, phần thừa nằm dưới viền khung.
        Vector2 framePos = new Vector2(0, 150);
        float fs = UnlockPanelScale;
        Vector2 window = UnlockWindowPx * fs;
        float w = window.x + 4f;
        Vector2 thumbSize = new Vector2(w, Mathf.Max(window.y + 4f, w / ThumbAspect));
        var thumbGo = NewUI("thumb", popup);
        Place(thumbGo, Center, Center, framePos + UnlockWindowOffsetPx * fs, thumbSize);
        ui.thumb = AddImage(thumbGo, ctx.thumbDefault, Color.white, false);
        ui.thumb.raycastTarget = false;
        ArtImage(popup, "frame", frame, Center, framePos, fs);
        ArtImage(popup, "padlock", padlock, Center, framePos + new Vector2(268, -205), 0.6f);

        var plate = ArtImage(popup, "title-plate", title, Center, new Vector2(0, 520), 1.15f);
        ui.titleText = Txt(plate.transform, "title", "LEVEL", 58, ColText, new Vector2(0, 4),
            new Vector2(plate.rectTransform.sizeDelta.x * 0.78f, 90));
        ui.titleText.enableAutoSizing = true;
        ui.titleText.fontSizeMin = 32;
        ui.titleText.fontSizeMax = 58;
        ui.titleText.textWrappingMode = TextWrappingModes.NoWrap;

        ui.btnClose = ArtButton(popup, "btn-close", close, Center, new Vector2(372, 515), 0.75f, ctx, null, out _);

        Txt(popup, "message", "UNLOCK BY COMPLETING\nALL PREVIOUS LEVELS", 44, ColText, new Vector2(0, -205),
            new Vector2(680, 130));

        ui.btnUnlock = ArtButton(popup, "btn-unlock", button, Center, new Vector2(0, -385), 1.08f, ctx, "UNLOCK NOW",
            out TMP_Text label, 56);
        label.rectTransform.offsetMax = new Vector2(-150, label.rectTransform.offsetMax.y);
        ArtImage(ui.btnUnlock.transform, "video", video, Center, new Vector2(195, 8), 0.55f);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupUnlock.prefab");
    }
}
