using UnityEngine;
using UnityEngine.InputSystem;

public sealed class CNCubeRamp : MonoBehaviour
{
    [SerializeField] Transform cube;
    internal Transform MovingShadowRoot => cube;
    [SerializeField] Transform[] grips;
    [SerializeField] Vector3 upper;
    [SerializeField] Vector3 lower;

    float lift;
    float descentSpeed;

    void Update()
    {
        if (!cube) return;

        var camera = Camera.main;
        var player = camera ? camera.GetComponentInParent<ExpoFirstPersonController>() : null;
        var keyboard = Keyboard.current;
        bool canUseControls = player && !player.MenuOpen && !player.Riding &&
            player.ResumeFrame != Time.frameCount && Application.isFocused &&
            Cursor.lockState == CursorLockMode.Locked && keyboard != null;

        Transform activeGrip = null;
        if (canUseControls)
        {
            float nearestDistance = 4f;
            foreach (var grip in grips)
            {
                if (!grip) continue;
                float distance = (grip.position - camera.transform.position).sqrMagnitude;
                if (distance >= nearestDistance) continue;

                nearestDistance = distance;
                activeGrip = grip;
            }

            if (activeGrip) player.OfferInteractionPrompt("Hold E to raise the cube", nearestDistance);
            if (!keyboard.eKey.isPressed) activeGrip = null;
        }

        float seconds = Time.deltaTime;
        if (activeGrip)
        {
            if (lift < 1f) activeGrip.Rotate(Vector3.up, 120f * seconds, Space.Self);
            lift = Mathf.MoveTowards(lift, 1f, seconds / 6f);
            descentSpeed = 0f;
        }
        else if (lift > 0f)
        {
            descentSpeed += .65f * seconds;
            lift = Mathf.Max(0f, lift - descentSpeed * seconds);
        }

        cube.localPosition = Vector3.Lerp(lower, upper, lift);
    }
}
