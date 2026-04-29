using System.Collections;
using UnityEngine;

public class ExplosiveBullet : MonoBehaviour
{
    private float damage;
    private Vector2 direction;
    public float speed;
    private float baseSpeed; // Temel hýz, isterseniz ayarlayabilirsiniz
    private float maxRange;
    private Vector3 startPos;
    private float knockbackForce; // Geri itme kuvveti, isterseniz ayarlayabilirsiniz
    public string bulletName; // Mermi ismi, eðer kullanmak isterseniz
    private bool isCrit = false; // Kritik vuruþ kontrolü için ekledim
    private GameObject explosion;
    private Animator animator; // Animator referansý
    private Animator explosionAnimator; // Patlama animatörü referansý
    private SpriteRenderer spriteRenderer; // SpriteRenderer referansý (eðer kullanacaksanýz)
    public string element; // Element türü, eðer kullanacaksanýz
    private Explosion explosionScript; // referans

    System.Random rnd = new System.Random();

    public void Setup(float damage, Vector2 direction, float range, float knockbackForce)
    {
        this.damage = damage;
        this.direction = direction.normalized;
        this.maxRange = range;
        this.knockbackForce = knockbackForce;
        //this.speed = speed;
        startPos = transform.position;
    }
    public void Update()
    {
        transform.position += (Vector3)(direction * speed * Time.deltaTime);

        float distanceTraveled = Vector3.Distance(startPos, transform.position);
        if (distanceTraveled >= maxRange)
        {
            ObjectPoolManager.Instance.ReturnObject(bulletName, gameObject);

            //Destroy(gameObject);
        }
    }

    void Start()
    {
        animator = GetComponent<Animator>(); // Animator bileþenini al
        if (animator == null)
        {
            Debug.LogWarning("Animator component not found on ExplosiveBullet.");
        }
        animator.enabled = true; // Animator'ý etkinleþtir

        explosion = transform.Find("Explosion").gameObject; // Patlayýcý nesneyi bul
        if (explosion == null)
        {
            Debug.LogWarning("Explosive child object not found on ExplosiveBullet.");
        }

        spriteRenderer = GetComponent<SpriteRenderer>(); // SpriteRenderer bileþenini al (eðer kullanacaksanýz)
        explosionScript = explosion.GetComponent<Explosion>();
        explosionScript.SetDamage(damage, knockbackForce); // Patlama hasarýný, yarýçapýný ve geri itme kuvvetini ayarla

        explosionAnimator = explosion.GetComponent<Animator>(); // Patlama animatörünü al
        explosionAnimator.enabled = false; // Patlama animatörünü etkinleþtir

        baseSpeed = speed; // Temel hýzý sakla, isterseniz ayarlayabilirsiniz
    }
    public void SetDamage(float value)
    {
        damage = value;
    }
    public void SetDirection(Vector2 dir)
    {
        direction = dir.normalized;
        //Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Enemy"))
        {
            speed = 0; // Mermi hýzýný sýfýrla, böylece hareket etmez
            //animator.SetTrigger("hitEnemy"); // Patlama animasyonunu tetikle

            explosion.SetActive(true); // Patlayýcý nesneyi etkinleþtir
            explosionAnimator.enabled = true; // Patlama animatörünü etkinleþtir
            spriteRenderer.enabled = false; // Mermi sprite'ýný gizle

            int random = rnd.Next(1, 101);
            int critChance = (int)PlayerStats.Instance.critChance; // Oyuncunun kritik þansýný al

            if (random <= critChance)
            {
                damage *= 2; // Kritik hasar, hasarý iki katýna çýkarýr
                isCrit = true; // Kritik vuruþ yapýldý
                //Debug.Log("Kritik Vuruþ!" + damage);
            }
            Vector2 knockbackDir = (other.transform.position - transform.position).normalized;
            other.GetComponent<Enemy>().TakeDamage(damage, isCrit, knockbackForce, element, knockbackDir);
            //other.GetComponent<Enemy>().ApplyKnockback(transform.position, 5f, 0.2f);

            
            StartCoroutine(DelayAtack()); // Patlama animasyonu sonrasý geri dönüþüm iþlemi için gecikme baþlat
            //ObjectPoolManager.Instance.ReturnObject(bulletName, gameObject);
            isCrit = false; // Kritik vuruþu sýfýrla, böylece sonraki vuruþlarda tekrar kontrol edilebilir
            //Destroy(gameObject);
        }
    }
    private IEnumerator DelayAtack()
    {
        yield return new WaitForSeconds(0.20f); // 0.5 saniye bekle
        //animator.enabled = false; // Animator'ý devre dýþý býrak, böylece animasyon durur
        explosionAnimator.enabled = false; // Patlama animatörünü devre dýþý býrak, böylece animasyon durur
        explosion.SetActive(false); // Patlayýcý nesneyi devre dýþý býrak, böylece tekrar kullanýlabilir hale gelir
        speed = baseSpeed; // Hýzý eski haline getir
        spriteRenderer.enabled = true; // Mermi sprite'ýný tekrar göster
        ObjectPoolManager.Instance.ReturnObject(bulletName, gameObject); // Mermiyi geri dönüþtür
    }
}
