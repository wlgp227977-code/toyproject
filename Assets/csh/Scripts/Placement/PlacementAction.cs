using System;
using UnityEngine;

[RequireComponent(typeof(PlayerPlacement), typeof(InstallableSpawner))]
public sealed class PlacementAction : MonoBehaviour, IEquipmentAction
{
    [SerializeField] private Material validMaterial, invalidMaterial;
    [SerializeField] private float rotationStep = 15;
    private PlayerPlacement placement;
    private InstallableSpawner spawner;
    private GameObject preview;
    private Renderer[] renderers;
    private Material lastMaterial;
    private float yaw;
    public event Action<EquipmentData, GameObject> Placed;
    private void Awake()
    {
        placement = GetComponent<PlayerPlacement>();
        spawner = GetComponent<InstallableSpawner>();
        if (spawner == null) spawner = gameObject.AddComponent<InstallableSpawner>();
    }
    [SerializeField] private string lastPlacementStatus = "Ready";
    public string LastPlacementStatus => lastPlacementStatus;
    public bool HasPlacementEvaluation { get; private set; }
    public bool CanPlace { get; private set; }
    public bool Supports(EquipmentData data) => data is IPlaceableData p && p.Placement != null;
    public void Tick(PlayerEquipment equipment, EquipmentInput input)
    {
        HasPlacementEvaluation = false;
        CanPlace = false;
        if (!(equipment.CurrentData is IPlaceableData data) || data.Placement == null) { lastPlacementStatus = "No Placement settings"; return; }
        var settings = data.Placement;
        yaw = Mathf.Repeat(yaw + Mathf.Sign(input.scroll) * (input.scroll == 0 ? 0 : rotationStep),360);
        if (preview == null && settings.previewPrefab != null)
        {
            preview = Instantiate(settings.previewPrefab);
            foreach (var collider in preview.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
            renderers = preview.GetComponentsInChildren<Renderer>(true);
            // Preview must be a visual-only prefab. Disable behaviours as an extra guard.
            foreach (var behaviour in preview.GetComponentsInChildren<MonoBehaviour>(true)) behaviour.enabled = false;
            foreach (var body in preview.GetComponentsInChildren<Rigidbody>(true)) { body.isKinematic = true; body.useGravity = false; body.detectCollisions = false; }
            lastMaterial = null;
        }
        bool hasPose = placement.Evaluate(settings, yaw, out Pose pose, out bool valid);
        string prefabError = spawner.GetValidationError(equipment.CurrentData, settings.deployedPrefab);
        valid &= prefabError == null;
        HasPlacementEvaluation = true;
        CanPlace = hasPose && valid;
        lastPlacementStatus = !hasPose ? placement.LastEvaluation
            : !valid ? (prefabError == null ? placement.LastEvaluation : prefabError + " | " + placement.LastEvaluation)
            : settings.previewPrefab == null ? "Ready (Preview Prefab missing; install possible)"
            : renderers == null || renderers.Length == 0 ? "Ready (Preview has no Renderer)"
            : placement.LastEvaluation;
        if (preview != null)
        {
            preview.SetActive(hasPose);
            if (hasPose) { preview.transform.SetPositionAndRotation(pose.position,pose.rotation); Paint(valid ? validMaterial : invalidMaterial); }
        }
        if (!input.pressed || !hasPose || !valid) return;
        var stock = equipment.Current;
        if (stock == null || stock.Count <= 0) return;
        EquipmentData selected = stock.Equipment;
        if (!spawner.TryInstall(selected, settings.deployedPrefab, pose, out var deployed))
        {
            CanPlace = false;
            lastPlacementStatus = "Installation failed";
            return;
        }
        if (!stock.TryConsume()) { CanPlace = false; lastPlacementStatus = "Stock consumption failed"; deployed.gameObject.SetActive(false); return; }
        InstallableRecovery.Bind(deployed, selected, equipment.transform);
        HasPlacementEvaluation = false;
        CanPlace = false;
        lastPlacementStatus = "Installed";
        Placed?.Invoke(selected, deployed.gameObject);
    }
    private void Paint(Material material)
    {
        if (material == null || material == lastMaterial) return;
        foreach (var renderer in renderers)
        {
            var materials = renderer.sharedMaterials;
            for (int i = 0; i < materials.Length; i++) materials[i] = material;
            renderer.sharedMaterials = materials;
        }
        lastMaterial = material;
    }
    public void Cancel()
    {
        HasPlacementEvaluation = false;
        CanPlace = false;
        lastPlacementStatus = "Ready";
        if (preview != null) { preview.SetActive(false); Destroy(preview); }
        preview = null; renderers = null; lastMaterial = null; yaw = 0;
    }
    private void OnDisable() => Cancel();
}
