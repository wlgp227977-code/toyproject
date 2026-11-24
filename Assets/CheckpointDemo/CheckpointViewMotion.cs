using UnityEngine;

namespace ZeroCola.Checkpoint
{
    public sealed class CheckpointViewMotion : MonoBehaviour
    {
        [SerializeField] private Camera eye;
        [SerializeField] private Transform weapon, rearSight, frontSight;
        [Header("Aim")]
        [SerializeField, Range(30f, 120f)] private float hipFov = 90f;
        [SerializeField, Range(10f, 80f)] private float aimFov = 30f;
        [SerializeField, Min(0.05f)] private float aimSeconds = 0.22f;
        [SerializeField, Min(0.08f)] private float eyeRelief = 0.26f;
        [Header("Body camera")]
        [SerializeField, Range(0f, 2f)] private float cameraMotion = 1f;
        [SerializeField, Range(0f, 2f)] private float weaponSway = 1f;
        [SerializeField, Range(0.3f, 4f)] private float walkStepsPerSecond = 1.55f;
        [SerializeField, Range(0.3f, 5f)] private float runStepsPerSecond = 2.35f;
        private float aimTime, phase, motionWeight, runWeight;
        private Vector2 turn;
        public float AimBlend => Mathf.SmoothStep(0f, 1f, aimTime);
        public float LookScale => Mathf.Tan(eye.fieldOfView * Mathf.Deg2Rad * 0.5f) /
                                  Mathf.Tan(hipFov * Mathf.Deg2Rad * 0.5f);

        public void ResetPose()
        {
            aimTime = phase = motionWeight = runWeight = 0f;
            turn = Vector2.zero;
            eye.fieldOfView = hipFov;
            eye.transform.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
            weapon.SetLocalPositionAndRotation(Vector3.zero, Quaternion.identity);
        }

        public void Tick(Vector2 mouse, Vector3 localVelocity, float walkSpeed, bool sprinting,
            bool crouched, bool aiming, float reload, float kick, float cameraKick)
        {
            float dt = Time.deltaTime;
            aimTime = Mathf.MoveTowards(aimTime, aiming ? 1f : 0f, dt / aimSeconds);
            float ads = AimBlend;
            eye.fieldOfView = Mathf.Lerp(hipFov, aimFov, ads);
            float speed = new Vector2(localVelocity.x, localVelocity.z).magnitude;
            motionWeight = Mathf.MoveTowards(motionWeight, Mathf.Clamp01(speed / walkSpeed), 5f * dt);
            runWeight = Mathf.MoveTowards(runWeight, sprinting && speed > walkSpeed ? 1f : 0f, 5f * dt);
            float pace = Mathf.Lerp(walkStepsPerSecond, runStepsPerSecond, runWeight);
            phase = Mathf.Repeat(phase + dt * pace * Mathf.PI * 2f * Mathf.Clamp01(speed / walkSpeed), Mathf.PI * 4f);
            float side = Mathf.Sin(phase * 0.5f);
            float step = -Mathf.Cos(phase);
            float gait = motionWeight * (crouched ? 0.55f : 1f) * (1f + 0.55f * runWeight);
            float cam = cameraMotion * Mathf.Lerp(1f, 0.13f, ads);
            float strafe = Mathf.Clamp(localVelocity.x / walkSpeed, -1f, 1f);
            Vector2 turnRate = Vector2.ClampMagnitude(mouse / Mathf.Max(dt * 60f, 0.01f), 5f);
            turn = Vector2.Lerp(turn, turnRate, 1f - Mathf.Exp(-12f * dt));
            Vector3 bob = new Vector3(0.012f * side, 0.013f * step, 0.005f * step) * (cam * gait);
            float cameraRoll = (side * gait * 0.85f - strafe * 0.6f - turn.x * 0.16f) * cam;
            float pitch = step * gait * cam * 0.36f - cameraKick * cameraMotion * Mathf.Lerp(1.0f, 0.48f, ads);
            eye.transform.SetLocalPositionAndRotation(bob, Quaternion.Euler(pitch, 0f, cameraRoll));

            Vector3 carry = new Vector3(-turn.x * 0.008f + side * gait * 0.014f,
                -turn.y * 0.006f + step * gait * 0.010f, 0f) * weaponSway;
            carry += new Vector3(-0.018f, -0.047f, -0.02f) * runWeight;
            Quaternion hip = Quaternion.Euler((turn.y * 1.2f + step * gait) * weaponSway + 9f * runWeight,
                -turn.x * 1.4f * weaponSway - 9f * runWeight, -5f * runWeight);
            Quaternion sightRotation = Quaternion.Inverse(Quaternion.LookRotation(
                frontSight.localPosition - rearSight.localPosition, Vector3.up));
            Vector3 sightPosition = Vector3.forward * eyeRelief - sightRotation * rearSight.localPosition;
            Vector3 position = Vector3.Lerp(carry, sightPosition, ads);
            position += new Vector3(0f, -0.12f * reload, -0.045f * kick);
            Quaternion rotation = Quaternion.Euler(-3.5f * kick * (1f - ads) + 22f * reload, 0f, -12f * reload)
                * Quaternion.Slerp(hip, sightRotation, ads);
            weapon.SetLocalPositionAndRotation(position, rotation);
        }
    }
}
