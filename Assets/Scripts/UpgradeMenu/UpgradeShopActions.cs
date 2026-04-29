using UnityEngine;

public static class UpgradeShopActions
{
    public static void SellWeapon(EquippedWeapon eq)
    {
        if (PlayerStats.SellWeapon(eq))
        {
            var panel = Object.FindFirstObjectByType<WeaponPanelManager>();
            if (panel != null) panel.ShowEquippedWeapons();

            var um = UpgradeManager.Instance;
            if (um != null)
            {
                um.RefreshAllCardCoinStatus();
                um.DisplayStats();
            }
        }
    }

    public static void UpgradeWeapon(EquippedWeapon eq)
    {
        if (JetonSceneManager.Instance != null && JetonSceneManager.Instance.HasWeaponToken())
        {
            if (PlayerStats.UpgradeWeapon(eq))
            {
                var panel = Object.FindFirstObjectByType<WeaponPanelManager>();
                if (panel != null) panel.ShowEquippedWeapons();
                JetonSceneManager.Instance.DeleteWeaponToken();
            }
        }
        else
        {
            Debug.Log("Silah token yok, upgrade yapýlamaz!");
        }
    }

    public static void UpgradeBuilding(EquippedBuilding eq)
    {
        if (JetonSceneManager.Instance != null && JetonSceneManager.Instance.HasBuildingToken())
        {
            if (PlayerStats.UpgradeBuilding(eq))
            {
                var panel = Object.FindFirstObjectByType<WeaponPanelManager>();
                if (panel != null) panel.ShowEquippedBuildings();
                JetonSceneManager.Instance.DeleteBuildingToken();
            }
        }
        else
        {
            Debug.Log("Bina token yok, upgrade yapýlamaz!");
        }
    }
    public static void SellBuilding(EquippedBuilding eq)
    {
        //if (PlayerStats.SellBuilding(eq))
        //{
        //    var panel = Object.FindFirstObjectByType<BuildingPanelManager>();
        //    if (panel != null) panel.ShowEquippedBuildings();
        //    var um = UpgradeManager.Instance;
        //    if (um != null)
        //    {
        //        um.RefreshAllCardCoinStatus();
        //        um.DisplayStats();
        //    }
        //}
    }
    public static void SellItem(EquippedItems eq)
    {
        //if (PlayerStats.SellItem(eq))
        //{
        //    var panel = Object.FindFirstObjectByType<ItemPanelManager>();
        //    if (panel != null) panel.ShowEquippedItems();
        //    var um = UpgradeManager.Instance;
        //    if (um != null)
        //    {
        //        um.RefreshAllCardCoinStatus();
        //        um.DisplayStats();
        //    }
        //}
    }
}