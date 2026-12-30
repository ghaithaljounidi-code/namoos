using UnityEditor;

namespace Namoos.EditorTools
{
    /// Settings of the pictures in Resources/Art.
    public class NamoosArt : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/Resources/Art/")) return; TextureImporter t = (TextureImporter)assetImporter; t.maxTextureSize = 1024; t.anisoLevel = 4; t.mipmapEnabled = true;
            if (assetPath.Contains("feather") || assetPath.Contains("plants") || assetPath.Contains("face")) { t.alphaIsTransparency = true; t.mipMapsPreserveCoverage = true; t.alphaTestReferenceValue = .45f; }
        }
    }
}
