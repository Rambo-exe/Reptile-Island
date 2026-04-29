using UnityEngine;
using System.Collections;

public class AtackTotem : BaseBuilding
{
    protected override void Start()
    {
        base.Start();

        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.AtackTotemBuff(level, data.attackBuff);
        }
        else
        {
            StartCoroutine(DelayedBuff());
        }
    }

    private IEnumerator DelayedBuff()
    {
        yield return null; // 1 frame bekle
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.AtackTotemBuff(level, data.attackBuff);
        }
    }

    protected override void OnDestroyed()
    {
        // buff kaldýr
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.RemoveAtackTotemBuff();
        }
        base.OnDestroyed();
    }
    public override void ActivateEffect(GameObject target) { }

    protected override void ApplyUpgrade()
    {
        
        PlayerStats.Instance.AtackTotemBuff(level, data.attackBuff);
    }

    protected override void ApplyDowngrade()
    {
        PlayerStats.Instance.RemoveAtackTotemBuff();
    }
}
