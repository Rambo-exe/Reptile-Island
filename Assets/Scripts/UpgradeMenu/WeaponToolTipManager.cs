using JetBrains.Annotations;
using System.Collections;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WeaponToolTipManager : MonoBehaviour
{
    public static WeaponToolTipManager Instance;

    [Header("Refs")]
    public Canvas rootCanvas;
    public RectTransform panel;
    public CanvasGroup panelCg;
    public TMP_Text titleText;
    public TMP_Text levelText;
    public TMP_Text statsText;
    public TMP_Text priceText;
    public Button sellButton;
    public TMP_Text buffText;
    public TMP_Text sellText;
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
        sellButton.onClick.AddListener(OnSellClicked);
        Debug.Log(WeaponToolTipManager.Instance);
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

        // Fiyat mantýðýný sen belirlersin; basit örnek:
        int sellPrice = Mathf.Max(1, wd.basePrice + (eq.level - 1) * 0, 25);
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

    //void PositionRelativeTo(RectTransform button)
    //{
    //    RectTransform canvasRect = rootCanvas.transform as RectTransform;

    //    // Butonun dünya pozisyonunu ekrana çevir (Overlay -> camera = null)
    //    Vector2 screenPoint = RectTransformUtility.WorldToScreenPoint(null, button.position);

    //    // Screen pozisyonunu canvas local pozisyona çevir
    //    RectTransformUtility.ScreenPointToLocalPointInRectangle(
    //        canvasRect,
    //        screenPoint,
    //        null,
    //        out Vector2 localPoint
    //    );

    //    // Pivot sað üst
    //    panel.pivot = new Vector2(1, 1);

    //    panel.anchoredPosition = localPoint + offset;
    //}

    //void PositionRelativeTo(RectTransform button)
    //{
    //    panel.SetParent(rootCanvas.transform, false);

    //    // Butonun local pozisyonunu al
    //    Vector2 anchoredPos = button.anchoredPosition;

    //    // Panel pivotunu sað üst yap
    //    panel.pivot = new Vector2(1, 1);

    //    // Offset ekle
    //    panel.anchoredPosition = anchoredPos + offset;
    //}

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

        //overButton = v;

        //if (!v) // mouse çýktýysa direkt gizle
        //    Hide();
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
        UpgradeShopActions.SellWeapon(current);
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
        string scene = SceneManager.GetActiveScene().name;
        if (scene == "UpgradeMenu")
        {
            sellButton.gameObject.SetActive(true);
            sellText.gameObject.SetActive(true);
        }
        else if (scene == "EndGameScene")
        {
            sellButton.gameObject.SetActive(false);
            sellText.gameObject.SetActive(false);
        }

            current = eq;
        if (eq == null || eq.weaponData == null) { HideImmediate(); return; }

        if (eq.weaponData.rarity == Rarity.Common)
            rarityImage.color = PanelColor1;
        else if (eq.weaponData.rarity == Rarity.Rare)
            rarityImage.color = PanelColor2;
        else if (eq.weaponData.rarity == Rarity.Epic)
            rarityImage.color = panelcolor3;
        else if (eq.weaponData.rarity == Rarity.Mythic)
            rarityImage.color = panelcolor4;

        titleText.text = eq.weaponData.weaponName;
        levelText.text = $"Lv.{eq.level}";

        WeaponElement element = eq.weaponData.weaponElement;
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

        // Ýstatistikleri derle (örnek alan adlarýný kendi WeaponData’na göre güncelle)
        var wd = eq.weaponData;
        float damage = wd.damage + ((eq.level - 1) * wd.levelDamageMultipler);
        float fireRate = wd.fireRate + (1 - eq.level) * wd.levelFireRateMultipler;
        float range = wd.range;
        float healAmount = wd.healAmount + ((eq.level - 1) * wd.levelDamageMultipler);
        string damagecolor = "#FFFFFF";
        string fireRatecolor = "#FFFFFF";
        string rangecolor = "#FFFFFF";

        int bounceCount = wd.bounceCount;
        float bounceRange = wd.bounceRange;

        if (eq.level >= 15)
            bounceCount += 3;
        else if (eq.level >= 10)
            bounceCount += 2;
        else if (eq.level >= 5)
            bounceCount += 1;

        float ingamedamage = damage + (damage * PlayerStats.Instance.damage / 100) + elementBonus;

        float ingameHeal = healAmount + (healAmount * PlayerStats.Instance.damage / 100) + elementBonus;

        // Oyuncu istatistiklerine göre fireRate ayarlama
        float playerMultiplier = 1 / (1f + PlayerStats.Instance.attackSpeed / 100f);
        float adjustedFireRate = fireRate * playerMultiplier;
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


        // Renk kodlarýný belirle
        if (ingamedamage < damage)
            damagecolor = "#D40A00";
        else if (ingamedamage > damage)
            damagecolor = "#03BC00";
        else if (ingamedamage == damage)
            damagecolor = "#000000";

        if (PlayerStats.Instance.attackSpeed < 0)
            fireRatecolor = "#D40A00";
        else if (PlayerStats.Instance.attackSpeed > 0)
            fireRatecolor = "#03BC00";
        else if (PlayerStats.Instance.attackSpeed == 0)
            fireRatecolor = "#000000";

        if (PlayerStats.Instance.range < 0)
            rangecolor = "#D40A00";
        else if (PlayerStats.Instance.range > 0)
            rangecolor = "#03BC00";
        else if (PlayerStats.Instance.range == 0)
            rangecolor = "#000000";

        statsText.text =
                    (wd.damage > 0 ? $"{damageStr}: {damage.ToString("0.##")} (<color={damagecolor}> {(damage + (damage * PlayerStats.Instance.damage / 100) + elementBonus).ToString("0.##")} </color>)\n" :
                                     $"{healStr}: {healAmount.ToString("0.##")} (<color={damagecolor}> {(healAmount + (healAmount * PlayerStats.Instance.damage / 100) + elementBonus).ToString("0.##")} </color>)\n") +
                    $"{fireRateStr}: {fireRate.ToString("0.##")} (<color={fireRatecolor}>{adjustedFireRate.ToString("0.##")} </color>)/s\n" +
                    $"{rangeStr}: {wd.range.ToString("0.##")} (<color={rangecolor}> {ingameRange.ToString("0.##")} </color>)\n" +
                    (wd.maxAmmo > 0 ? $"Reload Time: {wd.reloadTime} (<color={fireRatecolor}>{adjustedReloadTime.ToString("0.##")} </color>)/s\n" : "") + 
                    (wd.maxAmmo > 0 ? $"{ammoStr}: {maxAmmo}\n": "") +
                    (wd.bounceCount > 0 ? $"{bounceCountStr} : : {bounceCount}\n": "") + 
                    (wd.bounceRange > 0 ? $"{bounceRangeStr}: {bounceRange}\n": "") + 
                    (wd.hasDescriptionKey == true ? $"{localizedDescriptionStr}\n": "");


        int buffVal = 0;
        BuffType buff = eq.weaponData.buffType;
        string buffName = eq.weaponData.buffType.ToString();

        if(wd.weaponElement == WeaponElement.Wood)
        {
            elementText.text = wood;
            elementImage.color = woodColor;
        }
        else if (wd.weaponElement == WeaponElement.Earth)
        {
            elementText.text = earth;
            elementImage.color = earthColor;
        }
        else if (wd.weaponElement == WeaponElement.Fire)
        {
            elementText.text = fire;
            elementImage.color = fireColor;
        }
        else if (wd.weaponElement == WeaponElement.Water)
        {
            elementText.text = water;
            elementImage.color = waterColor;
        }
        else if (wd.weaponElement == WeaponElement.Electric)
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
        // (title/level/stats/price doldurma kodlarýn)
        panelCg.alpha = 1f;
        panelCg.interactable = true;
        panelCg.blocksRaycasts = true;
        visible = true;
    }
}