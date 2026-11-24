using UnityEngine;

[DefaultExecutionOrder(-100)]
public class DataTableManager : MonoBehaviour
{
    [Header("String Table CSV")]
    [SerializeField] private TextAsset koreanCSV;
    [SerializeField] private TextAsset englishCSV;
    [SerializeField] private TextAsset japaneseCSV;

    public static StringTable StringTable { get; private set; }

    private void Awake()
    {
        StringTable = new StringTable();

        StringTable.Load(Languages.Korean, koreanCSV);
        StringTable.Load(Languages.English, englishCSV);
        StringTable.Load(Languages.Japanese, japaneseCSV);
    }
}
