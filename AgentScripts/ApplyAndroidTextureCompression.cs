using System.Text;
using UnityEditor;
using UnityEngine;

public static class ApplyAndroidTextureCompression
{
    public static string Apply()
    {
        var guids = AssetDatabase.FindAssets("t:Texture", new[] { "Assets" });
        var changed = 0;
        foreach (var guid in guids)
        {
            var path = AssetDatabase.GUIDToAssetPath(guid);
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null)
                continue;

            AndroidReleaseTextureImport.ApplyAndroidSettings(importer);
            importer.SaveAndReimport();
            changed++;
        }

        AssetDatabase.SaveAssets();
        return "reimported=" + changed;
    }
}
