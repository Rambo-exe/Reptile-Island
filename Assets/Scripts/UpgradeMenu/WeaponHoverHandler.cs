using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

public class WeaponHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    public EquippedWeapon equipped;
    public bool followMouse = false;
    Coroutine showCo;
    public bool isJeton;

    public void Start()
    {
        // Sahne adýna göre isJeton kontrolü
        string sceneName = SceneManager.GetActiveScene().name;

        if (sceneName == "JetonScene") // jeton sahnenin adýný buraya yaz
            isJeton = true;
        else if (sceneName == "UpgradeMenu" || sceneName == "SampleScene") // shop sahnesinin adýný buraya yaz
            isJeton = false;
    }

    public void OnPointerEnter(PointerEventData e)
    {
        if (!isJeton)
        {
            WeaponToolTipManager.Instance.SetOverButton(true);
            if (showCo != null) StopCoroutine(showCo);
            showCo = StartCoroutine(ShowDelayed(e.position));
        }
        else
        {
            WeaponTooltipJeton.Instance.SetOverButton(true);
            if (showCo != null) StopCoroutine(showCo);
            showCo = StartCoroutine(ShowDelayed(e.position));
        }
        
    }

    public void OnPointerExit(PointerEventData e)
    {
        if (!isJeton)
            WeaponToolTipManager.Instance.SetOverButton(false);
        else
            WeaponTooltipJeton.Instance.SetOverButton(false);
    }

    public void OnPointerMove(PointerEventData e)
    {
        if (!isJeton)
        {
            if (followMouse) WeaponToolTipManager.Instance.Follow(e.position);
        }
        else
        {
            if (followMouse) WeaponTooltipJeton.Instance.Follow(e.position);
        }
    }

    IEnumerator ShowDelayed(Vector2 pos)
    {
        if (!isJeton)
        {
            yield return new WaitForSeconds(WeaponToolTipManager.Instance.showDelay);
            WeaponToolTipManager.Instance.ShowAnchored(equipped, transform as RectTransform);
        }
        else
        {
            yield return new WaitForSeconds(WeaponTooltipJeton.Instance.showDelay);
            WeaponTooltipJeton.Instance.ShowAnchored(equipped, transform as RectTransform);
        }
    }
}
