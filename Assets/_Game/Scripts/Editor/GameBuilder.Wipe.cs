using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Builder — màn chuyển cảnh khép/mở theo hình + màn "Ads break!" (art: Art/UI/17_Chuyen_canh_Transition).</summary>
public static partial class GameBuilder
{
    const string WipeArtDir = "17_Chuyen_canh_Transition/";
    static readonly Color ColAdsBreak = new Color(0.36f, 0.27f, 0.29f, 1f);

    static void BuildScreenWipe(Transform parent, Ctx ctx)
    {
        // Trên CanvasBlockUI (400) và màn fade cũ (500); raycast để chặn chạm trong lúc chuyển.
        var canvasGo = NewCanvas("ScreenWipe", parent, 600, true);
        var wipe = canvasGo.AddComponent<ScreenWipe>();

        var coverGo = NewUI("cover", canvasGo.transform);
        Stretch((RectTransform)coverGo.transform);
        wipe.cover = AddImage(coverGo, null, Color.white, false);
        wipe.cover.raycastTarget = true;
        coverGo.SetActive(false);   // chỉ bật lúc đang chuyển cảnh; để bật thì màn trắng che hết scene trong Editor
        wipe.shader = Shader.Find("NeatPack/UIShapeWipe");
        if (wipe.shader == null) Debug.LogWarning($"[{GameInfo.Name}] Chưa có shader NeatPack/UIShapeWipe — chuyển cảnh sẽ chỉ mờ dần.");
        wipe.shape = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(ArtDir + "/UI/" + WipeArtDir + "wipe_cat.png");
        // Mọi ảnh pattern_*.png trong thư mục đều thành một hoạ tiết nền (thêm ảnh mới là có hoạ tiết mới).
        var patterns = new System.Collections.Generic.List<Texture2D>();
        string wipeDir = ArtDir + "/UI/" + WipeArtDir.TrimEnd('/');
        if (System.IO.Directory.Exists(wipeDir))
        {
            var files = System.IO.Directory.GetFiles(wipeDir, "pattern_*.png");
            System.Array.Sort(files, System.StringComparer.Ordinal);
            foreach (string f in files)
            {
                var tex = UnityEditor.AssetDatabase.LoadAssetAtPath<Texture2D>(f.Replace('\\', '/'));
                if (tex != null) patterns.Add(tex);
            }
        }
        wipe.patterns = patterns.ToArray();

        // Ads break: nền nâu tối, mèo, bảng chữ, vòng chấm xoay
        var ads = NewUI("ads-break", canvasGo.transform);
        Stretch((RectTransform)ads.transform);
        wipe.adsGroup = ads.AddComponent<CanvasGroup>();
        var bg = NewUI("bg", ads.transform);
        Stretch((RectTransform)bg.transform);
        AddImage(bg, null, ColAdsBreak, false);

        var spinner = ArtImage(ads.transform, "spinner", UI(ctx, WipeArtDir + "spinner.png"), Center, new Vector2(0, 330), 0.75f);
        wipe.spinner = spinner.rectTransform;
        var cat = ArtImage(ads.transform, "cat", UI(ctx, WipeArtDir + "ads_cat.png"), Center, new Vector2(0, 110), 0.62f);
        wipe.adsCat = cat.rectTransform;
        var plate = ArtImage(ads.transform, "plate", ctx.chapterRibbon, Center, new Vector2(0, -60), 0.5f);
        var label = Txt(plate.transform, "label", "Ads break!", 50, ColText, new Vector2(0, 4),
            new Vector2(plate.rectTransform.sizeDelta.x * 0.72f, 70));
        label.enableAutoSizing = true;
        label.fontSizeMin = 28;
        label.fontSizeMax = 50;
        ads.SetActive(false);
    }
}
