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
        // By itself Android takes a picture whose sides are no powers of two as it is: 17.5 MB for each ground instead of 2.7 (found at the release of 1.53).
        if (!shade) { var phone = t.GetPlatformTextureSettings("Android"); phone.overridden = true; phone.maxTextureSize = 4096; phone.format = TextureImporterFormat.ASTC_6x6; phone.compressionQuality = 100; t.SetPlatformTextureSettings(phone); }
    }
}
