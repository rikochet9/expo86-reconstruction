using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class MonorailCar : MonoBehaviour
{
    public MonorailLoop route;
    public CharacterController passenger;
    [Min(0)] public float startMetres;
    [Min(0)] public float elapsedAtStart; // Seconds already spent at the initial circuit stop.
    public float PositionMetres => route.StopDistance(stop) + distance;
    public float HalfLength => (coaches.Length - 1) * spacing * .5f + 3.15f;
    [Min(.1f)] public float topSpeed = 6, acceleration = 2, dwell = 8;
    [Min(.1f)] public float spacing = 4.2417f;
    public Coach[] coaches;
    // Platform centres also define the boarding side in the authored scene.
    public Transform firstPlatform, secondPlatform;
    public const float DoorX = .9826f;
    public const float DoorWidth = 1.10f, DoorHeight = 2.04f;
    public Connection[] connections;

    [System.Serializable]
    public class Coach
    {
        public MovingFloor floor;
        public Transform body, frontLeaf, rearLeaf;

        public Transform leftFrontLeaf, leftRearLeaf;

        public void SetDoors(float opening, int side)
        {
            float right = DoorWidth * (.25f + (side > 0 ? .5f * opening : 0));
            float left = DoorWidth * (.25f + (side == -1 || side == Both ? .5f * opening : 0));
            frontLeaf.localPosition = new Vector3(DoorX, DoorHeight * .5f, right);
            rearLeaf.localPosition = new Vector3(DoorX, DoorHeight * .5f, -right);
            leftFrontLeaf.localPosition = new Vector3(-DoorX, DoorHeight * .5f, left);
            leftRearLeaf.localPosition = new Vector3(-DoorX, DoorHeight * .5f, -left);
        }

        public bool Blocked(CharacterController rider, int side, float doorOpening = 0f)
        {
            var center = body.InverseTransformPoint(rider.transform.TransformPoint(rider.center));
            center -= new Vector3(side * DoorX, DoorHeight * .5f, 0f);
            return DoorRetry.TouchesLeaves(rider, center, .018f, DoorHeight * .5f,
                DoorWidth * .5f, DoorWidth * .5f * doorOpening);
        }
    }
    [System.Serializable]
    public class Connection
    {
        public MovingFloor deck;
        public Transform passage, leftWall, rightWall;

        // The overlapping deck stays rigid. The two pleated sides extend
        // independently as the inside of a curve closes up.
        public void Align(Transform leading, Transform trailing)
        {
            Vector3 a = leading.TransformPoint(0, 0, -1.9f);
            Vector3 b = trailing.TransformPoint(0, 0, 1.9f);
            passage.SetPositionAndRotation((a + b) * .5f, Quaternion.LookRotation(a - b));
            Span(leftWall, leading, trailing, -.8376f);
            Span(rightWall, leading, trailing, .8376f);
        }

        static void Span(Transform wall, Transform leading, Transform trailing, float x)
        {
            Vector3 a = leading.TransformPoint(x, 1.04f, -1.887f);
            Vector3 b = trailing.TransformPoint(x, 1.04f, 1.887f);
            wall.SetPositionAndRotation((a + b) * .5f, Quaternion.LookRotation(a - b));
            wall.localScale = new Vector3(1, wall.localScale.y, Vector3.Distance(a, b));
        }
    }

    const int Both = 2;
    int stop;
    float wait, opening = 1, distance, speed;
    bool travelling;
    DoorRetry doorRetry;
    BoardingDeparture boarding;
    ExpoFirstPersonController explorer;

    void Awake()
    {
        if (!route || (route.IsCircuit && (route.stops == null || route.StopCount < 2)))
        {
            enabled = false;
            return;
        }
        if (passenger) explorer = passenger.GetComponent<ExpoFirstPersonController>();
        ResetService();
        foreach (var coach in coaches)
            MovingFloor.TrackExterior(coach.body, coach.floor);
        for (int i = 0; i < connections.Length; i++)
            connections[i].deck.Connect(coaches[i].floor, coaches[i + 1].floor);
    }

    // Also used to save the edit-mode poses of the individual prefab instances.
    public void ResetService()
    {
        stop = 0;
        distance = speed = 0;
        travelling = false;
        doorRetry = default;
        boarding = default;
        opening = 1;
        wait = dwell;
        if (!route.IsCircuit) return;
        wait = Mathf.Max(0, dwell - elapsedAtStart);
        float start = Mathf.Repeat(startMetres, route.Length);
        while (stop + 1 < route.StopCount && route.StopDistance(stop + 1) <= start)
            stop++;
        distance = start - route.StopDistance(stop);
        if (distance > .001f)
        {
            travelling = true;
            opening = 0;
            speed = Mathf.Min(topSpeed, Mathf.Sqrt(2 * acceleration * (LegLength() - distance)));
        }
        Place(PositionMetres);
        int side = travelling ? 0 : BoardingSide();
        foreach (var coach in coaches) coach.SetDoors(opening, side);
    }

    float LegLength()
    {
        int next = (stop + 1) % route.StopCount;
        float leg = route.StopDistance(next) - route.StopDistance(stop);
        return next == 0 ? leg + route.Length : leg;
    }

    void OnEnable()
    {
        if (route && route.IsCircuit) route.Register(this);
    }

    void OnDisable()
    {
        if (route) route.Unregister(this);
    }

    void Update()
    {
        if (!route.IsCircuit) Advance(Time.deltaTime);
    }

    int BoardingSide()
    {
        if (route.IsCircuit)
        {
            var current = route.stops[stop];
            if (current.leftPlatform && current.rightPlatform) return Both;
            return current.leftPlatform ? -1 : current.rightPlatform ? 1 : 0;
        }
        Transform platform = stop == 1 ? secondPlatform : firstPlatform;
        if (!platform) return 0;
        Transform middle = coaches[coaches.Length / 2].body;
        return Vector3.Dot(platform.position - middle.position, middle.right) > 0 ? 1 : -1;
    }

    bool DoorBlocked(int side, float doorOpening)
    {
        if (!passenger || !passenger.enabled) return false;
        foreach (var coach in coaches)
            if (side == Both
                ? coach.Blocked(passenger, -1, doorOpening) || coach.Blocked(passenger, 1, doorOpening)
                : coach.Blocked(passenger, side, doorOpening)) return true;
        return false;
    }

    public void Place(float position)
    {
        float middle = (coaches.Length - 1) * .5f;
        for (int i = 0; i < coaches.Length; i++)
        {
            Pose pose = route.Sample(position + (middle - i) * spacing);
            coaches[i].body.SetPositionAndRotation(pose.position, pose.rotation);
            if (i > 0) connections[i - 1].Align(coaches[i - 1].body, coaches[i].body);
        }
    }

    public void Advance(float dt)
    {
        Step(dt, float.PositiveInfinity);
        Physics.SyncTransforms();
    }

    internal void Step(float dt, float freeTrack)
    {
        if (!travelling)
        {
            int side = BoardingSide();
            if (wait > 0 && side != 0 && explorer && passenger.enabled && passenger.isGrounded)
            {
                var floor = explorer.GroundedMovingFloor;
                bool inside = false;
                foreach (var coach in coaches)
                    inside |= floor && floor == coach.floor;
                foreach (var connection in connections)
                    inside |= floor && floor == connection.deck;
                if (boarding.Advance(!inside, inside && opening == 1f && !DoorBlocked(side, 0f), dt))
                    wait = 0f;
            }
            else
            {
                boarding.Advance(false, false, dt);
            }
            opening = doorRetry.Advance(opening, wait > 0, dt, 1f,
                next => side != 0 && DoorBlocked(side, next));
            if (opening == 1) wait -= dt;
            foreach (var coach in coaches) coach.SetDoors(opening, side);
            travelling = opening == 0;
        }
        else
        {
            int next = (stop + 1) % route.StopCount;
            float leg = LegLength();
            float remaining = Mathf.Min(leg - distance, freeTrack);
            float target = Mathf.Min(topSpeed, Mathf.Sqrt(2 * acceleration * remaining));
            float travelTime = dt * TransportationSettings.SpeedMultiplier;
            speed = Mathf.MoveTowards(speed, target, acceleration * travelTime);
            distance += Mathf.Min(speed * travelTime, freeTrack);
            if (distance >= leg)
            {
                stop = next;
                travelling = false;
                distance = speed = 0;
                wait = dwell;
                boarding = default;
            }
            Place(route.StopDistance(stop) + distance);
        }
    }
}
