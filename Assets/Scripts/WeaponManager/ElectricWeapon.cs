using UnityEngine;
using System.Collections;

public class ElectricWeapon : BaseSilah
{
    [Header("Silah statlarý")]
    private float baseDamage;
    private float baseFireRate;
    private float baseRange;
    private int baseMaxAmmo; // Merminin maksimum menzili, isterseniz ayarlayabilirsiniz
    private float reloadTime;
    private int currentAmmo; // Mevcut mermi sayýsý
    private float baseKnockbackForce; // Geri itme kuvveti, isterseniz ayarlayabilirsiniz
    private bool isReloading = false; // Yeniden yükleme durumu
    //public int weaponLevel = 1; // Silahýn baþlangýç seviyesi
    private int pierceCount;
    private float pierceFalloff;
    public float elementalBonusDamage; // Elementsel bonus hasar, isterseniz ayarlayabilirsiniz
    public int bounceCount;
    public float bounceRange;

    public GameObject bulletPrefab;

    private Transform firePoint; // Merminin çýkacaðý nokta, eðer prefab içinde yoksa bu referansý kullanacaðýz
    private float fireTimer = 0f;
    private PlayerStats playerStats;
    //public WeaponData weaponData; // Silah verilerini tutan ScriptableObject

    private float currentFireDelay;

    [SerializeField] private GameObject firePointMuzzle;

    System.Random rnd = new System.Random();
    void Start()
    {
        playerStats = PlayerStats.Instance; // Singleton’dan al
        baseRange = weaponData.range;
        baseDamage = weaponData.damage;
        baseFireRate = weaponData.fireRate;
        baseKnockbackForce = weaponData.knockbackForce;
        baseMaxAmmo = weaponData.maxAmmo + (weaponLevel * weaponData.maxAmmoLevelmultiplier); // Baþlangýçta maksimum mermi sayýsý
        currentAmmo = baseMaxAmmo; // Baþlangýçta maksimum mermi sayýsý
        reloadTime = weaponData.reloadTime; // Yeniden yükleme süresi
        bounceCount = weaponData.bounceCount;
        bounceRange = weaponData.bounceRange;
        currentFireDelay = GetAdjustedFireRate(); // Baþlangýç ateþ hýzý
        //fireTimer = Random.Range(0f, GetAdjustedFireRate()); // Baþlangýçta rastgele bir süre beklemesi için

        pierceFalloff = weaponData.pierceFalloff; // Her deliþ sonrasý hasar düþüþü (0..1 arasý deðer)
        pierceCount = weaponData.pierceCount; // -1 sonsuz deliþ için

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


        SetSprite(); // Silahýn görselini ayarla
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
                currentFireDelay = GetAdjustedFireRate(); // Her atýþtan sonra ateþ hýzýný güncelle
            }
        }
    }

    private IEnumerator PlayMuzzleFlash()
    {
        firePointMuzzle.SetActive(true);
        yield return new WaitForSeconds(0.05f); // 50ms yanýk kalsýn
        firePointMuzzle.SetActive(false);
    }

    bool IsTargetInRange(GameObject target)
    {
        if (target == null) return false;

        float dist = Vector2.Distance(transform.position, target.transform.position);
        return dist <= GetAdjustedRange();
    }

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
                Debug.LogWarning("FirePointAnimation bulunamadý! Hierarchy doðru mu?");
        }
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
        float adjustedFireRate = baseFireRate * playerMultiplier + (1 - weaponLevel) * weaponData.levelFireRateMultipler;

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

    int GetAdjustedBounceCount()
    {
        int count = 0;
        if (bounceCount <= 0)
            count = 0;
        else if(bounceCount > 0)
        {
            if (weaponLevel == 15)
                count = bounceCount + 3;
            else if (weaponLevel >= 10)
                count = bounceCount + 2;
            else if (weaponLevel >= 5)
                count = bounceCount + 1;
            else
                count = bounceCount;
        }
        return count;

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

    void Shoot(Vector2 direction)
    {
        //GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        if (!CanShoot()) return;

        currentAmmo--;

        if (currentAmmo <= 0)
        {
            StartCoroutine(Reload());
        }

        GameObject bullet = ObjectPoolManager.Instance.GetObject(weaponData.bulletname);

        if (bullet == null)
        {
            Debug.LogWarning("Bullet pool boþ veya prefab atanmadý!");
            return;
        }

        bullet.transform.position = firePoint.position;
        bullet.transform.rotation = firePoint.rotation;

        ElectricBullet mermi = bullet.GetComponent<ElectricBullet>();

        if (mermi == null)
        {
            Debug.LogError("Bullet prefabýnda Mermi scripti yok!");
            ObjectPoolManager.Instance.ReturnObject(weaponData.bulletname, bullet);
            return;
        }

        SoundManager.Instance.PlaySound(weaponData.shootSound); // Silahýn ateþ sesi


        mermi.Setup(
            GetAdjustedDamage(),     // Damage
            direction,               // Yön
            GetAdjustedRange(),
            baseKnockbackForce,
            pierceCount,
            pierceFalloff,
            GetAdjustedBounceCount(),
            bounceRange
        );

        StartCoroutine(PlayMuzzleFlash()); // Muzzle flash efektini oynat
    }

    protected IEnumerator Reload()
    {
        isReloading = true;
        // reload animasyonu/sesi burada oynatýlabilir
        yield return new WaitForSeconds(GetAdjustedReloadTime());
        currentAmmo = baseMaxAmmo;
        isReloading = false;
    }

    protected bool CanShoot()
    {
        return currentAmmo > 0 && !isReloading;
    }
}
