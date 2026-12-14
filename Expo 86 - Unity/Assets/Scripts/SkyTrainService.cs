using UnityEngine;

[DefaultExecutionOrder(-105)]
public sealed class SkyTrainService : MonoBehaviour
{
    [System.Serializable]
    public class Track
    {
        public Vector3[] points;
        public float[] metres;
        public float stadium, main;
        public float End => metres[metres.Length - 1] - 15;
        public Vector3 At(float d)
        {
            int i = System.Array.BinarySearch(metres, d);
            if (i >= 0) return points[i];
            i = Mathf.Clamp(~i, 1, points.Length - 1);
            return Vector3.Lerp(points[i-1], points[i], Mathf.InverseLerp(metres[i-1], metres[i], d));
        }
    }

    public Track east, west;
    public Transform[] cars;
    public bool startsEast;
    public bool stadiumShuttle;
    [Min(0)] public float initialInterstationOffset;
    [Min(1)] public float cruise = 12, dwell = 12;
    [Min(.1f)] public float acceleration = 1.15f;
    bool outbound;
    float position, speed, wait, opening, fade, turnaround;
    int target;
    DoorRetry doorRetry;
    BoardingDeparture boarding;
    ExpoFirstPersonController explorer;
    CharacterController rider;
    Track Line => outbound ? east : west;
    const float TrainSeparation = 32f;
    static readonly System.Collections.Generic.List<SkyTrainService> regularFleet = new();
    float Goal => target == 0 ? Line.stadium : target == 1 ? Line.main : stadiumShuttle ? 7 : outbound ? Line.End : 15;
    bool OpensLeft => !stadiumShuttle && outbound;

    struct Door
    {
        public Transform leaf;
        public Vector3 closed;
        public bool left;
        public float travel;
    }
    readonly System.Collections.Generic.List<Door> doors = new();

    MovingFloor[] passengerFloors;

    void Awake()
    {
        explorer = FindFirstObjectByType<ExpoFirstPersonController>();
        if (explorer) rider = explorer.GetComponent<CharacterController>();
        passengerFloors = new MovingFloor[cars.Length];
        for (int i = 0; i < cars.Length; i++)
        {
            var car = cars[i];
            passengerFloors[i] = car.GetComponentInChildren<MovingFloor>(true);
            if (passengerFloors[i]) MovingFloor.TrackExterior(car, passengerFloors[i]);
            foreach (Transform leaf in car)
            {
                string n = leaf.name;
                if (n != "Left+" && n != "Left-" && n != "Right+" && n != "Right-") continue;
                doors.Add(new Door { leaf = leaf, left = n.StartsWith("Left"),
                    closed = leaf.localPosition, travel = n.EndsWith("+") ? .72f : -.72f });
            }
        }
        Preview();
        wait = initialInterstationOffset > 0 ? 0 : dwell;
    }

    void OnEnable()
    {
        if (!stadiumShuttle) regularFleet.Add(this);
    }

    void OnDisable() => regularFleet.Remove(this);

    public void Preview()
    {
        outbound = startsEast;
        target = stadiumShuttle || outbound ? 0 : 1;
        position = Goal;
        if (!stadiumShuttle && initialInterstationOffset > 0)
        {
            target = outbound ? 1 : 0;
            position = Mathf.MoveTowards(position, Goal, initialInterstationOffset);
        }
        Pose();
    }

    void Pose()
    {
        for (int i = 0; i < cars.Length; i++)
        {
            float d = position + (i - (cars.Length - 1) * .5f) * 12.9f;
            Vector3 a = Line.At(d - 4), b = Line.At(d + 4);
            cars[i].SetPositionAndRotation((a+b)*.5f, Quaternion.LookRotation(b-a));
        }
    }

    int RiderCar()
    {
        if (!rider || !rider.enabled) return -1;
        for (int i = 0; i < cars.Length; i++)
        {
            var car = cars[i];
            Vector3 p = car.InverseTransformPoint(rider.transform.TransformPoint(rider.center));
            if (p.y < 0 || p.y > 2.4f) continue;
            if (Mathf.Abs(p.x) < 1.34f && Mathf.Abs(p.z) < 6.2f) return i;
        }
        return -1;
    }

    bool DoorBlocked(float progress)
    {
        if (!rider || !rider.enabled) return false;
        var worldCenter = rider.transform.TransformPoint(rider.center);
        float x = OpensLeft ? -1.303f : 1.303f;
        float halfGap = Mathf.Max(0f, .72f * progress - .03f);
        foreach (var car in cars)
        {
            var center = car.InverseTransformPoint(worldCenter);
            if (DoorRetry.TouchesLeaves(rider, center - new Vector3(x, 1.1f, 3.25f),
                    .12f, 1.12f, .76f, halfGap) ||
                DoorRetry.TouchesLeaves(rider, center - new Vector3(x, 1.1f, -3.25f),
                    .12f, 1.12f, .76f, halfGap))
                return true;
        }
        return false;
    }

