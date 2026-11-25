using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(WeaponAmmoAction))]
public sealed class WeaponAmmoActionEditor : Editor
{
    public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (!Application.isPlaying) return;
        var action = (WeaponAmmoAction)target;
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Runtime Weapon (Read Only)", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Reloading", action.IsReloading ? "Yes" : "No");
        EditorGUILayout.LabelField("Reload Remaining", $"{action.ReloadRemaining:F2} s");
    }
}

[CustomEditor(typeof(DemoDamageTarget))]
public sealed class DemoDamageTargetEditor : Editor
{
    public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (!Application.isPlaying) return;
        var damageTarget = (DemoDamageTarget)target;
        EditorGUILayout.LabelField("Runtime Health", $"{damageTarget.Health:F1} / {damageTarget.MaxHealth:F1}");
        EditorGUILayout.LabelField("Dead", damageTarget.IsDead ? "Yes" : "No");
    }
}
