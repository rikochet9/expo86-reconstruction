using UnityEngine;

// Local oval, with the two stops at the midpoints of its straights.
public sealed class MonorailLoop : MonoBehaviour
{
    [Min(1)] public float radius = 12;
    [Min(1)] public float halfStraight = 20;
    public float Leg => 2 * halfStraight + Mathf.PI * radius;

    public Pose Sample(float distance)
    {
        float d = Mathf.Repeat(distance, 2 * Leg);
        bool opposite = d >= Leg;
        if (opposite) d -= Leg;
        float angle = Mathf.Clamp((d - halfStraight) / radius, 0, Mathf.PI);
        Vector3 point = new Vector3(radius * Mathf.Cos(angle), 0,
            Mathf.Min(d, halfStraight) + radius * Mathf.Sin(angle)
            - Mathf.Max(0, d - Leg + halfStraight));
        return new Pose(transform.TransformPoint(opposite ? -point : point),
            transform.rotation * Quaternion.Euler(0, (opposite ? 180 : 0) - angle * Mathf.Rad2Deg, 0));
    }
}
