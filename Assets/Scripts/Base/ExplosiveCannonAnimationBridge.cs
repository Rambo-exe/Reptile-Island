using UnityEngine;

public class ExplosiveCannonAnimationBridge : MonoBehaviour
{
    private ExplosiveCannon cannon;

    void Awake()
    {
        cannon = GetComponentInParent<ExplosiveCannon>();
    }

    // Animation Event bunu çaðýracak
    public void OnShoot()
    {
        cannon.Shoot();
    }
}
