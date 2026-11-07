using TMPro;
using UnityEngine;

public class CoinBalanceDisplay : MonoBehaviour
{
    [SerializeField] private TMP_Text coinText;

    private void Awake()
    {
        if (coinText == null)
            coinText = GetComponent<TMP_Text>();

        if (coinText == null)
        {
            Debug.LogError("CoinBalanceDisplay requires a TMP text component.", this);
            enabled = false;
        }
    }

    private void Update()
    {
        SaveData saveData = GameDataManager.Instance != null
            ? GameDataManager.Instance.CurrentData
            : null;

        int coins = saveData != null ? saveData.Coins : 0;
        string displayText = $"Coins  {coins}";

        if (coinText.text != displayText)
            coinText.text = displayText;
    }
}
