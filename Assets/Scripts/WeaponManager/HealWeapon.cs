using UnityEngine;
using System.Collections;

public class HealWeapon : BaseSilah
{
    [Header("Silah statlarý")]
    private float healAmount;
    private float baseFireRate;
    private float baseRange;
    public float elementalBonusDamage; // Elementsel bonus hasar, isterseniz ayarlayabilirsiniz

    public GameObject bulletPrefab;

    public Transform firePoint; // Merminin çýkacaðý nokta, eðer prefab içinde yoksa bu referansý kullanacaðýz
    private float fireTimer = 0f;
    private PlayerStats playerStats;
    //public WeaponData weaponData; // Silah verilerini tutan ScriptableObject

    private float currentFireDelay;

    private Animator animator;

    [SerializeField] private GameObject firePointMuzzle;

    System.Random rnd = new System.Random();
    void Start()
    {
        playerStats = PlayerStats.Instance; // Singleton’dan al
        baseRange = weaponData.range;
        healAmount = weaponData.healAmount;
        baseFireRate = weaponData.fireRate;
        currentFireDelay = GetAdjustedFireRate(); // Baþlangýç ateþ hýzý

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

        animator = GetComponent<Animator>();

        SetSprite(); // Silahýn görselini ayarla
    }
    private GameObject currentTarget;
    void Update()
    {
        fireTimer += Time.deltaTime;
        
        BaseBuilding baseBuilding = currentTarget?.GetComponent<BaseBuilding>();

        if (currentTarget == null || baseBuilding.currentHealth >= baseBuilding.maxHealth || !IsTargetInRange(currentTarget))
        {
            currentTarget = FindClosestDamagedBuilding();
        }

        if (currentTarget != null)
        {
            Vector2 dir = (currentTarget.transform.position - transform.position).normalized;
            float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            if (fireTimer >= currentFireDelay)
            {
                Shoot(dir);
                fireTimer = 0f;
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
        float dmg = (healAmount + levelMultiplier) * (1 + playerStats.ingameDamage / 100f) + elementalBonusDamage;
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
    GameObject FindClosestDamagedBuilding()
    {
        GameObject[] buildings = GameObject.FindGameObjectsWithTag("Base");
        GameObject closest = null;
        float shortest = GetAdjustedRange();

        foreach (GameObject b in buildings)
        {
            BaseBuilding a = b.GetComponent<BaseBuilding>();
            if (a.currentHealth >= a.maxHealth) continue;

            float dist = Vector2.Distance(transform.position, b.transform.position);
            if (dist < shortest)
            {
                shortest = dist;
                closest = b;
            }
        }
        return closest;
    }

    void Shoot(Vector2 direction)
    {
        GameObject bullet = ObjectPoolManager.Instance.GetObject(weaponData.bulletname);

        if (bullet == null)
        {
            Debug.LogWarning("Bullet pool boþ veya prefab atanmadý!");
            return;
        }

        bullet.transform.position = firePoint.position;
        bullet.transform.rotation = firePoint.rotation;

        HealBullet mermi = bullet.GetComponent<HealBullet>();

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
            GetAdjustedRange()
        );

        if (animator != null)
        {
            animator.SetTrigger("Shoot");
        }

        StartCoroutine(PlayMuzzleFlash()); // Muzzle flash efektini oynat
    }
}
