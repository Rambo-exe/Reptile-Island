using UnityEngine;
using UnityEngine.SceneManagement;

public class GameFlowManager : MonoBehaviour
{
    public static GameFlowManager Instance;
    public WeaponsManager weaponsManager;

    private int currentDay = 0;

    public DayTimer dayTimer;
    public WaveManager waveManager;

    private void Awake()
    {
        Instance = this;
    }

    private void Start()
    {
        currentDay = GameManager.Instance.currentDay; // GameManager'dan gün bilgisini al
        weaponsManager = FindAnyObjectByType<WeaponsManager>();
        StartNewDay(); // GameScene ilk kez açýldýðýnda
    }

    public void StartNewDay()
    {
        //currentDay++;
        Debug.Log($"Gün {currentDay} baþladý.");

        waveManager.SetupWave(currentDay);
        dayTimer.StartDayTimer(currentDay);

        UIController.Instance?.SetDay(currentDay); // gün bilgisi UI'ya

        if(PlayerStats.Instance != null)
        {
            PlayerStats.Instance.transform.position = new Vector3(0,-5,0); // Yeni güne baþlarken oyuncuyu tam iyileþtir
        }
    }

    public void OnDayEnded()
    {
        currentDay++; // Günü bir artýr
        GameManager.Instance.currentDay = currentDay; // GameManager'da gün bilgisini güncelle
        Debug.Log($"Gün {currentDay} sona erdi.");
        weaponsManager.ClearOldWeapons();
        if (PlayerStats.Instance.isLevelUp == true)
        {
            SceneManager.LoadScene("JetonScene");
        }
        else
            SceneManager.LoadScene("UpgradeMenu");

        if(currentDay == 3)
        {
            ProgressManager.Instance.UnlockAchievement(AchievementIDs.Day3);
        }
    }

    public void OnGameEnded()
    {

        weaponsManager.ClearOldWeapons();
        dayTimer.EndGame();
    }

    public int GetCurrentDay()
    {
        return currentDay;
    }
}