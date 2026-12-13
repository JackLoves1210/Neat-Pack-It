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

    // Thẻ level (home_card 341x400): ô ảnh x 37..302, y 43..270 px (từ góc trên-trái); dải tên ở dưới.
    const float CardScale = 0.9f;
    static readonly Vector2 CardWindowPx = new Vector2(265, 227);
    static readonly Vector2 CardWindowCenterPx = new Vector2(0, 43.5f);   // lệch so với tâm thẻ (lên trên)
    const string HomeArt = "10_Trang_chu_Home/9_home_moi/";
    const string HomeChapterDir = "10_Trang_chu_Home/8_chapter";

    /// <summary>
    /// Home (Design/ref/home_demo_v2_1080x1920.png): nền sọc mint, ô đếm sao + nút cài đặt, ruy băng chapter,
    /// trang sổ 9-slice chứa lưới 2x3 thẻ level, mũi tên lật trang, số trang, đồ trang trí theo chapter, nút Sticker + Play.
    /// Toạ độ lấy từ ảnh mẫu 1080x1920 (px tính từ góc trên-trái), đổi sang tâm màn bằng P().
    /// </summary>
    static void BuildHome(Ctx ctx)
    {
        var ui = NewCanvasRoot<HomeScreen>("HomeScreen");
        ui.isAnimFadeBg = false;
        var bgSpr = UI(ctx, HomeArt + "home_bg.png");
        CoverImage(ui.transform, "bg", bgSpr != null ? bgSpr : ctx.homeBg);

        var safe = NewSafeArea(ui.transform);
        Vector2 P(float x, float y) => new Vector2(x - 540f, 960f - y);
        float Fit(Sprite sp, float width) => sp != null ? width / sp.rect.width : 1f;

        // Trang sổ: x 65..1020, y 300..1600 (9-slice)
        var pageGo = NewUI("chapter-panel", safe);
        Place(pageGo, Center, Center, P(542.5f, 950f), new Vector2(955, 1300));
        var pageImg = AddImage(pageGo, UI(ctx, HomeArt + "home_page_panel.png"), Color.white, true);
        pageImg.pixelsPerUnitMultiplier = 0.6f;
        pageImg.raycastTarget = false;

        // Băng dính washi ở các góc trang
        var tapeSpr = UI(ctx, HomeArt + "home_tape.png");
        foreach (var (pos, rot) in new[] { (P(770, 300), -25f), (P(80, 1505), 30f), (P(1020, 1520), -30f) })
        {
            var t = ArtImage(safe, "tape", tapeSpr, Center, pos, Fit(tapeSpr, 95f));
            t.rectTransform.localRotation = Quaternion.Euler(0, 0, rot);
        }

        // Thanh trên: ô đếm sao + nút cài đặt
        var counter = UI(ctx, HomeArt + "home_star_counter.png");
        var pill = ArtImage(safe, "stars", counter, TopLeft, new Vector2(135, -75), Fit(counter, 200f));
        ui.totalStarsText = AddTextAt(pill.transform, "amount", "0", 50, ColText, Center, new Vector2(30, 0),
            new Vector2(120, 70), TextAlignmentOptions.Center, FontStyles.Bold);
        var gear = UI(ctx, HomeArt + "home_btn_setting.png");
        ui.btnSetting = ArtButton(safe, "btn-setting", gear, TopRight, new Vector2(-95, -75), Fit(gear, 110f), ctx, null, out _);

        // Ruy băng tên chapter (ruy băng trống + TMP)
        var ribbonSpr = Art(WinArt + "win_header_blank.png", null);
        var ribbon = ArtImage(safe, "chapter-ribbon", ribbonSpr, Center, P(540, 200), Fit(ribbonSpr, 790f));
        ui.chapterText = Txt(ribbon.transform, "chapter", "Chapter 1 · Travel", 60, ColText, new Vector2(0, 14),
            new Vector2(ribbon.rectTransform.sizeDelta.x * 0.66f, 90));
        ui.chapterText.enableAutoSizing = true;
        ui.chapterText.fontSizeMin = 30;
        ui.chapterText.fontSizeMax = 60;
        ui.chapterText.textWrappingMode = TextWrappingModes.NoWrap;

        // Lưới 2 cột x 3 hàng. Thẻ level là prefab riêng (Prefabs/UI/HomeLevelCard.prefab); Home đặt 6 bản.
        GameObject cardPrefab = BuildLevelCardPrefab(ctx);
        ui.cards = new HomeLevelCard[HomeCardsPerPage];
        float[] colsX = { 335, 755 };
        float[] rowsY = { 555, 930, 1300 };
        for (int i = 0; i < ui.cards.Length; i++)
        {
            var go = (GameObject)UnityEditor.PrefabUtility.InstantiatePrefab(cardPrefab, safe);
            go.name = "card" + i;
            ((RectTransform)go.transform).anchoredPosition = P(colsX[i % 2], rowsY[i / 2]);
            ui.cards[i] = go.GetComponent<HomeLevelCard>();
        }

        ui.pageText = Txt(safe, "page-number", "1/1", 48, ColText, P(540, 1535), new Vector2(300, 64), FontStyles.Bold);

        // Đồ trang trí theo chapter (Chapter 1 = bộ trong 9_home_moi): sticker quanh trang, nằm trên thẻ, dưới nút.
        var decorBoxes = new (string name, Vector2 pos, float size, float tilt)[]
        {
            ("decor-plane", P(110, 330), 190, 0f),
            ("decor-camera-map", P(930, 320), 250, 0f),
            ("decor-sunglasses", P(165, 1550), 175, 0f),
            ("decor-flipflops", P(815, 1555), 150, 0f),
            ("decor-passport", P(955, 1530), 125, 0f),
            ("decor-star", P(905, 1590), 90, 0f),
            ("decor-suitcases", P(100, 1765), 240, 0f),
            ("decor-basket", P(950, 1755), 215, 0f),
        };
        ui.decorSlots = new Image[decorBoxes.Length];
        for (int i = 0; i < decorBoxes.Length; i++)
        {
            var go = NewUI(decorBoxes[i].name, safe);
            Place(go, Center, Center, decorBoxes[i].pos, Vector2.one * decorBoxes[i].size);
            go.transform.localRotation = Quaternion.Euler(0, 0, decorBoxes[i].tilt);
            ui.decorSlots[i] = AddDecor(go, null, Color.white);
            ui.decorSlots[i].preserveAspect = true;
            go.SetActive(false);
        }
        ui.chapterDecor = LoadChapterDecor(decorBoxes.Length);

        // Mũi tên lật trang ở mép trang
        var arrowL = UI(ctx, HomeArt + "home_arrow_left.png");
        var arrowR = UI(ctx, HomeArt + "home_arrow_right.png");
        ui.btnPrev = ArtButton(safe, "btn-prev", arrowL, Center, P(65, 910), 110f / arrowL.rect.height, ctx, null, out _);
        ui.btnNext = ArtButton(safe, "btn-next", arrowR, Center, P(1015, 910), 110f / arrowR.rect.height, ctx, null, out _);

        // Dưới: Sticker Book + Play (thân xanh lá 9-slice + tam giác play + "Level N")
        var sticker = UI(ctx, HomeArt + "home_btn_sticker.png");
        ui.btnSticker = ArtButton(safe, "btn-sticker", sticker, Center, P(320, 1730), Fit(sticker, 150f), ctx, null, out _);
        var green = UI(ctx, SettingArt + "set_btn_green.png");
        ui.btnPlay = PillButton(safe, "btn-play", green, UI(ctx, HomeArt + "home_ic_play.png"), "Level 1", P(620, 1730), ctx,
            400f, 130f, fontSize: 64f, iconH: 0.5f);
        ui.playLabel = ui.btnPlay.transform.Find("label").GetComponent<TMP_Text>();
        ui.playLabel.color = ColLight;
        if (ctx.outlineFont != null) ui.playLabel.fontSharedMaterial = ctx.outlineFont;
        ui.playImage = (Image)ui.btnPlay.targetGraphic;
        ui.playSprite = green;
        ui.playLockedSprite = UI(ctx, SettingArt + "set_btn_yellow.png");

        SavePrefab(ui.gameObject, UICanvasDir + "/HomeScreen.prefab");
    }

    /// <summary>Tên file decor Chapter 1 (9_home_moi), đúng thứ tự ô decor trong BuildHome.</summary>
    static readonly string[] Chapter1Decor =
        { "plane", "camera_map", "sunglasses", "flipflops", "passport", "star", "suitcases", "basket" };

    /// <summary>
    /// Decor từng chapter: Chapter 1 = 9_home_moi/home_decor_*.png (thứ tự Chapter1Decor);
    /// chapter khác = UI/10_Trang_chu_Home/8_chapter/ch##/decor_1..N.png (## = số chapter).
    /// Mảng dài tới chapter cuối cùng có art; chapter ở giữa chưa có art thì phần tử rỗng.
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
                string path = c == 1
                    ? (i < Chapter1Decor.Length ? $"{ArtDir}/UI/{HomeArt}home_decor_{Chapter1Decor[i]}.png" : null)
                    : $"{ArtDir}/UI/{HomeChapterDir}/ch{c:00}/decor_{i + 1}.png";
                set.sprites[i] = path != null ? UnityEditor.AssetDatabase.LoadAssetAtPath<Sprite>(path) : null;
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

    /// <summary>
    /// Thẻ level: khung home_card (đang chơi = home_card_current, viền vàng sáng, to hơn để thân thẻ trùng nhau),
    /// ảnh level nằm TRÊN ô ảnh be, ô số góc trên-trái, huy hiệu góc dưới-phải ô ảnh, tên level ở dải dưới.
    /// </summary>
    static HomeLevelCard BuildLevelCard(Transform parent, string name, Ctx ctx)
    {
        var cardSpr = UI(ctx, HomeArt + "home_card.png");
        var currentSpr = UI(ctx, HomeArt + "home_card_current.png");
        var root = NewUI(name, parent);
        Vector2 frameSize = cardSpr.rect.size * CardScale;
        Place(root, Center, Center, Vector2.zero, frameSize);
        var card = root.AddComponent<HomeLevelCard>();
        card.frameSprite = cardSpr;
        card.currentFrameSprite = currentSpr;
        card.currentFrameScale = new Vector2(currentSpr.rect.width / cardSpr.rect.width, currentSpr.rect.height / cardSpr.rect.height);
        card.doneBadge = UI(ctx, HomeArt + "home_badge_check.png");
        card.playBadge = UI(ctx, HomeArt + "home_badge_play.png");
        card.adLockBadge = UI(ctx, HomeArt + "home_badge_lock.png");
        card.defaultThumb = ctx.thumbDefault;
        card.mysteryThumb = UI(ctx, HomeArt + "home_card_locked_pic.png");
        card.mysteryTitle = "???";
        card.mysteryGray = false;   // ảnh hộp quà khoá đã xám sẵn
        card.grayMaterial = ctx.grayMaterial;

        var frameGo = NewUI("frame", root.transform);
        Stretch((RectTransform)frameGo.transform);
        card.frame = AddImage(frameGo, cardSpr, Color.white, false);
        card.frame.raycastTarget = true;
        card.button = frameGo.AddComponent<Button>();
        card.button.targetGraphic = card.frame;

        // Ảnh level đặt lên ô ảnh be (bo góc bằng photo_mask)
        var window = NewUI("thumb-mask", root.transform);
        Place(window, Center, Center, CardWindowCenterPx * CardScale, CardWindowPx * CardScale - new Vector2(6, 6));
        AddImage(window, Art(WinArt + "photo_mask.png", null), Color.white, false).raycastTarget = false;
        window.AddComponent<Mask>().showMaskGraphic = false;
        var thumbGo = NewUI("thumb", window.transform);
        Stretch((RectTransform)thumbGo.transform);
        card.thumb = AddImage(thumbGo, ctx.thumbDefault, Color.white, false);
        card.thumb.raycastTarget = false;
        card.thumb.preserveAspect = false;

        // Ô số góc trên-trái (~95)
        var numSpr = UI(ctx, HomeArt + "home_card_numtag.png");
        var tag = ArtImage(root.transform, "tag", numSpr, TopLeft, new Vector2(30, -28), 88f / numSpr.rect.width);
        card.numberText = AddTextAt(tag.transform, "number", "1", 50, ColText, Center, new Vector2(0, 0),
            new Vector2(80, 70), TextAlignmentOptions.Center, FontStyles.Bold);

        // Huy hiệu góc dưới-phải ô ảnh (~85)
        Vector2 windowBR = (CardWindowCenterPx + new Vector2(CardWindowPx.x / 2f, -CardWindowPx.y / 2f)) * CardScale;
        var badgeGo = NewUI("badge", root.transform);
        Place(badgeGo, Center, Center, windowBR + new Vector2(-18, 18), new Vector2(85, 85));
        card.badge = AddImage(badgeGo, card.playBadge, Color.white, false);
        card.badge.raycastTarget = false;
        card.badge.preserveAspect = true;

        // Tên level ở dải dưới (y 270..400 px), tối đa 2 dòng
        float captionY = -(335f - 200f) * CardScale;
        card.titleText = Txt(root.transform, "title", "Weekend Escape", 40, ColText, new Vector2(0, captionY),
            new Vector2(frameSize.x * 0.86f, 100));
        card.titleText.enableAutoSizing = true;
        card.titleText.fontSizeMin = 24;
        card.titleText.fontSizeMax = 40;
        card.titleText.lineSpacing = -18;
        card.uppercaseTitle = false;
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

        // HUD mới (Design/ref/hud_demo_v3.png, sprite 9_hud_moi). Toạ độ theo khung 1080 ngang, tính từ mép trên (px).
        const string hud = "04_Man_choi_Gameplay/9_hud_moi/";
        var top = NewUI("Top", safe);
        Place(top, new Vector2(0f, 1f), new Vector2(1f, 1f), new Vector2(0, -200), new Vector2(0, 400));
        Vector2 L(float x, float y) => new Vector2(x, -y);            // neo trái-trên
        Vector2 R(float x, float y) => new Vector2(x - 1080f, -y);    // neo phải-trên (bám mép phải khi màn rộng)
        Vector2 C(float x, float y) => new Vector2(x - 540f, -y);     // neo giữa-trên

        // Tạm dừng: tâm (105,125), đường kính ~145
        var pauseSpr = UI(ctx, hud + "hud_btn_pause.png");
        ui.btnPause = ArtButton(top.transform, "btn-pause", pauseSpr, TopLeft, L(105, 125), 145f / pauseSpr.rect.height, ctx, null, out _);

        // Thanh thời gian: x 210..850, tâm y 140, cao 85. Khung + dải xanh đều 9-slice (bo tròn hai đầu).
        var frameSpr = UI(ctx, hud + "hud_bar_frame.png");
        var fillSpr = UI(ctx, hud + "hud_bar_fill.png");
        const float barW = 640f, barH = 85f;
        var bar = NewUI("timebar", top.transform);
        Place(bar, TopCenter, TopCenter, C(530, 140), new Vector2(barW, barH));
        var frameImg = AddImage(bar, frameSpr, Color.white, false);
        frameImg.type = Image.Type.Sliced;
        frameImg.pixelsPerUnitMultiplier = frameSpr.rect.height / barH;
        frameImg.raycastTarget = false;
        // Dải xanh nằm trong rãnh (rãnh ~ 54% bề cao khung, lệch trái/phải ~ 5% bề cao)
        float fillH = barH * 0.54f, inset = barH * 0.2f;
        var fillGo = NewUI("fill", bar.transform);
        var fillRt = (RectTransform)fillGo.transform;
        fillRt.anchorMin = new Vector2(0f, 0.5f);
        fillRt.anchorMax = new Vector2(0f, 0.5f);
        fillRt.pivot = new Vector2(0f, 0.5f);
        fillRt.anchoredPosition = new Vector2(inset, 1f);
        fillRt.sizeDelta = new Vector2(barW - inset * 2f, fillH);
        var fillImg = AddImage(fillGo, fillSpr, Color.white, false);
        fillImg.type = Image.Type.Sliced;
        fillImg.pixelsPerUnitMultiplier = fillSpr.rect.height / fillH;
        fillImg.raycastTarget = false;
        ui.timeFill = fillImg;

        // 3 sao trên mép trên của thanh, cỡ ~70. Sao 2, 3 nằm đúng mốc mất sao (tỉ lệ thời gian còn lại):
        // dải xanh lùi qua sao nào thì sao đó tắt. Sao 1 (luôn giữ) ở đầu trái.
        var starOn = UI(ctx, hud + "hud_star_on.png");
        var starOff = UI(ctx, hud + "hud_star_off.png");
        var row = bar.AddComponent<StarRow>();
        row.onSprite = starOn;
        row.offSprite = starOff;
        row.stars = new Image[3];
        var ms = ctx.gameConfig.starMilestones;
        float hiM = ms != null && ms.Length > 0 ? Mathf.Max(ms) : 0.66f;
        float loM = ms != null && ms.Length > 1 ? Mathf.Min(ms) : 0.33f;
        float[] at = { 0.07f, loM, hiM };
        float trackW = barW - inset * 2f;
        for (int i = 0; i < 3; i++)
        {
            var st = ArtImage(bar.transform, "star-" + (i + 1), starOn, new Vector2(0f, 0.5f),
                new Vector2(inset + trackW * at[i], barH * 0.38f), 70f / starOn.rect.height);
            st.preserveAspect = true;
            row.stars[i] = st;
        }
        ui.starRow = row;

        // Đồng hồ: tâm (930,125), rộng ~195, đè lên đầu phải thanh. Giờ bằng TMP giữa mặt đồng hồ.
        var timerSpr = UI(ctx, hud + "hud_timer_badge.png");
        float timerScale = 195f / timerSpr.rect.width;
        var timer = ArtImage(top.transform, "timer", timerSpr, TopRight, R(930, 125), timerScale);
        Vector2 ts = timer.rectTransform.sizeDelta;
        ui.timeText = AddTextAt(timer.transform, "time", "3:00", 54, ColText, Center, new Vector2(-ts.x * 0.02f, -ts.y * 0.07f),
            new Vector2(ts.x * 0.7f, ts.y * 0.4f), TextAlignmentOptions.Center, FontStyles.Bold);
        var adSpr = UI(ctx, hud + "hud_badge_ad.png");
        AdBadge(timer.transform, adSpr, ts.x);

        // Tên level (thay cho "Level N"): giữa màn, y 250
        ui.levelText = null;
        ui.titleText = Txt(top.transform, "title", "Bunny Surprise", 60, ColText, C(540, 250), new Vector2(760, 80),
            FontStyles.Bold, TopCenter);
        ui.titleText.enableAutoSizing = true;
        ui.titleText.fontSizeMin = 36;
        ui.titleText.fontSizeMax = 60;
        ui.titleText.textWrappingMode = TextWrappingModes.NoWrap;

        // Skip (trái) và Hint (phải), đường kính ~160, có huy hiệu quảng cáo ở góc dưới-phải.
        var skipSpr = UI(ctx, hud + "hud_btn_skip.png");
        ui.btnSkip = ArtButton(top.transform, "btn-skip", skipSpr, TopLeft, L(110, 305), 160f / skipSpr.rect.height, ctx, null, out _);
        AdBadge(ui.btnSkip.transform, adSpr, 160f);
        var hintSpr = UI(ctx, hud + "hud_btn_hint.png");
        ui.btnHint = ArtButton(top.transform, "btn-hint", hintSpr, TopRight, R(960, 315), 160f / hintSpr.rect.height, ctx, null, out _);
        AdBadge(ui.btnHint.transform, adSpr, 160f);

        // Cheat WIN / LOSE / RESET nằm trong popup Setting (BuildPopupSetting).

        BuildGameHud(ui, safe, ctx);   // GameBuilder.Game.cs

        SavePrefab(ui.gameObject, UICanvasDir + "/GamePlay.prefab");
    }

    /// <summary>Huy hiệu quảng cáo ~40% cỡ nút, ở góc dưới-phải.</summary>
    static void AdBadge(Transform parent, Sprite badge, float parentSize)
    {
        if (badge == null) return;
        var img = ArtImage(parent, "badge-ad", badge, Center, new Vector2(parentSize * 0.34f, -parentSize * 0.3f),
            parentSize * 0.4f / badge.rect.width);
        img.preserveAspect = true;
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

        // Thẻ ảnh (to, kiểu bài đăng). Từ trên xuống: ruy băng "Completed!" đè mép trên -> tên level -> ảnh chụp trong khung
        // -> 3 sao -> sao thích, bình luận, Share. Thẻ = set_panel 9-slice 880x1200 (toạ độ dưới đây tính từ tâm thẻ).
        ui.sparkleSprite = Art("UI/08_Thang_Win/6_hieu_ung/WinSparkle.png", null);
        const float cardW = 880f, cardH = 1200f;
        var cardGo = NewUI("photo-card", root);
        Place(cardGo, Center, Center, new Vector2(0, 60), new Vector2(cardW, cardH));
        var cardImg = AddImage(cardGo, UI(ctx, SettingArt + "set_panel.png"), Color.white, true);
        cardImg.pixelsPerUnitMultiplier = 1.35f;
        cardImg.raycastTarget = false;
        var card = cardGo.transform;
        float top = cardH * 0.5f;

        // Tên level (thay "Level N")
        ui.titleText = Txt(card, "title", "Bunny Surprise", 56, ColText, new Vector2(0, top - 145), new Vector2(760, 76));
        ui.titleText.enableAutoSizing = true;
        ui.titleText.fontSizeMin = 32;
        ui.titleText.fontSizeMax = 56;
        ui.titleText.textWrappingMode = TextWrappingModes.NoWrap;

        // Ảnh chụp: khung win_photo_frame (viền ~38/600) đè lên ảnh; ảnh (bo góc bằng photo_mask) thụt vào dưới viền.
        var frameSpr = Art(WinArt + "win_photo_frame.png", null);
        Vector2 frameSize = new Vector2(760f, 730f);
        float frameY = top - 185f - frameSize.y * 0.5f;
        float border = frameSpr != null ? 38f * frameSize.x / frameSpr.rect.width : 30f;
        var window = NewUI("photo-window", card);
        Place(window, Center, Center, new Vector2(0, frameY), frameSize - Vector2.one * (border * 2f - 8f));
        AddImage(window, null, new Color32(253, 239, 220, 255), false).raycastTarget = false;
        var mask = NewUI("photo-mask", window.transform);
        Stretch((RectTransform)mask.transform);
        AddImage(mask, Art(WinArt + "photo_mask.png", null), Color.white, false).raycastTarget = false;
        mask.AddComponent<Mask>().showMaskGraphic = false;
        var photo = NewUI("photo", mask.transform);
        Stretch((RectTransform)photo.transform);
        ui.photo = photo.AddComponent<RawImage>();
        ui.photo.color = new Color(1, 1, 1, 0);
        ui.photo.raycastTarget = false;
        if (frameSpr != null)
        {
            var fr = NewUI("photo-frame", card);
            Place(fr, Center, Center, new Vector2(0, frameY), frameSize);
            AddImage(fr, frameSpr, Color.white, false).raycastTarget = false;
        }
        ui.sparkleHost = (RectTransform)card;

        // 3 sao của level (sao HUD), dưới ảnh
        var starOn = UI(ctx, "04_Man_choi_Gameplay/9_hud_moi/hud_star_on.png");
        var row = NewUI("stars", card);
        Place(row, Center, Center, new Vector2(0, frameY - frameSize.y * 0.5f - 75f), new Vector2(360, 100));
        ui.starRow = row.AddComponent<StarRow>();
        ui.starRow.onSprite = starOn;
        ui.starRow.offSprite = UI(ctx, "04_Man_choi_Gameplay/9_hud_moi/hud_star_off.png");
        ui.starRow.stars = new Image[3];
        for (int i = 0; i < 3; i++)
        {
            var st = ArtImage(row.transform, "star-" + (i + 1), starOn, Center, new Vector2((i - 1) * 112f, 0), 92f / starOn.rect.height);
            st.preserveAspect = true;
            ui.starRow.stars[i] = st;
        }

        // Hàng icon: sao thích + bình luận (trái), Share (phải)
        float iconY = -top + 95f;
        ui.likeOff = Art(WinArt + "ic_heart_line.png", null);
        ui.likeOn = Art(WinArt + "ic_heart_fill.png", null);
        ui.btnLike = ArtButton(card, "btn-like", ui.likeOff, Center, new Vector2(-330, iconY), 0.95f, ctx, null, out _);
        ui.likeIcon = (Image)ui.btnLike.targetGraphic;
        ArtImage(card, "comment", Art(WinArt + "ic_comment.png", null), Center, new Vector2(-225, iconY), 0.95f);
        ui.btnShare = PillButton(card, "btn-share", UI(ctx, SettingArt + "set_btn_blue.png"),
            Art(WinArt + "ic_share_cream.png", null), "Share", new Vector2(255, iconY), ctx, 250f, 90f, fontSize: 40f);

        // Ruy băng "Completed!" (chữ vẽ sẵn): rộng ~102% thẻ, đè xuống mép trên thẻ 1/3 bề cao ruy băng.
        // Con cuối của thẻ lúc dựng -> nằm trên thẻ; lấp lánh sinh lúc chạy (cũng con của thẻ) nằm trên ruy băng.
        var header = Art(WinArt + "win_header_completed.png", null);
        if (header != null)
        {
            float hs = cardW * 1.02f / header.rect.width, hh = header.rect.height * hs;
            ArtImage(card, "header", header, Center, new Vector2(0, top + hh * 0.5f - hh / 3f), hs);
        }

        // Không hiện hàng thưởng (+sao / +xu): thưởng vẫn được LevelManager.Win() cộng vào dữ liệu.

        // Next: thân xanh lá + mũi tên kem bên phải chữ (mũi tên xanh để dự phòng: đặt lên nút xanh sẽ chìm).
        ui.btnNext = PillButton(root, "btn-next", UI(ctx, SettingArt + "set_btn_green.png"), Art(WinArt + "ic_next_cream.png", null),
            "Next", new Vector2(0, -690), ctx, 440f, 160f, iconRight: true, fontSize: 70f, iconH: 0.6f);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupWin.prefab");
    }

    /// <summary>
    /// Popup hết giờ (Design/ref/lose_demo_v1.png): khung Setting 9-slice, ruy băng "Time's Up!" (chữ vẽ sẵn),
    /// đồng hồ 0:00, dòng "Out of time!", Home (xanh) + Replay (vàng). Không hồi sinh (GDD).
    /// </summary>
    static void BuildPopupLose(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupLose>("PopupLose");
        const string dir = "09_Thua_Lose/9_lose_moi/";
        var panel = SheetPopup(ui, UI(ctx, SettingArt + "set_panel.png"), 880f, 830f);

        var header = UI(ctx, dir + "lose_header_timesup.png");
        ArtImage(panel, "title", header, TopCenter, new Vector2(0, 20), 700f / header.rect.width);
        var art = UI(ctx, dir + "lose_timeup_art.png");
        ArtImage(panel, "timeup", art, TopCenter, new Vector2(0, -300), 0.55f * 880f / art.rect.width);
        ui.levelText = null;
        ui.reasonText = Txt(panel, "reason", "Out of time!", 66, ColText, new Vector2(0, -575), new Vector2(760, 90),
            FontStyles.Bold, TopCenter);

        ui.btnHome = PillButton(panel, "btn-home", UI(ctx, SettingArt + "set_btn_blue.png"), UI(ctx, SettingArt + "set_ic_home.png"),
            "Home", new Vector2(-205, -720), ctx, anchor: TopCenter);
        ui.btnRetry = PillButton(panel, "btn-replay", UI(ctx, SettingArt + "set_btn_yellow.png"),
            UI(ctx, SettingArt + "set_ic_replay_yellow.png"), "Replay", new Vector2(205, -720), ctx, anchor: TopCenter);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupLose.prefab");
    }

    const string SettingArt = "01_Cai_dat_Setting/9_setting_moi/";

    /// <summary>
    /// Popup Setting kiểu sổ dán (Design/ref/setting_demo_v1.png): khung kem 9-slice, ruy băng hồng "Settings", nút X san hô,
    /// 3 dòng Music / Sound / Vibration (icon tròn + nhãn + nút gạt), Home / Replay khi mở trong ván, "Privacy Policy" ở đáy.
    /// Khung neo theo mép trên: mở từ Home (không có Home/Replay) thì khung ngắn lại (PopupSetting.OnInitt).
    /// </summary>
    static void BuildPopupSetting(Ctx ctx)
    {
        var ui = NewCanvasRoot<PopupSetting>("PopupSetting");
        const float panelW = 880f, hInGame = 930f, hMenu = 735f;
        var panel = SheetPopup(ui, UI(ctx, SettingArt + "set_panel.png"), panelW, hInGame);
        ui.panel = panel;
        ui.panelHeightInGame = hInGame;
        ui.panelHeightMenu = hMenu;

        var ribbon = ArtImage(panel, "title", UI(ctx, SettingArt + "set_title_ribbon.png"), TopCenter, new Vector2(0, 5), 640f / 660f);
        var title = Txt(ribbon.transform, "label", "Settings", 76, ColText, new Vector2(0, 14), new Vector2(460, 100));
        title.textWrappingMode = TextWrappingModes.NoWrap;
        var close = UI(ctx, SettingArt + "set_btn_close.png");
        ui.btnClose = ArtButton(panel, "btn-close", close, TopRight, new Vector2(-30, -25), 125f / close.rect.width, ctx, null, out _);

        var toggleOn = UI(ctx, SettingArt + "set_toggle_on.png");
        ui.bgOn = toggleOn;
        ui.bgOff = UI(ctx, SettingArt + "set_toggle_off.png");
        ui.music = SettingRow(panel, "music", -195, UI(ctx, SettingArt + "set_ic_music.png"), "Music", toggleOn, ctx);
        ui.sound = SettingRow(panel, "sound", -365, UI(ctx, SettingArt + "set_ic_sound.png"), "Sound", toggleOn, ctx);
        ui.vibrate = SettingRow(panel, "vibrate", -535, UI(ctx, SettingArt + "set_ic_vibration.png"), "Vibration", toggleOn, ctx);

        // Chỉ hiện khi mở trong ván chơi (tạm dừng)
        var inGame = NewUI("InGame", panel);
        Place(inGame, TopCenter, TopCenter, new Vector2(0, -730), new Vector2(820, 150));
        ui.inGameGroup = inGame;
        ui.btnHome = PillButton(inGame.transform, "btn-home", UI(ctx, SettingArt + "set_btn_blue.png"),
            UI(ctx, SettingArt + "set_ic_home.png"), "Home", new Vector2(-205, 0), ctx);
        ui.btnReplay = PillButton(inGame.transform, "btn-replay", UI(ctx, SettingArt + "set_btn_green.png"),
            UI(ctx, SettingArt + "set_ic_replay_green.png"), "Replay", new Vector2(205, 0), ctx);

        // Cheat (Editor / Development build, chỉ trong ván chơi): hàng dưới Home / Replay; panel cao thêm khi hiện.
        const float cheatH = 125f;
        ui.cheatExtraHeight = cheatH;
        var cheat = NewUI("Cheat", panel);
        Place(cheat, TopCenter, TopCenter, new Vector2(0, -870), new Vector2(820, 100));
        ui.cheatGroup = cheat;
        ui.btnCheatWin = AddButtonAt(cheat.transform, "btn-cheat-win", "WIN", ColGreen, Center, new Vector2(-260, 0),
            new Vector2(230, 90), ctx, out _, 40);
        ui.btnCheatLose = AddButtonAt(cheat.transform, "btn-cheat-lose", "LOSE", ColRed, Center, new Vector2(0, 0),
            new Vector2(230, 90), ctx, out _, 40);
        ui.btnCheatReset = AddButtonAt(cheat.transform, "btn-cheat-reset", "RESET", ColGrey, Center, new Vector2(260, 0),
            new Vector2(230, 90), ctx, out _, 40);

        AddTextAt(panel, "privacy", "Privacy Policy", 38, ColText, new Vector2(0.5f, 0f), new Vector2(0, 62), new Vector2(500, 60),
            TextAlignmentOptions.Center, FontStyles.Bold);

        SavePrefab(ui.gameObject, UICanvasDir + "/PopupSetting.prefab");
    }

    /// <summary>Popup khung 9-slice (rộng x cao cho trước), neo mép trên để đổi chiều cao không xê dịch nội dung.</summary>
    static RectTransform SheetPopup(UICanvas ui, Sprite frame, float width, float height)
    {
        var bg = NewUI("bg", ui.transform);
        Stretch((RectTransform)bg.transform);
        AddImage(bg, null, ColOverlay, false);   // Raycast ON: chặn chạm xuyên xuống gameplay
        var safe = NewSafeArea(ui.transform);
        var container = NewUI("Container", safe);
        Stretch((RectTransform)container.transform);
        var go = NewUI("popup", container.transform);
        Place(go, Center, Center, Vector2.zero, new Vector2(width, height));
        var rt = (RectTransform)go.transform;
        rt.pivot = new Vector2(0.5f, 1f);
        rt.anchoredPosition = new Vector2(0, height * 0.5f + 30f);
        var img = AddImage(go, frame, Color.white, true);
        img.pixelsPerUnitMultiplier = 1.35f;   // góc bo ~70 px
        go.AddComponent<AnimOpenUI>();
        return rt;
    }

    /// <summary>Dòng Setting: nền 9-slice (cả dòng là nút), icon tròn trái, nhãn, nút gạt phải (đổi sprite on/off).</summary>
    static PopupSetting.SettingToggle SettingRow(Transform panel, string name, float y, Sprite icon, string label, Sprite toggle, Ctx ctx)
    {
        var rowSpr = UI(ctx, SettingArt + "set_row_bg.png");
        var btn = AddButtonAt(panel, "row-" + name, "", ColGrey, TopCenter, new Vector2(0, y), new Vector2(770, 150), ctx, out var lbl, 40, rowSpr);
        lbl.gameObject.SetActive(false);
        var bgImg = (Image)btn.targetGraphic;
        bgImg.type = Image.Type.Sliced;
        bgImg.pixelsPerUnitMultiplier = rowSpr.rect.height / 150f;
        var ic = ArtImage(btn.transform, "icon", icon, new Vector2(0f, 0.5f), new Vector2(80, 0), 125f / icon.rect.height);
        ic.preserveAspect = true;
        var t = AddTextAt(btn.transform, "label", label, 58, ColText, new Vector2(0f, 0.5f), new Vector2(345, 2), new Vector2(360, 90),
            TextAlignmentOptions.Left, FontStyles.Bold);
        t.textWrappingMode = TextWrappingModes.NoWrap;
        var sw = ArtImage(btn.transform, "toggle", toggle, new Vector2(1f, 0.5f), new Vector2(-105, 0), 165f / toggle.rect.width);
        sw.preserveAspect = true;
        return new PopupSetting.SettingToggle { button = btn, background = sw, icon = ic, iconOn = icon, iconOff = icon };
    }

    /// <summary>
    /// Nút viên thuốc: thân 9-slice trơn + icon (~iconH cao) + chữ nâu đậm. Mặc định icon trái, chữ phải;
    /// iconRight thì chữ trái, icon phải (Next).
    /// </summary>
    static Button PillButton(Transform parent, string name, Sprite body, Sprite icon, string label, Vector2 pos, Ctx ctx,
        float width = 380f, float height = 140f, Vector2? anchor = null, bool iconRight = false, float fontSize = 58f, float iconH = 0.7f)
    {
        var btn = AddButtonAt(parent, name, label, ColGrey, anchor ?? Center, pos, new Vector2(width, height), ctx, out var lbl, fontSize, body);
        var img = (Image)btn.targetGraphic;
        img.type = Image.Type.Sliced;
        img.pixelsPerUnitMultiplier = body.rect.height / height;
        lbl.color = ColText;
        lbl.textWrappingMode = TextWrappingModes.NoWrap;
        float side = height * 0.18f, slot = height * 0.95f;
        lbl.rectTransform.offsetMin = new Vector2(iconRight ? side : slot, height * 0.08f);
        lbl.rectTransform.offsetMax = new Vector2(iconRight ? -slot : -side, 0);
        var ic = ArtImage(btn.transform, "icon", icon, new Vector2(iconRight ? 1f : 0f, 0.5f),
            new Vector2((iconRight ? -1f : 1f) * height * 0.58f, height * 0.04f), height * iconH / icon.rect.height);
        ic.preserveAspect = true;
        return btn;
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
