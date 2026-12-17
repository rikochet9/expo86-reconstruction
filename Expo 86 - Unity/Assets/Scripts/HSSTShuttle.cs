using UnityEngine;

[DefaultExecutionOrder(-100)]
[DisallowMultipleComponent]
public sealed class HSSTShuttle : MonoBehaviour
{
    [SerializeField] Transform car;
    internal Transform MovingShadowRoot => car;
    [SerializeField] Transform leftDoor;
    [SerializeField] Transform rightDoor;
    [SerializeField] BoxCollider closedDoor;
    [SerializeField] GameObject threshold;
    [SerializeField] Vector3[] guideway;
    [SerializeField] int stationSample;

    internal const float TopSpeed = 40f / 3.6f;
    const float Acceleration = 3.6f;
    const float StationDwell = 12f;
    const float ReversalSeconds = .75f;
    const float DoorSeconds = .8f;
    const float EndInset = 7.15f;
    const float SupportSpan = 4.75f;
    const float DoorCentre = -2.62f;
    const float DoorWidth = 1.16f;
    const float DoorHeight = 1.97f;
    const float DoorSill = .56f;
    const float DoorSide = -1.43f;

    enum Phase { Boarding, Closing, West, East, Return, Unloading }

    ExpoFirstPersonController explorer;
    CharacterController passenger;
    MovingFloor floor;
    float[] distances;
    float stationDistance;
    float distance;
    float speed;
    float wait;
    float opening = 1f;
    Phase phase;
    DoorRetry doorRetry;
    BoardingDeparture boarding;

    void Awake()
    {
        if (!car || !leftDoor || !rightDoor || !closedDoor || !threshold ||
            !car.TryGetComponent(out floor) || guideway == null ||
            stationSample < 1 || stationSample >= guideway.Length - 1)
        {
            enabled = false;
            return;
        }

        distances = new float[guideway.Length];
        for (int i = 1; i < guideway.Length; i++)
            distances[i] = distances[i - 1] + Vector3.Distance(guideway[i - 1], guideway[i]);
        stationDistance = distances[stationSample];
        if (stationDistance <= EndInset || distances[distances.Length - 1] - stationDistance <= EndInset)
        {
            distances = null;
            enabled = false;
            return;
        }

        explorer = FindAnyObjectByType<ExpoFirstPersonController>();
        if (explorer) passenger = explorer.GetComponent<CharacterController>();
        Park();
    }

    void Update() => Advance(Time.deltaTime);

    public void Advance(float seconds)
    {
        if (seconds <= 0f || distances == null) return;

        if (phase == Phase.Boarding)
        {
            wait -= seconds;
            bool settled = PassengerInside() && explorer && explorer.GroundedMovingFloor == floor &&
                !DoorwayBlocked(0f);
            if (boarding.Advance(!PassengerInCar(), settled, seconds) || wait <= 0f)
                phase = Phase.Closing;
        }
        else if (phase == Phase.Closing)
        {
            SetDoor(doorRetry.Advance(opening, false, seconds, DoorSeconds, DoorwayBlocked));
            if (opening == 0f)
            {
                wait = 0f;
                phase = Phase.West;
            }
        }
        else if (phase == Phase.Unloading)
        {
            SetDoor(Mathf.MoveTowards(opening, 1f, seconds / DoorSeconds));
            if (opening == 1f) BeginBoarding();
        }
        else
        {
            AdvanceLeg(seconds);
        }
    }

    void AdvanceLeg(float seconds)
    {
        if (wait > 0f)
        {
            wait = Mathf.Max(0f, wait - seconds);
            return;
        }

        float target = phase == Phase.West ? EndInset :
            phase == Phase.East ? distances[distances.Length - 1] - EndInset : stationDistance;
        float remaining = Mathf.Abs(target - distance);
        float desired = Mathf.Min(TopSpeed, Mathf.Sqrt(2f * Acceleration * remaining));
        float travelTime = seconds * TransportationSettings.SpeedMultiplier;
        speed = Mathf.MoveTowards(speed, desired, Acceleration * travelTime);
        distance = Mathf.MoveTowards(distance, target, speed * travelTime);
        Place(distance);
        if (distance != target) return;

        speed = 0f;
        if (phase == Phase.Return)
        {
            phase = Phase.Unloading;
        }
        else
        {
            phase = phase == Phase.West ? Phase.East : Phase.Return;
            wait = ReversalSeconds;
        }
    }

