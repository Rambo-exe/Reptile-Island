using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class Nancuku : BaseSilah
{
    public float baseDamage = 15f;
    public float baseRange = 2.5f; // Etki yarýçapý
    public float baseFireRate = 1f;
    public float knockbackForce = 5f;
    public float detectionRange;

    public LayerMask enemyLayer;

    private float currentAttackDamage;
    private float currentFireDelay;
    private float fireTimer;

    private PlayerStats playerStats;
    private Animator animator;
    private CircleCollider2D weaponCollider;

    private bool isAttacking = false;
    private bool isCrit = false;

    public Transform nunchakuVisual; // Nançuku sprite’ýný referans alacaðýz
    private Vector3 baseVisualScale; // Baþlangýç scale

    public float elementalBonusDamage;

    private void Awake()
    {
        weaponCollider = GetComponentInChildren<CircleCollider2D>();
        if (weaponCollider != null)
            weaponCollider.enabled = false;

        animator = GetComponentInChildren<Animator>();

        if (nunchakuVisual == null)
            nunchakuVisual = transform.Find(weaponData.visualName);

        if (nunchakuVisual != null)
            baseVisualScale = nunchakuVisual.localScale;
    }

    private IEnumerator Start()
    {
        while (PlayerStats.Instance == null)
            yield return null;

        playerStats = PlayerStats.Instance;

        baseRange = weaponData.range;
        baseDamage = weaponData.damage;
        baseFireRate = weaponData.fireRate;
        knockbackForce = weaponData.knockbackForce;
        detectionRange = GetDetectionRange(); // Detection range, attack range'in 1.5 katý olabilir

        currentFireDelay = GetAdjustedFireRate();
        currentAttackDamage = GetAdjustedDamage();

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

        //UpdateWeaponScale(); // Baþlangýçta scale ayarla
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
                    Attack();
                }
            }
        }
    }

    private void Attack()
    {
        isAttacking = true;
        animator.SetTrigger("Attack");
        UpdateWeaponScale(); // Her saldýrýda scale'i güncelle
    }

    // Animation Event
    public void EnableHitbox()
    {
        if (weaponCollider != null)
            weaponCollider.enabled = true;
    }

    // Animation Event
    public void DisableHitbox()
    {
        if (weaponCollider != null)
            weaponCollider.enabled = false;
    }

    // Animation Event
    public void EndAttack()
    {
        isAttacking = false;
        ResizeWeaponScale(); // Saldýrý bittiðinde scale'i eski haline getir
    }

    System.Random rnd = new System.Random();
    float damage;
    public void HandleHit(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            if (other.CompareTag("Enemy"))
            {
                int random = rnd.Next(1, 101);
                int critChance = (int)PlayerStats.Instance.critChance; // Oyuncunun kritik þansýný al
                damage = GetAdjustedDamage(); // Hasarý baþlangýçta baseDamage olarak ayarla

                if (random <= critChance)
                {
                    damage *= 2; // Kritik hasar, hasarý iki katýna çýkarýr
                    isCrit = true; // Kritik vuruþ yapýldý
                                   //Debug.Log("Kritik Vuruþ!" + damage);
                }
                Enemy enemy = other.GetComponent<Enemy>();
                Vector2 hitDir = (enemy.transform.position - transform.position).normalized;
                enemy.TakeDamage(damage, isCrit, knockbackForce, "yok", hitDir);
                //other.GetComponent<Enemy>().ApplyKnockback(transform.position, 5f, 0.2f);
                isCrit = false; // Kritik vuruþu sýfýrla
            }
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer) != 0 && other.CompareTag("Enemy"))
        {
            int random = Random.Range(0, 100);
            int critChance = (int)playerStats.critChance;

            float damage = currentAttackDamage;

            if (random <= critChance)
            {
                damage *= 2;
                isCrit = true;
            }

            other.GetComponent<Enemy>()?.TakeDamage(damage, isCrit, knockbackForce, "yok");
            isCrit = false;
        }
    }

    float GetAdjustedDamage()
    {
        float levelMultiplier = (weaponLevel - 1) * weaponData.levelDamageMultipler;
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

    private float GetAdjustedRange()
    {
        return Mathf.Max(baseRange * (1f + playerStats.range / 100f));
    }
    private float GetDetectionRange()
    {
        return GetAdjustedRange() + 1.5f;
    }

    /// <summary>
    /// Hem collider radius’unu hem görsel scale’i günceller
    /// </summary>
    private void UpdateWeaponScale()
    {
        float adjustedRange = baseRange * (1 + playerStats.range / 100f);

        if (nunchakuVisual != null)
        {
            float scaleFactor = adjustedRange / 3;
            nunchakuVisual.localScale = baseVisualScale * scaleFactor;
        }
    }
    private void ResizeWeaponScale()
    {
        if (nunchakuVisual != null)
            nunchakuVisual.localScale = baseVisualScale;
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
        Vector2 direction = (target.position - transform.position).normalized;
        transform.right = direction;

        // Flip scale
        Vector3 scale = transform.localScale;
        scale.y = direction.x < 0 ? -1 : 1;
        transform.localScale = scale;
    }
}
