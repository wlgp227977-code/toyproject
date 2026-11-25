using UnityEngine;

[RequireComponent(typeof(Animator))]
public sealed class PlayerIK : MonoBehaviour
{
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private int ikLayerIndex;
    [Range(0,1)] public float HandIKAmount = 1;
    [Range(0,1)] public float ElbowIKAmount = 1;
    [Range(0,1)] public float leftHandBlend = 1, rightHandBlend = 1;
    [Range(0,1)] public float leftElbowBlend = 1, rightElbowBlend = 1;
    private Animator animator;
    private EquipmentRigReferences rig;
    private EquipmentIKProfile profile;
    private void Awake()
    {
        animator = GetComponent<Animator>();
        if (equipment == null) equipment = GetComponentInParent<PlayerEquipment>();
    }
    private void OnEnable()
    {
        if (equipment != null) equipment.Changed += Bind;
        Bind();
    }
    private void OnDisable()
    {
        if (equipment != null) equipment.Changed -= Bind;
        rig = null; profile = null;
    }
    private void Bind()
    {
        rig = equipment != null ? equipment.Rig : null;
        profile = equipment != null && equipment.CurrentData != null ? equipment.CurrentData.ikProfile : null;
        leftHandBlend = rightHandBlend = leftElbowBlend = rightElbowBlend = 1;
    }
    private void OnAnimatorIK(int layerIndex)
    {
        if (layerIndex != ikLayerIndex || !animator.isHuman) return;
        bool active = rig != null && profile != null;
        Hand(AvatarIKGoal.LeftHand, active ? rig.leftHand : null, active ? HandIKAmount * profile.leftHandWeight * leftHandBlend : 0);
        Hand(AvatarIKGoal.RightHand, active ? rig.rightHand : null, active ? HandIKAmount * profile.rightHandWeight * rightHandBlend : 0);
        Hint(AvatarIKHint.LeftElbow, active ? rig.leftElbow : null, active ? ElbowIKAmount * profile.leftElbowWeight * leftElbowBlend * leftHandBlend : 0);
        Hint(AvatarIKHint.RightElbow, active ? rig.rightElbow : null, active ? ElbowIKAmount * profile.rightElbowWeight * rightElbowBlend * rightHandBlend : 0);
    }
    private void Hand(AvatarIKGoal goal, Transform target, float weight)
    {
        weight = target == null ? 0 : Mathf.Clamp01(weight);
        animator.SetIKPositionWeight(goal, weight); animator.SetIKRotationWeight(goal, weight);
        if (target == null) return;
        animator.SetIKPosition(goal, target.position); animator.SetIKRotation(goal, target.rotation);
    }
    private void Hint(AvatarIKHint hint, Transform target, float weight)
    {
        animator.SetIKHintPositionWeight(hint, target == null ? 0 : Mathf.Clamp01(weight));
        if (target != null) animator.SetIKHintPosition(hint, target.position);
    }
}
