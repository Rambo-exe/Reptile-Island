using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using System.Drawing;
using System.Runtime.InteropServices;
using System.Security.Cryptography.X509Certificates;
using System.Threading;
using System.Xml;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
//using UnityEngine.UIElements;

public class PlayerStats : MonoBehaviour
{
    [Header("Stats")]
  
    public float attackSpeed { get; private set; }
    public float damage { get; private set; }
    public float critChance { get; private set; }
    public float moveSpeed { get; private set; }
    public float maxHealth { get; private set; }
    public float currentHealth { get; private set; }
    public float baseHP { get; private set; }
    public float recovery { get; private set; }
    public float aura { get; private set; }
    public float range { get; private set; }
    public float chance { get; private set; }
    public float armor { get; private set; }
    public float dodge { get; private set; }
    public float engine { get; private set; }
    public float fire { get; private set; }
    public float water { get; private set; }
    public float earth { get; private set; }
    public float wood { get; private set; }
    public float electric { get; private set; }
    public float explosion { get; private set; }

    private float baseSpeed = 7f;

    [Header("BaseBuffs")]
    public float healthRegenRate = 0f;
    public float damageMultiplier = 1f;
    public float fireRateMultiplier = 1f;
    public float moveSpeedMultiplier = 1f;

    [Header("Base Stats")]
    public float ingameDamage { get; private set; } // Default base damage
    public float ingameFireRate { get; private set; }  // Default base fire rate
    public float ingameMoveSpeed { get; private set; }

    private float regenTimer = 0f;

    private bool canRegen = false;

    [Header("SFX")]
    private AudioClip walkSFX;
    private AudioClip takeHitSFX;
    private AudioClip deathSFX;


    [Header("Collectibles")]

    public int xp;
    public int level = 1;
    public int currentXP;
    public int xpToNextLevel = 10;
    public float xpMultiplier = 1.8f;
    public bool isLevelUp = false;
    public int pendingTokens = 0;
    public int kills = 0;

    public static int coin { get; private set; }


    [Header("Components")]
    private Rigidbody2D rb;
    private Animator animator;
    private SpriteRenderer spriteRenderer;
    public ParticleSystem dust;

    [Header("UI")]
    //public Slider healthBar;
    //public Text xpText;
    //public Text goldText;
    [SerializeField] private Image healthFillImage;
    [SerializeField] private HealthBar HealthBar;
    [SerializeField] private CoinUI coinUI;
    private Canvas worldCanvas;

    private Vector2 moveInput;

    public static PlayerStats Instance;

    public List<EquippedItems> acquiredItems = new List<EquippedItems>();
    //public List<WeaponData> acquiredWeapons = new List<WeaponData>();
    public List<EquippedBuilding> equippedBuildings = new List<EquippedBuilding>();
    public Queue<EquippedBuilding> buildingsToPlace = new Queue<EquippedBuilding>();

    public List<GameObject> tokens = new List<GameObject>();

    public List<EquippedWeapon> equippedWeapons = new List<EquippedWeapon>();

    public WeaponsManager weaponManager;

    private bool isWalkingSoundPlaying = false;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        CheckSceneState(SceneManager.GetActiveScene().name);

        if (Instance == null)
        {
            Instance = this; // Singleton pattern
            DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
        transform.position = new Vector3(0, -5, 0); // Pozisyonu sıfırla
    }

    void Start()
    {
        LoadCharacterStats();
        Debug.Log("Current HP at start: " + currentHealth);
        //UpdateHealthBar(currentHealth, maxHealth);
        HealthBar = FindAnyObjectByType<HealthBar>();
        coinUI = FindAnyObjectByType<CoinUI>();
        //HealthBar = GameObject.Find("HealthBarBackground").GetComponent<HealthBar>();

        if (HealthBar != null)
            HealthBar.SetHealth(currentHealth, maxHealth);
        if (coinUI != null)
            coinUI.SetCoins(coin);

       // string currentScene = SceneManager.GetActiveScene().name;

        ResetStats();
        CacheWorldCanvas();
    }
    void OnEnable()
    {
        CacheWorldCanvas();
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CheckSceneState(scene.name);
    }

