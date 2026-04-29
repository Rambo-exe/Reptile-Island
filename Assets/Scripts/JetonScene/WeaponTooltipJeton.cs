using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using UnityEngine.Localization.Settings;
public class WeaponTooltipJeton : MonoBehaviour
{
    public static WeaponTooltipJeton Instance;

    [Header("Refs")]
    public Canvas rootCanvas;
    public RectTransform panel;
    public CanvasGroup panelCg;
    public TMP_Text titleText;
    public TMP_Text levelText;
    public TMP_Text statsText;
    public TMP_Text buffText;
    public Color lvl5, lvl10, lvl15;
    public Color PanelColor1, PanelColor2, panelcolor3, panelcolor4;
    public Color colorGreen;
    //public TMP_Text priceText;
    public Button upgradeButton;
    public GameObject panelOutline;
    public Color altin;

    [Header("Ayarlar")]
    public Vector2 offset = new Vector2(2f, -2f);
    public float showDelay = 0.15f;
    public float hideGrace = 0.12f;      // çýkýþta ufak gecikme

    EquippedWeapon current;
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
    public void Show(EquippedWeapon eq, RectTransform button)
    {
        current = eq;
        if (eq == null || eq.weaponData == null) { HideImmediate(); return; }

        titleText.text = eq.weaponData.weaponName;
        levelText.text = $"Lv.{eq.level}";

        // Ýstatistikleri derle (örnek alan adlarýný kendi WeaponData’na göre güncelle)
        var wd = eq.weaponData;
        statsText.text =
            $"Damage: {wd.damage}\n" +
            $"Fire Rate: {wd.fireRate}/s\n" +
            $"Range: {wd.range}\n" +
            (wd.maxAmmo > 0 ? $"Ammo: {wd.maxAmmo}\n" : "");

        int buffVal = 0;
        BuffType buff = eq.weaponData.buffType;
        string buffName = eq.weaponData.buffType.ToString();

        if (buff == BuffType.DamageBoost)
            buffVal = 5; 
        else if (buff == BuffType.FireRateBoost)
            buffVal = 2;
        else if (buff == BuffType.RangeBoost)
            buffVal = 3;
        else if (buff == BuffType.SpeedBoost)
            buffVal = 3;
        else if (buff == BuffType.EngineBoost)
            buffVal = 4;
        else if (buff == BuffType.MaxHealthBoost)
            buffVal = 5;
        else if (buff == BuffType.DodgeBoost)
            buffVal = 3;
        else if (buff == BuffType.ArmorBoost)
            buffVal = 1;
        else if (buff == BuffType.LuckBoost)
            buffVal = 4;
        else if (buff == BuffType.AuraBoost)
            buffVal = 4;

        if (eq.level < 5)
        {
            buffText.text = "+0 " + buffName;
            panel.GetComponent<Image>().color = PanelColor1;
        }
        else if (eq.level < 10)
        {
            buffText.text = "+" + (buffVal*1) + buffName;
            buffText.color = lvl5;
            panel.GetComponent<Image>().color = PanelColor2;
        }
        else if (eq.level < 15)
        {
            buffText.text = "+" + (buffVal * 2) + buffName;
            buffText.color = lvl10;
            panel.GetComponent<Image>().color = panelcolor3;
        }
        else if (eq.level == 15)
        {
            buffText.text = "+" + (buffVal * 3) + buffName;
            buffText.color = lvl15;
            panel.GetComponent<Image>().color = panelcolor4;
        }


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
        UpgradeShopActions.UpgradeWeapon(current);
        Hide();
    }

    public void ShowAnchored(EquippedWeapon eq, RectTransform button)
    {
        anchoredToButton = true;     // <-- butona sabitle
        ShowInternal(eq);
        PositionRelativeTo(button);
    }

