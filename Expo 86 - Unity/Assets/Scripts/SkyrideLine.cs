using UnityEngine;

// The closed path follows the grip, in the line's local coordinates. The cabin stays upright.
[DefaultExecutionOrder(-10)]
public sealed class SkyrideLine : MonoBehaviour
{
    [Min(.1f)] public float lineSpeed = 3.5f;
    [Min(.1f)] public float stationSpeed = 1f;
    [Min(1f)] public float transition = 18f;
    public Transform[] cabins;
    [HideInInspector] public Vector3[] path;
    [SerializeField] Transform[] walkInDoors;
    public bool WalkInBoarding => walkInDoors != null && walkInDoors.Length == cabins.Length;
    const float DoorSeconds = .65f;
    const float LeafTravel = .72f;
    const float LeafHalfWidth = .35f;
    const float DoorOffset = .12f;

    Transform[] leftLeaves, rightLeaves;
    float[] doorOpenings;
    CharacterController passenger;
    float stationEnd;
    float[] times, speeds;
    double clock;
    public float Period => times[times.Length - 1];

    void Awake()
    {
        var explorer = FindAnyObjectByType<ExpoFirstPersonController>();
        if (explorer) passenger = explorer.GetComponent<CharacterController>();
        Prepare();
        if (!enabled) return;
        foreach (var cabin in cabins)
            if (cabin)
                MovingFloor.TrackExterior(cabin, cabin.GetComponentInChildren<MovingFloor>(true));
    }

    public void Prepare()
    {
        if (path == null || path.Length < 4 || cabins == null || cabins.Length == 0)
        {
            enabled = false;
            return;
        }
        float end = 0;
        foreach (var p in path) end = Mathf.Max(end, p.z);
        // Both semicircles have the same radius as the half-spacing of the cables.
        end -= Mathf.Abs(path[0].x);
        stationEnd = end;
        times = new float[path.Length + 1];
        speeds = new float[times.Length];
        BuildTiming();
        clock = 0;
        if (WalkInBoarding)
        {

            leftLeaves = new Transform[cabins.Length];
            rightLeaves = new Transform[cabins.Length];
            doorOpenings = new float[cabins.Length];
            for (int i = 0; i < cabins.Length; i++)
            {
                if (!walkInDoors[i]) continue;
                leftLeaves[i] = walkInDoors[i].Find("Left leaf");
                rightLeaves[i] = walkInDoors[i].Find("Right leaf");
                if (!leftLeaves[i] || !rightLeaves[i]) continue;
                var leftPanels = leftLeaves[i].GetComponentsInChildren<MeshRenderer>();
                var rightPanels = rightLeaves[i].GetComponentsInChildren<MeshRenderer>();
                for (int j = 0; j < leftPanels.Length && j < rightPanels.Length; j++)
                    rightPanels[j].sharedMaterial = leftPanels[j].sharedMaterial;
            }
        }
        Advance(0);
    }

    void BuildTiming()
    {
        for (int i = 0; i <= path.Length; i++)
        {
            var p = path[i % path.Length];
            float clear = DistanceFromTerminal(p);
            float blend = Mathf.Clamp01((clear - 14f) / transition);
            speeds[i] = Mathf.Sqrt(Mathf.Lerp(stationSpeed * stationSpeed,
                lineSpeed * lineSpeed, blend));
            if (i == 0) continue;
            float distance = Vector3.Distance(path[i - 1], p);
            times[i] = times[i - 1] + 2f * distance / (speeds[i - 1] + speeds[i]);
        }
    }

    float DistanceFromTerminal(Vector3 point) => Mathf.Min(point.z, stationEnd - point.z);

    // Only the level, slow section inside each shelter is a boarding area.
    internal int Station(Transform cabin)
    {
        float z = cabin.localPosition.z;
        return z <= 13f ? 0 : z >= stationEnd - 13f ? 1 : -1;
    }

