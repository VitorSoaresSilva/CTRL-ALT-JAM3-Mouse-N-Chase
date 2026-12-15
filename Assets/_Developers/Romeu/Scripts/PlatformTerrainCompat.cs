using MicahW.PointGrass;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

/// <summary>
/// Platform terrain rules. Android drops terrain reflections and turns grass off.
/// Windows and Linux keep the current terrain look and leave grass enabled.
/// </summary>
public static class PlatformTerrainCompat
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Bootstrap()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        SceneManager.sceneLoaded += OnSceneLoaded;
        ApplyLoadedScenes();
    }

    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        ApplyScene(scene);
    }

    static void ApplyLoadedScenes()
    {
        for (int i = 0; i < SceneManager.sceneCount; i++)
            ApplyScene(SceneManager.GetSceneAt(i));
    }

    static void ApplyScene(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded)
            return;

#if UNITY_ANDROID
        ApplyAndroidTerrain(scene);
        DisableAndroidGrass(scene);
#elif UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX
        KeepDesktopGrass(scene);
#endif
    }

#if UNITY_ANDROID
    static void ApplyAndroidTerrain(Scene scene)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            Terrain[] terrains = roots[i].GetComponentsInChildren<Terrain>(true);
            for (int t = 0; t < terrains.Length; t++)
                DisableTerrainReflection(terrains[t]);
        }
    }

    static void DisableTerrainReflection(Terrain terrain)
    {
        if (terrain == null)
            return;

        terrain.reflectionProbeUsage = ReflectionProbeUsage.Off;

        Material source = terrain.materialTemplate;
        if (source == null)
            return;

        Material instance = new Material(source);
        instance.name = source.name + " (Android No Reflection)";

        if (instance.HasProperty("_EnvironmentReflections"))
            instance.SetFloat("_EnvironmentReflections", 0f);
        if (instance.HasProperty("_SpecularHighlights"))
            instance.SetFloat("_SpecularHighlights", 0f);
        if (instance.HasProperty("_Smoothness"))
            instance.SetFloat("_Smoothness", 0f);
        if (instance.HasProperty("_Metallic"))
            instance.SetFloat("_Metallic", 0f);

        instance.EnableKeyword("_ENVIRONMENTREFLECTIONS_OFF");
        instance.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
        instance.DisableKeyword("_ENVIRONMENTREFLECTIONS");

        terrain.materialTemplate = instance;
    }

    static void DisableAndroidGrass(Scene scene)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            PointGrassRenderer[] grasses = roots[i].GetComponentsInChildren<PointGrassRenderer>(true);
            for (int g = 0; g < grasses.Length; g++)
            {
                if (grasses[g] != null)
                    grasses[g].enabled = false;
            }

            PointGrassWind[] winds = roots[i].GetComponentsInChildren<PointGrassWind>(true);
            for (int w = 0; w < winds.Length; w++)
            {
                if (winds[w] != null)
                    winds[w].enabled = false;
            }

            Transform[] transforms = roots[i].GetComponentsInChildren<Transform>(true);
            for (int c = 0; c < transforms.Length; c++)
            {
                if (transforms[c] != null && transforms[c].name == "Point Grass Controller")
                    transforms[c].gameObject.SetActive(false);
            }
        }
    }
#endif

#if UNITY_STANDALONE_WIN || UNITY_STANDALONE_LINUX
    static void KeepDesktopGrass(Scene scene)
    {
        GameObject[] roots = scene.GetRootGameObjects();
        for (int i = 0; i < roots.Length; i++)
        {
            PointGrassRenderer[] grasses = roots[i].GetComponentsInChildren<PointGrassRenderer>(true);
            for (int g = 0; g < grasses.Length; g++)
            {
                if (grasses[g] != null && !grasses[g].enabled)
                    grasses[g].enabled = true;
            }

            Transform[] transforms = roots[i].GetComponentsInChildren<Transform>(true);
            for (int c = 0; c < transforms.Length; c++)
            {
                if (transforms[c] != null
                    && transforms[c].name == "Point Grass Controller"
                    && !transforms[c].gameObject.activeSelf)
                {
                    transforms[c].gameObject.SetActive(true);
                }
            }
        }
    }
#endif
}
