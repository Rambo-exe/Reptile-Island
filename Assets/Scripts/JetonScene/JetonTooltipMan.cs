using UnityEngine;
using UnityEngine.EventSystems;

public class JetonTooltipMan : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData e)
    {
        WeaponTooltipJeton.Instance.SetOverPanel(true);
        BuildingTooltipJeton.Instance.SetOverPanel(true);
    }

    public void OnPointerExit(PointerEventData e)
    {
        WeaponTooltipJeton.Instance.SetOverPanel(false);
        BuildingTooltipJeton.Instance.SetOverPanel(false);
    }
}
