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
    [Header("Procedural motion")]
    [Min(0)] public float bobRotation = 1.5f;
    [Min(.01f)] public float bobSmooth = 12f;
    [Min(0)] public float breathingRotation = .25f;
    [Range(0,1)] public float adsBreathingMultiplier = .2f;
    [Range(0,1)] public float crouchBobMultiplier = .55f;
    public Vector3 sprintPosition = new Vector3(.10f, -.12f, -.08f);
    public Vector3 sprintRotation = new Vector3(25f, -12f, 15f);
    [Min(.01f)] public float sprintTransitionSpeed = 7f;
    // Legacy collision settings retained; WeaponWallRetract owns collision.
    public float collisionDistance = .6f;
    public float collisionOffset = .25f;
    public float collisionSmooth = 12;
}