    internal bool Landing(int station, CharacterController body, out Vector3 position)
    {
        // The centre aisle stays clear of both lanes and the curved return cable.
        float z = station == 0 ? 7f : stationEnd - 7f;
        position = transform.TransformPoint(0, 0, z);
        if (!Physics.Raycast(position + Vector3.up, Vector3.down, out var hit, 1.35f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore) || hit.normal.y < .9f)
            return false;
        float radius = body.radius;
        Vector3 bottom = hit.point + Vector3.up * .04f;
        position = bottom + Vector3.up * (body.height / 2 - body.center.y);
        return !Physics.CheckCapsule(bottom + Vector3.up * radius,
            bottom + Vector3.up * (body.height - radius), radius,
            Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
    }

    void Update() => Advance(Time.deltaTime);

    public void Advance(float seconds)
    {
        // Apply the rate to the whole line so neither terminals nor door holds can compress cabin spacing.
        double travelTime = (double)seconds * TransportationSettings.SpeedMultiplier;
        clock = (clock + travelTime) % Period;
        for (int i = 0; i < cabins.Length; i++)
        {
            var cabin = cabins[i];
            if (!cabin) continue;
            float t = (float)clock + i * Period / cabins.Length;
            var forward = Sample(t + .32f) - Sample(t - .32f);
            forward.y = 0;
            var position = Sample(t);
            cabin.SetLocalPositionAndRotation(position, Quaternion.LookRotation(forward));
            if (WalkInBoarding && walkInDoors[i])
            {
                if (HasPlugDoor(i))
                {
                    float requestedOpening = DoorOpening(t, position);
                    float previousOpening = doorOpenings[i];
                    float opening = requestedOpening >= previousOpening || seconds <= 0f
                        ? requestedOpening
                        : Mathf.MoveTowards(previousOpening, requestedOpening, (float)(travelTime / DoorSeconds));
                    if (opening < previousOpening && DoorwayOccupied(i, opening))
                        opening = previousOpening;
                    doorOpenings[i] = opening;
                    float travel = LeafDisplacement(opening);
                    float offset = LeafOffset(opening);
                    leftLeaves[i].localPosition = new Vector3(offset, 0f, -LeafHalfWidth - travel);
                    rightLeaves[i].localPosition = new Vector3(offset, 0f, LeafHalfWidth + travel);
                }
                else
                {
                    walkInDoors[i].gameObject.SetActive(!AtPlatform(position));
                }
            }
        }
        Physics.SyncTransforms();
    }


    bool HasPlugDoor(int index) => leftLeaves[index] && rightLeaves[index];

    float DoorOpening(float time, Vector3 position)
    {
        if (AtPlatform(position)) return 1f;

        // Find the nearby platform boundary in cable time so each transition takes
        // the same time at every line speed, including across the loop seam.
        float direction;
        if (AtPlatform(Sample(time + DoorSeconds))) direction = 1f;
        else if (AtPlatform(Sample(time - DoorSeconds))) direction = -1f;
        else return 0f;

        float outside = 0f, inside = DoorSeconds;
        for (int i = 0; i < 12; i++)
        {
            float offset = (outside + inside) * .5f;
            if (AtPlatform(Sample(time + direction * offset))) inside = offset;
            else outside = offset;
        }
        return 1f - inside / DoorSeconds;
    }

    static float LeafDisplacement(float opening) => Mathf.SmoothStep(0f, LeafTravel, opening);
    static float LeafOffset(float opening) => DoorOffset * Mathf.Sin(opening * Mathf.PI * .5f);

    bool DoorwayOccupied(int index, float opening)
    {
        if (!passenger || !passenger.enabled) return false;
        var door = walkInDoors[index];
        var center = door.InverseTransformPoint(passenger.transform.TransformPoint(passenger.center));
        center -= new Vector3(LeafOffset(opening), -2.2f, 0f);
        return DoorRetry.TouchesLeaves(passenger, center, .045f, 1.055f, 2f * LeafHalfWidth,
            LeafDisplacement(opening));
    }

    bool AtPlatform(Vector3 position)
    {
        float distance = Mathf.Min(position.z, stationEnd - position.z);
        return distance >= 3.55f && distance <= 13.45f && Mathf.Abs(position.x) > 2.55f;
    }


    Vector3 Sample(float time)
    {
        time = Mathf.Repeat(time, Period);
        int lo = 0, hi = path.Length;
        while (hi - lo > 1)
        {
            int mid = (lo + hi) / 2;
            if (times[mid] <= time) lo = mid;
            else hi = mid;
        }
        float dt = time - times[lo];
        float fraction = dt / (times[hi] - times[lo]);
        // Constant acceleration over a segment, including the final approach to a turn.
        float u = fraction * (2 * speeds[lo] + fraction * (speeds[hi] - speeds[lo]))
                  / (speeds[lo] + speeds[hi]);
        return Vector3.Lerp(path[lo], path[hi % path.Length], u);
    }
}



