using UnityEngine;

[CreateAssetMenu(fileName = "InventoryItem", menuName = "Scriptable Objects/InventoryItem")]


public class InventoryItem : ScriptableObject
{
    public string ItemName;
    [TextArea] public string ItemDescription;
    public int ItemValue;
}
