using UnityEngine;
using UnityEngine.Animations.Rigging;

public class PlayerRifle : MonoBehaviour
{
    [Header("총과 파츠")]
    [SerializeField] private Transform rifleRoot;
    [SerializeField] private Transform muzzle;
    [SerializeField] private Transform rightGrip;
    [SerializeField] private Transform leftGrip;

    [Header("팔 IK")]
    [SerializeField] private Rig armsRig;
    [SerializeField] private Transform rightHandTarget;
    [SerializeField] private Transform leftHandTarget;
    [SerializeField] private Transform leftHandBone;
    [ContextMenu("현재 왼손목 자세를 LeftGrip에 복사")]
    private void CaptureLeftGrip()
    {
        if (leftGrip == null || leftHandBone == null)
            return;

        leftGrip.SetPositionAndRotation(leftHandBone.position, leftHandBone.rotation);
    }
    [Header("벽과 사격")]
    [SerializeField] private Transform clearanceOrigin;
    [SerializeField] private LayerMask worldMask;
    [SerializeField] private LayerMask targetMask;
    [SerializeField, Min(0.01f)] private float barrelRadius = 0.05f;
    [SerializeField, Min(0f)] private float maxPullback = 0.35f;
    [SerializeField, Min(0.01f)] private float returnSpeed = 1.5f;
    [SerializeField, Min(1f)] private float range = 150f;

    [Header("정조준")]
    [SerializeField] private Transform sightAnchor;
    [SerializeField] private float armsIKWeight;

    [SerializeField, Min(0.05f)] private float sightDistance = 0.22f;
    [SerializeField, Min(0.01f)] private float aimTime = 0.18f;

    private Quaternion hipLocalRotation;
    private float aimWeight;

    public float AimWeight => aimWeight;

    private float pullback;
    private void Awake()
    {
        hipLocalRotation = rifleRoot.localRotation;
    }
    public void Tick(bool armed, Vector3 eyePosition, Quaternion eyeRotation)
    {
        armsRig.weight = armed ? armsIKWeight : 0f;

        if (rifleRoot.gameObject.activeSelf != armed)
            rifleRoot.gameObject.SetActive(armed);

        if (!armed)
        {
            aimWeight = 0f;
            pullback = 0f;
            return;
        }

        bool aiming = sightAnchor != null && Input.GetMouseButton(1);
        float targetWeight = aiming ? 1f : 0f;

        aimWeight = Mathf.MoveTowards(
            aimWeight, targetWeight, Time.deltaTime / aimTime);

        UpdateAimPose(eyePosition, eyeRotation);
        bool blocked = UpdateWallPose();

        rightHandTarget.SetPositionAndRotation(rightGrip.position, rightGrip.rotation);
        leftHandTarget.SetPositionAndRotation(leftGrip.position, leftGrip.rotation);

        if (Input.GetMouseButtonDown(0) && !blocked)
            Fire();
    }
    private bool UpdateWallPose()
    {

        Vector3 start = clearanceOrigin.position;
        Vector3 toMuzzle = muzzle.position - start;
        float distance = toMuzzle.magnitude;

        if (distance < 0.001f)
            return true;

        Vector3 direction = toMuzzle / distance;
        bool blocked = Physics.CheckSphere(
            start, barrelRadius, worldMask, QueryTriggerInteraction.Ignore);

        float desired = 0f;

        if (blocked)
        {
            desired = maxPullback;
        }
        else if (Physics.SphereCast(
            start, barrelRadius, direction, out RaycastHit wall,
            distance, worldMask, QueryTriggerInteraction.Ignore))
        {
            blocked = true;
            desired = Mathf.Min(maxPullback, distance - wall.distance + 0.02f);
        }

        // 벽에 다가갈 때는 즉시 당기고, 벽에서 떨어질 때는 부드럽게 복귀한다.
        pullback = desired > pullback
            ? desired
            : Mathf.MoveTowards(pullback, desired, returnSpeed * Time.deltaTime);

        rifleRoot.position -= direction * Mathf.Min(pullback, distance);
        return blocked;
    }

    private void Fire()
    {
        Vector3 start = muzzle.position;
        Vector3 direction = muzzle.forward;
        int mask = worldMask.value | targetMask.value;

        if (Physics.Raycast(start, direction, out RaycastHit hit,
            range, mask, QueryTriggerInteraction.Ignore))
        {
            Debug.DrawLine(start, hit.point, Color.red, 1f);
            Debug.Log($"명중: {hit.collider.name}", hit.collider);
        }
        else
        {
            Debug.DrawRay(start, direction * range, Color.yellow, 1f);
        }
    }
    private void UpdateAimPose(Vector3 eyePosition, Quaternion eyeRotation)
    {
        // 네가 WeaponPivot에서 맞춘 기본 파지 자세로 시작한다.
        rifleRoot.localPosition = Vector3.zero;
        rifleRoot.localRotation = hipLocalRotation;

        if (sightAnchor == null || aimWeight <= 0f)
            return;

        Vector3 hipSightPosition = sightAnchor.position;
        Quaternion hipRotation = rifleRoot.rotation;

        // 조준기의 앞·위 방향이 카메라의 앞·위 방향과 일치하는 총 회전.
        Quaternion correction = eyeRotation * Quaternion.Inverse(sightAnchor.rotation);
        Quaternion aimRotation = correction * hipRotation;

        rifleRoot.rotation = Quaternion.Slerp(hipRotation, aimRotation, aimWeight);

        // 목표는 카메라 정면의 한 점이다.
        Vector3 aimSightPosition =
            eyePosition + eyeRotation * Vector3.forward * sightDistance;

        Vector3 desiredSightPosition =
            Vector3.Lerp(hipSightPosition, aimSightPosition, aimWeight);

        // 총을 회전한 뒤 달라진 렌즈 위치까지 보정한다.
        rifleRoot.position += desiredSightPosition - sightAnchor.position;
    }
    public void SetSupportGrip(Transform grip) => leftGrip = grip;
    public void SetMuzzle(Transform tip) => muzzle = tip;
}