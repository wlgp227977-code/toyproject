using System.Collections.Generic;
using UnityEngine;

// Adapter for the existing team-owned ImpactGrenade component.
// Does not implement damage, explosion or inventory logic.
public sealed class ImpactGrenadeLauncher : MonoBehaviour, IThrowableLauncher
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform fallbackReleasePoint;
    [SerializeField] private Transform playerRoot;
    [SerializeField, Range(-45f, 45f)] private float angleOffset = 0f;

    private readonly Dictionary<GameObject, List<ImpactGrenade>> pools = new();

    private void Awake()
    {
        if (playerCamera == null) playerCamera = Camera.main;
        if (playerRoot == null) playerRoot = transform;
    }

    public bool TryLaunch(ThrowableData data, EquipmentRigReferences rig)
    {
        if (data == null || data.throwableType != ThrowableType.Grenade ||
            data.throwForce <= 0f || playerCamera == null)
            return false;

        GameObject prefab = data.thrownPrefab;
        Transform release = rig != null && rig.releasePoint != null
            ? rig.releasePoint : fallbackReleasePoint;

        // ImpactGrenade caches its Rigidbody in Awake; require an active prefab root.
        if (release == null || prefab == null || !prefab.activeSelf ||
            prefab.GetComponent<ImpactGrenade>() == null ||
            prefab.GetComponent<Rigidbody>() == null ||
            prefab.GetComponentInChildren<Collider>() == null)
        {
            Debug.LogWarning("Check grenade prefab, Rigidbody, Collider and release point.", this);
            return false;
        }

        ImpactGrenade grenade = Rent(prefab);
        Vector3 direction = playerCamera.transform.forward;
        float pitch = Mathf.Asin(Mathf.Clamp(direction.y, -1f, 1f)) * Mathf.Rad2Deg;
        float angle = Mathf.Clamp(pitch + angleOffset, -89f, 89f);

        grenade.transform.SetPositionAndRotation(release.position, Quaternion.identity);
        grenade.gameObject.SetActive(true);
        IgnoreOwnerCollisions(grenade);
        grenade.Throw(release.position, direction, data.throwForce, angle);
        return true;
    }

    private ImpactGrenade Rent(GameObject prefab)
    {
        if (!pools.TryGetValue(prefab, out var pool))
        {
            pool = new List<ImpactGrenade>();
            pools.Add(prefab, pool);
        }

        for (int i = pool.Count - 1; i >= 0; i--)
        {
            ImpactGrenade candidate = pool[i];
            if (candidate == null) { pool.RemoveAt(i); continue; }
            if (!candidate.gameObject.activeSelf) return candidate;
        }

        // Spawn in world space, not under WeaponMount or the player.
        ImpactGrenade created = Instantiate(prefab).GetComponent<ImpactGrenade>();
        pool.Add(created);
        return created;
    }

    private void IgnoreOwnerCollisions(ImpactGrenade grenade)
    {
        Collider[] projectileColliders = grenade.GetComponentsInChildren<Collider>();
        Collider[] ownerColliders = playerRoot.GetComponentsInChildren<Collider>();

        foreach (Collider projectile in projectileColliders)
        foreach (Collider owner in ownerColliders)
        {
            if (projectile.enabled && owner.enabled && projectile != owner)
                Physics.IgnoreCollision(projectile, owner, true);
        }
    }

    private void OnDestroy()
    {
        foreach (var pool in pools.Values)
        foreach (ImpactGrenade grenade in pool)
            if (grenade != null) Destroy(grenade.gameObject);

        pools.Clear();
    }
}
