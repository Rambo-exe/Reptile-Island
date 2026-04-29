using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class BuildingHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    public EquippedBuilding equipped;
    public bool followMouse = false;
    Coroutine showCo;
    public bool isJeton;


    public void Start()
    {
        // Sahne adýna göre isJeton kontrolü
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "JetonScene") // jeton sahnenin adýný buraya yaz
            isJeton = true;
        else if (sceneName == "UpgradeMenu") // shop sahnesinin adýný buraya yaz
            isJeton = false;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (!isJeton)
        {
            BuildingTooltipManager.Instance.SetOverButton(true);
            if (showCo != null) StopCoroutine(showCo);
            showCo = StartCoroutine(ShowDelayed(e.position));
        }
        else
        {
            BuildingTooltipJeton.Instance.SetOverButton(true);
            if (showCo != null) StopCoroutine(showCo);
            showCo = StartCoroutine(ShowDelayed(e.position));
        }
        
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (!isJeton)
            BuildingTooltipManager.Instance.SetOverButton(false);
        else
            BuildingTooltipJeton.Instance.SetOverButton(false);
    }

    public void OnPointerMove(PointerEventData e)
    {
        if (!isJeton)
        {
            if (followMouse) BuildingTooltipManager.Instance.Follow(e.position);
        }
        else
        {
            if (followMouse) BuildingTooltipJeton.Instance.Follow(e.position);
        }
            

    }

    IEnumerator ShowDelayed(Vector2 pos)
    {
        if (!isJeton)
        {
            yield return new WaitForSeconds(BuildingTooltipManager.Instance.showDelay);
            BuildingTooltipManager.Instance.ShowAnchored(equipped, transform as RectTransform);
        }
        else
        {
            yield return new WaitForSeconds(BuildingTooltipJeton.Instance.showDelay);
            BuildingTooltipJeton.Instance.ShowAnchored(equipped, transform as RectTransform);
        }
    }
}