    private bool canControl = false;

    private void CheckSceneState(string sceneName)
    {
        Debug.Log("Current Scene: " + sceneName);

        if (sceneName == "SampleScene")
        {
            Debug.Log("canControl = TRUE");
            canControl = true;
            spriteRenderer.enabled = true;
        }
        else
        {
            canControl = false;
            spriteRenderer.enabled = false;
            rb.linearVelocity = Vector2.zero;
        }
    }

    void CacheWorldCanvas()
    {
        var canvasObj = GameObject.Find("DamageTxtCanvas");
        if (canvasObj != null)
        {
            worldCanvas = canvasObj.GetComponent<Canvas>();
            Debug.Log("DamageTxtCanvas cached.");
        }
        else
        {
            Debug.LogWarning("DamageTxtCanvas not found in this scene!");
        }
    }

    public void FindUI()
    {
        HealthBar = FindAnyObjectByType<HealthBar>();
        coinUI = FindAnyObjectByType<CoinUI>();
        currentHealth = maxHealth; // Start with full health
    }

    void Update()
    {
        HandleInput();
        if (HealthBar != null)
        {
            if (canRegen)
            {
                HandleRegen();
                HealthBar.SetHealth((int)currentHealth, maxHealth);
            }
        }
        
    }

    void FixedUpdate()
    {
        if (!canControl)
        {
            rb.linearVelocity = Vector2.zero;
            return;
        }
        Move();
    }

    void HandleInput()
    {
        if (!canControl)
        {
            moveInput = Vector2.zero;
            return;
        }

        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // Hareket ediyor mu?
        bool isMoving = moveInput.sqrMagnitude > 0;

        // Animator'a aktar
        if (animator != null)
            animator.SetBool("isWalking", isMoving);

        // Sprite yönü
        if (spriteRenderer != null && moveInput.x != 0)
        {
            spriteRenderer.flipX = moveInput.x > 0; // sola gidiyorsa true, sağa gidiyorsa false
            // Dust yönünü ayarla
            if(dust != null)
            {
                Vector3 dustScale = dust.transform.localScale;
                dustScale.x = spriteRenderer.flipX ? -1 : 1;
                dust.transform.localScale = dustScale;
            }
            else
            {
                Debug.LogWarning("Dust yok");
            }
                
        }

        if (isMoving)
        {
            if (!isWalkingSoundPlaying)
            {
                SoundManager.Instance.PlaySoundLoop(walkSFX, true);
                isWalkingSoundPlaying = true;
            }
        }
        else
        {
            if (isWalkingSoundPlaying)
            {
                SoundManager.Instance.StopSound();
                isWalkingSoundPlaying = false;
            }
        }

        if (dust != null)
        {
            if (isMoving) // hareket varsa
            {
                if (!dust.isPlaying)
                    dust.Play();
            }
            else
            {
                if (dust.isPlaying)
                    dust.Stop();
            }
        }
    }

    void Move()
    {
        float speedMultiplier = Mathf.Pow(1.03f, ingameMoveSpeed);
        float finalSpeed = baseSpeed * speedMultiplier;

        rb.linearVelocity = moveInput.normalized * finalSpeed;

        // SoundManager.Instance.PlaySound(walkSFX); // Yürüyüş sesini döngüsel olarak çal

    }

    void LoadCharacterStats()
    {
        CharacterData data = GameManager.Instance.selectedCharacter;

        aura = data.aura;
        attackSpeed = data.attackSpeed;
        damage = data.damage;
        critChance = data.critChance;
        moveSpeed = data.moveSpeed;
        maxHealth = data.maxHealth;
        currentHealth = maxHealth;
        recovery = data.recovery;
        range = data.range;
        chance = data.chance;
        armor = data.armor;
        dodge = data.dodge;
        engine = data.engine;
        fire = data.fire;
        water = data.water;
        earth = data.earth;
        wood = data.wood;
        electric = data.electric;
        explosion = data.explosion;
        baseHP = data.baseHP;

        walkSFX = data.walkSFX;
        takeHitSFX = data.takeHitSFX;
        deathSFX = data.deathSFX;

        ingameDamage = damage;
        ingameFireRate = attackSpeed;
        ingameMoveSpeed = moveSpeed;

    }

