using UnityEngine;
using System.Collections;

public class Explosion : MonoBehaviour
{
    public float radius = 2f;
    public float damage = 50f;
    public float knockbackForce = 5f;
    public LayerMask enemyLayer;
    public string element;
    private bool hasDealtDamage = false; // Tekrar hasar vermesin diye

    void OnEnable()
    {
        if (!hasDealtDamage)
        {
            StartCoroutine(DealDamageDelayed());
        }
    }

    private IEnumerator DealDamageDelayed()
    {
        yield return null; // 1 frame bekle, physics update tamamlanýr
        DealDamage();
        hasDealtDamage = true;
    }

    void DealDamage()
    {
        Collider2D[] hitEnemies = Physics2D.OverlapCircleAll(transform.position, radius, enemyLayer);
        Debug.Log("Patlama! " + hitEnemies.Length + " düþman vuruldu.");

        foreach (Collider2D enemy in hitEnemies)
        {
            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.TakeDamage(damage, false, knockbackForce, element);
            }
        }
    }

    public void SetDamage(float _damage, float _knockbackforce)
    {
        damage = _damage + PlayerStats.Instance.explosion;
        knockbackForce = _knockbackforce;
    }

    void OnDisable()
    {
        // Patlama bittiðinde yeniden kullanýlabilir hale gelsin
        hasDealtDamage = false;
    }
}
