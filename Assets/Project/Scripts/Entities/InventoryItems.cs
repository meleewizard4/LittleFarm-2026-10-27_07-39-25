using Newtonsoft.Json;
using UnityEngine;

public class InventoryItems 
{
    public string Name { get; set; }

    public string Description { get; set; }

    public CropType CropType { get; set; }
    public int Quantity { get; set; }

    public InventoryItems()
    { 
    }

    public InventoryItems(
        string name,
        string description,
        CropType cropType,
        int quantity)
    {
        Name = name;
        Description = description;
        CropType = cropType;
        Quantity = quantity;
    }

    public override string ToString()
    {
        return JsonConvert.SerializeObject(this);
    }
}
