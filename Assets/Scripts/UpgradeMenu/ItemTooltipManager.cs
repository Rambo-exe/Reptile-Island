using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;
using System.Linq;

public class ItemTooltipManager : MonoBehaviour
{
    public static ItemTooltipManager Instance;

    [Header("Refs")]
    public Canvas rootCanvas;
    public RectTransform panel;
    public CanvasGroup panelCg;
    public TMP_Text titleText;
    public TMP_Text levelText;
    public TMP_Text statsText;
    public Color PanelColor1, PanelColor2, panelcolor3, panelcolor4;
    public Image RarityPanel;

    [Header("Ayarlar")]
    public Vector2 offset = new Vector2(2f, -2f);
    public float showDelay = 0.15f;
    public float hideGrace = 0.12f;      // çýkýþta ufak gecikme

    EquippedItems current;
    bool visible;
    bool overButton, overPanel;
    bool anchoredToButton = false;
    Coroutine pendingHide;
    void Awake()
    {
        if (Instance == null) Instance = this; else Destroy(gameObject);
        panelCg = panel.GetComponent<CanvasGroup>();
        HideImmediate();
        //sellButton.onClick.AddListener(OnSellClicked);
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
        //UpgradeShopActions.SellBuilding(current);
        Hide();
    }

    public void ShowAnchored(EquippedItems eq, RectTransform button)
    {
        anchoredToButton = true;     // <-- butona sabitle
        ShowInternal(eq);
        PositionRelativeTo(button);
    }

    public void ShowAtCursor(EquippedItems eq, Vector2 screenPos)
    {
        anchoredToButton = false;    // <-- serbest takip
        ShowInternal(eq);
        PositionAt(screenPos);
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
        ("explosiondamage", item.explosionBonus, false),
        ("baseHp", item.baseMaxHPBonus, false)
        };
    }
    string GetLocalized(string key)
    {
        return LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            key
        );
    }
    void ShowInternal(EquippedItems eq)
    {
        current = eq;
        if (eq == null || eq.itemData == null) { HideImmediate(); return; }

        titleText.text = eq.itemData.itemName;
        levelText.text = $"x{eq.count}";

        // Ýstatistikleri derle (örnek alan adlarýný kendi WeaponData’na göre güncelle)
        var it = eq.itemData;

        if (it.rarity == Rarity.Common)
        {
            RarityPanel.color = PanelColor1;
        }
        else if (it.rarity == Rarity.Rare)
        {
            RarityPanel.color = PanelColor2;
        }
        else if (it.rarity == Rarity.Epic)
        {
            RarityPanel.color = panelcolor3;
        }
        else if (it.rarity == Rarity.Mythic)
        {
            RarityPanel.color = panelcolor4;
        }

        StringBuilder sb = new StringBuilder();

        var stats = GetItemStats(it)
                .Where(s => s.value != 0)
                .OrderByDescending(s => s.value > 0);

        string localizedDescription = it.hasDescriptionKey
            ? LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                it.descriptionKey.ToString()
            )
            : "";

        foreach (var stat in stats)
        {
            if (stat.value == 0)
                continue;

            string statName = GetLocalized(stat.key);
            sb.Append(FormatStat(statName, stat.value, stat.percent));
        }
        sb.Append($"{localizedDescription}");

        statsText.text = sb.ToString();

        // (title/level/stats/price doldurma kodlarýn)
        panelCg.alpha = 1f;
        panelCg.interactable = true;
        panelCg.blocksRaycasts = true;
        visible = true;
    }
}
