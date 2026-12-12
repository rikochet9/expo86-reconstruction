using UnityEngine;

[DefaultExecutionOrder(-10)]
[DisallowMultipleComponent]
public sealed class CaribooLogChuteMotion : YellowSeatedRide
{
    [SerializeField] CaribooLogChuteRoute route;
    [SerializeField] Transform passengerSeat;
    [SerializeField] Transform passengerLanding;
    [SerializeField, Min(0f)] float departureOffset;

    internal override Transform PassengerSeat => route && route.isActiveAndEnabled ? passengerSeat : null;
    internal override Transform PassengerLanding => passengerLanding;
    internal override bool BoardingOpen => alongsideDeck && PassengerSeat && passengerLanding;

    bool alongsideDeck;

    internal override bool CanBoardFrom(Vector3 position, Vector3 landing) =>
        route && base.CanBoardFrom(position, landing) && route.IsOnStationDeck(position, landing);

    void Update() => ApplyPose(Time.timeSinceLevelLoad);

    internal void ApplyPose(float elapsedSeconds)
    {
        alongsideDeck = false;
        if (!route || !route.TryPose(elapsedSeconds + departureOffset, out var pose, out var distance))
            return;

        transform.SetLocalPositionAndRotation(pose.position, pose.rotation);
        if (passengerLanding && route.TryGetStationLanding(transform.position, distance, out var landing))
        {
            passengerLanding.SetPositionAndRotation(landing.position, landing.rotation);
            alongsideDeck = true;
        }
    }
}
