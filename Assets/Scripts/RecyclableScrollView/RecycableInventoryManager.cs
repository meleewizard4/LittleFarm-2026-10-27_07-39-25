using Firebase.Database;
using Firebase.Extensions;
using Newtonsoft.Json;
using PolyAndCode.UI;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RecycableInventoryManager : MonoBehaviour, IRecyclableScrollRectDataSource
{
    [SerializeField]
    RecyclableScrollRect _recyclableScrollRect;

    [SerializeField]
    private int _datalength;

    public GameObject inventoryGameObject;

    private List<InventoryItems> _InventoryItems = new List<InventoryItems>();

    private bool reloadPending;


    private FarmInventoryData inventoryData = new FarmInventoryData();
    private FirebaseDatabaseManager databaseManager;
    private bool inventoryLoaded;

    public bool IsLoaded
    {
        get { return inventoryLoaded; }
    }

    private void Awake()
    {
        if (_recyclableScrollRect == null)
        {
            _recyclableScrollRect =
                GetComponentInChildren<RecyclableScrollRect>(true);
        }

        if (_recyclableScrollRect != null)
        {
            _recyclableScrollRect.DataSource = this;
        }
    }

    private void Start()
    {
        databaseManager = FindAnyObjectByType<FirebaseDatabaseManager>();
        LoadInventory();
    }
    public int GetItemCount()
    {
        return _InventoryItems.Count;
    }
    public void SetCell(ICell cell, int index)
    {
        CellItemData item = cell as CellItemData;

        if (item != null && index >= 0 && index < _InventoryItems.Count)
        {
            item.ConfigureCell(_InventoryItems[index], index ,this );
        }
    }

    private void LoadInventory()
    {
        if (LoadDataManager.firebaseUser == null)
        {
            Debug.LogError("Không thể tải inventory: chưa đăng nhập Firebase.");
            return;
        }

        FirebaseDatabase.DefaultInstance.RootReference
            .Child("Users")
            .Child(LoadDataManager.firebaseUser.UserId)
            .Child("Inventory")
            .GetValueAsync()
            .ContinueWithOnMainThread(task =>
            {
                if (task.IsCanceled || task.IsFaulted)
                {
                    Debug.LogError("Tải inventory thất bại: " + task.Exception);
                    return;
                }

                DataSnapshot snapshot = task.Result;

                if (snapshot.Exists && snapshot.Value != null)
                {
                    inventoryData =
                        JsonConvert.DeserializeObject<FarmInventoryData>(
                            snapshot.GetRawJsonValue())
                        ?? new FarmInventoryData();
                }
                else
                {
                    inventoryData = new FarmInventoryData();
                }

                inventoryLoaded = true;
                RefreshInventoryList();
            });
    }

    public bool AddCrop(CropType cropType, int quantity)
    {
        if (!inventoryLoaded || !inventoryData.Add(cropType, quantity))
        {
            return false;
        }

        SaveInventory();
        RefreshInventoryList();
        return true;
    }

    public bool SellCrop(CropType cropType, int quantity)
    {
        CropData cropData = CropDatabase.GetCropData(cropType);

        if (!inventoryLoaded
            || cropData == null
            || !inventoryData.Remove(cropType, quantity))
        {
            Debug.Log("Không có đủ nông sản để bán.");
            return false;
        }

        SaveInventory();
        RefreshInventoryList();
        CurrencyManager.AddGold(cropData.sellPrice * quantity);

        return true;
    }

    private void RefreshInventoryList()
    {
        _InventoryItems.Clear();
        AddInventoryRow(CropType.Carrot);
        AddInventoryRow(CropType.Tomato);
        AddInventoryRow(CropType.Corn);

        reloadPending = true;
    }


    private void AddInventoryRow(CropType cropType)
    {
        int quantity = inventoryData.GetCount(cropType);

        if (quantity <= 0)
        {
            return;
        }

        CropData cropData = CropDatabase.GetCropData(cropType);

        _InventoryItems.Add(new InventoryItems(
            cropData.cropName,"Số lượng: " + quantity,cropType,quantity));
    }

    private void SaveInventory()
    {
        if (databaseManager == null || LoadDataManager.firebaseUser == null)
        {
            Debug.LogError("Không tìm thấy FirebaseDatabaseManager hoặc Firebase user.");
            return;
        }

        databaseManager.SaveInventory(
            LoadDataManager.firebaseUser.UserId,
            JsonConvert.SerializeObject(inventoryData));
    }

    private void Update()
    {
        if (!reloadPending
            || _recyclableScrollRect == null
            || !_recyclableScrollRect.isActiveAndEnabled)
        {
            return;
        }

        reloadPending = false;
        StartCoroutine(ReloadAfterOneFrame());
    }

    private IEnumerator ReloadAfterOneFrame()
    {
        // Chờ ScrollRect khởi tạo xong sau khi Backpack được bật.
        yield return null;

        if (_recyclableScrollRect == null
            || !_recyclableScrollRect.isActiveAndEnabled)
        {
            reloadPending = true;
            yield break;
        }

        _recyclableScrollRect.ReloadData();
    }

    public int GetCropCount(CropType cropType)
    {
        if (!inventoryLoaded)
        {
            return 0;
        }

        return inventoryData.GetCount(cropType);
    }

    public bool TryDeliverCrops(int carrotQuantity, int tomatoQuantity, int cornQuantity)
    {
        if (!inventoryLoaded
            || carrotQuantity < 0
            || tomatoQuantity < 0
            || cornQuantity < 0
            || inventoryData.GetCount(CropType.Carrot) < carrotQuantity
            || inventoryData.GetCount(CropType.Tomato) < tomatoQuantity
            || inventoryData.GetCount(CropType.Corn) < cornQuantity)
        {
            return false;
        }

        if (carrotQuantity > 0)
        {
            inventoryData.Remove(CropType.Carrot, carrotQuantity);
        }

        if (tomatoQuantity > 0)
        {
            inventoryData.Remove(CropType.Tomato, tomatoQuantity);
        }

        if (cornQuantity > 0)
        {
            inventoryData.Remove(CropType.Corn, cornQuantity);
        }

        SaveInventory();
        RefreshInventoryList();
        return true;
    }
}