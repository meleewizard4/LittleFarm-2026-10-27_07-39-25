using System;
using UnityEngine;

[Serializable]
public class CropData
{
    public CropType cropType;
    public string cropName;
    public int seedPrice;
    public int sellPrice;
    public float growthTime;
}

public static class CropDatabase
{
    private const float BasePrice = 5f;        // Giá trị nền tối thiểu
    private const float GoldPerSecond = 0.6f;  // Số gold tăng thêm mỗi giây sinh trưởng
    private const float SeedCostRatio = 0.5f;  // Giá hạt giống bằng 50% giá bán

    public static CropData GetCropData(CropType cropType)
    {
        string cropName = "";
        float growthTime = 0f;
        float timeBonus = 1f;
        if (growthTime >= 30f) timeBonus = 1.6f;

        switch (cropType)
        {
            case CropType.Carrot:
                cropName = "Carrot";
                growthTime = 10f;
                break;

            case CropType.Tomato:
                cropName = "Tomato";
                growthTime = 30f; 
                break;

            case CropType.Corn:
                cropName = "Corn";
                growthTime = 60f; 
                break;

            default:
                return null;
        }

        int calculatedSellPrice = Mathf.RoundToInt((BasePrice + (growthTime * GoldPerSecond)) * timeBonus);
        int calculatedSeedPrice = Mathf.RoundToInt(calculatedSellPrice * SeedCostRatio);

        if (calculatedSeedPrice < 1) calculatedSeedPrice = 1;

        return new CropData
        {
            cropType = cropType,
            cropName = cropName,
            seedPrice = calculatedSeedPrice,
            sellPrice = calculatedSellPrice,
            growthTime = growthTime
        };
    }
}