    public void SetPlayerStats(CharacterData data)
    {
        aura = data.aura;
        attackSpeed = data.attackSpeed;
        damage = data.damage;
        critChance = data.critChance;
        moveSpeed = data.moveSpeed;
        maxHealth = data.maxHealth;
        recovery = data.recovery;
        range = data.range;
        chance = data.chance;
        armor = data.armor;
        dodge = data.dodge;
        engine = data.engine;
        fire = data.fire;
        water = data.water;
        earth = data.earth;
        wood = data.wood;
        electric = data.electric;
        currentHealth = maxHealth;
        explosion = data.explosion;
        baseHP = data.baseHP;

        walkSFX = data.walkSFX;
        takeHitSFX = data.takeHitSFX;
        deathSFX = data.deathSFX;
        //UpdateUI();
        //UpdateHealthBar(currentHealth, maxHealth);
        //HealthBar.SetHealth(currentHealth, maxHealth);
        ingameDamage = damage;
        ingameFireRate = attackSpeed;
        ingameMoveSpeed = moveSpeed;
    }

    public void SetPlayerStart()
    {
        if (GameManager.Instance.selectedCharacter != null)
        {
            CharacterData character = GameManager.Instance.selectedCharacter;

            maxHealth = character.maxHealth;
            damage = character.damage;
            moveSpeed = character.moveSpeed;
            attackSpeed = character.attackSpeed;
            aura = character.aura;
            critChance = character.critChance;
            recovery = character.recovery;
            range = character.range;
            chance = character.chance;
            armor = character.armor;
            dodge = character.dodge; 
            engine = character.engine;
            fire = character.fire;
            water = character.water;
            earth = character.earth;
            wood = character.wood;
            electric = character.electric;
            explosion = character.explosion;
            baseHP = character.baseHP;

            currentHealth = maxHealth;

            walkSFX = character.walkSFX;
            takeHitSFX = character.takeHitSFX;
            deathSFX = character.deathSFX;

            ingameDamage = damage;
            ingameFireRate = attackSpeed;
            ingameMoveSpeed = moveSpeed;

            // Oyuncunun başlangıç verilerini ekranda gösterebilirsiniz
            Debug.Log($"PlayerStats Set: {maxHealth}, {damage}, {moveSpeed}, {aura}");
        }
    }

    public static float CalculateDamageAfterArmor(float incomingDamage, float armor)
    {
        float reductionPerArmor = 0.03f; // Her armor %3 azaltır
        float maxReduction = 0.9f;       // Maksimum %90 azaltma
        float reduction = 0;
        if (armor >= 0 && armor <= 20)
        {
            reduction = armor * reductionPerArmor;
            reduction = Mathf.Clamp(reduction, 0f, maxReduction);
        }
        else if (armor > 20)
        {
            reduction = armor * (reductionPerArmor - 0.02f);
            reduction = Mathf.Clamp(reduction, 0f, maxReduction);
        }
        else if (armor < 0)
        {
            float extradamage = Mathf.Abs(armor) * 0.02f; // Negatif armor ekstra hasar verir
            incomingDamage *= (1 + extradamage); // Negatif armor hasar ekler
            return incomingDamage; // Negatif armor hasar ekler ve azaltma uygulanmaz
        }


        float damageTaken = incomingDamage * (1f - reduction);
        return damageTaken;
    }

