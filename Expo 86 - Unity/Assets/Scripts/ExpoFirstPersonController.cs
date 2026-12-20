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
    readonly Collider[] nearObstacles = new Collider[2];
    const float NearLimit = 5f;
    const float NearExpansionSpeed = 5f;
    const float ClearanceBuffer = 2f;
    float normalNear;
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
    SeatedAttraction seatedAttraction;
    float seatedLookYaw;
    Vector3 seatedReturnPosition;
    Quaternion seatedReturnRotation;
    internal bool Riding => cabin != null || seatedAttraction != null;

    MovingFloor support;
    internal MovingFloor GroundedMovingFloor => body && body.enabled && body.isGrounded ? support : null;
    Vector3 localSupportContact;
    Vector3 anchor, momentum;
    internal Transform OccupiedVehicle => cabin ? cabin : GroundedMovingFloor ? support.VehicleRoot : null;
    float supportYaw;

    void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.normal.y <= .7f) return;

        var floor = hit.collider.GetComponentInParent<MovingFloor>();
        if (!floor) return;
        support = floor;
        localSupportContact = floor.transform.InverseTransformPoint(hit.point);
    }

    const string SensitivityKey = "Expo86.MouseSensitivityPercent";
    internal int MouseSensitivityPercent { get; private set; } = 100;

    internal void SetMouseSensitivity(int percent)
    {
        MouseSensitivityPercent = percent;
        PlayerPrefs.SetInt(SensitivityKey, percent);
    }

    void Awake()
    {
        int saved = PlayerPrefs.GetInt(SensitivityKey, MouseSensitivityPercent);
        if (saved >= 25 && saved <= 300 && saved % 5 == 0)
            MouseSensitivityPercent = Mathf.Clamp(saved, 50, 150);
        body = GetComponent<CharacterController>();
        view = GetComponentInChildren<Camera>();
        eyes = view.transform;
        normalNear = view.nearClipPlane;
        standingHeight = body.height;
        standingCenter = body.center;
        standingEyePosition = eyes.localPosition;
    }

    void LateUpdate()
    {
        FollowSeatedAttraction();
        if (Riding)
        {
            if (view.nearClipPlane != normalNear) view.nearClipPlane = normalNear;
            return;
        }

        // Expanding the lens must never push the eye away from its usual position.
        float halfHeight = Mathf.Tan(view.fieldOfView * Mathf.Deg2Rad * 0.5f);
        float cornerScale = new Vector3(halfHeight * view.aspect, halfHeight, 1f).magnitude;
        if (standingEyePosition.z > 0f) PositionEyes(normalNear * cornerScale);
        UpdateNearClip(cornerScale);
    }

    // Keep the whole near plane inside the glass, even when looking diagonally.
    void PositionEyes(float radius)
    {
        Vector3 local = eyes.localPosition;
        local.z = 0f;
        float reach = standingEyePosition.z;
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

    void UpdateNearClip(float cornerScale)
    {
        // A nearby floor usually rules out expansion with a single query.
        if (view.nearClipPlane == normalNear && Blocked(normalNear)) return;

        // A sphere enclosing the near corners stays safe through turns in any direction.
        float next = Mathf.MoveTowards(view.nearClipPlane, NearLimit,
            NearExpansionSpeed * Time.deltaTime);
        if (Blocked(next))
        {
            // Limit expansion immediately, including when descending toward a roof.
            float low = normalNear, high = next;
            for (int i = 0; i < 7 && high - low > .01f; i++)
            {
                float mid = (low + high) * .5f;
                if (Blocked(mid)) high = mid;
                else low = mid;
            }
            next = low;
        }
        if (view.nearClipPlane != next) view.nearClipPlane = next;

        bool Blocked(float near)
        {
            // Only the player's own capsule is exempt, so two hits always block.
            int hits = Physics.OverlapSphereNonAlloc(eyes.position,
                near * cornerScale + ClearanceBuffer, nearObstacles,
                Physics.AllLayers, QueryTriggerInteraction.Ignore);
            return hits > 1 || (hits == 1 && nearObstacles[0] != body);
        }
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
        seatedLookYaw = 0f;
        eyes.localRotation = Quaternion.identity;
    }

    void Update()
    {
        if (MenuOpen || ResumeFrame == Time.frameCount) return;
        bool interact = Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame;
        var mouse = Mouse.current;
        var keyboard = Keyboard.current;
        if (mouse != null && mouse.leftButton.wasPressedThisFrame) Cursor.lockState = CursorLockMode.Locked;
        if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame) Cursor.lockState = CursorLockMode.None;
        if (mouse != null && Cursor.lockState == CursorLockMode.Locked)
            ApplyLook(mouse.delta.ReadValue() * (0.15f * (MouseSensitivityPercent / 100f)));

        if (HandleSeatedAttraction(interact)) return;
        if (HandleSkyride(interact)) return;
        if (HandleRoofBoarding(interact)) return;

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

    void ApplyLook(Vector2 look)
    {
        pitch = Mathf.Clamp(pitch - look.y, -85f, 85f);
        if (seatedAttraction != null)
        {
            seatedLookYaw = Mathf.Repeat(seatedLookYaw + look.x + 180f, 360f) - 180f;
            eyes.localRotation = Quaternion.Euler(pitch, seatedLookYaw, 0f);
            return;
        }

        transform.Rotate(0f, look.x, 0f);
        eyes.localRotation = Quaternion.Euler(pitch, 0f, 0f);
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

    sealed class SeatedAttraction
    {
        readonly StarshipMotion starship;
        readonly ScreamMachineDemo coaster;
        readonly YellowSeatedRide yellowRide;

        internal SeatedAttraction(StarshipMotion ride) => starship = ride;
        internal SeatedAttraction(ScreamMachineDemo ride) => coaster = ride;
        internal SeatedAttraction(YellowSeatedRide ride) => yellowRide = ride;
        internal bool Active => starship ? starship.isActiveAndEnabled :
            coaster ? coaster.isActiveAndEnabled : yellowRide && yellowRide.isActiveAndEnabled;
        internal bool BoardingOpen => starship ? starship.BoardingOpen :
            coaster ? coaster.BoardingOpen : yellowRide && yellowRide.BoardingOpen;
        internal Transform PassengerSeat => starship ? starship.PassengerSeat :
            coaster ? coaster.PassengerSeat : yellowRide ? yellowRide.PassengerSeat : null;
        internal Transform PassengerLanding => starship ? starship.PassengerLanding :
            coaster ? coaster.PassengerLanding : yellowRide ? yellowRide.PassengerLanding : null;
        internal bool CanBoardFrom(Vector3 position, Vector3 landing) =>
            starship ? starship.CanBoardFrom(position, landing) :
            yellowRide ? yellowRide.CanBoardFrom(position, landing) : (position - landing).sqrMagnitude <= 4f;
    }

    static System.Collections.Generic.IEnumerable<SeatedAttraction> SeatedAttractions()
    {
        foreach (var ride in StarshipMotion.ActiveRides)
            if (ride && ride.BoardingOpen)
                yield return new SeatedAttraction(ride);
        foreach (var ride in ScreamMachineDemo.ActiveRides)
            if (ride && ride.BoardingOpen)
                yield return new SeatedAttraction(ride);
        foreach (var ride in YellowSeatedRide.ActiveRides)
            if (ride && ride.BoardingOpen)
                yield return new SeatedAttraction(ride);
    }

    bool HandleSeatedAttraction(bool interact)
    {
        if (!ReferenceEquals(seatedAttraction, null))
        {
            if (!seatedAttraction.Active || !seatedAttraction.PassengerSeat)
            {
                RestoreSeatedPassenger(seatedReturnPosition, seatedReturnRotation);
                return true;
            }

            if (seatedAttraction.BoardingOpen && TrySeatedLanding(seatedAttraction, out var position))
            {
                if (interact)
                    RestoreSeatedPassenger(position, seatedAttraction.PassengerLanding.rotation);
                else
                    OfferInteractionPrompt("Press E to exit", 0f);
            }
            return true;
        }

        if (Riding || !body.isGrounded || support) return false;

        SeatedAttraction nearest = null;
        float nearestDistance = float.PositiveInfinity;
        foreach (var attraction in SeatedAttractions())
        {
            if (!attraction.Active || !attraction.BoardingOpen ||
                !TrySeatedLanding(attraction, out var landing) ||
                !attraction.CanBoardFrom(transform.position, landing))
                continue;

            float distance = (landing - transform.position).sqrMagnitude;
            if (distance >= nearestDistance) continue;
            nearest = attraction;
            nearestDistance = distance;
        }

        if (nearest == null) return false;
        if (!interact)
        {
            OfferInteractionPrompt("Press E to board", nearestDistance);
            return false;
        }

        seatedReturnPosition = transform.position;
        seatedReturnRotation = transform.rotation;
        ResetMotion();
        seatedAttraction = nearest;
        body.enabled = false;
        crouchProgress = 0f;
        body.height = standingHeight;
        body.center = standingCenter;
        eyes.localPosition = new Vector3(standingEyePosition.x, standingEyePosition.y, 0f);
        LevelView();
        FollowSeatedAttraction();
        return true;
    }

    bool TrySeatedLanding(SeatedAttraction attraction, out Vector3 position)
    {
        position = default;
        var marker = attraction.PassengerLanding;
        if (!marker || !TrySeatedFloor(marker.position + Vector3.up, out var floor) || floor.normal.y < .9f)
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

    bool TrySeatedFloor(Vector3 origin, out RaycastHit floor)
    {
        const float probeLength = 1.5f;
        const int layerMask = Physics.DefaultRaycastLayers;
        if (!Physics.Raycast(origin, Vector3.down, out floor, probeLength, layerMask, QueryTriggerInteraction.Ignore))
            return false;
        if (floor.collider != body) return true;

        float nearest = float.PositiveInfinity;
        foreach (var hit in Physics.RaycastAll(origin, Vector3.down, probeLength, layerMask, QueryTriggerInteraction.Ignore))
        {
            if (hit.collider == body || hit.distance >= nearest) continue;
            nearest = hit.distance;
            floor = hit;
        }
        return nearest < float.PositiveInfinity;
    }

    void FollowSeatedAttraction()
    {
        if (seatedAttraction == null || !seatedAttraction.Active || !seatedAttraction.PassengerSeat) return;
        var seat = seatedAttraction.PassengerSeat;
        transform.SetPositionAndRotation(seat.position, seat.rotation);
    }

    void RestoreSeatedPassenger(Vector3 position, Quaternion rotation)
    {
        seatedAttraction = null;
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
        if (!ReferenceEquals(seatedAttraction, null))
        {
            seatedAttraction = null;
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

    bool HandleRoofBoarding(bool interact)
    {
        if (!body.isGrounded || !support ||
            !support.TryGetRoofEntry(support.transform.TransformPoint(localSupportContact),
                out var floor, out var deckCentre))
            return false;

        float radius = body.radius;
        Vector3 bottom = deckCentre + Vector3.up * .04f;
        Physics.SyncTransforms();
        if (Physics.CheckCapsule(bottom + Vector3.up * radius,
                bottom + Vector3.up * (body.height - radius), radius,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return false;

        if (!interact)
        {
            OfferInteractionPrompt("Press E to board", 0f);
            return false;
        }

        float yaw = transform.eulerAngles.y + Mathf.DeltaAngle(supportYaw, support.transform.eulerAngles.y);
        Vector3 position = bottom + Vector3.up * (body.height * .5f)
            - Quaternion.Euler(0, yaw, 0) * body.center;
        TransferToFloor(floor, position, yaw);
        // Establish ground contact before the vehicle moves again.
        body.Move(Vector3.down * .08f);
        anchor = floor.transform.InverseTransformPoint(transform.position);
        return true;
    }

    public void TransferToFloor(MovingFloor floor, Vector3 position, float yaw)
    {
        body.enabled = false;
        transform.SetPositionAndRotation(position, Quaternion.Euler(0, yaw, 0));
        body.enabled = true;
        Physics.SyncTransforms();
        support = floor;
        localSupportContact = Vector3.zero;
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


