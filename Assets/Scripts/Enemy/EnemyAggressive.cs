using UnityEngine;
using static UnityEngine.GraphicsBuffer;

public class EnemyAggressive : Enemy
{
    protected override void Start()
    {
        base.Start();
        target = player; // Agresif düþman her zaman oyuncuya odaklanýr
    }

    void Update()
    {
        if (isdead) return;

        if (target == null) 
        { 
            ChooseTarget();
            if (target == null) 
                return;
        }
        MoveToTarget();
    }

    protected override void ChooseTarget()
    {
        // Gerek yok, çünkü hep oyuncuya saldýrýyor
        target = player;
    }
}
