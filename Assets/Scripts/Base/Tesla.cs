using UnityEngine;

public class Tesla : BaseBuilding
{
    [Header("Bobin (anchor) noktaları")]
    [SerializeField] private Transform coilA;
    [SerializeField] private Transform coilB;

    [Header("Görsel (tek sprite) beam prefab")]
    [Tooltip("Pivot: (0, 0.5) SOL kenar olmalı. İçinde SpriteRenderer/Animator olabilir.")]
    [SerializeField] private GameObject beamPrefab;

    [Header("Savaş ayarları")]
    [SerializeField] private float baseRange;          // saldırı menzili
    [SerializeField] private float baseDps;           // saniyedeki hasar
    [SerializeField] private float tickInterval;     // kaç saniyede bir hasar verecek
    [SerializeField] private bool forceDifferentTargets = true; // iki bobin mümkünse farklı hedefe vursun
    

    [Header("Görsel ölçü ayarları")]
    [Tooltip("Beam sprite tekil uzunluğu = 1 dünya birimi ise 1 kullanın. Farklıysa mesafeyi buna bölerek ölçekleyeceğiz.")]
    [SerializeField] private float unitLength = 1f;         // sprite'ın 1x ölçeğindeki x uzunluğu (world units)
    [SerializeField] private float beamThickness = 1f;      // Y ölçeği (kalınlık)

    private BeamSlot slotA;
    private BeamSlot slotB;

    // ----- İç yapı -----
    private class BeamSlot
    {
        public Transform anchor;            // bobin noktası
        public Transform target;            // hedef
        public GameObject beamGO;           // beam objesi
        public Transform beamT;             // beam transform'u
        public float tickTimer;

        public void SetActive(bool v)
        {
            if (beamGO && beamGO.activeSelf != v) beamGO.SetActive(v);
        }

        public bool HasValidTarget(float range)
        {
            if (target == null) return false;
            if (!target.gameObject.activeInHierarchy) return false;
            // menzil
            if (Vector2.Distance(anchor.position, target.position) > range) return false;
            return true;
        }
    }

    // ----- Unity Lifecycle -----
    protected override void Start()
    {
        base.Start();

        // Slotları kur
        slotA = CreateSlot(coilA);
        slotB = CreateSlot(coilB);

        // BuildingData varsa buradan base değerleri override edebilirsin
        // (data.range, data.damage vb.). Yoksa inspector değerleri kullanılır.
        if (data != null)
        {
            if (data.range > 0f) baseRange = data.range;
            if (data.damage > 0f) baseDps = data.damage;
            if (data.fireRate > 0f) tickInterval = data.fireRate; // fireRate → tickInterval
        }


        
    }

    private BeamSlot CreateSlot(Transform anchor)
    {
        var s = new BeamSlot { anchor = anchor };

        if (beamPrefab != null && anchor != null)
        {
            var go = Instantiate(beamPrefab, anchor.position, Quaternion.identity, transform);
            s.beamGO = go;
            s.beamT = go.transform;
            s.SetActive(false);
        }
        else
        {
            Debug.LogWarning("[ElectricTower] Beam prefab veya anchor eksik!");
        }

        return s;
    }

    private void Update()
    {
        // Preview modda BaseBuilding zaten alt scriptleri kapatıyor; yine de ek güvenlik:
        if (IsPreview) return;

        // Mevcut hedefler geçerli mi?
        ValidateOrClearTarget(slotA);
        ValidateOrClearTarget(slotB);

        // Eksik hedef varsa bul
        AcquireTargets();

        // Hasar ve görsel güncelle
        UpdateBeam(slotA);
        UpdateBeam(slotB);
    }

    // ----- Targeting -----
    private void ValidateOrClearTarget(BeamSlot s)
    {
        if (s == null) return;
        if (!s.HasValidTarget(baseRange))
        {
            s.target = null;
            s.SetActive(false);
        }
    }

