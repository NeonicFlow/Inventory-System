using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;

public class InventorySlotUI : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI quantityText;
    [SerializeField] private Image highlightImage;
    [SerializeField] private Button removeButton;

    public DescriptionItem descriptionItem;
    private int slotIndex;
    private InventoryManager inventory;
    private InventorySlot currentSlot;

    private void Awake()
    {
        if (removeButton != null)
        {
            removeButton.onClick.AddListener(OnRemoveButtonClicked);
        }

        if (highlightImage != null)
        {
            highlightImage.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        if (descriptionItem == null)
        {
            descriptionItem = FindFirstObjectByType<DescriptionItem>();
            if (descriptionItem == null)
            {
                Debug.LogError("DescriptionItem не найден на сцене!");
            }
        }
    }

    public void Initialize(int index, InventoryManager inv)
    {
        slotIndex = index;
        inventory = inv;
    }

    public void UpdateSlot(InventorySlot slot)
    {
        currentSlot = slot;

        if (slot == null || slot.IsEmpty)
        {
            if (iconImage != null) iconImage.gameObject.SetActive(false);
            if (quantityText != null) quantityText.gameObject.SetActive(false);
            if (removeButton != null) removeButton.gameObject.SetActive(false);
        }
        else
        {
            if (iconImage != null)
            {
                iconImage.gameObject.SetActive(true);
                iconImage.sprite = slot.Item.itemIcon;
                iconImage.color = Color.white;
            }

            if (quantityText != null)
            {
                if (slot.Item.isStackable && slot.Amount > 1)
                {
                    quantityText.gameObject.SetActive(true);
                    quantityText.text = slot.Amount.ToString();
                }
                else
                {
                    quantityText.gameObject.SetActive(false);
                }
            }

            if (removeButton != null)
            {
                removeButton.gameObject.SetActive(true);
            }
        }
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            OnLeftClick();
        }
        else if (eventData.button == PointerEventData.InputButton.Right)
        {
            OnRightClick();
        }
    }

    private void OnLeftClick()
    {
        Debug.Log($"Левый клик по слоту {slotIndex}");
    }

    private void OnRightClick()
    {
        Debug.Log($"Правый клик по слоту {slotIndex}");
        OnRemoveButtonClicked();
    }

    private void OnRemoveButtonClicked()
    {
        if (inventory != null)
        {
            inventory.RemoveItem(slotIndex, 1);
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (highlightImage != null)
        {
            highlightImage.gameObject.SetActive(true);
        }

        if (currentSlot != null && !currentSlot.IsEmpty)
        {
            descriptionItem.Set_Description(currentSlot.Item, currentSlot.Amount);
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (highlightImage != null)
        {
            highlightImage.gameObject.SetActive(false);
        }

        if (descriptionItem != null)
        {
            descriptionItem.HideDescription();
        }
    }
}