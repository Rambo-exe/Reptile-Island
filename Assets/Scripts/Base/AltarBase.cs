using UnityEngine;

public class AltarBase : BaseBuilding
{
    [Header("Altar Ayarlarý")]
    public float effectRange = 5f;
    public int maxSoulCharge = 10;
    private int currentSoulCharge = 0;

    [Header("Hasar Ayarlarý")]
    public int effectDamage = 5;
    public LayerMask enemyLayer;

    [Header("Vuruþ Noktalarý ve Prefab")]
    public Transform[] firePoints;
    public GameObject waveBulletPrefab;

    [Header("Dolum Barý")]
    public Transform chargeBarFill;
    public Transform healthBarFill;
    private Vector3 initialBarScale;
    private Vector3 currentBarScale;

    private Animator animator;

    private void Awake()
    {
        chargeBarFill = transform.Find("ChargeBar/ChargeBarFill");
        if (chargeBarFill != null)
            initialBarScale = chargeBarFill.localScale;
        else
            Debug.LogWarning("ChargeBarFill not found! Please assign it in the inspector.");

        healthBarFill = transform.Find("HealthBarBack/HealthBarFill");
        if (healthBarFill != null)
            currentBarScale = healthBarFill.localScale;
        else
            Debug.LogWarning("dasdasda");

        animator = GetComponent<Animator>();
    }

    protected override void Start()
    {
        base.Start();
        currentSoulCharge = 0;
        UpdateChargeBar();

        EnemyEvents.OnEnemyDied += OnEnemyDied;
    }

    private void OnDestroy()
    {
        EnemyEvents.OnEnemyDied -= OnEnemyDied;
    }

    public void OnEnemyDied(Vector3 deathPos)
    {
        float distance = Vector3.Distance(transform.position, deathPos);
        if (distance <= effectRange)
        {
            currentSoulCharge++;
            UpdateChargeBar();

            if (currentSoulCharge >= data.soulCharge)
            {
                ActivateEffect(null);
                currentSoulCharge = 0;
                UpdateChargeBar();
            }
        }
    }

    private float lastEffectTime = -999f;
    public float effectCooldown = 1.5f; // saniye
    public override void ActivateEffect(GameObject target)
    {
        if (Time.time - lastEffectTime < effectCooldown) return; // spam korumasý

        lastEffectTime = Time.time;

        
        // Ayný anda yakýn düþmanlara AOE hasar da verebilir
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, effectRange + 2, enemyLayer);
        foreach (Collider2D enemyCol in enemies)
        {
            Enemy enemy = enemyCol.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(GetAdjustedDamage(), false, 0, "_FlashBurn");
            }
        }
        animator.SetTrigger("Fire");
        

        /*
        int count = Physics2D.OverlapCircleNonAlloc(transform.position, effectRange + 3f, enemyBuffer, enemyLayer);
        for (int i = 0; i < count; i++)
        {
            Enemy enemy = enemyBuffer[i].GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(effectDamage, false, 0, "_FlashBurn");
            }
        }

        animator.SetTrigger("Fire");
        */


    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        UpdateHealthBar();
    }

    private void UpdateHealthBar()
    {
        if (healthBarFill == null)
            return;

        float fillRatio = Mathf.Clamp01((float)currentHealth / maxHealth);
        healthBarFill.localScale = new Vector3(currentBarScale.x * fillRatio, currentBarScale.y, currentBarScale.z);
    }

    private void UpdateChargeBar()
    {
        if (chargeBarFill == null)
            return;

        float fillRatio = Mathf.Clamp01((float)currentSoulCharge / data.soulCharge);
        chargeBarFill.localScale = new Vector3(initialBarScale.x * fillRatio, initialBarScale.y, initialBarScale.z);
    }

    float GetAdjustedDamage()
    {
        // bina level’i
        float levelMult = (level - 1) * data.damageMultiplier;
        return (data.damage + levelMult) * (1 + PlayerStats.Instance.engine / 100f) + elementalBonusDamage;
    }

    protected override void ApplyUpgrade()
    {
        /*maxSoulCharge = Mathf.Max(1, maxSoulCharge - 2); // Daha hýzlý dolsun
        effectDamage += 10;*/
    }

    protected override void ApplyDowngrade()
    {
        /*maxSoulCharge += 2;
        effectDamage -= 10;*/
    }
}