    private void AcquireTargets()
    {
        // Hızlıca tüm düşmanları çek (basit yaklaşım)
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        if (enemies == null || enemies.Length == 0) return;

        // Slot A hedef yoksa ata
        if (slotA.target == null)
        {
            slotA.target = FindClosest(enemies, slotA.anchor, exclude: forceDifferentTargets ? slotB.target : null);
        }

        // Slot B hedef yoksa ata
        if (slotB.target == null)
        {
            slotB.target = FindClosest(enemies, slotB.anchor, exclude: forceDifferentTargets ? slotA.target : null);
        }
    }

    private Transform FindClosest(GameObject[] enemies, Transform from, Transform exclude)
    {
        Transform best = null;
        float bestDist = baseRange + 0.001f;

        for (int i = 0; i < enemies.Length; i++)
        {
            var go = enemies[i];
            if (!go.activeInHierarchy) continue;

            var t = go.transform;
            if (exclude != null && t == exclude) continue;

            float d = Vector2.Distance(from.position, t.position);
            if (d <= baseRange && d < bestDist)
            {
                bestDist = d;
                best = t;
            }
        }
        return best;
    }

    // ----- Damage & Visual -----
    private void UpdateBeam(BeamSlot s)
    {
        if (s == null || s.anchor == null || s.beamT == null) return;

        if (s.target == null)
        {
            s.SetActive(false);
            return;
        }

        // Hasar tick
        s.tickTimer += Time.deltaTime;
        if (s.tickTimer >= GetAdjustedFireRate())
        {
            s.tickTimer = 0f;
            float dmg = GetAdjustedDamage(); //* GetAdjustedFireRate(); // DPS → tick
            var enemy = s.target.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.TakeDamage(dmg, false, 0f, "_FlashFreeze");
            }
            else
            {
                // Enemy komponenti yoksa hedefi düşür
                s.target = null;
                s.SetActive(false);
                return;
            }
        }

        // Görsel: beam sprite'ını iki nokta arasında uzat
        Vector3 start = s.anchor.position;
        Vector3 end = s.target.position;
        Vector3 dir = end - start;
        float dist = dir.magnitude;

        if (dist <= 0.001f)
        {
            s.SetActive(false);
            return;
        }

        s.SetActive(true);
        s.beamT.position = start;
        s.beamT.rotation = Quaternion.FromToRotation(Vector3.right, dir);

        // X ölçeği = mesafe / unitLength, Y = beamThickness
        float xScale = (unitLength > 0f) ? (dist / unitLength) / 2.5f : dist;
        s.beamT.localScale = new Vector3(xScale, beamThickness, 1f);
    }

    // ----- BaseBuilding Hooks -----
    protected override void ApplyUpgrade()
    {
        // Basit level çarpanı örneği (istersen BuildingData multiplier kullan)
        /*baseDps *= 1f + 0.20f;     // +%20 DPS
        baseRange += 0.3f;    */     // +0.3 menzil
    }
    public float GetAdjustedDamage()
    {
        float levelMult = (level - 1) * data.damageMultiplier;
        float dmg = (baseDps + levelMult) * (1 + PlayerStats.Instance.engine / 100f);
        return Mathf.Max(0.1f, dmg);
    }

    public float GetAdjustedRange()
    {
        float range = baseRange + ((level - 1) * data.attackRangeMultiplier);
        return Mathf.Max(1, range);
    }
    public float GetAdjustedFireRate()
    {
        float rate;
        if (data.fireRateMultiplier == 0)
        {
            rate = tickInterval / (1f + PlayerStats.Instance.attackSpeed / 100f);
            return Mathf.Max(0.05f, rate);
        }
        else
        {
            rate = tickInterval / (1f + data.fireRateMultiplier * level + PlayerStats.Instance.attackSpeed / 100f);
            return Mathf.Max(0.05f, rate); // Çok hızlı olmasını engelle
        }
    }

    protected override void ApplyDowngrade()
    {
        /*baseDps *= 1f / (1f + 0.20f);
        baseRange = Mathf.Max(1f, baseRange - 0.3f);*/
    }

    protected override void OnAfterStatsRecomputed()
    {
        // İstersen burada data.healthMultiplier benzeri kendi multiplier’larını uygula
        // Şimdilik inspector değerleri üzerinde kalıyoruz.
    }

    public override void ActivateEffect(GameObject target)
    {
        // Bu binada özel “aktif” efekt yok; sürekli çalışıyor.
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, baseRange);
    }
}
