using UnityEngine;
using System.Collections;

public class ElectricTower : BaseBuilding
{
    [Header("Elektrik Statlarý")]
    public float waveCooldown = 3f;       // kaç saniyede bir dalga atacak
    public float waveRadius = 5f;         // dalganýn ulaþacaðý maksimum yarýçap
    public float waveDamage = 15f;        // her düþmana vereceði hasar
    public GameObject wavePrefab;         // dalga prefabý (içinde ElectricWave scripti olacak)

    private float cooldownTimer;

    protected override void Start()
    {
        base.Start();
        cooldownTimer = waveCooldown;
    }

    void Update()
    {
        if (IsPreview) return; // yerleþtirme modunda ateþ etmesin

        cooldownTimer -= Time.deltaTime;
        if (cooldownTimer <= 0f)
        {
            SpawnElectricWave();
            cooldownTimer = waveCooldown;
        }
    }

    void SpawnElectricWave()
    {
        if (wavePrefab == null) return;

        GameObject wave = Instantiate(wavePrefab, transform.position, Quaternion.identity);
        ElectricWave ew = wave.GetComponent<ElectricWave>();
        if (ew != null)
        {
            ew.Initialize(waveDamage, waveRadius);
        }
    }

    public override void ActivateEffect(GameObject target)
    {
        // Þimdilik özel bir efekt yok
    }

    protected override void ApplyUpgrade()
    {
        waveDamage *= 1.2f;
        waveRadius += 0.5f;
    }

    protected override void ApplyDowngrade()
    {
        waveDamage *= 0.8f;
        waveRadius -= 0.5f;
    }

    protected override void OnAfterStatsRecomputed() { }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, waveRadius);
    }
}
