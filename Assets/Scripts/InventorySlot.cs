using System;
using UnityEngine;

[Serializable]
public class InventorySlot
{
    [SerializeField] private InventoryItem item;
    [SerializeField] private int amount;

    public InventoryItem Item => item;
    public int Amount => amount;
    public bool IsEmpty => item == null;
    public bool IsFull => !IsEmpty && amount >= item.maxStackSize;

    public InventorySlot()
    {
        item = null;
        amount = 0;
    }

    public void SetItem(InventoryItem newItem, int count = 1)
    {
        item = newItem;
        amount = count;
    }

    public void AddAmount(int count = 1)
    {
        if (!IsEmpty && item.isStackable)
        {
            amount = Mathf.Min(amount + count, item.maxStackSize);
        }
    }

    public void RemoveAmount(int count = 1)
    {
        amount -= count;
        if (amount <= 0)
        {
            ClearSlot();
        }
    }

    public void ClearSlot()
    {
        item = null;
        amount = 0;
    }

    public bool CanAddItem(InventoryItem itemToAdd)
    {
        if (IsEmpty) return true;
        if (item == itemToAdd && item.isStackable && amount < item.maxStackSize) return true;
        return false;
    }
}