using System;
using UnityEngine;

[Serializable]
public sealed class GameplayRecoilProfile
{
    [Min(0)] public float pitchPerShot = 1.4f;
    [Min(0)] public float yawPerShot = .5f;
    [Min(0)] public float maxPitch = 18f;
    [Min(0)] public float maxYaw = 5f;
    [Min(0)] public float recoveryDelay = .12f;
    [Min(0)] public float recoveryDegreesPerSecond = 28f;
    [Range(0, 1)] public float adsMultiplier = .7f;
}

[Serializable]
public sealed class VisualRecoilProfile
{
    // Velocity impulses: metres/second and degrees/second, not displacements.
    public Vector3 positionImpulse = new Vector3(0, 0, -.65f);
    public Vector3 rotationImpulse = new Vector3(-60, 8, 12);
    public Vector3 cameraRotationImpulse = new Vector3(-12f, 2f, 5f);
    [Min(0)] public float maxPosition = .08f;
    [Min(0)] public float maxRotation = 8f;
    [Min(0)] public float maxCameraRotation = 1.5f;
    [Range(1, 500)] public float stiffness = 130f;
    [Range(0, 60)] public float damping = 18f;
    [Range(0, 1)] public float adsMultiplier = .5f;
}

[Serializable]
public sealed class WeaponSpreadProfile
{
    [Range(0, 20)] public float hipAngle = 1.5f;
    [Range(0, 20)] public float adsAngle = .15f;
    [Range(0, 20)] public float bloomPerShot = .2f;
    [Range(0, 20)] public float maxBloom = 2.5f;
    [Min(0)] public float recoveryDelay = .12f;
    [Min(0)] public float recoveryPerSecond = 5f;
    [Range(0, 1)] public float adsBloomMultiplier = .5f;
}

[Serializable]
public sealed class WeaponAimProfile
{
    // Stable origin relative to GameplayRecoilPivot. Zero = aim origin.
    public Vector3 logicalMuzzleOffset = Vector3.zero;
    public bool autoAlignSight = true;
    [Min(.05f)] public float sightDistance = .35f;
    public Vector3 fallbackADSOffset = new Vector3(-.25f, .25f, 0);
}
