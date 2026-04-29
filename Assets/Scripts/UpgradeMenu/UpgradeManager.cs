using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.SceneManagement;
public class UpgradeManager : MonoBehaviour
{
    public static UpgradeManager Instance { get; private set; }

    public List<ItemData> allItems;
    //public PlayerStats playerStats;

    [SerializeField] private Transform[] cardSlots; // 6 slot
    //[SerializeField] private GameObject cardPrefab;
    public WeaponPanelManager weaponPanelManager; // Silah paneli yöneticisi, silahlarý göstermek için
    public static float inflationMultiplier = 1.2f; // Enflasyon katsayýsý, UpgradeManager'dan alýnabilir

    public int refreshCost = 5; // Kartlarý yenileme maliyeti
    private int baseRefreshCost = 5;


    public Color greencolor = Color.green;
    public Color redcolor = Color.red;
    public TMP_Text dayTxt;
    public TMP_Text refreshCostTxt;

    public TMP_Text CoinTxt; // Ýsteðe baðlý, kartlarýn toplam maliyetini göstermek için

    public TMP_Text powerVal;
    public TMP_Text rangeVal;
    public TMP_Text attackspeedVal;
    public TMP_Text criticVal;
    public TMP_Text engineVal;
    public TMP_Text speedVal;
    public TMP_Text explosionVal;
    public TMP_Text armorVal;
    public TMP_Text healthVal;
    public TMP_Text auraVal;
    public TMP_Text dodgeVal;
    public TMP_Text basehpVal;
    public TMP_Text hpregenVal;
    public TMP_Text luckVal;
    public TMP_Text fireVal;
    public TMP_Text waterVal;
    public TMP_Text earthVal;
    public TMP_Text woodVal;
    public TMP_Text electricVal;


    private int currentDay;
    private int emptyCardSlot = 0;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            //DontDestroyOnLoad(gameObject); // opsiyonel, sahne geçiþi varsa tut
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        ClearOldCards();
        SpawnUpgradeCards();
        DisplayStats();

        baseRefreshCost = refreshCost;
        currentDay = GameManager.Instance.currentDay;

        string dayStr = LocalizationSettings.StringDatabase.GetLocalizedString(
                "StringTable",
                "day"
                );