    System.Random rnd = new System.Random();
    //float offsetRange = 1.5f;
    public void TakeDamage(float dmg)
    {
        
        int a = rnd.Next(0, 100); // 0-99 aral��k rastgele say��

        if (worldCanvas == null) CacheWorldCanvas(); // Canvas'�� bulamazsa yeniden bulmaya ��al����

        if (a < dodge) // E��er rastgele say��, oyuncunun dodge de��erinden k������kse hasar almaz
        {
            Debug.Log("Player dodged the attack!");
            GameObject dodgeTxt = ObjectPoolManager.Instance.GetObject("DamageText");
            //Canvas worldCanvas = GameObject.Find("DamageTxtCanvas").GetComponent<Canvas>();
            dodgeTxt.transform.SetParent(worldCanvas.transform, false);

            // Random bir offset ekle
            //Vector3 randomOffset = new Vector3(Random.Range(-offsetRange, offsetRange), Random.Range(-offsetRange, offsetRange), 0);

            // Pozisyonu ayarla
            dodgeTxt.transform.position = transform.position + Vector3.up * 1.5f;
            dodgeTxt.transform.rotation = Quaternion.identity;

            dodgeTxt.GetComponent<DamageText>().SetDodge();
            return; // Hasar almaz
        }
        
            float finalDamage = CalculateDamageAfterArmor(dmg, armor);
            currentHealth -= finalDamage;
            currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
            HealthBar.SetHealth(currentHealth, maxHealth);
            Debug.Log("player took damage: " + finalDamage);
       

        //currentHealth -= damage;

        GameObject dmgText = ObjectPoolManager.Instance.GetObject("DamageText");
        if (dmgText != null)
        {
            // Canvas'ı bul ve parent et
            //Canvas worldCanvas = GameObject.Find("DamageTxtCanvas").GetComponent<Canvas>();
            dmgText.transform.SetParent(worldCanvas.transform, false);

            // Random bir offset ekle
            //Vector3 randomOffset = new Vector3(Random.Range(-offsetRange, offsetRange), Random.Range(-offsetRange, offsetRange), 0);

            // Pozisyonu ayarla
            dmgText.transform.position = transform.position + Vector3.up * 1.5f;
            dmgText.transform.rotation = Quaternion.identity;

            dmgText.GetComponent<DamageText>().SetDamage((int) finalDamage, UnityEngine.Color.red);
        }

        SoundManager.Instance.PlaySound(takeHitSFX);

        Flash(0.2f, "yok");

        if (currentHealth <= 0)
        {
            Die();
        }      
    }

    public void Heal(float amount)
    {
        currentHealth = Mathf.Min(currentHealth + amount, maxHealth);

        //GameObject recoveryTxt = ObjectPoolManager.Instance.GetObject("DamageText");

        //// Canvas'ı bul ve parent et
        //Canvas worldCanvas = GameObject.Find("DamageTxtCanvas").GetComponent<Canvas>();
        //recoveryTxt.transform.SetParent(worldCanvas.transform, false);

        //recoveryTxt.transform.position = transform.position + Vector3.up * 1.5f;
        //recoveryTxt.transform.rotation = Quaternion.identity;

        //recoveryTxt.GetComponent<DamageText>().SetHeal((int)amount);
    }

    public void AddXP(int amount)
    {
        currentXP += amount;
        
        while (currentXP >= xpToNextLevel)
        {
            currentXP -= xpToNextLevel;
            LevelUp();
        }
        if (UIController.Instance != null)
            UIController.Instance.UpdateLevelUI();
    }

    private void LevelUp()
    {
        level++;
        xpToNextLevel = Mathf.RoundToInt(xpToNextLevel * xpMultiplier);

        pendingTokens++; // Her level up'da 1 token kazan
        currentXP = 0; // xp sifirla
        isLevelUp = true; // Level up durumu aktif

        Debug.Log("LEVEL UP! Yeni Level: " + level);

        if (UIController.Instance != null)
            UIController.Instance.UpdateLevelUI();

        if (level == 50)
        {
            ProgressManager.Instance.UnlockAchievement(AchievementIDs.Level50);
        }
    }

