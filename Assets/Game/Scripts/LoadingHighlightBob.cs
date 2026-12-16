using UnityEngine;

/// <summary>
/// Soft bob for the pointing-hand highlight under the loading artwork.
/// </summary>
public class LoadingHighlightBob : MonoBehaviour
{
    public float moveOffset = 18f;
    public float moveSpeed = 1.1f;

    RectTransform rt;
    float bobBase;
    float currentOffset;
    bool moving = true;

    void OnEnable()
    {
        rt = transform as RectTransform;
        if (rt != null)
            bobBase = rt.anchoredPosition.x;
        currentOffset = 0f;
        moving = true;
    }

    void Update()
    {
        if (rt == null)
            return;

        if (moving)
        {
            currentOffset += moveSpeed * Time.unscaledDeltaTime * 60f * 0.02f;
            if (currentOffset >= moveOffset)
                moving = false;
        }
        else
        {
            currentOffset -= moveSpeed * Time.unscaledDeltaTime * 60f * 0.02f;
            if (currentOffset <= -moveOffset)
                moving = true;
        }

        Vector2 pos = rt.anchoredPosition;
        pos.x = bobBase + currentOffset;
        rt.anchoredPosition = pos;
    }
}
