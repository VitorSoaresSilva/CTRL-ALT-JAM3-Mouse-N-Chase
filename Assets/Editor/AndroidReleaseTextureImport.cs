using UnityEditor;
using UnityEngine;

/// <summary>
/// Keeps Android player textures compressed enough for the Play download limit,
/// while leaving UI masks, sprites, and lightmaps on formats that keep alpha and lighting intact.
/// </summary>
public sealed class AndroidReleaseTextureImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        ApplyAndroidSettings((TextureImporter)assetImporter);
    }

    public static void ApplyAndroidSettings(TextureImporter importer)
    {
        var android = importer.GetPlatformTextureSettings("Android");
        android.name = "Android";

        if (importer.assetPath.Replace('\\', '/').EndsWith("FadeCircle.png"))
        {
            android.overridden = true;
            android.maxTextureSize = 2048;
            android.format = TextureImporterFormat.RGBA32;
            android.textureCompression = TextureImporterCompression.Uncompressed;
            android.compressionQuality = 100;
            android.crunchedCompression = false;
            importer.SetPlatformTextureSettings(android);
            return;
        }

        if (importer.textureType == TextureImporterType.Sprite)
        {
            android.overridden = true;
            android.maxTextureSize = 2048;
            android.format = TextureImporterFormat.ASTC_4x4;
            android.textureCompression = TextureImporterCompression.CompressedHQ;
            android.compressionQuality = 100;
            android.crunchedCompression = false;
            importer.SetPlatformTextureSettings(android);
            return;
        }

        if (importer.textureType == TextureImporterType.Lightmap
            || importer.textureType == TextureImporterType.DirectionalLightmap
            || importer.textureType == TextureImporterType.Shadowmask)
        {
            android.overridden = false;
            importer.ClearPlatformTextureSettings("Android");
            return;
        }

        var isCubemap = importer.textureShape == TextureImporterShape.TextureCube;
        var sourceMax = importer.GetDefaultPlatformTextureSettings().maxTextureSize;
        var maxSize = isCubemap ? 1024 : Mathf.Min(sourceMax, 1024);
        if (maxSize < 32)
            maxSize = 1024;

        android.overridden = true;
        android.maxTextureSize = maxSize;
        android.format = importer.textureType == TextureImporterType.NormalMap
            ? TextureImporterFormat.ASTC_4x4
            : TextureImporterFormat.ASTC_6x6;
        android.textureCompression = TextureImporterCompression.Compressed;
        android.compressionQuality = 50;
        android.crunchedCompression = false;
        importer.SetPlatformTextureSettings(android);
    }
}
