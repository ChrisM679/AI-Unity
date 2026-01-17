using UnityEngine;

public class KinematicMovement : Movement
{
    public override void ApplyForce(Vector3 force)
    {
        // F = ma ? a = F (mass assumed to be 1)
        Acceleration += force;
    }

    private void Update()
    {
        // integrate acceleration into velocity
        Velocity += Acceleration * Time.deltaTime;

        // clamp velocity to max speed
        Velocity = Vector3.ClampMagnitude(Velocity, maxSpeed);

        // integrate velocity into position
        transform.position += Velocity * Time.deltaTime;

        // reset acceleration for next frame
        Acceleration = Vector3.zero;
    }
}
