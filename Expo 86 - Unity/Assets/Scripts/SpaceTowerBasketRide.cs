using UnityEngine;

[DisallowMultipleComponent]
public sealed class SpaceTowerBasketRide : YellowSeatedRide
{
    [SerializeField] SpaceTowerMotion tower;
    [SerializeField] int line;
    [SerializeField] Transform passengerSeat;
    [SerializeField] Transform passengerLanding;

    const float BoardingReach = 3.7f;
    const float PlatformHeightTolerance = .28f;

    internal override Transform PassengerSeat =>
        tower && tower.HasLine(line, transform) ? passengerSeat : null;

    internal override Transform PassengerLanding => passengerLanding;

    internal override bool BoardingOpen =>
        PassengerSeat && passengerLanding && tower.IsDocked(line);

    internal override bool CanBoardFrom(Vector3 position, Vector3 landing)
    {
        Vector3 offset = position - landing;
        return Mathf.Abs(offset.y) <= PlatformHeightTolerance &&
            offset.x * offset.x + offset.z * offset.z <= BoardingReach * BoardingReach;
    }
}
