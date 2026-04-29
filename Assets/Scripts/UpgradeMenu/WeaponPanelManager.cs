using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.UIElements;
public class WeaponPanelManager : MonoBehaviour
{
    public Transform weaponContainer; // Grid layout objesi
    public Transform buildingContainer; // Grid layout objesi
    public Transform itemContainer; // Grid layout objesi (eðer varsa)

    void Start()
    {
        ShowEquippedWeapons();
        ShowEquippedBuildings();
        ShowEquippedItems();
    }

    public void ShowEquippedWeapons()
    {
        // Eski ikonlarý temizle
        foreach (Transform child in weaponContainer)
        {
            Destroy(child.gameObject);
        }

        // Silah listesini al
        List<EquippedWeapon> weapons = PlayerStats.Instance.equippedWeapons;

        // Her silah için prefab instantiate et
        foreach (EquippedWeapon weapon in weapons)
        {
            if (weapon.weaponData == null || weapon.weaponData.weaponIcon == null)
            {
                Debug.LogWarning("WeaponData veya UI Prefab eksik: " + weapon);
                continue;
            }

            GameObject instance = Instantiate(weapon.weaponData.weaponIcon, weaponContainer);

            // Prefab içinde TMP_Text varsa level yazýsýný güncelle
            TMP_Text levelText = instance.GetComponentInChildren<TMP_Text>();
            if (levelText != null)
            {
                levelText.text = weapon.level.ToString();
            }

            var hover = instance.GetComponent<WeaponHoverHandler>();
            if (hover != null) 
                hover.equipped = weapon;

            var btn = instance.GetComponent<WeaponButton>();
            if (btn != null)
                btn.Init(weapon);

            else
            {
                Debug.LogWarning("WeaponHoverHandler component not found on instantiated prefab: " + weapon.weaponData.name);
            }
        }
    }

    public void ShowEquippedBuildings()
    {
        foreach (Transform child in buildingContainer)
        {
            Destroy(child.gameObject);
        }

        // Bina listesini al
        List<EquippedBuilding> buildings = PlayerStats.Instance.equippedBuildings;

        foreach (EquippedBuilding building in buildings)
        {
            if (building.buildingData == null || building.buildingData.uiDisplayPrefab == null)
            {
                Debug.LogWarning("buildingData veya UI Prefab eksik: " + building);
                continue;
            }
            GameObject instance = Instantiate(building.buildingData.uiDisplayPrefab, buildingContainer);

            TMP_Text levelText = instance.GetComponentInChildren<TMP_Text>();
            if (levelText != null)
            {
                levelText.text = building.level.ToString();
            }

            var hover = instance.GetComponent<BuildingHoverHandler>();
            if (hover != null)
                hover.equipped = building;

            var btn = instance.GetComponent<BuildingButton>();
            if (btn != null)
                btn.Init(building);

            else
            {
                Debug.LogWarning("BuildingHoverHandler component not found on instantiated prefab: " + building.buildingData.name);
            }
        }
    }
    public void ShowEquippedItems()
    {
        if (itemContainer == null) return; // Eðer itemContainer atanmadýysa iþlemi atla

        foreach (Transform child in itemContainer)
        {
            Destroy(child.gameObject);
        }
        List<EquippedItems> items = PlayerStats.Instance.acquiredItems;

        foreach (EquippedItems item in items)
        {
            if (item.itemData == null || item.itemData.prefabToGive == null || item.itemData.itemType == ItemType.Weapon || item.itemData.itemType == ItemType.Building)
            {
                Debug.LogWarning("ItemData veya UI Prefab eksik: " + item);
                continue;
            }
            GameObject instance = Instantiate(item.itemData.prefabToGive, itemContainer);

            TMP_Text countText = instance.GetComponentInChildren<TMP_Text>();
            if (countText != null)
            {
                if (item.count > 1)
                {
                    countText.text = item.count.ToString();
                }
                else
                {
                    countText.text = string.Empty; // Tek item için sayýyý gizle
                }
            }
            var hover = instance.GetComponent<ItemHoverHandler>();
            if (hover != null)
                hover.equipped = item;
            else
            {
                Debug.LogWarning("ItemHoverHandler component not found on instantiated prefab: " + item.itemData.itemName);
            }
        }
    }
}
