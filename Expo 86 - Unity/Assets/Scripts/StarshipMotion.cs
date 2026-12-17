using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(-10)]
[DisallowMultipleComponent]
public sealed class StarshipMotion : MonoBehaviour
{
    [SerializeField] Transform gondolaPivot;
    internal Transform MovingShadowRoot => gondolaPivot;

    [SerializeField] Transform passengerSeat;
    [SerializeField] Transform passengerLanding;

    [SerializeField] Bounds boardingArea;

    internal bool CanBoardFrom(Vector3 position, Vector3 landing)
    {
        return boardingArea.size.sqrMagnitude > 0f
            ? boardingArea.Contains(transform.InverseTransformPoint(position))
            : (position - landing).sqrMagnitude <= 4f;
    }

    void OnDrawGizmosSelected()
    {
        if (boardingArea.size.sqrMagnitude <= 0f) return;
        Matrix4x4 previousMatrix = Gizmos.matrix;
        Color previousColor = Gizmos.color;
        Gizmos.matrix = transform.localToWorldMatrix;
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(boardingArea.center, boardingArea.size);
        Gizmos.matrix = previousMatrix;
        Gizmos.color = previousColor;
    }

    internal Transform PassengerSeat => passengerSeat;
    internal Transform PassengerLanding => passengerLanding;
    internal bool BoardingOpen { get; private set; }

    internal static readonly HashSet<StarshipMotion> ActiveRides = new();

    void OnEnable() => ActiveRides.Add(this);
    void OnDisable() => ActiveRides.Remove(this);

    enum Phase { Boarding, BuildingMomentum, Looping, Settling, Docking }

    // Angular accelerations in rad/s²: torque divided by effective inertia.
    // GravityPerInertia represents the combined shuttle and counterweights.
    const float GravityPerInertia = .72f;
    const float FullTurn = 2f * Mathf.PI;
    const float BoardingSeconds = 10f;
    const float StepSeconds = 1f / 120f;
    const float DockingSeconds = .8f;
    const float SwingEnergyLimit = 1.24f;
    const float LoopEnergy = 1.69f;

    Phase phase;
    float angle;
    float velocity;
    float boardingTime;
    float dockingTime;
    float dockingOffset;
    float dockingSpeed;
    int turnarounds;
    double remainingTime;

    internal void Advance(float seconds)
    {
        remainingTime += seconds;
        while (remainingTime >= StepSeconds)
        {
            Step();
            remainingTime -= StepSeconds;
        }
        if (gondolaPivot)
            gondolaPivot.localRotation = Quaternion.AngleAxis(-angle * Mathf.Rad2Deg, Vector3.forward);
        BoardingOpen = gondolaPivot && passengerSeat && passengerLanding && phase == Phase.Boarding;
    }

    void Update() => Advance(Time.deltaTime);

    void Step()
    {
        if (phase == Phase.Boarding)
        {
            boardingTime += StepSeconds;
            if (boardingTime >= BoardingSeconds)
            {
                turnarounds = 0;
                phase = Phase.BuildingMomentum;
            }
            return;
        }

        if (phase == Phase.Docking)
        {
            StepDocking();
            return;
        }

        float energy = .5f * velocity * velocity + GravityPerInertia * (1f - Mathf.Cos(angle));
        if (phase == Phase.BuildingMomentum && turnarounds >= 3 &&
            velocity > 0f && Mathf.Abs(angle) < .55f && energy > 1.08f)
            phase = Phase.Looping;

        // Start braking on the descent. Gravity still accelerates the shuttle
        // toward the bottom, with enough momentum left to swing past upright.
        if (phase == Phase.Looping && angle >= FullTurn * .76f)
            phase = Phase.Settling;

        float motor = 0f;
        float damping = 0f;
        switch (phase)
        {
            case Phase.BuildingMomentum:
                motor = Mathf.Sign(velocity) * Mathf.Clamp((SwingEnergyLimit - energy) * 2f, 0f, .22f);
                break;
            case Phase.Looping:
                motor = Mathf.Clamp((LoopEnergy - energy) * 3f, 0f, .38f);
                break;
            case Phase.Settling:
                damping = energy < .04f ? 1.1f : .24f;
                break;
        }

        // Semi-implicit integration keeps the acceleration tied to the current angle and speed.
        float nextSpeed = velocity + (-GravityPerInertia * Mathf.Sin(angle) + motor - damping * velocity) * StepSeconds;
        if (velocity * nextSpeed < 0f)
            turnarounds++;
        velocity = nextSpeed;
        angle += velocity * StepSeconds;

        float offset = angle - FullTurn;
        if (phase == Phase.Settling && Mathf.Abs(offset) < .012f && Mathf.Abs(velocity) < .018f &&
            offset * velocity <= 0f && Mathf.Abs(velocity) * DockingSeconds <= 3f * Mathf.Abs(offset))
        {
            dockingOffset = offset;
            dockingSpeed = velocity;
            dockingTime = 0f;
            phase = Phase.Docking;
        }
    }

    void StepDocking()
    {
        dockingTime += StepSeconds;
        float t = Mathf.Clamp01(dockingTime / DockingSeconds);
        float remaining = 1f - t;

        // Hermite finish from the actual angle and speed to upright at rest.
        angle = FullTurn + remaining * remaining *
                ((1f + 2f * t) * dockingOffset + t * DockingSeconds * dockingSpeed);
        velocity = remaining * (-6f * t * dockingOffset / DockingSeconds +
                                (1f - 3f * t) * dockingSpeed);
        if (t < 1f) return;

        angle = 0f;
        boardingTime = 0f;
        phase = Phase.Boarding;
    }
}
