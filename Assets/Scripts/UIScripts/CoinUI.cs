using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class CoinUI : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public static CoinUI Instance { get; private set; }

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject); // Sahnede birden fazla varsa eskiyi yok et
    }

    public void SetCoins(int coins)
    {
        coinText.text = coins.ToString();
    }
}
