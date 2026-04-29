using NUnit.Framework.Internal.Execution;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class BuildingTooltipManager : MonoBehaviour
{
    public static BuildingTooltipManager Instance;

    [Header("Refs")]
    public Canvas rootCanvas;
    public RectTransform panel;
    public CanvasGroup panelCg;
    public TMP_Text titleText;
    public TMP_Text levelText;
    public TMP_Text statsText;
    public TMP_Text priceText;
    public Button sellButton;
    public TMP_Text selltext;
    public TMP_Text buffText;
    public Color PanelColor1; // Common
    public Color PanelColor2; // Rare
    public Color panelcolor3; // Epic
    public Color panelcolor4; // Mythic
    public Color lvl5, lvl10, lvl15;
    public Image rarityImage;
    public Color woodColor, earthColor, fireColor, waterColor, electricColor;
    public TMP_Text elementText;
    public Image elementImage;
    public Image LevelBackground;

    [Header("Ayarlar")]
    public Vector2 offset = new Vector2(2f, -2f);
    public float showDelay = 0.15f;
    public float hideGrace = 0.12f;      // çýkýþta ufak gecikme

    EquippedBuilding current;
    bool visible;
    bool overButton, overPanel;
    bool anchoredToButton = false;
    Coroutine pendingHide;
    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
        panelCg = panel.GetComponent<CanvasGroup>();
        HideImmediate();
        sellButton.onClick.AddListener(OnSellClicked);
    }
    public void Show(EquippedBuilding eq, RectTransform button)
    {
        current = eq;
        if (eq == null || eq.buildingData == null) { HideImmediate(); return; }

        titleText.text = eq.buildingData.name;
        levelText.text = $"Lv.{eq.level}";

        // Ýstatistikleri derle (örnek alan adlarýný kendi WeaponData’na göre güncelle)
        var bd = eq.buildingData;
        statsText.text =
            $"Damage: {bd.damage}\n" +
            $"Fire Rate: {bd}/s\n" +
            $"Range: {bd}\n";

        // Fiyat mantýðýný sen belirlersin; basit örnek:
        int sellPrice = Mathf.Max(1, bd.basePrice + (eq.level - 1) * 0, 25);
        priceText.text = $"{sellPrice}";

        // Konumla
        PositionRelativeTo(button);

        // Göster
        panelCg.alpha = 1f;
        panelCg.interactable = true;
        panelCg.blocksRaycasts = true;
        visible = true;
    }

    void PositionRelativeTo(RectTransform button)
    {
        // Canvas referansý lazým
        RectTransform canvasRect = rootCanvas.transform as RectTransform;

        // Butonun local min/max cornerlarýný canvas’a çevir
        Vector3[] corners = new Vector3[4];
        button.GetWorldCorners(corners);
        // corners[0] = sol alt, [2] = sað üst

        // Biz sol alt köþeyi alýyoruz
        Vector3 worldTarget = corners[0];
        Vector2 localPoint;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            canvasRect,
            RectTransformUtility.WorldToScreenPoint(rootCanvas.worldCamera, worldTarget),
            rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera,
            out localPoint
        );

        // Panelin pivotunu sað üst köþe olacak þekilde ayarla
        panel.pivot = new Vector2(1, 1);

        // Konumu ata (ufak offset ekleyebilirsin)
        panel.anchoredPosition = localPoint + offset;
    }

    public void Follow(Vector2 screenPos)
    {
        if (!visible || anchoredToButton) return;
        PositionAt(screenPos);
    }

    public void Hide()
    {
        visible = false;
        anchoredToButton = false; // Sabitlemeyi kaldýr
        panelCg.alpha = 0f;
        panelCg.interactable = false;
        panelCg.blocksRaycasts = false;
        current = null;
    }

    void HideImmediate() => Hide();

    void PositionAt(Vector2 screenPos)
    {
        // Ekran pozisyonunu canvas local’e çevir
        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            rootCanvas.transform as RectTransform,
            screenPos + offset,
            rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : rootCanvas.worldCamera,
            out var localPoint
        );
        panel.anchoredPosition = localPoint;

        // Ekran dýþýna taþmayý azaltmak için basit clamp
        var canvasRect = (RectTransform)rootCanvas.transform;
        var size = panel.sizeDelta;
        var half = size * 0.5f;
        var min = canvasRect.rect.min + half;
        var max = canvasRect.rect.max - half;
        var p = panel.anchoredPosition;
        p.x = Mathf.Clamp(p.x, min.x, max.x);
        p.y = Mathf.Clamp(p.y, min.y, max.y);
        panel.anchoredPosition = p;
    }

    public void SetOverButton(bool v)
    {
        overButton = v;
        TryScheduleHide();
    }

    public void SetOverPanel(bool v)
    {
        overPanel = v;
        TryScheduleHide();
    }

    void TryScheduleHide()
    {
        // Hem butondan hem panelden çýkýnca gizle
        if (!overButton && !overPanel)
        {
            if (pendingHide != null) StopCoroutine(pendingHide);
            pendingHide = StartCoroutine(HideAfterGrace());
        }
        else
        {
            if (pendingHide != null) { StopCoroutine(pendingHide); pendingHide = null; }
        }
    }

    IEnumerator HideAfterGrace()
    {
        yield return new WaitForSeconds(hideGrace);
        if (!overButton && !overPanel) Hide();
        pendingHide = null;
    }

    void OnSellClicked()
    {
        if (current == null) return;
        // Satýþ akýþý: ekonomi + weapon remove + UI refresh
        UpgradeShopActions.SellBuilding(current);
        Hide();
    }

    public void ShowAnchored(EquippedBuilding eq, RectTransform button)
    {
        anchoredToButton = true;     // <-- butona sabitle
        ShowInternal(eq);
        PositionRelativeTo(button);
    }

    public void ShowAtCursor(EquippedBuilding eq, Vector2 screenPos)
    {
        anchoredToButton = false;    // <-- serbest takip
        ShowInternal(eq);
        PositionAt(screenPos);
    }
    void ShowInternal(EquippedBuilding eq)
    {
        sellButton.gameObject.SetActive(false);
        selltext.gameObject.SetActive(false);

        current = eq;
        if (eq == null || eq.buildingData == null) { HideImmediate(); return; }

        if (eq.buildingData.rarity == Rarity.Common)
            rarityImage.color = PanelColor1;
        else if (eq.buildingData.rarity == Rarity.Rare)
            rarityImage.color = PanelColor2;
        else if (eq.buildingData.rarity == Rarity.Epic)
            rarityImage.color = panelcolor3;
        else if (eq.buildingData.rarity == Rarity.Mythic)
            rarityImage.color = panelcolor4;

        titleText.text = eq.buildingData.name;
        levelText.text = $"Lv.{eq.level}";

        BuildingElement element = eq.buildingData.element;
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
        var bd = eq.buildingData;

        string healthcolor = "#000000";
        string enginecolor = "#000000";
        string fireRatecolor = "#000000";
        string rangecolor = "#000000";
        string buffcolor = "#000000";
        string damagecolor = "#000000";

        float health = bd.baseHealth + (eq.level - 1) * bd.healthMultiplier;
        float damage = bd.damage + (eq.level - 1) * bd.damageMultiplier;
        float fireRate = bd.fireRate + (1 - eq.level) * bd.fireRateMultiplier;
        float range = bd.range + (eq.level - 1) * bd.rangeMultiplier;
        float attackBuff = bd.attackBuff * eq.level;
        float speedBuff = bd.speedBuff;
        float fireRateBuff = bd.speedBuff;
        float lifestealBuff = bd.healtStealBuff * eq.level;
        float coinDoubleChance = bd.coinDoubleChance + (eq.level - 1) * 0.05f;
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

        //oyuncu istatistiklerine göre speedbuff ayarlama
        if (eq.level < 5)
        {
            speedBuff = bd.speedBuff;
            fireRateBuff = bd.speedBuff;
        }
        else if (eq.level < 10)
        {
            speedBuff = bd.speedBuff * 2f;
            fireRateBuff = bd.fireRateBuff * 2f;
        }
        else if (eq.level < 15)
        {
            speedBuff = bd.speedBuff * 3f;
            fireRateBuff = bd.fireRateBuff * 3f;
        }
        else if (eq.level == 15)
        {
            speedBuff = bd.speedBuff * 4f;
            fireRateBuff = bd.fireRateBuff * 4f;
        }

        //oyuncu istatistiklerine göre coindouble ayarlama
        if(eq.level < 10)
            coinDoubleVal = 2;
        else if(eq.level <= 15)
            coinDoubleVal = 3;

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
        string wood = LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            "wood"
            );
        string earth = LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            "earth"
            );
        string fire = LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            "fire"
            );
        string water = LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            "water"
            );
        string electric = LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            "electric"
            );

        if (PlayerStats.Instance.engine < 0)
            enginecolor = "#D40A00";
        else if (PlayerStats.Instance.engine > 0)
            enginecolor = "#03BC00";
        else if (PlayerStats.Instance.engine == 0)
            enginecolor = "#000000";

        if (PlayerStats.Instance.attackSpeed < 0)
            fireRatecolor = "#D40A00";
        else if (PlayerStats.Instance.attackSpeed > 0)
            fireRatecolor = "#03BC00";
        else if (PlayerStats.Instance.attackSpeed == 0)
            fireRatecolor = "#000000";

        if (ingameDamage < damage)
            damagecolor = "#D40A00";
        else if (ingameDamage > damage)
            damagecolor = "#03BC00";
        else if (ingameDamage == damage)
            damagecolor = "#000000";


        if (bd.buildingType == BuildingType.AttackBuild)
        {
            statsText.text =
                     $"Max HP: {health.ToString("0.##")} (<color={enginecolor}> {ingameHealth.ToString("0.##")} </color>)\n" +
                     $"{damageStr}: {damage.ToString("0.##")} (<color={damagecolor}> {ingameDamage.ToString("0.##")} </color>)\n" +
                     $"{fireRateStr}: {fireRate.ToString("0.##")} (<color={fireRatecolor}>{adjustedFireRate.ToString("0.##")} </color>)/s\n" +
                     $"{rangeStr}: {bd.range.ToString("0.##")} (<color={rangecolor}> {ingameRange.ToString("0.##")} </color>)\n";
        }
        else if(bd.buildingType == BuildingType.SupportBuild)
        {
            statsText.text =
                    $"Max HP: {health.ToString("0.##")} (<color={enginecolor}> {ingameHealth.ToString("0.##")} </color>)\n" +
                    (bd.attackBuff > 0 ? $"{damageStr} buff: +%{attackBuff}\n" : "") +
                    (bd.healtStealBuff > 0 ? $"{lifestealStr}: %{lifestealBuff}\n" : "") +
                    (bd.speedBuff > 0 ? $"{movespeedstr}: +%{speedBuff}\n" : "") +
                    (bd.speedBuff > 0 ? $"{attackspeedStr}: +%{fireRateBuff}\n" : "") +
                    (bd.coinDoubleVal > 0 ? $"{multiplierStr}: x{coinDoubleVal}\n" : "") +
                    (bd.coinDoubleChance > 0 ? $"{multiplierchanceStr}: %{coinDoubleChance}\n" : "")+
                    "";
        }

        int buffVal = 0;
        BuffType buff = bd.buffType;
        string buffName = bd.buffType.ToString();

        if (bd.element == BuildingElement.Earth)
        {
            elementText.text = earth;
            elementImage.color = earthColor;
        }
        else if(bd.element == BuildingElement.Fire)
        {
            elementText.text = fire;
            elementImage.color = fireColor;
        }
        else if(bd.element == BuildingElement.Water)
        {
            elementText.text = water;
            elementImage.color = waterColor;
        }
        else if(bd.element == BuildingElement.Wood)
        {
            elementText.text = wood;
            elementImage.color = woodColor;
        }
        else if(bd.element == BuildingElement.Electric)
        {
            elementText.text = electric;
            elementImage.color = electricColor;
        }


        if (buff == BuffType.DamageBoost)
        {
            buffVal = 5;
            buffName = " Damage";
        }
        else if (buff == BuffType.FireRateBoost)
        {
            buffVal = 2;
            buffName = " Fire Rate";
        }
        else if (buff == BuffType.RangeBoost)
        {
            buffVal = 3;
            buffName = " Range";
        }
        else if (buff == BuffType.SpeedBoost)
        {
            buffVal = 3;
            buffName = " Speed";
        }
        else if (buff == BuffType.EngineBoost)
        {
            buffVal = 4;
            buffName = " Engine";
        }
        else if (buff == BuffType.MaxHealthBoost)
        {
            buffVal = 5;
            buffName = " Max Health";
        }
        else if (buff == BuffType.DodgeBoost)
        {
            buffVal = 3;
            buffName = " Dodge";
        }
        else if (buff == BuffType.ArmorBoost)
        {
            buffVal = 1;
            buffName = " Armor";
        }
        else if (buff == BuffType.LuckBoost)
        {
            buffVal = 4;
            buffName = " Luck";
        }
        else if (buff == BuffType.AuraBoost)
        {
            buffVal = 4;
            buffName = " Aura";
        }
        if (eq.level < 5)
        {
            buffText.text = "+0 " + buffName;
            buffText.color = Color.black;
            LevelBackground.color = PanelColor1;
        }
        else if (eq.level < 10)
        {
            buffText.text = "+" + (buffVal * 1) + buffName;
            buffText.color = lvl5;
            LevelBackground.color = PanelColor2;
        }
        else if (eq.level < 15)
        {
            buffText.text = "+" + (buffVal * 2) + buffName;
            buffText.color = lvl10;
            LevelBackground.color = panelcolor3;
        }
        else if (eq.level == 15)
        {
            buffText.text = "+" + (buffVal * 3) + buffName;
            buffText.color = lvl15;
            LevelBackground.color = panelcolor4;
        }

        // Fiyat mantýðýný sen belirlersin; basit örnek:
        int sellPrice = Mathf.Max(1, bd.basePrice + (eq.level - 1) * 4);
        priceText.text = $"{sellPrice}";
        // (title/level/stats/price doldurma kodlarýn)
        panelCg.alpha = 1f;
        panelCg.interactable = true;
        panelCg.blocksRaycasts = true;
        visible = true;
    }
}
