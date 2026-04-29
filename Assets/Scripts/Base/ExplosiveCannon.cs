using UnityEngine;
using System.Collections;

public class ExplosiveCannon : BaseBuilding
{
    [Header("Top Kulesi Statları")]
    private Transform leftFirePoint;
    public Transform firePoint;
    private Transform currentFirePoint;
    public Transform visualRoot;

    public GameObject firePointMuzzle;
    private GameObject currentTarget;

    [SerializeField] private SpriteRenderer spriteRenderer;

    //public Sprite defaultSprite;
    //public Sprite flippedSprite;

    private float baseDamage;
    private float baseFireRate;
    private float baseRange;
    private float baseKnockbackForce;
    private int pierceCount;
    private float pierceFalloff;

    private float fireTimer;
    private float currentFireDelay;
    private Vector2 direction;
    [SerializeField] public Animator animator;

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
        //spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        //animator = GetComponentInChildren<Animator>();
        visualRoot = transform.Find("VisualRoot");

    }

    private void Awake()
    { 
        if (firePoint == null)
        {
            firePoint = transform.Find("FirePoint");
            if (firePoint == null)
            {
                Debug.LogError($"{gameObject.name} için RightFirePoint bulunamadı!");
            }
        }
    }

    void Update()
    {
        if (IsPreview) return; // Preview modda 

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
                direction = (currentTarget.transform.position - firePoint.position).normalized;

                ShootAnim();
                fireTimer = 0f;
                currentFireDelay = GetAdjustedFireRate();
            }
        }
    }

    private void UpdateFacing(Transform target)
    {
        if (target == null) return;

        bool facingRight = target.position.x > transform.position.x;

        // Görseli mirror et
        Vector3 scale = visualRoot.localScale;
        scale.x = facingRight ? 1 : -1;
        visualRoot.localScale = scale;

        // FirePoint’i mirror et
        Vector3 fp = firePoint.localPosition;
        fp.x = Mathf.Abs(fp.x) * (facingRight ? 1 : -1);
        firePoint.localPosition = fp;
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

    private void ShootAnim()
    {
        animator.SetTrigger("Shoot");
    }
    public void Shoot()
    {
        if (firePoint == null) return;

        GameObject bullet = ObjectPoolManager.Instance.GetObject(data.bulletname);
        if (bullet == null) return;

        bullet.transform.position = firePoint.position;

        Vector2 dir = (currentTarget.transform.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;
        bullet.transform.rotation = Quaternion.Euler(0, 0, angle);

        //bullet.transform.rotation = currentFirePoint.rotation;

        ExplosiveBullet m = bullet.GetComponent<ExplosiveBullet>();
        if (m != null)
        {
            m.Setup(
                GetAdjustedDamage(), // damage
                direction,
                GetAdjustedRange(),
                baseKnockbackForce
            );
        }

        // Ses + Muzzle flash
        if (!string.IsNullOrEmpty(data.shootSound))
            //SoundManager.Instance.PlaySound(data.shootSound);

            if (firePointMuzzle != null)
                StartCoroutine(PlayMuzzleFlash());
    }

    private IEnumerator PlayMuzzleFlash()
    {
        firePointMuzzle.SetActive(true);
        yield return new WaitForSeconds(0.05f);
        firePointMuzzle.SetActive(false);
    }

    float GetAdjustedDamage()
    {
        // bina level’i
        float lvlmult = (level - 1) * data.damageMultiplier;  // her level damagemultipler kadar artar 
        //float damage = baseDamage * data.damageMultiplier * level + baseDamage * data.damageMultiplier * level * PlayerStats.Instance.damage / 100;
        float dmg = (baseDamage + lvlmult) * (1 + PlayerStats.Instance.engine / 100f) + elementalBonusDamage;
        return Mathf.Max(0.1f, dmg);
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
        // bina level’i
        float range = baseRange + ((level - 1) * data.attackRangeMultiplier);
        return Mathf.Max(1, range);
    }

    public override void ActivateEffect(GameObject target)
    {
        // Burada ekstra efektler tanimlanabilir
    }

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
        // Level’e göre stat
        baseDamage = data.damage;
        baseRange = data.range;
    }
}
