using Unity.VisualScripting;
using UnityEngine;

public class EnemyNormal : Enemy
{
    protected override void Start()
    {
        base.Start();
        ChooseTarget();
        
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
        // %50 oyuncuya %50 en yakýn kuleye saldýrýr
        int roll = Random.Range(0, 100);
        float auraBonus = PlayerStats.Instance.aura;
        auraBonus = Mathf.Min(auraBonus, 40);

        if (roll < 50 + auraBonus)
        {
            target = player;
        }
        else
        {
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

            target = closest != null ? closest.transform : player;
        }
    }
}
