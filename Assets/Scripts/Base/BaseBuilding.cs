using UnityEngine;
using System.Collections;

public abstract class BaseBuilding : MonoBehaviour
{
    public float maxHealth;
    public float currentHealth;
    public int level = 1;
    public int maxLevel = 15;

    public float elementalBonusDamage;
    private BuildingElement Element;

    public BuildingData data;
    

    public bool IsPreview { get; private set; } // Preview için kullanýlabilir

    protected virtual void Start()
    {
        

        if (PlayerStats.Instance != null)
        {
            ApplyElementalBonus();
            maxHealth = data.baseHealth + (level - 1) * data.healthMultiplier;
            if (PlayerStats.Instance.engine > 0)
                maxHealth = maxHealth + (maxHealth * PlayerStats.Instance.engine / 100f);
            currentHealth = maxHealth;
        }
            
        else
            StartCoroutine(WaitForPlayerStats());
    }

    private void ApplyElementalBonus()
    {
        PlayerStats playerStats = PlayerStats.Instance;

        if (Element == BuildingElement.Earth)
            elementalBonusDamage = playerStats.earth;
        else if (Element == BuildingElement.Fire)
            elementalBonusDamage = playerStats.fire;
        else if (Element == BuildingElement.Water)
            elementalBonusDamage = playerStats.water;
        else if (Element == BuildingElement.Wood)
            elementalBonusDamage = playerStats.wood;
        else if (Element == BuildingElement.Electric)
            elementalBonusDamage = playerStats.electric;
        else
            elementalBonusDamage = 0f;
    }

    private IEnumerator WaitForPlayerStats()
    {
        yield return new WaitUntil(() => PlayerStats.Instance != null);
        ApplyElementalBonus();
    }

    public virtual void Initialize(BuildingData d, int lvl, bool preview)
    {
        if (d != null) data = d;
        level = Mathf.Clamp(lvl, 1, maxLevel);
        IsPreview = preview;

        RecomputeStatsFromData();     // maxHealth vb. güncelle
        currentHealth = maxHealth;

        ApplyPreviewState(preview);   // preview ise alt scriptleri kapat
    }

    public void SetPreviewMode(bool preview)
    {
        IsPreview = preview;
        ApplyPreviewState(preview);
    }
    protected virtual void RecomputeStatsFromData()
    {
        if (data == null) return;

        // ornek: saglik
        /*float mult = (level > 1 && data.healthMultiplier > 0f)
            ? Mathf.Pow(data.healthMultiplier, level - 1)
            : 1f;

        maxHealth = Mathf.Max(1f, data.baseHealth * mult);*/

        maxHealth = data.baseHealth + (level - 1) * data.healthMultiplier;

        // Child siniflar damage/range gibi kendi alanlarini BuildingData'dan ceker.
        OnAfterStatsRecomputed();
    }
    protected virtual void OnAfterStatsRecomputed() { }
    protected virtual void ApplyPreviewState(bool preview)
    {
        
        var behaviours = GetComponentsInChildren<MonoBehaviour>(true);
        foreach (var mb in behaviours)
        {
            if (mb == this) continue; // BaseBuilding acik
            if (mb is SpriteRenderer) continue;
            if (mb is Animator) continue;
            if (mb is Collider2D) continue; // collider acik kalsin ki placement blocking calissinn

            mb.enabled = !preview;
        }

        // istersen physics etkisini de kes:
        var rb = GetComponentInChildren<Rigidbody2D>();
        if (rb) rb.simulated = !preview;
    }

    public abstract void ActivateEffect(GameObject target);

    public virtual void Upgrade()
    {
        if (level < maxLevel)
        {
            level++;
            ApplyUpgrade();
        }
    }

    public virtual void Downgrade()
    {
        if (level > 1)
        {
            level--;
            ApplyDowngrade();
        }
    }

    protected abstract void ApplyUpgrade();
    protected abstract void ApplyDowngrade();

    float offsetRange = 1.5f;
    public virtual void TakeDamage(float damage)
    {
        currentHealth -= damage;

        GameObject dmgText = ObjectPoolManager.Instance.GetObject("DamageText");
        if (dmgText != null)
        {
            // Canvas'ý bul ve parent et
            Canvas worldCanvas = GameObject.Find("DamageTxtCanvas").GetComponent<Canvas>();
            dmgText.transform.SetParent(worldCanvas.transform, false);

            // Random bir offset ekle
            Vector3 randomOffset = new Vector3(Random.Range(-offsetRange, offsetRange), Random.Range(-offsetRange, offsetRange), 0);

            // Pozisyonu ayarla
            dmgText.transform.position = transform.position + Vector3.up * 1.5f + randomOffset;
            dmgText.transform.rotation = Quaternion.identity;

            dmgText.GetComponent<DamageText>().SetDamage((int)damage, UnityEngine.Color.red);
        }

        if (currentHealth <= 0)
        {
            OnDestroyed();
        }
    }

    public virtual void Heal(float amount)
    {
        if (currentHealth >= maxHealth) return;

        currentHealth += amount;
        currentHealth = Mathf.Min(currentHealth, maxHealth);

        // Heal text (yeþil)
        GameObject healText = ObjectPoolManager.Instance.GetObject("DamageText");
        if (healText != null)
        {
            Canvas worldCanvas = GameObject.Find("DamageTxtCanvas").GetComponent<Canvas>();
            healText.transform.SetParent(worldCanvas.transform, false);

            healText.transform.position = transform.position + Vector3.up * 1.5f;
            healText.transform.rotation = Quaternion.identity;

            healText.GetComponent<DamageText>()
                .SetDamage((int)amount, Color.green);
        }
    }

    protected virtual void OnDestroyed()
    {
        Destroy(gameObject);
    }
}