    public static float coinDoubleChance = 0f; // %0 başlangıç
    public static int coinDoubleAmount = 2;
    public static void AddCoin(int amount)
    {
        int finalAmount = amount;

        if (coinDoubleChance > 0f)
        {
            float roll = Random.value;
            if (roll <= coinDoubleChance) // Yüzdelik şansı kontrol et
            {
                finalAmount *= coinDoubleAmount; // Kazanılan parayı ikiye katla
                Debug.Log("Coin double chance succeeded! Coins earned doubled to: " + finalAmount);
            }
        }

        coin += finalAmount;
        CoinUI.Instance.SetCoins(coin);

        if (coin >= 1000)
        {
            ProgressManager.Instance.UnlockAchievement(AchievementIDs.Collect1000Coins);
        }
    }

    //void UpdateUI()
    //{
    //    if (healthBar != null)
    //    {
    //        healthBar.value = currentHealth / maxHealth;
    //    }
    //    if (xpText != null)
    //        xpText.text = "XP: " + xp;

    //    if (goldText != null)
    //        goldText.text = "Gold: " + gold;
    //}

    void UpdateHealthBar(float currentHealth, float maxHealth)
    {
        healthFillImage.fillAmount = currentHealth / maxHealth;
    }

    void Die()
    {
        Debug.Log("PLAYER DEAD");
        //EndGameManager.Instance.SetEndGamePanel();
        DayTimer.Instance.EndGame();

        SoundManager.Instance.PlaySound(deathSFX);

        // �l�m animasyonu / sahne s�f�rlama
    }

    private void HandleRegen()
    {
        float regen = recovery;

        if (regen <= 0f || currentHealth >= maxHealth)
            return;

        regenTimer += Time.deltaTime;

        float interval;
        float healAmount;

        if (regen < 10f)
        {
            interval = 1f / regen;   // 1 → 1sn, 2 → 0.5sn, 3 → 0.33sn
            healAmount = 1f;
        }
        else
        {
            interval = 0.1f;         // Sabit tick
            healAmount = regen / 10f; // 10 → 1 HP, 20 → 2 HP
        }

        while (regenTimer >= interval)
        {
            regenTimer -= interval;
            currentHealth = Mathf.Min(currentHealth + healAmount, maxHealth);
        }
    }
    public void ApplyBuffs(float regen)
    {
        healthRegenRate = regen;     
        canRegen = true;
        //HandleRegen();
        // Base regen
        //damageMultiplier = 2f;              // +20% damage
        //fireRateMultiplier = 2f;            // +30% faster fire rate
        //moveSpeedMultiplier = 2f;          // +15% move speed

        UpdateStats();
    }

    public void RemoveBuffs()
    {
        canRegen = false;
        healthRegenRate = 0f;
        damageMultiplier = 1f;
        fireRateMultiplier = 1f;
        moveSpeedMultiplier = 1f;

        UpdateStats();
    }

    private void UpdateStats()
    {
        ingameDamage = damage * damageMultiplier;
        ingameFireRate = attackSpeed * fireRateMultiplier;
        ingameMoveSpeed = moveSpeed * moveSpeedMultiplier;
    }

    private bool isItemAcquired = false; // Yeni item al��nd�� mı kontrol��

