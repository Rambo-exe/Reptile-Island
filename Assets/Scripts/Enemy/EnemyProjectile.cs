using UnityEngine;

public class EnemyProjectile : MonoBehaviour
{
    public int damage = 5;
    private string targetTag;
    private Vector2 direction;
    private Rigidbody2D rb;

    public void Setup(int damage, string targetTag, Vector2 direction, float speed)
    {
        this.damage = damage;
        this.targetTag = targetTag;
        this.direction = direction;
        if (rb == null) rb = GetComponent<Rigidbody2D>();
        rb.linearVelocity = direction.normalized * speed;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0, 0, angle);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        //if (!other.CompareTag("Player") || !other.CompareTag("Base")) return;

        if (other.CompareTag("Player"))
        {
            PlayerStats stats = other.GetComponent<PlayerStats>();
            if (stats != null)
            {
                stats.TakeDamage(damage);
            }
            Destroy(gameObject);
            return;
        }
        else if (other.CompareTag("Base"))
        {
            BaseBuilding baseBuilding = other.GetComponent<BaseBuilding>();
            if (baseBuilding != null)
            {
                baseBuilding.TakeDamage(damage);
            }
            Destroy(gameObject);
            return;
        }

        // Pool sistemi varsa burayý deðiþtir
       // Destroy(gameObject);
    }
}
