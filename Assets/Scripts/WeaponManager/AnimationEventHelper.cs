using UnityEngine;

public class AnimationEventHelper : MonoBehaviour
{
    public MeeleWeapon weaponScript; // Sword objesinden atanacak
    public Nancuku nancukuScript; // Nancuku objesinden atanacak
    public BoStaff boStaff;

    public void EnableHitbox()
    {
        weaponScript?.EnableHitbox();
        Debug.Log("Hitbox enabled");
    }

    public void EnableNancukuHitbox()
    {
        nancukuScript?.EnableHitbox();
        Debug.Log("Nancuku hitbox enabled");
    }
    public void EnableBoStaffSpinHitbox()
    {
        boStaff?.EnableSpinHitbox();
        Debug.Log("BoStaff hitbox enabled");
    }

    public void EnableBoStaffThrustHitbox()
    {
        boStaff?.EnableThrustHitbox();
        Debug.Log("BoStaff thrust hitbox enabled");
    }

    public void DisableBoStaffThrustHitbox()
    {
        boStaff?.DisableThrustHitbox();
        Debug.Log("BoStaff thrust hitbox disabled");
    }

    public void DisableBoStaffSpinHitbox()
    {
        boStaff?.DisableSpinHitbox();
        Debug.Log("BoStaff hitbox disabled");
    }

    public void DisableHitbox()
    {
        weaponScript?.DisableHitbox();
        Debug.Log("Hitbox disabled");
    }

    public void DisableNancukuHitbox()
    {
        nancukuScript?.DisableHitbox();
        Debug.Log("Nancuku hitbox disabled");
    }

    public void EndAttack()
    {
        weaponScript?.EndAttack();
        Debug.Log("Attack ended");
    }

    public void EndNancukuAttack()
    {
        nancukuScript?.EndAttack();
        Debug.Log("Nancuku attack ended");
    }

    public void EndBoStaffAttack()
    {
        boStaff?.EndAttack();
        Debug.Log("BoStaff attack ended");
    }

    public void ExtendSword()
    {
        weaponScript?.ExtendSword();
        Debug.Log("Sword extended");
    }

    public void ResetSword()
    {
        weaponScript?.ResetSword();
        Debug.Log("Sword reset");
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        weaponScript?.HandleHit(other); // Burada OnTriggerEnter2D yerine yeni fonksiyon çaðýrýyoruz
        nancukuScript?.HandleHit(other); // Nancuku için de ayný þekilde
        boStaff?.HandleHit(other); // BoStaff için de ayný þekilde
    }

}
