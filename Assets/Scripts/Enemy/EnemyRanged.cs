using UnityEngine;

public class EnemyRanged : Enemy
{
    public GameObject projectilePrefab;
    public Transform firePoint;
    public float projectileSpeed = 7f;
    public float attackCooldown = 3f;
    public float range;
    private float lastAttackTime;
    public Animator animatior; // Animasyon kontrolü için
    private bool isAttacking = false;
    private Vector3 originalFirePointPosition; // FirePoint'in orijinal pozisyonu

    protected override void Start()
    {
        base.Start();
        ChooseTarget(); // Baþta hedefi belirle
        firePoint = transform.Find("FirePoint"); // FirePoint'i bul
        originalFirePointPosition = firePoint.localPosition;
        range = enemyData.range; // EnemyData'dan menzil deðerini al
        projectileSpeed = enemyData.projectileSpeed; // EnemyData'dan mermi hýzýný al
    }

    void Update()
    {
        if (isdead) return;

        if (target == null)
        {
            ChooseTarget();
            if (target == null)
                return;
        }

        float distance = Vector2.Distance(transform.position, player.position);
        if (distance <= range && Time.time >= lastAttackTime)
        {
            lastAttackTime = Time.time + attackCooldown;
            animatior.SetTrigger("Attack"); // Saldýrý animasyonunu tetikle
            Debug.Log("Attack triggered by EnemyRanged");
        }
        if (!isAttacking && distance > range - 1.5f)
            MoveToTarget();
    }

    //public override void TakeDamage(float damage, bool isCritical, float knockbackForce, string element)
    //{
    //    base.TakeDamage(damage, isCritical, knockbackForce, element);
    //}

    public override void MoveToTarget()
    {
        if (target == null || isKnockback) return;

        Vector3 dir = (target.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;

        // Gittiði yöne göre Sprite'ý çevir
        if (dir.x > 0)
        {
            spriteRenderer.flipX = true; // sola bak
            FlipFirePoint(true); // FirePoint'i de çevir
        }
        else if (dir.x < 0)
        {
            spriteRenderer.flipX = false; // saða bak
            FlipFirePoint(false); // FirePoint'i de çevir
        }
    }

    private void FlipFirePoint(bool facingRight)
    {
        firePoint.localPosition = new Vector3(
        facingRight ? Mathf.Abs(originalFirePointPosition.x) : -Mathf.Abs(originalFirePointPosition.x),
        originalFirePointPosition.y,
        originalFirePointPosition.z
        );
    }

    protected override void ChooseTarget()
    {
        int aura = (int)PlayerStats.Instance.aura;
        int random = Random.Range(0, 100);

        if (random < 50 + aura * 1 / 2)
            target = GameObject.FindGameObjectWithTag("Player")?.transform;
        else
            target = GameObject.FindGameObjectWithTag("Base")?.transform;
    }

    // Animasyon Event ile çaðrýlacak
    public void FireProjectile()
    {
        if (firePoint == null || projectilePrefab == null || player == null)
            return;

        GameObject bullet = Instantiate(projectilePrefab, firePoint.position, Quaternion.identity);
        Vector2 direction = (target.position - firePoint.position).normalized;

        EnemyProjectile proj = bullet.GetComponent<EnemyProjectile>();
        if (proj != null)
            proj.Setup(damage, target.tag, direction, projectileSpeed);
    }

    public void StartAtackAnim()
    {
        isAttacking = true;
    }

    public void EndAttackAnim()
    {
        isAttacking = false;
    }
}