    Vector3 Point(float metres)
    {
        int low = 0, high = distances.Length - 1;
        while (high - low > 1)
        {
            int middle = (low + high) / 2;
            if (distances[middle] <= metres) low = middle;
            else high = middle;
        }
        return Vector3.Lerp(guideway[low], guideway[high],
            Mathf.InverseLerp(distances[low], distances[high], metres));
    }

    void Place(float metres)
    {
        Vector3 first = Point(metres - SupportSpan);
        Vector3 last = Point(metres + SupportSpan);
        Vector3 direction = last - first;
        float yaw = Mathf.Atan2(-direction.z, direction.x) * Mathf.Rad2Deg;
        car.SetLocalPositionAndRotation((first + last) * .5f, Quaternion.Euler(0f, yaw, 0f));
    }

    Vector3 PassengerCentre() => car.InverseTransformPoint(passenger.transform.TransformPoint(passenger.center));

    bool PassengerInside()
    {
        if (!PassengerInCar()) return false;
        Vector3 centre = PassengerCentre();
        return Mathf.Abs(centre.x) < 4f && Mathf.Abs(centre.z) < .96f;
    }

    bool PassengerInCar()
    {
        if (!passenger || !passenger.enabled) return false;
        Vector3 centre = PassengerCentre();
        return Mathf.Abs(centre.x) < 4.7f && centre.y > DoorSill && centre.y < 2.74f &&
            Mathf.Abs(centre.z) < 1.8f;
    }

    bool DoorwayBlocked(float nextOpening)
    {
        if (!passenger || !passenger.enabled) return false;
        Vector3 c = PassengerCentre();
        return DoorRetry.TouchesLeaves(passenger,
            new Vector3(c.z - DoorSide, c.y - DoorSill - DoorHeight * .5f, c.x - DoorCentre),
            .06f, DoorHeight * .5f, DoorWidth * .5f, nextOpening * .64f);
    }

    void SetDoor(float amount)
    {
        opening = amount;
        float travel = DoorWidth * .25f + Mathf.SmoothStep(0f, .64f, amount);
        leftDoor.localPosition = new Vector3(DoorCentre - travel, DoorSill + DoorHeight * .5f, DoorSide);
        rightDoor.localPosition = new Vector3(DoorCentre + travel, DoorSill + DoorHeight * .5f, DoorSide);
        leftDoor.gameObject.SetActive(amount < 1f);
        rightDoor.gameObject.SetActive(amount < 1f);
        if (amount == 0f) closedDoor.enabled = true;
        else if (amount == 1f) closedDoor.enabled = false;
        threshold.SetActive(!closedDoor.enabled);
    }

    void BeginBoarding()
    {
        phase = Phase.Boarding;
        wait = StationDwell;
        boarding = default;
    }

    void Park()
    {
        speed = 0f;
        distance = stationDistance;
        BeginBoarding();
        doorRetry = default;
        Place(distance);
        SetDoor(1f);
    }

    void OnDisable()
    {
        if (distances == null || !car || !car.gameObject.activeInHierarchy) return;
        bool carry = phase != Phase.Boarding && PassengerInCar() && explorer && floor;
        Vector3 localPosition = carry ? car.InverseTransformPoint(explorer.transform.position) : default;
        Quaternion localRotation = carry ? Quaternion.Inverse(car.rotation) * explorer.transform.rotation : default;
        Park();
        if (carry)
            explorer.TransferToFloor(floor, car.TransformPoint(localPosition), (car.rotation * localRotation).eulerAngles.y);
    }
}
