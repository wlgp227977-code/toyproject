using UnityEngine;

[RequireComponent(typeof(WeaponAmmoAction))]
public sealed class WeaponDamageApplier : MonoBehaviour
{
    private WeaponAmmoAction ammoAction;
    private void Awake() => ammoAction = GetComponent<WeaponAmmoAction>();
    private void OnEnable() => ammoAction.ShotResolved += Apply;
    private void OnDisable() => ammoAction.ShotResolved -= Apply;

    private void Apply(WeaponShot shot)
    {
        if (!shot.HasHit || shot.Hit.collider == null ||
            shot.Damage <= 0f || float.IsNaN(shot.Damage) || float.IsInfinity(shot.Damage))
            return;

        foreach (var component in shot.Hit.collider.GetComponentsInParent<MonoBehaviour>())
        {
            if (component != null && component.isActiveAndEnabled &&
                component is IDamageable receiver)
            {
                receiver.OnDamage(shot.Damage, shot.Hit.point, shot.Hit.normal);
                return;
            }
        }
    }
}
