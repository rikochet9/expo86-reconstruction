using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class ExpoFirstPersonController : MonoBehaviour
{
    [SerializeField, Min(0f), Tooltip("Walking speed in metres per second.")]
    float walkSpeed = 3f;
    [SerializeField, Min(0f), Tooltip("Running speed in metres per second while Shift is held.")]
    float runSpeed = 6f;

    [Header("Jetpack")]
    [SerializeField, Min(0f), Tooltip("Upward acceleration in m/s² before gravity. Must exceed gravity to lift off.")]
    float thrust = 24f;
    [SerializeField, Min(0f), Tooltip("Maximum upward speed in m/s.")]
    float maxAscentSpeed = 8f;
    [SerializeField, Min(0.1f), Tooltip("Maximum falling speed in m/s.")]
    float maxDescentSpeed = 12f;

    CharacterController body;
    Transform eyes;
    float pitch;
    float verticalSpeed;

    MovingFloor support;
    Vector3 anchor, momentum;
    float supportYaw;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y > .7f && hit.collider.TryGetComponent<MovingFloor>(out var floor))
            support = floor;
    }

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
        Walk(direction, Time.deltaTime, running, keyboard != null && keyboard.spaceKey.isPressed);
    }

    internal void ResetMotion()
    {
        support = null;
        momentum = Vector3.zero;
        verticalSpeed = 0f;
    }

    public void Walk(Vector3 direction, float seconds, bool running = false, bool thrusting = false)
    {
        if (support && seconds > 0)
        {
            Vector3 next = support.transform.TransformPoint(anchor);
            float turn = Mathf.DeltaAngle(supportYaw, support.Heading(next));
            supportYaw += turn;
            momentum = (next - transform.position) / seconds;
            // Move into the new floor frame before resolving the player's own motion.
            transform.SetPositionAndRotation(next, Quaternion.Euler(0, turn, 0) * transform.rotation);
            direction = Quaternion.Euler(0, turn, 0) * direction;
            Physics.SyncTransforms();
        }
        bool wasSupported = support;
        Vector3 drift = support ? Vector3.zero : momentum;
        support = null;
        if (body.isGrounded && !thrusting)
            verticalSpeed = -2f;
        else
        {
            if (body.isGrounded && verticalSpeed < 0f) verticalSpeed = 0f;
            float acceleration = Physics.gravity.y + (thrusting ? thrust : 0f);
            verticalSpeed = Mathf.Clamp(verticalSpeed + acceleration * seconds, -maxDescentSpeed, maxAscentSpeed);
        }

        float speed = running ? runSpeed : walkSpeed;
        var velocity = Vector3.ClampMagnitude(direction, 1) * speed + Vector3.up * verticalSpeed;
        var collisions = body.Move((velocity + drift) * seconds);
        if (body.isGrounded) momentum = Vector3.zero;
        else support = null;
        if (support)
        {
            support = support.At(transform.position);
            anchor = support.transform.InverseTransformPoint(transform.position);
            float heading = support.Heading(transform.position);
            if (wasSupported)
                transform.Rotate(0, Mathf.DeltaAngle(supportYaw, heading), 0);
            supportYaw = heading;
        }
        if ((collisions & CollisionFlags.Above) != 0 && verticalSpeed > 0f)
            verticalSpeed = 0f;
    }
}


