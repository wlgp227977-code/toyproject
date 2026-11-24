using UnityEngine;

namespace ZeroCola.Checkpoint
{
    public sealed class CheckpointViewArm : MonoBehaviour
    {
        [SerializeField] private Transform wrist, elbowHint, sleeve, forearm;
        [SerializeField, Min(0.02f)] private float upperLength = 0.31f, lowerLength = 0.32f;
        [SerializeField, Min(0.01f)] private float sleeveWidth = 0.105f, forearmWidth = 0.082f;

        private void LateUpdate()
        {
            Vector3 shoulder = transform.position;
            Vector3 reach = wrist.position - shoulder;
            float distance = Mathf.Max(0.001f, reach.magnitude);
            Vector3 direction = reach / distance;
            float along = Mathf.Clamp((upperLength * upperLength - lowerLength * lowerLength +
                distance * distance) / (2f * distance), 0f, distance);
            float height = Mathf.Sqrt(Mathf.Max(0f, upperLength * upperLength - along * along));
            Vector3 bend = Vector3.ProjectOnPlane(elbowHint.position - shoulder, direction).normalized;
            Vector3 elbow = shoulder + direction * along + bend * height;
            PlaceSegment(sleeve, shoulder, elbow, sleeveWidth);
            PlaceSegment(forearm, elbow, wrist.position, forearmWidth);
        }

        private static void PlaceSegment(Transform segment, Vector3 a, Vector3 b, float width)
        {
            Vector3 delta = b - a;
            segment.SetPositionAndRotation((a + b) * 0.5f, Quaternion.FromToRotation(Vector3.up, delta.normalized));
            segment.localScale = new Vector3(width, Mathf.Max(delta.magnitude * 0.5f, 0.001f), width);
        }
    }
}
