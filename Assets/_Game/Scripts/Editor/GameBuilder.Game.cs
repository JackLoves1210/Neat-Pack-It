using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEngine;

/// <summary>
/// Builder — phần RIÊNG của Make It Fit:
///   LoadGameArt        : nạp sprite art thật (Assets/_Game/Art/UI/...) vào ctx; thiếu file -> placeholder + cảnh báo.
///   ConfigureGameConfig: đồng bộ danh sách level (JSON) + LevelInfo từ Design/merge_book.md.
///   CreatePoolPrefabs  : object spawn nhiều lần -> prefab ở Prefabs/Pool.
///   BuildWorld         : nền bàn gỗ trong scene GamePlay.
/// Prefab UI (Home, HUD, popup) ở GameBuilder.UI.cs.
/// </summary>
public static partial class GameBuilder
{
    const string MergeBookPath = "Design/merge_book.md";

    partial class Ctx
    {
        public Material outlineFont;

        // Nền + logo + loading
        public Sprite homeBg, homeScreenBg, gameBg, logo, loadingText, loadingBarBg, loadingBarFill;

        // Home
        public Sprite cardFrame, cardFrameCurrent, cardTag, badgeDone, badgePlay, badgeAdLock, chapterRibbon, tapePink, tapeMint, thumbDefault;
        public Material grayMaterial;
        public Sprite btnPlay, btnPlayLocked, btnPrev, btnNext, btnSettingGear, btnSticker, heartPill;

        // Sao (tim)
        public Sprite heartOn, heartOff;

        // HUD
        public Sprite timeHolder, timeFill, timeMark, timerIcon, btnHintFrame, hintIcon;

        // Popup
        public Sprite winPop, winTitle, winPhoto, btnNextBaked, btnHomeFrame, homeIcon;
        public Sprite losePop, loseTitle, capyTimeUp, btnReplayBaked, btnOrange, btnGreen;
        public Sprite settingPop, settingTitle, btnClose, toggleOn, toggleOff;
        public Sprite icMusicOn, icMusicOff, icSoundOn, icSoundOff, icVibrateOn, icVibrateOff;
        public Sprite levelInfoTape, noticePop;
    }

    static Sprite UI(Ctx ctx, string relativePath) => Art("UI/" + relativePath, ctx.uiSliced);

