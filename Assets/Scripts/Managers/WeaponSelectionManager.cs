using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WeaponSelectionManager : MonoBehaviour
{
    public Transform cardParent; // Kartlarýn yerleþtirileceði panel (horizontal/vertical layout)
    public GameObject weaponCardPrefab; // Kart prefabý (WeaponCardUI)
    public List<WeaponData> allWeapons; // Inspector’dan verilir

    private CharacterData currentCharacter;

    void Start()
    {
        currentCharacter = GameManager.Instance.selectedCharacter;

        if (currentCharacter == null)
        {
            Debug.LogError("Karakter bulunamadý, karakter seçim ekranýndan gelmemiþ olabilir.");
            return;
        }

        GenerateWeaponCards();
    }

    void GenerateWeaponCards()
    {
        // Mevcut kartlarý temizle
        //foreach (Transform child in cardParent)
        //{
        //    Destroy(child.gameObject);
        //}

        //if (currentCharacter.startingWeapons == null || currentCharacter.startingWeapons.Count == 0)
        //{
        //    Debug.LogWarning($"{currentCharacter.name} için baþlangýç silahý tanýmlý deðil!");
        //    return;
        //}

        //foreach (WeaponData weapon in currentCharacter.startingWeapons)
        //{
        //    GameObject card = Instantiate(weaponCardPrefab, cardParent);
        //    WeaponCardUI cardUI = card.GetComponent<WeaponCardUI>();
        //    cardUI.Initialize(weapon, this);
        //}

        // Eski kartlarý temizle
        foreach (Transform child in cardParent)
        {
            Destroy(child.gameObject);
        }

        if (currentCharacter.startingWeapons == null ||
            currentCharacter.startingWeapons.Count == 0)
        {
            Debug.LogWarning("Bu karakter için baþlangýç silahý tanýmlý deðil.");
            return;
        }

        foreach (WeaponData weapon in currentCharacter.startingWeapons)
        {
            if (weapon.startingIcon == null)
            {
                Debug.LogWarning($"{weapon.weaponName} için UI kart prefabý yok!");
                continue;
            }

            // SÝLAHIN KENDÝ UI KARTINI BAS
            GameObject card = Instantiate(weapon.startingIcon, cardParent);

            // Kart üzerindeki butonu bul
            Button btn = card.GetComponentInChildren<Button>();
            if (btn == null)
            {
                Debug.LogWarning($"{weapon.weaponName} kartýnda Button yok!");
                continue;
            }

            btn.onClick.RemoveAllListeners();
            btn.onClick.AddListener(() =>
            {
                SelectWeapon(weapon);
            });
        }

        /*
        // Uyumlu silahlarý filtrele
        var validWeapons = allWeapons
            .Where(w => currentCharacter.allowedWeaponTypes.Contains(w.weaponType))
            .ToList();

        foreach (WeaponData weapon in validWeapons)
        {
            GameObject card = Instantiate(weaponCardPrefab, cardParent);
            WeaponCardUI cardUI = card.GetComponent<WeaponCardUI>();
            cardUI.Initialize(weapon, this);
        }*/
    }

    public void SelectWeapon(WeaponData weapon)
    {
        // PlayerStats’a silah ekle
        //PlayerStats.Instance.AddWeapon(weapon);

        GameManager.Instance.firstWeapon = weapon; // Seçilen silahý GameManager’a kaydet

        // Oyun sahnesine geç
        SceneManager.LoadScene("SampleScene");
    }

    public void BackToCharacterSelection()
    {
        SceneManager.LoadScene("CharacterSelect");
    }
}