    public void ShowAtCursor(EquippedWeapon eq, Vector2 screenPos)
    {
        anchoredToButton = false;    // <-- serbest takip
        ShowInternal(eq);
        PositionAt(screenPos);
    }
    void ShowInternal(EquippedWeapon eq)
    {
        current = eq;
        if (eq == null || eq.weaponData == null) { HideImmediate(); return; }

        if (eq.weaponData.rarity == Rarity.Common)
            panel.GetComponent<Image>().color = PanelColor1;
        else if (eq.weaponData.rarity == Rarity.Rare)
            panel.GetComponent<Image>().color = PanelColor2;
        else if (eq.weaponData.rarity == Rarity.Epic)
            panel.GetComponent<Image>().color = panelcolor3;
        else if (eq.weaponData.rarity == Rarity.Mythic)
            panel.GetComponent<Image>().color = panelcolor4;

        titleText.text = eq.weaponData.weaponName;
        levelText.text = $"Lvl.{eq.level} > <color=#03BC00>Lvl.{eq.level + 1}</color>";

        // Ýstatistikleri derle (örnek alan adlarýný kendi WeaponData’na göre güncelle)
        var wd = eq.weaponData;
        float damage = wd.damage + ((eq.level - 1) * wd.levelDamageMultipler);
        float heal = wd.healAmount + ((eq.level - 1) * wd.levelDamageMultipler);
        float fireRate = wd.fireRate + (1 - eq.level) * wd.levelFireRateMultipler;
        Mathf.Max(fireRate, 0.1f);
        float range = wd.range;
        int bounceCount = wd.bounceCount;
        int updatedBounceCount;
        float bounceRange = wd.bounceRange;

        string goldColor = "#FFF900";

        // Oyuncu istatistiklerine göre fireRate ayarlama
        float playerMultiplier = 1 / (1f + PlayerStats.Instance.ingameFireRate / 100f);
        float adjustedFireRate = wd.fireRate - (eq.level) * eq.weaponData.levelFireRateMultipler;
        Mathf.Max(adjustedFireRate, 0.1f);

        //Oyuncu istatistiklerine göre range ayarlama
        float ingameRange = range * (1 + PlayerStats.Instance.range / 100f);

        // oyuncu istatistiklerine göre ammo ayarlama
        int maxAmmo = wd.maxAmmo + (eq.level - 1) * wd.maxAmmoLevelmultiplier;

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
        string localizedDescriptionStr = wd.hasDescriptionKey
            ? LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            wd.destcriptionKey.ToString()
            )
            : "";

        if (eq.level >= 15)
            bounceCount += 3;
        else if (eq.level >= 10)
            bounceCount += 2;
        else if (eq.level >= 5)
            bounceCount += 1;

        if (eq.level + 1 == 5)
            updatedBounceCount = bounceCount + 1;
        else if(eq.level + 1 == 10)
            updatedBounceCount = bounceCount + 2;
        else if(eq.level + 1 == 15) 
            updatedBounceCount = bounceCount + 3;
        else
            updatedBounceCount = bounceCount;

        if (eq.level < 15)
        {
            panelOutline.GetComponent<Image>().color = Color.black;
            titleText.color = Color.white;
            levelText.color = Color.white;
            upgradeButton.gameObject.SetActive(true);

            statsText.text =
                    (wd.damage > 0 ? $"{damageStr}: {damage.ToString("0.##")} > <color=#03BC00> {(wd.damage + (eq.level) * wd.levelDamageMultipler).ToString("0.##")} </color>\n" :
                    $"{healStr}: {heal.ToString("0.##")} > <color=#03BC00> {(wd.healAmount + (eq.level) * wd.levelDamageMultipler).ToString("0.##")} </color>\n") +
                    $"{fireRateStr}: {fireRate.ToString("0.##")} > <color=#03BC00>{adjustedFireRate.ToString("0.##")} </color>/s\n" +
                    $"{rangeStr}: {wd.range.ToString("0.##")} \n" + // (<color={rangecolor}> {ingameRange} </color>)\n" +
                    //(wd.maxAmmo > 0 ? $"Reload Time: {wd.reloadTime} \n" : "") + //(<color={fireRatecolor}>{adjustedReloadTime} </color>)/s\n" : "") +
                    (wd.maxAmmo > 0 ? $"{ammoStr}: {maxAmmo} > <color=#03BC00>{wd.maxAmmo + (eq.level) * wd.maxAmmoLevelmultiplier} </color>\n" : "")+
                    (wd.bounceCount > 0 ? $"{bounceCountStr}: {bounceCount} > <color=#03BC00>{updatedBounceCount} </color>\n" : "")+
                    (wd.bounceRange > 0 ? $"{bounceRangeStr}: {bounceRange}\n" : "") +
                    (wd.hasDescriptionKey == true ? $"{localizedDescriptionStr}\n" : "");
        }
        else if (eq.level == 15)
        {
            panelOutline.GetComponent<Image>().color = panel.GetComponent<Image>().color;
            panel.GetComponent<Image>().color = PanelColor1;
            titleText.color = altin;
            levelText.color = altin;
            levelText.text = "Max Lvl";
            upgradeButton.gameObject.SetActive(false);

            statsText.text =
                        (wd.damage > 0 ? $"{damageStr}:<color={goldColor}> {damage}</color>\n" :
                        $"{healStr}:<color={goldColor}> {heal}</color>\n") +
                        $"{fireRateStr}:<color={goldColor}> {fireRate}</color>/s\n" +
                        $"{rangeStr}:<color={goldColor}> {wd.range} </color>\n" +
                        (wd.maxAmmo > 0 ? $"Ammo:<color={goldColor}> {wd.maxAmmo} </color> \n" : "")+
                        (wd.bounceCount > 0 ? $"Bounce Count: <{goldColor}>{bounceCount}</color>\n" : "") +
                        (wd.bounceRange > 0 ? $"Bounce Range: <{goldColor}>{bounceRange}</color>\n" : "") +
                        (wd.hasDescriptionKey == true ? $"{localizedDescriptionStr}\n" : "");
        }
            

        int buffVal = 0;
        BuffType buff = eq.weaponData.buffType;
        string buffName = eq.weaponData.buffType.ToString();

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
