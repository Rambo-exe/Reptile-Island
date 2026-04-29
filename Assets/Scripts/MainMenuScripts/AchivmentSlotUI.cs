using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AchivmentSlotUI : MonoBehaviour
{
    public string achievementId;
    public Image backgroundImage;
    public GameObject icon;
    public ItemData itemData;
    public TMP_Text sorutext;
    public GameObject gameobject;

    public Color basecolor;
    public Color LockedColor;

    public string itemNameLocalizationKey;
    public string achivmentLocalizationKey;

    void Start()
    {
        Refresh();
        //gameobject = this.gameObject;
    }

    public void Refresh()
    {
        bool unlocked = ProgressManager.Instance.HasUnlocked(achievementId);
        if (unlocked)
        {
            icon.SetActive(true);
            sorutext.text = "";
            backgroundImage.color = basecolor;
        }
        else
        {
            icon.SetActive(false);
            sorutext.text = "?";
            backgroundImage.color = LockedColor;
        }
    }

    public void OnClick()
    {
        AchivmentDetailUI.Instance.ShowAchievement(this);
    }
}
