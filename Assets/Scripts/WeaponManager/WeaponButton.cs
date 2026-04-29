using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WeaponButton : MonoBehaviour
{
    private EquippedWeapon equipped;
    private Button button;

    void Awake()
    {
        button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);
    }

    public void Init(EquippedWeapon weapon)
    {
        equipped = weapon;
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
        UpgradeShopActions.UpgradeWeapon(equipped);

        // UI refresh
        WeaponPanelManager panel = FindAnyObjectByType<WeaponPanelManager>();
        if (panel != null)
            panel.ShowEquippedWeapons();
    }

    void HandleSelect()
    {
        Debug.Log("Seçilen silah: " + equipped.weaponData.weaponName);
        // selection logic
    }
}
