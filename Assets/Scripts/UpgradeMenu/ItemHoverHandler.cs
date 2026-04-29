using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class ItemHoverHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerMoveHandler
{
    public EquippedItems equipped;
    public bool followMouse = false;
    Coroutine showCo;

    public void OnPointerEnter(PointerEventData e)
    {
       ItemTooltipManager.Instance.SetOverButton(true);
        if (showCo != null) StopCoroutine(showCo);
        showCo = StartCoroutine(ShowDelayed(e.position));
    }

    public void OnPointerExit(PointerEventData e)
    {
        ItemTooltipManager.Instance.SetOverButton(false);
    }

    public void OnPointerMove(PointerEventData e)
    {
        if (followMouse) ItemTooltipManager.Instance.Follow(e.position);
    }

    IEnumerator ShowDelayed(Vector2 pos)
    {
        yield return new WaitForSeconds(ItemTooltipManager.Instance.showDelay);
        ItemTooltipManager.Instance.ShowAnchored(equipped, transform as RectTransform);
    }
}
