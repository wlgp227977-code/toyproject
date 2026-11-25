using UnityEngine;

[DisallowMultipleComponent]
[DefaultExecutionOrder(-80)]
[RequireComponent(typeof(PlayerEquipment), typeof(WeaponAmmoAction))]
public sealed class WeaponADS : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform gameplayAim;
    [SerializeField] private Transform adsPivot;
    [SerializeField] private Transform visualRecoilPivot;
    private PlayerEquipment equipment;
    private WeaponAmmoAction ammo;
    private PlayerQuickSlot quickSlot;
    private WeaponWallRetract wallRetract;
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
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>(true);
        if (playerCamera == null) playerCamera = Camera.main;
        if (playerCamera == null || gameplayAim == null || adsPivot == null || adsPivot.parent == null)
        { Debug.LogWarning("Assign ADS camera, aim and pivot", this); enabled = false; return; }
        restPosition = adsPivot.localPosition;
        restFov = playerCamera.fieldOfView;
        initialized = true;
    }
    private void OnEnable() { equipment.Changed += Refresh; Refresh(); }
    private void OnDisable()
    {
        if (equipment != null) equipment.Changed -= Refresh;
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
        if (!(equipment.CurrentData is WeaponData data) || data.aimProfile == null) return;
        var p = data.aimProfile;
        targetOffset = p.fallbackADSOffset;
        Transform sight = equipment.Rig != null ? equipment.Rig.sightPoint : null;
        // Required layout: ADS -> VisualRecoil (neutral identity) -> WeaponMount -> sight.
        if (!p.autoAlignSight || sight == null || visualRecoilPivot == null ||
            visualRecoilPivot.parent != adsPivot || !sight.IsChildOf(visualRecoilPivot)) return;
        Vector3 neutralSight = adsPivot.TransformPoint(visualRecoilPivot.InverseTransformPoint(sight.position));
        if (wallRetract != null) neutralSight -= wallRetract.WorldOffset;
        Vector3 desired = gameplayAim.TransformPoint(Vector3.forward * Mathf.Max(.05f, p.sightDistance));
        targetOffset = adsPivot.parent.InverseTransformVector(desired - neutralSight);
    }
    private void Update()
    {
        WeaponData data = equipment.CurrentData as WeaponData;
        bool input = quickSlot == null ? Time.timeScale > 0 : quickSlot.IsInputEnabled;
        IsAiming = data != null && input && !ammo.IsReloading && Input.GetMouseButton(1);
        float speed = data != null ? Mathf.Max(.01f, data.adsSpeed) : 10f;
        Blend = Mathf.MoveTowards(Blend, IsAiming ? 1f : 0f, speed * Time.deltaTime);
        adsPivot.localPosition = restPosition + targetOffset * Blend;
        float desired = data != null ? Mathf.Lerp(restFov, Mathf.Clamp(data.adsFOV, 1, 179), Blend) : restFov;
        playerCamera.fieldOfView = Mathf.Lerp(playerCamera.fieldOfView, desired, 1f - Mathf.Exp(-speed * Time.deltaTime));
    }
}
