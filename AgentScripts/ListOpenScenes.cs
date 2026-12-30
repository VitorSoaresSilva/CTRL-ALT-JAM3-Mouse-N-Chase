using UnityEngine.SceneManagement;

var scenes = new System.Collections.Generic.List<string>();
for (int i = 0; i < SceneManager.sceneCount; i++)
{
    var s = SceneManager.GetSceneAt(i);
    scenes.Add(s.name + " loaded=" + s.isLoaded + " active=" + (s == SceneManager.GetActiveScene()));
}
return string.Join("; ", scenes);