    public void AddItem(ItemData item)
    {
        foreach (EquippedItems acquiredItem in acquiredItems)
        {
            if (acquiredItem.itemData == item)
            {
                isItemAcquired = true; // Item zaten alindi
                acquiredItem.count++; // Zaten varsa miktar�� art��r
                Debug.Log($"Item {item.itemName} already acquired, increasing count to {acquiredItem.count}.");
            }
        }

        if (!isItemAcquired)
        {
            EquippedItems newItem = new EquippedItems(item, 1); // Yeni itemi 1 adet olarak ekle
            acquiredItems.Add(newItem);
        }

        damage += item.damageBonus;
        critChance += item.critChanceBonus;
        moveSpeed += item.moveSpeedBonus;
        maxHealth += item.maxHealthBonus;
        attackSpeed += item.attackSpeedBonus;
        armor += item.armorBonus;
        dodge += item.dodgeBonus;
        aura += item.auraBonus;
        recovery += item.recoveryBonus;
        range += item.rangeBonus;
        chance += item.chanceBonus;
        engine += item.engineBonus;
        fire += item.fireBonus;
        water += item.waterBonus;
        earth += item.earthBonus;
        wood += item.woodBonus;
        electric += item.electricBonus;
        explosion += item.explosionBonus;
        baseHP += item.baseMaxHPBonus;

        UpdateStats();


        isItemAcquired = false; // Yeni item al��nd�� kontrol��n�� s��f��rla
        //currentHealth = Mathf.Min(maxHealth, maxHealth);
    }

    public bool HasBuilding()
    {
        return equippedBuildings != null && equippedBuildings.Count > 0;
    }

    public static bool SpendCoins(int amount)
    {
        if (coin >= amount)
        {
            coin -= amount;
            //CoinUI.Instance.SetCoins(coin);
            return true; // Yeterli para varsa harcama başarılı
        }
        else
        {
            Debug.LogWarning("Yeterli para yok!");
            return false; // Yeterli para yoksa harcama başarısız
        }
    }
    public static bool SellWeapon(EquippedWeapon weapon)
    {
        if (weapon == null || !Instance.equippedWeapons.Contains(weapon))
        {
            Debug.LogWarning("Silah bulunamadı veya envanterde değil!");
            return false; // Silah yoksa satış başarısız
        }
        int sellPrice = Mathf.Max(1, weapon.weaponData.basePrice + (weapon.level - 1) * 4);
        coin += sellPrice;
        Instance.equippedWeapons.Remove(weapon);
        //CoinUI.Instance.SetCoins(coin);
        Debug.Log($"Silah satıldı: {weapon.weaponData.weaponName}, Fiyat: {sellPrice}");
        return true; // Satış başarılı
    }

    public static bool UpgradeWeapon(EquippedWeapon weapon)
    {
        if (weapon == null || !Instance.equippedWeapons.Contains(weapon))
        {
            Debug.LogWarning("Silah bulunamadı veya envanterde değil!");
            return false; // Silah yoksa satış başarısız
        }
        if(weapon.level == 15)
            return false; // Maksimum seviyeye ulaşılmışsa yükseltme başarısız

        weapon.level++;
        if (weapon.level == 5 || weapon.level == 10 || weapon.level == 15)
        {
            if(weapon.weaponData.buffType == BuffType.DamageBoost)
            {
                PlayerStats.Instance.damage += 5f; // Örnek: 5 birim hasar artışı
            }
            if(weapon.weaponData.buffType == BuffType.RangeBoost)
            {
                PlayerStats.Instance.range += 3f; // Örnek: 2 birim menzil artışı
            }
            if(weapon.weaponData.buffType == BuffType.FireRateBoost)
            {
                PlayerStats.Instance.attackSpeed += 2f; // Örnek: 1 birim atak hızı artışı
            }
            if(weapon.weaponData.buffType == BuffType.SpeedBoost)
            {
                PlayerStats.Instance.moveSpeed += 3f; // Örnek: 1 birim hareket hızı artışı
            }
            if(weapon.weaponData.buffType == BuffType.MaxHealthBoost)
            {
                PlayerStats.Instance.maxHealth += 5f; // Örnek: 10 birim can artışı
            }
            if(weapon.weaponData.buffType == BuffType.ArmorBoost)
            {
                PlayerStats.Instance.armor += 1f; // Örnek: 2 birim zırh artışı
            }
            if(weapon.weaponData.buffType == BuffType.DodgeBoost)
            {
                PlayerStats.Instance.dodge += 3f; // Örnek: 2 birim dodge artışı
            }
            if(weapon.weaponData.buffType == BuffType.LuckBoost)
            {
                PlayerStats.Instance.chance += 4f; // Örnek: 2 birim şans artışı
            }
            if(weapon.weaponData.buffType == BuffType.AuraBoost)
            {
                PlayerStats.Instance.aura += 4f; // Örnek: 2 birim aura artışı
            }
            if(weapon.weaponData.buffType == BuffType.EngineBoost)
            {
                PlayerStats.Instance.engine += 4f; // Örnek: 2 birim engine artışı
            }
        }
        return true;
    }

