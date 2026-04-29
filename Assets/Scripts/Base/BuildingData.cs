using UnityEngine;
using System;
using UnityEngine.Rendering;

[CreateAssetMenu(menuName = "Building/Data")]
public class BuildingData : ScriptableObject
{
    [Header("Common / UI")]
    public string displayName;
    public Sprite icon;
    public GameObject prefab;
    public GameObject uiDisplayPrefab;
    public int basePrice; // Temel fiyat, seviye baþýna artýþla hesaplanýr
    public BuildingElement element;
    public BuffType buffType;
    public BuildingType buildingType;
    public Rarity rarity;

    [Header("Description")]
    public string description;
    public string bulletname; // Atýþ prefab adý

    [Header("Durability")]
    public float baseHealth;

    [Header("Atak Statlarý")]
    public float damage;
    public float attackRange;
    public float fireRate; // Saniyede atýþ sayýsý
    public float knockbackForce; // Düþmana uygulanan geri tepme kuvveti
    public float range; // Atýþ menzili
    public int pierceCount; // Mermi kaç düþmana nüfuz edebilir
    public float pierceFalloff; // Nüfuz ettikçe hasar azalmasý
    public int soulCharge; // Düþman öldürdüðünde kazanýlan ruh sayýsý


    [Header("Oyuncuya Destek Statlarý")]
    public float healthRegen;
    public float attackBuff;
    public float speedBuff;
    public float fireRateBuff;
    public float healtStealBuff;
    public int coinDoubleVal;
    public float coinDoubleChance;

    [Header("Level Multiplers")]
    public float healthMultiplier; // Her seviye için saðlýk çarpaný
    public float damageMultiplier; // Her seviye için hasar çarpaný
    public float attackRangeMultiplier; // Her seviye için menzil çarpaný
    public float fireRateMultiplier; // Her seviye için atýþ hýzý çarpaný
    public float knockbackForceMultiplier; // Her seviye için geri tepme kuvveti çarpaný
    public float rangeMultiplier; //

    [Header("SFX")]
    public string shootSound; // Atýþ sesi
}

public enum BuildingElement
{
    Earth,
    Fire,
    Water,
    Wood,
    Electric
}
public enum BuildingType
{
    AttackBuild,
    SupportBuild,
}
