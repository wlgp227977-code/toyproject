using UnityEngine;

public sealed class DampedVectorSpring
{
    public Vector3 Value { get; private set; }
    private Vector3 velocity;

    public void Impulse(Vector3 impulse) => velocity += impulse;

    public void Reset()
    {
        Value = Vector3.zero;
        velocity = Vector3.zero;
    }

    public void Step(float dt, float stiffness, float damping, float limit)
    {
        limit = Mathf.Max(0, limit);
        if (limit == 0) { Reset(); return; }
        dt = Mathf.Clamp(dt, 0, .1f);
        stiffness = Mathf.Clamp(stiffness, 1, 500);
        damping = Mathf.Clamp(damping, 0, 60);
        // Fixed upper bound for each integration step.
        int steps = Mathf.Max(1, Mathf.CeilToInt(dt * 120f));
        float h = dt / steps;
        for (int i = 0; i < steps; i++)
        {
            velocity += (-stiffness * Value - damping * velocity) * h;
            Value += velocity * h;
            if (Value.sqrMagnitude > limit * limit)
            {
                Vector3 normal = Value.normalized;
                Value = normal * limit;
                float outward = Vector3.Dot(velocity, normal);
                if (outward > 0) velocity -= normal * outward;
            }
        }
    }
}
