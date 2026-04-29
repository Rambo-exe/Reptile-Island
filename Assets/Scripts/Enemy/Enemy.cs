using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;
using UnityEditor.Experimental.GraphView;

public abstract class Enemy : MonoBehaviour
{
    public EnemyData enemyData;

    public float moveSpeed;
    public int damage;
    public float maxHealth;
    private bool isSlowed = false;
    private float slowEndTime = 0f;
    private float originalSpeed; // Slow etkisi öncesi hýz
    public float baseHealth; // Temel saðlýk deðeri
    public float baseDamage; // Temel hasar deðeri
    public float baseSpeed;

    protected float currentHealth;
    protected Transform target;
    protected Transform player;

    private float damageCooldown = 1f;
    private float lastDamageTime = -999f;

    public bool isdead = false;

    public SpriteRenderer spriteRenderer; // Düþmanýn SpriteRenderer'ý
    private Animator animator; // Düþmanýn Animator'ý (eðer varsa)

    private Material enemyMat;
    private Coroutine flashCoroutine;
    private Coroutine burnCoroutine;
    

    [SerializeField] private GameObject xpDropPrefab;

    public GameObject[] iceEffectPoints;

    public GameObject damageTextPrefab; // Inspector’dan atayacaksýn
    protected virtual void Start()
    {
        baseHealth = enemyData.maxHealth;
        baseDamage = enemyData.damage;
        baseSpeed = enemyData.moveSpeed;

        maxHealth = enemyData.maxHealth;
        damage = enemyData.damage;
        moveSpeed = enemyData.moveSpeed;

        GameManager gm = GameManager.Instance;

        ApplyDayScaling(gm.currentDay, gm.healthScaling, gm.damageScaling, gm.speedScaling);

        player = GameObject.FindGameObjectWithTag("Player").transform;

        currentHealth = maxHealth;
        //GameObject dmgText = ObjectPoolManager.Instance.GetObject("DamageText");

        //spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Awake()
    {
        //iceEffectPoints = new GameObject[]
        //{
        //    transform.Find("IceEffect1").gameObject,
        //    transform.Find("IceEffect2").gameObject,
        //    transform.Find("IceEffect3").gameObject,
        //    transform.Find("IceEffect4").gameObject
        //};
        spriteRenderer = GetComponent<SpriteRenderer>();
        enemyMat = spriteRenderer.material; // SpriteRenderer'ýn material'ýný al

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }

    public void ApplyDayScaling(int day, float hp, float dmg, float speed)
    {
        float healthMult = Mathf.Pow(hp, day);
        float damageMult = Mathf.Pow(dmg, day);
        float speedMult = Mathf.Pow(speed, day);

        maxHealth = baseHealth * healthMult;
        currentHealth = maxHealth;
        damage = Mathf.RoundToInt(baseDamage * damageMult);
        moveSpeed = baseSpeed * speedMult;
    }

    public virtual void MoveToTarget()
    {
        if (target == null || isKnockback) return;

        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        // Gittiði yöne göre Sprite'ý çevir
        if (dir.x > 0)
            spriteRenderer.flipX = true; // sola bak
        else if (dir.x < 0)
            spriteRenderer.flipX = false; // saða bak
    }

    protected virtual void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") && Time.time - lastDamageTime >= damageCooldown)
        {
            PlayerStats playerStats = other.GetComponent<PlayerStats>();
            if (playerStats != null)
            {
                playerStats.TakeDamage(damage);
                lastDamageTime = Time.time;
            }
        }

        else if (other.CompareTag("Base") && Time.time - lastDamageTime >= damageCooldown)
        {
            BaseBuilding h = other.GetComponent<BaseBuilding>();
            if (h != null)
                h.TakeDamage(damage);

            //Destroy(gameObject); // Eðer çarptýðýnda yok olmasýný istersen
        }
    }

