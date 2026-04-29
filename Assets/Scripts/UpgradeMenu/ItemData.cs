using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Upgrade/Item")]
public class ItemData : ScriptableObject
{
    public string itemID; // Unique ID for the item
    public string itemName;
    //[TextArea] public string description;
    //public Sprite icon;

    public bool hasDescriptionKey = false; // Açýklama anahtarýnýn kullanýlýp kullanýlmayacaðýný belirler
    public DestcriptionKey descriptionKey; // Açýklama için anahtar

    public int basePrice;

    public ItemType itemType; // Weapon / Buff / Building
    public Rarity rarity; // Common, Rare, Epic, Mythic

    public GameObject prefabToGive; // Silah ya da bina varsa
    public WeaponData weaponData; // Silah verisi, prefabToGive null ise kullanýlacak
    public BuildingData buildingData; // Bina verisi, prefabToGive null ise kullanýlacak
    public GameObject uiCardPrefab; // UI kartý prefab'ý

    public bool isLimited = false;
    public int maxStack = 1; // Maksimum yýðýn sayýsý, isLimited true ise geçerli

    public bool isUnlockableByAchievement = false;
    public string requiredAchievementId = ""; // Örn: "winWithMafiaGuy"

    [Header("Stat Bonuses")]
    public float damageBonus;
    public float critChanceBonus;
    public float moveSpeedBonus;
    public float maxHealthBonus;
    public float attackSpeedBonus;
    public float armorBonus;
    public float dodgeBonus;
    public float auraBonus;
    public float recoveryBonus;
    public float rangeBonus;
    public float chanceBonus;
    public float engineBonus;
    public float fireBonus;
    public float waterBonus;
    public float earthBonus;
    public float woodBonus;
    public float electricBonus;
    public float explosionBonus;
    public float baseMaxHPBonus;
}

public enum ItemType
{
    Item,
    Weapon,
    Building
}

public enum Rarity
{
    Common,
    Rare,
    Epic,
    Mythic
}

public enum DestcriptionKey
{
    none,
    bounceWeapon,
    healWeapon
}