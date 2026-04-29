using System.Collections.Generic;
using UnityEngine;

public class HealBullet : MonoBehaviour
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

    // Ayný düþmaný birden çok kez vurmamak için
    private readonly HashSet<int> hitIds = new HashSet<int>();

    System.Random rnd = new System.Random();

    public void Setup(float damage, Vector2 direction, float range)
    {
        this.damage = damage;
        this.direction = direction.normalized;
        this.maxRange = range;
        startPos = transform.position;
    }

    

    public void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        float dist = Vector3.Distance(startPos, transform.position);
        if (dist >= maxRange)
        {
            ObjectPoolManager.Instance.ReturnObject(bulletName, gameObject);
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

    private void SearchEnemies()
    {
        Physics2D.OverlapCircleAll(transform.position, 2f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        BaseBuilding building = other.GetComponentInParent<BaseBuilding>();
        if (building == null) return;

        if (building.currentHealth < building.maxHealth)
        {
            building.Heal(damage);
            ObjectPoolManager.Instance.ReturnObject(bulletName, gameObject);
        }

    }
}
