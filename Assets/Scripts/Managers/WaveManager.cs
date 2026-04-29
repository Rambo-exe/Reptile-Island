using UnityEngine;

public class WaveManager : MonoBehaviour
{
    public EnemySpawner enemySpawner;

    public void SetupWave(int day)
    {
        enemySpawner.Configure(day);
        //enemySpawner.BeginSpawn();
    }
}
