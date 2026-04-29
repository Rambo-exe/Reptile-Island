using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class WeaponsManager : MonoBehaviour
{
    public static WeaponsManager Instance;
    public Transform playerTransform;
    public float radius = 0.6f; // Silahlarýn oyuncudan ne kadar uzakta duracaðýný belirler
    //public List<WeaponData> equippedWeapons = new List<WeaponData>();
    public int maxWeapons = 6;
    public List<GameObject> equippedWeapons = new List<GameObject>();
    private List<Transform> weaponSlots = new List<Transform>();
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        StartCoroutine(InitWeapons());
        //var weaponsCopy = new List<GameObject>(equippedWeapons);
        //equippedWeapons.Clear(); // Mevcut silahlarý temizle, yeni silahlar ekleyeceðiz

        //foreach (GameObject weaponPrefab in weaponsCopy)
        //{
        //    WeaponData weaponData = weaponPrefab.GetComponent<BaseSilah>().weaponData;
        //    if (weaponData != null)
        //    {
        //        AddWeapon(weaponData);
        //    }
        //    else
        //    {
        //        Debug.LogWarning(weaponPrefab.name + " için WeaponData bulunamadý.");
        //    }
        //}
        //RepositionWeapons(); // Silahlarý baþlangýçta konumlandýr
    }

    IEnumerator InitWeapons()
    {
        ClearOldWeapons();

        // PlayerStats oluþana kadar bekle
        while (PlayerStats.Instance == null)
            yield return null;

        if (playerTransform == null)
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                playerTransform = playerObj.transform;
                Debug.Log("Player bulundu ve atandý.");
            }
            else
            {
                Debug.LogError("Player bulunamadý! Player sahnede mi ve tag doðru mu?");
            }
        }

        equippedWeapons.Clear();

        foreach (EquippedWeapon weapon in PlayerStats.Instance.equippedWeapons)
        {
            if (weapon.weaponData != null)
                AddWeapon(weapon);
        }

        RepositionWeapons();
    }

    public void ClearOldWeapons()
    {
        GameObject[] oldWeapons = GameObject.FindGameObjectsWithTag("Weapon");
        foreach (GameObject weapon in oldWeapons)
        {
            Destroy(weapon);
        }
    }

    public void AddWeapon(EquippedWeapon weapon)
    {
        if (equippedWeapons.Count >= maxWeapons)
        {
            Debug.Log("Tüm silah slotlarý dolu!");
            return;
        }

        //// Slot açýsýný hesapla
        //float angleStep = 360f / maxWeapons;
        //int index = equippedWeapons.Count;
        //float angle = index * angleStep * Mathf.Deg2Rad;
        //Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

        //Vector3 spawnPos = playerTransform.position + offset;
        //Quaternion rotation = Quaternion.identity;

        //// PREFAB’I SAHNEYE KOY
        //GameObject weapon = Instantiate(weaponData.weaponPrefab, spawnPos, rotation);
        //weapon.transform.SetParent(playerTransform);
        //weapon.transform.right = offset.normalized; // Silahýn yönü dýþa baksýn

        GameObject newWeapon = Instantiate(
            weapon.weaponData.weaponPrefab,
            playerTransform.position,
            Quaternion.identity,
            playerTransform
        );
        //newWeapon.transform.localScale = Vector3.one;

        BaseSilah weaponComponent = newWeapon.GetComponent<BaseSilah>();
        if(weaponComponent != null)
            weaponComponent.SetLevel(weapon.level); // Silahýn seviyesini ayarla


        equippedWeapons.Add(newWeapon);

        Debug.Log(weapon.weaponData.weaponName + " eklendi. leveli: " + weapon.level);

        RepositionWeapons(); // Silahlarý yeniden konumlandýr
    }

    public void RepositionWeapons()
    {
        int weaponCount = equippedWeapons.Count;
        if (weaponCount == 0) return;

        float angleStep = 360f / weaponCount;

        for (int i = 0; i < weaponCount; i++)
        {
            float angle = i * angleStep * Mathf.Deg2Rad;
            Vector3 offset = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle)) * radius;

            GameObject weapon = equippedWeapons[i];
            weapon.transform.localPosition = offset;
            weapon.transform.right = offset.normalized; // Dýþarý baksýn
        }
    }
    //public void RemoveWeapon(WeaponData weaponToRemove)
    //{
    //    if (equippedWeapons.Contains(weaponToRemove))
    //    {
    //        equippedWeapons.Remove(weaponToRemove);
    //        Debug.Log(weaponToRemove.weaponName + " çýkarýldý.");
    //    }
    //}

    public void UpgradeWeapon(WeaponData weaponToUpgrade, float damageMultiplier)
    {
        weaponToUpgrade.damage *= damageMultiplier;
        Debug.Log(weaponToUpgrade.weaponName + " yükseltildi. Yeni damage: " + weaponToUpgrade.damage);
    }

    public void UpgradeRange(WeaponData weaponToUpgrade, float rangeMultiplier)
    {
        weaponToUpgrade.range *= rangeMultiplier;
        Debug.Log(weaponToUpgrade.weaponName + " menzil yükseltildi. Yeni menzil: " + weaponToUpgrade.range);
    }
    public bool CanUseWeapon(WeaponData weapon, CharacterData character)
    {
        return character.allowedWeaponTypes.Contains(weapon.weaponType);
    }
}
