using System;
using UnityEngine;

[Serializable]
public sealed class WeaponMotionProfile
{
    public float swayAmount = .02f;
    public float swayRotation = 2;
    public float swaySmooth = 8;
    public float bobFrequency = 7;
    public float bobAmplitude = .015f;
    public float breathingFrequency = 1;
    public float breathingAmplitude = .003f;
    public float sprintBobMultiplier = 1.8f;
    [Range(0,1)] public float adsSwayMultiplier = .3f;
    [Range(0,1)] public float adsBobMultiplier = .2f;
    public float collisionDistance = .6f;
    public float collisionOffset = .25f;
    public float collisionSmooth = 12;
}
