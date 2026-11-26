using UnityEngine;

// Cache authored local pose. Each motion owns a different pivot.
public sealed class MotionPivot
{
    private readonly Transform pivot;
    private readonly Vector3 position;
    private readonly Quaternion rotation;
    public MotionPivot(Transform pivot)
    {
        this.pivot = pivot;
        if (pivot != null) { position = pivot.localPosition; rotation = pivot.localRotation; }
    }
    public void Apply(Vector3 offset, Vector3 angles)
    {
        if (pivot == null) return;
        pivot.localPosition = position + offset;
        pivot.localRotation = rotation * Quaternion.Euler(angles);
    }
    public void Reset() => Apply(Vector3.zero, Vector3.zero);
    public static float Factor(float speed) => 1f - Mathf.Exp(-Mathf.Max(.01f, speed) * Time.deltaTime);
    public static float Advance(float phase, float radiansPerSecond) => Mathf.Repeat(phase + radiansPerSecond * Time.deltaTime, 2f * Mathf.PI);
}
