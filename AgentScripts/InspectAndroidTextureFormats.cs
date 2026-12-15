var paths = new[]
{
    "Assets/Game/UI/Sprites/FadeCircle.png",
    "Assets/Game/UI/Sprites/LogoMousenChase.png",
    "Assets/Game/UI/Sprites/Journal.png",
    "Assets/Game/_Scene/BiomePlain/Lightmap-0_comp_light.exr",
    "Assets/Game/_Scene/BiomePlain/Lightmap-0_comp_shadowmask.png",
    "Assets/ThirdParty/SkyBox/LaFinca/Midgard Skybox/Cubemaps/Midgard Cubemap 11.png",
};
var sb = new System.Text.StringBuilder();
foreach (var path in paths)
{
    var tex = AssetDatabase.LoadAssetAtPath<Texture>(path);
    var importer = AssetImporter.GetAtPath(path) as TextureImporter;
    if (tex == null || importer == null)
    {
        sb.AppendLine(path + " missing");
        continue;
    }
    var android = importer.GetPlatformTextureSettings("Android");
    sb.AppendLine(path
        + " type=" + importer.textureType
        + " format=" + tex.graphicsFormat
        + " size=" + tex.width + "x" + tex.height
        + " androidFormat=" + android.format
        + " androidMax=" + android.maxTextureSize
        + " override=" + android.overridden);
}

var ui = 0;
var uiAstc = 0;
foreach (var guid in AssetDatabase.FindAssets("t:Texture2D", new[] { "Assets/Game/UI" }))
{
    var path = AssetDatabase.GUIDToAssetPath(guid);
    var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
    if (tex == null) continue;
    ui++;
    if (tex.graphicsFormat.ToString().Contains("ASTC")) uiAstc++;
}
sb.AppendLine("uiTextures=" + ui + " uiAstc=" + uiAstc);
return sb.ToString();
