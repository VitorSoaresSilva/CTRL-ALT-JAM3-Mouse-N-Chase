using UnityEngine;

/// <summary>
/// Hides on-screen mobile controls in Standalone players. Visible on mobile and in Editor.
/// </summary>
public class MobileOnlyVisibility : MonoBehaviour
{
    void Awake()
    {
        if (IsStandalonePlayer())
            gameObject.SetActive(false);
    }

    static bool IsStandalonePlayer()
    {
        if (Application.isEditor)
            return false;

        switch (Application.platform)
        {
            case RuntimePlatform.WindowsPlayer:
            case RuntimePlatform.OSXPlayer:
            case RuntimePlatform.LinuxPlayer:
                return true;
            default:
                return false;
        }
    }
}
