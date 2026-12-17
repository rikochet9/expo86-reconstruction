using System;
using UnityEngine;

[DefaultExecutionOrder(-10)]
[DisallowMultipleComponent]
public sealed class SpaceTowerMotion : MonoBehaviour
{
    [Serializable]
    struct DropLine
    {
        public Transform basket;
        public Transform hoistRope;
        public float phaseOffset;
    }

    [SerializeField] DropLine[] lines;

    internal System.Collections.Generic.IEnumerable<Transform> MovingShadowRoots
    {
        get
        {
            if (lines == null) yield break;
            foreach (var line in lines)
            {
                yield return line.basket;
                yield return line.hoistRope;
            }
        }
    }

    internal const float DockSeconds = 12f;
    internal const float LiftSeconds = 21f;
    internal const float HoldSeconds = 3f;
    internal const float DropSeconds = 7.2f;
    internal const float CycleSeconds = DockSeconds + LiftSeconds + HoldSeconds + DropSeconds;
    internal const float DockHeight = .65f;
    internal const float CrestHeight = 68f;
    const float RopePulleyHeight = 77.2f;
    const float RopeAttachmentHeight = 6.1f;
    const float RopeWidth = .055f;
    float elapsed;
    float poseTime;

    internal bool HasLine(int index, Transform basket) => isActiveAndEnabled &&
        lines != null && index >= 0 && index < lines.Length &&
        lines[index].basket == basket && lines[index].hoistRope;

    internal bool IsDocked(int index) => PhaseAt(index) < DockSeconds;

    float PhaseAt(int index) => Mathf.Repeat(poseTime + lines[index].phaseOffset, CycleSeconds);

    void OnEnable() => ApplyPose(elapsed);

    void Update()
    {
        elapsed = Mathf.Repeat(elapsed + Time.deltaTime, CycleSeconds);
        ApplyPose(elapsed);
    }

    internal void ApplyPose(float seconds)
    {
        poseTime = seconds;
        if (lines == null) return;
        for (int i = 0; i < lines.Length; i++)
        {
            var line = lines[i];
            if (!line.basket || !line.hoistRope) continue;
            float height = SampleHeight(PhaseAt(i));
            var position = line.basket.localPosition;
            position.y = height;
            line.basket.localPosition = position;

            float attachment = height + RopeAttachmentHeight;
            line.hoistRope.localPosition = new Vector3(position.x, (attachment + RopePulleyHeight) / 2f, position.z);
            line.hoistRope.localScale = new Vector3(RopeWidth, RopePulleyHeight - attachment, RopeWidth);
        }
    }

    static float SampleHeight(float phase)
    {
        if (phase < DockSeconds) return DockHeight;
        phase -= DockSeconds;
        if (phase < LiftSeconds)
            return Mathf.Lerp(DockHeight, CrestHeight, HoistProgress(phase / LiftSeconds));
        phase -= LiftSeconds;
        if (phase < HoldSeconds) return CrestHeight;

        // Accelerate during the fall and ease to a standstill at the platform.
        float t = (phase - HoldSeconds) / DropSeconds;
        const float brakePoint = .66f;
        float progress = t < brakePoint ? t * t / brakePoint :
            1f - (1f - t) * (1f - t) / (1f - brakePoint);
        return Mathf.Lerp(CrestHeight, DockHeight, progress);
    }

    static float HoistProgress(float t)
    {
        const float ramp = .08f;
        if (t < ramp) return t * t / (2f * ramp * (1f - ramp));
        if (t > 1f - ramp) return 1f - HoistProgress(1f - t);
        return (t - .5f * ramp) / (1f - ramp);
    }
}
