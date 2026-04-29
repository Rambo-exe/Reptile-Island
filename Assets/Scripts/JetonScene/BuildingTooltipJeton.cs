using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class BuildingTooltipJeton : MonoBehaviour
{
    public static BuildingTooltipJeton Instance;

    [Header("Refs")]
    public Canvas rootCanvas;
    public RectTransform panel;
    public CanvasGroup panelCg;
    public TMP_Text titleText;
    public TMP_Text levelText;
    public TMP_Text statsText;
    public Button upgradeButton;

    public TMP_Text buffText;
    public Color lvl5, lvl10, lvl15;
    public Color PanelColor1, PanelColor2, panelcolor3, panelcolor4;
    public Color colorGreen;
    public GameObject panelOutline;
    public Color altin;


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
        upgradeButton.onClick.AddListener(OnUpgradeClicked);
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

    void OnUpgradeClicked()
    {
        if (current == null) return;
        // Satýþ akýþý: ekonomi + weapon remove + UI refresh
        UpgradeShopActions.UpgradeBuilding(current);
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
        current = eq;
        if (eq == null || eq.buildingData == null) { HideImmediate(); return; }

        if (eq.buildingData.rarity == Rarity.Common)
            panel.GetComponent<Image>().color = PanelColor1;
        else if (eq.buildingData.rarity == Rarity.Rare)
            panel.GetComponent<Image>().color = PanelColor2;
        else if (eq.buildingData.rarity == Rarity.Epic)
            panel.GetComponent<Image>().color = panelcolor3;
        else if (eq.buildingData.rarity == Rarity.Mythic)
            panel.GetComponent<Image>().color = panelcolor4;

        titleText.text = eq.buildingData.name;
        levelText.text = $"Lvl.{eq.level} > <color=#03BC00>Lvl.{eq.level + 1}</color>";

        // Ýstatistikleri derle (örnek alan adlarýný kendi WeaponData’na göre güncelle)
        var bd = eq.buildingData;

        float health = bd.baseHealth + (eq.level - 1) * bd.healthMultiplier;
        float health2 = bd.baseHealth + (eq.level) * bd.healthMultiplier;

        float damage = bd.damage + (eq.level - 1) * bd.damageMultiplier;
        float damage2 = bd.damage + (eq.level) * bd.damageMultiplier;

        float fireRate = bd.fireRate + (1 - eq.level) * bd.fireRateMultiplier;
        float fireRate2 = bd.fireRate + (- eq.level) * bd.fireRateMultiplier;

        float range = bd.range + (eq.level - 1) * bd.rangeMultiplier;
        float range2 = bd.range + (eq.level) * bd.rangeMultiplier;

        float attackBuff = bd.attackBuff * eq.level;
        float attackBuff2 = bd.attackBuff * (eq.level + 1);

        float speedBuff = bd.speedBuff;
        float speedBuff2 = bd.speedBuff;
        float fireRateBuff = bd.speedBuff;
        float fireRateBuff2 = bd.fireRateBuff;
        string speedcolor = "#000000";

        string greencolor = "#03BC00";
        string customcolor = "#000000";
        string goldColor = "#FFF900";

        float lifestealBuff = bd.healtStealBuff * eq.level;
        float lifestealBuff2 = bd.healtStealBuff * (eq.level + 1);

        float coinDoubleChance = bd.coinDoubleChance + (eq.level - 1) * 0.05f;
        float coinDoubleChance2 = bd.coinDoubleChance + (eq.level) * 0.05f;

        float coinDoubleVal = bd.coinDoubleVal;
        float coinDoubleVal2 = bd.coinDoubleVal;
        string coincolor = "#000000";

        //levele göre speedbuff ayarlama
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

        if (eq.level + 1 < 5)
        {
            speedBuff2 = bd.speedBuff;
            fireRateBuff2 = bd.speedBuff;
        }
        else if (eq.level + 1 < 10)
        {
            speedBuff2 = bd.speedBuff * 2f;
            fireRateBuff2 = bd.fireRateBuff * 2f;
        }
        else if (eq.level + 1 < 15)
        {
            speedBuff2 = bd.speedBuff * 3f;
            fireRateBuff2 = bd.fireRateBuff * 3f;
        }
        else if (eq.level + 1 == 15)
        {
            speedBuff2 = bd.speedBuff * 4f;
            fireRateBuff2 = bd.fireRateBuff * 4f;
        }

        if(speedBuff2 > speedBuff)
            speedcolor = greencolor;
        else
            speedcolor = customcolor;

        //levele göre coindouble ayarlama
        if (eq.level < 10)
            coinDoubleVal = 2;
        else if (eq.level <= 15)
            coinDoubleVal = 3;

        if (eq.level + 1 < 10)
            coinDoubleVal = 2;
        else if (eq.level + 1 <= 15)
            coinDoubleVal = 3;

        if (coinDoubleVal2 > coinDoubleVal)
            coincolor = greencolor;
        else
            coincolor = customcolor;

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

        if (eq.level < 15)
        {
            panelOutline.GetComponent<Image>().color = Color.black;
            titleText.color = Color.white;
            levelText.color = Color.white;
            upgradeButton.gameObject.SetActive(true);

            if (bd.buildingType == BuildingType.AttackBuild)
            {
                statsText.text =
                         $"Max HP: {health.ToString("0.##")} > <color=#03BC00>{health2.ToString("0.##")}</color>\n" +
                         $"{damageStr}: {damage.ToString("0.##")} > <color=#03BC00>{damage2.ToString("0.##")}</color>\n" +
                         $"{fireRateStr}: {fireRate.ToString("0.##")} > <color=#03BC00>{fireRate2.ToString("0.##")}</color>/s\n" +
                         $"{rangeStr}: {bd.range.ToString("0.##")} > <color=#03BC00>{range2.ToString("0.##")}</color>\n";
            }
            else if (bd.buildingType == BuildingType.SupportBuild)
            {
                statsText.text =
                        $"Max HP: {health.ToString("0.##")} > <color=#03BC00>{health.ToString("0.##")}</color>\n" +
                        (bd.attackBuff > 0 ? $"{damageStr} buff: +%{attackBuff} > <color=#03BC00>+%{attackBuff2}</color>\n" : "") +
                        (bd.healtStealBuff > 0 ? $"{lifestealStr}: %{lifestealBuff} > <color=#03BC00>%{lifestealBuff2}</color> \n" : "") +
                        (bd.speedBuff > 0 ? $"{movespeedstr}: +%{speedBuff} > <color={speedcolor}>+%{speedBuff2}</color>\n" : "") +
                        (bd.speedBuff > 0 ? $"{attackspeedStr}: +%{fireRateBuff} > <color={speedcolor}>+%{fireRateBuff2}</color>\n" : "") +
                        (bd.coinDoubleVal > 0 ? $"{multiplierStr}: x{coinDoubleVal}  > <color={coincolor}>x{coinDoubleVal2}</color>\n" : "") +
                        (bd.coinDoubleChance > 0 ? $"{multiplierchanceStr}: %{coinDoubleChance} > <color=#03BC00>%{coinDoubleChance2}</color>\n" : "") +
                        "";
            }
        }
        else if (eq.level == 15)
        {
            panelOutline.GetComponent<Image>().color = panel.GetComponent<Image>().color;
            panel.GetComponent<Image>().color = PanelColor1;
            titleText.color = altin;
            levelText.color = altin;
            levelText.text = "Max Lvl";
            upgradeButton.gameObject.SetActive(false);

            if (bd.buildingType == BuildingType.AttackBuild)
            {
                statsText.text =
                         $"Max HP: <color={goldColor}>{health.ToString("0.##")}</color>\n" +
                         $"{damageStr}: <color={goldColor}>{damage.ToString("0.##")}</color>\n" +
                         $"{fireRateStr}: <color={goldColor}>{fireRate.ToString("0.##")}</color>/s\n" +
                         $"{rangeStr}: <color={goldColor}>{bd.range.ToString("0.##")}</color>\n";
            }
            else if (bd.buildingType == BuildingType.SupportBuild)
            {
                statsText.text =
                        $"Max HP: <color={goldColor}>{health.ToString("0.##")}</color>\n" +
                        (bd.attackBuff > 0 ? $"{damageStr} buff: <color={goldColor}>+%{attackBuff}</color>\n" : "") +
                        (bd.healtStealBuff > 0 ? $"{lifestealStr}: <color=#03BC00>%{lifestealBuff}</color> \n" : "") +
                        (bd.speedBuff > 0 ? $"{movespeedstr}: <color={speedcolor}>+%{speedBuff}</color>\n" : "") +
                        (bd.speedBuff > 0 ? $"{attackspeedStr}: <color={speedcolor}>+%{fireRateBuff}</color>\n" : "") +
                        (bd.coinDoubleVal > 0 ? $"{multiplierStr}: <color={goldColor}>x{coinDoubleVal}</color>\n" : "") +
                        (bd.coinDoubleChance > 0 ? $"{multiplierchanceStr}: <color=#03BC00>%{coinDoubleChance}</color>\n" : "");
            }
        }

        int buffVal = 0;
        BuffType buff = eq.buildingData.buffType;
        string buffName = eq.buildingData.buffType.ToString();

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
            buffText.color = Color.white;
        }
        else if (eq.level < 10)
        {
            buffText.text = "+" + (buffVal * 1) + buffName;
            buffText.color = colorGreen;
        }
        else if (eq.level < 15)
        {
            buffText.text = "+" + (buffVal * 2) + buffName;
            buffText.color = colorGreen;
        }
        else if (eq.level == 15)
        {
            buffText.text = "+" + (buffVal * 3) + buffName;
            buffText.color = altin;
        }

        // Fiyat mantýðýný sen belirlersin; basit örnek:
        // (title/level/stats/price doldurma kodlarýn)
        panelCg.alpha = 1f;
        panelCg.interactable = true;
        panelCg.blocksRaycasts = true;
        visible = true;
    }
}
