using UnityEngine;

public class CannonAnimationBridge : MonoBehaviour
{
    private CannonTower cannon;

    void Awake()
    {
        cannon = GetComponentInParent<CannonTower>();
    }

    // Animation Event bunu çaðýracak
    public void OnShoot()
    {
        cannon.Shoot();
    }
}
