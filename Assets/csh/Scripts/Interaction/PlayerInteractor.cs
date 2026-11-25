using UnityEngine;

public sealed class PlayerInteractor : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private KeyCode interactKey = KeyCode.F;
    [SerializeField, Min(.1f)] private float interactionDistance = 3;
    [SerializeField] private LayerMask interactionMask = ~0;
    public IInteractable CurrentTarget { get; private set; }
    public string CurrentPrompt => CurrentTarget is MonoBehaviour b && b != null ? CurrentTarget.InteractionPrompt : string.Empty;
    private void Awake() { if (playerCamera == null) playerCamera = Camera.main; }
    private void Update()
    {
        if (Time.timeScale <= 0) { CurrentTarget = null; return; }
        Detect();
        if (Input.GetKeyDown(interactKey)) TryInteract();
    }
    private void Detect()
    {
        CurrentTarget = null;
        if (playerCamera == null) return;
        Ray ray = playerCamera.ViewportPointToRay(new Vector3(.5f,.5f,0));
        if (!Physics.Raycast(ray, out RaycastHit hit, interactionDistance, interactionMask, QueryTriggerInteraction.Ignore)) return;
        var target = hit.collider.GetComponentInParent<IInteractable>();
        if (target is MonoBehaviour b && b != null && b.isActiveAndEnabled && target.CanInteract(this)) CurrentTarget = target;
    }
    public void TryInteract()
    {
        if (!isActiveAndEnabled || Time.timeScale <= 0) return;
        Detect();
        if (CurrentTarget is MonoBehaviour b && b != null && b.isActiveAndEnabled && CurrentTarget.CanInteract(this)) CurrentTarget.Interact(this);
        Detect();
    }
    private void OnDisable() => CurrentTarget = null;
}
