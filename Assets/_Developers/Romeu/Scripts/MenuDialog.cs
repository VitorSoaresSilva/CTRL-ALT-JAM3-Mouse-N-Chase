using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MenuDialog : MonoBehaviour
{
    [SerializeField] Button openBtn;
    [SerializeField] Button closeBtn;

    public void Open()
    {
        gameObject.SetActive(true);
        // Keyboard/gamepad focus only — avoid forcing selection on touch Android.
        if (closeBtn && !MobilePlatform.PreferTouchUi)
            closeBtn.Select();
    }

    public void Close()
    {
        gameObject.SetActive(false);
        if (openBtn && !MobilePlatform.PreferTouchUi)
            openBtn.Select();
    }

    public void Toggle()
    {
        if(gameObject.activeSelf)
            Close();
        else
            Open();
    }
}