    static void LoadGameArt(Ctx ctx)
    {
        ctx.outlineFont = AssetDatabase.LoadAssetAtPath<Material>(
            "Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF - Outline.mat");

        ctx.homeBg = UI(ctx, "00_Khoi_dong_Loading/4_nen/ui_BG.png");
        ctx.homeScreenBg = UI(ctx, "10_Trang_chu_Home/4_nen/bg_home.png");
        ctx.gameBg = UI(ctx, "10_Trang_chu_Home/4_nen/BG32.png");
        ctx.logo = UI(ctx, "00_Khoi_dong_Loading/5_chu_logo/ui_logo.png");
        ctx.loadingText = UI(ctx, "00_Khoi_dong_Loading/5_chu_logo/ui_loading_text.png");
        ctx.loadingBarBg = UI(ctx, "00_Khoi_dong_Loading/6_hieu_ung/ui_loadingbar_1.png");
        ctx.loadingBarFill = UI(ctx, "00_Khoi_dong_Loading/6_hieu_ung/ui_loadingbar_2.png");

        // Home 6 thẻ / chapter (khung polaroid + ảnh level phía sau ô ảnh)
        ctx.cardFrame = UI(ctx, "10_Trang_chu_Home/6_home6/card_frame.png");
        ctx.cardFrameCurrent = UI(ctx, "10_Trang_chu_Home/6_home6/card_frame_current.png");
        ctx.cardTag = UI(ctx, "10_Trang_chu_Home/6_home6/card_tag.png");
        ctx.badgeDone = UI(ctx, "10_Trang_chu_Home/6_home6/badge_check.png");
        ctx.badgePlay = UI(ctx, "10_Trang_chu_Home/6_home6/badge_play.png");
        ctx.badgeAdLock = UI(ctx, "10_Trang_chu_Home/6_home6/badge_adlock.png");
        ctx.chapterRibbon = UI(ctx, "10_Trang_chu_Home/6_home6/ribbon.png");
        ctx.tapePink = UI(ctx, "10_Trang_chu_Home/6_home6/tape_pink.png");
        ctx.tapeMint = UI(ctx, "10_Trang_chu_Home/6_home6/tape_mint.png");
        ctx.thumbDefault = UI(ctx, "10_Trang_chu_Home/7_thumb/thumb_default.png");
        ctx.grayMaterial = GrayMaterial();
        ctx.btnPlay = UI(ctx, "10_Trang_chu_Home/1_nut/btn_play.png");
        ctx.btnPlayLocked = UI(ctx, "10_Trang_chu_Home/1_nut/btn_play_locked.png");
        ctx.btnPrev = UI(ctx, "10_Trang_chu_Home/1_nut/btn_prev.png");
        ctx.btnNext = UI(ctx, "10_Trang_chu_Home/1_nut/btn_next.png");
        ctx.btnSettingGear = UI(ctx, "10_Trang_chu_Home/1_nut/btn_setting.png");
        ctx.btnSticker = UI(ctx, "10_Trang_chu_Home/1_nut/btn_sticker.png");
        ctx.heartPill = UI(ctx, "08_Thang_Win/2_icon/ui_heart_currency.png");

        ctx.heartOn = UI(ctx, "08_Thang_Win/2_icon/ic_heart.png");
        ctx.heartOff = UI(ctx, "08_Thang_Win/2_icon/ic_heart_grey.png");

        ctx.timeHolder = UI(ctx, "04_Man_choi_Gameplay/2_icon/ui_time_holder.png");
        ctx.timeFill = UI(ctx, "04_Man_choi_Gameplay/2_icon/ui_time_green.png");
        ctx.timeMark = UI(ctx, "04_Man_choi_Gameplay/2_icon/ui_time_count.png");
        ctx.timerIcon = UI(ctx, "16_UI_trong_level/2_icon/ui_timer_1_0.png");
        ctx.btnHintFrame = UI(ctx, "04_Man_choi_Gameplay/1_nut/btn_hint.png");
        ctx.hintIcon = UI(ctx, "13_Qua_hang_ngay_DailyGift/2_icon/ic_hint.png");

        ctx.winPop = UI(ctx, "08_Thang_Win/3_khung_popup/ui_win_pop.png");
        ctx.winTitle = UI(ctx, "08_Thang_Win/5_chu_logo/ui_win_title.png");
        ctx.winPhoto = UI(ctx, "08_Thang_Win/3_khung_popup/ui_screenshot_1.png");
        ctx.btnNextBaked = UI(ctx, "08_Thang_Win/1_nut/btn_next.png");
        ctx.btnHomeFrame = UI(ctx, "04_Man_choi_Gameplay/1_nut/btn_home_hint.png");
        ctx.homeIcon = UI(ctx, "04_Man_choi_Gameplay/2_icon/ic_home.png");

        ctx.losePop = UI(ctx, "09_Thua_Lose/3_khung_popup/ui_lose_pop.png");
        ctx.loseTitle = UI(ctx, "09_Thua_Lose/5_chu_logo/ui_lose_title.png");
        ctx.capyTimeUp = UI(ctx, "09_Thua_Lose/2_icon/ic_capy_timeup.png");
        ctx.btnReplayBaked = UI(ctx, "09_Thua_Lose/1_nut/ui_replay.png");
        ctx.btnOrange = UI(ctx, "03_Popup_chung/1_nut/btn_no.png");
        ctx.btnGreen = UI(ctx, "03_Popup_chung/1_nut/btn_ok.png");

        ctx.settingPop = UI(ctx, "01_Cai_dat_Setting/3_khung_popup/ui_setting_1.png");
        ctx.settingTitle = UI(ctx, "01_Cai_dat_Setting/5_chu_logo/ui_setting_title.png");
        ctx.btnClose = UI(ctx, "01_Cai_dat_Setting/1_nut/btn_x.png");
        ctx.toggleOn = UI(ctx, "01_Cai_dat_Setting/1_nut/btn_setting_common.png");
        ctx.toggleOff = UI(ctx, "01_Cai_dat_Setting/1_nut/btn_setting_off.png");
        ctx.icMusicOn = UI(ctx, "01_Cai_dat_Setting/2_icon/ic_music_on.png");
        ctx.icMusicOff = UI(ctx, "01_Cai_dat_Setting/2_icon/ic_music_off.png");
        ctx.icSoundOn = UI(ctx, "01_Cai_dat_Setting/2_icon/ic_sound_on.png");
        ctx.icSoundOff = UI(ctx, "01_Cai_dat_Setting/2_icon/ic_soundoff.png");
        ctx.icVibrateOn = UI(ctx, "01_Cai_dat_Setting/2_icon/ic_vibration_on.png");
        ctx.icVibrateOff = UI(ctx, "01_Cai_dat_Setting/2_icon/ic_vibration_off.png");

        ctx.levelInfoTape = UI(ctx, "12_Thong_tin_level_LevelInfo/3_khung_popup/popup_replay.png");
        ctx.noticePop = UI(ctx, "03_Popup_chung/2_icon/ui_notice.png");
    }

    const string ThumbDir = "10_Trang_chu_Home/7_thumb";
    const string GrayMaterialPath = GameRoot + "/Materials/UIGrayscale.mat";

