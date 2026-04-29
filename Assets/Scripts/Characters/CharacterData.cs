using NUnit.Framework;
using UnityEngine;
using System.Collections.Generic;

[CreateAssetMenu(fileName = "NewCharacter", menuName = "Character/Character Data")]
public class CharacterData : ScriptableObject
{
    public string characterName;
    public Sprite characterIcon;
    public GameObject characterPrefab;
    public RuntimeAnimatorController animatorController;

    [Header("Stats")]
    public float aura;
    public float attackSpeed;
    public float damage;
    public float critChance;
    public float moveSpeed;
    public float maxHealth;
    public float recovery;
    public float range;
    public float chance;
    public float armor;
    public float dodge;
    public float engine;
    public float fire;
    public float water;
    public float earth;
    public float wood;
    public float electric;
    public float explosion;
    public int baseHP;

    [Header("SFX")]
    public AudioClip walkSFX;
    public AudioClip takeHitSFX;
    public AudioClip deathSFX;

    public List<WeaponType> allowedWeaponTypes;
    public List<WeaponData> startingWeapons;
}
