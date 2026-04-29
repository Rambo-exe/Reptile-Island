using System.Collections.Generic;
using System.Text;
using TMPro;  // TextMeshPro kullanýyorsanýz
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class CharacterSelectionUI : MonoBehaviour
{
    public TextMeshProUGUI characterNameText;
    public TextMeshProUGUI characterStatsText;
    public CharacterData selectedCharacter;
    public Button[] characterButtons;  // Tüm karakter butonlarý
    public Button selectedButton;
    //public Image characterIconImage;

    
    public void OnCharacterSelected(CharacterData character)
    {
        // Seçilen karakteri güncelle
        selectedCharacter = character;

        characterNameText.text = character.characterName;  // Karakter adýný güncelle

        var stats = GetCharacterStats(character);

        System.Text.StringBuilder sb = new System.Text.StringBuilder();

        foreach (var stat in stats)
        {
            if (Mathf.Abs(stat.value) > 0.01f) // 0 deðilse göster
            {
                string localized = GetLocalized(stat.key);
                sb.Append(FormatStat(localized, stat.value, stat.percent));
            }
        }

        characterStatsText.text = sb.ToString();

        GameManager.Instance.SetPlayerData(character);  // GameManager'a karakter verisini aktar
    }

    List<(string key, float value, bool percent)> GetCharacterStats(CharacterData character)
    {
        return new List<(string, float, bool)>
    {
        ("maxhealth", character.maxHealth, false),
        ("damage", character.damage, false),
        ("attackspeed", character.attackSpeed, true),
        ("critchance", character.critChance, true),
        ("speed", character.moveSpeed, false),
        ("aura", character.aura, false),
        ("healthrecovery", character.recovery, false),
        ("range", character.range, false),
        ("chance", character.chance, false),
        ("armor", character.armor, false),
        ("dodge", character.dodge, true),
        ("engineering", character.engine, false),
        ("fire", character.fire, false),
        ("water", character.water, false),
        ("earth", character.earth, false),
        ("wood", character.wood, false),
        ("electric", character.electric, false),
        ("explosion", character.explosion, false),
        ("basehealth", character.baseHP, false),
    };
    }
    string GetColor(float value)
    {
        if (value > 0) return "#03BC00";
        if (value < 0) return "#D40A00";
        return "#FFFFFF";
    }

    string FormatStat(string statName, float value, bool percent = true)
    {
        string color = GetColor(value);
        string sign = value > 0 ? "" : "";
        string suffix = percent ? "%" : "";

        return $"{statName}: <color={color}>{sign}{value}{suffix}</color>\n";
    }
    string GetLocalized(string key)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            key
        );
    }

    public void StartGame()
    {
        if (selectedCharacter != null)
        {
            SceneManager.LoadScene("WeaponSelection");
        }
        else
        {
            Debug.LogWarning("Bir karakter seçilmedi!");
        }
    }
    public void GoBack() 
    {
        SceneManager.LoadScene("MainMenu");
    }
}