    public static bool UpgradeBuilding(EquippedBuilding building)
    {
        if (building == null || !Instance.equippedBuildings.Contains(building))
        {
            Debug.LogWarning("Bina bulunamadı veya envanterde değil!");
            return false; // Silah yoksa satış başarısız
        }
        if (building.level == 15)
            return false; // Maksimum seviyeye ulaşılmışsa yükseltme başarısız

        building.level++;
        if (building.level == 5 || building.level == 10 || building.level == 15)
        {
            if (building.buildingData.buffType == BuffType.DamageBoost)
            {
                PlayerStats.Instance.damage += 5f; // Örnek: 5 birim hasar artışı
            }
            if (building.buildingData.buffType == BuffType.RangeBoost)
            {
                PlayerStats.Instance.range += 3f; // Örnek: 2 birim menzil artışı
            }
            if (building.buildingData.buffType == BuffType.FireRateBoost)
            {
                PlayerStats.Instance.attackSpeed += 2f; // Örnek: 1 birim atak hızı artışı
            }
            if (building.buildingData.buffType == BuffType.SpeedBoost)
            {
                PlayerStats.Instance.moveSpeed += 3f; // Örnek: 1 birim hareket hızı artışı
            }
            if (building.buildingData.buffType == BuffType.MaxHealthBoost)
            {
                PlayerStats.Instance.maxHealth += 5f; // Örnek: 10 birim can artışı
            }
            if (building.buildingData.buffType == BuffType.ArmorBoost)
            {
                PlayerStats.Instance.armor += 1f; // Örnek: 2 birim zırh artışı
            }
            if (building.buildingData.buffType == BuffType.DodgeBoost)
            {
                PlayerStats.Instance.dodge += 3f; // Örnek: 2 birim dodge artışı
            }
            if (building.buildingData.buffType == BuffType.LuckBoost)
            {
                PlayerStats.Instance.chance += 4f; // Örnek: 2 birim şans artışı
            }
            if (building.buildingData.buffType == BuffType.AuraBoost)
            {
                PlayerStats.Instance.aura += 4f; // Örnek: 2 birim aura artışı
            }
            if (building.buildingData.buffType == BuffType.EngineBoost)
            {
                PlayerStats.Instance.engine += 4f; // Örnek: 2 birim engine artışı
            } 
        }
        return true;
    }
    public void AddWeapon(WeaponData weapon)
    {
        if (equippedWeapons.Count >= 5)
        {
            Debug.LogWarning("En fazla 5 silah alabilirsiniz!");
            return; // En fazla 5 silah alabilir
        }
        EquippedWeapon newWeapon = new EquippedWeapon(weapon, 1); // Yeni silahı 1. seviyede ekle
        equippedWeapons.Add(newWeapon);
    }
    public void AddBuilding(BuildingData bd)
    {
        if (equippedBuildings.Count >= 15)
        {
            Debug.LogWarning("En fazla 15 bina alabilirsiniz!");
            return; // En fazla 15 bina alabilir
        }
        EquippedBuilding building = new EquippedBuilding(bd, 1); // Yeni binayı 1. seviyede ekle
        equippedBuildings.Add(building);
        buildingsToPlace.Enqueue(building); // Bina kuyruguna ekle
        Debug.Log($"Bina eklendi: {bd.name}, Seviye: {building.level}");
    }
    private void ResetStats()
    {
        RemoveBuffs();
    }

