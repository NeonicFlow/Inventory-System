using UnityEngine;
using UnityEngine.UI;

public class ItemTooltip : MonoBehaviour
{
    [SerializeField] private GameObject tooltipPanel;
    [SerializeField] private Text itemNameText;
    [SerializeField] private Text itemTypeText;
    [SerializeField] private Text itemDescriptionText;

    private static ItemTooltip instance;

    public static void Show(InventoryItem item)
    {
        if (instance == null) return;

        instance.itemNameText.text = item.itemName;
        instance.itemTypeText.text = $"“ËÔ: {item.itemType}";
        instance.itemDescriptionText.text = item.itemDescription;

        instance.gameObject.SetActive(true);
    }

    public static void Hide()
    {
        if (instance == null) return;
        instance.gameObject.SetActive(false);
    }
}