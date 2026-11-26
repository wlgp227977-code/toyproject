using UnityEngine;

[DisallowMultipleComponent, DefaultExecutionOrder(-20)]
[RequireComponent(typeof(PlayerMotionState))]
public sealed class PlayerCameraShake : MonoBehaviour
{
    [SerializeField] private Transform cameraShakePivot;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private WeaponADS ads;
    [SerializeField, Min(0)] private float damageImpulse = 30f;
    [SerializeField, Min(0)] private float landingImpulse = .5f;
    [SerializeField, Min(0)] private float landingPitchImpulse = 10f;
    [SerializeField, Min(0)] private float maxPosition = .04f;
    [SerializeField, Min(0)] private float maxRotation = 2f;
    [SerializeField, Range(1,500)] private float stiffness = 145;
    [SerializeField, Range(0,60)] private float damping = 21;
    [SerializeField, Range(0,1)] private float adsMultiplier = .55f;
    private PlayerMotionState state;
    private MotionPivot pose;
    private readonly DampedVectorSpring position = new DampedVectorSpring();
    private readonly DampedVectorSpring rotation = new DampedVectorSpring();
    private void Awake()
    {
        state = GetComponent<PlayerMotionState>(); if (health == null) health = GetComponent<PlayerHealth>();
        if (ads == null) ads = GetComponent<WeaponADS>(); pose = new MotionPivot(cameraShakePivot);
        if (cameraShakePivot == null) { Debug.LogWarning("Assign CameraShakePivot", this); enabled = false; }
    }
    private void OnEnable() { if (state != null) state.Landed += OnLanded; if (health != null) health.Damaged += OnDamaged; }
    private void OnDisable()
    {
        if (state != null) state.Landed -= OnLanded; if (health != null) health.Damaged -= OnDamaged;
        position.Reset(); rotation.Reset(); pose?.Reset();
    }
    private float Scale => Mathf.Lerp(1, adsMultiplier, ads != null ? ads.Blend : 0);
    private void OnLanded(float speed)
    {
        float strength = Mathf.Clamp01(speed / 7f) * Scale;
        position.Impulse(Vector3.down * landingImpulse * strength);
        rotation.Impulse(new Vector3(landingPitchImpulse * strength, 0, 0));
    }
    private void OnDamaged(float damage, Vector3 point, Vector3 normal)
    {
        float strength = Mathf.Clamp(damage / 25f, .15f, 1.5f) * Scale;
        Vector3 local = transform.InverseTransformDirection(normal);
        float side = Mathf.Abs(local.x) > .05f ? Mathf.Sign(local.x) : Random.Range(-1f, 1f);
        rotation.Impulse(new Vector3(-.5f, side * .4f, -side) * damageImpulse * strength);
    }
    public void AddImpulse(Vector3 positionVelocity, Vector3 angularVelocity)
    { position.Impulse(positionVelocity * Scale); rotation.Impulse(angularVelocity * Scale); }
    private void LateUpdate()
    {
        if (Time.deltaTime <= 0) return;
        position.Step(Time.deltaTime, stiffness, damping, maxPosition);
        rotation.Step(Time.deltaTime, stiffness, damping, maxRotation);
        pose.Apply(position.Value, rotation.Value);
    }
}
