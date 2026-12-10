using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Applies Screen.safeArea as anchors on a full-stretch RectTransform (notch/gesture insets).
/// Rejects absurd safe areas (orientation / Vulkan pre-transform glitches) that would collapse the HUD.
/// </summary>
[RequireComponent(typeof(RectTransform))]
public class SafeAreaPadding : MonoBehaviour
{
    RectTransform _rt;
    Rect _lastSafeArea;
    Vector2Int _lastScreen;

    void Awake()
    {
        _rt = GetComponent<RectTransform>();
        // Placeholder Image with null sprite can paint a solid rect over the safe area.
        if (TryGetComponent<Image>(out var image))
        {
            var c = image.color;
            c.a = 0f;
            image.color = c;
            image.raycastTarget = false;
        }
        Apply();
    }

    void OnEnable() => Apply();

    void Update()
    {
        if (_lastSafeArea != Screen.safeArea
            || _lastScreen.x != Screen.width
            || _lastScreen.y != Screen.height)
            Apply();
    }

    void Apply()
    {
        if (_rt == null)
            _rt = GetComponent<RectTransform>();

        if (Screen.width <= 0 || Screen.height <= 0)
            return;

        Rect safe = Screen.safeArea;
        // If safeArea disagrees badly with Screen (common during bad orientation/swapchain), use full screen.
        bool invalid = safe.width < Screen.width * 0.5f
            || safe.height < Screen.height * 0.5f
            || safe.xMax > Screen.width + 1f
            || safe.yMax > Screen.height + 1f
            || safe.x < -1f
            || safe.y < -1f;
        if (invalid)
            safe = new Rect(0f, 0f, Screen.width, Screen.height);

        _lastSafeArea = Screen.safeArea;
        _lastScreen = new Vector2Int(Screen.width, Screen.height);

        Vector2 min = safe.position;
        Vector2 max = safe.position + safe.size;
        min.x /= Screen.width;
        min.y /= Screen.height;
        max.x /= Screen.width;
        max.y /= Screen.height;

        _rt.anchorMin = min;
        _rt.anchorMax = max;
        _rt.offsetMin = Vector2.zero;
        _rt.offsetMax = Vector2.zero;
    }
}
