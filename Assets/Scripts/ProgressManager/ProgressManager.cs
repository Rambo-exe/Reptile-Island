using UnityEngine;

public class ProgressManager : MonoBehaviour
{
    public static ProgressManager Instance;
    public PlayerProgressData progress;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            progress = SaveSystem.Load();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    public void UnlockAchievement(string id)
    {
        if (!progress.unlockedAchievements.Contains(id))
        {
            progress.unlockedAchievements.Add(id);
            Debug.Log("Achievement unlocked: " + id);
            SaveSystem.Save(progress);
        }
    }

    public bool HasUnlocked(string id)
    {
        return progress.unlockedAchievements.Contains(id);
    }
}
