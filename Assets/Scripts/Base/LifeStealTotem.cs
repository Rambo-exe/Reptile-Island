using UnityEngine;
using System.Collections;

public class LifeStealTotem : BaseBuilding
{
   

    protected override void Start()
    {
        base.Start();
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.LifeStealTotem(level, data.healtStealBuff);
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
            PlayerStats.Instance.LifeStealTotem(level, data.healtStealBuff);
        }
    }
    protected override void OnDestroyed()
    {
        // buff kaldýr
        if (PlayerStats.Instance != null)
        {
            PlayerStats.Instance.RemoveLifeStealTotem();
        }
        base.OnDestroyed();
    }

    // Totem aktif hasar vermiyor, bu yüzden boþ býrakýyoruz
    public override void ActivateEffect(GameObject target) { }

    protected override void ApplyUpgrade()
    {
        // Level arttýkça heal yüzdesi artsýn
        PlayerStats.Instance.LifeStealTotem(level, data.healtStealBuff);
    }

    protected override void ApplyDowngrade()
    {
        //healPercentOnKill -= 0.02f;
        PlayerStats.Instance.RemoveLifeStealTotem();
    }
}
