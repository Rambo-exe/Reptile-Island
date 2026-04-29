using UnityEngine;
using System;

public enum EnemyBehaviorType1
{
    Aggressive,
    Passive,
    Guard
}
public class EnemyAI : MonoBehaviour
{
    public float moveSpeed = 2f;
    public int damage = 20;
    public EnemyBehaviorType1 behaviorType;

    private Transform target;
    private Transform player;
    private Transform baseObj;

    public float maxHealth = 10f;
    private float currentHealth;

    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
        baseObj = GameObject.FindGameObjectWithTag("Base").transform;

        currentHealth = maxHealth;

        target = ChooseTarget(); // Baþlangýç hedefi seç
    }

    void Update()
    {
        switch (behaviorType)
        {
            case EnemyBehaviorType1.Aggressive:
                MoveToTarget(target);
                break;

            case EnemyBehaviorType1.Passive:
                if (Vector2.Distance(transform.position, target.position) < 25f)
                    MoveToTarget(target); // Yakýndaysa saldýrýr
                break;

            case EnemyBehaviorType1.Guard:
                if (Vector2.Distance(transform.position, target.position) < 15f)
                    MoveToTarget(target); // Yakýndaysa saldýrýr
                break;
        }
    }

    void MoveToTarget(Transform t)
    {
        if (t == null) return;

        Vector3 dir = (t.position - transform.position).normalized;
        transform.position += dir * moveSpeed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player") || other.CompareTag("Base"))
        {
            Health h = other.GetComponent<Health>();
            if (h != null)
                h.TakeDamage(damage);

            //Destroy(gameObject);
        }
    }

    public Transform ChooseTarget()
    {
        // Þimdilik oyuncuyu hedef alýyor
        System.Random rnd = new System.Random();
        int prob = rnd.Next(0, 100); // 0 veya 1 seçer
        if (prob < 60)
            target = player;
        else
            target = baseObj; // %40 ihtimalle üssü hedef alýr

        return target;
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;

        if (currentHealth <= 0)
        {
            Die();
        }
    }
    void Die()
    {
        Destroy(gameObject);
    }
}
