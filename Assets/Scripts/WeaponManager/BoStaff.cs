using UnityEngine;
using System.Collections;

public class BoStaff : BaseSilah
{
    public float baseDamage;
    public float baseRange;
    public float baseFireRate;
    public float knockbackForce;
    public float elementalBonusDamage;
    public LayerMask enemyLayer;

    private float currentAttackDamage;
    private float currentFireDelay;
    private float fireTimer;
    private PlayerStats playerStats;

    private Animator animator;
    private Collider2D weaponCollider;

    public BoxCollider2D thrustCollider;    // thrust için
    public CircleCollider2D spinCollider;   // spin için

    private bool isAttacking = false;
    private bool isCrit = false;

    public Transform staffVisual; // Bo staff sprite
    private Vector3 baseVisualScale;

    private enum AttackPhase { None, Thrust, Spin }
    private AttackPhase currentPhase = AttackPhase.None;

    private void Awake()
    {
        //weaponCollider = GetComponentInChildren<Collider2D>();
        //if (weaponCollider != null) weaponCollider.enabled = false;

        thrustCollider = GetComponentInChildren<BoxCollider2D>();
        spinCollider = GetComponentInChildren<CircleCollider2D>();

        if (thrustCollider != null) thrustCollider.enabled = false;
        if (spinCollider != null) spinCollider.enabled = false;

        animator = GetComponentInChildren<Animator>();

        if (staffVisual == null)
            staffVisual = transform.Find(weaponData.visualName);

        if (staffVisual != null)
            baseVisualScale = staffVisual.localScale;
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
        currentAttackDamage = GetAdjustedDamage();
    }

    void Update()
    {
        fireTimer += Time.deltaTime;
        if (!isAttacking && fireTimer >= currentFireDelay)
        {
            Transform target = GetNearestEnemyInRange(baseRange + 1.5f);
            if (target != null)
            {
                FaceTarget(target);
                fireTimer = 0f;
                StartCoroutine(AttackCombo());
            }
        }
    }

    private IEnumerator AttackCombo()
    {
        isAttacking = true;

        // 1. Phase: Thrust
        currentPhase = AttackPhase.Thrust;
        animator.SetTrigger("Thrust");
        yield return new WaitForSeconds(0.3f); // thrust animasyon süresi

        // 2. Phase: Spin
        currentPhase = AttackPhase.Spin;
        animator.SetTrigger("Spin");
        yield return new WaitForSeconds(0.6f); // spin animasyon süresi

        currentPhase = AttackPhase.None;
        isAttacking = false;
    }

    // --- Animation Event ile çaðrýlacak ---
    public void EnableHitbox()
    {
        if (weaponCollider != null)
            weaponCollider.enabled = true;
    }



    public void DisableHitbox()
    {
        if (weaponCollider != null)
            weaponCollider.enabled = false;
    }

    public void EnableThrustHitbox()
    {
        if (thrustCollider != null) thrustCollider.enabled = true;
    }

    public void DisableThrustHitbox()
    {
        if (thrustCollider != null) thrustCollider.enabled = false;
    }

    public void EnableSpinHitbox()
    {
        if (spinCollider != null) spinCollider.enabled = true;
    }

    public void DisableSpinHitbox()
    {
        if (spinCollider != null) spinCollider.enabled = false;
    }

    public void EndAttack()
    {
        isAttacking = false;
        currentPhase = AttackPhase.None;
        if (staffVisual != null) staffVisual.localScale = baseVisualScale;

        if (thrustCollider != null) thrustCollider.enabled = false;
        if (spinCollider != null) spinCollider.enabled = false;
    }

    // Hasar verme
    private System.Random rnd = new System.Random();
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer) == 0 || !other.CompareTag("Enemy"))
            return;

        float damage = currentAttackDamage;

        int random = rnd.Next(1, 101);
        int critChance = (int)playerStats.critChance;
        if (random <= critChance)
        {
            damage *= 2;
            isCrit = true;
        }

        Enemy enemy = other.GetComponent<Enemy>();
        Vector2 hitDir = (enemy.transform.position - transform.position).normalized;
        enemy.TakeDamage(damage, isCrit, knockbackForce, "yok", hitDir);

        isCrit = false;
    }

    float damage;
    public void HandleHit(Collider2D other)
    {
        if (((1 << other.gameObject.layer) & enemyLayer) != 0)
        {
            if (other.CompareTag("Enemy"))
            {
                int random = rnd.Next(0, 100);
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

    // Yardýmcý fonksiyonlar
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

        Vector3 scale = transform.localScale;
        scale.y = direction.x < 0 ? -1 : 1;
        transform.localScale = scale;
    }

    float GetAdjustedDamage()
    {
        float levelMultiplier = (weaponLevel - 1) * weaponData.levelDamageMultipler;
        float dmg = (baseDamage + levelMultiplier) * (1 + playerStats.ingameDamage / 100f) + elementalBonusDamage;
        return Mathf.Max(0.1f, dmg);
    }

    float GetAdjustedFireRate()
    {
        float playerMultiplier = 1f / (1f + playerStats.ingameFireRate / 100f);
        float adjustedFireRate = baseFireRate * playerMultiplier + (1 - weaponLevel) * weaponData.levelFireRateMultipler;
        return Mathf.Max(adjustedFireRate, 0.1f);
    }
}