    float offsetRange = 1.5f;
    public virtual void TakeDamage(float damage, bool isCritical, float knockbackForce, string element, Vector2 dir, bool canApplyBurn = true)
    {
        currentHealth -= damage;
        ApplyKnockback(dir, knockbackForce, 0.2f);

        if (element == "_FlashBurn" && canApplyBurn)
        {
            ApplyBurn(damage / 2f, 3, 1f);
        }

        Flash(0.2f, element); // Hasar aldýðýnda flash efekti uygula

        GameObject dmgText = ObjectPoolManager.Instance.GetObject("DamageText");
        if (dmgText != null)
        {
            // Canvas'ý bul ve parent et
            Canvas worldCanvas = GameObject.Find("DamageTxtCanvas").GetComponent<Canvas>();
            dmgText.transform.SetParent(worldCanvas.transform, false);

            // Random bir offset ekle
            Vector3 randomOffset = new Vector3(Random.Range(-offsetRange, offsetRange), Random.Range(-offsetRange, offsetRange), 0);

            // Pozisyonu ayarla
            dmgText.transform.position = transform.position + Vector3.up * 1.5f + randomOffset;
            dmgText.transform.rotation = Quaternion.identity;

            dmgText.GetComponent<DamageText>().SetDamage((int)damage, isCritical);
        }

        SoundManager.Instance.PlaySound(enemyData.takeHitSFX);

        if (currentHealth <= 0)
        {
            Die();
        }
            
    }

    public virtual void TakeDamage(float damage, bool isCritical, float knockbackForce, string element, bool canApplyBurn = true)
    {
        currentHealth -= damage;
        //ApplyKnockback(dir, knockbackForce, 0.2f);

        if(element == "_FlashBurn" && canApplyBurn)
        {
            ApplyBurn(damage / 2f, 3, 1f);
        }

        Flash(0.2f, element); // Hasar aldýðýnda flash efekti uygula

        GameObject dmgText = ObjectPoolManager.Instance.GetObject("DamageText");
        if (dmgText != null)
        {
            // Canvas'ý bul ve parent et
            Canvas worldCanvas = GameObject.Find("DamageTxtCanvas").GetComponent<Canvas>();
            dmgText.transform.SetParent(worldCanvas.transform, false);

            // Random bir offset ekle
            Vector3 randomOffset = new Vector3(Random.Range(-offsetRange, offsetRange), Random.Range(-offsetRange, offsetRange), 0);

            // Pozisyonu ayarla
            dmgText.transform.position = transform.position + Vector3.up * 1.5f + randomOffset;
            dmgText.transform.rotation = Quaternion.identity;

            dmgText.GetComponent<DamageText>().SetDamage((int)damage, isCritical);
        }

        if (currentHealth <= 0)
            Die();
    }

    public void Flash(float duration, string element)
    {
        StartCoroutine(FlashRoutine(duration, element));
    }

    IEnumerator FlashRoutine(float duration, string element)
    {
        spriteRenderer.material.SetInt("_Flash", 1); // Flash baþlat
        if (element == "_FlashFreeze")
        {
            spriteRenderer.material.SetInt("_FlashFreeze", 1); // Eðer element dondurma ise
            ApplySlow(0.5f, 2f); // Slow efekti uygula
        }
            
        if (element == "_FlashBurn")
        {
            spriteRenderer.material.SetInt("_FlashBurn", 1); // Eðer element ateþ ise
            //ApplyBurn(damage / 2f, 3, 1f);
        }
            
        yield return new WaitForSeconds(duration);
        spriteRenderer.material.SetInt("_Flash", 0); // Flash bitir
        if (element == "_FlashFreeze")
            spriteRenderer.material.SetInt("_FlashFreeze", 0); // Eðer element dondurma ise
        if (element == "_FlashBurn")
            spriteRenderer.material.SetInt("_FlashBurn", 0); // Eðer element ateþ ise
    }

    public GameObject iceEffectPrefab; // Slow efekti için prefab, Inspector’dan atayacaksýn
    public void ApplySlow(float slowAmount, float duration)
    {
        if (!isSlowed)
        {
            originalSpeed = moveSpeed; // Ýlk defa slow yiyoruz, hýzý kaydet
            moveSpeed *= (1f - slowAmount); // Hýzý azalt
            spriteRenderer.color = Color.cyan; // Slow etkisi için renk deðiþtir

            //foreach (GameObject icePoint in iceEffectPoints)
            //{
            //    icePoint.SetActive(true);
            //}

            isSlowed = true;
        }
        else
        {
            // Zaten slow varsa yeni slow süresi daha uzunsa güncelle
            slowEndTime = Mathf.Max(slowEndTime, Time.time + duration);
        }

        // Slow süresini güncelle
        slowEndTime = Time.time + duration;

        // Eðer coroutine çalýþmýyorsa baþlat
        StopCoroutine("ResetSpeedAfterDelay");
        StartCoroutine(ResetSpeedAfterDelay());
    }

