using TMPro;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PlacementUI : MonoBehaviour
{
    [SerializeField] private PlayerEquipment equipment;
    [SerializeField] private PlacementAction placement;
    [SerializeField] private PlayerQuickSlot quickSlot;
    [SerializeField] private PlayerHealth health;
    [SerializeField] private GameObject contentRoot;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private TMP_Text controlText;
    [SerializeField] private bool showDebugReason;
    [SerializeField] private Color validColor = new Color(.55f, 1f, .65f);
    [SerializeField] private Color invalidColor = new Color(1f, .5f, .5f);
    private void Awake()
    {
        if (equipment != null)
        {
            if (placement == null) placement = equipment.GetComponent<PlacementAction>();
            if (quickSlot == null) quickSlot = equipment.GetComponent<PlayerQuickSlot>();
            if (health == null) health = equipment.GetComponent<PlayerHealth>();
        }
        Hide();
    }
    private void LateUpdate()
    {
        if (equipment == null || placement == null || !placement.isActiveAndEnabled ||
            Time.timeScale <= 0f || (quickSlot != null && !quickSlot.IsInputEnabled) ||
            (health != null && health.IsDead) || equipment.Current == null || equipment.Current.Count <= 0 ||
            !placement.Supports(equipment.CurrentData))
        { Hide(); return; }
        bool ready = placement.HasPlacementEvaluation;
        bool valid = ready && placement.CanPlace;
        string status = !ready ? "설치 위치 확인 중" : valid ? "설치 가능" : "설치할 수 없는 위치입니다";
        if (ready && !valid && showDebugReason) status += "\n" + placement.LastPlacementStatus;
        if (statusText != null)
        {
            if (statusText.text != status) statusText.text = status;
            statusText.color = !ready ? Color.white : valid ? validColor : invalidColor;
        }
        if (controlText != null)
        {
            string controls = valid ? "[좌클릭] 설치  [휠] 회전  [우클릭] 취소" : "[휠] 회전  [우클릭] 취소";
            if (controlText.text != controls) controlText.text = controls;
        }
        if (contentRoot != null && contentRoot != gameObject && !contentRoot.activeSelf) contentRoot.SetActive(true);
    }
    private void Hide()
    {
        if (statusText != null) statusText.text = string.Empty;
        if (controlText != null) controlText.text = string.Empty;
        if (contentRoot != null && contentRoot != gameObject && contentRoot.activeSelf) contentRoot.SetActive(false);
    }
    private void OnDisable() => Hide();
}
