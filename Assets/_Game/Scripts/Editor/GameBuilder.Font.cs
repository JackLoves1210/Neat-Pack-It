using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

/// <summary>
/// Font game: Baloo 2 ExtraBold (Assets/_Game/Fonts). Tạo TMP font asset dạng Dynamic (tự thêm glyph khi cần, nên
/// gõ tiếng Việt vẫn hiện) + nạp sẵn ASCII và chữ Việt, kèm material viền cho chữ trên nút.
/// Đặt làm font mặc định của TMP và mọi text do builder tạo đều dùng font này.
/// </summary>
public static partial class GameBuilder
{
    const string FontTtfPath = "Assets/_Game/Fonts/Baloo2-ExtraBold.ttf";
    const string FontAssetPath = "Assets/_Game/Fonts/Baloo2-ExtraBold SDF.asset";
    const string FontOutlineMatPath = "Assets/_Game/Fonts/Baloo2-ExtraBold SDF - Outline.mat";

    const string VietChars =
        "ÀÁÂÃÈÉÊÌÍÒÓÔÕÙÚÝàáâãèéêìíòóôõùúýĂăĐđĨĩŨũƠơƯư" +
        "ẠạẢảẤấẦầẨẩẪẫẬậẮắẰằẲẳẴẵẶặẸẹẺẻẼẽẾếỀềỂểỄễỆệỈỉỊịỌọỎỏỐốỒồỔổỖỗỘộỚớỜờỞởỠỡỢợỤụỦủỨứỪừỬửỮữỰựỲỳỴỵỶỷỸỹ";

    /// <summary>Font cho mọi text builder tạo (null = giữ font mặc định TMP).</summary>
    static TMP_FontAsset gameFont;

    static void EnsureFont(Ctx ctx)
    {
        gameFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontAssetPath);
        if (gameFont == null)
        {
            var ttf = AssetDatabase.LoadAssetAtPath<Font>(FontTtfPath);
            if (ttf == null)
            {
                Debug.LogWarning($"[{GameInfo.Name}] Không thấy {FontTtfPath} — giữ font mặc định.");
                return;
            }
            gameFont = TMP_FontAsset.CreateFontAsset(ttf, 90, 9, GlyphRenderMode.SDFAA, 1024, 1024,
                AtlasPopulationMode.Dynamic, true);
            gameFont.name = "Baloo2-ExtraBold SDF";
            AssetDatabase.CreateAsset(gameFont, FontAssetPath);
            gameFont.atlasTexture.name = gameFont.name + " Atlas";
            AssetDatabase.AddObjectToAsset(gameFont.atlasTexture, gameFont);
            gameFont.material.name = gameFont.name + " Material";
            AssetDatabase.AddObjectToAsset(gameFont.material, gameFont);
        }

        string chars = "";
        for (char c = ' '; c <= '~'; c++) chars += c;
        gameFont.TryAddCharacters(chars + VietChars + "…•×–—“”‘’", out _);
        EditorUtility.SetDirty(gameFont);

        // Material viền (chữ sáng viền nâu đậm trên nút art)
        var outline = AssetDatabase.LoadAssetAtPath<Material>(FontOutlineMatPath);
        if (outline == null)
        {
            outline = new Material(gameFont.material);
            AssetDatabase.CreateAsset(outline, FontOutlineMatPath);
        }
        outline.shader = gameFont.material.shader;
        outline.SetTexture("_MainTex", gameFont.atlasTexture);
        outline.SetFloat("_TextureWidth", gameFont.atlasWidth);
        outline.SetFloat("_TextureHeight", gameFont.atlasHeight);
        outline.SetFloat("_GradientScale", gameFont.atlasPadding + 1);
        outline.EnableKeyword("OUTLINE_ON");
        outline.SetFloat("_OutlineWidth", 0.18f);
        outline.SetColor("_OutlineColor", new Color(0.32f, 0.18f, 0.08f, 1f));
        outline.SetFloat("_FaceDilate", 0.18f);
        EditorUtility.SetDirty(outline);
        ctx.outlineFont = outline;

        // Font mặc định của TMP (text tạo tay / runtime cũng ra Baloo)
        var settings = TMP_Settings.instance;
        if (settings != null)
        {
            var so = new SerializedObject(settings);
            var p = so.FindProperty("m_defaultFontAsset");
            if (p != null) { p.objectReferenceValue = gameFont; so.ApplyModifiedPropertiesWithoutUndo(); }
        }
        AssetDatabase.SaveAssets();
    }
}
