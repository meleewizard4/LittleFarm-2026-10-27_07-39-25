using PolyAndCode.UI;
using UnityEngine;
using UnityEngine.UI;

public class CellItemData : MonoBehaviour, ICell
{
    public Text nameLabel;
    public Text desLabel;
    public Button sellButton;

    public void ConfigureCell(
        InventoryItems inventoryItem,
        int cellIndex,
        RecycableInventoryManager inventoryManager)
    {
        nameLabel.text = inventoryItem.Name;
        desLabel.text = inventoryItem.Description;

        if (sellButton == null)
        {
            return;
        }

        sellButton.onClick.RemoveAllListeners();
        sellButton.interactable = inventoryItem.Quantity > 0;
        sellButton.onClick.AddListener(() =>
            inventoryManager.SellCrop(inventoryItem.CropType, 1));
    }
}
