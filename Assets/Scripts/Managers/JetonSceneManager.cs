using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using UnityEngine.UI;
using NUnit.Framework;
using Unity.VisualScripting.Antlr3.Runtime;
using Unity.VisualScripting;
using UnityEngine.SceneManagement;

public class JetonSceneManager : MonoBehaviour
{
    public static JetonSceneManager Instance { get; private set; }

    public GameObject tokenEv;
    public GameObject tokenSilah;
    public GameObject token;

    public Transform Container;

    System.Random rnd = new System.Random();
    public int tokensCount;
    //public GameObject[] buttons;
    public List<GameObject> buttons = new List<GameObject>();


    public void Start()
    {
        ChooseTokens();
        ShowButtons();
        PlayerStats.Instance.pendingTokens = 0;
    }

    private void Awake()
    {
        Instance = this;
    }

    public bool HasWeaponToken()
    {
        return buttons.Contains(tokenSilah) || buttons.Contains(token);
    }

    public bool HasBuildingToken()
    {
        return buttons.Contains(tokenEv) || buttons.Contains(token);
    }

    public void DeleteWeaponToken()
    {
        if (buttons.Contains(tokenSilah)) buttons.Remove(tokenSilah);
        else if (buttons.Contains(token)) buttons.Remove(token);

        if (buttons.Count == 0)
            SceneManager.LoadScene("UpgradeMenu");
        else
            ShowButtons();
    }

    public void DeleteBuildingToken()
    {
        if (buttons.Contains(tokenEv)) buttons.Remove(tokenEv);
        else if (buttons.Contains(token)) buttons.Remove(token);

        if (buttons.Count == 0)
            SceneManager.LoadScene("UpgradeMenu");
        else
            ShowButtons();
    }

    public void ChooseTokens()
    {
        buttons.Clear();
        while (tokensCount < PlayerStats.Instance.pendingTokens)
        {
            int a = rnd.Next(0,100);
            if (a <= 40 && PlayerStats.Instance.equippedBuildings.Count > 0)
            {
                buttons.Add(tokenEv); 
            }
            else if (a <= 80)
            {
                buttons.Add(tokenSilah);
            }
            else if (a > 80)
            {
                buttons.Add(token);       
            }
            tokensCount++;
        }
    }

    public void ShowButtons()
    {
        foreach (Transform child in Container)
        {
            Destroy(child.gameObject);
        }

        foreach(GameObject button in buttons)
        {
            GameObject instance = Instantiate(button, Container);
        }
    }
}
