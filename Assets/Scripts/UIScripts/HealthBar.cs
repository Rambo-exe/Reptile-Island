using TMPro;
using UnityEngine;
using UnityEngine.UI;
public class HealthBar : MonoBehaviour
{
    public Image fillImage;
    public TextMeshProUGUI text;
    public void SetHealth(float current, float max)
    {
        float fillAmount = current / max;
        fillImage.fillAmount = fillAmount;
        text.text = $"{current}/{max}";
    }
}
