using UnityEngine;

public class Coin : MonoBehaviour
{
    public int coinValue = 1;
    private bool collected = false; // Coin'un zaten toplanýp toplanmadýðýný kontrol etmek için

    public float pickupRange = 5f;    // Oyuncuya yaklaþma mesafesi
    public float moveSpeed = 10f;      // Coinin oyuncuya gidiþ hýzý
    private Transform player;
    void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void Update()
    {
        if (player == null) return;

        // Oyuncuya olan mesafeyi ölç
        float distance = Vector2.Distance(transform.position, player.position);

        if (distance < pickupRange)
        {
            // dinamik hýz hesapla
            float dynamicSpeed = moveSpeed + (pickupRange - distance) * 2f;
            // Oyuncuya doðru hareket ettir
            transform.position = Vector2.MoveTowards(transform.position, player.position, dynamicSpeed * Time.deltaTime);
        }
    }
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            if (collected) return; // Eðer coin zaten toplandýysa, tekrar iþlem yapma
            collected = true; // Coin toplandý olarak iþaretle

            

            //Destroy(gameObject);

            //GetComponent<Collider2D>().enabled = false; // Collider'ý kapat
            PlayerStats.AddCoin(coinValue); // Oyuncunun parasýný artýr

            
            GetComponent<Animator>().enabled = false;
            ObjectPoolManager.Instance.ReturnObject("Coin", gameObject); // Coin'i pool'a geri döndür

        }
    }

    public void CreateCoin(Transform transform)
    {
        //GameObject coin = ObjectPoolManager.Instance.GetObject("Coin");
        this.collected = false; // Coin'in toplanmadýðýný iþaretle
        this.transform.position = transform.position;
        this.GetComponent<Animator>().enabled = true;
    }
}
