using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

/// <summary>
/// Ensures an EventSystem + InputSystemUIInputModule exists (Gameplay scene has none).
/// Does not DontDestroyOnLoad — scene-owned EventSystems in hub menus take priority.
/// </summary>
public static class EnsureUIEventSystem
{
    public static void Ensure()
    {
        if (EventSystem.current != null)
        {
            var es = EventSystem.current;
            if (es.GetComponent<BaseInputModule>() == null)
                es.gameObject.AddComponent<InputSystemUIInputModule>();
            if (es.GetComponent<UiInputModuleBootstrap>() == null)
                es.gameObject.AddComponent<UiInputModuleBootstrap>();
            return;
        }

        var go = new GameObject("EventSystem");
        go.AddComponent<EventSystem>();
        go.AddComponent<InputSystemUIInputModule>();
        go.AddComponent<UiInputModuleBootstrap>();
    }
}
