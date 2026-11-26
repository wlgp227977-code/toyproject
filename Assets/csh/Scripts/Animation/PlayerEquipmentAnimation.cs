using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class PlayerEquipmentAnimation : MonoBehaviour
{
    [SerializeField] private PlayerEquipment equipment;
    [Tooltip("Use different placeholder clips for each state in the base controller.")]
    [SerializeField] private EquipmentAnimationSet placeholders = new EquipmentAnimationSet();
    private Animator animator;
    private RuntimeAnimatorController original;
    private AnimatorOverrideController overrides;
    private readonly List<KeyValuePair<AnimationClip, AnimationClip>> pairs = new List<KeyValuePair<AnimationClip, AnimationClip>>();
    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (equipment == null) equipment = GetComponentInParent<PlayerEquipment>();
        original = animator.runtimeAnimatorController;
        if (original == null || original is AnimatorOverrideController) return;
        overrides = new AnimatorOverrideController(original);
        animator.runtimeAnimatorController = overrides;
    }
    private void OnEnable() { if (equipment != null) equipment.Changed += Refresh; Refresh(); }
    private void OnDisable() { if (equipment != null) equipment.Changed -= Refresh; }
    private void OnDestroy()
    {
        if (overrides != null) { if (animator != null && animator.runtimeAnimatorController == overrides) animator.runtimeAnimatorController = original; Destroy(overrides); }
    }
    private void Refresh()
    {
        if (overrides == null) return;
        var set = equipment != null && equipment.CurrentData != null ? equipment.CurrentData.animationSet : null;
        overrides.GetOverrides(pairs);
        for (int i = 0; i < pairs.Count; i++)
        {
            var key = pairs[i].Key;
            pairs[i] = new KeyValuePair<AnimationClip, AnimationClip>(key, Replacement(key, set) ?? key);
        }
        overrides.ApplyOverrides(pairs);
    }
    private AnimationClip Replacement(AnimationClip clip, EquipmentAnimationSet set)
    {
        if (set == null || placeholders == null) return null;
        if (clip == placeholders.idle) return set.idle;
        if (clip == placeholders.gripPose) return set.gripPose;
        if (clip == placeholders.sprint) return set.sprint;
        if (clip == placeholders.equip) return set.equip;
        if (clip == placeholders.unequip) return set.unequip;
        if (clip == placeholders.use) return set.use;
        if (clip == placeholders.tacticalReload) return set.tacticalReload;
        if (clip == placeholders.emptyReload) return set.emptyReload;
        if (clip == placeholders.fire) return set.fire;
        if (clip == placeholders.inspect) return set.inspect;
        return null;
    }
}
