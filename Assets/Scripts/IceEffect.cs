using UnityEngine;

public class IceEffect : MonoBehaviour
{
    private SpriteRenderer spriteRenderer;
    public float lifetime = 2f;
    private float timer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        timer = 0f;
        transform.localScale = Vector3.one * Random.Range(0.8f, 1.2f); // Rastgele boyut
        transform.localRotation = Quaternion.Euler(0, 0, Random.Range(0f, 360f)); // Rastgele açý
    }

    void Update()
    {
        timer += Time.deltaTime;
        float alpha = Mathf.Lerp(1f, 0f, timer / lifetime);
        spriteRenderer.color = new Color(1f, 1f, 1f, alpha); // Transparanlaþtýr

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}
