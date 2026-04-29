using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    /* [System.Serializable]
     public class EnemySpawnData
     {
         public GameObject prefab;
         public float spawnProbability; // 0.0 - 1.0 arasý
     }

     public EnemySpawnData[] enemyTypes;
     public float spawnInterval = 3f;
     public float spawnRadius = 8f;

     private float timer;

     void Update()
     {
         timer += Time.deltaTime;
         if (timer >= spawnInterval)
         {
             timer = 0f;
             SpawnEnemy();
         }
     }

     void SpawnEnemy()
     {
         Vector2 spawnPos = (Vector2)transform.position + Random.insideUnitCircle.normalized * spawnRadius;
         GameObject enemyPrefab = ChooseRandomEnemy();
         Instantiate(enemyPrefab, spawnPos, Quaternion.identity);
     }

     GameObject ChooseRandomEnemy()
     {
         float total = 0f;
         foreach (var type in enemyTypes)
             total += type.spawnProbability;

         float rand = Random.Range(0, total);
         float cumulative = 0f;

         foreach (var type in enemyTypes)
         {
             cumulative += type.spawnProbability;
             if (rand <= cumulative)
                 return type.prefab;
         }

         return enemyTypes[0].prefab; // Fallback
     }

    [System.Serializable]
    public class EnemySpawnRule
    {
        public GameObject enemyPrefab;
        public int countPerCluster = 10;
        public float clusterCooldown = 1f;
        public float spawnRadius = 10f;
        public bool isCluster = true; // false = uzak menzilli tekli doðum
    }

    public Transform player;
    public EnemySpawnRule[] enemyTypes;

    public float spawnStartDelay = 1f;

    private int currentDay;

    void Start()
    {
        if (player == null)
            player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    public void Configure(int day)
    {
        currentDay = day;
        StopAllCoroutines();

        foreach (var enemy in enemyTypes)
        {
            StartCoroutine(SpawnEnemyType(enemy));
        }
    }

    IEnumerator SpawnEnemyType(EnemySpawnRule rule)
    {
        yield return new WaitForSeconds(spawnStartDelay);

        while (true)
        {
            if (rule.isCluster)
            {
                for (int i = 0; i < rule.countPerCluster; i++)
                {
                    SpawnEnemy(rule.enemyPrefab, rule.spawnRadius);
                    yield return new WaitForSeconds(0.3f); // küçük gecikme ile
                }
                yield return new WaitForSeconds(rule.clusterCooldown); // cluster arasý bekleme
            }
            else
            {
                SpawnEnemy(rule.enemyPrefab, rule.spawnRadius);
                yield return new WaitForSeconds(rule.clusterCooldown);
            }
        }
    }

    void SpawnEnemy(GameObject prefab, float radius)
    {
        Vector2 spawnOffset = Random.insideUnitCircle.normalized * radius;
        Vector2 spawnPos = (Vector2)player.position + spawnOffset;

        Instantiate(prefab, spawnPos, Quaternion.identity);
    }
    */

    [System.Serializable]
    public class EnemySpawnRule
    {
        public GameObject enemyPrefab;
        public int countPerCluster = 10;
        public float clusterCooldown = 1f;
        public bool isCluster = true;

        public int unlockDay = 1; // Bu düþman türü bu günden itibaren doðabilir
        public int[] specialDays;
        public bool onlyOnSpecialDays = false; // true ise sadece specialDays'te doðar
    }

    [Header("Harita Sýnýrlarý")]
    public float minX, maxX, minY, maxY;
    public float minSpawnDistance = 5f; // Main base’e en az bu kadar uzak doðacak

    public Transform mainBase;
    public EnemySpawnRule[] enemyTypes;

    [Header("Wave & Spawn")]
    public float spawnStartDelay = 1f;

    private int currentDay;
    //private float healthMultiplier = 1f;
    //private float damageMultiplier = 1f;
    //private float speedMultiplier = 1f;

    void Start()
    {
        if (mainBase == null)
            mainBase = GameObject.FindGameObjectWithTag("Base").transform;
    }

    public void Configure(int day)
    {
        currentDay = day;
        StopAllCoroutines();

        // Enflasyon (örnek: her gün %20 HP, %15 Damage artýþý)
        //healthMultiplier = Mathf.Pow(1.2f, currentDay - 1);
        //damageMultiplier = Mathf.Pow(1.15f, currentDay - 1);
        //speedMultiplier = Mathf.Pow(1.05f, currentDay - 1); // düzelt


        foreach (var enemy in enemyTypes)
        {
            bool canspawn = false;

            if (enemy.onlyOnSpecialDays)
            {
                // özel günler listesinde varsa aktif
                if (enemy.specialDays != null && System.Array.Exists(enemy.specialDays, d => d == day))
                    canspawn = true;
            }
            else
            {
                // normal unlock day mantýðý
                if (day >= enemy.unlockDay)
                    canspawn = true;
            }

            if (canspawn)
                StartCoroutine(SpawnEnemyType(enemy));


            //if (day >= enemy.unlockDay)
            //    StartCoroutine(SpawnEnemyType(enemy));
        }
    }

    IEnumerator SpawnEnemyType(EnemySpawnRule rule)
    {
        yield return new WaitForSeconds(spawnStartDelay);

        while (true)
        {
            if (rule.isCluster)
            {
                for (int i = 0; i < rule.countPerCluster; i++)
                {
                    SpawnEnemy(rule.enemyPrefab);
                    yield return new WaitForSeconds(0.3f);
                }
                yield return new WaitForSeconds(rule.clusterCooldown);
            }
            else
            {
                SpawnEnemy(rule.enemyPrefab);
                yield return new WaitForSeconds(rule.clusterCooldown);
            }
        }
    }

    void SpawnEnemy(GameObject prefab)
    {
        Vector2 spawnPos = FindValidSpawnPoint();

        GameObject obj = Instantiate(prefab, spawnPos, Quaternion.identity);

        Enemy enemy = obj.GetComponent<Enemy>();
        if (enemy != null)
        {
            //enemy.ApplyScaling(healthMultiplier, damageMultiplier, speedMultiplier);
        }
    }

    Vector2 FindValidSpawnPoint()
    {
        Vector2 spawnPos;
        int attempts = 0;

        do
        {
            float x = Random.Range(minX, maxX);
            float y = Random.Range(minY, maxY);
            spawnPos = new Vector2(x, y);
            attempts++;
        }
        while (Vector2.Distance(spawnPos, mainBase.position) < minSpawnDistance && attempts < 30);

        return spawnPos;
    }

    private void OnDrawGizmosSelected()
    {
        // Harita sýnýrlarýný görmek için
        Gizmos.color = Color.green;
        Gizmos.DrawLine(new Vector3(minX, minY), new Vector3(maxX, minY));
        Gizmos.DrawLine(new Vector3(minX, maxY), new Vector3(maxX, maxY));
        Gizmos.DrawLine(new Vector3(minX, minY), new Vector3(minX, maxY));
        Gizmos.DrawLine(new Vector3(maxX, minY), new Vector3(maxX, maxY));

        // Base etrafýnda minimum spawn mesafesi
        if (mainBase != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(mainBase.position, minSpawnDistance);
        }
    }
}
