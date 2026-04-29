using System.Collections;
using System.Xml;
using TMPro;
using UnityEngine;
public class DamageText : MonoBehaviour
{
    public float floatSpeed = 1f;
    public float duration = 1f;
    public TextMeshProUGUI text;
    public Color normalColor = Color.white;
    public Color critColor = Color.red;
    public Color dodgeColor = Color.green; // Yeþil renk için

    void Awake()
    {
        text = GetComponent<TextMeshProUGUI>();
    }

    public void SetDamage(int damage, bool isCrit)
    {
        text.text = damage.ToString();
        text.color = isCrit ? critColor : normalColor; // Kritik vuruþ ise kýrmýzý, normal ise beyaz

        StartCoroutine(ReturnToPoolAfterDelay());
    }
    public void SetDamage(int damage, Color color)
    {
        text.text = damage.ToString();
        text.color = color;
        StartCoroutine(ReturnToPoolAfterDelay());
    }

    public void SetDodge()
    {
        text.text = "dodge";
        text.color = dodgeColor;
        StartCoroutine(ReturnToPoolAfterDelay());
    }

    public void SetHeal(int healAmount)
    {
        text.text = healAmount.ToString();
        text.color = Color.green; // Yeþil renk
        StartCoroutine(ReturnToPoolAfterDelay());
    }

    void OnEnable()
    {
        duration = 0.2f;
        if (text == null)
            text = GetComponent<TextMeshProUGUI>();

        if (text != null)
            text.color = Color.white; // varsa alpha resetle
        else
            Debug.LogError("DamageText prefab’ýnda TextMeshProUGUI eksik!");
    }
    private IEnumerator ReturnToPoolAfterDelay()
    {
        yield return new WaitForSeconds(0.2f); // 0.5 saniye sonra geri dön
        ObjectPoolManager.Instance.ReturnObject("DamageText", gameObject);
    }

    void Update()
    {
        // Yukarý doðru hareket
        transform.position += Vector3.up * floatSpeed * Time.deltaTime;

        // Süre dolunca yok et
        duration -= Time.deltaTime;
        if (duration <= 0f)
            ObjectPoolManager.Instance.ReturnObject("DamageText", gameObject);
    }
}
