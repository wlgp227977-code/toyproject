using System.Collections.Generic;
using UnityEngine;

// Bridges the existing team projectile APIs. Inventory consumption belongs to ThrowableAction.
public sealed class TeamThrowableLauncher : MonoBehaviour, IThrowableLauncher
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private Transform fallbackReleasePoint;
    [SerializeField] private Transform playerRoot;
    [SerializeField, Range(-45f, 45f)] private float angleOffset;
    [Header("Optional release obstruction check (environment only)")]
    [SerializeField] private LayerMask obstructionMask;
    [SerializeField, Min(0.01f)] private float releaseRadius = 0.06f;
    [Header("Runtime debug")]
    [SerializeField] private string lastLaunchStatus = "Ready";

    private readonly Dictionary<GameObject, List<GameObject>> pools = new();

    private void Awake()
    {
        if (playerRoot == null) playerRoot = transform;
        if (playerCamera == null) playerCamera = GetComponentInChildren<Camera>(true);
        if (playerCamera == null) playerCamera = Camera.main;
    }

    public bool TryLaunch(ThrowableData data, EquipmentRigReferences rig)
    {
        if (data == null || playerCamera == null || data.throwForce <= 0f ||
            float.IsNaN(data.throwForce) || float.IsInfinity(data.throwForce))
            return Fail("Check throwable data, camera and throw force.");

        Transform release = rig != null && rig.releasePoint != null
            ? rig.releasePoint : fallbackReleasePoint;
        GameObject prefab = data.thrownPrefab;
        if (release == null || prefab == null || !prefab.activeSelf ||
            prefab.GetComponent<Rigidbody>() == null || !HasSolidCollider(prefab))
            return Fail("Assign release point and active projectile prefab with root Rigidbody and solid Collider.");

        if (!MatchesType(data, prefab))
            return Fail("Throwable Type does not match the enabled team script on the projectile root.");

        Vector3 position = release.position;
        if (obstructionMask.value != 0)
        {
            Vector3 origin = playerCamera.transform.position;
            Vector3 delta = position - origin;
            if (Physics.CheckSphere(position, releaseRadius, obstructionMask, QueryTriggerInteraction.Ignore) ||
                (delta.sqrMagnitude > 0.000001f && Physics.SphereCast(origin, releaseRadius,
                    delta.normalized, out _, delta.magnitude, obstructionMask, QueryTriggerInteraction.Ignore)))
                return Fail("Release point obstructed.");
        }

        Vector3 forward = playerCamera.transform.forward;
        float pitch = Mathf.Asin(Mathf.Clamp(forward.y, -1f, 1f)) * Mathf.Rad2Deg;
        float angle = Mathf.Clamp(pitch + angleOffset, -89f, 89f);
        // Team Throw() methods project the direction onto the horizontal plane.
        Vector3 horizontal = Vector3.ProjectOnPlane(forward, Vector3.up);
        if (horizontal.sqrMagnitude < 0.0001f)
            horizontal = Vector3.ProjectOnPlane(playerRoot.forward, Vector3.up);
        if (horizontal.sqrMagnitude < 0.0001f) horizontal = Vector3.forward;
        horizontal.Normalize();

        GameObject instance = Rent(prefab, position);
        instance.transform.SetPositionAndRotation(position, Quaternion.identity);
        instance.SetActive(true);
        // Do not change the existing team physics/deployment behavior.
        if (instance.TryGetComponent<ImpactGrenade>(out var grenade))
            grenade.Throw(position, horizontal, data.throwForce, angle);
        else if (instance.TryGetComponent<SlowTrap>(out var slowTrap))
            slowTrap.Throw(position, horizontal, data.throwForce, angle);
        else if (instance.TryGetComponent<SpikeTrap>(out var spikeTrap))
            spikeTrap.Throw(position, horizontal, data.throwForce, angle);
        else
        {
            instance.SetActive(false);
            return Fail("Projectile script missing on instance.");
        }
        // Reapply after Throw: traps switch which child colliders are active.
        IgnoreOwnerCollisions(instance);
        if (instance.TryGetComponent<SlowTrap>(out var recoverable))
            InstallableRecovery.Bind(recoverable, data, playerRoot);
        lastLaunchStatus = "Launched: " + data.name;
        return true;
    }

    private static bool HasSolidCollider(GameObject prefab)
    {
        foreach (Collider c in prefab.GetComponentsInChildren<Collider>(true))
            if (c.enabled && !c.isTrigger) return true;
        return false;
    }

    private static bool MatchesType(ThrowableData data, GameObject prefab)
    {
        var grenade = prefab.GetComponent<ImpactGrenade>();
        var slow = prefab.GetComponent<SlowTrap>();
        var spike = prefab.GetComponent<SpikeTrap>();
        int count = (grenade != null ? 1 : 0) + (slow != null ? 1 : 0) + (spike != null ? 1 : 0);
        if (count != 1) return false;
        switch (data.throwableType)
        {
            case ThrowableType.Grenade: return grenade != null && grenade.enabled;
            case ThrowableType.SlowTrap: return slow != null && slow.enabled;
            case ThrowableType.SpikeTrap: return spike != null && spike.enabled;
            case ThrowableType.Trap: return (slow != null && slow.enabled) || (spike != null && spike.enabled);
            default: return false;
        }
    }

    private GameObject Rent(GameObject prefab, Vector3 position)
    {
        if (!pools.TryGetValue(prefab, out var pool))
        {
            pool = new List<GameObject>();
            pools.Add(prefab, pool);
        }
        for (int i = pool.Count - 1; i >= 0; i--)
        {
            GameObject item = pool[i];
            if (item == null) { pool.RemoveAt(i); continue; }
            if (!item.activeSelf) return item;
        }
        GameObject created = Instantiate(prefab, position, Quaternion.identity);
        pool.Add(created);
        return created;
    }

    private void IgnoreOwnerCollisions(GameObject instance)
    {
        foreach (Collider projectile in instance.GetComponentsInChildren<Collider>())
        foreach (Collider owner in playerRoot.GetComponentsInChildren<Collider>())
            if (projectile.enabled && owner.enabled && projectile != owner)
                Physics.IgnoreCollision(projectile, owner, true);
    }

    private bool Fail(string reason)
    {
        lastLaunchStatus = reason;
        Debug.LogWarning(reason, this);
        return false;
    }

    private void OnDestroy()
    {
        foreach (var pool in pools.Values)
        foreach (GameObject item in pool)
            if (item != null) Destroy(item);
        pools.Clear();
    }
}
