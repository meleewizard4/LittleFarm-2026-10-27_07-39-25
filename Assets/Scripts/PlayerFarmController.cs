using UnityEngine;
using UnityEngine.Tilemaps;

public class PlayerFarmController : MonoBehaviour
{
    public Tilemap tm_Ground;
    public Tilemap tm_Tree;
    public Tilemap tm_FarmingDirt;
    public TilemapManager tilemapManager;
    public RecycableInventoryManager inventoryManager;

    public CropType selectedCrop = CropType.Carrot;

    private int farmGrowthUpgradeLevel;
    private string upgradePreferenceKey;

    [Header("Farm Costs")]
    [SerializeField, Min(1)] private int digCost = 5;

    private void Start()
    {
        if (tilemapManager == null)
        {
            tilemapManager = FindAnyObjectByType<TilemapManager>();
        }

        if (inventoryManager == null)
        {
            inventoryManager = FindAnyObjectByType<RecycableInventoryManager>();
        }

        string userId = LoadDataManager.firebaseUser == null
            ? "Guest"
            : LoadDataManager.firebaseUser.UserId;

        upgradePreferenceKey = "LittleFarm.GrowthUpgradeLevel." + userId;
        farmGrowthUpgradeLevel = PlayerPrefs.GetInt(upgradePreferenceKey, 0);

        ApplyGrowthUpgrade();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            selectedCrop = CropType.Carrot;
        }

        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            selectedCrop = CropType.Tomato;
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            selectedCrop = CropType.Corn;
        }

        if (Input.GetKeyDown(KeyCode.C))
        {
            DigCurrentGround();
        }

        if (Input.GetKeyDown(KeyCode.V))
        {
            PlantSelectedCrop();
        }

        if (Input.GetKeyDown(KeyCode.M))
        {
            HarvestCurrentCrop();
        }

        if (Input.GetKeyDown(KeyCode.X))
        {
            RestoreCurrentGround();
        }
    }

    private Vector3Int GetCurrentCell()
    {
        if (tm_Ground == null)
        {
            return Vector3Int.zero;
        }

        Vector3Int cellPos = tm_Ground.WorldToCell(transform.position);
        cellPos.z = 0;
        return cellPos;
    }

    private bool CanUseFarm()
    {
        if (tilemapManager == null || !tilemapManager.IsMapLoaded)
        {
            Debug.Log("Bản đồ đang tải hoặc chưa được gán.");
            return false;
        }

        if (tm_Ground == null || tm_Tree == null || tm_FarmingDirt == null)
        {
            Debug.LogError("Hãy gán đủ các Tilemap trong Inspector.");
            return false;
        }

        return true;
    }

    private void DigCurrentGround()
    {
        if (!CanUseFarm())
        {
            return;
        }

        Vector3Int cellPos = GetCurrentCell();

        if (tm_Ground.GetTile(cellPos) == null
            || tm_FarmingDirt.GetTile(cellPos) != null
            || tm_Tree.GetTile(cellPos) != null)
        {
            return;
        }

        int cost = Mathf.Max(1, digCost);

        if (!CurrencyManager.TrySpendGold(cost))
        {
            Debug.Log("Không đủ Gold để đào đất. Cần " + cost + " Gold.");
            return;
        }

        bool dug = tilemapManager.SetStateForTilemapDetail(
            cellPos.x,
            cellPos.y,
            TilemapState.FarmingDirt);

        if (!dug)
        {
            CurrencyManager.AddGold(cost);
            Debug.LogWarning("Đào đất thất bại; Gold đã được hoàn lại.");
            return;
        }

        Debug.Log("Đã đào đất và trừ " + cost + " Gold.");
    }

    public void PlantSelectedCrop()
    {
        if (!CanUseFarm())
        {
            return;
        }

        Vector3Int cellPos = GetCurrentCell();

        if (tm_FarmingDirt.GetTile(cellPos) == null
            || tm_Tree.GetTile(cellPos) != null)
        {
            return;
        }

        CropData cropData = CropDatabase.GetCropData(selectedCrop);

        if (cropData == null)
        {
            Debug.LogError("Loại cây trồng không hợp lệ.");
            return;
        }

        if (!CurrencyManager.TrySpendGold(cropData.seedPrice))
        {
            Debug.Log("Không đủ Gold để mua hạt giống.");
            return;
        }

        if (!tilemapManager.SetCropForTile(cellPos.x, cellPos.y, selectedCrop))
        {
            CurrencyManager.AddGold(cropData.seedPrice);
            Debug.LogWarning("Không thể trồng cây; Gold đã được hoàn lại.");
            return;
        }

        Debug.Log("Đã trồng " + cropData.cropName + ".");
    }

    private void HarvestCurrentCrop()
    {
        if (!CanUseFarm())
        {
            return;
        }

        Vector3Int cellPos = GetCurrentCell();
        TilemapDetails details =
            tilemapManager.GetTilemapDetail(cellPos.x, cellPos.y);

        if (details == null
            || details.tilemapState != TilemapState.ReadyToHarvest)
        {
            Debug.Log("Cây chưa sẵn sàng để thu hoạch.");
            return;
        }

        CropType harvestedCropType = details.cropType;
        CropData cropData = CropDatabase.GetCropData(harvestedCropType);

        if (cropData == null)
        {
            Debug.LogError("Không tìm thấy dữ liệu cây trồng.");
            return;
        }

        if (inventoryManager == null || !inventoryManager.IsLoaded)
        {
            Debug.Log("Inventory chưa tải xong; chưa thể thu hoạch.");
            return;
        }

        if (!tilemapManager.SetStateForTilemapDetail(
                cellPos.x,
                cellPos.y,
                TilemapState.FarmingDirt))
        {
            return;
        }

        if (!inventoryManager.AddCrop(harvestedCropType, 1))
        {
            Debug.LogError(
                "Không thể thêm " + harvestedCropType + " vào inventory.");
            return;
        }

        Debug.Log("Đã thu hoạch " + cropData.cropName + " và cất vào inventory.");
    }

    private void RestoreCurrentGround()
    {
        if (!CanUseFarm())
        {
            return;
        }

        Vector3Int cellPos = GetCurrentCell();

        if (tm_Tree.GetTile(cellPos) != null)
        {
            return;
        }

        if (tm_FarmingDirt.GetTile(cellPos) == null)
        {
            return;
        }

        tilemapManager.SetStateForTilemapDetail(
            cellPos.x,
            cellPos.y,
            TilemapState.Ground);
    }

    public void TryUpgradeFarm()
    {
        int upgradePrice = GetNextUpgradePrice();

        if (!CurrencyManager.TrySpendGold(upgradePrice))
        {
            Debug.Log("Không đủ Gold để nâng cấp.");
            return;
        }

        farmGrowthUpgradeLevel++;
        PlayerPrefs.SetInt(upgradePreferenceKey, farmGrowthUpgradeLevel);
        PlayerPrefs.Save();

        ApplyGrowthUpgrade();

        Debug.Log("Đã nâng cấp trang trại. Cây sinh trưởng nhanh hơn.");
    }

    private void ApplyGrowthUpgrade()
    {
        if (tilemapManager == null)
        {
            return;
        }

        tilemapManager.growthTimeMultiplier =
            Mathf.Pow(0.9f, farmGrowthUpgradeLevel);
    }

    public int FarmGrowthUpgradeLevel
    {
        get { return farmGrowthUpgradeLevel; }
    }

    public int GetNextUpgradePrice()
    {
        return 100 * (farmGrowthUpgradeLevel + 1);
    }
}