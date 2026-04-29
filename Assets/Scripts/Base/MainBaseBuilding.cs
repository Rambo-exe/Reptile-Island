using System.Xml;
using UnityEngine;
using UnityEngine.Splines.ExtrusionShapes;
using UnityEngine.UI;
using System.Collections;

public class MainBaseBuilding : BaseBuilding
{
    public float buffRadius;
    public float regenAmount;
    public LayerMask playerLayer;
    [SerializeField] private Image baseHealthFillImage;
    private BaseHealthBar BaseHealthBar;
    [SerializeField] private Transform buffCircle;

    public Animator animator;

    protected override void Start()
    {
        base.Start();
        StartCoroutine(InitWhenPlayerReady());
        StartCoroutine(CheckPlayerInRange());
        animator = GetComponent<Animator>();
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>();
        }
    }
    private IEnumerator InitWhenPlayerReady()
    {
        // PlayerStats Instance oluþana kadar bekle
        yield return new WaitUntil(() => PlayerStats.Instance != null);

        maxHealth = PlayerStats.Instance.baseHP;
        currentHealth = maxHealth;

        BaseHealthBar = FindAnyObjectByType<BaseHealthBar>();
        if (BaseHealthBar != null)
        {
            BaseHealthBar.SetHealth(currentHealth, maxHealth);
        }
        else
        {
            Debug.LogWarning("BaseHealthBar bulunamadý!");
        }

        buffCircle = transform.Find("BuffCircle");
        if (buffCircle != null)
        {
            float scale = buffRadius * 2f / 3f + 1f;
            buffCircle.localScale = new Vector3(scale, scale, 1f);
        }
    }

    private IEnumerator CheckPlayerInRange()
    {
        while (true)
        {
            Collider2D player = Physics2D.OverlapCircle(transform.position, buffRadius, playerLayer);

            if (player)
            {
                ActivateEffect(player.gameObject);
            }
            else
            {
                RemoveEffectFromPlayer();
            }

            yield return new WaitForSeconds(0.2f);
        }
    }

    public override void TakeDamage (float damage)
    {
        base.TakeDamage(damage);
        animator.SetTrigger("Hit");
        if (BaseHealthBar != null)
        {
            BaseHealthBar.SetHealth(currentHealth, maxHealth);
        }
        else
        {
            Debug.Log("BaseHealthBar bulunamadý!");
        }
    }
    public override void Heal(float amount)
    {
        base.Heal(amount);
        if (BaseHealthBar != null)
        {
            BaseHealthBar.SetHealth(currentHealth, maxHealth);
        }
        else
        {
            Debug.Log("BaseHealthBar bulunamadý!");
        }
    }
    protected override void ApplyUpgrade()
    {
        buffRadius += 1f;
        regenAmount += 2f;
        maxHealth += 100f;
        currentHealth = maxHealth;
    }

    protected override void ApplyDowngrade()
    {
        buffRadius -= 1f;
        regenAmount = Mathf.Max(0, regenAmount - 2f);
        maxHealth = Mathf.Max(100, maxHealth - 100f);
        currentHealth = Mathf.Min(currentHealth, maxHealth);
    }

    public override void ActivateEffect(GameObject target)
    {
        PlayerStats player = target.GetComponent<PlayerStats>();
        if (player != null)
        {
            player.ApplyBuffs(regenAmount);

        }
    }
    private void RemoveEffectFromPlayer()
    {
        PlayerStats player = Object.FindFirstObjectByType<PlayerStats>();
        if (player != null)
        {
            player.RemoveBuffs();
        }
    }

    protected override void OnDestroyed()
    {
        Debug.Log("Ana üs yok edildi! Oyun Bitti.");
        //GameManager.Instance.GameOver();
        base.OnDestroyed();
    }

    //void Update()
    //{
    //    Collider2D player = Physics2D.OverlapCircle(transform.position, buffRadius, playerLayer);
    //    if (player)
    //    {
    //        ActivateEffect(player.gameObject);
            
    //        //Debug.Log("Player in range, applying buffs.");
    //    }
    //    else
    //    {
    //        RemoveEffectFromPlayer();
    //        //Debug.Log("Player out of range, removing buffs.");
    //    }

    //}

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.green;
        Gizmos.DrawWireSphere(transform.position, buffRadius);
    }
}
