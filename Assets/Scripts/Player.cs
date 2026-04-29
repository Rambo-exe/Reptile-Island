using UnityEngine;

public class Player : MonoBehaviour
{
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 movement;
    public float aura = 30f;

    public GameObject bulletPrefab;
    public float fireRate = 0.5f;
    private float fireTimer = 0f;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }
    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");

        // þimdilik rastgele ateþ etme
        fireTimer += Time.deltaTime;
        if (fireTimer >= fireRate)
        {
            //ShootMouse();
            fireTimer = 0f;
        }
    }
    void FixedUpdate()
    {
        rb.MovePosition(rb.position + movement * moveSpeed * Time.fixedDeltaTime);
    }

    void Shoot() // sadece saða doðru ateþ etme
    {
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<Bullet>().SetDirection(Vector2.right); // baþlangýç için saða doðru
    }

    //void ShootMouse()
    //{
    //    Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
    //    mouseWorldPos.z = 0; // 2D oyun için z koordinatýný sýfýrla
    //    Vector2 direction = (mouseWorldPos - transform.position);

    //    GameObject bullet = BulletPool.Instance.GetBullet();
    //    bullet.transform.position = transform.position;
    //    bullet.transform.rotation = Quaternion.identity;
    //    bullet.GetComponent<Bullet>().Initalize(direction, transform.position);
    //}
}
