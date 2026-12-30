
using UnityEngine;
using UnityEngine.InputSystem;

public class FreeLookCamera : MonoBehaviour
{
    public float moveSpeed = 8f;
    public float lookSpeed = 0.15f;

    private float rotationX = 0f;

    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        if (Mouse.current == null || Keyboard.current == null)
            return;

        // Mouse look
        Vector2 mouseDelta = Mouse.current.delta.ReadValue();

        float mouseX = mouseDelta.x * lookSpeed;
        float mouseY = mouseDelta.y * lookSpeed;

        rotationX -= mouseY;
        rotationX = Mathf.Clamp(rotationX, -90f, 90f);

        transform.localRotation = Quaternion.Euler(rotationX, 0f, 0f);
        transform.parent.Rotate(Vector3.up * mouseX);

        // Keyboard movement
        Vector3 movement = Vector3.zero;

        if (Keyboard.current.wKey.isPressed)
            movement += transform.parent.forward;

        if (Keyboard.current.sKey.isPressed)
            movement -= transform.parent.forward;

        if (Keyboard.current.aKey.isPressed)
            movement -= transform.parent.right;

        if (Keyboard.current.dKey.isPressed)
            movement += transform.parent.right;

        if (Keyboard.current.spaceKey.isPressed)
            movement += Vector3.up;

        if (Keyboard.current.leftCtrlKey.isPressed)
            movement += Vector3.down    ;

        float speed = Keyboard.current.leftShiftKey.isPressed
            ? moveSpeed * 2f
            : moveSpeed;

        transform.parent.position += movement.normalized * speed * Time.deltaTime;

        // Release mouse
        if (Keyboard.current.escapeKey.wasPressedThisFrame)
            Cursor.lockState = CursorLockMode.None;
    }
}
