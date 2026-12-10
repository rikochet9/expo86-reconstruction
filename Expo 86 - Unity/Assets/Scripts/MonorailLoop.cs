using System.Collections.Generic;
using UnityEngine;

// The test oval uses two equal legs. The waterfront stores ordered beam samples in route space.
[DefaultExecutionOrder(-90)]
public sealed class MonorailLoop : MonoBehaviour
{
    [Min(1)] public float radius = 12;
    [Min(1)] public float halfStraight = 20;
    public float Leg => 2 * halfStraight + Mathf.PI * radius;

    [System.Serializable]
    public struct Stop
    {
        public float distance;
        public Transform leftPlatform, rightPlatform;
    }

    public Vector3[] circuit;
    public Stop[] stops;
    float[] lengths;

    public bool IsCircuit => circuit != null && circuit.Length >= 3;
    public int StopCount => IsCircuit ? stops.Length : 2;
    public float StopDistance(int index) => IsCircuit ? stops[index].distance : index * Leg;
    public float Length
    {
        get
        {
            if (!IsCircuit) return 2 * Leg;
            if (lengths == null) Measure();
            return lengths[circuit.Length];
        }
    }

    readonly List<MonorailCar> trains = new List<MonorailCar>();
    const float BufferMetres = 12f;

    internal void Register(MonorailCar train)
    {
        if (!trains.Contains(train)) trains.Add(train);
    }

    internal void Unregister(MonorailCar train) => trains.Remove(train);

    void Update()
    {
        if (IsCircuit) AdvanceFleet(Time.deltaTime);
    }

    public void AdvanceFleet(float dt)
    {
        if (dt <= 0 || trains.Count == 0) return;
        // Measure forward on the closed route, including across the East Gate seam.
        // Adjacent beams can be close in world space while far apart along the circuit.
        float length = Length;
        foreach (var train in trains)
        {
            float available = float.PositiveInfinity;
            foreach (var other in trains)
            {
                if (other == train) continue;
                float ahead = Mathf.Repeat(other.PositionMetres - train.PositionMetres, length);
                available = Mathf.Min(available, ahead - train.HalfLength - other.HalfLength - BufferMetres);
            }
            train.Step(dt, Mathf.Max(0, available));
        }
        Physics.SyncTransforms();
    }

    void OnValidate() => lengths = null;

    void Measure()
    {
        lengths = new float[circuit.Length + 1];
        double total = 0;
        for (int i = 0; i < circuit.Length; i++)
        {
            total += Vector3.Distance(circuit[i], circuit[(i + 1) % circuit.Length]);
            lengths[i + 1] = (float)total;
        }
    }

    Vector3 Point(float distance)
    {
        float d = Mathf.Repeat(distance, Length);
        int a = 0, b = circuit.Length;
        while (b - a > 1)
        {
            int mid = (a + b) / 2;
            if (lengths[mid] <= d) a = mid;
            else b = mid;
        }
        return Vector3.Lerp(circuit[a], circuit[b % circuit.Length],
            Mathf.InverseLerp(lengths[a], lengths[b], d));
    }

    public Pose Sample(float distance)
    {
        if (IsCircuit)
        {
            // A coach spans several short beam segments. Use its chord to smooth the heading.
            Vector3 heading = Point(distance + 1.9f) - Point(distance - 1.9f);
            return new Pose(transform.TransformPoint(Point(distance)),
                transform.rotation * Quaternion.LookRotation(heading));
        }

        float d = Mathf.Repeat(distance, 2 * Leg);
        bool opposite = d >= Leg;
        if (opposite) d -= Leg;
        float angle = Mathf.Clamp((d - halfStraight) / radius, 0, Mathf.PI);
        Vector3 point = new Vector3(radius * Mathf.Cos(angle), 0,
            Mathf.Min(d, halfStraight) + radius * Mathf.Sin(angle)
            - Mathf.Max(0, d - Leg + halfStraight));
        return new Pose(transform.TransformPoint(opposite ? -point : point),
            transform.rotation * Quaternion.Euler(0, (opposite ? 180 : 0) - angle * Mathf.Rad2Deg, 0));
    }
}
