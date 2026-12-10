using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class FishSpecies
{
    public string fishName;
    public string dishName;
    public int sellPrice;
    public Sprite rawIcon;
    public Sprite cookedIcon;
}

[System.Serializable]
public class ShopItem
{
    public string itemName;
    public int price;
    public Sprite sprite;
    public float scale = 1.5f;
}

[System.Serializable]
public class InventorySlot
{
    public string itemName;
    public int count;
    public int sellPrice;
    public bool isCooked;
    public Sprite icon;

    public InventorySlot(string name, int amount, int price, bool cooked, Sprite sprite)
    {
        itemName = name;
        count = amount;
        sellPrice = price;
        isCooked = cooked;
        icon = sprite;
    }
}

[System.Serializable]
public class PlacedDecor
{
    public int shopIndex;
    public float x;
    public float y;
}

[System.Serializable]
public class SavePayload
{
    public string nickname;
    public int coins;
    public int fish_caught;
    public string last_fish;
    public string inventory_json;
    public string furniture_json;
}

[System.Serializable]
public class LoadResponse
{
    public string status;
    public SavePayload data;
}

[System.Serializable]
public class DecorListWrapper
{
    public List<PlacedDecor> items = new List<PlacedDecor>();
}
