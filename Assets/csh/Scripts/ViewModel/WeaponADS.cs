using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(30)]
[RequireComponent(typeof(PlayerEquipment), typeof(WeaponAmmoAction))]
public sealed class WeaponADS : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform gameplayAim;
    [SerializeField] private Transform adsPivot;
    [SerializeField] private Transform visualRecoilPivot;
    [Header("Wall ADS behaviour")]
    [SerializeField] private bool requireNewPressAfterWall = true;
    private bool waitForAimRelease;
    private EquipmentRaisePose raisePose;
    private PlayerEquipment equipment;
    private WeaponAmmoAction ammo;
    private PlayerQuickSlot quickSlot;
    private WeaponWallRetract wallRetract;
    private WeaponActionConstraint constraint;
    private Vector3 restPosition;
    private Vector3 targetOffset;
    private float restFov;
    private bool initialized;
    public bool IsAiming { get; private set; }
    public float Blend { get; private set; }

    private void Awake()
    {
        equipment = GetComponent<PlayerEquipment>();
        ammo = GetComponent<WeaponAmmoAction>();
        quickSlot = GetComponent<PlayerQuickSlot>();
        wallRetract = GetComponent<WeaponWallRetract>();
        constraint = GetComponent<WeaponActionConstraint>();
        raisePose = GetComponent<EquipmentRaisePose>();
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>(true);
        if (playerCamera == null) playerCamera = Camera.main;
        if (playerCamera == null || gameplayAim == null || adsPivot == null || adsPivot.parent == null)
        { Debug.LogWarning("Assign ADS camera, aim and pivot", this); enabled = false; return; }
        restPosition = adsPivot.localPosition;
        restFov = playerCamera.fieldOfView;
        initialized = true;
    }
    private void OnEnable()
    {
        equipment.Changed += Refresh;
        if (wallRetract != null) wallRetract.ADSObstructed += OnWallObstructed;
        waitForAimRelease = false;
        Refresh();
    }
    private void OnWallObstructed()
    {
        // Wall evaluation runs after ADS LateUpdate. Clear the gameplay state immediately;
        // the normal blend returns the visual pose and FOV smoothly on subsequent frames.
        IsAiming = false;
        if (requireNewPressAfterWall && Input.GetMouseButton(1)) waitForAimRelease = true;
    }
    private void OnDisable()
    {
        if (equipment != null) equipment.Changed -= Refresh;
        if (wallRetract != null) wallRetract.ADSObstructed -= OnWallObstructed;
        waitForAimRelease = false;
        if (!initialized) return;
        IsAiming = false; Blend = 0;
        if (adsPivot != null) adsPivot.localPosition = restPosition;
        if (playerCamera != null) playerCamera.fieldOfView = restFov;
    }
    private void Refresh()
    {
        if (!initialized) return;
        IsAiming = false; Blend = 0;
        adsPivot.localPosition = restPosition;
        targetOffset = Vector3.zero;
    }
    private void AlignSight(WeaponData data)
    {
        targetOffset = Vector3.zero;
        if (data == null || data.aimProfile == null) return;
        var p = data.aimProfile;
        targetOffset = p.fallbackADSOffset;
        Transform sight = equipment.Rig != null ? equipment.Rig.sightPoint : null;
        if (!p.autoAlignSight || sight == null || visualRecoilPivot == null ||
            visualRecoilPivot.parent != adsPivot || !sight.IsChildOf(visualRecoilPivot)) return;
        // Remove the live visual recoil transform, then solve translation in the current
        // procedural parent's coordinates. Remove existing ADS and wall offsets, too.
        Vector3 neutralSight = adsPivot.TransformPoint(visualRecoilPivot.InverseTransformPoint(sight.position));
        neutralSight -= adsPivot.parent.TransformVector(adsPivot.localPosition - restPosition);
        if (wallRetract != null) neutralSight -= wallRetract.WorldOffset;
        Vector3 desired = gameplayAim.TransformPoint(Vector3.forward * Mathf.Max(.05f, p.sightDistance));
        targetOffset = adsPivot.parent.InverseTransformVector(desired - neutralSight);
    }
    private void Update()
    {
        WeaponData data = equipment.CurrentData as WeaponData;
        bool input = quickSlot == null ? Time.timeScale > 0 : quickSlot.IsInputEnabled;
        bool held = Input.GetMouseButton(1);
        bool wallBlocked = wallRetract != null && wallRetract.BlocksADS;
        if (!held || !requireNewPressAfterWall) waitForAimRelease = false;
        else if (wallBlocked) waitForAimRelease = true;
        bool raising = raisePose != null && raisePose.IsRaising;
        IsAiming = data != null && input && !ammo.IsReloading && !wallBlocked &&
            !raising && !waitForAimRelease &&
            (constraint == null || !constraint.isActiveAndEnabled || constraint.CanAim) && held;
        float speed = data != null ? Mathf.Max(.01f, data.adsSpeed) : 10f;
        Blend = Mathf.MoveTowards(Blend, IsAiming ? 1f : 0f, speed * Time.deltaTime);
        float desired = data != null ? Mathf.Lerp(restFov, Mathf.Clamp(data.adsFOV, 1, 179), Blend) : restFov;
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, desired, 1f - Mathf.Exp(-speed * Time.deltaTime));
    }
    private void LateUpdate()
    {
        if (!initialized || Time.deltaTime <= 0f) return;
        AlignSight(equipment.CurrentData as WeaponData);
        adsPivot.localPosition = restPosition + targetOffset * Blend;
    }
}
