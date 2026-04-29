using System.Collections.Generic;
using System.Text;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class AchivmentDetailUI : MonoBehaviour
{
    public static AchivmentDetailUI Instance;

    [Header("UI")]
    public GameObject panel;
    public TMP_Text itemNameText;
    public TMP_Text descriptionText;
    public TMP_Text achievementText;

    void Awake()
    {
        Instance = this;
        //panel.SetActive(false);
    }

    public void ShowAchievement(AchivmentSlotUI slot)
    {
        bool unlocked = ProgressManager.Instance.HasUnlocked(slot.achievementId);

        if (unlocked)
        {
            SetPanel(slot); 
        }
        else
        {
            itemNameText.text = "???";
            string achievement = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                slot.achivmentLocalizationKey
                );
            achievementText.text = achievement;
               
            descriptionText.text = "???";
            
        }
    }

    private ItemData currentItem;
    public void SetPanel(AchivmentSlotUI slot)
    {
        string itemname = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                slot.itemNameLocalizationKey
                );
        string achievement = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                slot.achivmentLocalizationKey
                );

        currentItem = slot.itemData;
        itemNameText.text = itemname;
        achievementText.text = achievement;

        if (currentItem.itemType == ItemType.Weapon)
        {
            WeaponData wd = currentItem.weaponData;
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

            descriptionText.text =
                $"{damageStr}: {damage.ToString("0.##")}\n" +
                $"{fireRateStr}: {fireRate.ToString("0.##")}/s\n" +
                $"{rangeStr}: {wd.range.ToString("0.##")}\n" +
                (wd.maxAmmo > 0 ? $"Ammo: {maxAmmo}\n" : "") +
                (wd.weaponType == WeaponType.Explosive ? $"Explosive Damage: {(wd.damage).ToString("0.##")}\n" : "");

        }
        else if (currentItem.itemType == ItemType.Building)
        {
            var bd = currentItem.buildingData;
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


            if (bd.buildingType == BuildingType.AttackBuild)
            {
                descriptionText.text =
                         $"Max HP: {health.ToString("0.##")}\n" +
                         $"{damageStr}: {damage.ToString("0.##")}\n" +
                         $"{fireRateStr}: {fireRate.ToString("0.##")}/s\n" +
                         $"{rangeStr}: {bd.range.ToString("0.##")}\n";
            }
            else if (bd.buildingType == BuildingType.SupportBuild)
            {
                descriptionText.text =
                        $"Max HP: {health.ToString("0.##")}\n" +
                        (bd.attackBuff > 0 ? $"{damageStr} buff: +%{attackBuff}\n" : "") +
                        (bd.healtStealBuff > 0 ? $"{lifestealStr}: %{lifestealBuff}\n" : "") +
                        (bd.speedBuff > 0 ? $"{movespeedstr}: +%{speedBuff}\n" : "") +
                        (bd.speedBuff > 0 ? $"{attackspeedStr}: +%{fireRateBuff}\n" : "") +
                        (bd.coinDoubleVal > 0 ? $"{multiplierStr}: x{coinDoubleVal}\n" : "") +
                        (bd.coinDoubleChance > 0 ? $"{multiplierchanceStr}: %{coinDoubleChance}\n" : "");
                //descriptionText.ForceMeshUpdate();
                //LayoutRebuilder.ForceRebuildLayoutImmediate(
                //    descriptionText.rectTransform
                //);
            }
        }
        else if (currentItem.itemType == ItemType.Item)
        {
            StringBuilder sb = new StringBuilder();

            var stats = GetItemStats(currentItem);

            foreach (var stat in stats)
            {
                if (stat.value == 0)
                    continue;

                string statName = GetLocalized(stat.key);
                sb.Append(FormatStat(statName, stat.value, stat.percent));
            }

            descriptionText.text = sb.ToString();
        }
    }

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
        ("explosion", item.explosionBonus, false),
        };
    }
    string GetLocalized(string key)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            key
        );
    }

    public void Close()
    {
        //panel.SetActive(false);
    }
}
