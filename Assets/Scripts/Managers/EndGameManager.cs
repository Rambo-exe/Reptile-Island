using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Localization.Settings;
using UnityEngine.UI;

public class EndGameManager : MonoBehaviour
{
    public static EndGameManager Instance;

    [Header("UI Elements")]
    public GameObject endGamePanel;
    public TextMeshProUGUI descriptionText;
    public Image characterImage;
    public Color greencolor = Color.green;
    public Color redcolor = Color.red;
    //public CharacterData character;

    [Header("Stats")]
    public TMP_Text powerVal;
    public TMP_Text rangeVal;
    public TMP_Text attackspeedVal;
    public TMP_Text criticVal;
    public TMP_Text engineVal;
    public TMP_Text speedVal;
    public TMP_Text explosionVal;
    public TMP_Text armorVal;
    public TMP_Text healthVal;
    public TMP_Text auraVal;
    public TMP_Text dodgeVal;
    public TMP_Text basehpVal;
    public TMP_Text hpregenVal;
    public TMP_Text luckVal;
    public TMP_Text fireVal;
    public TMP_Text waterVal;
    public TMP_Text earthVal;
    public TMP_Text woodVal;
    public TMP_Text electricVal;

    private int finalDay, finalLevel;
    private CharacterData characterData;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    void Start()
    {
        finalDay = GameManager.Instance.finalDay;
        finalLevel = GameManager.Instance.finalLevel;
        characterData = GameManager.Instance.selectedCharacter;
        SetEndGamePanel(finalDay, finalLevel, characterData);
    }

    public void ExitGame()
    {
        GameManager.Instance.ExitGame();
    }
    public void SetEndGamePanel(int day, int level, CharacterData character)
    {
        //endGamePanel.SetActive(true);
        characterImage.sprite = character.characterIcon;

        StringBuilder sb = new StringBuilder();

        string LevelStr = LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            "level"
            );

        string DayStr = LocalizationSettings.StringDatabase.GetLocalizedString(
            "StringTable",
            "dayssurvived"
            );

        string dayTxt = DayStr + ": " + day;
        string levelTxt = LevelStr + ": " + level;

        sb.Append(dayTxt);
        sb.Append("\n");
        sb.Append(levelTxt);

        descriptionText.text = sb.ToString();

