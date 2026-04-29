using UnityEngine;

public class BowAnimHelper : MonoBehaviour
{
    public Bow bowScript; // Bow objesinden atanacak

    public void ShootArrow()
    {
        bowScript?.Shoot();
        Debug.Log("Arrow shot");
    }
    public void FindEnemy()
    {
        bowScript?.GetShootDirection();
        Debug.Log("Finding enemy");
    }
}
