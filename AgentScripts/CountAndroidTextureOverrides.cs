var guids = AssetDatabase.FindAssets("t:Texture", new[] { "Assets" });
var total = 0;
var overridden = 0;
var missing = 0;
foreach (var guid in guids)
{
    var path = AssetDatabase.GUIDToAssetPath(guid);
    var importer = AssetImporter.GetAtPath(path) as TextureImporter;
    if (importer == null)
        continue;
    total++;
    var android = importer.GetPlatformTextureSettings("Android");
    if (android.overridden)
        overridden++;
    else
        missing++;
}
return "total=" + total + " overridden=" + overridden + " missing=" + missing;
