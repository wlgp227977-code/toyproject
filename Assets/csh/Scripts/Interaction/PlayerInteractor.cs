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
    public string CurrentBlockedReason { get; private set; } = string.Empty;
    public KeyCode InteractionKey => interactKey;
    public bool IsInputEnabled => inputEnabled && isActiveAndEnabled && Time.timeScale > 0f;
    public event Action<string> InteractionBlocked;
    private void ClearTarget()
    {
        CurrentTarget = null;
        CurrentBlockedReason = string.Empty;
    }
    public string CurrentPrompt => CurrentTarget is MonoBehaviour b && b != null ? CurrentTarget.InteractionPrompt : string.Empty;
    private void Awake() { if (playerCamera == null) playerCamera = Camera.main; }
    public void SetInputEnabled(bool value)
    {
        inputEnabled = value;
        if (!value) ClearTarget();
    }
    private void Update()
    {
        if (!IsInputEnabled) { ClearTarget(); return; }
        Detect();
        if (Input.GetKeyDown(interactKey)) TryInteract();
    }
    private void Detect()
    {
        ClearTarget();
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
            // Only known pickup/recovery triggers participate. Mission/sensor triggers are ignored.
            IInteractable candidate = collider.GetComponentInParent<IInteractable>();
            if (collider.isTrigger)
            {
                candidate = collider.GetComponentInParent<InstallableRecovery>();
                if (candidate == null) candidate = collider.GetComponentInParent<WorldItemPickup>();
                if (candidate == null) candidate = collider.GetComponentInParent<WorldBarricadePickup>();
            }
            bool active = candidate is MonoBehaviour b && b != null && b.isActiveAndEnabled;
            bool usable = active && candidate.CanInteract(this);
            string blocked = !usable && active && candidate is IInteractionBlockReason reason
                ? reason.GetBlockReason(this) : string.Empty;
            if (collider.isTrigger && !usable && string.IsNullOrEmpty(blocked)) continue;
            bool solid = !collider.isTrigger;
            if (hit.distance > nearest || (hit.distance == nearest && nearestSolid)) continue;
            nearest = hit.distance;
            nearestSolid = solid;
            CurrentTarget = usable ? candidate : null;
            CurrentBlockedReason = blocked ?? string.Empty;
        }
    }
    public void TryInteract()
    {
        if (!inputEnabled || !isActiveAndEnabled || Time.timeScale <= 0) return;
        Detect();
        if (CurrentTarget is MonoBehaviour b && b != null && b.isActiveAndEnabled && CurrentTarget.CanInteract(this))
            CurrentTarget.Interact(this);
        else if (!string.IsNullOrEmpty(CurrentBlockedReason))
            InteractionBlocked?.Invoke(CurrentBlockedReason);
        Detect();
    }
    private void OnDisable() => ClearTarget();
}
