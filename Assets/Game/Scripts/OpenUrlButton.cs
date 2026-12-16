using UnityEngine;

/// <summary>
/// Scene-authored URL opener for uGUI Button persistent onClick.
/// </summary>
public class OpenUrlButton : MonoBehaviour
{
    [SerializeField] string url = "https://linktr.ee/codeitstudio";

    public void SetUrl(string value)
    {
        url = value;
    }

    public void Open()
    {
        if (!string.IsNullOrEmpty(url))
            Application.OpenURL(url);
    }
}
