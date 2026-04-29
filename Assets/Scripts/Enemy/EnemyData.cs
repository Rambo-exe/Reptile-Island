using UnityEngine;

[CreateAssetMenu(fileName = "EnemyData", menuName = "Enemy/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Base Stats")]
    public float maxHealth;
    public int damage;
    public float moveSpeed;

    [Header("Alt. Stats")]
    public float range;
    public float projectileSpeed;

    [Header("SFX")]
    public AudioClip takeHitSFX;
    public AudioClip deathSFX;
}
