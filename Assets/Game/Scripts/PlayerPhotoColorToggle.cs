using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Hub Player Info photo: shows the B&amp;W portrait until colors unlock, then the color icon.
/// After unlock, tapping the photo switches between color and black-and-white.
/// </summary>
public class PlayerPhotoColorToggle : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] Image photo;
    [SerializeField] Sprite grayscalePhoto;
    [SerializeField] Sprite colorPhoto;

    Color _grayscaleTint = Color.white;

    void Awake()
    {
        if (photo == null)
            photo = GetComponent<Image>();

        if (photo != null)
        {
            _grayscaleTint = photo.color;
            if (grayscalePhoto == null)
                grayscalePhoto = photo.sprite;
            photo.raycastTarget = true;
        }
    }

    void OnEnable()
    {
        CareerPoints.ColorModeChanged += Refresh;
        Refresh();
    }

    void OnDisable()
    {
        CareerPoints.ColorModeChanged -= Refresh;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (CareerPoints.instance == null || !CareerPoints.instance.ColorUnlocked)
            return;

        CareerPoints.instance.ToggleColorMode();
    }

    public void Refresh()
    {
        if (photo == null)
            return;

        bool colorActive = CareerPoints.instance != null && CareerPoints.instance.ColorModeActive;
        Sprite next = colorActive ? colorPhoto : grayscalePhoto;
        if (next != null)
            photo.sprite = next;

        photo.color = colorActive ? Color.white : _grayscaleTint;
    }
}
