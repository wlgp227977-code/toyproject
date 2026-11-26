using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class NotificationUI : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private GameObject contentRoot;
    [SerializeField] private TMP_Text messageText;
    [SerializeField, Min(.1f)] private float duration = 1.5f;
    private float remaining;
    private void Awake()
    {
        if (health == null && interactor != null) health = interactor.GetComponentInParent<PlayerHealth>();
        if (contentRoot == null && messageText != null) contentRoot = messageText.gameObject;
    }
    private void OnEnable()
    {
        if (interactor != null) interactor.InteractionBlocked += Show;
        Hide();
    }
    private void OnDisable()
    {
        if (interactor != null) interactor.InteractionBlocked -= Show;
        Hide();
    }
    public void Show(string message)
    {
        if (!isActiveAndEnabled || string.IsNullOrWhiteSpace(message) || Time.timeScale <= 0f ||
            (health != null && health.IsDead)) return;
        if (messageText != null) messageText.text = message;
        if (contentRoot != null && contentRoot != gameObject) contentRoot.SetActive(true);
        remaining = Mathf.Max(.1f, duration);
    }
    private void Update()
    {
        if (remaining <= 0f) return;
        if (Time.timeScale <= 0f || (health != null && health.IsDead) ||
            (interactor != null && !interactor.IsInputEnabled)) { Hide(); return; }
        remaining -= Time.deltaTime;
        if (remaining <= 0f) Hide();
    }
    private void Hide()
    {
        remaining = 0f;
        if (messageText != null) messageText.text = string.Empty;
        if (contentRoot != null && contentRoot != gameObject && contentRoot.activeSelf) contentRoot.SetActive(false);
    }
}
