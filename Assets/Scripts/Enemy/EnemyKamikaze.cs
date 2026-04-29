using UnityEngine;

public class EnemyKamikaze : Enemy
{
    [Header("Kamikaze Ayarlarý")]
    public float explosionRadius = 2f;   // Patlama yarýçapý
    public int explosionDamage = 30;     // Patlama hasarý
    public GameObject explosionEffect;   // Patlama efekti prefab
    //private Animator animator;

    protected override void Start()
    {
        base.Start();
        ChooseTarget();
        //animator = GetComponent<Animator>();
        //if (animator == null)
        //{
        //    animator = GetComponentInChildren<Animator>();
        //}
    }

    void Update()
    {
        if (isdead) return;

        // Eðer hedef yoksa tekrar hedef seç
        if (target == null)
        {
            ChooseTarget();
            if (target == null) return; // hiç hedef kalmadýysa bekle
        }

        MoveToTarget();
    }

    protected override void ChooseTarget()
    {
        // Yalnýzca kulelere saldýrýr
        GameObject[] bases = GameObject.FindGameObjectsWithTag("Base");
        GameObject closest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject b in bases)
        {
            float dist = Vector2.Distance(transform.position, b.transform.position);
            if (dist < minDist)
            {
                minDist = dist;
                closest = b;
            }
        }

        target = closest != null ? closest.transform : null;
    }

    protected override void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Base"))
        {
            // Patlama aný
            Explode();
        }
    }

    private void Explode()
    {
        // Efekti göster
        if (explosionEffect != null)
            Instantiate(explosionEffect, transform.position, Quaternion.identity);

        // Patlama alanýndaki tüm kulelere hasar ver
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, explosionRadius);
        foreach (Collider2D hit in hits)
        {
            if (hit.CompareTag("Base"))
            {
                BaseBuilding b = hit.GetComponent<BaseBuilding>();
                if (b != null)
                    b.TakeDamage(explosionDamage);
            }

            if (hit.CompareTag("Player"))
            {
                PlayerStats p = hit.GetComponent<PlayerStats>();
                if (p != null)
                    p.TakeDamage(explosionDamage / 2); // opsiyonel: oyuncuya yarý hasar
            }
        }

        // Kendini yok et
        DestroyYourself();
    }
    protected override void Die()
    {
        base.Die();
        //GameObject coin = ObjectPoolManager.Instance.GetObject("Coin");

        //coin.GetComponent<Coin>().CreateCoin(transform);

        //EnemyEvents.OnEnemyDied?.Invoke(transform.position);

        //animator.SetTrigger("Die");

        // DestroyYourself();


    }

    private void OnDrawGizmosSelected()
    {
        // Editörde patlama yarýçapýný görmek için
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, explosionRadius);
    }
}
