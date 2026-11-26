using System;
using UnityEngine;

public interface IPlaceableData { PlacementSettings Placement { get; } }

[Serializable]
public sealed class PlacementSettings
{
    public GameObject previewPrefab;
    public GameObject deployedPrefab;
    [Min(.1f)] public float distance = 3;
    [Range(0, 89)] public float maxGroundAngle = 15;
    // Offset from the ground hit to the prefab root (local axes).
    public Vector3 deployedLocalOffset;
    public Vector3 boundsCenter = new Vector3(0,.6f,0);
    public Vector3 boundsSize = new Vector3(2,1.18f,.5f);
    public LayerMask surfaceMask;
    public LayerMask rayMask = ~0;
    public LayerMask obstacleMask = ~0;
}
