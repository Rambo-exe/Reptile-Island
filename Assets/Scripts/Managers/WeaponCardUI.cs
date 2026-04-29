using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class WeaponCardUI : MonoBehaviour
{
    public TMP_Text weaponNameText;
    public TMP_Text descriptionText;
    public Button selectButton;
    public Image weaponImage;

    private WeaponData weaponData;
    private WeaponSelectionManager selectionManager;

    public void Initialize(WeaponData data, WeaponSelectionManager manager)
    {
        weaponData = data;
        selectionManager = manager;

        weaponImage.sprite = data.weaponPrefab.GetComponent<SpriteRenderer>().sprite; // Assuming the weapon prefab has a SpriteRenderer
        //weaponNameText.text = data.weaponName;

        selectButton.onClick.RemoveAllListeners();
        selectButton.onClick.AddListener(() =>
        {
            selectionManager.SelectWeapon(weaponData);
        });
    }
}
