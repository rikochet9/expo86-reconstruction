using System.Collections.Generic;
using UnityEngine;

public abstract class YellowSeatedRide : MonoBehaviour
{
    internal static readonly HashSet<YellowSeatedRide> ActiveRides = new();

    internal abstract bool BoardingOpen { get; }
    internal abstract Transform PassengerSeat { get; }
    internal abstract Transform PassengerLanding { get; }

    internal virtual bool CanBoardFrom(Vector3 position, Vector3 landing)
        => (position - landing).sqrMagnitude <= 4f;

    protected virtual void OnEnable() => ActiveRides.Add(this);
    protected virtual void OnDisable() => ActiveRides.Remove(this);
}
