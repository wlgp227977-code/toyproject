using System;
using UnityEngine;

// One source of locomotion state for all presentation components.
[DisallowMultipleComponent, DefaultExecutionOrder(10)]
[RequireComponent(typeof(Rigidbody), typeof(CapsuleCollider), typeof(PlayerMovement))]
public sealed class PlayerMotionState : MonoBehaviour
{
    [SerializeField] private LayerMask groundMask;
    [SerializeField, Min(.01f)] private float groundProbeDistance = .13f;
    [SerializeField, Range(0, 89)] private float maxGroundAngle = 60f;
    private Rigidbody body;
    private CapsuleCollider capsule;
    private PlayerMovement movement;
    private PlayerCrouch crouch;
    private PlayerController controller;
    private bool sampled;
    private float fallSpeed;
    public bool Grounded { get; private set; }
    public bool Sprinting => movement != null && movement.isActiveAndEnabled && movement.IsSprinting;
    public bool Crouching => crouch != null && crouch.isActiveAndEnabled && crouch.IsCrouching;
    public bool InputEnabled => controller == null ? Time.timeScale > 0 : controller.IsInputEnabled;
    public float SpeedRatio { get; private set; }
    public float MoveWeight { get; private set; }
    public Vector2 MouseDelta { get; private set; }
    public event Action<float> Landed;

    private void Awake()
    {
        body = GetComponent<Rigidbody>(); capsule = GetComponent<CapsuleCollider>();
        movement = GetComponent<PlayerMovement>(); crouch = GetComponent<PlayerCrouch>();
        controller = GetComponent<PlayerController>();
        if (groundMask.value == 0) Debug.LogWarning("PlayerMotionState: assign Ground Mask (exclude Player/ViewModel).", this);
    }
    private void FixedUpdate()
    {
        // Upright Y-axis capsule, same assumption as PlayerCrouch.
        Vector3 scale = transform.lossyScale;
        float radius = capsule.radius * Mathf.Max(Mathf.Abs(scale.x), Mathf.Abs(scale.z));
        float halfHeight = Mathf.Max(radius, capsule.height * Mathf.Abs(scale.y) * .5f);
        Vector3 bottom = capsule.transform.TransformPoint(capsule.center) - transform.up * (halfHeight - radius);
        float castRadius = Mathf.Max(.01f, radius * .85f);
        Vector3 origin = bottom + transform.up * .05f;
        bool grounded = Physics.SphereCast(origin, castRadius, -transform.up, out RaycastHit hit,
            groundProbeDistance + .05f + radius - castRadius, groundMask, QueryTriggerInteraction.Ignore)
            && hit.transform != transform && !hit.transform.IsChildOf(transform)
            && Vector3.Angle(hit.normal, transform.up) <= maxGroundAngle;
        if (!grounded)
            fallSpeed = Mathf.Max(fallSpeed, -Vector3.Dot(body.linearVelocity, transform.up));
        else
        {
            if (sampled && !Grounded && fallSpeed > 1.5f) Landed?.Invoke(fallSpeed);
            fallSpeed = 0;
        }
        Grounded = grounded; sampled = true;
    }
    private void Update()
    {
        Vector3 v = body.linearVelocity;
        float speed = new Vector2(v.x, v.z).magnitude;
        SpeedRatio = Grounded && InputEnabled ? Mathf.Clamp(speed / Mathf.Max(.1f, movement.WalkSpeed), 0, 2.5f) : 0;
        MoveWeight = Mathf.Clamp01(SpeedRatio);
        MouseDelta = InputEnabled ? new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) : Vector2.zero;
    }
    private void OnDisable()
    {
        Grounded = sampled = false; fallSpeed = SpeedRatio = MoveWeight = 0; MouseDelta = Vector2.zero;
    }
}
