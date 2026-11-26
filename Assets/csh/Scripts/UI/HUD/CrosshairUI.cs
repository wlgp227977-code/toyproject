using UnityEngine;

// Projects the gameplay spread cone onto the HUD. Does not sample input or perform raycasts.
[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform), typeof(CanvasGroup))]
[DefaultExecutionOrder(200)]
public sealed class CrosshairUI : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform playerRoot;
    [SerializeField] private Camera gameplayCamera;
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private WeaponSpread spread;
    [SerializeField] private WeaponADS ads;
    [SerializeField] private WeaponAmmoAction ammo;
    [SerializeField] private WeaponActionConstraint constraint;
    [SerializeField] private PlayerQuickSlot quickSlot;
    [SerializeField] private PlayerHealth health;

    [Header("Direct children: centered anchors and pivots")]
    [SerializeField] private RectTransform top;
    [SerializeField] private RectTransform bottom;
    [SerializeField] private RectTransform left;
    [SerializeField] private RectTransform right;

    [Header("Visibility")]
    [SerializeField] private bool showCrosshair = true;
    [SerializeField] private bool hideWhileADS = true;
    [SerializeField, Range(0f, 1f)] private float adsBlendThreshold = .05f;
    [SerializeField] private bool hideWhileReloading = true;
    [SerializeField] private bool hideWhenAimConstrained = true;

    [Header("Gap in local UI units (center to inner edge)")]
    [SerializeField, Min(0f)] private float minGap = 4f;
    [SerializeField, Min(0f)] private float maxGap = 100f;
    [SerializeField, Min(0f)] private float spreadMultiplier = 1f;
    [SerializeField, Min(0f)] private float gapSmooth = 20f;

    private RectTransform root;
    private Canvas canvas;
    private CanvasGroup visibility;
    private Vector2 gap;
    private bool showing;
    private bool valid;

    private void Awake()
    {
        root = GetComponent<RectTransform>();
        visibility = GetComponent<CanvasGroup>();
        visibility.interactable = false;
        visibility.blocksRaycasts = false;
        canvas = GetComponentInParent<Canvas>();
        if (canvas != null) canvas = canvas.rootCanvas;
        if (playerRoot == null && equipment != null) playerRoot = equipment.transform;
        if (playerRoot == null && spread != null) playerRoot = spread.transform;
        if (playerRoot != null)
        {
            if (equipment == null) equipment = playerRoot.GetComponent<PlayerEquipment>();
            if (spread == null) spread = playerRoot.GetComponent<WeaponSpread>();
            if (ads == null) ads = playerRoot.GetComponent<WeaponADS>();
            if (ammo == null) ammo = playerRoot.GetComponent<WeaponAmmoAction>();
            if (constraint == null) constraint = playerRoot.GetComponent<WeaponActionConstraint>();
            if (quickSlot == null) quickSlot = playerRoot.GetComponent<PlayerQuickSlot>();
            if (health == null) health = playerRoot.GetComponent<PlayerHealth>();
        }
        // Do not auto-select the overlay weapon camera: its ADS FOV is not the shot projection.
        valid = equipment != null && spread != null && gameplayCamera != null && canvas != null &&
            canvas.renderMode != RenderMode.WorldSpace && ValidArm(top) && ValidArm(bottom) &&
            ValidArm(left) && ValidArm(right) && top != bottom && top != left && top != right &&
            bottom != left && bottom != right && left != right;
        if (!valid) Debug.LogWarning("CrosshairUI: assign PlayerRoot, MainCamera, screen-space Canvas and four distinct direct child arms.", this);
        Hide();
    }

    private bool ValidArm(RectTransform arm) => arm != null && arm.parent == root;

    public void SetCrosshairEnabled(bool value)
    {
        showCrosshair = value;
        if (!value) Hide();
    }

    private void OnDisable() => Hide();

    private void LateUpdate()
    {
        if (!valid || !showCrosshair || gameplayCamera == null || gameplayCamera.orthographic ||
            equipment == null || !(equipment.CurrentData is WeaponData) || Time.timeScale <= 0f ||
            (health != null && health.IsDead) || (quickSlot != null && !quickSlot.IsInputEnabled) ||
            (hideWhileADS && ads != null && ads.isActiveAndEnabled && (ads.IsAiming || ads.Blend > adsBlendThreshold)) ||
            (hideWhileReloading && ammo != null && ammo.IsReloading) ||
            (hideWhenAimConstrained && constraint != null && constraint.isActiveAndEnabled && !constraint.CanAim))
        {
            Hide();
            return;
        }

        // Sample the same angular spread used by WeaponHitscanResolver (half-angle).
        float angle = spread != null && spread.isActiveAndEnabled ? Mathf.Clamp(spread.CurrentAngle, 0f, 45f) : 0f;
        float tanFov = Mathf.Tan(Mathf.Clamp(gameplayCamera.fieldOfView, 1f, 179f) * .5f * Mathf.Deg2Rad);
        float radiusPixels = .5f * gameplayCamera.pixelHeight * Mathf.Tan(angle * Mathf.Deg2Rad) / tanFov;
        if (!TryLocalRadius(radiusPixels, out Vector2 radius)) { Hide(); return; }
        float lo = Mathf.Max(0f, minGap), hi = Mathf.Max(lo, maxGap);
        Vector2 target = new Vector2(Mathf.Clamp(radius.x * spreadMultiplier, lo, hi),
                                    Mathf.Clamp(radius.y * spreadMultiplier, lo, hi));
        if (!showing || gapSmooth <= 0f) gap = target;
        else gap = Vector2.Lerp(gap, target, 1f - Mathf.Exp(-gapSmooth * Time.deltaTime));

        // Each bar uses center pivot: account for half its length to align its inner edge.
        top.anchoredPosition = new Vector2(0f, gap.y + top.rect.height * .5f);
        bottom.anchoredPosition = new Vector2(0f, -gap.y - bottom.rect.height * .5f);
        left.anchoredPosition = new Vector2(-gap.x - left.rect.width * .5f, 0f);
        right.anchoredPosition = new Vector2(gap.x + right.rect.width * .5f, 0f);
        if (!showing) { visibility.alpha = 1f; showing = true; }
    }

    private bool TryLocalRadius(float pixels, out Vector2 radius)
    {
        radius = Vector2.zero;
        if (canvas == null || root == null) return false;
        Camera uiCamera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        if (canvas.renderMode == RenderMode.ScreenSpaceCamera && uiCamera == null) return false;
        Vector2 center = gameplayCamera.pixelRect.center;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(root, center, uiCamera, out Vector2 local) ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(root, center + Vector2.right * pixels, uiCamera, out Vector2 x) ||
            !RectTransformUtility.ScreenPointToLocalPointInRectangle(root, center + Vector2.up * pixels, uiCamera, out Vector2 y)) return false;
        radius = new Vector2(Mathf.Abs(x.x - local.x), Mathf.Abs(y.y - local.y));
        return true;
    }

    private void Hide()
    {
        if (visibility != null) visibility.alpha = 0f;
        showing = false;
    }
}
