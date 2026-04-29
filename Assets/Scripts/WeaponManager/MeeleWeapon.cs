using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class MeeleWeapon : BaseSilah
{
    public float baseDamage = 20f;
    public LayerMask enemyLayer;
    private float damage;
    public float baseRange = 2.5f; // Saldırı menzili
    public float baseFireRate = 1f; // Saldırı hızı (saniyede kaç saldırı)
    public float detectionRange; // Düşman tespiti için menzil
    public float currentAttackRange; // Güncel saldırı menzili
    private PlayerStats playerStats; // Oyuncu istatistiklerini tutan referans

    private BoxCollider2D weaponCollider;
    private Animator animator;
    private bool isAttacking = false;
    private bool isCrit = false; // Kritik vuruş kontrolü için ekledim
    public float knockbackForce = 5f; // Geri itme kuvveti, isterseniz ayarlayabilirsiniz
    public Transform swordVisual; // Kılıç görseli, isterseniz ayarlayabilirsiniz

    //public int weaponLevel = 1; // Silahın başlangıç seviyesi

    private Vector2 attackDirection;

    public Vector2 BaseColliderSize; // Başlangıçta collider boyutunu tutmak için ekledim
    public Vector2 BaseColliderOffset; // Başlangıçta collider offset'ini tutmak için ekledim
    public Vector3 BaseVisualScale; // Başlangıçta görsel ölçeğini tutmak için ekledim

    private float fireTimer = 0f; // Saldırı zamanlayıcısı

    private float currentFireDelay; // Güncel ateş hızı
    //private float currentAttackRange; // Güncel saldırı menzili
    private float currentAttackFireRate;
    private float currentAttackDamage;

    public float elementalBonusDamage;


    private void Awake()
    {
        //StartCoroutine(FindPlayerStats()); // PlayerStats oluşana kadar bekle
        weaponCollider = GetComponentInChildren<BoxCollider2D>();
        weaponCollider.enabled = false;

        animator = GetComponentInChildren<Animator>();

        detectionRange = baseRange + 2f; // Düşman tespiti için
        damage = baseDamage; // Başlangıç hasarı
        
        swordVisual = transform.Find(weaponData.visualName); // Kılıç görselini bul (eğer varsa)

        SetSprite(); // Silahın görselini ayarla

    }

    //private void Start()
    //{

    //    // Başlangıçta collider ve görsel boyutlarını ayarla
    //    BaseColliderSize = weaponCollider.size;
    //    BaseColliderOffset = weaponCollider.offset;
    //    BaseVisualScale = swordVisual.localScale;

    //    baseRange = weaponData.range;
    //    baseDamage = weaponData.damage;
    //    baseFireRate = weaponData.fireRate;
    //    knockbackForce = weaponData.knockbackForce;



    //    //playerStats = PlayerStats.Instance; // Singleton’dan al
    //    currentAttackFireRate = GetAdjustedFireRate(); // Başlangıç ateş hızı
    //    currentAttackRange = GetAdjustedRange(); // Başlangıç saldırı menzili
    //    currentAttackDamage = GetAdjustedDamage(); // Başlangıç hasar
    //    detectionRange = currentAttackRange + 2f; // Düşman tespiti için

    //    UpdateWeaponScale(); // Başlangıçta collider ve görsel boyutlarını ayarla
    //}

    private IEnumerator Start()
    {
        // PlayerStats hazır olana kadar bekle
        while (PlayerStats.Instance == null)
            yield return null;

        playerStats = PlayerStats.Instance;

        // Geri kalan başlatmalar
        BaseColliderSize = weaponCollider.size;
        BaseColliderOffset = weaponCollider.offset;
        BaseVisualScale = swordVisual.localScale;

        baseRange = weaponData.range;
        baseDamage = weaponData.damage;
        baseFireRate = weaponData.fireRate;
        knockbackForce = weaponData.knockbackForce;

        currentAttackFireRate = GetAdjustedFireRate();
        currentAttackRange = GetAdjustedRange();
        currentAttackDamage = GetAdjustedDamage();
        detectionRange = currentAttackRange + 2f;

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

        UpdateWeaponScale();
    }
    private IEnumerator FindPlayerStats()
    {
        while (PlayerStats.Instance == null)
        {
            yield return null; // PlayerStats oluşana kadar bekle
        }
        playerStats = PlayerStats.Instance; // PlayerStats oluştuğunda referansı al
    }

    void Update()
    {
        fireTimer += Time.deltaTime;
        if (!isAttacking)
        {
            Transform target = GetNearestEnemyInRange(detectionRange);
           
            if (target != null)
            {
                FaceTarget(target);
                float distance = Vector2.Distance(transform.position, target.position);
                if (distance <= baseRange && fireTimer >= currentFireDelay)
                {
                    fireTimer = 0f;
                    currentFireDelay = GetAdjustedFireRate(); // Her seferde güncelle
                    Attack(target);
                }
            }
        }
    }

    private bool IsEnemyInRange()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, 1.5f, enemyLayer);
        return enemies.Length > 0;
    }

    

    private void UpdateWeaponScale()
    {
        currentAttackRange = playerStats.range; // Oyuncunun saldırı menzilini al
        // Collider ayarı
        //Vector2 size = BaseColliderSize;
        //size.y += currentAttackRange / 100f;
        //weaponCollider.size = size;

        //Vector2 offset = BaseColliderOffset;
        //offset.y += currentAttackRange / 100f;
        //offset.x = BaseColliderOffset.x; // X offset'i sabit tut
        //weaponCollider.offset = offset;

        // Görsel uzasın (isteğe bağlı)
        Vector3 scale = swordVisual.localScale;
        scale.y += currentAttackRange / 100f;
        swordVisual.localScale = scale;
    }

    private void ResizeWeapon()
    {
        weaponCollider.size = BaseColliderSize; // Başlangıç boyutuna geri döndür
        weaponCollider.offset = BaseColliderOffset; // Başlangıç offset'ine geri döndür
        swordVisual.localScale = BaseVisualScale; // Başlangıç ölçeğine geri döndür
    }

    private Transform GetNearestEnemyInRange(float range)
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, range, enemyLayer);
        float closestDistance = Mathf.Infinity;
        Transform nearestEnemy = null;

        foreach (Collider2D enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < closestDistance)
            {
                closestDistance = dist;
                nearestEnemy = enemy.transform;
            }
        }

        return nearestEnemy;
    }

    private void FaceTarget(Transform target)
    {
        // Flip scale (gerekliyse)
        //Vector3 scale = transform.localScale;
        //scale.y = direction.x < 0 ? -1 : 1;
        //transform.localScale = scale;

        //Vector2 direction = (target.transform.position - transform.position).normalized;
        //float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        //transform.rotation = Quaternion.Euler(0, 0, angle);

        Vector2 direction = (target.position - transform.position).normalized;
        transform.right = direction;
        attackDirection = direction;
    }

    private void Attack(Transform target)
    {
        Vector2 direction = (target.position - transform.position).normalized;
        transform.right = direction;

        // Flip işlemi
        Vector3 scale = transform.localScale;
        scale.y = direction.x < 0 ? -1 : 1;
        transform.localScale = scale;

        //// Sorting Order (arkada mı önde mi?)
        //float angle = transform.eulerAngles.z;
        //weaponRenderer.sortingOrder = (angle > 0f && angle < 180f)
        //    ? characterRenderer.sortingOrder - 1
        //    : characterRenderer.sortingOrder + 1;

        isAttacking = true;
        animator.SetTrigger("Attack");
    }

    // Animation Event ile çağrılacak
    public void EnableHitbox()
    {
        //UpdateWeaponScale(); // Saldırı menzilini güncelle
        weaponCollider.enabled = true;
    }

    // Animation Event ile çağrılacak
    public void DisableHitbox()
    {
        weaponCollider.enabled = false;
    }

    // Animation Event ile çağrılacak (animasyon sonunda)
    public void EndAttack()
    {
        isAttacking = false;
        //ResizeWeapon(); // Saldırı menzilini başlangıç boyutuna geri döndür
    }

    public void ExtendSword()
    {
        UpdateWeaponScale(); // Saldırı menzilini güncelle
    }
    public void ResetSword()
    {
        ResizeWeapon(); // Saldırı menzilini başlangıç boyutuna geri döndür
    }

    System.Random rnd = new System.Random();

    float GetAdjustedDamage()
    {
        float levelMultiplier = 1f + (weaponLevel - 1) * 0.25f; // Her seviye %25 artış
        return baseDamage * levelMultiplier * (1 + playerStats.ingameDamage / 100f) + elementalBonusDamage;

    }

    float GetAdjustedFireRate()
    {
        if (playerStats == null)
            playerStats = PlayerStats.Instance;
        // Player attack speed: %100 = 1.0 çarpan
        float playerMultiplier = 1f / (1f + playerStats.ingameFireRate / 100f);

        // Fire rate hesapla
        float adjustedFireRate = baseFireRate * playerMultiplier;

        // Minimum sınır: 0.1 saniye
        return Mathf.Max(adjustedFireRate, 0.1f);
    }

    float GetAdjustedRange()
    {
        return baseRange * (1 + playerStats.range / 100f);
    }

    public void HandleHit(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            if (other.CompareTag("Enemy"))
            {
                int random = rnd.Next(1, 101);
                int critChance = (int)PlayerStats.Instance.critChance; // Oyuncunun kritik şansını al
                damage = GetAdjustedDamage(); // Hasarı başlangıçta baseDamage olarak ayarla

                if (random <= critChance)
                {
                    damage *= 2; // Kritik hasar, hasarı iki katına çıkarır
                    isCrit = true; // Kritik vuruş yapıldı
                                   //Debug.Log("Kritik Vuruş!" + damage);
                }
                other.GetComponent<Enemy>().TakeDamage(damage, isCrit, knockbackForce, "yok");
                //other.GetComponent<Enemy>().ApplyKnockback(transform.position, 5f, 0.2f);
                isCrit = false; // Kritik vuruşu sıfırla
            }
        }
    }


    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            if (other.CompareTag("Enemy"))
            {
                int random = rnd.Next(1, 101);
                int critChance = (int)PlayerStats.Instance.critChance; // Oyuncunun kritik şansını al
                damage = currentAttackDamage; // Hasarı başlangıçta baseDamage olarak ayarla

                if (random <= critChance)
                {
                    damage = 2 * currentAttackDamage; // Kritik hasar, hasarı iki katına çıkarır
                    isCrit = true; // Kritik vuruş yapıldı
                                   //Debug.Log("Kritik Vuruş!" + damage);
                }
                other.GetComponent<Enemy>().TakeDamage(damage, isCrit, knockbackForce, "yok");
                //other.GetComponent<Enemy>().ApplyKnockback(transform.position, 5f, 0.2f);
                isCrit = false; // Kritik vuruşu sıfırla
            }
        }
    }
}
