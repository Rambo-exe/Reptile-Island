using UnityEngine;
using System.Collections;
public class Shoutgun : BaseSilah
{
    [Header("Silah statlarý")]
    private float baseDamage;
    private float baseFireRate;
    private float baseRange;
    private int baseMaxAmmo;
    private float reloadTime;
    private int currentAmmo;
    private float baseKnockbackForce;
    private int pierceCount;
    private float pierceFalloff; // Her deliþ sonrasý hasar düþüþü (0..1 arasý deðer)
    private bool isReloading = false;

    public float elementalBonusDamage;

    public GameObject bulletPrefab; // (opsiyonel) fallback

    private Transform firePoint;
    private float fireTimer = 0f;
    private PlayerStats playerStats;
    private float currentFireDelay;

    [SerializeField] private GameObject firePointMuzzle;

    [Header("Shotgun ayarlarý")]
    [SerializeField] private int pelletCount = 6;                 // tek tetikte çýkan saçma sayýsý
    [SerializeField] private float spreadAngle = 18f;             // toplam koni açýsý (derece)
    [SerializeField] private bool evenSpread = true;              // saçmalar açýda eþit daðýlsýn mý?
    [SerializeField] private float randomJitterPerPellet = 2f;    // her saçmaya ufak rastgelelik (± derece)
    [SerializeField] private float pelletDamageMultiplier = 0.35f;   // her saçmanýn hasar çarpaný
    [SerializeField] private float pelletKnockbackMultiplier = 0.6f; // her saçmanýn itiþ çarpaný
    [SerializeField] private string pelletBulletNameOverride = "";    // boþsa weaponData.bulletname

    void Awake()
    {
        if (firePoint == null)
        {
            firePoint = transform.Find("FirePoint");
            if (firePoint == null)
            {
                Debug.LogError($"{gameObject.name} için FirePoint bulunamadý!");
            }
        }

        if (firePointMuzzle == null)
        {
            firePointMuzzle = transform.Find("FirePointMuzzle")?.gameObject;
            if (firePointMuzzle == null)
                Debug.LogWarning("FirePointMuzzle bulunamadý! Hierarchy doðru mu?");
        }
    }

    void Start()
    {
        playerStats = PlayerStats.Instance;

        baseRange = weaponData.range;
        baseDamage = weaponData.damage;
        baseFireRate = weaponData.fireRate;
        baseKnockbackForce = weaponData.knockbackForce;
        baseMaxAmmo = weaponData.maxAmmo;
        currentAmmo = baseMaxAmmo;
        reloadTime = weaponData.reloadTime;
        pierceCount = weaponData.pierceCount; // -1 sonsuz deliþ için
        pierceFalloff = weaponData.pierceFalloff; // 0..1 arasý deðer

        if (Element == WeaponElement.Earth)
            elementalBonusDamage = playerStats.earth;
        else if (Element == WeaponElement.Fire)
            elementalBonusDamage = playerStats.fire;
        else if (Element == WeaponElement.Water)
            elementalBonusDamage = playerStats.water;
        else if (Element == WeaponElement.Wood)
            elementalBonusDamage = playerStats.wood;
        else if (Element == WeaponElement.Electric)
            elementalBonusDamage = playerStats.electric;
        else
            elementalBonusDamage = 0f;


        currentFireDelay = GetAdjustedFireRate();

        SetSprite(); // BaseSilah’taki görsel kurulum
    }

    private GameObject currentTarget;

