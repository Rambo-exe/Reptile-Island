using UnityEngine;

public class Bullet : MonoBehaviour
{
    //public float speed = 10f;
    //public float maxDistance = 20f; // menzil
    //private Vector2 direction;
    //private Vector3 startPos;

    //void Update()
    //{
    //    transform.position += (Vector3)(direction * speed * Time.deltaTime);

    //    if (Vector3.Distance(startPos, transform.position) > maxDistance)
    //    {
    //        BulletPool.Instance.ReturnBullet(gameObject);
    //    }
    //}

    //public void SetDirection(Vector2 dir)
    //{
    //    direction = dir.normalized;
    //}

    //public void Initalize(Vector2 dir, Vector3 startPosition)
    //{
    //    direction = dir.normalized;
    //    startPos = startPosition;
    //}

    //void OnTriggerEnter2D(Collider2D other)
    //{
    //    if (other.CompareTag("Enemy"))
    //    {
    //        Health health = other.GetComponent<Health>();
    //        if (health != null)
    //        {
    //            health.TakeDamage(10); // Merminin verdiði hasar
    //        }

    //        BulletPool.Instance.ReturnBullet(gameObject);
    //    }
    //}

    public float speed = 10f;
    public float damage = 10f;
    public float lifeTime = 2f;
    private Vector2 direction;

    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        Destroy(gameObject, lifeTime);
    }

    void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy enemy = other.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(damage, true, 1, "yok");
            }

            Destroy(gameObject);
        }

    }
}
