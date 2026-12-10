using UnityEditor.SceneManagement;

public static class OpenMainMenuScene
{
    public static string Run()
    {
        var scene = EditorSceneManager.OpenScene("Assets/Game/_Scene/MainMenu.unity", OpenSceneMode.Single);
        return "opened=" + scene.path;
    }
}
