using UnityEngine;

[DefaultExecutionOrder(-10)]
[DisallowMultipleComponent]
public sealed class StarshipMotion : MonoBehaviour
{
    [SerializeField] Transform gondolaPivot;

    [SerializeField] Transform passengerSeat;
    [SerializeField] Transform passengerLanding;

    internal Transform PassengerSeat => passengerSeat;
    internal Transform PassengerLanding => passengerLanding;
    internal bool BoardingOpen { get; private set; }

    const float CycleSeconds = 46f;

    void Update()
    {
        ApplyPose(Time.timeSinceLevelLoad);
    }

    internal void ApplyPose(float seconds)
    {
        BoardingOpen = gondolaPivot && passengerSeat && passengerLanding && IsParked(seconds);
        if (gondolaPivot)
            gondolaPivot.localRotation = RotationAt(seconds);
    }

    static bool IsParked(float seconds)
    {
        float time = Mathf.Repeat(seconds, CycleSeconds);
        return time < 5f || time >= 41f;
    }

    public static Quaternion RotationAt(float seconds)
    {
        float time = Mathf.Repeat(seconds, CycleSeconds);
        if (IsParked(seconds))
            return Quaternion.identity;

        float angle;
        if (time < 20f)
        {
            float progress = (time - 5f) / 15f;
            angle = 73f * Mathf.Sin(4.5f * Mathf.PI * progress) *
                    Mathf.SmoothStep(0f, 1f, progress);
        }
        else if (time < 32f)
        {
            float progress = (time - 20f) / 12f;
            angle = Mathf.SmoothStep(73f, 360f, progress);
        }
        else
        {
            float progress = (time - 32f) / 9f;
            angle = 30f * Mathf.Sin(4f * Mathf.PI * progress) * (1f - progress);
        }
        return Quaternion.AngleAxis(angle, Vector3.forward);
    }
}
