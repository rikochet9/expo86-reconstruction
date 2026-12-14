using System;
using UnityEngine;

// The service decides when to request an open door and how its leaves move.
internal struct DoorRetry
{
    private const float RetryDelay = 2f;
    private float retryRemaining;

    internal float Advance(float opening, bool openRequested, float seconds,
        float travelSeconds, Func<float, bool> closingObstructed)
    {
        bool reopening = retryRemaining > 0f;
        float next = Mathf.MoveTowards(opening, openRequested || reopening ? 1f : 0f,
            seconds / travelSeconds);
        if (reopening && opening == 1f)
            retryRemaining = Mathf.Max(0f, retryRemaining - seconds);

        if (next < opening && closingObstructed(next))
        {
            retryRemaining = RetryDelay;
            return opening;
        }
        return next;
    }

    internal static bool TouchesLeaves(CharacterController rider, Vector3 relativeCenter,
        float halfThickness, float halfHeight, float leafWidth, float halfGap)
    {
        const float clearance = .02f;
        float radius = rider.radius;
        float stem = Mathf.Max(0f, rider.height * .5f - radius);
        float x = Mathf.Max(0f, Mathf.Abs(relativeCenter.x) - halfThickness);
        float y = Mathf.Max(0f, Mathf.Abs(relativeCenter.y) - halfHeight - stem);
        float z = Mathf.Abs(relativeCenter.z);
        z = Mathf.Max(0f, Mathf.Max(halfGap - z, z - halfGap - leafWidth));
        float reach = radius + clearance;
        return x * x + y * y + z * z <= reach * reach;
    }
}

// Each stop must see the passenger outside before a settled boarding can shorten it.
internal struct BoardingDeparture
{
    private const float SettleSeconds = .35f;
    private bool sawPassengerOutside;
    private float settledSeconds;

    internal bool Advance(bool outside, bool settledInside, float seconds)
    {
        sawPassengerOutside |= outside;
        settledSeconds = settledInside && sawPassengerOutside ? settledSeconds + seconds : 0f;
        return settledSeconds >= SettleSeconds;
    }
}
