using UnityEngine;
using UnityEngine.UI;

public class FarmShopCanvasUI : MonoBehaviour
{
    [Header("Panel")]
    [SerializeField] private GameObject shopPanel;
    [SerializeField] private GameObject backpackContent;
    [SerializeField] private GameObject cropsContent;
    [SerializeField] private GameObject toolsContent;

    [Header("Text")]
    [SerializeField] private Text goldText;
    [SerializeField] private Text cropInfoText;
    [SerializeField] private Text upgradeInfoText;
    [SerializeField] private Text upgradeButtonText;

    [Header("Gameplay")]
    [SerializeField] private PlayerFarmController playerFarmController;
    [SerializeField] private RecycableInventoryManager inventoryManager;



    private CropType selectedCrop = CropType.Carrot;


    private void Start()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }

        ShowCropsTab();
        RefreshUI();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.B))
        {
            ToggleShop();
        }

        if (shopPanel != null && shopPanel.activeSelf)
        {
            RefreshGold();
            RefreshUpgradeInfo();
        }
    }

    public void ToggleShop()
    {
        Debug.Log("Toggling shop panel.");
        if (shopPanel == null)
        {
            return;
        }

        shopPanel.SetActive(!shopPanel.activeSelf);

        if (shopPanel.activeSelf)
        {
            RefreshUI();
        }
    }

    public void CloseShop()
    {
        if (shopPanel != null)
        {
            shopPanel.SetActive(false);
        }
    }

    public void ShowBackpackTab()
    {
        SetActiveTab(backpackContent);
    }

    public void ShowCropsTab()
    {
        SetActiveTab(cropsContent);
    }

    public void ShowToolsTab()
    {
        SetActiveTab(toolsContent);
    }

    public void SelectCarrot()
    {
        SelectCrop(CropType.Carrot);
    }

    public void SelectTomato()
    {
        SelectCrop(CropType.Tomato);
    }

    public void SelectCorn()
    {
        SelectCrop(CropType.Corn);
    }

    public void PlantSelectedCrop()
    {
        if (playerFarmController == null)
        {
            Debug.LogError("Chưa gán PlayerFarmController trong Inspector.");
            return;
        }

        playerFarmController.selectedCrop = selectedCrop;
        playerFarmController.PlantSelectedCrop();

        RefreshUI();
    }

    public void UpgradeFarm()
    {
        if (playerFarmController == null)
        {
            Debug.LogError("Chưa gán PlayerFarmController trong Inspector.");
            return;
        }

        playerFarmController.TryUpgradeFarm();
        RefreshUI();
    }

    public void SellSelectedCrop()
    {
        if (inventoryManager == null)
        {
            Debug.LogError("Chưa gán RecycableInventoryManager.");
            return;
        }

        inventoryManager.SellCrop(selectedCrop, 1);
        RefreshUI();
    }

    private void SelectCrop(CropType cropType)
    {
        selectedCrop = cropType;

        if (playerFarmController != null)
        {
            playerFarmController.selectedCrop = cropType;
        }

        RefreshCropInfo();
    }

    private void SetActiveTab(GameObject activeContent)
    {
        if (backpackContent != null)
        {
            backpackContent.SetActive(activeContent == backpackContent);
        }

        if (cropsContent != null)
        {
            cropsContent.SetActive(activeContent == cropsContent);
        }

        if (toolsContent != null)
        {
            toolsContent.SetActive(activeContent == toolsContent);
        }
    }

    private void RefreshUI()
    {
        RefreshGold();
        RefreshCropInfo();
        RefreshUpgradeInfo();
    }

    private void RefreshGold()
    {
        if (goldText != null)
        {
            goldText.text = "Gold: " + CurrencyManager.Gold;
        }
    }

    private void RefreshCropInfo()
    {
        if (cropInfoText == null)
        {
            return;
        }

        CropData cropData = CropDatabase.GetCropData(selectedCrop);

        if (cropData == null)
        {
            cropInfoText.text = "Chưa chọn cây trồng.";
            return;
        }

        cropInfoText.text =
            cropData.cropName
            + "\nGiá hạt: " + cropData.seedPrice + " Gold"
            + "\nGiá bán: " + cropData.sellPrice + " Gold"
            + "\nThời gian lớn: " + cropData.growthTime + " giây";
    }

    private void RefreshUpgradeInfo()
    {
        if (playerFarmController == null)
        {
            if (upgradeInfoText != null)
            {
                upgradeInfoText.text = "Chưa gán PlayerFarmController.";
            }

            if (upgradeButtonText != null)
            {
                upgradeButtonText.text = "Nâng cấp";
            }

            return;
        }

        int price = playerFarmController.GetNextUpgradePrice();

        if (upgradeInfoText != null)
        {
            upgradeInfoText.text =
                "Tăng tốc độ sinh trưởng cây."
                + "\nCấp hiện tại: " + playerFarmController.FarmGrowthUpgradeLevel
                + "\nGiá nâng cấp: " + price + " Gold";
        }

        if (upgradeButtonText != null)
        {
            upgradeButtonText.text = "Nâng cấp - " + price + " Gold";
        }
    }
}