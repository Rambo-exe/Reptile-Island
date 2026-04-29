using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.SocialPlatforms.Impl;

public class MainMenuUI : MonoBehaviour
{
    public GameObject optionspanel;
    public TMP_Text languageText;
    public GameObject progressPanel;

    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public TMP_Text rewardText;
    public string lockedDescription;

    void Start()
    {
        GameManager.Instance.ApplyLanguage(GameManager.Instance.currentLanguage);
        languageText.text = GameManager.Instance.GetCurrentLanguageShort();
    }
    public void PlayGame()
    {
        SceneManager.LoadScene("CharacterSelect"); // ya da oyun sahnenin adý
    }

    public void ViewProgress()
    {
        // Verileri göster
        Debug.Log("Ýlerleme görüntülendi");
    }

    public void OpenSettings()
    {
        optionspanel.SetActive(true);
    }
    public void CloseSettings()
    {
        optionspanel.SetActive(false);
    }
    public void OpenProgress()
    {
        progressPanel.SetActive(true);
    }
    public void CloseProgress()
    {
        progressPanel.SetActive(false);
    }
    public void ChangeLanguage()
    {
        GameManager.Instance.NextLanguage();
        languageText.text = GameManager.Instance.GetCurrentLanguageShort();
    }
    public void QuitGame()
    {
        Application.Quit();
    }

    public void OnAchievementSelected(string id)
    {
        bool unlocked = ProgressManager.Instance.HasUnlocked(id);

        

    }

}
