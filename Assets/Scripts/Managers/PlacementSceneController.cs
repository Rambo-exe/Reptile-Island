using UnityEngine;
using UnityEngine.SceneManagement;

public class PlacementSceneController : MonoBehaviour
{
    [Header("Layerlar")]
    public LayerMask blockingMask;
    public float gridSize = 1f;

    private EquippedBuilding currentEB;
    private GameObject currentGhost;
    private SpriteRenderer ghostSR;

    private void Start()
    {
        SpawnOldBuildings();
        NextGhost();
    }

    void Update()
    {
        if (!currentGhost) return;

        // Mouse pozisyonu + snap
        Vector3 mouse = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouse.z = 0;
        currentGhost.transform.position = Snap(mouse);

        // R ile döndür
        if (Input.GetKeyDown(KeyCode.R))
            currentGhost.transform.Rotate(0, 0, 90f);

        bool valid = CanPlaceHere(currentGhost);
        SetGhostTint(valid);

        if (Input.GetMouseButtonDown(0) && valid)
        {
            ConfirmPlacement();
        }

        if (Input.GetMouseButtonDown(1))
        {
            // Bu binayý atla (istersen kuyruðun sonuna ekleyebilirsin)
            Destroy(currentGhost);
            currentGhost = null;
            currentEB = null;
            NextGhost();
        }

        if (Input.GetKeyDown(KeyCode.Escape))
        {
            FinishAndReturnToGame();
        }
    }

    void NextGhost()
    {
        if (PlayerStats.Instance.buildingsToPlace.Count == 0)
        {
            FinishAndReturnToGame();
            return;
        }

        currentEB = PlayerStats.Instance.buildingsToPlace.Dequeue();
        var prefab = currentEB.buildingData.prefab;

        currentGhost = Instantiate(prefab);
        foreach (var col in currentGhost.GetComponentsInChildren<Collider2D>())
            col.enabled = false;

        ghostSR = currentGhost.GetComponentInChildren<SpriteRenderer>();
        SetGhostTint(false);
    }

    void ConfirmPlacement()
    {
        // Pozisyon/rotasyon’u kaydet
        currentEB.position = currentGhost.transform.position;
        currentEB.rotation = currentGhost.transform.rotation;
        currentEB.isPlaced = true;

        SpawnRealPlacedBuilding(currentEB);
        // Ghostu yok et ve siradaki binaya gec
        Destroy(currentGhost);
        currentGhost = null;
        currentEB = null;

        NextGhost();
    }

    void SpawnRealPlacedBuilding(EquippedBuilding eb)
    {
        var go = Instantiate(eb.buildingData.prefab, eb.position, eb.rotation);
        var bb = go.GetComponent<BaseBuilding>();
        if (bb != null)
        {
            // Placement sahnesi ? preview true
            bb.Initialize(eb.buildingData, eb.level, preview: true);
        }
    }

    void SpawnOldBuildings()
    {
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
                bb.Initialize(eb.buildingData, eb.level, preview: true);
            }
        }
    }

    Vector3 Snap(Vector3 pos)
    {
        pos.x = Mathf.Round(pos.x / gridSize) * gridSize;
        pos.y = Mathf.Round(pos.y / gridSize) * gridSize;
        return pos;
    }

    bool CanPlaceHere(GameObject ghost)
    {
        // Prefab üzerinde BoxCollider2D varsa onun boyutu ile overlap
        var box = ghost.GetComponentInChildren<BoxCollider2D>();
        if (box)
        {
            Vector2 size = Vector2.Scale(box.size, ghost.transform.lossyScale);
            Vector2 center = (Vector2)ghost.transform.position + box.offset;
            var hit = Physics2D.OverlapBox(center, size * 0.98f, ghost.transform.eulerAngles.z, blockingMask);
            return hit == null && IsInsideMap(ghost.transform.position);
        }
        else
        {
            var hit = Physics2D.OverlapPoint(ghost.transform.position, blockingMask);
            return hit == null && IsInsideMap(ghost.transform.position);
        }
    }

    bool IsInsideMap(Vector3 pos)
    {
        // Harita sýnýrý kontrolünü burada yapabilirsin (tilemap bounds vs.)
        return true;
    }

    void SetGhostTint(bool valid)
    {
        if (!ghostSR) return;
        var c = ghostSR.color;
        c.a = 0.6f;
        ghostSR.color = valid ? new Color(0.6f, 1f, 0.6f, c.a)
                              : new Color(1f, 0.6f, 0.6f, c.a);
    }

    public void FinishAndReturnToGame()
    {
        SceneManager.LoadScene("SampleScene"); // asýl sahnenin adý
    }
}
