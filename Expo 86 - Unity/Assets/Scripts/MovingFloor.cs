using UnityEngine;

// A rigid moving surface, optionally connected to its neighbours along local Z.
public sealed class MovingFloor : MonoBehaviour
{
    // A vehicle root carries exterior contacts in its own frame. An interior
    // floor or a gangway has its own component and takes precedence.
    internal static void TrackExterior(Transform vehicle, MovingFloor interior)
    {
        if (!vehicle) return;
        if (!vehicle.TryGetComponent<MovingFloor>(out var exterior))
            exterior = vehicle.gameObject.AddComponent<MovingFloor>();
        if (interior && interior != exterior)
        {
            interior.vehicle = vehicle;
            exterior.passengerFloor = interior;
            exterior.passengerDeck = interior.GetComponent<BoxCollider>();
        }
    }

    Transform vehicle;
    internal Transform VehicleRoot => vehicle ? vehicle : transform;

    MovingFloor passengerFloor;
    BoxCollider passengerDeck;

    internal bool TryGetRoofEntry(Vector3 contact, out MovingFloor floor, out Vector3 deckCentre)
    {
        floor = passengerFloor;
        deckCentre = default;
        if (!floor || !floor.isActiveAndEnabled || !passengerDeck || !passengerDeck.enabled)
            return false;

        var deck = passengerDeck.transform;
        deckCentre = deck.TransformPoint(passengerDeck.center + Vector3.up * (passengerDeck.size.y * .5f));
        // Seats and steps can also resolve to the exterior frame, below the roof.
        return Vector3.Dot(contact - deckCentre, deck.up) >= 2f;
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
