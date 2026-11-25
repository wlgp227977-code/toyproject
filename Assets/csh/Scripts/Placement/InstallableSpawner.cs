using System.Collections.Generic;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class InstallableSpawner : MonoBehaviour
{
    private readonly Dictionary<GameObject, List<InstallableItem>> pools = new();
    private Transform inactiveRoot;

    public bool CanSpawn(EquipmentData data, GameObject prefab) => GetValidationError(data, prefab) == null;

    public string GetValidationError(EquipmentData data, GameObject prefab)
    {
        if (data == null) return "No equipment data";
        if (prefab == null) return "Deployed Prefab missing";
        var item = prefab.GetComponent<InstallableItem>();
        if (item == null) return "Deployed Prefab root needs InstallableItem";
        if (!item.enabled) return "InstallableItem disabled";
        bool solid = false;
        foreach (var collider in prefab.GetComponentsInChildren<Collider>(true))
            if (collider.enabled && !collider.isTrigger) { solid = true; break; }
        if (!solid) return "Deployed Prefab needs enabled non-trigger Collider";
        if (data is TurretData && item is AutoTurret) return null;
        if (data is BarricadeData && (item is Barricade || item is ReinforceWall)) return null;
        return "Deployed Prefab type does not match EquipmentData";
    }

    public bool TryInstall(EquipmentData data, GameObject prefab, Pose pose, out InstallableItem item)
    {
        item = null;
        if (!CanSpawn(data, prefab)) return false;
        var rented = Rent(prefab);
        if (rented is AutoTurret turret && data is TurretData turretData)
            turret.Configure(turretData);
        if (rented is ReinforceWall wall && data is BarricadeData wallData)
            wall.ConfigureMaxHealth(wallData.maxHealth);
        rented.Install(pose.position, pose.rotation);
        if (!rented.isActiveAndEnabled || !rented.IsInstalled)
        {
            rented.gameObject.SetActive(false);
            return false;
        }
        item = rented;
        return true;
    }

    private InstallableItem Rent(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out var pool))
        {
            pool = new List<InstallableItem>();
            pools.Add(prefab, pool);
        }
        for (int i = pool.Count - 1; i >= 0; i--)
        {
            if (pool[i] == null) { pool.RemoveAt(i); continue; }
            if (!pool[i].gameObject.activeSelf) return pool[i];
        }
        // Prevent OnEnable before the initial installation pose and data are set.
        if (inactiveRoot == null)
        {
            var staging = new GameObject("InstallablePool_Staging");
            staging.SetActive(false);
            inactiveRoot = staging.transform;
        }
        var instance = Instantiate(prefab, inactiveRoot);
        instance.SetActive(false);
        instance.transform.SetParent(null, true);
        var item = instance.GetComponent<InstallableItem>();
        pool.Add(item);
        return item;
    }

    private void OnDestroy()
    {
        foreach (var pool in pools.Values)
            foreach (var item in pool)
                if (item != null) Destroy(item.gameObject);
        if (inactiveRoot != null) Destroy(inactiveRoot.gameObject);
        pools.Clear();
    }
}