        dayTxt.text = dayStr + " " + currentDay.ToString();
        refreshCostTxt.text = refreshCost.ToString();
    }

    public void ResetUpgradeCards()
    {
        ClearOldCards();
        SpawnUpgradeCards();
        RefreshAllCardCoinStatus();
        emptyCardSlot = 0;
    }

    public void OnResetUpgradeCardsClicked()
    {
        if (PlayerStats.SpendCoins(refreshCost))
        {
            ResetUpgradeCards();
            refreshCost = Mathf.CeilToInt(refreshCost * inflationMultiplier);
            refreshCostTxt.text = refreshCost.ToString();
            DisplayStats();
        }
    }

    public void SpawnUpgradeCards()
    {
        float playerLuck = PlayerStats.Instance.chance;
        //float playerLuck = 0;
        Debug.Log("Toplam allItems: " + allItems.Count);
        List<ItemData> upgradeChoices = GenerateUpgradeChoices(playerLuck);
        Debug.Log("Seçilen kart sayýsý: " + upgradeChoices.Count);

        for (int i = 0; i < upgradeChoices.Count && i < cardSlots.Length; i++)
        {
            ItemData item = upgradeChoices[i];

            if (item.uiCardPrefab == null)
            {
                Debug.LogWarning($"'{item.itemName}' için prefab atanmadý!");
                continue;
            }
            Debug.Log($"Kart {i}: {item.itemName}");

            GameObject card = Instantiate(item.uiCardPrefab, cardSlots[i]);
            ItemCardUI ui = card.GetComponent<ItemCardUI>();
            if (ui != null)
                ui.Initialize(item);
        }

        emptyCardSlot = 0;
    }

    public void ClearOldCards()
    {
        foreach (Transform slot in cardSlots)
        {
            if (slot.childCount > 0)
                Destroy(slot.GetChild(0).gameObject);
        }
    }

    public List<ItemData> GetAvailableItems()
    {
        List<ItemData> available = new();
        Debug.Log($"Toplam {allItems.Count} tane item filtrelendi.");
        foreach (var item in allItems)
        {

            Debug.Log($"CHECK: {item.itemName} | count = {PlayerStats.Instance.GetItemCount(item.itemID)} / {item.maxStack}");

            if (item.isUnlockableByAchievement &&
            !ProgressManager.Instance.HasUnlocked(item.requiredAchievementId))
                continue;

            //   LÝMÝTLÝ ITEM KONTROLÜ (BURASI KRÝTÝK)
            if (item.isLimited && PlayerStats.Instance.HasReachedMaxStack(item))
                continue; // ARTIK HÝÇ GELMEYECEK

            available.Add(item);
        }
        return available;
    }

    private Dictionary<Rarity, float> GetRarityChances(float luck)
    {
        float mythicChance = Mathf.Min(15f, 1f + luck * 0.14f);    // Max %15
        float epicChance = Mathf.Min(30f, 9f + luck * 0.3f);      // Max %30
        float rareChance = Mathf.Min(50f, 30f + luck * 0.5f);     // Max %50
        float commonChance = 100f - (mythicChance + epicChance + rareChance);

        return new Dictionary<Rarity, float>
        {
            { Rarity.Mythic, mythicChance },
            { Rarity.Epic, epicChance },
            { Rarity.Rare, rareChance },
            { Rarity.Common, commonChance }
        };
    }

    private Rarity RollRarity(Dictionary<Rarity, float> chances)
    {
        float roll = Random.Range(0f, 100f);
        float cumulative = 0f;

        foreach (var pair in chances.OrderByDescending(kvp => kvp.Value)) // büyükten küçüðe sýrala
        {
            cumulative += pair.Value;
            if (roll <= cumulative)
                return pair.Key;
        }

        return Rarity.Common; // fallback
    }

    public List<ItemData> GenerateUpgradeChoices(float luck)
    {
        List<ItemData> result = new();
        var availableItems = GetAvailableItems();

        Dictionary<Rarity, float> rarityChances = GetRarityChances(luck);

        // Güncel hedef dagilim:
        int buffsNeeded = 3;
        int weaponsNeeded = 2;
        int buildingsNeeded = 1;

        result.AddRange(GetItemsOfType(ItemType.Item, buffsNeeded, availableItems, rarityChances, result));
        result.AddRange(GetItemsOfType(ItemType.Weapon, weaponsNeeded, availableItems, rarityChances, result));
        result.AddRange(GetItemsOfType(ItemType.Building, buildingsNeeded, availableItems, rarityChances, result));

        return result;
    }

    private List<ItemData> GetItemsOfType(ItemType type, int count, List<ItemData> availableItems, Dictionary<Rarity, float> rarityChances, List<ItemData> alreadyChosen)
    {
        List<ItemData> chosen = new();

        for (int i = 0; i < count; i++)
        {
            Rarity chosenRarity = RollRarity(rarityChances);
            Debug.Log($"Aranýyor: {type} | Rarity: {chosenRarity}");

            // 1. Doðrudan eþleþenleri ara
            var pool = availableItems
                .Where(item => item.itemType == type && item.rarity == chosenRarity && !alreadyChosen.Contains(item))
                .ToList();

            // 2. Daha düþük rarity varsa dene
            if (pool.Count == 0)
            {
                pool = availableItems
                    .Where(item => item.itemType == type && (int)item.rarity < (int)chosenRarity && !alreadyChosen.Contains(item))
                    .OrderByDescending(item => item.rarity)
                    .ToList();
            }

            // 3. Fallback: o type’tan ne varsa ver
            if (pool.Count == 0)
            {
                pool = availableItems
                    .Where(item => item.itemType == type && !alreadyChosen.Contains(item))
                    .ToList();
            }

            if (pool.Count > 0)
            {
                var selected = pool[Random.Range(0, pool.Count)];
                chosen.Add(selected);
                Debug.Log($" Seçildi: {selected.itemName} ({selected.itemType}, {selected.rarity})");
            }
            else
            {
                Debug.LogWarning($" Seçilemedi: {type} için uygun item bulunamadý.");
            }
        }

        return chosen;
    }

    public void ApplyUpgrade(ItemData item)
    {
        switch (item.itemType)
        {
            case ItemType.Weapon:
                PlayerStats.Instance.AddWeapon(item.weaponData);
                PlayerStats.Instance.AddItem(item); // Silahý da item olarak ekle
                DisplayStats(); // Ýstatistikleri güncelle
                Debug.Log("Silah verildi: " + item.itemName);
                weaponPanelManager.ShowEquippedWeapons(); // Silah panelini güncelle
                break;
            case ItemType.Building:
                PlayerStats.Instance.AddBuilding(item.buildingData);
                PlayerStats.Instance.AddItem(item); // Binayý da item olarak ekle
                DisplayStats(); // Ýstatistikleri güncelle
                Debug.Log("Bina verildi: " + item.itemName);
                weaponPanelManager.ShowEquippedBuildings(); // Bina panelini güncelle
                break;
            case ItemType.Item:
                PlayerStats.Instance.AddItem(item);
                DisplayStats(); // Ýstatistikleri güncelle
                weaponPanelManager.ShowEquippedItems(); // Silah panelini güncelle
                Debug.Log("Item verildi: " + item.itemName);
                break;
        }

        emptyCardSlot++;
        if(emptyCardSlot >= 6)
        {
            ResetUpgradeCards();
        }

        // Sonrasýnda upgrade menüsünü kapatabilir veya geçiþ yapabilirsin
    }

    public void RefreshAllCardCoinStatus()
    {
        //foreach (Transform slot in cardSlots)
        //{
        //    if (slot.childCount > 0)
        //    {
        //        var card = slot.GetChild(0).GetComponent<ItemCardUI>();
        //        if (card != null)
        //            card.UpdateCoinAvailability();
        //    }
        //}

        foreach (Transform slot in cardSlots)
        {
            if (slot == null || slot.childCount == 0)
                continue;

            Transform cardTransform = slot.GetChild(0);
            if (cardTransform == null) continue;

            var card = cardTransform.GetComponent<ItemCardUI>();
            if (card != null)
                card.UpdateCoinAvailability();
        }
    }

    public void DisplayStats()
    {
        var stats = PlayerStats.Instance;

        if (stats.damage < 0)
        {
            powerVal.color = redcolor;
            powerVal.text =  stats.damage.ToString();
        }
        else if (stats.damage > 0)
        {
            powerVal.color = greencolor; 
            powerVal.text = stats.damage.ToString();
        }
        else if (stats.damage == 0)
        {
            powerVal.color = Color.white;
            powerVal.text = stats.damage.ToString();
        }

        if (stats.range < 0)
        {
            rangeVal.color = redcolor;
            rangeVal.text =  stats.range.ToString();
        }
        else if (stats.range > 0)
        {
            rangeVal.color = greencolor;
            rangeVal.text =  stats.range.ToString();
        }
        else if (stats.range == 0)
        {
            rangeVal.color = Color.white;
            rangeVal.text = stats.range.ToString();
        }

        if (stats.attackSpeed < 0)
        {
            attackspeedVal.color = redcolor;
            attackspeedVal.text =  stats.attackSpeed.ToString();
        }
        else if (stats.attackSpeed > 0)
        {
            attackspeedVal.color = greencolor;
            attackspeedVal.text =  stats.attackSpeed.ToString();
        }
        else if (stats.attackSpeed == 0)
        {
            attackspeedVal.color = Color.white;
            attackspeedVal.text = stats.attackSpeed.ToString();
        }

        if (stats.critChance < 0)
        {
            criticVal.color = redcolor;
            criticVal.text =  stats.critChance.ToString();
        }
        else if (stats.critChance > 0)
        {
            criticVal.color = greencolor;
            criticVal.text =  stats.critChance.ToString();
        }
        else if (stats.critChance == 0)
        {
            criticVal.color = Color.white;
            criticVal.text = stats.critChance.ToString();
        }

        if (stats.engine < 0)
        {
            engineVal.color = redcolor;
            engineVal.text =  stats.engine.ToString();
        }
        else if (stats.engine > 0)
        {
            engineVal.color = greencolor;
            engineVal.text = stats.engine.ToString();
        }
        else if (stats.engine == 0)
        {
            engineVal.color = Color.white;
            engineVal.text = stats.engine.ToString();
        }

        if (stats.moveSpeed < 0)
        {
            speedVal.color = redcolor;
            speedVal.text =  stats.moveSpeed.ToString();
        }
        else if (stats.moveSpeed > 0)
        {
            speedVal.color = greencolor;
            speedVal.text = stats.moveSpeed.ToString();
        }
        else if (stats.moveSpeed == 0)
        {
            speedVal.color = Color.white;
            speedVal.text = stats.moveSpeed.ToString();
        }

        if(stats.explosion < 0)
        {
            explosionVal.color = redcolor;
            explosionVal.text =  stats.explosion.ToString();
        }
        else if (stats.explosion > 0)
        {
            explosionVal.color = greencolor;
            explosionVal.text = stats.explosion.ToString();
        }
        else if (stats.explosion == 0)
        {
            explosionVal.color = Color.white;
            explosionVal.text = stats.explosion.ToString();
        }

        if (stats.maxHealth < 0)
        {
            healthVal.color = redcolor;
            healthVal.text =  stats.maxHealth.ToString();
        }
        else if (stats.maxHealth > 0)
        {
            healthVal.color = greencolor;
            healthVal.text = stats.maxHealth.ToString();
        }
        else if (stats.maxHealth == 0)
        {
            healthVal.color = Color.white;
            healthVal.text = stats.maxHealth.ToString();
        }

        if (stats.aura < 0)
        {
            auraVal.color = redcolor;
            auraVal.text =  stats.aura.ToString();
        }
        else if (stats.aura > 0)
        {
            auraVal.color = greencolor;
            auraVal.text = stats.aura.ToString();
        }
        else if (stats.aura == 0)
        {
            auraVal.color = Color.white;
            auraVal.text = stats.aura.ToString();
        }

        if (stats.dodge < 0)
        {
            dodgeVal.color = redcolor;
            dodgeVal.text =  stats.dodge.ToString();
        }
        else if (stats.dodge > 0)
        {
            dodgeVal.color = greencolor;
            dodgeVal.text = stats.dodge.ToString();
        }
        else if (stats.dodge == 0)
        {
            dodgeVal.color = Color.white;
            dodgeVal.text = stats.dodge.ToString();
        }

        if (stats.armor < 0)
        {
            armorVal.color = redcolor;
            armorVal.text =  stats.armor.ToString();
        }
        else if (stats.armor > 0)
        {
            armorVal.color = greencolor;
            armorVal.text = stats.armor.ToString();
        }
        else if (stats.armor == 0)
        {
            armorVal.color = Color.white;
            armorVal.text = stats.armor.ToString();
        }

        if (stats.recovery < 0)
        {
            hpregenVal.color = redcolor;
            hpregenVal.text =  stats.recovery.ToString();
        }
        else if (stats.recovery > 0)
        {
            hpregenVal.color = greencolor;
            hpregenVal.text = stats.recovery.ToString();
        }
        else if (stats.recovery == 0)
        {
            hpregenVal.color = Color.white;
            hpregenVal.text = stats.recovery.ToString();
        }

        if (stats.chance < 0)
        {
            luckVal.color = redcolor;
            luckVal.text = stats.chance.ToString();
        }
        else if (stats.chance > 0)
        {
            luckVal.color = greencolor;
            luckVal.text = stats.chance.ToString();
        }
        else if (stats.chance == 0)
        {
            luckVal.color = Color.white;
            luckVal.text = stats.chance.ToString();
        }

        if (stats.baseHP == 0)
        {
            basehpVal.color = Color.white;
            basehpVal.text = stats.baseHP.ToString();
        }
        else if (stats.baseHP > 0)
        {
            basehpVal.color = greencolor;
            basehpVal.text = stats.baseHP.ToString();
        }
        else if (stats.baseHP < 0)
        {
            basehpVal.color = redcolor;
            basehpVal.text =  stats.baseHP.ToString();
        }

        if (stats.fire < 0)
        {
            fireVal.color = redcolor;
            fireVal.text =  stats.fire.ToString();
        }
        else if (stats.fire > 0)
        {
            fireVal.color = greencolor;
            fireVal.text = stats.fire.ToString();
        }
        else if (stats.fire == 0)
        {
            fireVal.color = Color.white;
            fireVal.text = stats.fire.ToString();
        }

        if (stats.water < 0)
        {
            waterVal.color = redcolor;
            waterVal.text =  stats.water.ToString();
        }
        else if (stats.water > 0)
        {
            waterVal.color = greencolor;
            waterVal.text = stats.water.ToString();
        }
        else if (stats.water == 0)
        {
            waterVal.color = Color.white;
            waterVal.text = stats.water.ToString();
        }

        if (stats.earth < 0)
        {
            earthVal.color = redcolor;
            earthVal.text =  stats.earth.ToString();
        }
        else if (stats.earth > 0)
        {
            earthVal.color = greencolor;
            earthVal.text = stats.earth.ToString();
        }
        else if (stats.earth == 0)
        {
            earthVal.color = Color.white;
            earthVal.text = stats.earth.ToString();
        }

        if (stats.wood < 0)
        {
            woodVal.color = redcolor;
            woodVal.text =  stats.wood.ToString();
        }
        else if (stats.wood > 0)
        {
            woodVal.color = greencolor;
            woodVal.text = stats.wood.ToString();
        }
        else if (stats.wood == 0)
        {
            woodVal.color = Color.white;
            woodVal.text = stats.wood.ToString();
        }

        if (stats.electric < 0)
        {
            electricVal.color = redcolor;
            electricVal.text =  stats.electric.ToString();
        }
        else if (stats.electric > 0)
        {
            electricVal.color = greencolor;
            electricVal.text = stats.electric.ToString();
        }
        else if (stats.electric == 0)
        {
            electricVal.color = Color.white;
            electricVal.text = stats.electric.ToString();
        }

            string coinText = $"{PlayerStats.coin}";
            CoinTxt.text = coinText;
        
    }

    public void OnContinueButtonClicked()
    {
        inflationMultiplier *= 1.2f; // Enflasyon katsayýsýný artýr

        if (PlayerStats.Instance.HasBuilding())
        {
            // Bina sahnesi henüz yok, ama geçilecekse buraya yazýlýr
            Debug.Log("Bina yerleþtirme sahnesine geçiliyor...");
            SceneManager.LoadScene("BuildingPlacement");
            // SceneManager.LoadScene("BuildingPlacementScene");
        }
        else
        {
            Debug.Log("Oyun sahnesine geçiliyor...");
            SceneManager.LoadScene("SampleScene");
        }

        baseRefreshCost = Mathf.CeilToInt(refreshCost * inflationMultiplier);
        refreshCost = baseRefreshCost;
    }

    public void OnExitButtonClicked()
    {
        Debug.Log("Ana menüye dönülüyor...");
        GameManager.Instance.ExitGame();
        SceneManager.LoadScene("MainMenu");
    }
}
