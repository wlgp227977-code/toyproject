using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class InteractionUI : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private GameObject promptRoot;
    [SerializeField] private TMP_Text promptText;

    [SerializeField ]private GameObject key_obj;

    [SerializeField] private Color availableColor = Color.white;
    [SerializeField] private Color blockedColor = new Color(1f, .65f, .35f);
    private void Awake()
    {
        if (health == null && interactor != null) health = interactor.GetComponentInParent<PlayerHealth>();
        if (promptRoot == null && promptText != null) promptRoot = promptText.gameObject;
        Hide();
    }
    private void LateUpdate()
    {
        if (interactor == null || !interactor.IsInputEnabled || (health != null && health.IsDead))
        { Hide(); return; }
        if (interactor.CurrentTarget is MonoBehaviour target && target != null && target.isActiveAndEnabled)
        {
            string prompt = interactor.CurrentPrompt;
            if (string.IsNullOrWhiteSpace(prompt)) { Hide(); return; }
            if (prompt.EndsWith(" 회수") || prompt.EndsWith(" 획득")) prompt += "하기";
            Show($"{prompt}", availableColor);
        }
        else if (!string.IsNullOrEmpty(interactor.CurrentBlockedReason))
        {
            Show(interactor.CurrentBlockedReason, blockedColor);
            key_obj.SetActive(false);
        }
            
        else Hide();
    }
    private void Show(string text, Color color)
    {
        if (promptText != null)
        {
            if (promptText.text != text) promptText.text = text;
            promptText.color = color;
        }
        if (promptRoot != null && promptRoot != gameObject && !promptRoot.activeSelf) promptRoot.SetActive(true);
        key_obj.SetActive(true);
    }
    private void Hide()
    {
        if (promptText != null) promptText.text = string.Empty;
        if (promptRoot != null && promptRoot != gameObject && promptRoot.activeSelf) promptRoot.SetActive(false);
        key_obj.SetActive(false);
    }
    private void OnDisable() => Hide();
}
