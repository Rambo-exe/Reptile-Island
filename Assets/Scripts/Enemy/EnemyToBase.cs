using UnityEngine;

public class EnemyToBase : Enemy
{
    protected override void Start()
    {
        base.Start();
        ChooseTarget();
    }

    void Update()
    {
        MoveToTarget();
    }

    protected override void ChooseTarget()
    {
        int aura = 30;
        int roll = Random.Range(0, 100);

        if (roll < aura)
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
