using UnityEngine;

public sealed class WeaponTracer : MonoBehaviour
{
    [SerializeField] private WeaponAmmoAction ammoAction;
    [SerializeField] private LineRenderer line;
    [SerializeField, Min(.01f)] private float visibleTime = .05f;
    private float hideAt;

    private void Awake()
    {
        if (ammoAction == null) ammoAction = GetComponentInParent<WeaponAmmoAction>();
        if (line == null) line = GetComponent<LineRenderer>();
        if (line == null) return;
        line.useWorldSpace = true;
        line.positionCount = 2;
        line.enabled = false;
    }

    private void OnEnable()
    {
        if (ammoAction != null) ammoAction.ShotResolved += Show;
    }
    private void OnDisable()
    {
        if (ammoAction != null) ammoAction.ShotResolved -= Show;
        if (line != null) line.enabled = false;
    }
    private void Show(WeaponShot shot)
    {
        if (line == null) return;
        line.SetPosition(0, shot.Origin);
        line.SetPosition(1, shot.End);
        line.enabled = true;
        hideAt = Time.time + Mathf.Max(.01f, visibleTime);
    }
    private void Update()
    {
        if (line != null && line.enabled && Time.time >= hideAt) line.enabled = false;
    }
}
