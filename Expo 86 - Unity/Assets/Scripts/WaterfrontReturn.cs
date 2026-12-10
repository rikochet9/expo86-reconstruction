using UnityEngine;

// Keep the fall boundary fixed even when the visitor climbs onto higher ground.
[RequireComponent(typeof(CharacterController))]
public sealed class WaterfrontReturn : MonoBehaviour
{
    float fallBoundary;
    Vector3 safePosition;
    Quaternion facing;
    CharacterController body;
    ExpoFirstPersonController movement;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        movement = GetComponent<ExpoFirstPersonController>();
        safePosition = transform.position;
        fallBoundary = safePosition.y - 5f;
        facing = transform.rotation;
    }

    void LateUpdate()
    {
        if (movement && movement.Riding) return;
        if (transform.position.y >= fallBoundary)
        {
            if (body.isGrounded && HasFooting())
            {
                safePosition = transform.position;
                facing = transform.rotation;
            }
            return;
        }

        Restore();
    }

    internal void Teleport(Transform marker)
    {
        safePosition = marker.position + Vector3.up * (body.height / 2 - body.center.y + .03f);
        facing = Quaternion.Euler(0, marker.eulerAngles.y, 0);
        Restore();
        movement.LevelView();
    }

    void Restore()
    {
        if (movement) movement.ResetMotion();
        body.enabled = false;
        transform.SetPositionAndRotation(safePosition, facing);
        body.enabled = true;
    }

    bool HasFooting()
    {
        // Start inside the capsule and leave room to stand back from a ledge.
        Bounds bounds = body.bounds;
        Vector3 origin = bounds.center;
        float margin = bounds.extents.x * 1.5f;
        float depth = bounds.extents.y + body.skinWidth + body.stepOffset;
        float minUp = Mathf.Cos(body.slopeLimit * Mathf.Deg2Rad);

        bool Supported(Vector3 point)
        {
            return Physics.Raycast(point, Vector3.down, out var hit, depth,
                       Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore)
                && hit.normal.y >= minUp
                && !hit.collider.GetComponentInParent<MovingFloor>()
                && !hit.collider.attachedRigidbody;
        }

        return Supported(origin)
            && Supported(origin + Vector3.right * margin)
            && Supported(origin - Vector3.right * margin)
            && Supported(origin + Vector3.forward * margin)
            && Supported(origin - Vector3.forward * margin);
    }
}
