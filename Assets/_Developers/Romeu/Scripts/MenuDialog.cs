using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class MenuDialog : MonoBehaviour
{
    [SerializeField] Button openBtn;
    [SerializeField] Button closeBtn;
    [SerializeField] bool allowInternalNavigation;

    public Button CloseButton => closeBtn;
    public bool AllowInternalNavigation => allowInternalNavigation;

    public void Setup(Button open, Button close, bool allowInternalNav = false)
    {
        openBtn = open;
        closeBtn = close;
        allowInternalNavigation = allowInternalNav;
    }

    public static MenuDialog FindOpen()
    {
        var dialogs = FindObjectsByType<MenuDialog>(FindObjectsSortMode.None);
        for (int i = 0; i < dialogs.Length; i++)
        {
            if (dialogs[i] != null && dialogs[i].isActiveAndEnabled && dialogs[i].gameObject.activeInHierarchy)
                return dialogs[i];
        }
        return null;
    }

    public static bool IsDialogOpen => FindOpen() != null;

    public static bool CanFocus(GameObject target)
    {
        var open = FindOpen();
        if (open == null)
            return true;
        if (target == null)
            return false;

        if (open.allowInternalNavigation)
            return target == open.gameObject || target.transform.IsChildOf(open.transform);

        if (open.closeBtn == null)
            return false;
        return target == open.closeBtn.gameObject || target.transform.IsChildOf(open.closeBtn.transform);
    }

    public static void KeepCloseFocused()
    {
        var open = FindOpen();
        if (open == null || open.closeBtn == null)
            return;

        var es = EventSystem.current;
        if (es == null)
            return;

        var selected = es.currentSelectedGameObject;
        if (open.allowInternalNavigation)
        {
            if (selected != null && (selected == open.gameObject || selected.transform.IsChildOf(open.transform)))
                return;
            open.closeBtn.Select();
            return;
        }

        if (selected != open.closeBtn.gameObject)
            open.closeBtn.Select();
    }

    bool bannerHidden;

    void OnEnable()
    {
        if (bannerHidden)
            return;

        bannerHidden = true;
        AdManager.PushMenuOverlay();
    }

    void OnDisable()
    {
        if (!bannerHidden)
            return;

        bannerHidden = false;
        AdManager.PopMenuOverlay();
    }

    public void Open()
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();

        var pointer = FindObjectOfType<UIPointer>();
        if (pointer != null)
            pointer.BringToFront();

        if (closeBtn != null)
        {
            closeBtn.interactable = true;
            if (!allowInternalNavigation)
                closeBtn.navigation = new Navigation { mode = Navigation.Mode.None };
            closeBtn.Select();

            var uiButton = closeBtn.GetComponent<UIButton>();
            if (uiButton != null)
                uiButton.RefreshPointerHighlight();
        }
    }

    public void Close()
    {
        gameObject.SetActive(false);
        if (openBtn)
            openBtn.Select();
    }

    public void Toggle()
    {
        if (gameObject.activeSelf)
            Close();
        else
            Open();
    }

    void LateUpdate()
    {
        if (!isActiveAndEnabled)
            return;
        KeepCloseFocused();
    }
}
