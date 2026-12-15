var paths = new[]
{
    "Assets/ThirdParty/SkyBox/LaFinca/Midgard Skybox/Cubemaps/Midgard Cubemap 11.png",
    "Assets/ThirdParty/SkyBox/LaFinca/Midgard Skybox/Cubemaps/Midgard Cubemap 16.png",
    "Assets/ThirdParty/SkyBox/LaFinca/Midgard Skybox/Cubemaps/Midgard Cubemap 04.png",
};
var sb = new System.Text.StringBuilder();
foreach (var p in paths)
{
    var tex = AssetDatabase.LoadAssetAtPath<Texture>(p);
    var imp = (TextureImporter)AssetImporter.GetAtPath(p);
    var android = imp.GetPlatformTextureSettings("Android");
    sb.AppendLine(p
        + " type=" + (tex != null ? tex.GetType().Name : "null")
        + " format=" + (tex != null ? tex.graphicsFormat.ToString() : "null")
        + " size=" + (tex != null ? tex.width + "x" + tex.height : "?")
        + " androidOverride=" + android.overridden
        + " androidFormat=" + android.format
        + " max=" + imp.maxTextureSize);
}
return sb.ToString();
