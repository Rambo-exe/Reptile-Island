using UnityEngine;
using System.Collections;
public class Sapan : BaseBuilding   
{
    [Header("Sapan Statları")]
    private Transform firePointUpLeft;
    private Transform firePointUpRight;
    private Transform firePointDownLeft;
    private Transform firePointDownRight;
    private Transform currentFirePoint;

    private GameObject currentTarget;
    private Animator animator;

    private float baseDamage;
    private float baseFireRate;
    private float baseRange;
    private float baseKnockbackForce;
    private int pierceCount;
    private float pierceFalloff;

    private float fireTimer;
    private float currentFireDelay;

    protected override void Start()
    {
        base.Start();

        baseDamage = data.damage;
        baseFireRate = data.fireRate;
        baseRange = data.range;
        baseKnockbackForce = data.knockbackForce;
        pierceCount = data.pierceCount;
        pierceFalloff = data.pierceFalloff;

        currentFireDelay = GetAdjustedFireRate();

        animator = GetComponent<Animator>();
    }

    private void Awake()
    {
        firePointUpLeft = transform.Find("FirePointUpLeft");
        firePointUpRight = transform.Find("FirePointUpRight");
        firePointDownLeft = transform.Find("FirePointDownLeft");
        firePointDownRight = transform.Find("FirePointDownRight");

        if (!firePointUpLeft || !firePointUpRight || !firePointDownLeft || !firePointDownRight)
        {
            Debug.LogError($"{gameObject.name} için firepointler eksik!");
        }
    }

    void Update()
    {
        if (IsPreview) return;

        fireTimer += Time.deltaTime;

        if (currentTarget == null || !IsTargetInRange(currentTarget))
        {
            currentTarget = FindClosestEnemy();
        }

        if (currentTarget != null)
        {
            UpdateFacing(currentTarget.transform);

            if (fireTimer >= currentFireDelay)
            {
                fireTimer = 0f;
                currentFireDelay = GetAdjustedFireRate();

                // Direction parametresine göre doğru animasyon oynatılacak
                animator.SetTrigger("Shoot");
            }
        }
        else
        {
            //animator.SetTrigger("Idle");
        }
    }

    private void UpdateFacing(Transform target)
    {
        if (target == null) return;

        Vector2 dir = (target.position - transform.position).normalized;

        if (dir.x >= 0 && dir.y >= 0) // sağ üst
        {
            currentFirePoint = firePointUpRight;
            animator.SetInteger("Direction", 0);
        }
        else if (dir.x < 0 && dir.y >= 0) // sol üst
        {
            currentFirePoint = firePointUpLeft;
            animator.SetInteger("Direction", 1);
        }
        else if (dir.x >= 0 && dir.y < 0) // sağ alt
        {
            currentFirePoint = firePointDownRight;
            animator.SetInteger("Direction", 2);
        }
        else if (dir.x < 0 && dir.y < 0) // sol alt
        {
            currentFirePoint = firePointDownLeft;
            animator.SetInteger("Direction", 3);
        }
    }

    // Animasyonun son karesine eklenecek Animation Event
    public void Shot()
    {
        if (currentTarget == null || currentFirePoint == null) return;

        Vector2 direction = (currentTarget.transform.position - currentFirePoint.position).normalized;

        GameObject bullet = ObjectPoolManager.Instance.GetObject(data.bulletname);
        if (bullet == null) return;

        bullet.transform.position = currentFirePoint.position;
        bullet.transform.rotation = currentFirePoint.rotation;

        Mermi m = bullet.GetComponent<Mermi>();
        if (m != null)
        {
            m.Setup(
                GetAdjustedDamage(),
                direction,
                GetAdjustedRange(),
                baseKnockbackForce,
                pierceCount,
                pierceFalloff
            );
        }
    }

    private GameObject FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closest = null;
        float shortest = baseRange;

        foreach (GameObject e in enemies)
        {
            float dist = Vector2.Distance(transform.position, e.transform.position);
            if (dist < shortest)
            {
                shortest = dist;
                closest = e;
            }
        }

        return closest;
    }

    private bool IsTargetInRange(GameObject target)
    {
        if (target == null) return false;
        return Vector2.Distance(transform.position, target.transform.position) <= baseRange;
    }

    float GetAdjustedDamage()
    {
        float levelMult = (level - 1) * data.damageMultiplier;

        float dmg = (baseDamage + levelMult) * (1 + PlayerStats.Instance.engine / 100f) + elementalBonusDamage;
        return Mathf.Max(0.1f , dmg);
    }

    float GetAdjustedFireRate()
    {
        // fireRate → saniyede kac atis, bunu gecikmeye cevirmek icin 1 / fireRate de kullanabilirsin
        float playerMultiplier = 1f / (1f + PlayerStats.Instance.ingameFireRate / 100f);

        // Fire rate hesapla
        float adjustedFireRate = baseFireRate * playerMultiplier + (1 - level) * data.fireRateMultiplier;

        // Minimum sınır: 0.1 saniye
        return Mathf.Max(adjustedFireRate, 0.1f);
    }

    float GetAdjustedRange()
    {
        float range = baseRange + ((level - 1) * data.attackRangeMultiplier);
        return Mathf.Max(1, range);
    }

    public override void ActivateEffect(GameObject target) { }

    protected override void ApplyUpgrade()
    {
        RecomputeStatsFromData();
    }

    protected override void ApplyDowngrade()
    {
        RecomputeStatsFromData();
    }

    protected override void OnAfterStatsRecomputed()
    {
        baseDamage = data.damage;
        baseRange = data.range;
    }
}
