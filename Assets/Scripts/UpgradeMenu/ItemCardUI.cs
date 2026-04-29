using NUnit.Framework.Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class ItemCardUI : MonoBehaviour
{
    [Header("UI Referanslarý")]
    //[SerializeField] private Image iconImage;
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text costText;
    [SerializeField] private Button selectButton;


    public Color purchasable; // Alýnabilir kart rengi
    public Color notPurchasable; // Alýnamaz kart rengi

    //[SerializeField] private Image backgroundImage; // Arka plan frame veya zemin

    private ItemData currentItem;
    public float inflationMultiplier = 1.0f; // Enflasyon katsayýsý, UpgradeManager'dan alýnabilir
    public int realCost; // Gerçek maliyet, enflasyon katsayýsý ile hesaplanýr

    string GetColor(float value)
    {
        if (value > 0) return "#03BC00"; // yeþil
        if (value < 0) return "#D40A00"; // kýrmýzý
        return "#FFFFFF";
    }

    string FormatStat(string statName, float value, bool percent = true)
    {
        string color = GetColor(value);
        string sign = value > 0 ? "+" : "";
        string suffix = percent ? "%" : "";

        return $"{statName}: <color={color}>{sign}{value}{suffix}</color>\n";
    }

    List<(string key, float value, bool percent)> GetItemStats(ItemData item)
    {
        return new List<(string, float, bool)>
        {
        ("power", item.damageBonus, false),
        ("critchance", item.critChanceBonus, false),
        ("speed", item.moveSpeedBonus, false),
        ("maxhealth", item.maxHealthBonus, false),
        ("attackspeed", item.attackSpeedBonus, false),
        ("armor", item.armorBonus, false),
        ("dodge", item.dodgeBonus, false),
        ("aura", item.auraBonus, false),
        ("healthrecovery", item.recoveryBonus, false),
        ("range", item.rangeBonus, false),
        ("chance", item.chanceBonus, false),
        ("engineering", item.engineBonus, false),
        ("fire", item.fireBonus, false),
        ("water", item.waterBonus, false),
        ("earth", item.earthBonus, false),
        ("wood", item.woodBonus, false),
        ("electric", item.electricBonus, false),
        ("explosiondamage", item.explosionBonus, false),
        ("basehp", item.baseMaxHPBonus, false)
        };
    }
    string GetLocalized(string key)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            key
        );
    }
    public void Initialize(ItemData data)
    {
        currentItem = data;
        string localizedDescription = data.hasDescriptionKey
            ? LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                data.descriptionKey.ToString()
            )
            : "";

        if (data.itemType == ItemType.Weapon)
        {
            WeaponData wd = data.weaponData;
            WeaponElement element = wd.weaponElement;
            float elementBonus = 0f;

            if (element == WeaponElement.Earth)
                elementBonus = PlayerStats.Instance.earth;
            else if (element == WeaponElement.Fire)
                elementBonus = PlayerStats.Instance.fire;
            else if (element == WeaponElement.Water)
                elementBonus = PlayerStats.Instance.water;
            else if (element == WeaponElement.Wood)
                elementBonus = PlayerStats.Instance.wood;
            else if (element == WeaponElement.Electric)
                elementBonus = PlayerStats.Instance.electric;
            else
                elementBonus = 0f;

            float damage = wd.damage;
            float fireRate = wd.fireRate;
            float range = wd.range;
            float healAmount = wd.healAmount;
            string damagecolor = "#FFFFFF";
            string fireRatecolor = "#FFFFFF";
            string rangecolor = "#FFFFFF";
            string explosioncolor = "#FFFFFF";

            int bounceCount = wd.bounceCount;
            float bounceRange = wd.bounceRange;

            // Oyuncu istatistiklerine göre fireRate ayarlama
            float playerMultiplier = 1 / (1f + PlayerStats.Instance.attackSpeed / 100f);
            float adjustedFireRate = fireRate * playerMultiplier;
            Mathf.Max(adjustedFireRate, 0.1f);

            //Oyuncu istatistiklerine göre range ayarlama
            float ingameRange = range * (1 + PlayerStats.Instance.range / 100f);

            // oyuncu istatistiklerine göre ammo ayarlama
            int maxAmmo = wd.maxAmmo;

            // Oyuncu istatistiklerine göre reloadTime ayarlama
            float adjustedReloadTime = wd.reloadTime * playerMultiplier;
            Mathf.Max(adjustedReloadTime, 0.4f); // Minimum 0.4 saniye

            //Localization table dan string çekme iþlemi
            string damageStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "damage"
            );
            string fireRateStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "firerate"
            );
            string rangeStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "range"
            );
            string ammoStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "ammo"
            );
            string healStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "heal"
            );
            string bounceCountStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "bouncecount"
            );
            string bounceRangeStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "bouncerange"
            );

            // Renk kodlarýný belirle
            if (PlayerStats.Instance.damage < 0)
                damagecolor = "#D40A00";
            else if (PlayerStats.Instance.damage > 0)
                damagecolor = "#03BC00";
            else if (PlayerStats.Instance.damage == 0)
                damagecolor = "#FFFFFF";

            if (PlayerStats.Instance.attackSpeed < 0)
                fireRatecolor = "#D40A00";
            else if (PlayerStats.Instance.attackSpeed > 0)
                fireRatecolor = "#03BC00";
            else if (PlayerStats.Instance.attackSpeed == 0)
                fireRatecolor = "#FFFFFF";

            if (PlayerStats.Instance.range < 0)
                rangecolor = "#D40A00";
            else if (PlayerStats.Instance.range > 0)
                rangecolor = "#03BC00";
            else if (PlayerStats.Instance.range == 0)
                rangecolor = "#FFFFFF";

            if(PlayerStats.Instance.explosion < 0)
                explosioncolor = "#D40A00";
            else if (PlayerStats.Instance.explosion > 0)
                explosioncolor = "#03BC00";
            else if (PlayerStats.Instance.explosion == 0)
                explosioncolor = "#FFFFFF";

            descriptionText.text =
                (wd.damage > 0 ? $"{damageStr}: {damage.ToString("0.##")} (<color={damagecolor}>{(damage + (damage * PlayerStats.Instance.damage / 100) + elementBonus).ToString("0.##")}</color>)\n" :
                $"{healStr}: {healAmount.ToString("0.##")} (<color={damagecolor}>{(healAmount + (healAmount * PlayerStats.Instance.damage / 100) + elementBonus).ToString("0.##")}</color>)\n") +
                $"{fireRateStr}: {fireRate.ToString("0.##")}/s (<color={fireRatecolor}>{(adjustedFireRate).ToString("0.##")}</color>)/s\n" +
                $"{rangeStr}: {wd.range.ToString("0.##")} (<color={rangecolor}> {ingameRange.ToString("0.##")}</color>)\n" +
                //(wd.maxAmmo > 0 ? $"Reload Time: {wd.reloadTime.ToString("0.##")} (<color={fireRatecolor}>{adjustedReloadTime.ToString("0.##")} </color>)/s\n" : "") +
                (wd.maxAmmo > 0 ? $"{ammoStr}: {maxAmmo}\n" : "") +
                (wd.weaponType == WeaponType.Explosive ? $"Explosive Damage: {(wd.damage).ToString("0.##")} (<color={explosioncolor}> {(wd.damage + PlayerStats.Instance.explosion).ToString("0.##")}</color>)\n" : "") +
                (wd.bounceCount > 0 ? $"{bounceCountStr}: {bounceCount}\n" : "") +
                (wd.bounceRange > 0 ? $"{bounceRangeStr}: {bounceRange}\n" : "") +
                (data.hasDescriptionKey == true ? $"{localizedDescription}\n" : ""); 
            ;

        }
        else if(data.itemType == ItemType.Building)
        {
            var bd = data.buildingData;
            BuildingElement element = bd.element;
            float elementBonus = 0f;

            if (element == BuildingElement.Earth)
                elementBonus = PlayerStats.Instance.earth;
            else if (element == BuildingElement.Fire)
                elementBonus = PlayerStats.Instance.fire;
            else if (element == BuildingElement.Water)
                elementBonus = PlayerStats.Instance.water;
            else if (element == BuildingElement.Wood)
                elementBonus = PlayerStats.Instance.wood;
            else if (element == BuildingElement.Electric)
                elementBonus = PlayerStats.Instance.electric;
            else
                elementBonus = 0f;

            // Ýstatistikleri derle (örnek alan adlarýný kendi WeaponData’na göre güncelle)
            

            string healthcolor = "#FFFFFF";
            string enginecolor = "#FFFFFF";
            string fireRatecolor = "#FFFFFF";
            string rangecolor = "#FFFFFF";
            string buffcolor = "#FFFFFF";

            float health = bd.baseHealth;
            float damage = bd.damage;
            float fireRate = bd.fireRate;
            float range = bd.range;
            float attackBuff = bd.attackBuff * 1;
            float speedBuff = bd.speedBuff;
            float fireRateBuff = bd.speedBuff;
            float lifestealBuff = bd.healtStealBuff * 1;
            float coinDoubleChance = bd.coinDoubleChance * 100;
            float coinDoubleVal = bd.coinDoubleVal;

            // Oyuncu istatistiklerine göre health ayarlama
            float ingameHealth = health;
            if (PlayerStats.Instance.engine > 0)
                ingameHealth += (health * PlayerStats.Instance.engine / 100);

            // Oyuncu istatistiklerine göre damage ayarlama
            float ingameDamage = damage + (damage * PlayerStats.Instance.damage / 100) + elementBonus;

            //Oyuncu istatistiklerine göre range ayarlama
            float playerMultiplier = 1 / (1f + PlayerStats.Instance.attackSpeed / 100f);
            float adjustedFireRate = fireRate * playerMultiplier;
            Mathf.Max(adjustedFireRate, 0.1f);

            //Oyuncu istatistiklerine göre range ayarlama
            float ingameRange = range * (1 + PlayerStats.Instance.range / 100f);


            //string table veri çekme
            string damageStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "damage"
                );
            string fireRateStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "firerate"
                );
            string rangeStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "range"
                );
            string lifestealStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "lifesteal"
                );
            string movespeedstr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "speed"
                );
            string attackspeedStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "attackspeed"
                );
            string multiplierStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "multiplier"
                );
            string multiplierchanceStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "multiplierchance"
                );

            if (PlayerStats.Instance.engine < 0)
                enginecolor = "#D40A00";
            else if (PlayerStats.Instance.engine > 0)
                enginecolor = "#03BC00";
            else if (PlayerStats.Instance.engine == 0)
                enginecolor = "#FFFFFF";

            if (PlayerStats.Instance.attackSpeed < 0)
                fireRatecolor = "#D40A00";
            else if (PlayerStats.Instance.attackSpeed > 0)
                fireRatecolor = "#03BC00";
            else if (PlayerStats.Instance.attackSpeed == 0)
                fireRatecolor = "#FFFFFF";


            if (bd.buildingType == BuildingType.AttackBuild)
            {
                descriptionText.text =
                         $"Max HP: {health.ToString("0.##")} (<color={enginecolor}>{ingameHealth.ToString("0.##")}</color>)\n" +
                         $"{damageStr}: {damage.ToString("0.##")} (<color={enginecolor}>{ingameDamage.ToString("0.##")}</color>)\n" +
                         $"{fireRateStr}: {fireRate.ToString("0.##")} (<color={fireRatecolor}>{adjustedFireRate.ToString("0.##")} </color>)/s\n" +
                         $"{rangeStr}: {bd.range.ToString("0.##")} (<color={rangecolor}>{ingameRange.ToString("0.##")}</color>)\n" +
                         (data.hasDescriptionKey == true ? $"{localizedDescription}\n" : "");
            }
            else if (bd.buildingType == BuildingType.SupportBuild)
            {
                descriptionText.text =
                        $"Max HP: {health.ToString("0.##")} (<color={enginecolor}>{ingameHealth.ToString("0.##")}</color>)\n" +
                        (bd.attackBuff > 0 ? $"{damageStr} buff: +%{attackBuff}\n" : "") +
                        (bd.healtStealBuff > 0 ? $"{lifestealStr}: %{lifestealBuff}\n" : "") +
                        (bd.speedBuff > 0 ? $"{movespeedstr}: +%{speedBuff}\n" : "") +
                        (bd.speedBuff > 0 ? $"{attackspeedStr}: +%{fireRateBuff}\n" : "") +
                        (bd.coinDoubleVal > 0 ? $"{multiplierStr}: x{coinDoubleVal}\n" : "") +
                        (bd.coinDoubleChance > 0 ? $"{multiplierchanceStr}: %{coinDoubleChance}\n" : "") +
                        (data.hasDescriptionKey == true ? $"{localizedDescription}\n" : "");
                //descriptionText.ForceMeshUpdate();
                //LayoutRebuilder.ForceRebuildLayoutImmediate(
                //    descriptionText.rectTransform
                //);
            }
        }

        else if (data.itemType == ItemType.Item)
        {
            StringBuilder sb = new StringBuilder();

            var stats = GetItemStats(data)
                .Where(s => s.value != 0)
                .OrderByDescending(s => s.value > 0);

            foreach (var stat in stats)
            {
                if (stat.value == 0)
                    continue;

                string statName = GetLocalized(stat.key);
                sb.Append(FormatStat(statName, stat.value, stat.percent));   
            }
            //if (data.hasDescriptionKey == true)
            //    sb.Append($"{localizedDescription}");

            descriptionText.text = sb.ToString();
        }
        realCost = Mathf.RoundToInt(data.basePrice * UpgradeManager.inflationMultiplier);
        costText.text = realCost.ToString();

        bool canAfford = PlayerStats.coin >= realCost;

        //selectButton.interactable = canAfford;

        // Kart rengi
        selectButton.GetComponent<Image>().color = canAfford ? purchasable : notPurchasable;

        selectButton.onClick.RemoveAllListeners();

        //selectButton.onClick.AddListener(() => UpgradeManager.Instance.ApplyUpgrade(currentItem));

        selectButton.onClick.AddListener(() =>
        {
            if (PlayerStats.SpendCoins(realCost))
            {
                if (PlayerStats.Instance.equippedWeapons.Count >= 5 && data.itemType == ItemType.Weapon)
                {
                    Debug.LogWarning("Silah alýmý baþarýsýz: maksimum silah sayýsýna ulaþýldý.");
                }
                else if (PlayerStats.Instance.equippedBuildings.Count >= 15 && data.itemType == ItemType.Building)
                {
                    Debug.LogWarning("Bina alýmý baþarýsýz: maksimum bina sayýsýna ulaþýldý.");
                }
                else
                {
                    UpgradeManager.Instance.ApplyUpgrade(currentItem);

                    UpgradeManager.Instance.RefreshAllCardCoinStatus();

                    //transform.parent.gameObject.SetActive(false); // Kartý pasifleþtir

                    Destroy(gameObject);
                }
                //StartCoroutine(DelayedRefresh());
            }
            else
            {
                Debug.LogWarning("Kart alýmý baþarýsýz: yetersiz coin.");
            }
        });
    }

    private IEnumerator DelayedRefresh()
    {
        yield return null;
        UpgradeManager.Instance.RefreshAllCardCoinStatus();
    }

    public void UpdateCoinAvailability()
    {
        bool canAfford = PlayerStats.coin >= realCost;

        //selectButton.interactable = canAfford;
        selectButton.GetComponent<Image>().color = canAfford ? purchasable : notPurchasable;
    }

    private void OnSelect()
    {
        Debug.Log("Seçilen item: " + currentItem.itemName);

        // Bu kýsýmda seçilen item’a göre oyuna etki eden kod yazýlýr
        UpgradeManager.Instance.ApplyUpgrade(currentItem);

        // Ýstersen bu kartlarý kaldýr:
        Destroy(transform.parent.gameObject); // sadece bu kart
        // veya tüm kartlarý pasifleþtir vs.
    }
}