using UnityEngine;
using System.Collections;

public class SpeedTotem : BaseBuilding
{
    protected override void Start()
    {
        base.Start();

        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.SpeedTotemBuff(level, data.speedBuff);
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
            PlayerStats.Instance.SpeedTotemBuff(level, data.speedBuff);
        }
    }

    protected override void OnDestroyed()
    {
        // buff kaldýr
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.RemoveSpeedTotemBuff();
        }
        base.OnDestroyed();
    }
    public override void ActivateEffect(GameObject target) { }

    protected override void ApplyUpgrade()
    {

        PlayerStats.Instance.SpeedTotemBuff(level, data.speedBuff);
    }

    protected override void ApplyDowngrade()
    {
        PlayerStats.Instance.RemoveSpeedTotemBuff();
    }
}
