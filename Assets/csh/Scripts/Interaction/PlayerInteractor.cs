using System;
using UnityEngine;

public sealed class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField, Min(.1f)] private float interactionDistance = 3;
    [SerializeField] private LayerMask interactionMask = ~0;
    private RaycastHit[] hits = new RaycastHit[16];
    private bool inputEnabled = true;
    public IInteractable CurrentTarget { get; private set; }
    public string CurrentPrompt => CurrentTarget is MonoBehaviour b && b != null ? CurrentTarget.InteractionPrompt : string.Empty;
    private void Awake() { if (playerCamera == null) playerCamera = Camera.main; }
    public void SetInputEnabled(bool value)
    {
        inputEnabled = value;
        if (!value) CurrentTarget = null;
    }
    private void Update()
    {
        if (!inputEnabled || Time.timeScale <= 0) { CurrentTarget = null; return; }
        Detect();
        if (Input.GetKeyDown(interactKey)) TryInteract();
    }
    private void Detect()
    {
        CurrentTarget = null;
        if (playerCamera == null) return;
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(.5f,.5f,0));
        int count;
        while (true)
        {
            count = Physics.RaycastNonAlloc(ray, hits, interactionDistance, interactionMask, QueryTriggerInteraction.Collide);
            if (count < hits.Length) break;
            Array.Resize(ref hits, hits.Length * 2);
        }
        float nearest = float.PositiveInfinity;
        bool nearestSolid = false;
        for (int i = 0; i < count; i++)
        {
            var hit = hits[i];
            hits[i] = default;
            var collider = hit.collider;
            if (collider == null || collider.transform.IsChildOf(transform)) continue;
            // Only a recoverable installed object's trigger may be selected. Other triggers
            // (mission volumes, enemy sensors, etc.) neither block nor become targets.
            IInteractable candidate = collider.isTrigger
                ? collider.GetComponentInParent<InstallableRecovery>()
                : collider.GetComponentInParent<IInteractable>();
            bool usable = candidate is MonoBehaviour b && b != null && b.isActiveAndEnabled && candidate.CanInteract(this);
            if (collider.isTrigger && !usable) continue;
            bool solid = !collider.isTrigger;
            if (hit.distance > nearest || (hit.distance == nearest && nearestSolid)) continue;
            nearest = hit.distance;
            nearestSolid = solid;
            CurrentTarget = usable ? candidate : null;
        }
    }
    public void TryInteract()
    {
        if (!inputEnabled || !isActiveAndEnabled || Time.timeScale <= 0) return;
        Detect();
        if (CurrentTarget is MonoBehaviour b && b != null && b.isActiveAndEnabled && CurrentTarget.CanInteract(this)) CurrentTarget.Interact(this);
        Detect();
    }
    private void OnDisable() => CurrentTarget = null;
}
