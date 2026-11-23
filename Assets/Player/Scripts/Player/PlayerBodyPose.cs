using UnityEngine;

[DefaultExecutionOrder(100)]
[RequireComponent(typeof(Rigidbody), typeof(PlayerMovement))]
public class PlayerBodyPose : MonoBehaviour
{
    [Header("모델과 시선")]
    [SerializeField] private Animator animator;
    [SerializeField] private Transform visualYaw;
    [SerializeField] private Transform lookPivot;
    [SerializeField] private Transform spineTarget;
    [SerializeField] private bool armed = true;
    [SerializeField, Range(-30f, 30f)] private float armedTorsoYaw = 10f;

    [Header("하체 회전")]
    [SerializeField] private float maxHipAngle = 60f;
    [SerializeField] private float idleTurnAngle = 30f;
    [SerializeField] private float hipTurnSpeed = 300f;

    [Header("다리 애니메이션 한 주기 (초)")]
    [SerializeField, Min(0.1f)] private float walkCycleSeconds = 0.8f;
    [SerializeField, Min(0.1f)] private float runCycleSeconds = 0.6f;

    [Header("Q/E 기울이기")]
    [SerializeField] private Transform leanOrigin;
    [SerializeField] private Transform leanPivot;
    [SerializeField, Range(0f, 35f)] private float maxLeanAngle = 18f;
    [SerializeField, Min(1f)] private float leanSpeed = 90f;

    [Header("바디캠")]
    [SerializeField] private Transform cameraRest;
    [SerializeField] private Transform chestMount;
    [SerializeField] private Transform mainCamera;
    [SerializeField, Range(0f, 1f)] private float chestFollow = 0.3f;
    [SerializeField, Min(0f)] private float bobHeight = 0.01f;
    [SerializeField] private float rollAngle = 0.6f;

    [Header("카메라가 한 번 오르내리는 시간 (초)")]
    [SerializeField, Min(0.1f)] private float walkBobPeriod = 1.2f;
    [SerializeField, Min(0.1f)] private float sprintBobPeriod = 0.9f;

    [Header("정조준")]
    [SerializeField] private PlayerRifle rifle;
    [SerializeField, Range(1f, 179f)] private float normalFov = 90f;
    [SerializeField, Range(1f, 179f)] private float aimFov = 30f;

    private Rigidbody rb;
    private PlayerMovement movement;
    private Camera viewCamera;

    private float hipYaw;
    private float leanAngle;
    private float gaitPhase;
    private float bobPhase;
    private float bobWeight;
    private bool backwards;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        movement = GetComponent<PlayerMovement>();

        if (animator == null || visualYaw == null || lookPivot == null ||
            spineTarget == null || leanOrigin == null || leanPivot == null ||
            cameraRest == null || chestMount == null)
        {
            Debug.LogError(
                "PlayerBodyPose의 모델, 기울이기, 바디캠 슬롯을 확인해 주세요.", this);
            enabled = false;
            return;
        }

        if (mainCamera == null || !mainCamera.TryGetComponent(out viewCamera))
        {
            Debug.LogError(
                "Main Camera 슬롯에 실제 Camera가 붙은 오브젝트를 연결해 주세요.", this);
            enabled = false;
            return;
        }

