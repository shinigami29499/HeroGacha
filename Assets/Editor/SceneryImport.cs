using UnityEditor;
using UnityEngine;

/// <summary>How the pictures of the battle scenery (Resources/Scenery) come into the project: grounds repeat to the sides and stay sharp at the slant of the camera; the shade is one plain channel.</summary>
class SceneryImport : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if (!assetPath.Contains("/Resources/Scenery/")) return; var t = (TextureImporter)assetImporter; bool shade = assetPath.EndsWith("-shade.png");
        t.textureType = TextureImporterType.Default; t.npotScale = TextureImporterNPOTScale.None; t.alphaSource = TextureImporterAlphaSource.None; t.sRGBTexture = !shade; t.mipmapEnabled = !shade; t.maxTextureSize = 4096;
        t.wrapMode = shade ? TextureWrapMode.Clamp : TextureWrapMode.Repeat; t.filterMode = shade ? FilterMode.Bilinear : FilterMode.Trilinear; t.anisoLevel = shade ? 1 : 8;
        t.textureCompression = shade ? TextureImporterCompression.Uncompressed : TextureImporterCompression.CompressedHQ;
        // On Android Unity keeps a picture with mipmaps whose sides are no powers of two uncompressed (RGBA32, 23 MB for each ground), whatever format is asked for. So the phone gets the grounds stretched to powers of two; they are laid out by 0 to 1, nothing moves. Measured at the release of 1.53.
        if (shade) return; if (context.selectedBuildTarget == BuildTarget.Android) t.npotScale = TextureImporterNPOTScale.ToLarger;
        var phone = t.GetPlatformTextureSettings("Android"); phone.overridden = true; phone.maxTextureSize = 4096; phone.format = TextureImporterFormat.ASTC_6x6; phone.compressionQuality = 100; t.SetPlatformTextureSettings(phone);
    }
}
