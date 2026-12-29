using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.EnhancedTouch;
public class FPSController : MonoBehaviour
{
    public Camera playerCamera;
    public float lookSpeed = 0.1f;
    public float lookXLimit = 45f;

    float rotationX;

    void Update()
    {
        Vector2 delta = Mouse.current.delta.ReadValue();

        rotationX -= delta.y * lookSpeed;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

        playerCamera.transform.localRotation =
            Quaternion.Euler(rotationX, 0, 0);

        transform.Rotate(Vector3.up * delta.x * lookSpeed);
    }
}