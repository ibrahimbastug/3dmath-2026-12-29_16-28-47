using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;

public class MobileLook : MonoBehaviour
{
    public Camera playerCamera;
    public float sensitivity = 0.2f;

    float rotationX;

    void OnEnable()
    {
        EnhancedTouchSupport.Enable();
    }

    void OnDisable()
    {
        EnhancedTouchSupport.Disable();
    }

    void Update()
    {
        if (UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches.Count == 0)
            return;

        var touch = UnityEngine.InputSystem.EnhancedTouch.Touch.activeTouches[0];

        Vector2 delta = touch.delta;

        rotationX -= delta.y * sensitivity;

        playerCamera.transform.localRotation =
            Quaternion.Euler(rotationX, 0, 0);

        transform.Rotate(0, delta.x * sensitivity, 0);
    }
}