    public void AtackTotemBuff(float level, float attackBuff)
    {
        ingameDamage += damage * (level * attackBuff / 100); //+ damage * (engine / 100); 
        Debug.Log("Atack Totem aktif, hasar: " + ingameDamage);
    }
    public void RemoveAtackTotemBuff()
    {
        ingameDamage = damage;
    }

    public void SpeedTotemBuff(float level, float speedmult)
    {
        if (level < 5)
        {
            ingameMoveSpeed += (moveSpeed * speedmult / 100); //+ (moveSpeed * engine / 100);
            ingameFireRate += (attackSpeed * speedmult / 100); //+ (attackSpeed * engine / 100);
        }
        else if (level < 10)
        {
            ingameMoveSpeed += moveSpeed * ((2 * speedmult) / 100); //+ (moveSpeed * engine / 100);
            ingameFireRate += attackSpeed * ((2 * speedmult) / 100); //+ (attackSpeed * engine / 100);
        }
        else if (level < 15)
        {
            ingameMoveSpeed += moveSpeed * ((3 * speedmult) / 100); //+ (moveSpeed * engine / 100);
            ingameFireRate += attackSpeed * ((3 * speedmult) / 100); //+ (attackSpeed * engine / 100);
        }
        else if (level == 15)
        {
            ingameMoveSpeed += moveSpeed * ((4 * speedmult) / 100); //+ (moveSpeed * engine / 100);
            ingameFireRate += attackSpeed * ((4 * speedmult) / 100); //+ (attackSpeed * engine / 100);
        }

        /*ingameMoveSpeed += moveSpeed * (level / 5);
          ingameFireRate += attackSpeed * (level / 10); */
        Debug.Log("Speed Totem aktif, hareket hızı: " + ingameMoveSpeed + ", atak hızı: " + ingameFireRate);
    }
    public void RemoveSpeedTotemBuff()
    {
        ingameMoveSpeed = moveSpeed;
        ingameFireRate = attackSpeed;
    }

    private float lifestealPercent = 0f;
    public void LifeStealTotem(float level, float lifestealmult)
    {
        lifestealPercent = (level * lifestealmult);
        Debug.Log("Lifesteal Totem aktif, can çalma şansı: " + lifestealPercent + "%" );
    }
    public void RemoveLifeStealTotem()
    {
        lifestealPercent = 0f;
    }

    public void OnEnemyKilled()
    {
        if (lifestealPercent > 0)
        {
            int a = rnd.Next(0, 100); // 0-99 aral��k rastgele say��
            
            if (a <= lifestealPercent)
            {
                Heal(1);
                Debug.Log("Lifesteal Totem: 1 HP can calindi.");
            }
        }
        kills++;

        if (kills >= 50)
            ProgressManager.Instance.UnlockAchievement(AchievementIDs.Kill50);

        if (kills >= 1000)
            ProgressManager.Instance.UnlockAchievement(AchievementIDs.Kill1000);

        if (kills >= 10000)
            ProgressManager.Instance.UnlockAchievement(AchievementIDs.Kill10000);
    }

    public void ResetPlayer()
    {
        coin = 0;
        xp = 0;
        kills = 0;
    }

    public int GetItemCount(string itemID)
    {
        foreach (var item in acquiredItems)
        {
            if (item.itemData.itemID == itemID)
                return item.count;
        }
        return 0;
    }
    
    public bool HasReachedMaxStack(ItemData item)
    {
        if (!item.isLimited)
            return false;

        int count = GetItemCount(item.itemID);
        return count >= item.maxStack;
    }

    public void Flash(float duration, string element)
    {
        StartCoroutine(FlashRoutine(duration, element));
    }

    IEnumerator FlashRoutine(float duration, string element)
    {
        spriteRenderer.material.SetInt("_Flash", 1); // Flash başlat
        yield return new WaitForSeconds(duration);
        spriteRenderer.material.SetInt("_Flash", 0); // Flash bitir
    }


    // Getter methodlar� gerekiyorsa buraya eklenebilir
}
