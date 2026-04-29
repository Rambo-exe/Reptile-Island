using UnityEngine;

public class PickUp : MonoBehaviour
{
    public enum PickupType { XP, Gold }
    public PickupType pickupType;
    public int value = 1;

    void OnTriggerEnter2D(Collider2D other)
    {
        //if (other.CompareTag("Player"))
        //{
        //    if (pickupType == PickupType.XP)
        //        PlayerStats.Instance.AddXP(value);
        //    else if (pickupType == PickupType.Gold)
        //        PlayerStats.Instance.AddGold(value);

        //    Destroy(gameObject);
        //}
    }
}
