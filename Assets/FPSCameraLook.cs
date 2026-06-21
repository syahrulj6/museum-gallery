using UnityEngine;
using UnityEngine.InputSystem;

public class FPSCameraLook : MonoBehaviour
{
    [Header("Look Settings")]
    [Range(0.05f, 2f)]
    public float mouseSensitivity = 0.1f;

    public float smoothTime = 0.05f;
    public Transform playerBody;
    public bool lockCursorOnStart = true;

    private float xRotation = 0f;
    private Vector2 currentMouseDelta;
    private Vector2 mouseDeltaVelocity;

    void Start()
    {
        if (lockCursorOnStart)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }

        if (playerBody == null && transform.parent != null)
        {
            playerBody = transform.parent;
        }
    }

    void Update()
    {
        Vector2 targetMouseDelta = Vector2.zero;

        if (Mouse.current != null)
        {
            targetMouseDelta = Mouse.current.delta.ReadValue();
        }

        currentMouseDelta = Vector2.SmoothDamp(
            currentMouseDelta,
            targetMouseDelta,
            ref mouseDeltaVelocity,
            smoothTime
        );

        // No Time.deltaTime here
        float mouseX = currentMouseDelta.x * mouseSensitivity;
        float mouseY = currentMouseDelta.y * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -85f, 85f);

        transform.localRotation = Quaternion.Euler(xRotation, 0f, 0f);

        if (playerBody != null)
        {
            playerBody.Rotate(Vector3.up * mouseX);
        }
    }
}