using UnityEngine;

[DefaultExecutionOrder(1000)]
public sealed class WeaponTracer : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private WeaponAmmoAction ammoAction;
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private LineRenderer line;

    [Header("Camera")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private Camera weaponCamera;

    [Header("Settings")]
    [SerializeField, Min(0.01f)]
    private float visibleTime = 0.05f;

    [SerializeField]
    private bool followMuzzleWhileVisible = false;

    private Transform muzzle;
    private Vector3 shotOrigin;
    private Vector3 shotEnd;

    private float hideAt;
    private bool pendingShot;

    private void Awake()
    {
        if (ammoAction == null)
            ammoAction = GetComponentInParent<WeaponAmmoAction>();

        if (equipment == null)
            equipment = GetComponentInParent<PlayerEquipment>();

        if (line == null)
            line = GetComponent<LineRenderer>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (line == null)
            return;

        line.useWorldSpace = true;
        line.positionCount = 2;
        line.enabled = false;
    }

    private void OnEnable()
    {
        if (ammoAction != null)
            ammoAction.ShotResolved += Show;
    }

    private void OnDisable()
    {
        if (ammoAction != null)
            ammoAction.ShotResolved -= Show;

        pendingShot = false;

        if (line != null)
            line.enabled = false;
    }

    private void Show(WeaponShot shot)
    {
        if (line == null)
            return;

        muzzle = equipment != null && equipment.Rig != null
            ? equipment.Rig.muzzle
            : null;

        shotOrigin = shot.Origin;
        shotEnd = shot.End;

        pendingShot = true;
        hideAt = Time.time + visibleTime;
    }

    private void LateUpdate()
    {
        if (line == null)
            return;

        if (pendingShot)
        {
            line.SetPosition(0, GetVisualOrigin());
            line.SetPosition(1, shotEnd);

            line.enabled = true;
            pendingShot = false;
        }
        else if (line.enabled && Time.time >= hideAt)
        {
            line.enabled = false;
        }
        else if (line.enabled && followMuzzleWhileVisible)
        {
            line.SetPosition(0, GetVisualOrigin());
        }
    }

    private Vector3 GetVisualOrigin()
    {
        Vector3 origin = muzzle != null
            ? muzzle.position
            : shotOrigin;

        if (mainCamera == null || weaponCamera == null)
            return origin;

        // WeaponCamera 기준 화면 좌표
        Vector3 viewport =
            weaponCamera.WorldToViewportPoint(origin);

        if (viewport.z <= 0f)
            return origin;

        viewport.z = Mathf.Max(
            viewport.z,
            mainCamera.nearClipPlane + 0.01f
        );

        // MainCamera 기준 월드 좌표로 변환
        return mainCamera.ViewportToWorldPoint(viewport);
    }
}