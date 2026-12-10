using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public sealed class ExpoFirstPersonController : MonoBehaviour
{
    [SerializeField, Min(0f), Tooltip("Walking speed in metres per second.")]
    float walkSpeed = 3f;
    [SerializeField, Min(0f), Tooltip("Running speed in metres per second while Shift is held.")]
    float runSpeed = 6f;

    [Header("Crouch")]
    [SerializeField, Min(0f), Tooltip("Movement speed in metres per second while crouched.")]
    float crouchSpeed = 3f;
    [SerializeField, Min(0f), Tooltip("Crouched capsule height in metres.")]
    float crouchHeight = 1.1f;
    [SerializeField, Min(0.01f), Tooltip("Time in seconds to fully crouch or stand.")]
    float crouchTransitionTime = 0.18f;

    [Header("Jetpack")]
    [SerializeField, Min(0f), Tooltip("Upward acceleration in m/s² before gravity. Must exceed gravity to lift off.")]
    float thrust = 24f;
    [SerializeField, Min(0f), Tooltip("Maximum upward speed in m/s.")]
    float maxAscentSpeed = 8f;
    [SerializeField, Min(0.1f), Tooltip("Maximum falling speed in m/s.")]
    float maxDescentSpeed = 12f;

    CharacterController body;
    Camera view;
    readonly RaycastHit[] eyeHits = new RaycastHit[8];
    Transform eyes;
    float pitch;
    float verticalSpeed;
    float standingHeight;
    Vector3 standingCenter;
    Vector3 standingEyePosition;
    float crouchProgress;

    SkyrideLine ride;
    Transform cabin;
    Vector3 boardingPosition;
    float cabinYaw;
    int departure;
    StarshipMotion starship;
    Vector3 starshipReturnPosition;
    Quaternion starshipReturnRotation;
    internal bool Riding => cabin != null || starship != null;

    MovingFloor support;
    Vector3 anchor, momentum;
    float supportYaw;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y <= .7f) return;

        var floor = hit.collider.GetComponentInParent<MovingFloor>();
        if (floor) support = floor;
    }

    void Awake()
    {
        body = GetComponent<CharacterController>();
        view = GetComponentInChildren<Camera>();
        eyes = view.transform;
        standingHeight = body.height;
        standingCenter = body.center;
        standingEyePosition = eyes.localPosition;
    }

    void LateUpdate()
    {
        FollowStarship();
        // Keep the whole near plane inside the glass, even when looking diagonally.
        Vector3 local = eyes.localPosition;
        local.z = 0f;
        float reach = Riding ? 0f : standingEyePosition.z;
        if (reach <= 0f) return;
        float near = view.nearClipPlane;
        float halfHeight = near * Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * 0.5f);
        float radius = new Vector3(halfHeight * view.aspect, halfHeight, near).magnitude;
        int count = Physics.SphereCastNonAlloc(transform.TransformPoint(local), radius,
            transform.forward, eyeHits, reach, Physics.AllLayers, QueryTriggerInteraction.Ignore);
        for (int i = 0; i < count; i++)
        {
            if (eyeHits[i].collider == body) continue;
            reach = Mathf.Min(reach, Mathf.Max(0f, eyeHits[i].distance - 0.005f));
        }
        local.z = reach;
        eyes.localPosition = local;
    }

    int interactionPromptFrame = -1;
    float interactionPromptDistance;
    string interactionPrompt;
    internal string InteractionPrompt => !MenuOpen && interactionPromptFrame == Time.frameCount
        ? interactionPrompt : null;

    public void OfferInteractionPrompt(string text, float distanceSquared)
    {
        if (string.IsNullOrWhiteSpace(text)) return;
        if (interactionPromptFrame == Time.frameCount && distanceSquared >= interactionPromptDistance) return;

        interactionPromptFrame = Time.frameCount;
        interactionPromptDistance = distanceSquared;
        interactionPrompt = text;
    }

    internal bool MenuOpen { get; set; }

    internal int ResumeFrame { get; set; } = -1;

    internal void LevelView()
    {
        pitch = 0;
        eyes.localRotation = Quaternion.identity;
    }

    void Update()
    {
        if (MenuOpen || ResumeFrame == Time.frameCount) return;
        bool interact = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        if (HandleStarship(interact)) return;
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

        if (HandleSkyride(interact)) return;

        Vector3 direction = Vector3.zero;
        if (keyboard != null)
        {
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) direction += transform.forward;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) direction -= transform.forward;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) direction += transform.right;
            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) direction -= transform.right;
        }
        bool running = keyboard != null && (keyboard.leftShiftKey.isPressed || keyboard.rightShiftKey.isPressed);
        bool crouching = keyboard != null && (keyboard.leftCtrlKey.isPressed || keyboard.rightCtrlKey.isPressed);
        UpdateCrouch(crouching, Time.deltaTime);
        Walk(direction, Time.deltaTime, running, keyboard != null && keyboard.spaceKey.isPressed);
    }

    void UpdateCrouch(bool requested, float seconds)
    {
        float progress = Mathf.MoveTowards(crouchProgress, requested ? 1f : 0f,
            seconds / Mathf.Max(0.01f, crouchTransitionTime));
        if (progress == crouchProgress) return;
        float height = Mathf.Clamp(crouchHeight, body.radius * 2f, standingHeight);
        float drop = (standingHeight - height) * Mathf.SmoothStep(0f, 1f, progress);
        float nextHeight = standingHeight - drop;
        if (nextHeight > body.height)
        {
            // Check the space needed for this step of the transition.
            Vector3 top = body.center + Vector3.up * (body.height * 0.5f - body.radius);
            Vector3 origin = transform.TransformPoint(top);
            float rise = transform.TransformVector(Vector3.up * (nextHeight - body.height)).magnitude;
            float radius = (body.radius - body.skinWidth) *
                Mathf.Max(Mathf.Abs(transform.lossyScale.x), Mathf.Abs(transform.lossyScale.z));
            if (rise > 0f && Physics.SphereCast(origin, Mathf.Max(0.01f, radius), transform.up, out _, rise,
                Physics.AllLayers, QueryTriggerInteraction.Ignore))
                return;
        }

        body.height = nextHeight;
        body.center = standingCenter - Vector3.up * (drop * 0.5f);
        eyes.localPosition = standingEyePosition - Vector3.up * drop;
        crouchProgress = progress;
    }

    bool HandleStarship(bool interact)
    {
        if (!ReferenceEquals(starship, null))
        {
            if (!starship || !starship.isActiveAndEnabled || !starship.PassengerSeat)
            {
                RestoreStarshipPassenger(starshipReturnPosition, starshipReturnRotation);
                return true;
            }

            if (interact && starship.BoardingOpen && TryStarshipLanding(starship, out var position))
                RestoreStarshipPassenger(position, starship.PassengerLanding.rotation);
            return true;
        }

        if (!interact || Riding || !body.isGrounded || support) return false;

        foreach (var attraction in Object.FindObjectsByType<StarshipMotion>(FindObjectsSortMode.None))
        {
            if (!attraction.isActiveAndEnabled || !attraction.BoardingOpen ||
                !TryStarshipLanding(attraction, out var landing) ||
                (landing - transform.position).sqrMagnitude > 4f)
                continue;

            starshipReturnPosition = transform.position;
            starshipReturnRotation = transform.rotation;
            ResetMotion();
            starship = attraction;
            body.enabled = false;
            crouchProgress = 0f;
            body.height = standingHeight;
            body.center = standingCenter;
            eyes.localPosition = new Vector3(standingEyePosition.x, standingEyePosition.y, 0f);
            LevelView();
            FollowStarship();
            return true;
        }
        return false;
    }

    bool TryStarshipLanding(StarshipMotion attraction, out Vector3 position)
    {
        position = default;
        var marker = attraction.PassengerLanding;
        if (!marker || !Physics.Raycast(marker.position + Vector3.up, Vector3.down,
                out var floor, 1.5f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) ||
            floor.normal.y < .9f)
            return false;

        var foot = floor.point + Vector3.up * .04f;
        position = foot + Vector3.up * (standingHeight / 2f - standingCenter.y);
        var blockers = Physics.OverlapCapsule(foot + Vector3.up * body.radius,
            foot + Vector3.up * (standingHeight - body.radius), body.radius,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        foreach (var blocker in blockers)
            if (blocker != body) return false;
        return true;
    }

    void FollowStarship()
    {
        if (!starship || !starship.PassengerSeat) return;
        var seat = starship.PassengerSeat;
        transform.SetPositionAndRotation(seat.position, seat.rotation);
    }

    void RestoreStarshipPassenger(Vector3 position, Quaternion rotation)
    {
        starship = null;
        transform.SetPositionAndRotation(position, Quaternion.Euler(0f, rotation.eulerAngles.y, 0f));
        Physics.SyncTransforms();
        body.enabled = true;
        LevelView();
        ResetMotion();
    }

    bool HandleSkyride(bool interact)
    {
        if (ride && cabin && ride.isActiveAndEnabled && cabin.gameObject.activeInHierarchy)
        {
            int station = ride.Station(cabin);
            if (station >= 0 && (station != departure || interact)
                && ride.Landing(station, body, out var landing))
            {
                LeaveCabin(landing);
                return true;
            }
            FollowCabin();
            return true;
        }
        if (!ReferenceEquals(cabin, null))
        {
            LeaveCabin(boardingPosition);
            return true;
        }
        if (!interact || !body.isGrounded || support) return false;

        float best = 3f * 3f;
        Transform nearest = null;
        foreach (var line in Object.FindObjectsByType<SkyrideLine>(FindObjectsSortMode.None))
        {
            if (!line.isActiveAndEnabled || line.WalkInBoarding) continue;
            foreach (var car in line.cabins)
            {
                if (!car || !car.gameObject.activeInHierarchy || line.Station(car) < 0) continue;
                Vector3 offset = car.position - transform.position;
                if (offset.y < 3f || offset.y > 4.6f) continue;
                offset.y = 0;
                if (offset.sqrMagnitude >= best) continue;
                best = offset.sqrMagnitude;
                nearest = car;
            }
        }
        if (!nearest) return false;
        ResetMotion();
        boardingPosition = transform.position;
        cabin = nearest;
        ride = cabin.GetComponentInParent<SkyrideLine>();
        departure = ride.Station(cabin);
        body.enabled = false;
        crouchProgress = 0;
        body.height = standingHeight;
        body.center = standingCenter;
        eyes.localPosition = new Vector3(standingEyePosition.x, standingEyePosition.y, 0);
        LevelView();
        cabinYaw = cabin.eulerAngles.y;
        transform.rotation = Quaternion.Euler(0, cabinYaw, 0);
        FollowCabin();
        return true;
    }

    void FollowCabin()
    {
        float yaw = cabin.eulerAngles.y;
        transform.Rotate(0, Mathf.DeltaAngle(cabinYaw, yaw), 0);
        cabinYaw = yaw;
        // Centre the seated eye between the window sill and roof, relative to the grip.
        transform.position = cabin.position - Vector3.up * (2.02f + standingEyePosition.y);
    }

    void LeaveCabin(Vector3 landing)
    {
        transform.position = landing;
        ResetMotion();
    }

    internal void ResetMotion()
    {
        if (!ReferenceEquals(starship, null))
        {
            starship = null;
            body.enabled = true;
            LevelView();
        }
        if (!ReferenceEquals(cabin, null))
        {
            cabin = null;
            ride = null;
            eyes.localPosition = standingEyePosition;
            body.enabled = true;
        }
        support = null;
        momentum = Vector3.zero;
        verticalSpeed = 0f;
    }

    public void TransferToFloor(MovingFloor floor, Vector3 position, float yaw)
    {
        body.enabled = false;
        transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
        body.enabled = true;
        Physics.SyncTransforms();
        support = floor;
        anchor = floor.transform.InverseTransformPoint(position);
        supportYaw = floor.Heading(position);
        momentum = Vector3.zero;
        verticalSpeed = 0f;
    }

    public void Walk(Vector3 direction, float seconds, bool running = false, bool thrusting = false)
    {
        if (Riding) return;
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

        float speed = Mathf.Lerp(running ? runSpeed : walkSpeed, crouchSpeed,
            Mathf.SmoothStep(0f, 1f, crouchProgress));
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


