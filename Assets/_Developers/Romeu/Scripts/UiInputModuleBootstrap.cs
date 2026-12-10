using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;

/// <summary>
/// Ensures UI pointer + keyboard navigation work in Play Mode and on device.
/// Uses Unity's built-in default UI actions (mouse/touch Point+Click, arrow Navigate, Enter Submit)
/// instead of fragile scene-serialized InputActionReference orphans.
/// Gameplay Steer stays on the project's custom InputAction asset.
/// </summary>
[DefaultExecutionOrder(-1000)]
[DisallowMultipleComponent]
[RequireComponent(typeof(EventSystem))]
public class UiInputModuleBootstrap : MonoBehaviour
{
    void Awake()
    {
        var module = GetComponent<InputSystemUIInputModule>();
        if (module == null)
            module = gameObject.AddComponent<InputSystemUIInputModule>();

        // Drop broken/custom refs from the scene YAML, then use the package defaults.
        module.UnassignActions();
        module.AssignDefaultActions();

        // Keep pointer events even when a selectable is focused (needed for tap-to-click UX).
        module.pointerBehavior = UIPointerBehavior.SingleMouseOrPenButMultiTouchAndTrack;
        module.deselectOnBackgroundClick = false;
    }

    void OnDestroy()
    {
        var module = GetComponent<InputSystemUIInputModule>();
        if (module != null)
            module.UnassignActions();
    }
}
