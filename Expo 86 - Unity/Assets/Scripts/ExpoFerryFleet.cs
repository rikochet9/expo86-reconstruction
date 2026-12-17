using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-10)]
public sealed class ExpoFerryFleet : MonoBehaviour
{
    [SerializeField] private Transform[] ferries;
    internal Transform[] MovingShadowRoots => ferries;
    [SerializeField, Min(.1f)] private float cruiseSpeed = 6f;
    [SerializeField, Min(0f)] private float stopSeconds = 12f;

    internal float CruiseSpeed => cruiseSpeed;

    // World registration is expressed in the transit prefab's local metres.
    private static readonly Vector3 Yellow = new(-1832.69f, -4.5f, -241.73f);
    private static readonly Vector3 Pink = new(-966.95f, -4.46f, -77f);
    private static readonly Vector3 CentreWest = new(-983.05f, -4.46f, -77f);
    private static readonly Vector3 Purple = new(-54.5f, -4.5f, -52.57f);

    private static Vector3 Water(float x, float z) => new(x, -4.5f, z);
    private const int CentreToChina = 0;
    private const int YellowToCentre = 1;
    private const int ChinaToCentre = 2;
    private const int CentreToYellow = 3;
    // Pull past the east end of the East Port float before swinging out into the basin.
    private const float EastPortPullAhead = 36f;
    private const float EastPortTurnRadius = 6.285f;
    private static readonly Vector3 EastPortTurnStart = Purple + Vector3.right * EastPortPullAhead;
    private static readonly Vector3 EastPortTurnExit = EastPortTurnStart + Vector3.forward * (2f * EastPortTurnRadius);

    private static readonly Vector3[][] Trips = {
        new[] { Pink, Water(-950,-76), Water(-390,-25), Water(-140,-25), Water(-54,-40), Purple },
        new[] { Yellow, Water(-1822,-252), Water(-1782,-272), Water(-1746,-284),
            Water(-1646,-316), Water(-1514,-328), Water(-1478,-328), Water(-1282,-280),
            Water(-1266,-264), Water(-1214,-260), Water(-1178,-232), Water(-966,-96),
            Water(-950,-76), Pink },
        new[] { Purple, EastPortTurnExit, Water(-140,-41), Water(-426,-40), Water(-630,-61),
            Water(-950,-187), Water(-983.05f,-104), CentreWest },
        new[] { CentreWest, Water(-983.05f,-104), Water(-950,-187), Water(-1218,-296),
            Water(-1286,-325), Water(-1482,-365), Water(-1666,-364), Water(-1754,-332),
            Water(-1790,-320), Water(-1840,-278), Yellow }
    };
    private static readonly float[] ArrivalYaws = { 90f, 0f, 0f, 46.5f };
    private static readonly float[] DepartureYaws = { 0f, 46.5f, 90f, 0f };

    // Indexed by the departing trip. The broad hull sits 5.15 m from each
    // boarding edge, with its deck level with the float.
    private static readonly Vector3[] BroadBerths = {
        new(-964.25f, -4.54f, -77f), new(-1830.75f, -4.58f, -243.34f),
        new(-54.5f, -4.58f, -49.85f), new(-985.75f, -4.54f, -77f)
    };
    private static readonly int[] ArrivalBerths = { ChinaToCentre, CentreToChina, CentreToYellow, YellowToCentre };
    private static readonly int[] BroadBoardingSides = { -1, -1, 1, 1 };

    // Complete a four-call circuit with the shared berth poses.
    private static readonly int[] Circuit = { YellowToCentre, CentreToChina, ChinaToCentre, CentreToYellow };
    private const float DockingSpeed = 1.45f;
    // Provisional handling for the prototype hull. This cap uses play seconds
    // so faster transportation settings do not make the boat snap around.
    private const float MaxYawRate = 18f;
    private const float TurnBlendDistance = 55f;
    private const float FollowingDistance = 24f;
    private readonly List<Segment> route = new();
    private readonly List<(float entry, float exit, int sharedCrossing)> approaches = new();
    private Boat[] boats;
    private ExpoFirstPersonController explorer;
    private CharacterController passenger;
    private float routeLength;

    private sealed class Boat
    {
        public Transform Transform;
        public int SegmentIndex;
        public float Distance;
        public float DockTimeRemaining;
        public MovingFloor Floor;
        public ExpoFerryRamps Ramps;
        public BoardingDeparture Boarding;
    }

