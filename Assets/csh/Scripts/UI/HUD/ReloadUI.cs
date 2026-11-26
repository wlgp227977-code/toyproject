using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Presentation only. WeaponAmmoAction owns the reload timer and ammo transfer.
[DisallowMultipleComponent]
[RequireComponent(typeof(CanvasGroup))]
[DefaultExecutionOrder(200)]
public sealed class ReloadUI : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] private Transform playerRoot;
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private WeaponAmmoAction ammo;
    [SerializeField] private PlayerQuickSlot quickSlot;
    [SerializeField] private PlayerHealth health;

    [Header("UI (optional individual elements)")]
    [SerializeField] private Image progressBar;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text remainingText;
    [SerializeField] private TMP_Text percentText;
    [SerializeField] private string reloadLabel = "RELOADING";

    private CanvasGroup visibility;
    private float duration;
    private int lastTenths = -1, lastPercent = -1;
    private bool showing;

    private void Awake()
    {
        visibility = GetComponent<CanvasGroup>();
        visibility.interactable = false;
        visibility.blocksRaycasts = false;
        if (playerRoot == null && equipment != null) playerRoot = equipment.transform;
        if (playerRoot == null && ammo != null) playerRoot = ammo.transform;
        if (playerRoot != null)
        {
            if (equipment == null) equipment = playerRoot.GetComponent<PlayerEquipment>();
            if (ammo == null) ammo = playerRoot.GetComponent<WeaponAmmoAction>();
            if (quickSlot == null) quickSlot = playerRoot.GetComponent<PlayerQuickSlot>();
            if (health == null) health = playerRoot.GetComponent<PlayerHealth>();
        }
        if (equipment == null || ammo == null)
            Debug.LogWarning("ReloadUI: assign PlayerRoot or Equipment and Ammo.", this);
        Hide();
    }

    private void OnEnable()
    {
        if (ammo == null) return;
        ammo.ReloadStarted += OnReloadStarted;
        ammo.ReloadFinished += OnReloadEnded;
        ammo.ReloadCancelled += OnReloadEnded;
        if (ammo.IsReloading && equipment != null && equipment.CurrentData is WeaponData data)
            OnReloadStarted(data, false);
    }

    private void OnDisable()
    {
        if (ammo != null)
        {
            ammo.ReloadStarted -= OnReloadStarted;
            ammo.ReloadFinished -= OnReloadEnded;
            ammo.ReloadCancelled -= OnReloadEnded;
        }
        duration = 0f;
        Hide();
    }

    private void OnReloadStarted(WeaponData data, bool wasEmpty)
    {
        // Capture the same duration used by the ammo action when the reload begins.
        duration = data != null ? Mathf.Max(0f, data.reloadTime) : 0f;
        lastTenths = lastPercent = -1;
    }

    private void OnReloadEnded()
    {
        duration = 0f;
        Hide();
    }

    private void LateUpdate()
    {
        if (equipment == null || ammo == null || !ammo.isActiveAndEnabled || !ammo.IsReloading ||
            !(equipment.CurrentData is WeaponData data) || Time.timeScale <= 0f ||
            (quickSlot != null && !quickSlot.IsInputEnabled) || (health != null && health.IsDead))
        {
            Hide();
            return;
        }

        if (duration <= 0f) duration = Mathf.Max(0f, data.reloadTime);
        float remaining = ammo.ReloadRemaining;
        float progress = duration > .0001f ? Mathf.Clamp01(1f - remaining / duration) : 1f;
        if (!showing)
        {
            showing = true;
            visibility.alpha = 1f;
            if (statusText != null) statusText.text = reloadLabel;
        }
        if (progressBar != null) progressBar.fillAmount = progress;
        int tenths = Mathf.CeilToInt(remaining * 10f);
        if (remainingText != null && tenths != lastTenths)
            remainingText.text = (tenths / 10f).ToString("0.0") + "s";
        lastTenths = tenths;
        int percent = Mathf.FloorToInt(progress * 100f);
        if (percentText != null && percent != lastPercent) percentText.text = percent + "%";
        lastPercent = percent;
    }

    private void Hide()
    {
        if (visibility != null) visibility.alpha = 0f;
        if (showing && progressBar != null) progressBar.fillAmount = 0f;
        showing = false;
        lastTenths = lastPercent = -1;
    }
}
