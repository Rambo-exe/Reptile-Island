using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UIController : MonoBehaviour
{
    public static UIController Instance;

    [SerializeField] private TMP_Text dayText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private HealthBar HealthBar;
    [SerializeField] private Image levelFillImage;   // XP bar fill
    [SerializeField] private TMP_Text levelText;     // "Lv. X"


    private void Awake()
    {
        Instance = this;
    }
    private void Start()
    {
        HealthBar.SetHealth(PlayerStats.Instance.maxHealth, PlayerStats.Instance.maxHealth);
        PlayerStats.Instance.FindUI();
        UpdateLevelUI();
    }

    public void SetDay(int day)
    {
        dayText.text = $"{day}";
    }

    public void SetTime(float seconds)
    {
        timerText.text = $"{Mathf.CeilToInt(seconds)}s";
    }
    public void UpdateLevelUI()
    {
        var ps = PlayerStats.Instance;

        if (levelText != null)
            levelText.text = $"Lv. {ps.level}";

        if (levelFillImage != null)
        {
            float fill =
                ps.xpToNextLevel > 0
                ? (float)ps.currentXP / ps.xpToNextLevel
                : 0f;

            levelFillImage.fillAmount = Mathf.Clamp01(fill);
        }
    }
}
