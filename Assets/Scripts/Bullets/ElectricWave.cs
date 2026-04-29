using System.Collections.Generic;
using UnityEngine;

public class ElectricWave : MonoBehaviour
{
    private float damage;
    private float maxRadius;
    public float speed = 10f; // büyüme hýzý
    private HashSet<int> hitEnemies = new HashSet<int>();

    public void Initialize(float dmg, float radius)
    {
        damage = dmg;
        maxRadius = radius;
        transform.localScale = Vector3.zero; // dalga küçücükten baþlasýn
    }

    void Update()
    {
        // Dalga büyüt
        float grow = speed * Time.deltaTime;
        transform.localScale += new Vector3(grow, grow, 0);

        // Maksimum yarýçapa ulaþýnca yok et
        if (transform.localScale.x >= maxRadius)
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            Enemy e = other.GetComponent<Enemy>();
            if (e != null && !hitEnemies.Contains(e.GetInstanceID()))
            {
                e.TakeDamage(damage, false, 0f, "Electric");
                hitEnemies.Add(e.GetInstanceID());
            }
        }
    }
}