    private readonly struct Segment
    {
        public readonly int Trip, Part;
        public readonly float Start, End, Speed;
        public readonly float StartYaw, EndYaw, TurnEnd, TurnSpeedLimit;
        public bool IsEastPortDeparture => Trip == ChinaToCentre && Part == 0;

        public Segment(int trip, int part, float start, float end, float speed)
        {
            Trip = trip;
            Part = part;
            Start = start;
            End = end;
            Speed = speed;
            StartYaw = part == 0 ? DepartureYaws[trip] : WaypointYaw(trip, part);
            EndYaw = WaypointYaw(trip, part + 1);
            if (trip == ChinaToCentre && part == 0)
            {
                TurnEnd = end;
                TurnSpeedLimit = MaxYawRate * Mathf.Deg2Rad * EastPortTurnRadius;
                return;
            }
            float length = end - start;
            float turnDistance = Mathf.Abs(Mathf.DeltaAngle(StartYaw, EndYaw)) > .001f
                ? Mathf.Min(length, TurnBlendDistance) : 0f;
            TurnEnd = start + turnDistance;
            float angle = Mathf.Abs(Mathf.DeltaAngle(StartYaw, EndYaw));
            TurnSpeedLimit = turnDistance > 0f ? MaxYawRate * turnDistance / (1.5f * angle)
                : float.PositiveInfinity;
        }

        public float SpeedWhileTurning(float multiplier) => Mathf.Min(Speed * multiplier, TurnSpeedLimit);

        public float Seconds(float multiplier) =>
            (TurnEnd - Start) / SpeedWhileTurning(multiplier) + (End - TurnEnd) / (Speed * multiplier);

        public float DistanceAt(float seconds, float multiplier)
        {
            float turnSpeed = SpeedWhileTurning(multiplier);
            float turnSeconds = (TurnEnd - Start) / turnSpeed;
            return seconds < turnSeconds ? Start + seconds * turnSpeed :
                Mathf.Min(End, TurnEnd + (seconds - turnSeconds) * Speed * multiplier);
        }
    }

    private void Awake()
    {
        explorer = FindAnyObjectByType<ExpoFirstPersonController>();
        if (explorer) passenger = explorer.GetComponent<CharacterController>();
        InitializeFleet();
    }

    private void InitializeFleet()
    {
        route.Clear();
        routeLength = 0f;
        approaches.Clear();
        var tripStarts = new int[Trips.Length];
        foreach (int trip in Circuit)
        {
            var points = Trips[trip];
            tripStarts[trip] = route.Count;
            for (int part = 0; part < points.Length - 1; part++)
            {
                float start = routeLength;
                routeLength += trip == ChinaToCentre && part == 0
                    ? EastPortPullAhead + Mathf.PI * EastPortTurnRadius
                    : Vector3.Distance(points[part], points[part + 1]);
                bool docking = part == 0 || part == points.Length - 2;
                route.Add(new Segment(trip, part, start, routeLength, docking ? DockingSpeed : cruiseSpeed));
            }
        }

        // Only the converging lanes and the turn around the berth require exclusive use.
        approaches.Add((route[tripStarts[CentreToYellow] + 8].Start, route[tripStarts[YellowToCentre] + 2].Start + FollowingDistance, 0));
        approaches.Add((route[tripStarts[YellowToCentre] + 11].Start, route[tripStarts[CentreToChina] + 1].Start + FollowingDistance, 0));
        approaches.Add((route[tripStarts[CentreToChina] + 3].Start, route[tripStarts[ChinaToCentre] + 2].Start + FollowingDistance, 0));
        int westInboundDockSegment = tripStarts[CentreToYellow] - 1;
        approaches.Add((route[westInboundDockSegment - 1].Start - FollowingDistance, route[tripStarts[CentreToYellow] + 2].Start + FollowingDistance, 0));
        // Lock the intersection south of Centre Port only while a boat traverses it.
        // Boats alongside either face of the float do not occupy the intersection.
        float eastCrossing = route[tripStarts[YellowToCentre] + 11].Start;
        float westArrival = route[westInboundDockSegment].Start;
        float westDeparture = route[tripStarts[CentreToYellow] + 1].Start;
        approaches.Add((eastCrossing - 90f, eastCrossing + 16f, 1));
        approaches.Add((westArrival - 55f, westArrival + 13f, 1));
        approaches.Add((westDeparture - 13f, westDeparture + 55f, 1));

        if (ferries == null || ferries.Length == 0)
        {
            boats = null;
            return;
        }

        // Spread starts by the expected sailing and boarding times. Use the
        // project default here so the saved prefab and Play Mode share a layout.
        const float referenceMultiplier = 3f;
        float[] startTimes = new float[route.Count + 1];
        for (int i = 0; i < route.Count; i++)
        {
            Segment segment = route[i];
            float dwell = segment.Part == 0 ? stopSeconds : 0f;
            startTimes[i + 1] = startTimes[i] + dwell +
                segment.Seconds(referenceMultiplier);
        }
        float duration = startTimes[route.Count];
        float chinaDepartureStop = startTimes[tripStarts[ChinaToCentre]];
        boats = new Boat[ferries.Length];
        for (int i = 0; i < boats.Length; i++)
        {
            if (!ferries[i]) continue;
            float time = (chinaDepartureStop + i * duration / ferries.Length) % duration;
            int index = System.Array.BinarySearch(startTimes, time);
            if (index < 0) index = ~index - 1;
            Segment segment = route[index];
            float elapsed = time - startTimes[index];
            float dwell = segment.Part == 0 ? stopSeconds : 0f;
            boats[i] = new Boat {
                Transform = ferries[i],
                Floor = ferries[i].GetComponent<MovingFloor>(),
                Ramps = ferries[i].GetComponent<ExpoFerryRamps>(),
                SegmentIndex = index,
                Distance = segment.DistanceAt(Mathf.Max(0f, elapsed - dwell), referenceMultiplier),
                DockTimeRemaining = Mathf.Max(0f, dwell - elapsed)
            };
            PositionBoat(boats[i]);
        }
        Physics.SyncTransforms();
    }

