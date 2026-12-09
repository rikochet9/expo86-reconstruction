using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class ExpoFirstPersonController : MonoBehaviour
{
    CharacterController body;
    Transform eyes;
    float pitch;
    float verticalSpeed;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        eyes = GetComponentInChildren<Camera>().transform;
    }

    void Update()
    {
        var mouse = Mouse.current;
        var keyboard = Keyboard.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
        if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
        {
            Vector2 look = mouse.delta.ReadValue() * 0.2f;
            transform.Rotate(0, look.x, 0);
            pitch = Mathf.Clamp(pitch - look.y, -85, 85);
            eyes.localRotation = Quaternion.Euler(pitch, 0, 0);
        }

        Vector3 direction = Vector3.zero;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction += transform.forward;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction -= transform.forward;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction += transform.right;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction -= transform.right;
        }
        bool running = keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);
        Walk(direction, Time.deltaTime, running);
    }

    public void Walk(Vector3 direction, float seconds, bool running = false)
    {
        verticalSpeed = body.isGrounded ? -2f : verticalSpeed + Physics.gravity.y * seconds;
        float speed = running ? 6f : 3f;
        body.Move((Vector3.ClampMagnitude(direction, 1) * speed + Vector3.up * verticalSpeed) * seconds);
    }
}


