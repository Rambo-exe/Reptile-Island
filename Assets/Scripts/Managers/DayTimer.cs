using UnityEngine;
using UnityEngine.SceneManagement;

public class DayTimer : MonoBehaviour
{
    public static DayTimer Instance;

    private float timer = 0f;
    private float dayDuration = 30f;
    private bool isRunning = false;

    private bool isPaused = false;

    [Header("Pause UI")]
    public GameObject pauseMenuUI; // Canvas üzerindeki Pause Panel

    public void StartDayTimer(int day)
    {
        dayDuration = GetDayDuration(day);
        timer = dayDuration;
        isRunning = true;
    }

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Update()
    {
        // ←← ESC ile aç/kapa
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            if (!isPaused)
                PauseGame();
            else
                ResumeGame();
        }

        if (!isRunning || isPaused) return;

        timer -= Time.deltaTime;

        UIController.Instance?.SetTime(timer);

        if (timer <= 0)
        {
            isRunning = false;
            GameFlowManager.Instance.OnDayEnded();
        }
    }

    private float GetDayDuration(int day)
    {
        if (day < 3) return 30f;
        if (day < 6) return 45f;
        return 60f;
    }

    public void PauseGame()
    {
        isPaused = true;

        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(true);

        Time.timeScale = 0f;   // fizik, animasyon, AI durur
    }

    public void ResumeGame()
    {
        isPaused = false;

        if (pauseMenuUI != null)
            pauseMenuUI.SetActive(false);

        Time.timeScale = 1f;   // her şey devam
    }
    
    public void ExitGame()
    {
        isPaused = false;
        Time.timeScale = 1f;   // çok kritik
        pauseMenuUI.SetActive(false);
        GameManager.Instance.ExitGame();
        SceneManager.LoadScene("MainMenu");
    }

    public void EndGame()
    {
        isPaused = false;
        Time.timeScale = 0f;   // çok kritik
        pauseMenuUI.SetActive(false);
        GameManager.Instance.EndGame();
    }

    public void StopGame()
    {
        Time.timeScale = 0f;   // çok kritik
    }

    public void SetTimeOne()
    {
        Time.timeScale = 1f;
    }
}
