using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

/// <summary>
/// Hand sprite highlight for the currently selected UI item.
/// Works with touch, mouse, keyboard and gamepad — moves via <see cref="UIButton.OnSelect"/>.
/// Mouse hover selects the item under the cursor so the hand follows.
/// </summary>
public class UIPointer : MonoBehaviour
{
    [SerializeField] UIButton FirstButtonSelected;
    [SerializeField] float moveOffset = 20f;
    [SerializeField] private float moveSpeed = 1f;
    [SerializeField] private MoveAxis moveAxis = MoveAxis.X;

    private RectTransform rt;
    private float currentOffset = 0f;
    private bool moving = true;
    private float bobBase;
    private Vector2 lastPointerPos;
    private bool hasLastPointerPos;
    private readonly List<RaycastResult> raycastHits = new List<RaycastResult>();
    public enum MoveAxis { X, Y }

    private void OnEnable()
    {
        rt = GetComponent<RectTransform>();
        PrepareHighlightDrawOrder();
    }

    void Start()
    {
        if (rt == null)
            rt = GetComponent<RectTransform>();

        PrepareHighlightDrawOrder();

        // Always keep the hand visible as selection highlight (including touch).
        if (FirstButtonSelected != null
            && FirstButtonSelected.TryGetComponent<Button>(out var btn)
            && btn.IsActive()
            && btn.interactable)
        {
            btn.Select();
        }
        else if (EventSystem.current != null
                 && EventSystem.current.currentSelectedGameObject == null)
        {
            // Fallback: keep whatever EnsureHubSelection / firstSelected already chose.
        }

        SyncBobBaseFromTransform();
    }

    void Update()
    {
        if (rt == null)
            return;

        FollowMouseHover();
        MenuDialog.KeepCloseFocused();

        if (moving)
        {
            currentOffset += moveSpeed * Time.deltaTime;
            if (currentOffset >= moveOffset)
                moving = false;
        }
        else
        {
            currentOffset -= moveSpeed * Time.deltaTime;
            if (currentOffset <= -moveOffset)
                moving = true;
        }

        // Always bob via anchoredPosition — localPosition fights MoveTo when the hand is rotated.
        Vector2 pos = rt.anchoredPosition;
        if (moveAxis == MoveAxis.X)
            pos.x = bobBase + currentOffset;
        else
            pos.y = bobBase + currentOffset;
        rt.anchoredPosition = pos;
    }

    public void MoveTo(Vector3 anchoredPosition, Quaternion rotation)
    {
        if (rt == null)
            rt = GetComponent<RectTransform>();
        if (rt == null)
            return;

        // Ensure hand is visible when something is selected (e.g. after being hidden).
        if (!gameObject.activeSelf)
            gameObject.SetActive(true);

        BringToFront();

        rt.anchoredPosition = anchoredPosition;
        rt.localRotation = rotation;
        currentOffset = 0f;
        SyncBobBaseFromTransform();
    }

    public void BringToFront()
    {
        PrepareHighlightDrawOrder();
        transform.SetAsLastSibling();
    }

    void PrepareHighlightDrawOrder()
    {
        var image = GetComponent<Image>();
        if (image != null)
            image.raycastTarget = false;

        var canvas = GetComponent<Canvas>();
        if (canvas == null)
            canvas = gameObject.AddComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = 80;
    }

    void FollowMouseHover()
    {
        var mouse = Mouse.current;
        if (mouse == null || EventSystem.current == null)
            return;

        Vector2 pos = mouse.position.ReadValue();
        if (hasLastPointerPos && (pos - lastPointerPos).sqrMagnitude < 0.25f)
            return;

        hasLastPointerPos = true;
        lastPointerPos = pos;

        var eventData = new PointerEventData(EventSystem.current) { position = pos };
        raycastHits.Clear();
        EventSystem.current.RaycastAll(eventData, raycastHits);
        if (raycastHits.Count == 0)
            return;

        GameObject hit = raycastHits[0].gameObject;
        if (hit == null)
            return;

        var uiButton = hit.GetComponentInParent<UIButton>();
        Selectable selectable = null;
        if (uiButton != null)
            selectable = uiButton.GetComponent<Selectable>();
        if (selectable == null)
            selectable = hit.GetComponentInParent<Selectable>();

        if (selectable == null || !selectable.IsActive() || !selectable.IsInteractable())
            return;

        if (!MenuDialog.CanFocus(selectable.gameObject))
        {
            MenuDialog.KeepCloseFocused();
            return;
        }

        // Dialog close buttons and menu items: hover moves selection + hand highlight.
        if (EventSystem.current.currentSelectedGameObject != selectable.gameObject)
            selectable.Select();
        else if (uiButton != null)
            uiButton.RefreshPointerHighlight();
    }

    void SyncBobBaseFromTransform()
    {
        if (rt == null)
            return;

        bobBase = moveAxis == MoveAxis.X ? rt.anchoredPosition.x : rt.anchoredPosition.y;
    }
}
