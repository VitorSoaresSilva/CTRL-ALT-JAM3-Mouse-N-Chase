using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;

public class CameraControl : MonoBehaviour
{
    [field: SerializeField, Header("Target")] public Transform LookAt { get; set; }
    [field: SerializeField] public Vector3 lookOffset { get; private set; }
    [field: SerializeField] public Transform Follow { get; set; }

    [field: SerializeField, Header("Follow")] public float FollowDistance { get; set; } = 10.0f;
    [field: SerializeField] public float FollowHeight { get; set; } = 5.0f;
    [field: SerializeField, Range(0, 1)] public float Smoothing { get; set; } = 0.25f;

    public enum UpdateMode { Update, LateUpdate, FixedUpdate }
    [field: SerializeField] private UpdateMode updateMode { get; set; } = UpdateMode.LateUpdate;

    public Camera Camera { get; private set; }

    Volume grayscaleVolume;
    static int _escToggleFrame = -1;

    void Awake()
    {
        Camera = GetComponent<Camera>();
        Camera.TryGetComponent(out grayscaleVolume);
    }

    private void Start()
    {
        ApplyColorMode();
    }

    void UpdateCamera()
    {
        if(LookAt != null)
        {
            Vector3 lookPos = Vector3.Lerp(transform.position, LookAt.position + lookOffset, Smoothing);
            transform.LookAt(lookPos);
        }

        if(Follow != null)
        {
            Vector3 desiredPos = Follow.position - Follow.forward * FollowDistance + Vector3.up * FollowHeight;
            transform.position = Vector3.Lerp(transform.position, desiredPos, Smoothing);
        }
    }

    public void SetTarget(Transform target)
    {
        LookAt = target;
        Follow = target;
    }

    public void SnapToTarget()
    {
        if (Follow != null)
            transform.position = Follow.position - Follow.forward * FollowDistance + Vector3.up * FollowHeight;

        if (LookAt != null)
            transform.LookAt(LookAt.position + lookOffset);
    }

    void Update()
    {
        // ESC grayscale toggle is desktop-only; mobile uses the hub photo instead.
        TryToggleColorModeFromKeyboard();
        ApplyColorMode();

        if(updateMode == UpdateMode.Update)
            UpdateCamera();
    }

    void TryToggleColorModeFromKeyboard()
    {
        if (CareerPoints.instance == null || !CareerPoints.instance.ColorUnlocked)
            return;
        if (grayscaleVolume == null || MobilePlatform.IsMobile)
            return;

        var keyboard = Keyboard.current;
        if (keyboard == null || !keyboard.escapeKey.wasPressedThisFrame)
            return;
        if (_escToggleFrame == Time.frameCount)
            return;

        _escToggleFrame = Time.frameCount;
        CareerPoints.instance.ToggleColorMode();
    }

    void ApplyColorMode()
    {
        if (grayscaleVolume == null)
            return;

        bool colorActive = CareerPoints.instance != null && CareerPoints.instance.ColorModeActive;
        grayscaleVolume.enabled = !colorActive;
    }

    void LateUpdate()
    {
        if(updateMode == UpdateMode.LateUpdate)
            UpdateCamera();
    }

    void FixedUpdate()
    {
        if(updateMode == UpdateMode.FixedUpdate)
            UpdateCamera();
    }
}
