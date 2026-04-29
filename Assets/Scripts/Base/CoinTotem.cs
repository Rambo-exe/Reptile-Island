using UnityEngine;
using System.Collections;

public class CoinTotem : BaseBuilding
{
    [Range(0f, 1f)]
    public float baseDoubleChance = 0.05f; // %20 baþlangýç
    private float currentChance;
    private int doubleAmount = 2;

    protected override void Start()
    {
        base.Start();
        if (PlayerStats.Instance != null)
        {
            baseDoubleChance = data.coinDoubleChance;
            doubleAmount = data.coinDoubleVal;

            currentChance = GetChanceByLevel(level);
            doubleAmount = GetCurrentDoubleAmount(level);

            PlayerStats.coinDoubleChance = currentChance;
            PlayerStats.coinDoubleAmount = doubleAmount;
        }
        else
            StartCoroutine(DelayedBuff());
    }

    private IEnumerator DelayedBuff()
    {
        yield return null; // 1 frame bekle
        if (PlayerStats.Instance != null)
        {
            currentChance = GetChanceByLevel(level);
            doubleAmount = GetCurrentDoubleAmount(level);

            PlayerStats.coinDoubleChance = currentChance;
            PlayerStats.coinDoubleAmount = doubleAmount;
        }
    }

    protected override void OnDestroyed()
    {
        PlayerStats.coinDoubleChance = 0;
        PlayerStats.coinDoubleAmount = 1;
        base.OnDestroyed();
    }

    public override void ActivateEffect(GameObject target) { }

    protected override void ApplyUpgrade()
    {
        PlayerStats.coinDoubleChance -= currentChance;
        currentChance = GetChanceByLevel(level);
        PlayerStats.coinDoubleChance += currentChance;
    }

    protected override void ApplyDowngrade()
    {
        PlayerStats.coinDoubleChance -= currentChance;
        currentChance = GetChanceByLevel(level);
        PlayerStats.coinDoubleChance += currentChance;
    }

    private int GetCurrentDoubleAmount(int lvl)
    {
        if (lvl < 10) 
            return 2;
        else
            return 3;
    }

    private float GetChanceByLevel(int lvl)
    {
        // Max %80 olsun
        float maxChance = 0.75f;
        return Mathf.Min(maxChance, baseDoubleChance + (lvl - 1) * 0.05f);
    }
}
