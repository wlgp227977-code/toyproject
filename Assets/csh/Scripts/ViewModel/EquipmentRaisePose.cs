using UnityEngine;

// Visual presentation of a successful equipment change; owns only its dedicated pivot.
[DisallowMultipleComponent, DefaultExecutionOrder(15)]
[RequireComponent(typeof(PlayerEquipment))]
public sealed class EquipmentRaisePose : MonoBehaviour
{
    [SerializeField] private Transform equipPosePivot;
    [Header("Timing")]
    [SerializeField, Min(0f)] private float weaponRaiseTime = .28f;
    [SerializeField, Min(0f)] private float utilityRaiseTime = .22f;
    [SerializeField] private bool blockUseDuringRaise = true;
    [SerializeField] private bool animateFirstEquip = true;
    [Header("Initial local offsets")]
    [SerializeField] private Vector3 weaponPosition = new Vector3(.06f, -.24f, -.12f);
    [SerializeField] private Vector3 weaponRotation = new Vector3(32f, -10f, 12f);
    [SerializeField] private Vector3 utilityPosition = new Vector3(.04f, -.20f, -.10f);
    [SerializeField] private Vector3 utilityRotation = new Vector3(24f, -8f, 8f);
    [Header("Settle")]
    [SerializeField] private Vector3 settlePosition = new Vector3(0f, .012f, .008f);
    [SerializeField] private Vector3 settleRotation = new Vector3(-2f, 0f, -1f);

    private PlayerEquipment equipment;
    private MotionPivot pose;
    private float duration, elapsed;
    private Vector3 startPosition, startRotation;
    private bool hasEquipped, playing;
    public bool IsRaising => isActiveAndEnabled && playing;
    public bool BlocksActions => blockUseDuringRaise && IsRaising;
    public float Progress => playing && duration > 0f ? Mathf.Clamp01(elapsed / duration) : 1f;

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        if (equipPosePivot == null || equipPosePivot == transform || !equipPosePivot.IsChildOf(transform))
        {
            Debug.LogWarning("Assign a dedicated EquipPosePivot under PlayerRoot.", this);
            enabled = false;
            return;
        }
        pose = new MotionPivot(equipPosePivot);
    }
    private void OnEnable()
    {
        equipment.Changed += OnEquipmentChanged;
        if (equipment.CurrentData != null && equipment.Instance != null)
        {
            hasEquipped = true;
        }
    }
    private void OnDisable()
    {
        if (equipment != null) equipment.Changed -= OnEquipmentChanged;
        ResetPose();
    }
    private void OnEquipmentChanged()
    {
        ResetPose();
        if (equipment.CurrentData == null || equipment.Instance == null) return;
        bool first = !hasEquipped;
        hasEquipped = true;
        if (first && !animateFirstEquip) return;
        bool weapon = equipment.CurrentData is WeaponData;
        duration = Mathf.Max(0f, weapon ? weaponRaiseTime : utilityRaiseTime);
        if (duration <= .0001f) return;
        startPosition = weapon ? weaponPosition : utilityPosition;
        startRotation = weapon ? weaponRotation : utilityRotation;
        elapsed = 0f;
        playing = true;
        // Set pose in the equip event, before the new model is first rendered.
        pose.Apply(startPosition, startRotation);
    }
    private void Update()
    {
        if (!playing || Time.deltaTime <= 0f) return;
        elapsed += Time.deltaTime;
        float t = Progress;
        if (t >= 1f) { ResetPose(); return; }
        // Raise first, then settle with a small damped-looking overshoot.
        const float raiseEnd = .78f;
        float raise = 1f - Ease(Mathf.Clamp01(t / raiseEnd));
        float settle = t > raiseEnd ? Mathf.Sin(Mathf.PI * Mathf.InverseLerp(raiseEnd, 1f, t)) : 0f;
        pose.Apply(startPosition * raise + settlePosition * settle,
                   startRotation * raise + settleRotation * settle);
    }
    private void ResetPose()
    {
        playing = false;
        elapsed = duration = 0f;
        pose?.Reset();
    }
    private static float Ease(float t) => t * t * (3f - 2f * t);
}
