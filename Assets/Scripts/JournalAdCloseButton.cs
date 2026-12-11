using System;
using System.Reflection;
using UnityEngine;

/// <summary>
/// Restyles the Editor mock interstitial "Close" control to the journal buttons
/// used by the main menu. The real device ad close button belongs to the network
/// and is left untouched.
/// </summary>
[DefaultExecutionOrder(32000)]
public class JournalAdCloseButton : MonoBehaviour
{
    static readonly Color Paper = new Color(0.7294118f, 0.70980394f, 0.6627451f, 1f);
    static readonly Color PaperHover = new Color(0.62f, 0.60f, 0.56f, 1f);
    static readonly Color PaperPressed = new Color(0.48f, 0.46f, 0.42f, 1f);
    static readonly Color Ink = new Color(0f, 0f, 0f, 0.7490196f);

    Component _ad;
    FieldInfo _previewField;
    FieldInfo _backgroundField;
    MethodInfo _hideAd;
    Texture2D _paper;
    Texture2D _hover;
    Texture2D _pressed;
    GUIStyle _style;
    bool _loggedFailure;

    void Awake()
    {
        CacheAd();
    }

    void OnDestroy()
    {
        DestroyTexture(ref _paper);
        DestroyTexture(ref _hover);
        DestroyTexture(ref _pressed);
    }

    void CacheAd()
    {
        var behaviours = GetComponents<MonoBehaviour>();
        for (int i = 0; i < behaviours.Length; i++)
        {
            var behaviour = behaviours[i];
            if (behaviour == null || behaviour.GetType().Name != "InterstitialPrefab")
                continue;

            _ad = behaviour;
            var type = behaviour.GetType();
            const BindingFlags flags =
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;
            _previewField = FindMember(type, t => t.GetField("m_Preview", flags));
            _backgroundField = FindMember(type, t => t.GetField("m_BackgroundTexture", flags));
            _hideAd = type.GetMethod("HideAd", BindingFlags.Instance | BindingFlags.NonPublic);
            return;
        }
    }

    void OnGUI()
    {
#if UNITY_EDITOR
        if (_ad == null)
            CacheAd();
        if (_ad == null || _previewField == null || _hideAd == null)
        {
            LogOnce("Journal close button could not find the mock interstitial.");
            return;
        }

        if (!(_previewField.GetValue(_ad) is bool showing) || !showing)
            return;

        EnsureStyle();
        _style.fontSize = Mathf.Max(22, Mathf.RoundToInt(Screen.height * 0.03f));

        GUI.depth = -1000;
        var buttonRect = new Rect(
            Screen.width * 0.75f,
            Screen.height * 0.05f,
            Screen.width * 0.2f,
            Mathf.Max(Screen.height * 0.05f, 64f));

        // Cover the mock's blue control with the ad art, then draw the journal button.
        if (_backgroundField?.GetValue(_ad) is Texture background && background != null)
        {
            var cover = new Rect(buttonRect.x - 4f, buttonRect.y - 4f, buttonRect.width + 8f, buttonRect.height + 8f);
            var uv = new Rect(
                cover.x / Screen.width,
                1f - (cover.yMax / Screen.height),
                cover.width / Screen.width,
                cover.height / Screen.height);
            GUI.DrawTextureWithTexCoords(cover, background, uv, true);
        }

        if (GUI.Button(buttonRect, "Close", _style))
            _hideAd.Invoke(_ad, null);
#endif
    }

    void EnsureStyle()
    {
        if (_style != null)
            return;

        _paper = Rounded(Paper);
        _hover = Rounded(PaperHover);
        _pressed = Rounded(PaperPressed);

        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        _style = new GUIStyle(GUI.skin.button)
        {
            font = font != null ? font : GUI.skin.font,
            fontStyle = FontStyle.Bold,
            alignment = TextAnchor.MiddleCenter,
            wordWrap = false,
            border = new RectOffset(18, 18, 18, 18),
            padding = new RectOffset(12, 12, 6, 6)
        };
        _style.normal.textColor = Ink;
        _style.hover.textColor = Ink;
        _style.active.textColor = Ink;
        _style.focused.textColor = Ink;
        _style.normal.background = _paper;
        _style.hover.background = _hover;
        _style.active.background = _pressed;
        _style.focused.background = _paper;
    }

    static Texture2D Rounded(Color color)
    {
        const int size = 64;
        const int radius = 18;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.filterMode = FilterMode.Bilinear;
        var clear = new Color(0f, 0f, 0f, 0f);
        float r = radius;
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dx = 0f;
                float dy = 0f;
                if (x < r && y < r)
                {
                    dx = r - x;
                    dy = r - y;
                }
                else if (x >= size - r && y < r)
                {
                    dx = x - (size - r - 1);
                    dy = r - y;
                }
                else if (x < r && y >= size - r)
                {
                    dx = r - x;
                    dy = y - (size - r - 1);
                }
                else if (x >= size - r && y >= size - r)
                {
                    dx = x - (size - r - 1);
                    dy = y - (size - r - 1);
                }

                float dist = Mathf.Sqrt(dx * dx + dy * dy);
                tex.SetPixel(x, y, dist <= r ? color : clear);
            }
        }

        tex.Apply();
        return tex;
    }

    static FieldInfo FindMember(Type type, Func<Type, FieldInfo> pick)
    {
        while (type != null)
        {
            var field = pick(type);
            if (field != null)
                return field;
            type = type.BaseType;
        }

        return null;
    }

    void LogOnce(string message)
    {
        if (_loggedFailure)
            return;
        _loggedFailure = true;
        Debug.LogWarning(message);
    }

    static void DestroyTexture(ref Texture2D texture)
    {
        if (texture == null)
            return;
        Destroy(texture);
        texture = null;
    }
}
