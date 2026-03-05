using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DescriptionItem : MonoBehaviour
{
    [SerializeField] private Image iconImage;
    [SerializeField] private TextMeshProUGUI nameText;
    [SerializeField] private TextMeshProUGUI descriptionText;
    [SerializeField] private GameObject descriptionPanel;
    [SerializeField] private TextMeshProUGUI typeText;
    [SerializeField] private TextMeshProUGUI stackInfoText;

    private int currentAmount = 0;

    private void Awake()
    {

        if (descriptionPanel != null)
        {
            descriptionPanel.SetActive(false);
        }
    }

    public void Set_Description(InventoryItem item, int amount = 1)
    {
        if (item == null)
        {
            HideDescription();
            return;
        }

        currentAmount = amount;

        if (descriptionPanel != null)
        {
            descriptionPanel.SetActive(true);
        }

        if (iconImage != null)
        {
            if (item.itemIcon != null)
            {
                iconImage.sprite = item.itemIcon;
                iconImage.gameObject.SetActive(true);
            }
            else
            {
                iconImage.gameObject.SetActive(false);
            }
        }

        if (nameText != null)
        {
            nameText.text = item.itemName;
        }

        if (descriptionText != null)
        {
            descriptionText.text = !string.IsNullOrEmpty(item.itemDescription)
                ? item.itemDescription
                : "Нет описания";
        }

        if (typeText != null)
        {
            typeText.text = $"Тип: {item.itemType}";
        }

        if (stackInfoText != null)
        {
            if (item.isStackable)
            {
                stackInfoText.text = $"{amount}/{item.maxStackSize}";
            }
            else
            {
                stackInfoText.text = "1/1";
            }
        }

        Debug.Log($"Отображено описание предмета: {item.itemName} ({amount}/{item.maxStackSize})");
    }

    public void Set_Description(InventoryItem item)
    {
        Set_Description(item, 1);
    }

    public void HideDescription()
    {
        if (descriptionPanel != null)
        {
            descriptionPanel.SetActive(false);
        }

        if (nameText != null) nameText.text = "";
        if (descriptionText != null) descriptionText.text = "";
        if (typeText != null) typeText.text = "";
        if (stackInfoText != null) stackInfoText.text = "";

        Debug.Log("Описание скрыто");
    }
}