    void Update() => Advance(Time.deltaTime);

    public void Advance(float dt)
    {
        if (dt <= 0) return;
        if (turnaround > 0)
        {
            turnaround -= dt;
            if (turnaround > 0) return;
            if (!stadiumShuttle && !EntryClear())
            {
                turnaround = .1f;
                return;
            }
            int departingCar = fade >= 1f ? RiderCar() : -1;
            Vector3 localPosition = default;
            float relativeYaw = 0;
            if (departingCar >= 0)
            {
                var car = cars[departingCar];
                localPosition = car.InverseTransformPoint(rider.transform.position);
                relativeYaw = rider.transform.eulerAngles.y - car.eulerAngles.y;
            }
            if (stadiumShuttle)
            {
                target = 0;
                speed = 0;

            }
            else
            {
                outbound = !outbound;
                position = outbound ? 15 : Line.End;
                target = outbound ? 0 : 1;
            }
            foreach (var car in cars) car.gameObject.SetActive(true);
            Pose();
            if (departingCar >= 0)
            {
                var car = cars[cars.Length - 1 - departingCar];
                localPosition.x = -localPosition.x;
                localPosition.z = -localPosition.z;
                rider.GetComponent<ExpoFirstPersonController>().TransferToFloor(
                    passengerFloors[cars.Length - 1 - departingCar], car.TransformPoint(localPosition),
                    car.eulerAngles.y + relativeYaw + 180f);
            }
            return;
        }
        fade = Mathf.MoveTowards(fade, 0, dt);
        if (wait > 0 || opening > 0)
        {
            if (wait > 0f && explorer && rider.enabled && rider.isGrounded)
            {
                int car = RiderCar();
                bool inside = car >= 0 && passengerFloors[car] &&
                    explorer.GroundedMovingFloor == passengerFloors[car];
                if (boarding.Advance(car < 0, inside && opening == 1f && !DoorBlocked(0f), dt))
                    wait = 0f;
            }
            else
            {
                boarding.Advance(false, false, dt);
            }
            wait -= dt;
            opening = doorRetry.Advance(opening, wait > 0, dt, 1f, DoorBlocked);
            foreach (var door in doors)
                door.leaf.localPosition = door.closed + Vector3.forward *
                    (door.left == OpensLeft ? door.travel * opening : 0);
            if (opening == 0)
            {
                target = stadiumShuttle ? 2 : (outbound ? target == 0 : target == 1) ? 1-target : 2;
            }
            return;
        }
        float remaining = Mathf.Abs(Goal-position);
        float limit = target == 2 ? 10 : Mathf.Min(cruise, Mathf.Sqrt(2*acceleration*remaining));
        float clearance = ForwardClearance();
        limit = Mathf.Min(limit, Mathf.Sqrt(2 * acceleration * clearance));
        float travelTime = dt * TransportationSettings.SpeedMultiplier;
        speed = Mathf.MoveTowards(speed, limit, acceleration * travelTime);
        position = Mathf.MoveTowards(position, Goal, Mathf.Min(speed * travelTime, clearance));
        Pose();
        if (target == 2 && remaining < 15 && RiderCar() >= 0)
            fade = Mathf.Clamp01((15 - Mathf.Abs(Goal-position))/12);
        if (position != Goal) return;
        if (target != 2)
        {
            speed = 0;
            wait = dwell;
            boarding = default;
            return;
        }
        bool aboard = RiderCar() >= 0;
        turnaround = aboard ? .45f : 8;
        if (aboard) fade = 1;
        else foreach (var car in cars) car.gameObject.SetActive(false);
    }

    bool EntryClear()
    {
        float entry = outbound ? west.End : 15;
        foreach (var train in regularFleet)
            if (train.outbound != outbound && train.cars[0].gameObject.activeSelf &&
                Mathf.Abs(train.position - entry) < TrainSeparation)
                return false;
        return true;
    }

    float ForwardClearance()
    {
        float clearance = float.PositiveInfinity;
        if (stadiumShuttle) return clearance;
        foreach (var train in regularFleet)
        {
            if (train == this || train.outbound != outbound || !train.cars[0].gameObject.activeSelf) continue;
            float gap = (train.position - position) * (outbound ? 1 : -1);
            if (gap > 0) clearance = Mathf.Min(clearance, Mathf.Max(0, gap - TrainSeparation));
        }
        return clearance;
    }

    void OnGUI()
    {
        if (fade <= 0) return;
        Color previous = GUI.color;
        GUI.color = new Color(0,0,0,fade);
        GUI.DrawTexture(new Rect(0,0,Screen.width,Screen.height), Texture2D.whiteTexture);
        GUI.color = previous;
    }
}
