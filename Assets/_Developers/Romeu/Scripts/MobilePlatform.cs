using UnityEngine;

/// <summary>
/// Shared mobile/touch detection for hub and HUD UX.
/// </summary>
public static class MobilePlatform
{
    public static bool IsMobile
    {
        get
        {
#if UNITY_ANDROID || UNITY_IOS
            return true;
#else
            return Application.isMobilePlatform;
#endif
        }
    }

    /// <summary>
    /// Prefer pointer/tap UX (hide keyboard-focus helpers).
    /// True on mobile builds and when a touchscreen is present in Editor Device Simulator.
    /// </summary>
    public static bool PreferTouchUi
    {
        get
        {
            if (IsMobile)
                return true;
#if ENABLE_INPUT_SYSTEM
            if (UnityEngine.InputSystem.Touchscreen.current != null)
                return true;
#endif
            return false;
        }
    }
}
