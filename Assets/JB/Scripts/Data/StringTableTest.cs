using UnityEngine;

public class StringTableTest : MonoBehaviour
{
    private void Start()
    {
        Debug.Log(DataTableManager.StringTable.Get("ITEM_WALL_NAME"));

        Variables.Language = Languages.English;
        Debug.Log(DataTableManager.StringTable.Get("ITEM_WALL_NAME"));

        Variables.Language = Languages.Japanese;
        Debug.Log(DataTableManager.StringTable.Get("ITEM_WALL_NAME"));
    }
}
