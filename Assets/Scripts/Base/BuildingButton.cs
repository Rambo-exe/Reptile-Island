using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BuildingButton : MonoBehaviour
{
    private EquippedBuilding equipped;
    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    public void Init(EquippedBuilding building)
    {
        equipped = building;
    }

    void OnClick()
    {
        if (equipped == null) return;

        string scene = SceneManager.GetActiveScene().name;

        switch (scene)
        {
            case "JetonScene":
                HandleUpgrade();
                break;

            case "WeaponSelect":
                HandleSelect();
                break;

            default:
                // baþka sahnelerde týklanmasýn istiyorsan
                Debug.Log("Weapon clicked but no action in this scene");
                break;
        }
    }

    void HandleUpgrade()
    {
        UpgradeShopActions.UpgradeBuilding(equipped);

        // UI refresh
        WeaponPanelManager panel = FindAnyObjectByType<WeaponPanelManager>();
        if (panel != null)
            panel.ShowEquippedBuildings();
    }

    void HandleSelect()
    {
        Debug.Log("Seçilen Bina: " + equipped.buildingData.name);
        // selection logic
    }
}