        hipYaw = visualYaw.eulerAngles.y;
        viewCamera.fieldOfView = normalFov;
    }

    private void Update()
    {
        UpdateLean();

        Vector3 velocity = rb.linearVelocity;
        velocity.y = 0f;

        float speed = velocity.magnitude;
        bool moving = speed > 0.08f;

        UpdateLowerBody(velocity, moving, lookPivot.eulerAngles.y);
        UpdateAnimation(speed, moving);
        UpdateSpineTarget();

        if (rifle != null)
        {
            rifle.Tick(armed, GetLeanPosition(cameraRest.position), leanPivot.rotation);
        }
    }

    private void UpdateLean()
    {
        float direction = 0f;

        if (Input.GetKey(KeyCode.Q))
            direction += 1f;

        if (Input.GetKey(KeyCode.E))
            direction -= 1f;

        leanAngle = Mathf.MoveTowards(
            leanAngle,
            direction * maxLeanAngle,
            leanSpeed * Time.deltaTime
        );

        Quaternion rotation =
            lookPivot.rotation * Quaternion.Euler(0f, 0f, leanAngle);

        leanPivot.SetPositionAndRotation(
            GetLeanPosition(lookPivot.position),
            rotation
        );
    }

    private Vector3 GetLeanPosition(Vector3 neutralPosition)
    {
        Quaternion roll = Quaternion.AngleAxis(leanAngle, transform.forward);
        Vector3 offsetFromWaist = neutralPosition - leanOrigin.position;

        return leanOrigin.position + roll * offsetFromWaist;
    }

    private void UpdateLowerBody(Vector3 velocity, bool moving, float viewYaw)
    {
        float targetYaw;

        if (moving)
        {
            float moveYaw = Mathf.Atan2(velocity.x, velocity.z) * Mathf.Rad2Deg;
            float angleFromView = Mathf.Abs(Mathf.DeltaAngle(viewYaw, moveYaw));

            if (angleFromView > 105f)
                backwards = true;
            else if (angleFromView < 75f)
                backwards = false;

            float legYaw = backwards ? moveYaw + 180f : moveYaw;
            float offset = Mathf.DeltaAngle(viewYaw, legYaw);

            targetYaw = viewYaw + Mathf.Clamp(offset, -maxHipAngle, maxHipAngle);
        }
        else
        {
            backwards = false;

            float offset = Mathf.DeltaAngle(viewYaw, hipYaw);
            targetYaw = viewYaw + Mathf.Clamp(offset, -idleTurnAngle, idleTurnAngle);
        }

        hipYaw = Mathf.MoveTowardsAngle(
            hipYaw, targetYaw, hipTurnSpeed * Time.deltaTime);

        float twist = Mathf.DeltaAngle(viewYaw, hipYaw);
        hipYaw = viewYaw + Mathf.Clamp(twist, -maxHipAngle, maxHipAngle);

        visualYaw.rotation = Quaternion.Euler(0f, hipYaw, 0f);
    }

    private void UpdateAnimation(float speed, bool moving)
    {
        float walkSpeed = Mathf.Max(0.1f, movement.WalkSpeed);
        float runSpeed = Mathf.Max(walkSpeed + 0.1f, movement.SprintSpeed);

        float runBlend = movement.IsSprinting
            ? Mathf.InverseLerp(walkSpeed, runSpeed, speed)
            : 0f;

        if (moving)
        {
            // 다리 클립은 이동 속도를 따르고, 후진할 때 역재생한다.
            float referenceSpeed = Mathf.Lerp(walkSpeed, runSpeed, runBlend);
            float cycle = Mathf.Lerp(walkCycleSeconds, runCycleSeconds, runBlend);
            float step = Time.deltaTime * (speed / referenceSpeed) / cycle;

            gaitPhase = Mathf.Repeat(gaitPhase + (backwards ? -step : step), 1f);

            // 카메라는 별도의 시간 주기를 사용한다. 한 주기에 한 번 오르내린다.
            float period = Mathf.Lerp(walkBobPeriod, sprintBobPeriod, runBlend);
            bobPhase = Mathf.Repeat(bobPhase + Time.deltaTime / period, 1f);
        }

        animator.SetBool("Moving", moving);
        animator.SetFloat("Armed", armed ? 0f : 1f);
        animator.SetFloat("RunBlend", runBlend, 0.1f, Time.deltaTime);
        animator.SetFloat("GaitPhase", gaitPhase);

        float targetWeight = moving ? Mathf.Clamp01(speed / walkSpeed) : 0f;
        bobWeight = Mathf.MoveTowards(bobWeight, targetWeight, 6f * Time.deltaTime);
    }

    private void UpdateSpineTarget()
    {
        float yawOffset = armed ? armedTorsoYaw : 0f;
        Quaternion correction = Quaternion.AngleAxis(yawOffset, transform.up);
        Vector3 torsoDirection = correction * leanPivot.forward;

        spineTarget.position = leanPivot.position + torsoDirection * 5f;
    }

    private void LateUpdate()
    {
        float aimWeight = rifle != null ? rifle.AimWeight : 0f;
        float freeMotion = 1f - aimWeight;

        viewCamera.fieldOfView = Mathf.Lerp(normalFov, aimFov, aimWeight);

        Vector3 eyePosition = GetLeanPosition(cameraRest.position);
        Vector3 position = Vector3.Lerp(
            eyePosition,
            chestMount.position,
            chestFollow * freeMotion
        );

        // 걸을 때 가슴 애니메이션의 상하 움직임과 카메라 밥이 겹치는 것을 줄인다.
        position.y = Mathf.Lerp(position.y, eyePosition.y, bobWeight);

        float angle = bobPhase * 2f * Mathf.PI;
        float wave = Mathf.Sin(angle) * bobWeight * freeMotion;

        position += Vector3.up * (wave * bobHeight);

        Quaternion rotation =
            leanPivot.rotation * Quaternion.Euler(0f, 0f, wave * rollAngle);

        mainCamera.SetPositionAndRotation(position, rotation);
    }
}