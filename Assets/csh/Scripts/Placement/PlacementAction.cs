using System;
using UnityEngine;

[RequireComponent(typeof(PlayerPlacement))]
public sealed class PlacementAction : MonoBehaviour, IEquipmentAction
{
    [SerializeField] private Material validMaterial, invalidMaterial;
    [SerializeField] private float rotationStep = 15;
    private PlayerPlacement placement;
    private GameObject preview;
    private Renderer[] renderers;
    private Material lastMaterial;
    private float yaw;
    public event Action<EquipmentData, GameObject> Placed;
    private void Awake() => placement = GetComponent<PlayerPlacement>();
    public bool Supports(EquipmentData data) => data is IPlaceableData p && p.Placement != null;
    public void Tick(PlayerEquipment equipment, EquipmentInput input)
    {
        if (!(equipment.CurrentData is IPlaceableData data) || data.Placement == null) return;
        var settings = data.Placement;
        yaw = Mathf.Repeat(yaw + Mathf.Sign(input.scroll) * (input.scroll == 0 ? 0 : rotationStep),360);
        if (preview == null && settings.previewPrefab != null)
        {
            preview = Instantiate(settings.previewPrefab);
            foreach (var collider in preview.GetComponentsInChildren<Collider>(true)) collider.enabled = false;
            renderers = preview.GetComponentsInChildren<Renderer>(true);
            lastMaterial = null;
        }
        bool hasPose = placement.Evaluate(settings, yaw, out Pose pose, out bool valid);
        valid &= settings.deployedPrefab != null;
        if (preview != null)
        {
            preview.SetActive(hasPose);
            if (hasPose) { preview.transform.SetPositionAndRotation(pose.position,pose.rotation); Paint(valid ? validMaterial : invalidMaterial); }
        }
        if (!input.pressed || !hasPose || !valid) return;
        var stock = equipment.Current;
        var deployed = Instantiate(settings.deployedPrefab,pose.position,pose.rotation);
        if (!stock.TryConsume()) { Destroy(deployed); return; }
        Placed?.Invoke(stock.Equipment,deployed);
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
        if (preview != null) { preview.SetActive(false); Destroy(preview); }
        preview = null; renderers = null; lastMaterial = null; yaw = 0;
    }
    private void OnDisable() => Cancel();
}
