using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using System.Collections;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public CharacterData selectedCharacter;
    public WeaponData firstWeapon; // Seçilen silah verisi
    public GameObject optionsPanel;
    public TMP_Text languageText;

    public int currentDay = 1; // Gün sayacı

    [Header("EnemyScaling")]
    public float damageScaling, healthScaling, speedScaling;

    [Header("Language")]
    public GameLanguage currentLanguage = GameLanguage.Turkish;
    void Awake()
    {
        // Singleton kontrolü
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);  // Sahne geçişlerinde objenin korunmasını sağla
        }
        else
        {
            Destroy(gameObject);  // Eğer instance varsa bu objeyi yok et
        }
    }

    void Start()
    {
        //ApplyLanguage(currentLanguage);
        //languageText.text = GetCurrentLanguageShort();
    }

    // Oyuncu karakter verisini GameScene'e taşımak için
    public void SetPlayerData(CharacterData character)
    {
        selectedCharacter = character;
    }

    public void ExitGame()
    {
        currentDay = 1;
        firstWeapon = null;
        selectedCharacter = null;
        PlayerStats.Instance.ResetPlayer();
        Destroy(PlayerStats.Instance.gameObject);
        PlayerStats.Instance = null;
        //DayTimer.Instance.SetTimeOne();
        SceneManager.LoadScene("MainMenu");
    }

    public void GoEndGamePanel()
    {

    }

    public int finalDay;
    public int finalLevel;
    //public CharacterData finalCharacter;
    public void EndGame()
    {
        //GameFlowManager.Instance.OnGameEnded();
        //DayTimer.Instance.EndGame();
        finalDay = currentDay;
        finalLevel = PlayerStats.Instance.level;
        WeaponsManager.Instance.ClearOldWeapons();
        //DayTimer.Instance.StopGame();
        SceneManager.LoadScene("EndGameScene");
        //EndGameManager.Instance.SetEndGamePanel(currentDay, PlayerStats.Instance.level, selectedCharacter);

    }


    //BUTON BURAYI cagIRACAK
    public void NextLanguage()
    {
        currentLanguage++;

        if ((int)currentLanguage >= System.Enum.GetValues(typeof(GameLanguage)).Length)
            currentLanguage = 0;

        ApplyLanguage(currentLanguage);
        //languageText.text = GetCurrentLanguageShort();
    }

    //dil UYGULAMA
    public void ApplyLanguage(GameLanguage lang)
    {
        StartCoroutine(SetLanguageCoroutine(lang));
    }

    private IEnumerator SetLanguageCoroutine(GameLanguage lang)
    {
        yield return LocalizationSettings.InitializationOperation;

        switch (lang)
        {
            case GameLanguage.Turkish:
                LocalizationSettings.SelectedLocale =
                    LocalizationSettings.AvailableLocales.GetLocale("tr");
                break;

            case GameLanguage.English:
                LocalizationSettings.SelectedLocale =
                    LocalizationSettings.AvailableLocales.GetLocale("en");
                break;

            case GameLanguage.German:
                LocalizationSettings.SelectedLocale =
                    LocalizationSettings.AvailableLocales.GetLocale("de");
                break;

            case GameLanguage.French:
                LocalizationSettings.SelectedLocale =
                    LocalizationSettings.AvailableLocales.GetLocale("fr");
                break;

            case GameLanguage.Spanish:
                LocalizationSettings.SelectedLocale =
                    LocalizationSettings.AvailableLocales.GetLocale("es");
                break;

            case GameLanguage.Italian:
                LocalizationSettings.SelectedLocale =
                    LocalizationSettings.AvailableLocales.GetLocale("it");
                break;
        }

        Debug.Log("Language changed to: " + lang);
    }

    public string GetCurrentLanguageShort()
    {
        return currentLanguage switch
        {
            GameLanguage.Turkish => "Turkce",
            GameLanguage.English => "English",
            GameLanguage.German => "Deutsch",
            GameLanguage.French => "Francais",
            GameLanguage.Spanish => "Espanol",
            GameLanguage.Italian => "Italiano",
            _ => "EN"
        };
    }

    public void OnOptionsClicked()
    {
        optionsPanel.SetActive(true);
    }
    public void OnOptionsCloseClicked()
    {
        optionsPanel.SetActive(false);
    }


    //public void SetPlayerStart()
    //{
    //    if (PlayerStats.Instance != null)  // PlayerStats.instance'ın null olup olmadığını kontrol et
    //    {
    //        // Karakterin özelliklerini PlayerStats'e aktar
    //        PlayerStats.Instance.SetPlayerStats(selectedCharacter);
    //    }
    //    else
    //    {
    //        Debug.LogError("PlayerStats instance bulunamadı!");
    //    }
    //}
}


public enum GameLanguage
{
    Turkish,
    English,
    German,
    French,
    Spanish,
    Italian
}