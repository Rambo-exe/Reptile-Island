using UnityEngine;

public class IceWeapon : BaseSilah
{
    [Header("Silah statlarý")]
    private float baseDamage;
    private float baseFireRate;
    private float baseRange;
    public int weaponLevel = 1; // Silahýn baþlangýç seviyesi
    public int elementalBonusDamage; // Elementsel bonus hasar, isterseniz ayarlayabilirsiniz

    public GameObject bulletPrefab;

    private Transform firePoint; // Merminin çýkacaðý nokta, eðer prefab içinde yoksa bu referansý kullanacaðýz
    private float fireTimer = 0f;
    private PlayerStats playerStats;
    //public WeaponData weaponData; // Silah verilerini tutan ScriptableObject

    [SerializeField] private GameObject firePointMuzzle;

    void Start()
    {
        playerStats = PlayerStats.Instance; // Singleton’dan al
        baseRange = weaponData.range;
        baseDamage = weaponData.damage;
        baseFireRate = weaponData.fireRate;



        //fireTimer = Random.Range(0f, GetAdjustedFireRate()); // Baþlangýçta rastgele bir süre beklemesi için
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

            if (fireTimer >= GetAdjustedFireRate())
            {
                Shoot(direction);
                fireTimer = 0f;
            }
        }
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
    }

    float GetAdjustedDamage()
    {
        float levelMultiplier = (weaponLevel - 1) * weaponData.levelDamageMultipler; // Her seviye %25 artýþ
        float dmg = (baseDamage + levelMultiplier) * (1 + playerStats.ingameDamage / 100f) + elementalBonusDamage;
        return Mathf.Max(0.1f, dmg);

    }

    float GetAdjustedFireRate()
    {
        float levelMultiplier = 1f - (weaponLevel - 1) * 0.1f; // Her seviye %10 hýzlanma
        return baseFireRate / (1 + playerStats.ingameFireRate / 10f) * levelMultiplier;
    }

    float GetAdjustedRange()
    {
        return baseRange * (1 + playerStats.range / 10f);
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

        GameObject bullet = ObjectPoolManager.Instance.GetObject(weaponData.bulletname);

        if (bullet == null)
        {
            Debug.LogWarning("Bullet pool boþ veya prefab atanmadý!");
            return;
        }

        bullet.transform.position = firePoint.position;
        bullet.transform.rotation = firePoint.rotation;

        IceSis mermi = bullet.GetComponent<IceSis>();

        if (mermi == null)
        {
            Debug.LogError("Bullet prefabýnda Mermi scripti yok!");
            ObjectPoolManager.Instance.ReturnObject(weaponData.bulletname, bullet);
            return;
        }

        SoundManager.Instance.PlaySound(weaponData.shootSound); // Silahýn ateþ sesi


        mermi.Setup(
            GetAdjustedDamage(),     // Damage
            direction               // Yön
            //GetAdjustedRange()     // Range
                                   //75f                       // Ýstersen hýz da buradan gönder (opsiyonel)
        );
    }
}
