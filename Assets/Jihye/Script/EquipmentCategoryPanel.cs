using UnityEngine;
using UnityEngine.UI;

public class EquipmentCategoryPanel : MonoBehaviour
{
    [Header("왼쪽 카테고리 버튼 (List 아래)")]
    [SerializeField] Button mainWeaponButton;
    [SerializeField] Button throwableButton;
    [SerializeField] Button turretButton;

    [Header("오른쪽 세부 List")]
    [SerializeField] GameObject mainWeaponList;
    [SerializeField] GameObject throwableList;
    [SerializeField] GameObject turretList;

    [Header("옵션")]
    [SerializeField] bool autoSelectFirst = true;   // 카테고리를 바꾸면 첫 번째 무기를 자동 선택

    void Awake()
    {
        mainWeaponButton.onClick.AddListener(() => Show(mainWeaponList));
        throwableButton.onClick.AddListener(() => Show(throwableList));
        turretButton.onClick.AddListener(() => Show(turretList));
    }

    void Start()
    {
        Show(mainWeaponList);   // 시작할 때 기본으로 보여줄 목록
    }

    void Show(GameObject target)
    {
        mainWeaponList.SetActive(target == mainWeaponList);
        throwableList.SetActive(target == throwableList);
        turretList.SetActive(target == turretList);

        if (autoSelectFirst)
        {
            var first = target.GetComponentInChildren<Button>(false);
            if (first != null) first.onClick.Invoke();
        }
    }
}