using UnityEngine;
using UnityEngine.Rendering;

namespace ZeroCola.Checkpoint
{
    public sealed class CheckpointShotEffects : MonoBehaviour
    {
        [SerializeField] private Material lineMaterial;
        [SerializeField, Min(0.01f)] private float tracerSeconds = 0.065f;
        [SerializeField, Min(0.1f)] private float markSeconds = 8f;
        private const int MarkCapacity = 32;
        private const int RingSegments = 10;
        private readonly LineRenderer[] marks = new LineRenderer[MarkCapacity];
        private readonly float[] expires = new float[MarkCapacity];
        private MaterialPropertyBlock markTint;
        private LineRenderer tracer;
        private float tracerUntil;
        private int nextMark;

        private void Awake()
        {
            tracer = MakeLine("Shot tracer", 2, 0.016f);
            tracer.endWidth = 0.008f;
            markTint = new MaterialPropertyBlock();
            markTint.SetColor("_BaseColor", new Color(0.065f, 0.055f, 0.045f));
        }

        private LineRenderer MakeLine(string label, int points, float width)
        {
            var obj = new GameObject(label);
            obj.transform.SetParent(transform, false);
            var line = obj.AddComponent<LineRenderer>();
            line.sharedMaterial = lineMaterial;
            line.useWorldSpace = true;
            line.positionCount = points;
            line.startWidth = line.endWidth = width;
            line.shadowCastingMode = ShadowCastingMode.Off;
            line.receiveShadows = false;
            line.enabled = false;
            return line;
        }

        public void DrawTracer(Vector3 start, Vector3 end)
        {
            tracer.SetPosition(0, start);
            tracer.SetPosition(1, end);
            tracer.enabled = true;
            tracerUntil = Time.time + tracerSeconds;
        }

        public void MarkSurface(Vector3 point, Vector3 normal)
        {
            var ring = marks[nextMark];
            if (!ring)
            {
                ring = marks[nextMark] = MakeLine("Bullet mark", RingSegments, 0.012f);
                ring.loop = true;
                ring.numCornerVertices = 2;
                ring.SetPropertyBlock(markTint);
            }
            Vector3 axis = Mathf.Abs(normal.y) > 0.9f ? Vector3.right : Vector3.up;
            Vector3 tangent = Vector3.Cross(normal, axis).normalized;
            Vector3 bitangent = Vector3.Cross(normal, tangent);
            Vector3 center = point + normal * 0.008f;
            for (int i = 0; i < RingSegments; i++)
            {
                float angle = i * (2f * Mathf.PI / RingSegments);
                ring.SetPosition(i, center + 0.022f * (tangent * Mathf.Cos(angle) + bitangent * Mathf.Sin(angle)));
            }
            ring.enabled = true;
            expires[nextMark] = Time.time + markSeconds;
            nextMark = (nextMark + 1) % MarkCapacity;
        }

        private void LateUpdate()
        {
            float now = Time.time;
            if (tracer.enabled && now >= tracerUntil) tracer.enabled = false;
            for (int i = 0; i < marks.Length; i++)
                if (marks[i] && marks[i].enabled && now >= expires[i]) marks[i].enabled = false;
        }

        public void Clear()
        {
            tracer.enabled = false;
            foreach (var ring in marks)
                if (ring) ring.enabled = false;
        }
    }
}