    public void ApplyBurn(float burnDamage, float duration, float tickInterval)
    {
        if (burnCoroutine != null)
            StopCoroutine(burnCoroutine);

        StartCoroutine(BurnRoutine(burnDamage, duration, tickInterval));
    }

    private IEnumerator BurnRoutine(float burnDamage, float duration, float tickInterval)
    {
        float elapsed = 0f;
        Vector2 direction = Vector2.zero;

        // ilk yanma için bekle
        yield return new WaitForSeconds(tickInterval);

        while (elapsed < duration && currentHealth > 0)
        {
            TakeDamage(burnDamage, false, 0f, "_FlashBurn", direction , false);
            yield return new WaitForSeconds(tickInterval);
            elapsed += tickInterval;
        }
       

    }
    private IEnumerator ResetSpeedAfterDelay()
    {
        while (Time.time < slowEndTime)
        {
            yield return null; // Bekle
        }

        // Süre doldu, hýzý eski haline getir
        moveSpeed = originalSpeed;
        spriteRenderer.color = Color.white; // Rengi eski haline getir

        foreach (GameObject icePoint in iceEffectPoints)
        {
            icePoint.SetActive(false);
        }

        isSlowed = false;
    }
    protected virtual void Die()
    {
        if (isdead) return; // Zaten öldüyse tekrar ölme iþlemi yapma
        isdead = true;
        PlayerStats.Instance.AddXP(1);

        animator.SetTrigger("Die"); // Ölüm animasyonunu tetikle

        GameObject coin = ObjectPoolManager.Instance.GetObject("Coin");
        //coin.transform.position = transform.position;
        //coin.GetComponent<Animator>().enabled = true;
        
        coin.GetComponent<Coin>().CreateCoin(transform);

        EnemyEvents.OnEnemyDied?.Invoke(transform.position);

        if (PlayerStats.Instance != null)
            PlayerStats.Instance.OnEnemyKilled(); // Örnek olarak 10 XP veriyoruz, istediðin deðeri kullanabilirsin

        //Instantiate(xpDropPrefab, transform.position, Quaternion.identity);

        //Destroy(gameObject);
    }

    // Türetilen sýnýflar bu metodu override ederek hedefi kendi mantýðýyla seçecek

    public bool isKnockback = false;

    public void DestroyYourself()
    {
        Destroy(gameObject);
    }

    //public void ApplyKnockback(Vector2 hitPoint, float knockbackForce, float knockbackDuration)
    //{
    //    if (!isKnockback)
    //    {
    //        StartCoroutine(KnockbackRoutine(hitPoint, knockbackForce, knockbackDuration));
    //    }
    //}

    //private IEnumerator KnockbackRoutine(Vector2 hitPoint, float force, float duration)
    //{
    //    isKnockback = true;

    //    // Knockback yönünü hesapla
    //    Vector2 knockbackDir = (transform.position - (Vector3)hitPoint).normalized;

    //    float timer = 0f;
    //    while (timer < duration)
    //    {
    //        transform.position += (Vector3)(knockbackDir * force * Time.deltaTime);
    //        timer += Time.deltaTime;
    //        yield return null;
    //    }

    //    isKnockback = false;
    //}

    public void ApplyKnockback(Vector2 direction, float force, float duration, bool useDirection = true)
    {
        if (!isKnockback)
            StartCoroutine(KnockbackRoutine(direction, force, duration, useDirection));
    }

    private IEnumerator KnockbackRoutine(Vector2 dirOrPoint, float force, float duration, bool isDir)
    {
        isKnockback = true;

        Vector2 knockbackDir = isDir
            ? dirOrPoint.normalized
            : (transform.position - (Vector3)dirOrPoint).normalized;

        float timer = 0f;
        while (timer < duration)
        {
            transform.position += (Vector3)(knockbackDir * force * Time.deltaTime);
            timer += Time.deltaTime;
            yield return null;
        }

        isKnockback = false;
    }

    //public void ApplyScaling(float healthMult, float damageMult, float speedMult)
    //{
    //    maxHealth = baseHealth * healthMult;
    //    currentHealth = maxHealth;
    //    damage = Mathf.RoundToInt(baseDamage * damageMult);
    //    moveSpeed = baseSpeed * speedMult; // Hýzý temel hýza sýfýrla
    //}

    protected abstract void ChooseTarget();
}
