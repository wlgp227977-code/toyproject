using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(WeaponGameplayRecoil))]
public sealed class WeaponGameplayRecoilEditor : Editor
{
    public override bool RequiresConstantRepaint() => Application.isPlaying;
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (!Application.isPlaying) return;
        Vector2 offset = ((WeaponGameplayRecoil)target).Offset;
        EditorGUILayout.LabelField("Runtime Pitch / Yaw", $"{offset.x:F2} / {offset.y:F2} deg");
    }
}
[CustomEditor(typeof(WeaponADS))]
public sealed class WeaponADSEditor : Editor
{
    public override bool RequiresConstantRepaint() => Application.isPlaying;
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (!Application.isPlaying) return;
        var a = (WeaponADS)target;
        EditorGUILayout.LabelField("Aiming", a.IsAiming.ToString());
        EditorGUILayout.LabelField("Blend", a.Blend.ToString("F2"));
    }
}
[CustomEditor(typeof(WeaponSpread))]
public sealed class WeaponSpreadEditor : Editor
{
    public override bool RequiresConstantRepaint() => Application.isPlaying;
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (!Application.isPlaying) return;
        var s = (WeaponSpread)target;
        EditorGUILayout.LabelField("Bloom", $"{s.Bloom:F2} deg");
        EditorGUILayout.LabelField("Spread angle", $"{s.CurrentAngle:F2} deg");
    }
}

[CustomEditor(typeof(WeaponVisualRecoil))]
public sealed class WeaponVisualRecoilEditor : Editor
{
    public override bool RequiresConstantRepaint() => Application.isPlaying;
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (!Application.isPlaying) return;
        var r = (WeaponVisualRecoil)target;
        EditorGUILayout.Vector3Field("Position offset (m)", r.PositionOffset);
        EditorGUILayout.Vector3Field("Rotation offset (deg)", r.RotationOffset);
    }
}
