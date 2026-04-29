using UnityEngine;

public class Weapons : MonoBehaviour
{
    public float fireRate = 1f;
    public float range = 6f;
    public GameObject bulletPrefab;
    private float fireTimer = 0f;

    void Update()
    {
        fireTimer += Time.deltaTime;

        GameObject target = FindClosestEnemy();
        if (target != null)
        {
            // Silah düþmana dönsün
            Vector2 direction = (target.transform.position - transform.position).normalized;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle);

            if (fireTimer >= fireRate)
            {
                Shoot(direction);
                fireTimer = 0f;
            }
        }
    }

    GameObject FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closest = null;
        float shortestDistance = range;

        foreach (GameObject enemy in enemies)
        {
            float dist = Vector2.Distance(transform.position, enemy.transform.position);
            if (dist < shortestDistance)
            {
                shortestDistance = dist;
                closest = enemy;
            }
        }

        return closest;
    }

    void Shoot(Vector2 direction)
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position + (Vector3)(direction.normalized * 0.4f), Quaternion.identity);
        bullet.GetComponent<Bullet>().SetDirection(direction);
    }
}
