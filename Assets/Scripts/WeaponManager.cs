using UnityEngine;

public class WeaponManager : MonoBehaviour
{
    public GameObject weaponPrefab;
    public int maxWeapons = 4;
    public float radius = 0.7f;

    void Start()
    {
        float angleStep = 360f / maxWeapons;

        for (int i = 0; i < maxWeapons; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

            GameObject weapon = Instantiate(weaponPrefab, transform.position + offset, Quaternion.identity);
            weapon.transform.SetParent(transform);
            weapon.transform.right = offset.normalized; // Silahýn yönü dýþa baksýn
        }
    }
}
