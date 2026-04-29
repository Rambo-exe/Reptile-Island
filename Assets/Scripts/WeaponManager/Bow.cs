using UnityEngine;
using System.Collections;

public class Bow : BaseSilah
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

    public GameObject bulletPrefab;

    public Transform firePoint; // Merminin çýkacaðý nokta, eðer prefab içinde yoksa bu referansý kullanacaðýz
    private float fireTimer = 0f;
    private PlayerStats playerStats;
    //public WeaponData weaponData; // Silah verilerini tutan ScriptableObject

    private float currentFireDelay;

    public Animator bowAnimator; // Yay animatörü

    private Vector2 lastShootDir; // Son atýþ yönü, varsayýlan olarak saða bakýyor
    public float elementalBonusDamage;

    System.Random rnd = new System.Random();
    void Start()
    {
        playerStats = PlayerStats.Instance; // Singleton’dan al
        baseRange = weaponData.range;
        baseDamage = weaponData.damage;
        baseFireRate = weaponData.fireRate;
        baseKnockbackForce = weaponData.knockbackForce;
        baseMaxAmmo = weaponData.maxAmmo; // Baþlangýçta maksimum mermi sayýsý
        currentAmmo = baseMaxAmmo; // Baþlangýçta maksimum mermi sayýsý
        reloadTime = weaponData.reloadTime; // Yeniden yükleme süresi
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

        //fireTimer = Random.Range(0f, GetAdjustedFireRate()); // Baþlangýçta rastgele bir süre beklemesi için

        pierceFalloff = weaponData.pierceFalloff; // Her deliþ sonrasý hasar düþüþü (0..1 arasý deðer)
        pierceCount = weaponData.pierceCount; // -1 sonsuz deliþ için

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
                direction = (currentTarget.transform.position - transform.position).normalized;
                lastShootDir = GetShootDirection(); // Yönü kaydet
                bowAnimator.SetTrigger("Shoot"); // Yay ateþleme animasyonunu tetikle
                fireTimer = 0f;
                currentFireDelay = GetAdjustedFireRate(); // Her atýþtan sonra ateþ hýzýný güncelle
            }
        }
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
        if (bowAnimator == null)
        {
            bowAnimator = GetComponentInChildren<Animator>();
            if (bowAnimator == null)
            {
                Debug.LogError($"{gameObject.name} için Animator bulunamadý!");
            }
        }
    }

    public Vector2 GetShootDirection()
    {
        if (currentTarget == null)
            return transform.right; // varsayýlan saða

        return (currentTarget.transform.position - transform.position).normalized;
    }

    bool IsTargetInRange(GameObject target)
    {
        if (target == null) return false;

        float dist = Vector2.Distance(transform.position, target.transform.position);
        return dist <= GetAdjustedRange();
    }

    float GetAdjustedDamage()
    {
        float levelMultiplier = 1f + (weaponLevel - 1) * 0.25f; // Her seviye %25 artýþ
        return baseDamage * levelMultiplier * (1 + playerStats.ingameDamage / 100f) + elementalBonusDamage;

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
        return baseRange * (1 + playerStats.range / 100f);
    }
    float GetAdjustedReloadTime()
    {
        // Player attack speed: %100 = 1.0 çarpan
        float playerMultiplier = 1f / (1f + playerStats.ingameFireRate / 100f);

        // Fire rate hesapla
        float adjustedFireRate = baseFireRate * playerMultiplier;

        // Minimum sýnýr: 0.1 saniye
        return Mathf.Max(adjustedFireRate, 0.1f);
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

    public void Shoot()
    {
        //GameObject bullet = Instantiate(bulletPrefab, firePoint.position, firePoint.rotation);

        //if (!CanShoot()) return;

        //currentAmmo--;

        //if (currentAmmo <= 0)
        //{
        //    StartCoroutine(Reload());
        //}

        GameObject bullet = ObjectPoolManager.Instance.GetObject(weaponData.bulletname);

        if (bullet == null)
        {
            Debug.LogWarning("Bullet pool boþ veya prefab atanmadý!");
            return;
        }

        bullet.transform.position = firePoint.position;

        float angle = Mathf.Atan2(lastShootDir.y, lastShootDir.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);

        Mermi mermi = bullet.GetComponent<Mermi>();

        if (mermi == null)
        {
            Debug.LogError("Bullet prefabýnda Mermi scripti yok!");
            ObjectPoolManager.Instance.ReturnObject(weaponData.bulletname, bullet);
            return;
        }

        SoundManager.Instance.PlaySound(weaponData.shootSound); // Silahýn ateþ sesi


        mermi.Setup(
            GetAdjustedDamage(),     // Damage
            GetShootDirection(),               // Yön
            GetAdjustedRange(),
            baseKnockbackForce,
            pierceCount,
            pierceFalloff// Geri itme kuvveti, isterseniz ayarlayabilirsiniz
        //75f                       // Ýstersen hýz da buradan gönder (opsiyonel)
        );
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