    private void Update() => Advance(Time.deltaTime);

    public void Advance(float seconds)
    {
        if (seconds <= 0f || boats == null) return;
        int multiplier = TransportationSettings.SpeedMultiplier;
        foreach (var boat in boats)
        {
            if (boat == null) continue;
            AdvanceBoat(boat, seconds, multiplier);
            PositionBoat(boat);
        }
        Physics.SyncTransforms();
    }

    private void AdvanceBoat(Boat boat, float seconds, int multiplier)
    {
        if (boat.DockTimeRemaining > 0f && passenger && boat.Floor)
        {
            bool grounded = passenger.enabled && passenger.isGrounded;
            bool onDeck = grounded && explorer.GroundedMovingFloor == boat.Floor;
            Vector3 centre = boat.Transform.InverseTransformPoint(passenger.transform.TransformPoint(passenger.center));
            bool settled = onDeck && centre.y > .82f && centre.y < 2.5f;
            // On the broad ferry the covered decks are the passenger areas.
            // Keep the outboard strip and ramp clear before shortening the stop.
            settled &= boat.Ramps
                ? boat.Ramps.IsOpen && Mathf.Abs(centre.x) < 3.8f &&
                    Mathf.Abs(centre.z) > 3.1f && Mathf.Abs(centre.z) < 8.3f
                : Mathf.Abs(centre.x) < 1.65f && Mathf.Abs(centre.z) < 4.7f;
            if (boat.Boarding.Advance(grounded && !onDeck, settled, seconds))
                boat.DockTimeRemaining = 0f;
        }

        if (boat.Ramps)
        {
            if (boat.DockTimeRemaining > 0f || !boat.Ramps.IsClosed)
            {
                int side = BroadBoardingSides[route[boat.SegmentIndex].Trip];
                bool wasOpen = boat.Ramps.IsOpen;
                boat.Ramps.Advance(side, boat.DockTimeRemaining > 0f, seconds, passenger);
                if (wasOpen && boat.Ramps.IsOpen)
                    boat.DockTimeRemaining = Mathf.Max(0f, boat.DockTimeRemaining - seconds);
                return;
            }
        }
        else
        {
            float dwell = Mathf.Min(seconds, boat.DockTimeRemaining);
            boat.DockTimeRemaining -= dwell;
            seconds -= dwell;
        }
        while (seconds > 0f)
        {
            Segment segment = route[boat.SegmentIndex];
            float before = boat.Distance;
            bool turning = before < segment.TurnEnd;
            float speed = turning ? segment.SpeedWhileTurning(multiplier) : segment.Speed * multiplier;
            float sectionEnd = turning ? segment.TurnEnd : segment.End;
            float target = SailingLimit(boat, sectionEnd);
            if (target <= before) return;
            boat.Distance = Mathf.MoveTowards(before, target, speed * seconds);
            if (boat.Distance < sectionEnd) return;

            seconds -= (boat.Distance - before) / speed;
            if (boat.Distance < segment.End) continue;
            boat.SegmentIndex = (boat.SegmentIndex + 1) % route.Count;
            Segment next = route[boat.SegmentIndex];
            boat.Distance = next.Start;
            if (next.Part != 0) continue;

            boat.DockTimeRemaining = stopSeconds;
            boat.Boarding = default;
            return;
        }
    }

