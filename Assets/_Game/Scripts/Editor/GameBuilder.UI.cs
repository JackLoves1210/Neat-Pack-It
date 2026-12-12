using Crystal;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Builder — prefab UI (Resources/UICanvases/&lt;TênClass&gt;.prefab, tên file trùng tên class để
/// UIManager.OpenUI&lt;T&gt;() tự tìm). Toạ độ theo khung 1080x1920; popup đặt theo tâm (anchor Center).
/// </summary>
public static partial class GameBuilder
{
    static readonly Color ColHashtag = new Color(0.25f, 0.55f, 0.85f);

    static void CreateUIPrefabs(Ctx ctx)
    {
        BuildHome(ctx);
        BuildHud(ctx);
        BuildPopupLevelInfo(ctx);
        BuildPopupWin(ctx);
        BuildPopupLose(ctx);
        BuildPopupSetting(ctx);
        BuildPopupNotice(ctx);
        BuildWinOverlay(ctx);
        CreateGameUIPrefabs(ctx);   // GameBuilder.Game.cs
    }

    #region Khung chung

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

    /// <summary>Popup art: nền tối chặn chạm -> SafeArea -> Container -> khung art (giữ tỉ lệ) có AnimOpenUI.</summary>
    static RectTransform ArtPopup(UICanvas ui, Sprite frame, float scale, Vector2 offset)
    {
        var bg = NewUI("bg", ui.transform);
        Stretch((RectTransform)bg.transform);
        AddImage(bg, null, ColOverlay, false);   // Raycast ON: chặn chạm xuyên xuống gameplay

        var safe = NewSafeArea(ui.transform);
        var container = NewUI("Container", safe);
        Stretch((RectTransform)container.transform);

        var popup = ArtImage(container.transform, "popup", frame, Center, offset, scale, true);
        popup.gameObject.AddComponent<AnimOpenUI>();
        return popup.rectTransform;
    }

    static TMP_Text Txt(Transform parent, string name, string text, float size, Color color, Vector2 pos, Vector2 box,
        FontStyles style = FontStyles.Bold, Vector2? anchor = null)
    {
        return AddTextAt(parent, name, text, size, color, anchor ?? Center, pos, box, TextAlignmentOptions.Center, style);
    }

    /// <summary>Chữ sáng viền tối đặt lên art (ribbon, tab) — art Neat Pack không còn chữ in sẵn.</summary>
    static TMP_Text ArtLabel(Component art, string text, float size, float yOffset, Ctx ctx)
    {
        var rt = ((Graphic)art).rectTransform;
        var t = Txt(rt, "label", text, size, ColLight, new Vector2(0, yOffset), new Vector2(rt.sizeDelta.x * 0.8f, size * 1.4f));
        t.textWrappingMode = TextWrappingModes.NoWrap;
        if (ctx.outlineFont != null) t.fontSharedMaterial = ctx.outlineFont;
        return t;
    }

    /// <summary>Hàng 3 tim (sao) căn giữa tại pos.</summary>
    /// <param name="slotSprite">Khác null: hàng thẳng, mỗi sao nằm trong một khung sao trống (sao chưa đạt chỉ còn khung).</param>
    static StarRow BuildStarRow(Transform parent, string name, Vector2 pos, float heartSize, float spacing, Ctx ctx,
        Vector2? anchor = null, Sprite slotSprite = null, float starInSlot = 0.74f)
    {
        bool framed = slotSprite != null;
        var go = NewUI(name, parent);
        Place(go, anchor ?? Center, anchor ?? Center, pos, new Vector2(heartSize * 3 + spacing * 2, heartSize));
        var row = go.AddComponent<StarRow>();
        row.onSprite = ctx.heartOn;
        row.offSprite = ctx.heartOff;
        row.stars = new Image[LevelClock.MaxStars];
        if (framed) row.slots = new Image[LevelClock.MaxStars];
        for (int i = 0; i < row.stars.Length; i++)
        {
            var at = new Vector2((i - 1) * (heartSize + spacing), !framed && i == 1 ? heartSize * 0.12f : 0f);
            Transform starParent = go.transform;
            if (framed)
            {
                var slot = NewUI("slot" + i, go.transform);
                Place(slot, Center, Center, at, new Vector2(heartSize, heartSize));
                row.slots[i] = AddDecor(slot, slotSprite, Color.white);
                row.slots[i].preserveAspect = true;
                starParent = slot.transform;
                at = Vector2.zero;
            }
            var star = NewUI("star" + i, starParent);
            Place(star, Center, Center, at, Vector2.one * (framed ? heartSize * starInSlot : heartSize));   // tỉ lệ sao so với khung
            var img = AddDecor(star, ctx.heartOn, Color.white);
            img.preserveAspect = true;
            row.stars[i] = img;
        }
        return row;
    }

    /// <summary>Nút khung vuông + icon ở giữa (Home, Hint...).</summary>
    static Button IconButton(Transform parent, string name, Sprite frame, Sprite icon, Vector2 anchor, Vector2 pos,
        float scale, float iconScale, Ctx ctx)
    {
        var btn = ArtButton(parent, name, frame, anchor, pos, scale, ctx, null, out _);
        var img = ArtImage(btn.transform, "icon", icon, Center, new Vector2(0, 6), iconScale);
        img.preserveAspect = true;
        return btn;
    }

    #endregion

    #region Home

    /// <summary>Số thẻ level trên một trang Home = số level mỗi chapter (GameConfig.levelsPerChapter).</summary>
    const int HomeCardsPerPage = 6;

    // Thẻ polaroid: khung 475x515 px, ô ảnh x 57..419, y 64..370 (tính từ góc trên trái).
    const float CardScale = 0.7f;
    static readonly Vector2 CardWindowPx = new Vector2(362, 306);
    static readonly Vector2 CardWindowCenterPx = new Vector2(0, 40);   // lệch so với tâm khung (lên trên)

    static void BuildHome(Ctx ctx)
    {
        var ui = NewCanvasRoot<HomeScreen>("HomeScreen");
        ui.isAnimFadeBg = false;
        // Home có nền riêng; thiếu file thì dùng nền Loading.
        CoverImage(ui.transform, "bg", ctx.homeScreenBg != null ? ctx.homeScreenBg : ctx.homeBg);

        var safe = NewSafeArea(ui.transform);

        // Thanh trên: tổng tim + nút cài đặt
        var pill = ArtImage(safe, "hearts", ctx.heartPill, TopLeft, new Vector2(190, -85), 1.1f);
        ui.totalStarsText = AddTextAt(pill.transform, "amount", "0", 54, ColLight, Center, new Vector2(42, 2),
            new Vector2(160, 80), TextAlignmentOptions.Center, FontStyles.Bold);
        ui.btnSetting = ArtButton(safe, "btn-setting", ctx.btnSettingGear, TopRight, new Vector2(-90, -85), 1.1f, ctx, null, out _);

        // Không còn logo ở Home: cả cụm bảng (ruy băng, khung, thẻ, decor, nút lật, số trang) dời lên HomeBoardShift px.
        var up = new Vector2(0, HomeBoardShift);

        // Ruy băng tên chapter
        var ribbon = ArtImage(safe, "chapter-ribbon", ctx.chapterRibbon, Center, new Vector2(0, 570) + up, 0.72f);
        ui.chapterText = Txt(ribbon.transform, "chapter", "Chapter 1 · Suitcase", 44, ColText, new Vector2(0, 4),
            new Vector2(ribbon.rectTransform.sizeDelta.x * 0.78f, 70));
        ui.chapterText.enableAutoSizing = true;
        ui.chapterText.fontSizeMin = 26;
        ui.chapterText.fontSizeMax = 44;
        ui.chapterText.textWrappingMode = TextWrappingModes.NoWrap;

        // Khung trang sổ dán chứa 6 thẻ + số trang (850x1280 px); thiếu art thì bỏ qua, lưới thẻ vẫn như cũ.
        Sprite panel = Art("UI/" + HomeChapterDir + "/panel_page.png", null);
        if (panel != null) ArtImage(safe, "chapter-panel", panel, Center, new Vector2(0, -105) + up, 0.96f);

        // Lưới 2 cột x 3 hàng
        // Thẻ level là prefab riêng (Prefabs/UI/HomeLevelCard.prefab); Home chứa 6 bản của nó,
        // mỗi bản chỉ ghi đè vị trí, độ nghiêng thẻ và độ nghiêng băng dán. Sửa giao diện thẻ thì sửa trong BuildLevelCard.
        GameObject cardPrefab = BuildLevelCardPrefab(ctx);
        ui.cards = new HomeLevelCard[HomeCardsPerPage];
        float[] rowsY = { 290, -85, -460 };
        float[] tapeAngles = { -42f, -37f, -40f, -44f, -38f, -41f };
        for (int i = 0; i < ui.cards.Length; i++)
        {
            var pos = new Vector2(i % 2 == 0 ? -185 : 185, rowsY[i / 2]) + up;
            var go = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(cardPrefab, safe);
            go.name = "card" + i;
            var rt = (RectTransform)go.transform;
            rt.anchoredPosition = pos;
            rt.localRotation = Quaternion.Euler(0, 0, i % 2 == 0 ? 1.5f : -1.5f);
            var tape = go.transform.Find("tape");
            if (tape != null) tape.localRotation = Quaternion.Euler(0, 0, tapeAngles[i % tapeAngles.Length]);
            ui.cards[i] = go.GetComponent<HomeLevelCard>();
        }

        ui.pageText = Txt(safe, "page-number", "1/1", 30, ColText, new Vector2(0, -672) + up, new Vector2(300, 44),
            FontStyles.Bold);

        // Decor theo chapter: dán đè lên mép khung như sticker (nằm trên thẻ, dưới nút). Ô: tâm + cạnh khung vuông.
        var decorBoxes = new (string name, Vector2 pos, float size, float tilt)[]
        {
            ("decor-tl", new Vector2(-400, 475), 230, 6f),
            ("decor-tr", new Vector2(400, 480), 240, -5f),
            ("decor-bl", new Vector2(-418, -420), 180, -6f),
            ("decor-br", new Vector2(412, -455), 200, 7f),
            ("decor-l", new Vector2(-425, 120), 80, -10f),
            ("decor-r", new Vector2(428, 190), 80, 12f),
        };
        ui.decorSlots = new Image[decorBoxes.Length];
        for (int i = 0; i < decorBoxes.Length; i++)
        {
            var go = NewUI(decorBoxes[i].name, safe);
            Place(go, Center, Center, decorBoxes[i].pos + up, Vector2.one * decorBoxes[i].size);
            go.transform.localRotation = Quaternion.Euler(0, 0, decorBoxes[i].tilt);
            ui.decorSlots[i] = AddDecor(go, null, Color.white);
            ui.decorSlots[i].preserveAspect = true;
            go.SetActive(false);
        }
        ui.chapterDecor = LoadChapterDecor(decorBoxes.Length);

        ui.btnPrev = ArtButton(safe, "btn-prev", ctx.btnPrev, Center, new Vector2(-470, -85) + up, 1f, ctx, null, out _);
        ui.btnNext = ArtButton(safe, "btn-next", ctx.btnNext, Center, new Vector2(470, -85) + up, 1f, ctx, null, out _);

        // Dưới: Sticker Book + Play
        ui.btnSticker = ArtButton(safe, "btn-sticker", ctx.btnSticker, BottomLeft, new Vector2(130, 150), 0.8f, ctx, null, out _);
        ui.btnPlay = ArtButton(safe, "btn-play", ctx.btnPlay, BottomCenter, new Vector2(40, 150), 1f, ctx, "Level 1",
            out ui.playLabel, 64);
        ui.playImage = (Image)ui.btnPlay.targetGraphic;
        ui.playSprite = ctx.btnPlay;
        ui.playLockedSprite = ctx.btnPlayLocked;

        SavePrefab(ui.gameObject, UICanvasDir + "/HomeScreen.prefab");
    }

    const float HomeBoardShift = 110f;
    const string HomeChapterDir = "10_Trang_chu_Home/8_chapter";

    /// <summary>
    /// Decor từng chapter: UI/10_Trang_chu_Home/8_chapter/ch##/decor_1..N.png (## = số chapter, bắt đầu từ 01).
    /// Mảng dài tới chapter cuối cùng có thư mục; chapter ở giữa chưa có art thì phần tử rỗng.
    /// </summary>
    static HomeScreen.ChapterDecor[] LoadChapterDecor(int slots)
    {
        var list = new System.Collections.Generic.List<HomeScreen.ChapterDecor>();
        int last = 0;
        for (int c = 1; c <= 99; c++)
        {
            var set = new HomeScreen.ChapterDecor { sprites = new Sprite[slots] };
            bool any = false;
            for (int i = 0; i < slots; i++)
            {
                // Nạp thẳng (không qua Art) để chapter chưa có decor không sinh cảnh báo thiếu art.
                set.sprites[i] = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/UI/{HomeChapterDir}/ch{c:00}/decor_{i + 1}.png");
                any |= set.sprites[i] != null;
            }
            list.Add(set);
            if (any) last = c;
        }
        list.RemoveRange(last, list.Count - last);
        return list.ToArray();
    }

    const string HomeCardPrefabPath = PrefabDir + "/UI/HomeLevelCard.prefab";

    /// <summary>Dựng thẻ level mẫu và lưu thành prefab; trả về asset prefab để HomeScreen đặt 6 bản.</summary>
    static GameObject BuildLevelCardPrefab(Ctx ctx)
    {
        string dir = System.IO.Path.GetDirectoryName(HomeCardPrefabPath).Replace('\\', '/');
        if (!UnityEditor.AssetDatabase.IsValidFolder(dir))
            UnityEditor.AssetDatabase.CreateFolder(System.IO.Path.GetDirectoryName(dir).Replace('\\', '/'), System.IO.Path.GetFileName(dir));
        var card = BuildLevelCard(null, "HomeLevelCard", ctx);
        return SavePrefab(card.gameObject, HomeCardPrefabPath);
    }

    static HomeLevelCard BuildLevelCard(Transform parent, string name, Ctx ctx)
    {
        var root = NewUI(name, parent);
        Vector2 frameSize = ctx.cardFrame != null ? ctx.cardFrame.rect.size * CardScale : new Vector2(332, 360);
        Place(root, Center, Center, Vector2.zero, frameSize);
        var card = root.AddComponent<HomeLevelCard>();
        card.frameSprite = ctx.cardFrame;
        card.currentFrameSprite = ctx.cardFrameCurrent;
        card.doneBadge = ctx.badgeDone;
        card.playBadge = ctx.badgePlay;
        card.adLockBadge = ctx.badgeAdLock;
        card.defaultThumb = ctx.thumbDefault;
        card.mysteryThumb = Art("UI/10_Trang_chu_Home/7_thumb/thumb_mystery.png", null);   // thiếu file -> thẻ khoá tô xám như cũ
        card.grayMaterial = ctx.grayMaterial;

        // Ảnh level nằm SAU khung: ô ảnh của khung trong suốt, ảnh tràn 2 px dưới viền ô.
        var thumbGo = NewUI("thumb", root.transform);
        Place(thumbGo, Center, Center, CardWindowCenterPx * CardScale, CardWindowPx * CardScale + new Vector2(2, 2));
        card.thumb = AddImage(thumbGo, ctx.thumbDefault, Color.white, false);
        card.thumb.raycastTarget = false;

        var frameGo = NewUI("frame", root.transform);
        Stretch((RectTransform)frameGo.transform);
        card.frame = AddImage(frameGo, ctx.cardFrame, Color.white, false);
        card.frame.raycastTarget = true;
        card.button = frameGo.AddComponent<Button>();
        card.button.targetGraphic = card.frame;

        // Băng dán kem trong mờ, dán chéo ở góc trên-phải của thẻ.
        // (320x72, độ trong mờ nằm sẵn trong ảnh; thiếu file thì dùng băng caro cũ.)
        const float tapeAngle = -40f;   // từng thẻ trong Home ghi đè lệch vài độ
        Sprite creamTape = Art("UI/10_Trang_chu_Home/6_home6/tape_cream.png", null);
        var tape = ArtImage(root.transform, "tape", creamTape != null ? creamTape : ctx.tapePink, TopRight,
            new Vector2(-14f, -14f), creamTape != null ? 0.34f : 0.3f);
        tape.rectTransform.localRotation = Quaternion.Euler(0, 0, tapeAngle);

        var tag = ArtImage(root.transform, "tag", ctx.cardTag, TopLeft, new Vector2(42, -38), 0.5f);
        card.numberText = AddTextAt(tag.transform, "number", "1", 40, ColText, Center, new Vector2(0, -2),
            new Vector2(80, 60), TextAlignmentOptions.Center, FontStyles.Bold);

        Vector2 windowBR = (CardWindowCenterPx + new Vector2(CardWindowPx.x / 2f, -CardWindowPx.y / 2f)) * CardScale;
        card.badge = ArtImage(root.transform, "badge", ctx.badgeAdLock, Center, windowBR + new Vector2(-34, 30), 0.44f);
        card.badge.preserveAspect = true;

        // Chữ trong dải dưới của khung (y 370..497 px)
        float captionY = -(433f - 257.5f) * CardScale;   // tâm dải chữ thấp hơn tâm khung
        card.titleText = Txt(root.transform, "title", "WEEKEND ESCAPE", 30, ColText, new Vector2(0, captionY),
            new Vector2(frameSize.x * 0.82f, 50));
        card.titleText.enableAutoSizing = true;
        card.titleText.fontSizeMin = 18;
        card.titleText.fontSizeMax = 30;
        card.titleText.textWrappingMode = TextWrappingModes.NoWrap;
        return card;
    }
    #endregion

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

        // Thanh trên: tạm dừng, Level + tên stage
        var top = NewUI("Top", safe);
        Place(top, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0, -150), new Vector2(0, 300));
        ui.btnPause = ArtButton(top.transform, "btn-pause", ctx.btnSettingGear, new Vector2(0f, 1f), new Vector2(90, -70),
            1.05f, ctx, null, out _);
        ui.levelText = Txt(top.transform, "level", "Level 1", 58, ColText, new Vector2(0, -60), new Vector2(600, 80),
            anchor: TopCenter);
        ui.titleText = Txt(top.transform, "title", "Weekend Escape", 38, ColText, new Vector2(0, -120), new Vector2(700, 60),
            FontStyles.Normal, TopCenter);

        // Đồng hồ: khung + thanh xanh (Filled) + 2 vạch mốc sao + giờ + sao hiện tại
        float barScale = 1.35f;
        var holder = ArtImage(top.transform, "timer", ctx.timeHolder, TopCenter, new Vector2(-50, -215), barScale);
        var fill = ArtImage(holder.transform, "fill", ctx.timeFill, Center, new Vector2(0, 2), barScale);
        fill.type = Image.Type.Filled;
        fill.fillMethod = Image.FillMethod.Horizontal;
        fill.fillOrigin = (int)Image.OriginHorizontal.Left;
        ui.timeFill = fill;

        float fillWidth = fill.rectTransform.sizeDelta.x;
        foreach (float m in ctx.gameConfig.starMilestones)
        {
            ArtImage(holder.transform, "mark-" + m, ctx.timeMark, Center, new Vector2(-fillWidth / 2f + fillWidth * m, 0), 1.2f);
        }

        var clockIcon = ArtImage(holder.transform, "clock", ctx.timerIcon, new Vector2(0f, 0.5f), new Vector2(0, 0), 1.3f);
        ui.timeText = AddTextAt(clockIcon.transform, "time", "3:00", 26, ColText, Center, Vector2.zero, new Vector2(80, 40),
            TextAlignmentOptions.Center, FontStyles.Bold);
        ui.starRow = BuildStarRow(top.transform, "stars", new Vector2(360, -215), 48, 4, ctx, TopCenter);

        // Hint: góc trên phải, cùng hàng nút tạm dừng (để vùng dưới trống cho khay)
        ui.btnHint = IconButton(top.transform, "btn-hint", ctx.btnHintFrame, ctx.hintIcon, new Vector2(1f, 1f), new Vector2(-90, -72),
            0.95f, 0.32f, ctx);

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

    /// <summary>
    /// Popup thông tin level kiểu thẻ sổ dán (demo Design/ref/popup_level_info_demo_v1.png). Thẻ 850x1050 px x 0.9.
    /// Từ trên xuống: nhãn ruy băng "Level N" đè mép trên, tên level, polaroid ảnh level (3 sao trong dải dưới của ảnh), mô tả, nút Play.
    /// </summary>
    static void BuildPopupLevelInfo(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupLevelInfo>("PopupLevelInfo");
        const string dir = "UI/12_Thong_tin_level_LevelInfo/3_khung_popup/";
        Sprite cardSprite = Art(dir + "popup_card.png", ctx.levelInfoTape);
        const float cardScale = 0.9f;
        var popup = ArtPopup(ui, cardSprite, cardScale, new Vector2(0, 40));
        popup.localRotation = Quaternion.Euler(0, 0, -1.2f);
        Vector2 half = popup.sizeDelta * 0.5f;   // nửa rộng / nửa cao của thẻ

        // Nhãn "Level N" trên ruy băng hồng, đè lên mép trên
        // (Các số trong hàm này đã đồng bộ theo prefab người dùng chỉnh tay ngày 2026-12-12.)
        var tag = ArtImage(popup, "level-tag", ctx.chapterRibbon, TopCenter, new Vector2(0, -8), 0.46f);
        tag.rectTransform.sizeDelta = new Vector2(520, 120);
        ui.levelText = Txt(tag.transform, "level", "Level 1", 51, ColText, new Vector2(0, 2), new Vector2(341, 82));
        ui.levelText.enableAutoSizing = true;
        ui.levelText.fontSizeMin = 18;
        ui.levelText.fontSizeMax = 72;

        ui.titleText = Txt(popup, "title", "Weekend Escape", 72, ColText, new Vector2(0, 357), new Vector2(half.x * 1.75f, 100));
        ui.titleText.enableAutoSizing = true;
        ui.titleText.fontSizeMin = 40;
        ui.titleText.fontSizeMax = 72;
        ui.titleText.textWrappingMode = TextWrappingModes.NoWrap;

        // Polaroid: dùng lại khung thẻ level (ô ảnh trong suốt, ảnh nằm sau khung), nghiêng ngược chiều thẻ
        const float photoScale = 0.92f;
        var photo = NewUI("photo", popup);
        Vector2 frameSize = ctx.cardFrame != null ? ctx.cardFrame.rect.size * photoScale : new Vector2(437, 474);
        Place(photo, Center, Center, new Vector2(0, 65), frameSize);
        photo.transform.localRotation = Quaternion.Euler(0, 0, 2.5f);
        var thumbGo = NewUI("thumb", photo.transform);
        Place(thumbGo, Center, Center, CardWindowCenterPx * photoScale, CardWindowPx * photoScale + new Vector2(2, 2));
        ui.thumb = AddDecor(thumbGo, ctx.thumbDefault, Color.white);
        ui.defaultThumb = ctx.thumbDefault;
        var frameGo = NewUI("frame", photo.transform);
        Stretch((RectTransform)frameGo.transform);
        AddDecor(frameGo, ctx.cardFrame, Color.white);
        // 3 sao nằm trong dải dưới của polaroid (tâm dải thấp hơn tâm khung 175.5 px ảnh gốc), nghiêng theo ảnh.
        ui.starRow = BuildStarRow(photo.transform, "stars", new Vector2(0, -175.5f * photoScale), 66, 12, ctx, null,
            Art("UI/08_Thang_Win/2_icon/ic_star_slot.png", ctx.heartOff), 65f / 66f);
        // Level đang khoá: ổ khoá nằm ở chỗ hàng sao (PopupLevelInfo bật/tắt).
        var padlock = ArtImage(photo.transform, "lock", UI(ctx, "10_Trang_chu_Home/8_unlock/unlock_padlock.png"), Center,
            new Vector2(0, -170f * photoScale), 0.34f);
        ui.lockIcon = padlock.gameObject;
        ui.lockIcon.SetActive(false);

        // Sticker nhỏ quanh ảnh (tim, sao dùng chung mọi level)
        Sprite heart = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/UI/{HomeChapterDir}/ch01/decor_5.png");
        Sprite star = UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/UI/{HomeChapterDir}/ch01/decor_6.png");
        var stickers = new (string name, Sprite sprite, Vector2 pos, float size, float tilt)[]
        {
            ("sticker-heart", heart, new Vector2(half.x - 70, 150), 78, -12f),
            ("sticker-star", star, new Vector2(half.x - 75, -60), 78, 14f),
            ("sticker-star-l", star, new Vector2(-half.x + 72, 110), 66, -10f),
        };
        foreach (var st in stickers)
        {
            if (st.sprite == null) continue;
            var go = NewUI(st.name, popup);
            Place(go, Center, Center, st.pos, Vector2.one * st.size);
            go.transform.localRotation = Quaternion.Euler(0, 0, st.tilt);
            AddDecor(go, st.sprite, Color.white).preserveAspect = true;
        }

        ui.descText = Txt(popup, "desc", "Fit everything neatly!", 42, ColText, new Vector2(0, -211),
            new Vector2(half.x * 1.7f, 80), FontStyles.Normal);
        ui.descText.enableAutoSizing = true;
        ui.descText.fontSizeMin = 26;
        ui.descText.fontSizeMax = 42;


        ui.btnClose = ArtButton(popup, "btn-close", ctx.btnClose, TopRight, new Vector2(-18, -22), 0.85f, ctx, null, out _);
        ui.btnPlay = ArtButton(popup, "btn-play", ctx.btnPlay, BottomCenter, new Vector2(0, 128), 0.86f, ctx, "Play", out TMP_Text playLabel, 76);
        ((RectTransform)ui.btnPlay.transform).sizeDelta = new Vector2(390.44f, 163.3f);   // nút dẹt hơn tỉ lệ gốc của ảnh
        ui.playLabel = playLabel;
        playLabel.enableAutoSizing = true;   // "Unlock" dài hơn "Play"
        playLabel.fontSizeMin = 40;
        playLabel.fontSizeMax = 76;
        // Icon video ở góc phải nút, chỉ bật khi nút là Unlock.
        var adIcon = ArtImage(ui.btnPlay.transform, "ad-icon", UI(ctx, "10_Trang_chu_Home/8_unlock/unlock_video.png"), TopRight,
            new Vector2(-34, -30), 0.42f);
        ui.adIcon = adIcon.gameObject;
        ui.adIcon.SetActive(false);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupLevelInfo.prefab");
    }

    // Thẻ polaroid màn thắng: 600x650 px, ô ảnh x 30..570, y 30..480 (từ góc trên trái), dải dưới cao 170.
    const string WinArt = "UI/08_Thang_Win/7_polaroid/";

    static void BuildPopupWin(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupWin>("PopupWin");
        // Nền đen mờ như các popup khác (thấy màn game phía sau); raycast chặn chạm xuống gameplay.
        var bg = NewUI("bg", ui.transform);
        Stretch((RectTransform)bg.transform);
        AddImage(bg, null, ColOverlay, false);

        var safe = NewSafeArea(ui.transform);
        var content = NewUI("Container", safe);
        Stretch((RectTransform)content.transform);
        content.AddComponent<AnimOpenUI>();
        var root = content.transform;

        var title = Txt(root, "title", "LEVEL COMPLETED", 104, new Color(0.78f, 0.42f, 0.31f), new Vector2(0, 700),
            new Vector2(1000, 140));
        title.textWrappingMode = TextWrappingModes.NoWrap;
        title.characterSpacing = 4;
        if (ctx.outlineFont != null) title.fontSharedMaterial = ctx.outlineFont;

        // Thẻ ảnh kiểu bài đăng
        ui.sparkleSprite = Art("UI/08_Thang_Win/6_hieu_ung/WinSparkle.png", null);
        var card = ArtImage(root, "photo-card", Art(WinArt + "win_card.png", null), Center, new Vector2(0, 170), 1f);
        // Ô ảnh 540x450 trong suốt góc vuông: nền kem của thẻ, trên đó ảnh realtime bo góc bằng Mask.
        var window = NewUI("photo-window", card.transform);
        Place(window, Center, Center, new Vector2(0, 70), new Vector2(540, 450));
        AddImage(window, null, new Color32(253, 239, 220, 255), false).raycastTarget = false;
        var mask = NewUI("photo-mask", window.transform);
        Place(mask, Center, Center, Vector2.zero, new Vector2(532, 442));
        AddImage(mask, Art(WinArt + "photo_mask.png", null), Color.white, false).raycastTarget = false;
        mask.AddComponent<Mask>().showMaskGraphic = false;
        var photo = NewUI("photo", mask.transform);
        Stretch((RectTransform)photo.transform);
        ui.photo = photo.AddComponent<RawImage>();
        ui.sparkleHost = card.rectTransform;
        ui.photo.color = new Color(1, 1, 1, 0);
        ui.photo.raycastTarget = false;

        ui.likeOff = Art(WinArt + "ic_heart_line.png", null);
        ui.likeOn = Art(WinArt + "ic_heart_fill.png", null);
        ui.btnLike = ArtButton(card.transform, "btn-like", ui.likeOff, Center, new Vector2(-232, -240), 0.9f, ctx, null, out _);
        ui.likeIcon = (Image)ui.btnLike.targetGraphic;
        ArtImage(card.transform, "comment", Art(WinArt + "ic_comment.png", null), Center, new Vector2(-132, -240), 0.9f);
        ui.btnShare = ArtButton(card.transform, "btn-share", Art(WinArt + "btn_share.png", null), Center,
            new Vector2(162, -240), 0.95f, ctx, "SHARE", out var shareLabel, 40);
        shareLabel.color = ColText;
        shareLabel.fontSharedMaterial = shareLabel.font.material;

        // Hàng thưởng: tim (sao) + xu
        var heart = ArtImage(root, "reward-heart", ctx.heartOn, Center, new Vector2(-215, -330), 1f);
        heart.preserveAspect = true;
        heart.rectTransform.sizeDelta = new Vector2(100, 100);
        ui.starRewardText = AddTextAt(root, "reward-heart-text", "+3", 72, ColLight, Center, new Vector2(-70, -330),
            new Vector2(180, 100), TextAlignmentOptions.Left, FontStyles.Bold);
        if (ctx.outlineFont != null) ui.starRewardText.fontSharedMaterial = ctx.outlineFont;
        ArtImage(root, "reward-coin", Art(WinArt + "ic_coin.png", null), Center, new Vector2(75, -330), 0.9f);
        ui.rewardText = AddTextAt(root, "reward-coin-text", "+10", 72, ColLight, Center, new Vector2(235, -330),
            new Vector2(200, 100), TextAlignmentOptions.Left, FontStyles.Bold);
        if (ctx.outlineFont != null) ui.rewardText.fontSharedMaterial = ctx.outlineFont;

        ui.btnNext = ArtButton(root, "btn-next", ctx.btnNextBaked, Center, new Vector2(0, -560), 1f, ctx, "Next", out _, 72);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupWin.prefab");
    }

    static void BuildPopupLose(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupLose>("PopupLose");
        var popup = ArtPopup(ui, ctx.losePop, 1f, new Vector2(0, 40));   // 868 x 760 -> mép trên +380

        ArtLabel(ArtImage(popup, "title", ctx.loseTitle, Center, new Vector2(0, 380), 1f), "Time's up!", 68, 18, ctx);
        ui.levelText = Txt(popup, "level", "Level 1", 50, ColText, new Vector2(0, 245), new Vector2(700, 60));
        ArtImage(popup, "capy", ctx.capyTimeUp, Center, new Vector2(0, 60), 0.75f);
        ui.reasonText = Txt(popup, "reason", "You ran out of time!\nTry again?", 42, ColText, new Vector2(0, -175),
            new Vector2(760, 120), FontStyles.Normal);

        ui.btnHome = ArtButton(popup, "btn-home", ctx.btnOrange, Center, new Vector2(-190, -360), 0.9f, ctx, "Home", out _, 60);
        ui.btnRetry = ArtButton(popup, "btn-replay", ctx.btnReplayBaked, Center, new Vector2(190, -360), 0.9f, ctx, "Replay", out _, 60);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupLose.prefab");
    }

    static void BuildPopupSetting(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupSetting>("PopupSetting");
        var popup = ArtPopup(ui, ctx.settingPop, 1f, new Vector2(0, 80));   // 868 x 566 -> mép trên +283

        ArtLabel(ArtImage(popup, "title", ctx.settingTitle, Center, new Vector2(0, 283), 1f), "Setting", 78, 8, ctx);
        ui.btnClose = ArtButton(popup, "btn-close", ctx.btnClose, Center, new Vector2(400, 250), 0.9f, ctx, null, out _);

        ui.bgOn = ctx.toggleOn;
        ui.bgOff = ctx.toggleOff;
        ui.music = BuildToggle(popup, "music", new Vector2(-240, -20), ctx.icMusicOn, ctx.icMusicOff, ctx);
        ui.sound = BuildToggle(popup, "sound", new Vector2(0, -20), ctx.icSoundOn, ctx.icSoundOff, ctx);
        ui.vibrate = BuildToggle(popup, "vibrate", new Vector2(240, -20), ctx.icVibrateOn, ctx.icVibrateOff, ctx);

        // Chỉ hiện khi mở trong ván chơi (tạm dừng)
        var inGame = NewUI("InGame", popup);
        Place(inGame, Center, Center, new Vector2(0, -420), new Vector2(800, 200));
        ui.inGameGroup = inGame;
        ui.btnHome = ArtButton(inGame.transform, "btn-home", ctx.btnOrange, Center, new Vector2(-190, 0), 0.9f, ctx, "Home",
            out _, 60);
        ui.btnReplay = ArtButton(inGame.transform, "btn-replay", ctx.btnReplayBaked, Center, new Vector2(190, 0), 0.9f, ctx,
            "Replay", out _, 60);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupSetting.prefab");
    }

    static PopupSetting.SettingToggle BuildToggle(Transform parent, string name, Vector2 pos, Sprite iconOn, Sprite iconOff, Ctx ctx)
    {
        var btn = ArtButton(parent, "btn-" + name, ctx.toggleOn, Center, pos, 1.05f, ctx, null, out _);
        var icon = ArtImage(btn.transform, "icon", iconOn, Center, new Vector2(0, 8), 1.1f);
        icon.preserveAspect = true;
        return new PopupSetting.SettingToggle
        {
            button = btn,
            background = (Image)btn.targetGraphic,
            icon = icon,
            iconOn = iconOn,
            iconOff = iconOff,
        };
    }

    static void BuildPopupNotice(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupNotice>("PopupNotice");
        var popup = ArtPopup(ui, ctx.noticePop, 1f, new Vector2(0, 60));   // 868 x 730, tab vàng ở giữa mép trên
        var tab = Txt(popup, "tab-title", "Notice", 70, ColLight, new Vector2(0, 285), new Vector2(400, 100));
        if (ctx.outlineFont != null) tab.fontSharedMaterial = ctx.outlineFont;

        ui.titleText = Txt(popup, "title", "Coming soon", 62, ColText, new Vector2(0, 100), new Vector2(720, 80));
        ui.messageText = Txt(popup, "message", "", 46, ColText, new Vector2(0, -60), new Vector2(720, 220), FontStyles.Normal);
        ui.btnOk = ArtButton(popup, "btn-ok", ctx.btnGreen, Center, new Vector2(0, -250), 0.9f, ctx, "OK", out _, 64);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupNotice.prefab");
    }

    /// <summary>
    /// Lớp UI màn thắng (WinSequence điều khiển): khung ngắm -> nút máy ảnh ở đáy -> chớp trắng phủ trên cùng.
    /// Ba phần đều tắt sẵn; WinOverlay bật từng phần khi tới lượt.
    /// </summary>
    static void BuildWinOverlay(Ctx ctx)
    {
        var ui = NewCanvasRoot<WinOverlay>("WinOverlay");
        Sprite focus = Art("UI/16_UI_trong_level/3_khung_popup/ui_screenshot_1_cropped.png", null);
        Sprite btn = Art("UI/03_Popup_chung/1_nut/btn_ok.png", ctx.btnGreen);
        Sprite icon = Art("UI/16_UI_trong_level/2_icon/ic_camera.png", null);
        var white = new Color(1f, 1f, 1f, 0.95f);

        // Khung ngắm: anchor đặt lúc chạy theo vùng chụp, các phần con bám theo góc/tâm khung.
        var vf = NewUI("Viewfinder", ui.transform);
        Stretch((RectTransform)vf.transform);
        ui.viewfinder = (RectTransform)vf.transform;
        ui.viewfinderGroup = vf.AddComponent<CanvasGroup>();
        ui.viewfinderGroup.blocksRaycasts = false;
        var tint = NewUI("tint", vf.transform);
        Stretch((RectTransform)tint.transform);
        AddDecor(tint, null, new Color(1f, 1f, 1f, 0.22f));
        const float len = 70f, thick = 8f;
        foreach (float ax in new[] { 0f, 1f })
        foreach (float ay in new[] { 0f, 1f })
        {
            var a = new Vector2(ax, ay);
            float sx = ax > 0f ? -1f : 1f, sy = ay > 0f ? -1f : 1f;   // hướng vào trong khung
            var h = NewUI("corner_h", vf.transform);
            Place(h, a, a, new Vector2(sx * len * 0.5f, sy * thick * 0.5f), new Vector2(len, thick));
            AddDecor(h, null, white);
            var v = NewUI("corner_v", vf.transform);
            Place(v, a, a, new Vector2(sx * thick * 0.5f, sy * len * 0.5f), new Vector2(thick, len));
            AddDecor(v, null, white);
        }
        const float focusSize = 170f;
        if (focus != null)
        {
            var f = NewUI("focus", vf.transform);
            Place(f, Center, Center, Vector2.zero, new Vector2(focusSize, focusSize));
            AddDecor(f, focus, white);
        }
        var plus = new Vector2(focusSize * 0.75f, focusSize * 0.15f);
        var ph = NewUI("plus_h", vf.transform);
        Place(ph, Center, Center, plus, new Vector2(focusSize * 0.22f, thick * 0.8f));
        AddDecor(ph, null, white);
        var pv = NewUI("plus_v", vf.transform);
        Place(pv, Center, Center, plus, new Vector2(thick * 0.8f, focusSize * 0.22f));
        AddDecor(pv, null, white);

        // Nút máy ảnh ở đáy màn (dưới bàn chơi).
        const float shutterScale = 0.55f;
        var safe = NewSafeArea(ui.transform);
        float btnH = btn != null ? btn.rect.height * shutterScale : 120f * shutterScale;
        ui.btnShutter = ArtButton(safe, "btn-shutter", btn, BottomCenter, new Vector2(0, 86f + btnH * 0.5f), shutterScale, ctx,
            null, out _);
        if (icon != null)
            ArtImage(ui.btnShutter.transform, "icon", icon, Center, new Vector2(0, btnH * 0.05f), btnH * 0.55f / icon.rect.height);

        // Chớp trắng phủ cả màn, nằm trên cùng.
        var fl = NewUI("Flash", ui.transform);
        Stretch((RectTransform)fl.transform);
        ui.flash = AddDecor(fl, null, new Color(1f, 1f, 1f, 0f));

        vf.SetActive(false);
        ui.btnShutter.gameObject.SetActive(false);
        fl.SetActive(false);
        SavePrefab(ui.gameObject, UICanvasDir + "/WinOverlay.prefab");
    }

    #endregion
}
