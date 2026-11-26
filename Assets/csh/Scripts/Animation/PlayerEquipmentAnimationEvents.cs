using UnityEngine;

// Optional Animator parameter bridge; Animator Controller states are authored in Unity.
[RequireComponent(typeof(Animator))]
public sealed class PlayerEquipmentAnimationEvents : MonoBehaviour
{
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private WeaponAmmoAction ammoAction;
    private Animator animator;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (equipment == null) equipment = GetComponentInParent<PlayerEquipment>();
        if (ammoAction == null) ammoAction = GetComponentInParent<WeaponAmmoAction>();
    }
    private void OnEnable()
    {
        if (equipment != null) equipment.Changed += Equipped;
        if (ammoAction != null)
        {
            ammoAction.ReloadStarted += ReloadStarted;
            ammoAction.ReloadFinished += ReloadEnded;
            ammoAction.ReloadCancelled += ReloadEnded;
            ammoAction.ShotRequested += Fired;
        }
        SetStyle();
        Bool("IsReloading", ammoAction != null && ammoAction.IsReloading);
    }
    private void OnDisable()
    {
        if (equipment != null) equipment.Changed -= Equipped;
        if (ammoAction != null)
        {
            ammoAction.ReloadStarted -= ReloadStarted;
            ammoAction.ReloadFinished -= ReloadEnded;
            ammoAction.ReloadCancelled -= ReloadEnded;
            ammoAction.ShotRequested -= Fired;
        }
    }
    private void Equipped() { SetStyle(); if (equipment.CurrentData != null) Trigger("Equip"); }
    private void SetStyle()
    {
        var weapon = equipment != null ? equipment.CurrentData as WeaponData : null;
        Bool("Is1HandedGun", weapon != null && weapon.isOneHanded);
        Bool("Is2HandedGun", weapon != null && !weapon.isOneHanded);
        Bool("HasEquipment", equipment != null && equipment.CurrentData != null);
    }
    private void ReloadStarted(WeaponData data, bool empty) { Bool("IsReloading", true); Bool("IsEmptyReload", empty); Trigger("Reload"); }
    private void ReloadEnded() { Bool("IsReloading", false); if (Has("Reload", AnimatorControllerParameterType.Trigger)) animator.ResetTrigger("Reload"); }
    private void Fired(WeaponData data, EquipmentRigReferences rig) => Trigger("Fire");
    private bool Has(string name, AnimatorControllerParameterType type)
    {
        if (animator.runtimeAnimatorController == null) return false;
        foreach (var p in animator.parameters) if (p.name == name && p.type == type) return true;
        return false;
    }
    private void Bool(string name, bool value) { if (Has(name, AnimatorControllerParameterType.Bool)) animator.SetBool(name,value); }
    private void Trigger(string name) { if (Has(name, AnimatorControllerParameterType.Trigger)) animator.SetTrigger(name); }
}
