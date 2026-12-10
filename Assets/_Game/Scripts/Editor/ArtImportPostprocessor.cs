using UnityEditor;
using UnityEngine;

/// <summary>
/// Thiết lập import tự động cho art của game, để chỉ cần thả file vào đúng thư mục:
///   Assets/_Game/Art/**        : Sprite, PPU 100, không mipmap, alpha trong suốt, nén chất lượng cao.
///                                File tên "*_9s.png" -> dùng 9-slice (đặt border bằng Sprite Editor hoặc builder).
///   Assets/Resources/Sounds/** : bgm_* stream Vorbis; sfx_* nạp sẵn, mono.
/// Chỉ áp lần import đầu (importer mới) để không ghi đè chỉnh tay sau này.
/// </summary>
public class ArtImportPostprocessor : AssetPostprocessor
{
    const string ArtRoot = "Assets/_Game/Art/";
    const string SoundRoot = "Assets/Resources/Sounds/";
    const float PixelsPerUnit = 100f;

    void OnPreprocessTexture()
    {
        if (!assetPath.StartsWith(ArtRoot) || assetPath.Contains("/Placeholder/")) return;
        var importer = (TextureImporter)assetImporter;
        if (!importer.importSettingsMissing) return;

        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spritePixelsPerUnit = PixelsPerUnit;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.CompressedHQ;
        importer.npotScale = TextureImporterNPOTScale.None;
    }

    void OnPreprocessAudio()
    {
        if (!assetPath.StartsWith(SoundRoot)) return;
        var importer = (AudioImporter)assetImporter;
        if (!importer.importSettingsMissing) return;

        string file = System.IO.Path.GetFileNameWithoutExtension(assetPath);
        var settings = importer.defaultSampleSettings;
        if (file.StartsWith("bgm"))
        {
            settings.loadType = AudioClipLoadType.Streaming;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.6f;
        }
        else
        {
            importer.forceToMono = true;
            settings.loadType = AudioClipLoadType.DecompressOnLoad;
            settings.compressionFormat = AudioCompressionFormat.Vorbis;
            settings.quality = 0.7f;
        }
        importer.defaultSampleSettings = settings;
    }
}
