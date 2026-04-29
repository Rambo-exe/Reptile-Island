using UnityEngine;

public class GameSceneManager : MonoBehaviour
{

    public CameraManager cameraManager;
    void Start()
    {
        // PlayerStats'i baþlat ve GameManager'dan veriyi al
        //PlayerStats.Instance.SetPlayerStart();

        if (PlayerStats.Instance == null)
        {
            CharacterData data = GameManager.Instance.selectedCharacter;

            if (data != null)
            {
                GameObject player = Instantiate(data.characterPrefab, transform.position, Quaternion.identity);
                DontDestroyOnLoad(player); 

                var animator = player.GetComponent<Animator>();
                if (animator != null && data.animatorController != null)
                    animator.runtimeAnimatorController = data.animatorController;

                var stats = player.GetComponent<PlayerStats>();
                if (stats != null)
                    stats.SetPlayerStats(data);

                PlayerStats.Instance.AddWeapon(GameManager.Instance.firstWeapon); // Secilen silahi ekle

                cameraManager.SetCameraTarget(player);
            }
        }
        else
        {
            cameraManager.SetCameraTarget(PlayerStats.Instance.gameObject); // Zaten varsa, kameray ona bagla
        }

        var list = PlayerStats.Instance.equippedBuildings;
        foreach (var eb in list)
        {
            if (!eb.isPlaced) continue;
            if (eb.buildingData?.prefab == null) continue;

            var go = Instantiate(eb.buildingData.prefab, eb.position, eb.rotation);
            var bb = go.GetComponent<BaseBuilding>();
            if (bb != null)
            {
                // Oyun sahnesi ? preview false
                bb.Initialize(eb.buildingData, eb.level, preview: false);
            }
        }

        





        /*CharacterData data = GameManager.Instance.selectedCharacter;

        if (data != null)
        {
            GameObject player = Instantiate(data.characterPrefab, transform.position, Quaternion.identity);

            // Animator Controller override gerekiyorsa burda ayarlanýr
            var animator = player.GetComponent<Animator>();
            if (animator != null && data.animatorController != null)
                animator.runtimeAnimatorController = data.animatorController;

            // Statlarý aktar
            var stats = player.GetComponent<PlayerStats>();
            if (stats != null)
                stats.SetPlayerStats(data); // Verileri kendi fonksiyonuyla alýr

            cameraManager.SetCameraTarget(player);
        }
        
        */
    }
}
