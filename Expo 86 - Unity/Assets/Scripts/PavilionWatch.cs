using UnityEngine;

public sealed class PavilionWatch : MonoBehaviour
{
    public Transform hour, minute, second;
    [Range(0, 11)] public int startHour = 4;
    [Range(0, 59)] public int startMinute = 30;

    void Update()
    {
        double seconds = startHour * 3600 + startMinute * 60 + Time.timeSinceLevelLoadAsDouble;
        Rotate(hour, seconds, 43200);
        Rotate(minute, seconds, 3600);
        Rotate(second, seconds, 60);
    }

    static void Rotate(Transform hand, double seconds, int period)
    {
        if (hand) hand.localRotation = Quaternion.Euler(0, 0, (float)(-360 * (seconds % period) / period));
    }
}
