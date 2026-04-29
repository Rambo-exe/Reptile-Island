using UnityEngine;
using UnityEngine.UI;

[CreateAssetMenu(fileName = "WeaponData", menuName = "Scriptable Objects/WeaponData")]
public class WeaponData : ScriptableObject
{
    public string weaponName;
    public bool hasDescriptionKey;
    public DestcriptionKey destcriptionKey;
    public WeaponType weaponType;
    public WeaponElement weaponElement;
    public BuffType buffType;
    public Rarity rarity;
    public float damage;
    public float fireRate;
    public float range;
    public string bulletname;
    public float knockbackForce;
    public int maxAmmo; // Maksimum mermi sayýsý
    public int maxAmmoLevelmultiplier; // Her seviye baþýna maksimum mermi artýþý
    public float reloadTime; // Yeniden doldurma süresi
    public int basePrice; // Temel fiyat
    public GameObject weaponPrefab;
    public AudioClip shootSound; // Ateþ sesi
    public GameObject weaponIcon; // Silah ikonu
    public GameObject startingIcon;
    public float levelDamageMultipler;
    public float levelFireRateMultipler;
    public int pierceCount; // Mermi deliþ sayýsý, -1 sonsuz deliþ için
    public float pierceFalloff; // Her deliþ sonrasý hasar düþüþü (0..1 arasý deðer)
    public string visualName;
    public int bounceCount;
    public float bounceRange;
    public float healAmount; // Ýyileþtirme miktarý, HealWeapon için

    public Sprite sprite1; // Silahýn ilk þeridi
    public Sprite sprite2; // Silahýn ikinci þeridi
    public Sprite sprite3; // Silahýn üçüncü þeridi
    public Sprite sprite4; // Silahýn dördüncü þeridi
}
public enum WeaponType
{
    Melee,
    Ranged,
    Heavy,
    Magic,
    Explosive
}
public enum WeaponElement
{
    Earth,
    Fire,
    Water,
    Wood,
    Electric
}
public enum BuffType
{
    DamageBoost,
    FireRateBoost,
    RangeBoost,
    SpeedBoost,
    EngineBoost,
    MaxHealthBoost,
    DodgeBoost,
    ArmorBoost,
    LuckBoost,
    AuraBoost
}
