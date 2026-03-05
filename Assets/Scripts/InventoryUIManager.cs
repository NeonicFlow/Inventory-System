using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUIManager : MonoBehaviour
{
    [SerializeField] private InventoryManager inventory;
    [SerializeField] private GameObject slotPrefab;
    [SerializeField] private Transform slotsContainer;

    [SerializeField] private Button showAllButton;
    [SerializeField] private Button showWeaponsButton;
    [SerializeField] private Button showPotionsButton;
    [SerializeField] private Button showFoodButton;
    [SerializeField] private Button showMaterialsButton;
    [SerializeField] private Button showCoinButton;
    [SerializeField] private TMP_Dropdown itemDropdown;
    [SerializeField] private Button addSelectedItemButton;
    [SerializeField] private TMP_InputField quantityInputField;

    [SerializeField] private List<InventoryItem> availableItems;

    private List<InventorySlotUI> slotUIs = new List<InventorySlotUI>();
    private ItemType? currentFilter = null;

    private void Start()
    {
        CreateSlots();
        SetupButtons();
        SetupDropdown();

        inventory.OnInventoryUpdated += RefreshUI;
        inventory.OnInventoryFull += ShowInventoryFullMessage;

        RefreshUI();
    }

    private void CreateSlots()
    {
        foreach (Transform child in slotsContainer)
        {
            Destroy(child.gameObject);
        }
        slotUIs.Clear();

        var allSlots = inventory.GetAllSlots();
        for (int i = 0; i < allSlots.Count; i++)
        {
            GameObject slotObj = Instantiate(slotPrefab, slotsContainer);
            InventorySlotUI slotUI = slotObj.GetComponent<InventorySlotUI>();

            if (slotUI != null)
            {
                slotUI.Initialize(i, inventory);
                slotUIs.Add(slotUI);
            }
        }
    }

    private void SetupButtons()
    {
        if (showAllButton != null)
            showAllButton.onClick.AddListener(() => SetFilter(null));

        if (showWeaponsButton != null)
            showWeaponsButton.onClick.AddListener(() => SetFilter(ItemType.Weapon));

        if (showPotionsButton != null)
            showPotionsButton.onClick.AddListener(() => SetFilter(ItemType.Potion));

        if (showFoodButton != null)
            showFoodButton.onClick.AddListener(() => SetFilter(ItemType.Food));

        if (showMaterialsButton != null)
            showMaterialsButton.onClick.AddListener(() => SetFilter(ItemType.Material));

        if (showCoinButton != null)
            showCoinButton.onClick.AddListener(() => SetFilter(ItemType.Money));

        if (addSelectedItemButton != null)
        {
            addSelectedItemButton.onClick.AddListener(AddSelectedItem);
        }
    }

    private void SetupDropdown()
    {
        if (itemDropdown == null) return;

        itemDropdown.ClearOptions();

        List<string> itemNames = new List<string>();

        foreach (InventoryItem item in availableItems)
        {
            if (item != null)
            {
                itemNames.Add($"{item.itemName} ({item.itemType})");
            }
        }

        itemDropdown.AddOptions(itemNames);

        itemDropdown.onValueChanged.AddListener(OnDropdownValueChanged);
    }

    private void OnDropdownValueChanged(int index)
    {
        Debug.Log($"Выбран предмет: {availableItems[index].itemName}");
    }

    private void AddSelectedItem()
    {
        if (itemDropdown == null || availableItems.Count == 0) return;

        int selectedIndex = itemDropdown.value;

        if (selectedIndex >= 0 && selectedIndex < availableItems.Count)
        {
            InventoryItem selectedItem = availableItems[selectedIndex];

            if (selectedItem != null)
            {
                int quantity = 1;

                if (quantityInputField != null)
                {
                    if (int.TryParse(quantityInputField.text, out int inputQuantity))
                    {
                        quantity = inputQuantity;
                    }
                }

                if (!selectedItem.isStackable)
                {
                    quantity = 1;
                }

                inventory.AddItem(selectedItem, quantity);
                Debug.Log($"Добавлен предмет: {selectedItem.itemName} x{quantity}");
            }
        }
    }

    private void SetFilter(ItemType? filter)
    {
        currentFilter = filter;
        RefreshUI();
    }

    private void RefreshUI()
    {
        var allSlots = inventory.GetAllSlots();

        for (int i = 0; i < slotUIs.Count; i++)
        {
            if (i < allSlots.Count)
            {
                bool shouldShow = true;

                if (currentFilter.HasValue && !allSlots[i].IsEmpty)
                {
                    shouldShow = allSlots[i].Item.itemType == currentFilter.Value;
                }

                slotUIs[i].gameObject.SetActive(shouldShow);
                slotUIs[i].UpdateSlot(allSlots[i]);
            }
        }
    }

    private void ShowInventoryFullMessage(string message)
    {
        Debug.LogWarning($"[Инвентарь] {message}");
    }

    private void OnDestroy()
    {
        if (inventory != null)
        {
            inventory.OnInventoryUpdated -= RefreshUI;
            inventory.OnInventoryFull -= ShowInventoryFullMessage;
        }

        if (itemDropdown != null)
        {
            itemDropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
        }
    }
}