    /// <summary>Vật liệu xám cho ảnh level đang khoá (shader NeatPack/UIGrayscale); tạo asset nếu chưa có.</summary>
    static Material GrayMaterial()
    {
        var mat = AssetDatabase.LoadAssetAtPath<Material>(GrayMaterialPath);
        if (mat != null) return mat;
        var shader = Shader.Find("NeatPack/UIGrayscale");
        if (shader == null)
        {
            Debug.LogWarning($"[{GameInfo.Name}] Chưa có shader NeatPack/UIGrayscale — ảnh level khoá sẽ không xám.");
            return null;
        }
        Directory.CreateDirectory(Path.GetDirectoryName(GrayMaterialPath));
        mat = new Material(shader);
        AssetDatabase.CreateAsset(mat, GrayMaterialPath);
        return mat;
    }

    static void ConfigureGameConfig(Ctx ctx)
    {
        var cfg = ctx.gameConfig;
        cfg.levelInfos = SyncLevelInfos(cfg.levelInfos);
        SyncLevels(cfg);   // GameBuilder.Levels.cs: JSON + LevelArt theo số level
        cfg.levelsPerChapter = HomeCardsPerPage;
        cfg.levelThumbs = new Sprite[cfg.levels.Length];
        for (int i = 0; i < cfg.levelThumbs.Length; i++)
        {
            cfg.levelThumbs[i] = AssetDatabase.LoadAssetAtPath<Sprite>($"{ArtDir}/UI/{ThumbDir}/thumb_{i + 1:000}.png");
        }
        cfg.backgroundColor = ColBg;
        EditorUtility.SetDirty(cfg);
    }

    /// <summary>
    /// Đọc thứ tự stage từ merge_book.md ("## L1 · suitcase-a — "Weekend Escape" (Suitcase)").
    /// Giữ nguyên description/caption/hashtag designer đã sửa (khớp theo stageId); chỗ trống -> sinh mặc định.
    /// </summary>
    static LevelInfo[] SyncLevelInfos(LevelInfo[] old)
    {
        if (!File.Exists(MergeBookPath))
        {
            Debug.LogWarning($"[{GameInfo.Name}] Không thấy {MergeBookPath} — giữ nguyên danh sách LevelInfo.");
            return old ?? new LevelInfo[0];
        }

        var byId = new Dictionary<string, LevelInfo>();
        if (old != null)
        {
            foreach (var info in old)
            {
                if (info != null && !string.IsNullOrEmpty(info.stageId)) byId[info.stageId] = info;
            }
        }

        var re = new Regex("^## L(\\d+) · (\\S+) — \"(.+)\" \\((.+)\\)\\s*$");
        var list = new List<LevelInfo>();
        foreach (var line in File.ReadAllLines(MergeBookPath))
        {
            var m = re.Match(line);
            if (!m.Success) continue;
            string id = m.Groups[2].Value;
            string title = m.Groups[3].Value;
            string theme = m.Groups[4].Value;

            byId.TryGetValue(id, out var keep);
            string tag = "#" + Regex.Replace(title, "[^A-Za-z0-9]", "");
            list.Add(new LevelInfo
            {
                stageId = id,
                title = title,
                theme = theme,
                description = NonEmpty(keep?.description, $"Fit everything neatly into the {theme.ToLowerInvariant()}!"),
                winCaption = NonEmpty(keep?.winCaption, "Packed with love and little dreams!"),
                winHashtags = NonEmpty(keep?.winHashtags, tag + " #NeatPack"),
            });
        }

        Debug.Log($"[{GameInfo.Name}] LevelInfo: {list.Count} stage từ {MergeBookPath}.");
        return list.ToArray();
    }

    static string NonEmpty(string value, string fallback) => string.IsNullOrEmpty(value) ? fallback : value;

    static void CreatePoolPrefabs(Ctx ctx)
    {
        // Block (món đồ) của bàn chơi
        ctx.poolPrefabs[PoolType.Block] = CreateBlockPrefab().gameObject;

        // TapVfx: vòng tròn loang khi chạm (thử pool + input; bỏ khi có gameplay kéo-thả)
        var go = new GameObject("TapVfx");
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = ctx.circle;
        sr.color = new Color(1f, 1f, 1f, 0.8f);
        sr.sortingOrder = 50;
        go.AddComponent<TapVfx>().sprite = sr;
        ctx.poolPrefabs[PoolType.TapVfx] = SavePrefab(go, PoolPrefabDir + "/TapVfx.prefab");
    }

    static void BuildWorld(Ctx ctx, Transform world, GameController controller)
    {
        // Nền, vali, khay và bàn chơi nằm trong scene Level_### riêng (GameBuilder.Levels.cs), load additive lúc chơi.
    }

    static void BuildGameHud(GamePlay ui, RectTransform safe, Ctx ctx)
    {
    }

    static void CreateGameUIPrefabs(Ctx ctx)
    {
    }
}
