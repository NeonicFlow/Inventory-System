using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] private int slotCount = 25;
    [SerializeField] private List<InventorySlot> slots;

    public event Action OnInventoryUpdated;
    public event Action<string> OnInventoryFull;

    private void Awake()
    {
        InitializeInventory();
    }

    private void InitializeInventory()
    {
        slots = new List<InventorySlot>();
        for (int i = 0; i < slotCount; i++)
        {
            slots.Add(new InventorySlot());
        }
    }

    public bool AddItem(InventoryItem itemToAdd, int quantity = 1)
    {
        if (itemToAdd == null) return false;

        int remainingQuantity = quantity;

        if (itemToAdd.isStackable)
        {
            foreach (var slot in slots)
            {
                if (!slot.IsEmpty && slot.Item == itemToAdd && !slot.IsFull)
                {
                    int spaceInStack = slot.Item.maxStackSize - slot.Amount;
                    int amountToAdd = Mathf.Min(spaceInStack, remainingQuantity);

                    slot.AddAmount(amountToAdd);
                    remainingQuantity -= amountToAdd;

                    if (remainingQuantity <= 0)
                    {
                        NotifyUpdate();
                        return true;
                    }
                }
            }
        }

        foreach (var slot in slots)
        {
            if (slot.IsEmpty)
            {
                int amountToAdd = itemToAdd.isStackable
                    ? Mathf.Min(itemToAdd.maxStackSize, remainingQuantity)
                    : 1;

                slot.SetItem(itemToAdd, amountToAdd);
                remainingQuantity -= amountToAdd;

                if (remainingQuantity <= 0)
                {
                    NotifyUpdate();
                    return true;
                }
            }
        }

        OnInventoryFull?.Invoke($"Не удалось добавить {itemToAdd.itemName}");
        NotifyUpdate();
        return false;
    }

    public bool RemoveItem(int slotIndex, int quantity = 1)
    {
        if (slotIndex < 0 || slotIndex >= slots.Count) return false;

        var slot = slots[slotIndex];
        if (slot.IsEmpty) return false;

        slot.RemoveAmount(quantity);
        NotifyUpdate();
        return true;
    }

    public bool RemoveItem(InventoryItem itemToRemove, int quantity = 1)
    {
        int remainingToRemove = quantity;

        for (int i = slots.Count - 1; i >= 0; i--)
        {
            var slot = slots[i];
            if (!slot.IsEmpty && slot.Item == itemToRemove)
            {
                if (slot.Amount <= remainingToRemove)
                {
                    remainingToRemove -= slot.Amount;
                    slot.ClearSlot();
                }
                else
                {
                    slot.RemoveAmount(remainingToRemove);
                    remainingToRemove = 0;
                }

                if (remainingToRemove <= 0)
                {
                    NotifyUpdate();
                    return true;
                }
            }
        }

        NotifyUpdate();
        return false;
    }

    public InventorySlot GetSlot(int index)
    {
        if (index >= 0 && index < slots.Count)
            return slots[index];
        return null;
    }

    public List<InventorySlot> GetAllSlots()
    {
        return slots;
    }

    private void NotifyUpdate()
    {
        OnInventoryUpdated?.Invoke();
    }

    public List<InventorySlot> GetSlotsByType(ItemType type)
    {
        List<InventorySlot> filteredSlots = new List<InventorySlot>();

        foreach (var slot in slots)
        {
            if (!slot.IsEmpty && slot.Item.itemType == type)
            {
                filteredSlots.Add(slot);
            }
        }

        return filteredSlots;
    }
}