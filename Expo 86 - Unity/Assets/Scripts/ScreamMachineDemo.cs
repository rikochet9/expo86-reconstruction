using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class ScreamMachineDemo : MonoBehaviour
{
    [SerializeField] Transform[] cars;
    internal Transform[] MovingShadowRoots => cars;
    [SerializeField] Vector3[] track;
    [SerializeField] float[] distances;
    [SerializeField] float[] travelTimes;
    [SerializeField] float[] speeds;

    [SerializeField] Transform passengerSeat;
    [SerializeField] Transform passengerLanding;

    internal static readonly System.Collections.Generic.HashSet<ScreamMachineDemo> ActiveRides = new();
    internal Transform PassengerSeat => passengerSeat;
    internal Transform PassengerLanding => passengerLanding;
    internal bool BoardingOpen { get; private set; }

    void OnEnable() => ActiveRides.Add(this);

    void OnDisable()
    {
        ActiveRides.Remove(this);
        BoardingOpen = false;
    }

    const float StationPause = 8f;
    const float CarSpacing = 2.15f;
    const float RailOffset = .42f;

    void Update() => ApplyPose(Time.timeSinceLevelLoad);

    internal void ApplyPose(float seconds)
    {
        BoardingOpen = false;
        if (cars == null || track == null || track.Length < 3 ||
            distances == null || travelTimes == null ||
            distances.Length != track.Length || travelTimes.Length != track.Length ||
            speeds == null || speeds.Length != track.Length)
            return;

        float lapTime = travelTimes[travelTimes.Length - 1];
        float phase = Mathf.Repeat(seconds, lapTime + StationPause);
        BoardingOpen = phase < StationPause && passengerSeat && passengerLanding;
        float time = Mathf.Max(0, phase - StationPause);
        int segment = SegmentAt(travelTimes, time);
        float duration = travelTimes[segment + 1] - travelTimes[segment];
        float elapsed = time - travelTimes[segment];
        float acceleration = (speeds[segment + 1] - speeds[segment]) / duration;
        float distance = Mathf.Min(distances[segment + 1],
            distances[segment] + elapsed * (speeds[segment] + .5f * acceleration * elapsed));

        for (int i = 0; i < cars.Length; i++)
            if (cars[i])
                SetCarPose(cars[i], distance - i * CarSpacing);
    }

    void SetCarPose(Transform car, float distance)
    {
        Vector3 forward = PositionAt(distance + .7f) - PositionAt(distance - .7f);
        if (forward.sqrMagnitude < .0001f)
            return;

        Vector3 crossTrack = Quaternion.Euler(0, 42, 0) * Vector3.forward;
        Vector3 up = Vector3.Cross(forward, crossTrack);
        if ((Quaternion.Euler(0, -42, 0) * PositionAt(distance)).z > -9.9f)
            up = Vector3.up;
        else if (up.normalized.y > .95f || up.sqrMagnitude < .02f)
            up = Vector3.up;
        Quaternion rotation = Quaternion.LookRotation(forward, up);
        car.SetLocalPositionAndRotation(PositionAt(distance) + rotation * Vector3.up * RailOffset, rotation);
    }

    Vector3 PositionAt(float distance)
    {
        float wrapped = Mathf.Repeat(distance, distances[distances.Length - 1]);
        int index = SegmentAt(distances, wrapped);
        return Vector3.Lerp(track[index], track[index + 1],
            Mathf.InverseLerp(distances[index], distances[index + 1], wrapped));
    }

    static int SegmentAt(float[] values, float value)
    {
        int index = Array.BinarySearch(values, value);
        return Mathf.Clamp(index >= 0 ? index : ~index - 1, 0, values.Length - 2);
    }
}

