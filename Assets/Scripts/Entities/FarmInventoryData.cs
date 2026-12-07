using System;
using UnityEngine;

[Serializable]
public class FarmInventoryData
{
    public int Carrot;
    public int Tomato;
    public int Corn;

    public int GetCount(CropType cropType)
    {
        switch (cropType)
        {
            case CropType.Carrot:
                return Carrot;
            case CropType.Tomato:
                return Tomato;
            case CropType.Corn:
                return Corn;
            default:
                return 0;
        }
    }

    public bool Add(CropType cropType, int quantity)
    {
        if (quantity <= 0)
        {
            return false;
        }

        switch (cropType)
        {
            case CropType.Carrot:
                Carrot += quantity;
                return true;
            case CropType.Tomato:
                Tomato += quantity;
                return true;
            case CropType.Corn:
                Corn += quantity;
                return true;
            default:
                return false;
        }
    }

    public bool Remove(CropType cropType, int quantity)
    {
        if (quantity <= 0 || GetCount(cropType) < quantity)
        {
            return false;
        }

        switch (cropType)
        {
            case CropType.Carrot:
                Carrot -= quantity;
                return true;
            case CropType.Tomato:
                Tomato -= quantity;
                return true;
            case CropType.Corn:
                Corn -= quantity;
                return true;
            default:
                return false;
        }
    }
}