using System.Globalization;
using UnityEngine;
using UnityEngine.UI;

public class CoinBalanceDisplay : MonoBehaviour
{
    [SerializeField] private Text coinText;

    private void Awake()
    {
        if (coinText == null)
            coinText = GetComponent<Text>();

        if (coinText == null)
        {
            Debug.LogError("CoinBalanceDisplay requires a UI Text component.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        SaveData saveData = GameDataManager.Instance != null
            ? GameDataManager.Instance.CurrentData
            : null;

        int coins = saveData != null ? saveData.Coins : 0;
        string displayText = coins.ToString("N0", CultureInfo.InvariantCulture);

        if (coinText.text != displayText)
            coinText.text = displayText;
    }
}