    void Update()
    {
        fireTimer += Time.deltaTime;

        if (currentTarget == null || !IsTargetInRange(currentTarget))
        {
            currentTarget = FindClosestEnemy();
        }

        if (currentTarget != null)
        {
            Vector2 direction = (currentTarget.transform.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            if (fireTimer >= currentFireDelay)
            {
                Shoot(direction);
                fireTimer = 0f;
                currentFireDelay = GetAdjustedFireRate(); // her atýþ sonrasý yeniden hesapla
            }
        }
    }

    private IEnumerator PlayMuzzleFlash()
    {
        if (firePointMuzzle != null)
        {
            firePointMuzzle.SetActive(true);
            yield return new WaitForSeconds(0.05f);
            firePointMuzzle.SetActive(false);
        }
    }

    bool IsTargetInRange(GameObject target)
    {
        if (target == null) return false;
        float dist = Vector2.Distance(transform.position, target.transform.position);
        return dist <= GetAdjustedRange();
    }

    float GetAdjustedDamage()
    {
        float levelMultiplier = (weaponLevel - 1) * weaponData.levelDamageMultipler; // Her seviye %25 artýþ
        float dmg = (baseDamage + levelMultiplier) * (1 + playerStats.ingameDamage / 100f) + elementalBonusDamage;
        return Mathf.Max(0.1f, dmg);
    }

    float GetAdjustedFireRate()
    {
        // Player attack speed: %100 = 1.0 çarpan
        float playerMultiplier = 1f / (1f + playerStats.ingameFireRate / 100f);

        // Fire rate hesapla
        float adjustedFireRate = baseFireRate * playerMultiplier;

        // Minimum sýnýr: 0.1 saniye
        return Mathf.Max(adjustedFireRate, 0.1f);
    }

    float GetAdjustedRange()
    {
        return Mathf.Max(1, baseRange * (1 + playerStats.range / 100f));
    }

    float GetAdjustedReloadTime()
    {
        float playerMultiplier = 1 / (1f + PlayerStats.Instance.attackSpeed / 100f);
        float adjustedReloadTime = reloadTime * playerMultiplier;
        return Mathf.Max(adjustedReloadTime, 0.4f);
    }

    GameObject FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closest = null;
        float shortestDistance = GetAdjustedRange();

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                closest = enemy;
            }
        }
        return closest;
    }

    void Shoot(Vector2 forwardDir)
    {
        if (!CanShoot()) return;

        // Shot baþýna 1 mermi tüket (pellet baþýna deðil)
        currentAmmo--;
        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
        }

        // Ses ve muzzle flash bir kez
        SoundManager.Instance.PlaySound(weaponData.shootSound);
        StartCoroutine(PlayMuzzleFlash());

        string poolKey = string.IsNullOrEmpty(pelletBulletNameOverride)
            ? weaponData.bulletname
            : pelletBulletNameOverride;

        // Saçmalarý üret
        for (int i = 0; i < pelletCount; i++)
        {
            float offsetDeg;

            if (evenSpread && pelletCount > 1)
            {
                // -spread/2 .. +spread/2 aralýðýna eþit daðýt
                float t = (float)i / (pelletCount - 1);
                offsetDeg = Mathf.Lerp(-spreadAngle * 0.5f, spreadAngle * 0.5f, t);
            }
            else
            {
                offsetDeg = Random.Range(-spreadAngle * 0.5f, spreadAngle * 0.5f);
            }

            if (randomJitterPerPellet > 0f)
            {
                offsetDeg += Random.Range(-randomJitterPerPellet, randomJitterPerPellet);
            }

            Vector2 dir = (Quaternion.Euler(0, 0, offsetDeg) * (Vector3)forwardDir).normalized;

            GameObject bullet = ObjectPoolManager.Instance.GetObject(poolKey);
            if (bullet == null)
            {
                Debug.LogWarning("Bullet pool boþ veya prefab atanmadý!");
                continue;
            }

            bullet.transform.position = firePoint.position;
            bullet.transform.rotation = Quaternion.Euler(0, 0, Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg);

            Mermi mermi = bullet.GetComponent<Mermi>();
            if (mermi == null)
            {
                Debug.LogError("Bullet prefabýnda Mermi scripti yok!");
                ObjectPoolManager.Instance.ReturnObject(poolKey, bullet);
                continue;
            }

            float pelletDamage = GetAdjustedDamage() * pelletDamageMultiplier;
            float pelletKnockback = baseKnockbackForce * pelletKnockbackMultiplier;

            mermi.Setup(
                pelletDamage,      // Damage (saçma baþýna)
                dir,               // Yön
                GetAdjustedRange(),// Menzil
                pelletKnockback,    // Knockback
                pierceCount,
                pierceFalloff// hýz parametresi kullanýyorsan buraya ekleyebilirsin
            );
        }
    }

    protected IEnumerator Reload()
    {
        isReloading = true;
        yield return new WaitForSeconds(GetAdjustedReloadTime());
        currentAmmo = baseMaxAmmo;
        isReloading = false;
    }

    protected bool CanShoot()
    {
        return currentAmmo > 0 && !isReloading;
    }

#if UNITY_EDITOR
    // Editörde koni görselleþtirme (opsiyonel)
    void OnDrawGizmosSelected()
    {
        if (firePoint == null) return;
        Gizmos.color = Color.white;
        float half = spreadAngle * 0.5f;
        Vector3 forward = firePoint.right; // 2D’de sað yön genelde ileri kabul edilir
        Vector3 left = Quaternion.Euler(0, 0, -half) * forward;
        Vector3 right = Quaternion.Euler(0, 0, half) * forward;
        Gizmos.DrawRay(firePoint.position, left * 0.8f);
        Gizmos.DrawRay(firePoint.position, right * 0.8f);
    }
#endif
}
