using UnityEngine;

public abstract class BaseSilah : MonoBehaviour
{
    public WeaponData weaponData; // Silah verilerini tutan ScriptableObject
    protected int weaponLevel; // Silahýn baþlangýç seviyesi
    private SpriteRenderer spriteRenderer; // Silahýn görselini tutan SpriteRenderer
    public WeaponElement Element => weaponData.weaponElement; // Silahýn elementini döndüren özellik

    public void SetLevel(int lvl)
    {
        weaponLevel = Mathf.Max(1, lvl);
    }

    public void SetSprite()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer bileþeni bulunamadý! Lütfen silah prefab'ýna bir SpriteRenderer ekleyin.");
            return;
        }

        if (weaponLevel < 5)
        {
            spriteRenderer.sprite = weaponData.sprite1;
        }
        else if (weaponLevel < 10)
        {
            spriteRenderer.sprite = weaponData.sprite2;
        }
        else if (weaponLevel < 15)
        {
            spriteRenderer.sprite = weaponData.sprite3;
        }
        else
        {
            spriteRenderer.sprite = weaponData.sprite4;
        }
    }
}
