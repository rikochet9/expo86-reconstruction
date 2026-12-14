using UnityEngine;

public sealed class TransportationSettings : ScriptableObject
{
    private const int MaxSpeedMultiplier = 16;
    [SerializeField, Range(1, MaxSpeedMultiplier)] private int defaultSpeedMultiplier = 3;

    private const string PreferenceKey = "TransportationSpeedMultiplier";
    private static int? sessionMultiplier;

    internal static int DefaultSpeedMultiplier
    {
        get
        {
            var settings = Resources.Load<TransportationSettings>("TransportationSettings");
            return NearestStep(settings ? settings.defaultSpeedMultiplier : 3);
        }
    }

    internal static int SpeedMultiplier
    {
        get
        {
            if (sessionMultiplier.HasValue) return sessionMultiplier.Value;

            int value = DefaultSpeedMultiplier;
            if (Application.isPlaying) value = PlayerPrefs.GetInt(PreferenceKey, value);
            value = NearestStep(value);
            if (Application.isPlaying) sessionMultiplier = value;
            return value;
        }
    }

    private static int NearestStep(int value)
    {
        value = Mathf.Clamp(value, 1, MaxSpeedMultiplier);
        if (value == 3) return value;
        int lower = 1;
        while (lower * 2 <= value)
            lower *= 2;
        if (lower < MaxSpeedMultiplier && value - lower >= lower / 2f)
            return lower * 2;
        return lower;
    }

    internal static bool CanIncreaseSpeed => SpeedMultiplier < MaxSpeedMultiplier;

    internal static void ChangeSpeed(bool increase)
    {
        int current = SpeedMultiplier;
        if (increase && !CanIncreaseSpeed) return;
        int next = current switch
        {
            2 when increase => 3,
            3 => increase ? 4 : 2,
            4 when !increase => 3,
            _ => increase ? current * 2 : Mathf.Max(1, current / 2)
        };
        if (next == current) return;

        sessionMultiplier = next;
        PlayerPrefs.SetInt(PreferenceKey, next);
        PlayerPrefs.Save();
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetSession() => sessionMultiplier = null;
}
