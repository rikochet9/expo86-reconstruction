using UnityEngine;

// Restore the scene-authored spawn when the visitor leaves the finite review model.
[RequireComponent(typeof(CharacterController))]
public sealed class WaterfrontReturn : MonoBehaviour
{
    Vector3 spawn;
    Quaternion facing;
    CharacterController body;

    void Awake()
    {
        body = GetComponent<CharacterController>();
        spawn = transform.position;
        facing = transform.rotation;
    }

    void LateUpdate()
    {
        if (transform.position.y >= spawn.y - 5f) return;
        body.enabled = false;
        transform.SetPositionAndRotation(spawn, facing);
        body.enabled = true;
    }
}
