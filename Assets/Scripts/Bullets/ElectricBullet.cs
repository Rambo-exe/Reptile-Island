using System.Collections.Generic;
using UnityEngine;

public class ElectricBullet : MonoBehaviour
{
    private float damage;
    private Vector2 direction;
    public float speed = 10f;
    private float maxRange;
    private Vector3 startPos;
    private float knockbackForce; // Geri itme kuvveti, isterseniz ayarlayabilirsiniz
    public string bulletName; // Mermi ismi, eðer kullanmak isterseniz
    private bool isCrit = false; // Kritik vuruþ kontrolü için ekledim
    public string element = "yok"; // Element türü, eðer kullanacaksanýz

    public int hitsRemaining;               // bu mermi toplam kaç kez vurabilir (pierceCount + 1)
    private bool infinitePierce = false;     // sonsuz deliþ modu
    public float pierceFalloff01;      // 0..1, her vuruþ sonrasý damage *= (1 - falloff

    public float chainRaidus = 2f;
    public int bounceCount;

    // Ayný düþmaný birden çok kez vurmamak için
    private readonly HashSet<int> hitIds = new HashSet<int>();

    System.Random rnd = new System.Random();

    public LayerMask enemyLayer;

    public void Setup(float damage, Vector2 direction, float range, float knockbackForce)
    {
        this.damage = damage;
        this.direction = direction.normalized;
        this.maxRange = range;
        this.knockbackForce = knockbackForce;
        //this.speed = speed;
        startPos = transform.position;
    }

    public void Setup(float damage, Vector2 direction, float range, float knockbackForce, int pierceCount, float falloff, int bounceCount, float bounceRange ,  float speedOverride = -1f)
    {
        this.damage = damage;
        this.direction = direction.normalized;
        this.maxRange = range;
        this.knockbackForce = knockbackForce;
        this.bounceCount = bounceCount;
        this.chainRaidus = bounceRange;

        startPos = transform.position;

        infinitePierce = (pierceCount < 0);
        hitsRemaining = infinitePierce ? int.MaxValue : Mathf.Max(1, pierceCount + 1); // +1: ilk vuruþ
        pierceFalloff01 = Mathf.Clamp01(falloff);

        if (speedOverride > 0f) this.speed = speedOverride;

        isCrit = false;
        hitIds.Clear();
        // Rigidbody kullanmýyorsun; transform ile ilerleyecek
    }

    public void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        if (direction != Vector2.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            // Eðer sprite'ýn yönü saða bakýyorsa "-90f" yerine "0f" yap.
        }

        float distanceTraveled = Vector3.Distance(startPos, transform.position);
        if (distanceTraveled >= maxRange)
        {
            ObjectPoolManager.Instance.ReturnObject(bulletName, gameObject);

            //Destroy(gameObject);
        }
    }
    public void SetDamage(float value)
    {
        damage = value;
    }
    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        //Destroy(gameObject);
    }

    private void Despawn()
    {
        if (!string.IsNullOrEmpty(bulletName))
            ObjectPoolManager.Instance.ReturnObject(bulletName, gameObject);
        else
            gameObject.SetActive(false); // failsafe
    }

    GameObject SearchEnemies()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, chainRaidus, enemyLayer);
        GameObject closest = null;
        float closestDistance = chainRaidus * chainRaidus;
        foreach (var enemyCollider in enemies)
        {
            Enemy enemy = enemyCollider.GetComponent<Enemy>();
            if (enemy != null)
            {
                int enemyId = enemy.GetInstanceID();
                if(hitIds.Contains(enemyId)) continue;

                float distance = (enemy.transform.position - transform.position).sqrMagnitude;
                //closestDistance = closest != null ? (closest.transform.position - transform.position).sqrMagnitude : distance;

                if (closest == null)
                {
                    closest = enemy.gameObject;
                    closestDistance = distance;
                }
                    
                else if (distance < closestDistance)
                {
                    closest = enemy.gameObject;
                    closestDistance = distance;
                }
            }
        }
        return closest;
    }

    GameObject FindClosestEnemy()
    {
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject closest = null;
        float shortestDistance = 2;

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

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Enemy")) return;

        // Kökteki Enemy bileþenini bul (çoklu collider'a karþý tek vuruþ)
        Enemy enemy = other.GetComponentInParent<Enemy>();
        if (enemy == null) return;

        int enemyId = enemy.GetInstanceID();
        if (hitIds.Contains(enemyId)) return;
        hitIds.Add(enemyId);

        // Kritik hesapla (her vuruþ için ayrý)
        int random = rnd.Next(1, 101);
        int critChance = (int)PlayerStats.Instance.critChance;
        float gamedamage = damage;
        if (random <= critChance)
        {
            gamedamage *= 2f;
            isCrit = true;
        }

        Vector2 knockbackDir = direction.normalized;
        // Hasarý uygula
        enemy.TakeDamage(gamedamage, isCrit, knockbackForce, element, knockbackDir);

        if(bounceCount > 0)
        {
            isCrit = false;
            GameObject closestEnemy = SearchEnemies();
            if (closestEnemy != null)
            {
                // Yönü en yakýn düþmana çevir
                Vector2 newDirection = (closestEnemy.transform.position - transform.position).normalized;
                direction = newDirection;
                transform.position += (Vector3)(direction * 0.05f);
                startPos = transform.position; // Menzili sýfýrla
                                               // Rotasyonu güncelle
                float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
                bounceCount--;
            }
            else
            {
                Despawn();
                return;
            }
        }
        else if (bounceCount <= 0)
        {
            Despawn();
            return;
        }
    }
}
