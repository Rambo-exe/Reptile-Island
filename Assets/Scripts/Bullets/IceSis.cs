using UnityEngine;

public class IceSis : MonoBehaviour
{
    private float damage;
    public float moveSpeed = 3f;         // Ýlk 2 frame için hýz
    public float frameTime = 0.1f;       // Her frame süresi (ilk 2 frame için)
    public float lastFrameHoldTime = 0.5f; // Son frame bekleme süresi
    public float slowAmount = 0.5f;      // Yavaþlatma oraný (50%)
    public float slowDuration = 2f;      // Yavaþlatma süresi

    private float timer = 0f;
    private int currentFrame = 0;
    private Vector3 moveDirection;
    private SpriteRenderer spriteRenderer;
    public Sprite[] animationFrames;     // 3 frame’lik animasyon
    public LayerMask enemyLayer;
    public string bulletName = "IceSis"; // Mermi ismi, ObjectPoolManager ile kullanmak için
    private bool isCrit = false;
    public string element = "FlashFreeze"; // Element türü, eðer kullanacaksanýz

    private bool lastFrameActive = false;


    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        moveDirection = transform.right; // 2D’de saða bakýyorsa

        timer = 0f;                  // Timer sýfýrla
        currentFrame = 0;            // Frame sýfýrla
        lastFrameActive = false;     // Son frame’i sýfýrla
        spriteRenderer.sprite = animationFrames[0]; // Ýlk frame göster

        gameObject.SetActive(true);  // Pool’dan çýkýnca aktif et
    }

    public void Setup(float damage, Vector2 direction)
    {
        this.damage = damage;
        this.moveDirection = direction.normalized;
        
        //this.speed = speed;
        //startPos = transform.position;
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (!lastFrameActive)
        {
            // Frame animasyonu (ilk 3 frame)
            int frameIndex = Mathf.Min((int)(timer / frameTime), animationFrames.Length - 1);
            spriteRenderer.sprite = animationFrames[frameIndex];

            // Ýlk 2 frame hareket
            if (frameIndex < animationFrames.Length - 1)
            {
                transform.position += moveDirection * moveSpeed * Time.deltaTime;
            }
            else
            {
                // Son frame aktifleþti

                lastFrameActive = true;
                timer = 0f; // LastFrame beklemesi için timer’ý sýfýrla
            }
        }
        else
        {
            // Son frame sahnede bekliyor
            if (timer >= lastFrameHoldTime)
            {
                ApplySlowEffect();
                CleanUp(); // Temizleme iþlemi
                ObjectPoolManager.Instance.ReturnObject("IceSis", gameObject); // ObjectPool kullanýyorsan ReturnObject() ile deðiþtir
                //Destroy(gameObject); // ObjectPool kullanýyorsan ReturnObject() ile deðiþtir
            }
        }
    }

    void CleanUp()
    {
        spriteRenderer.sprite = animationFrames[0]; // Ýlk frame
        lastFrameActive = false;
        timer = 0f;
    }

    void ApplySlowEffect()
    {
        Collider2D[] enemies = Physics2D.OverlapCircleAll(transform.position, 1.5f, enemyLayer);
        foreach (Collider2D enemy in enemies)
        {
            Enemy enemyScript = enemy.GetComponent<Enemy>();
            if (enemyScript != null)
            {
                enemyScript.ApplySlow(slowAmount, slowDuration);
                enemyScript.TakeDamage(damage, isCrit, 0, element); // Kritik hasar kontrolü eklenebilir
                Debug.Log($"Enemy {enemy.name} slowed and took {damage} damage.");
            }
        }
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 1.5f);
    }
}
