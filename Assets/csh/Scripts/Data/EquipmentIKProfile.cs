using System;
using UnityEngine;

[Serializable]
public struct EquipmentLocalPose
{
    public Vector3 position;
    public Vector3 rotation;
}

[Serializable]
public sealed class EquipmentIKProfile
{
    public EquipmentLocalPose hipPose;
    public EquipmentLocalPose sprintPose;
    public EquipmentLocalPose lowReadyPose;
    public EquipmentLocalPose highReadyPose;
    [Range(0, 1)] public float rightHandWeight = 1;
    [Range(0, 1)] public float leftHandWeight = 1;
    [Range(0, 1)] public float rightElbowWeight = 1;
    [Range(0, 1)] public float leftElbowWeight = 1;
    [Range(0, 1)] public float spineWeight = 1;
    [Range(0, 1)] public float shoulderWeight = .5f;
    [Min(0)] public float blendSpeed = 12;
}
