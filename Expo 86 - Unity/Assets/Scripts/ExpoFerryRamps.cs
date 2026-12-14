using UnityEngine;

[DefaultExecutionOrder(-10)]
public sealed class ExpoFerryRamps : MonoBehaviour
{
    private const float TravelSeconds = 1f;
    private const float TestDwell = 12f;
    private const float TestClosedHold = 4f;

    [SerializeField] private BoxCollider[] panels;
    [SerializeField] private bool runDockTest;
    [SerializeField] private int testBoardingSide = -1;

    private DoorRetry retry;
    private float opening;
    private int activeSide;
    private float testDwellRemaining = TestDwell;
    private float testClosedRemaining = TestClosedHold;
    private CharacterController testPassenger;

    internal bool IsClosed => opening <= 0f;
    internal bool IsOpen => opening >= 1f;

    private void Awake()
    {
        if (runDockTest)
        {
            var explorer = FindAnyObjectByType<ExpoFirstPersonController>();
            if (explorer) testPassenger = explorer.GetComponent<CharacterController>();
        }
    }

    private void Update()
    {
        if (!runDockTest) return;

        float seconds = Time.deltaTime;
        bool boarding = testDwellRemaining > 0f;
        Advance(testBoardingSide, boarding, seconds, testPassenger);
        if (boarding && opening == 1f)
            testDwellRemaining -= seconds;
        else if (!boarding && IsClosed)
        {
            testClosedRemaining -= seconds;
            if (testClosedRemaining <= 0f)
            {
                testDwellRemaining = TestDwell;
                testClosedRemaining = TestClosedHold;
            }
        }
    }

    internal void Advance(int boardingSide, bool openRequested, float seconds, CharacterController passenger)
    {
        if (seconds <= 0f) return;
        if (IsClosed) activeSide = boardingSide;

        float updated = retry.Advance(opening, openRequested && boardingSide == activeSide && activeSide != 0,
            seconds, TravelSeconds, next => SweepBlocked(passenger, next));
        if (updated > opening && SweepBlocked(passenger, updated)) return;
        if (updated == opening) return;

        opening = updated;
        foreach (BoxCollider panel in panels)
        {
            if (!panel || !OnActiveSide(panel)) continue;
            panel.transform.parent.localRotation = Rotation(activeSide, opening);
        }
        Physics.SyncTransforms();
    }

    private bool SweepBlocked(CharacterController passenger, float next)
    {
        if (!passenger || !passenger.enabled) return false;
        foreach (BoxCollider panel in panels)
        {
            if (panel && OnActiveSide(panel) && PanelSweepTouches(panel, passenger, opening, next, activeSide))
                return true;
        }
        return false;
    }

    private bool OnActiveSide(BoxCollider panel) => panel.transform.parent.localPosition.x * activeSide > 0f;

    private static Quaternion Rotation(int side, float amount) => Quaternion.AngleAxis(-side * 90f * amount, Vector3.forward);

    private static bool PanelSweepTouches(BoxCollider panel, CharacterController passenger,
        float from, float to, int side)
    {
        Transform hinge = panel.transform.parent;
        Transform frame = hinge.parent;
        Vector3 centre = frame.InverseTransformPoint(passenger.transform.TransformPoint(passenger.center))
            - hinge.localPosition;
        Vector3 up = frame.InverseTransformDirection(passenger.transform.up);
        float stem = Mathf.Max(0f, passenger.height * .5f - passenger.radius);
        Vector3 boxCentre = panel.transform.localPosition + Vector3.Scale(panel.center, panel.transform.localScale);
        Vector3 halfSize = Vector3.Scale(panel.size, panel.transform.localScale) * .5f;

        // Sample the swept arc in at most five-degree steps. Inflate each box by the
        // maximum motion between samples so a low frame rate cannot miss a rider.
        float degrees = Mathf.Abs(to - from) * 90f;
        int samples = Mathf.Max(1, Mathf.CeilToInt(degrees / 5f));
        float reach = passenger.radius + .02f +
            (boxCentre.magnitude + halfSize.magnitude) * degrees * Mathf.Deg2Rad / (2f * samples);
        for (int sample = 0; sample <= samples; sample++)
        {
            Quaternion inverse = Quaternion.Inverse(Rotation(side, Mathf.Lerp(from, to, (float)sample / samples)));
            Vector3 offset = inverse * centre - boxCentre;
            Vector3 axis = inverse * up;
            float x = Mathf.Max(0f, Mathf.Abs(offset.x) - halfSize.x - stem * Mathf.Abs(axis.x));
            float y = Mathf.Max(0f, Mathf.Abs(offset.y) - halfSize.y - stem * Mathf.Abs(axis.y));
            float z = Mathf.Max(0f, Mathf.Abs(offset.z) - halfSize.z - stem * Mathf.Abs(axis.z));
            if (x * x + y * y + z * z <= reach * reach &&
                CapsuleStemDistanceSquared(offset, axis, stem, halfSize) <= reach * reach)
                return true;
        }
        return false;
    }

    private static float CapsuleStemDistanceSquared(Vector3 centre, Vector3 axis, float stem, Vector3 halfSize)
    {
        // The expanded bounding box above is a cheap rejection, but its corners
        // can be far from an upright rider once the panel starts to tilt.
        float low = -stem;
        float high = stem;
        for (int iteration = 0; iteration < 14; iteration++)
        {
            float middle = (low + high) * .5f;
            Vector3 point = centre + axis * middle;
            if (Vector3.Dot(axis, OutsideBox(point, halfSize)) > 0f)
                high = middle;
            else
                low = middle;
        }
        return OutsideBox(centre + axis * ((low + high) * .5f), halfSize).sqrMagnitude;
    }

    private static Vector3 OutsideBox(Vector3 point, Vector3 halfSize) => point - new Vector3(
        Mathf.Clamp(point.x, -halfSize.x, halfSize.x),
        Mathf.Clamp(point.y, -halfSize.y, halfSize.y),
        Mathf.Clamp(point.z, -halfSize.z, halfSize.z));
}
