using UnityEngine;

public readonly struct WeaponShot
{
    public Vector3 Origin { get; }
    public Vector3 End { get; }
    public bool HasHit { get; }
    public RaycastHit Hit { get; }
    public float Damage { get; }

    public WeaponShot(Vector3 origin, Vector3 end, bool hasHit,
        RaycastHit hit, float damage)
    {
        Origin = origin;
        End = end;
        HasHit = hasHit;
        Hit = hit;
        Damage = damage;
    }
}
