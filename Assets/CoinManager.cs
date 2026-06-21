using TMPro;
using UnityEngine;

public class CoinManager : MonoBehaviour
{
    public static CoinManager Instance;

    private TMP_Text coinText;
    private int coinCount = 0;

    private void Awake()
    {
        Instance = this;
        coinText = GetComponent<TMP_Text>();

        UpdateUI();
    }

    public void AddCoin(int amount)
    {
        coinCount += amount;
        UpdateUI();
    }

    private void UpdateUI()
    {
        coinText.text = "Coins: " + coinCount;
    }
}