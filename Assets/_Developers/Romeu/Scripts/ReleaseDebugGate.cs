using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Strips debug cheats / IngameDebugConsole from non-development release players.
/// </summary>
public static class ReleaseDebugGate
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Gate()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        return;
#else
        SceneManager.sceneLoaded += OnSceneLoaded;
#endif
    }

#if !UNITY_EDITOR && !DEVELOPMENT_BUILD
    static void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StripDebugObjects();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void StripAfterFirstLoad()
    {
        StripDebugObjects();
    }

    static void StripDebugObjects()
    {
        foreach (var debugMenu in Object.FindObjectsOfType<PoliceStationDebugMenu>(true))
        {
            if (debugMenu != null)
                Object.Destroy(debugMenu.gameObject);
        }

        var debugLogType = System.Type.GetType("IngameDebugConsole.DebugLogManager, Assembly-CSharp");
        if (debugLogType == null)
        {
            foreach (var asm in System.AppDomain.CurrentDomain.GetAssemblies())
            {
                debugLogType = asm.GetType("IngameDebugConsole.DebugLogManager");
                if (debugLogType != null)
                    break;
            }
        }

        if (debugLogType != null)
        {
            foreach (var obj in Object.FindObjectsOfType(debugLogType, true))
            {
                var mb = obj as Component;
                if (mb != null)
                    Object.Destroy(mb.gameObject);
            }
        }
    }
#endif
}
