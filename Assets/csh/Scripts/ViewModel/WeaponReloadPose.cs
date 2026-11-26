using UnityEngine;

// Presentation only: the ammo action owns timing, cancellation and ammo transfer.
[DisallowMultipleComponent, DefaultExecutionOrder(25)]
[RequireComponent(typeof(PlayerEquipment), typeof(WeaponAmmoAction))]
public sealed class WeaponReloadPose : MonoBehaviour
{
    [SerializeField] private Transform reloadPosePivot;
    [Header("Reload pose (local offsets)")]
    [SerializeField] private Vector3 reloadPosition = new Vector3(.06f, -.16f, -.08f);
    [SerializeField] private Vector3 reloadRotation = new Vector3(25f, -12f, 18f);
    [Header("Fraction of weapon reload time")]
    [SerializeField, Range(.05f, .45f)] private float lowerFraction = .22f;
    [SerializeField, Range(.55f, .95f)] private float returnStart = .72f;
    [Header("Optional seating motion")]
    [SerializeField] private Vector3 seatPosition = new Vector3(0f, .025f, .015f);
    [SerializeField] private Vector3 seatRotation = new Vector3(-4f, 0f, -2f);

    private PlayerEquipment equipment;
    private WeaponAmmoAction ammo;
    private MotionPivot pose;
    private float duration;
    private bool playing;
    public float Progress { get; private set; }

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        ammo = GetComponent<WeaponAmmoAction>();
        pose = new MotionPivot(reloadPosePivot);
        if (reloadPosePivot == null)
        {
            Debug.LogWarning("Assign a dedicated ReloadPosePivot.", this);
            enabled = false;
        }
    }
    private void OnEnable()
    {
        equipment.Changed += ResetPose;
        ammo.ReloadStarted += Begin;
        ammo.ReloadFinished += ResetPose;
        ammo.ReloadCancelled += ResetPose;
        if (ammo.IsReloading && equipment.CurrentData is WeaponData data)
            Begin(data, false);
    }
    private void OnDisable()
    {
        if (equipment != null) equipment.Changed -= ResetPose;
        if (ammo != null)
        {
            ammo.ReloadStarted -= Begin;
            ammo.ReloadFinished -= ResetPose;
            ammo.ReloadCancelled -= ResetPose;
        }
        ResetPose();
    }
    private void Begin(WeaponData data, bool wasEmpty)
    {
        duration = Mathf.Max(0f, data.reloadTime);
        Progress = 0f;
        playing = duration > .0001f;
        pose?.Reset();
    }
    private void ResetPose()
    {
        playing = false;
        duration = 0f;
        Progress = 0f;
        pose?.Reset();
    }
    private void LateUpdate()
    {
        if (!playing) return;
        if (!ammo.IsReloading) { ResetPose(); return; }
        if (Time.deltaTime <= 0f) return;

        Progress = Mathf.Clamp01(1f - ammo.ReloadRemaining / duration);
        float down = Mathf.Clamp(lowerFraction, .05f, .45f);
        float up = Mathf.Clamp(returnStart, .55f, .95f);
        float weight = Progress < down ? Ease(Progress / down)
            : Progress > up ? 1f - Ease((Progress - up) / (1f - up))
            : 1f;

        // A brief seating bump during the lowered pose; no magazine mesh is required.
        float seatStart = Mathf.Lerp(down, up, .55f);
        float seatEnd = Mathf.Lerp(down, up, .95f);
        float seatT = Mathf.InverseLerp(seatStart, seatEnd, Progress);
        float seat = Mathf.Sin(seatT * Mathf.PI);
        if (Progress <= seatStart || Progress >= seatEnd) seat = 0f;

        pose.Apply(reloadPosition * weight + seatPosition * seat,
                   reloadRotation * weight + seatRotation * seat);
    }
    private static float Ease(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }
}
