using TMPro;
using UnityEngine;

public sealed class InteractionUI : MonoBehaviour
{
    [SerializeField] private PlayerInteractor interactor;
    [SerializeField] private TMP_Text promptText;

    private void Awake()
    {
        promptText.gameObject.SetActive(false);
    }

    private void LateUpdate()
    {
        bool canRetrieve =
            interactor != null &&
            interactor.isActiveAndEnabled &&
            interactor.CurrentTarget is InstallableRecovery &&
            Time.timeScale > 0f;

        if (canRetrieve)
        {
            promptText.text = "[F] 회수하기";
        }

        if (promptText.gameObject.activeSelf != canRetrieve)
        {
            promptText.gameObject.SetActive(canRetrieve);
        }
    }

    private void OnDisable()
    {
        if (promptText != null)
            promptText.gameObject.SetActive(false);
    }
}