using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(PlayerHealth))]
public sealed class PlayerHealthEditor : Editor
{
    private float testDamage = 30f;
    public override bool RequiresConstantRepaint() => EditorApplication.isPlaying;

    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();
        if (!Application.isPlaying) return;

        var health = (PlayerHealth)target;
        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Runtime Health (Read Only)", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("Health", $"{health.Health:F1} / {health.MaxHealth:F1}");
        Rect rect = EditorGUILayout.GetControlRect();
        EditorGUI.ProgressBar(rect, Mathf.Clamp01(health.Health / health.MaxHealth),
            $"{health.Health:F1} / {health.MaxHealth:F1}");
        EditorGUILayout.LabelField("Dead", health.IsDead ? "Yes" : "No");
        testDamage = Mathf.Max(0f, EditorGUILayout.FloatField("Test Damage", testDamage));
        using (new EditorGUI.DisabledScope(health.IsDead || testDamage <= 0f))
        {
            if (GUILayout.Button("Apply Test Damage"))
                health.OnDamage(testDamage, health.transform.position, -health.transform.forward);
        }
    }
}
