using UnityEngine;

[System.Serializable]
public class EquippedWeapon
{
    public WeaponData weaponData;
    public int level;

    public EquippedWeapon(WeaponData data, int lvl = 1)
    {
        weaponData = data;
        level = lvl;
    }
}

[System.Serializable]
public class EquippedBuilding
{
    public BuildingData buildingData;
    public int level;
    public Vector3 position; // Yeni eklenen konum bilgisi
    public Quaternion rotation; // Yeni eklenen rotasyon bilgisi
    public bool isPlaced; // Yeni eklenen bina yerleþtirme durumu

    public EquippedBuilding(BuildingData data, int lvl = 1)
    {
        buildingData = data;
        level = lvl;
        isPlaced = false; // Varsayýlan olarak bina yerleþtirilmemiþ olarak ayarlanýr
    }
}

[System.Serializable]
public class EquippedItems
{
    public ItemData itemData;
    public int count;
    public EquippedItems(ItemData data, int cnt = 1)
    {
        itemData = data;
        count = cnt;
    }
}