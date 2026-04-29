using UnityEngine;
using UnityEngine.EventSystems;

public class TooltipPanelHoverCatcher : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public void OnPointerEnter(PointerEventData e)
    {
        WeaponToolTipManager.Instance.SetOverPanel(true);
        BuildingTooltipManager.Instance.SetOverPanel(true);
        ItemTooltipManager.Instance.SetOverPanel(true);
    }

    public void OnPointerExit(PointerEventData e)
    {
        WeaponToolTipManager.Instance.SetOverPanel(false);
        BuildingTooltipManager.Instance.SetOverPanel(false);
        ItemTooltipManager.Instance.SetOverPanel(false);
    }
}
