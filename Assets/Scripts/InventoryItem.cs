using UnityEngine;

[CreateAssetMenu(fileName = "New Item", menuName = "Inventory System/Item Data")]
public class InventoryItem : ScriptableObject
{
    public string itemName;
    public ItemType itemType;
    public Sprite itemIcon;

    public bool isStackable;
    public int maxStackSize = 99;
    public string itemDescription;
}