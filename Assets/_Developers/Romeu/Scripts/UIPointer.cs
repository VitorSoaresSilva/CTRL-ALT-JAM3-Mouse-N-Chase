using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Hand sprite highlight for the currently selected UI item.
/// Works with touch, mouse, keyboard and gamepad — moves via <see cref="UIButton.OnSelect"/>.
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
    public enum MoveAxis { X, Y }

    private void OnEnable()
    {
        rt = GetComponent<RectTransform>();
    }

    void Start()
    {
        if (rt == null)
            rt = GetComponent<RectTransform>();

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

        rt.anchoredPosition = anchoredPosition;
        rt.localRotation = rotation;
        currentOffset = 0f;
        SyncBobBaseFromTransform();
    }

    void SyncBobBaseFromTransform()
    {
        if (rt == null)
            return;

        bobBase = moveAxis == MoveAxis.X ? rt.anchoredPosition.x : rt.anchoredPosition.y;
    }
}
