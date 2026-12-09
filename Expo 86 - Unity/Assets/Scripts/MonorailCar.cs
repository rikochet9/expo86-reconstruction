using UnityEngine;

[DefaultExecutionOrder(-100)]
public sealed class MonorailCar : MonoBehaviour
{
    public MonorailLoop route;
    public CharacterController passenger;
    [Min(.1f)] public float topSpeed = 6, acceleration = 2, dwell = 8;
    [Min(.1f)] public float spacing = 4.6f;
    public Coach[] coaches;
    public Connection[] connections;

    [System.Serializable]
    public class Coach
    {
        public MovingFloor floor;
        public Transform body, frontLeaf, rearLeaf;

        public void SetDoors(float opening)
        {
            float z = .4f + .8f * opening;
            frontLeaf.localPosition = new Vector3(1.54f, 1.2f, z);
            rearLeaf.localPosition = new Vector3(1.54f, 1.2f, -z);
        }

        public bool Blocked(CharacterController rider)
        {
            Vector3 center = body.InverseTransformPoint(rider.bounds.center);
            return Mathf.Abs(center.x - 1.54f) < .24f + rider.radius &&
                   Mathf.Abs(center.z) < .84f + rider.radius &&
                   Mathf.Abs(center.y - 1.2f) < 1.2f + rider.bounds.extents.y;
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
            Span(leftWall, leading, trailing, -1.395f);
            Span(rightWall, leading, trailing, 1.395f);
        }

        static void Span(Transform wall, Transform leading, Transform trailing, float x)
        {
            Vector3 a = leading.TransformPoint(x, 1.29f, -1.887f);
            Vector3 b = trailing.TransformPoint(x, 1.29f, 1.887f);
            wall.SetPositionAndRotation((a + b) * .5f, Quaternion.LookRotation(a - b));
            wall.localScale = new Vector3(1, 1, Vector3.Distance(a, b));
        }
    }

    float wait, opening = 1, distance, speed;
    bool travelling, opposite;

    void Awake()
    {
        wait = dwell;
        for (int i = 0; i < connections.Length; i++)
            connections[i].deck.Connect(coaches[i].floor, coaches[i + 1].floor);
    }

    void Update() => Advance(Time.deltaTime);

    bool DoorBlocked()
    {
        if (!passenger || !passenger.enabled) return false;
        foreach (var coach in coaches)
            if (coach.Blocked(passenger)) return true;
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
        if (!travelling)
        {
            if (wait <= 0 && DoorBlocked()) wait = 2;
            opening = Mathf.MoveTowards(opening, wait > 0 ? 1 : 0, dt);
            if (opening == 1) wait -= dt;
            foreach (var coach in coaches) coach.SetDoors(opening);
            travelling = opening == 0;
        }
        else
        {
            float remaining = route.Leg - distance;
            float target = Mathf.Min(topSpeed, Mathf.Sqrt(2 * acceleration * remaining));
            speed = Mathf.MoveTowards(speed, target, acceleration * dt);
            distance += speed * dt;
            if (distance >= route.Leg)
            {
                opposite = !opposite;
                travelling = false;
                distance = speed = 0;
                wait = dwell;
            }
            Place(distance + (opposite ? route.Leg : 0));
        }
        Physics.SyncTransforms();
    }
}