        DisplayStats();
    }


    public void DisplayStats()
    {
        var stats = PlayerStats.Instance;

        if (stats.damage < 0)
        {
            powerVal.color = redcolor;
            powerVal.text = stats.damage.ToString();
        }
        else if (stats.damage > 0)
        {
            powerVal.color = greencolor;
            powerVal.text = stats.damage.ToString();
        }
        else if (stats.damage == 0)
        {
            powerVal.color = Color.white;
            powerVal.text = stats.damage.ToString();
        }

        if (stats.range < 0)
        {
            rangeVal.color = redcolor;
            rangeVal.text = stats.range.ToString();
        }
        else if (stats.range > 0)
        {
            rangeVal.color = greencolor;
            rangeVal.text = stats.range.ToString();
        }
        else if (stats.range == 0)
        {
            rangeVal.color = Color.white;
            rangeVal.text = stats.range.ToString();
        }

        if (stats.attackSpeed < 0)
        {
            attackspeedVal.color = redcolor;
            attackspeedVal.text = stats.attackSpeed.ToString();
        }
        else if (stats.attackSpeed > 0)
        {
            attackspeedVal.color = greencolor;
            attackspeedVal.text = stats.attackSpeed.ToString();
        }
        else if (stats.attackSpeed == 0)
        {
            attackspeedVal.color = Color.white;
            attackspeedVal.text = stats.attackSpeed.ToString();
        }

        if (stats.critChance < 0)
        {
            criticVal.color = redcolor;
            criticVal.text = stats.critChance.ToString();
        }
        else if (stats.critChance > 0)
        {
            criticVal.color = greencolor;
            criticVal.text = stats.critChance.ToString();
        }
        else if (stats.critChance == 0)
        {
            criticVal.color = Color.white;
            criticVal.text = stats.critChance.ToString();
        }

        if (stats.engine < 0)
        {
            engineVal.color = redcolor;
            engineVal.text = stats.engine.ToString();
        }
        else if (stats.engine > 0)
        {
            engineVal.color = greencolor;
            engineVal.text = stats.engine.ToString();
        }
        else if (stats.engine == 0)
        {
            engineVal.color = Color.white;
            engineVal.text = stats.engine.ToString();
        }

        if (stats.moveSpeed < 0)
        {
            speedVal.color = redcolor;
            speedVal.text = stats.moveSpeed.ToString();
        }
        else if (stats.moveSpeed > 0)
        {
            speedVal.color = greencolor;
            speedVal.text = stats.moveSpeed.ToString();
        }
        else if (stats.moveSpeed == 0)
        {
            speedVal.color = Color.white;
            speedVal.text = stats.moveSpeed.ToString();
        }

        if (stats.explosion < 0)
        {
            explosionVal.color = redcolor;
            explosionVal.text = stats.explosion.ToString();
        }
        else if (stats.explosion > 0)
        {
            explosionVal.color = greencolor;
            explosionVal.text = stats.explosion.ToString();
        }
        else if (stats.explosion == 0)
        {
            explosionVal.color = Color.white;
            explosionVal.text = stats.explosion.ToString();
        }

        if (stats.maxHealth < 0)
        {
            healthVal.color = redcolor;
            healthVal.text = stats.maxHealth.ToString();
        }
        else if (stats.maxHealth > 0)
        {
            healthVal.color = greencolor;
            healthVal.text = stats.maxHealth.ToString();
        }
        else if (stats.maxHealth == 0)
        {
            healthVal.color = Color.white;
            healthVal.text = stats.maxHealth.ToString();
        }

        if (stats.aura < 0)
        {
            auraVal.color = redcolor;
            auraVal.text = stats.aura.ToString();
        }
        else if (stats.aura > 0)
        {
            auraVal.color = greencolor;
            auraVal.text = stats.aura.ToString();
        }
        else if (stats.aura == 0)
        {
            auraVal.color = Color.white;
            auraVal.text = stats.aura.ToString();
        }

        if (stats.dodge < 0)
        {
            dodgeVal.color = redcolor;
            dodgeVal.text = stats.dodge.ToString();
        }
        else if (stats.dodge > 0)
        {
            dodgeVal.color = greencolor;
            dodgeVal.text = stats.dodge.ToString();
        }
        else if (stats.dodge == 0)
        {
            dodgeVal.color = Color.white;
            dodgeVal.text = stats.dodge.ToString();
        }

        if (stats.armor < 0)
        {
            armorVal.color = redcolor;
            armorVal.text = stats.armor.ToString();
        }
        else if (stats.armor > 0)
        {
            armorVal.color = greencolor;
            armorVal.text = stats.armor.ToString();
        }
        else if (stats.armor == 0)
        {
            armorVal.color = Color.white;
            armorVal.text = stats.armor.ToString();
        }

        if (stats.recovery < 0)
        {
            hpregenVal.color = redcolor;
            hpregenVal.text = stats.recovery.ToString();
        }
        else if (stats.recovery > 0)
        {
            hpregenVal.color = greencolor;
            hpregenVal.text = stats.recovery.ToString();
        }
        else if (stats.recovery == 0)
        {
            hpregenVal.color = Color.white;
            hpregenVal.text = stats.recovery.ToString();
        }

        if (stats.chance < 0)
        {
            luckVal.color = redcolor;
            luckVal.text = stats.chance.ToString();
        }
        else if (stats.chance > 0)
        {
            luckVal.color = greencolor;
            luckVal.text = stats.chance.ToString();
        }
        else if (stats.chance == 0)
        {
            luckVal.color = Color.white;
            luckVal.text = stats.chance.ToString();
        }

        if (stats.baseHP == 0)
        {
            basehpVal.color = Color.white;
            basehpVal.text = stats.baseHP.ToString();
        }
        else if (stats.baseHP > 0)
        {
            basehpVal.color = greencolor;
            basehpVal.text = stats.baseHP.ToString();
        }
        else if (stats.baseHP < 0)
        {
            basehpVal.color = redcolor;
            basehpVal.text = stats.baseHP.ToString();
        }

        if (stats.fire < 0)
        {
            fireVal.color = redcolor;
            fireVal.text = stats.fire.ToString();
        }
        else if (stats.fire > 0)
        {
            fireVal.color = greencolor;
            fireVal.text = stats.fire.ToString();
        }
        else if (stats.fire == 0)
        {
            fireVal.color = Color.white;
            fireVal.text = stats.fire.ToString();
        }

        if (stats.water < 0)
        {
            waterVal.color = redcolor;
            waterVal.text = stats.water.ToString();
        }
        else if (stats.water > 0)
        {
            waterVal.color = greencolor;
            waterVal.text = stats.water.ToString();
        }
        else if (stats.water == 0)
        {
            waterVal.color = Color.white;
            waterVal.text = stats.water.ToString();
        }

        if (stats.earth < 0)
        {
            earthVal.color = redcolor;
            earthVal.text = stats.earth.ToString();
        }
        else if (stats.earth > 0)
        {
            earthVal.color = greencolor;
            earthVal.text = stats.earth.ToString();
        }
        else if (stats.earth == 0)
        {
            earthVal.color = Color.white;
            earthVal.text = stats.earth.ToString();
        }

        if (stats.wood < 0)
        {
            woodVal.color = redcolor;
            woodVal.text = stats.wood.ToString();
        }
        else if (stats.wood > 0)
        {
            woodVal.color = greencolor;
            woodVal.text = stats.wood.ToString();
        }
        else if (stats.wood == 0)
        {
            woodVal.color = Color.white;
            woodVal.text = stats.wood.ToString();
        }

        if (stats.electric < 0)
        {
            electricVal.color = redcolor;
            electricVal.text = stats.electric.ToString();
        }
        else if (stats.electric > 0)
        {
            electricVal.color = greencolor;
            electricVal.text = stats.electric.ToString();
        }
        else if (stats.electric == 0)
        {
            electricVal.color = Color.white;
            electricVal.text = stats.electric.ToString();
        }
    }

}
