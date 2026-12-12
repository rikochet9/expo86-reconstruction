using System;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class CaribooLogChuteRoute : MonoBehaviour
{
    [Serializable]
    struct Sample
    {
        public Vector3 position;
        public float distance;
        public float seconds;
    }

    [SerializeField] Sample[] samples;
    [SerializeField] Transform stationCenter;
    [SerializeField] Collider stationFloor;
    [SerializeField, Min(0f)] float stationDeckRadius;
    [SerializeField, Min(0f)] float stationEntryDistance;
    [SerializeField, Min(0f)] float stationExitDistance;
    [SerializeField, Min(0f)] float stationDwell = 12f;

    const float HullSupportSpan = 1.4f;
    const float FlumeClearance = .07f;
    const float LandingInset = .7f;
    const float BoardingHeightTolerance = .55f;

    internal bool IsOnStationDeck(Vector3 position, Vector3 standingLanding)
    {
        if (!stationCenter) return false;
        Vector3 offset = stationCenter.InverseTransformPoint(position);
        return Mathf.Abs(position.y - standingLanding.y) <= BoardingHeightTolerance &&
            offset.x * offset.x + offset.z * offset.z <= stationDeckRadius * stationDeckRadius;
    }

    internal bool TryGetStationLanding(Vector3 boatPosition, float distance, out Pose landing)
    {
        landing = default;
        if (!stationCenter || !stationFloor || stationEntryDistance <= stationExitDistance ||
            (distance < stationEntryDistance && distance > stationExitDistance))
            return false;

        Vector3 outward = Vector3.ProjectOnPlane(boatPosition - stationCenter.position, stationCenter.up).normalized;
        Vector3 point = stationCenter.position + outward * (stationDeckRadius - LandingInset);
        if (!stationFloor.Raycast(new Ray(point + stationCenter.up * .25f, -stationCenter.up), out var floor, .5f))
            return false;

        landing = new Pose(floor.point, Quaternion.LookRotation(-outward, stationCenter.up));
        return true;
    }

    internal bool TryPose(float elapsedSeconds, out Pose pose, out float distance)
    {
        pose = default;
        distance = 0f;
        if (!isActiveAndEnabled || samples == null || samples.Length < 3)
            return false;

        var end = samples[samples.Length - 1];
        if (end.seconds <= 0f || end.distance <= 0f)
            return false;

        float phase = Mathf.Repeat(elapsedSeconds, end.seconds + stationDwell);
        if (phase >= stationDwell) distance = DistanceAtTime(phase - stationDwell);
        Vector3 channel = PositionAtDistance(distance, end.distance);
        Vector3 aft = PositionAtDistance(distance - HullSupportSpan, end.distance);
        Vector3 bow = PositionAtDistance(distance + HullSupportSpan, end.distance);
        Vector3 hull = (bow + aft) * .5f;
        hull.y = Mathf.Max(hull.y, channel.y) + FlumeClearance;
        pose = new Pose(hull, Quaternion.LookRotation(bow - aft, Vector3.up));
        return true;
    }

    float DistanceAtTime(float seconds)
    {
        int segment = FindSegment(seconds, true);
        Sample a = samples[segment];
        Sample b = samples[segment + 1];
        return Mathf.Lerp(a.distance, b.distance, Mathf.InverseLerp(a.seconds, b.seconds, seconds));
    }

    Vector3 PositionAtDistance(float distance, float length)
    {
        float wrapped = Mathf.Repeat(distance, length);
        int segment = FindSegment(wrapped, false);
        Sample a = samples[segment];
        Sample b = samples[segment + 1];
        return Vector3.Lerp(a.position, b.position, Mathf.InverseLerp(a.distance, b.distance, wrapped));
    }

    int FindSegment(float value, bool useSeconds)
    {
        int low = 0;
        int high = samples.Length - 1;
        while (high - low > 1)
        {
            int middle = (low + high) / 2;
            float split = useSeconds ? samples[middle].seconds : samples[middle].distance;
            if (split <= value)
                low = middle;
            else
                high = middle;
        }
        return low;
    }

    void OnDrawGizmosSelected()
    {
        if (samples == null)
            return;

        Gizmos.color = Color.cyan;
        for (int i = 1; i < samples.Length; i++)
            Gizmos.DrawLine(transform.TransformPoint(samples[i - 1].position),
                transform.TransformPoint(samples[i].position));
    }
}