    private float SailingLimit(Boat boat, float segmentEnd)
    {
        float target = segmentEnd;
        foreach (var other in boats)
        {
            if (other == null || other == boat) continue;
            float headway = Ahead(boat.Distance, other.Distance) - FollowingDistance;
            target = Mathf.Min(target, boat.Distance + Mathf.Max(0f, headway));
            foreach (var (entry, exit, crossing) in approaches)
            {
                if (boat.Distance > entry || target <= entry) continue;
                if (InsideApproach(other, entry, exit))
                {
                    target = Mathf.Min(target, entry);
                    continue;
                }
                // The two Centre Port routes cross south of the float.
                if (crossing == 0) continue;
                foreach (var (sharedEntry, sharedExit, sharedCrossing) in approaches)
                    if (sharedCrossing == crossing && sharedEntry != entry &&
                        InsideApproach(other, sharedEntry, sharedExit))
                        target = Mathf.Min(target, entry);
            }
        }
        return target;
    }

    private bool InsideApproach(Boat boat, float entry, float exit)
    {
        // A ferry at the entry line is waiting and has yet to reserve the approach.
        float progress = Ahead(entry, boat.Distance);
        return progress > 0f && progress < Ahead(entry, exit);
    }
    private float Ahead(float from, float to)
    {
        float distance = to - from;
        return distance < 0f ? distance + routeLength : distance;
    }

    private void PositionBoat(Boat boat)
    {
        Segment section = route[boat.SegmentIndex];
        int trip = section.Trip;
        int segment = section.Part;
        var points = Trips[trip];
        float distance = boat.Distance - section.Start;
        if (section.IsEastPortDeparture)
        {
            float angle = Mathf.Clamp((distance - EastPortPullAhead) / EastPortTurnRadius, 0f, Mathf.PI);
            Vector3 position = Purple + Vector3.right * Mathf.Min(distance, EastPortPullAhead)
                + new Vector3(Mathf.Sin(angle), 0f, 1f - Mathf.Cos(angle)) * EastPortTurnRadius;
            if (boat.Ramps) position += BroadBerths[ChinaToCentre] - Purple;
            boat.Transform.SetLocalPositionAndRotation(position, Quaternion.Euler(0f, 90f - angle * Mathf.Rad2Deg, 0f));
            return;
        }
        float progress = Mathf.Clamp01(distance / (section.End - section.Start));
        float turn = section.TurnEnd > section.Start
            ? Mathf.InverseLerp(section.Start, section.TurnEnd, boat.Distance) : 1f;
        float heading = Mathf.LerpAngle(section.StartYaw, section.EndYaw, Mathf.SmoothStep(0f, 1f, turn));

        Vector3 start = points[segment];
        Vector3 end = points[segment + 1];
        if (boat.Ramps)
        {
            start += BroadOffset(trip, segment);
            end += BroadOffset(trip, segment + 1);
            if (trip == ChinaToCentre)
            {
                if (segment == points.Length - 3)
                    heading = Mathf.LerpAngle(section.StartYaw, 0f, Mathf.SmoothStep(0f, 1f, progress));
                if (segment == points.Length - 2) heading = 0f;
            }
        }
        boat.Transform.SetLocalPositionAndRotation(Vector3.Lerp(start, end, progress),
            Quaternion.Euler(0, heading, 0));
    }

    private static Vector3 BroadOffset(int trip, int waypoint)
    {
        var points = Trips[trip];
        int last = points.Length - 1;
        if (waypoint == 0) return BroadBerths[trip] - points[0];
        if (waypoint == last) return BroadBerths[ArrivalBerths[trip]] - points[last];
        // Hold clearance along the float before merging back into the shared lane.
        if (waypoint == 1 && (trip == ChinaToCentre || trip == CentreToYellow))
            return BroadBerths[trip] - points[0];
        if (waypoint == last - 1 && trip == ChinaToCentre)
            return BroadBerths[CentreToYellow] - points[last];
        return new Vector3(0f, -.08f, 0f);
    }

    private static float WaypointYaw(int trip, int waypoint)
    {
        var points = Trips[trip];
        if (waypoint == points.Length - 1) return ArrivalYaws[trip];
        if (trip == ChinaToCentre && waypoint == 1) return -90f;
        // Back clear of Centre Port, then swing directly onto the outbound lane.
        if (trip == CentreToYellow && waypoint == 1) return DepartureYaws[trip];
        var direction = trip == CentreToYellow && waypoint == 2
            ? points[waypoint + 1] - points[waypoint]
            : points[waypoint] - points[waypoint - 1];
        return Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
    }

#if UNITY_EDITOR
    public const int AuthoredFleetSize = 7;

    public void SetFleet(Transform[] fleet)
    {
        ferries = fleet;
        InitializeFleet();
    }
#endif
}

