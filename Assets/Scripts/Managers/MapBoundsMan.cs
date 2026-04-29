using UnityEngine;

public class MapBoundsMan : MonoBehaviour
{
    [Header("Harita sýnýrlarý")]
    public Vector2 minBounds; // Sol alt köþe
    public Vector2 maxBounds; // Sað üst köþe
    public Transform target;  // Oyuncu veya takip edilecek nesne

    void Start()
    {
        FindPlayer();
    }
    void LateUpdate()
    {
        if (target == null)
        {
            FindPlayer();
            if (target == null)
                return;
        }

        Vector3 pos = target.position;

        // Pozisyonu sýnýr içinde tut
        pos.x = Mathf.Clamp(pos.x, minBounds.x, maxBounds.x);
        pos.y = Mathf.Clamp(pos.y, minBounds.y, maxBounds.y);

        target.position = pos;
    }

    void FindPlayer()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            target = player.transform;
            Debug.Log("Player bulundu ve atandý.");
        }
            
    }
}
