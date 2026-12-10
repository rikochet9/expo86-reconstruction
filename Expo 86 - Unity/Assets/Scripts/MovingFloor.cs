using UnityEngine;

// A rigid moving surface, optionally connected to its neighbours along local Z.
public sealed class MovingFloor : MonoBehaviour
{
    // A vehicle root carries exterior contacts in its own frame. An interior
    // floor or a gangway has its own component and takes precedence.
    internal static void TrackExterior(Transform vehicle)
    {
        if (vehicle && !vehicle.TryGetComponent<MovingFloor>(out _))
            vehicle.gameObject.AddComponent<MovingFloor>();
    }

    MovingFloor front, back;
    bool bridge;

    public void Connect(MovingFloor leading, MovingFloor trailing)
    {
        if (!leading || !trailing) return;
        bridge = true;
        front = leading;
        back = trailing;
        leading.back = this;
        trailing.front = this;
    }

    // The box floors span -0.5 to +0.5 in mesh space. Use the passenger's
    // centre, independent of the order Unity reports overlapping contacts.
    public MovingFloor At(Vector3 point)
    {
        if (bridge)
        {
            if (front && front.transform.InverseTransformPoint(point).z >= -.5f) return front;
            if (back && back.transform.InverseTransformPoint(point).z <= .5f) return back;
        }
        else
        {
            float z = transform.InverseTransformPoint(point).z;
            if (front && z > .5f) return front;
            if (back && z < -.5f) return back;
        }
        return this;
    }

    public float Heading(Vector3 point)
    {
        if (!bridge || !front || !back) return transform.eulerAngles.y;
        // Blend between the two end planes, even on the inside of a bend.
        float fromBack = Mathf.Max(0, back.transform.InverseTransformPoint(point).z - .5f);
        float toFront = Mathf.Max(0, -.5f - front.transform.InverseTransformPoint(point).z);
        return Mathf.LerpAngle(back.transform.eulerAngles.y, front.transform.eulerAngles.y,
            fromBack / Mathf.Max(.0001f, fromBack + toFront));
    }
}
