using UnityEngine;
using UnityEngine.UI;

public class ShopBuildingPurchaseButton : MonoBehaviour
{
    [SerializeField] private string buildingId;
    [SerializeField] private int price;
    [SerializeField] private Button purchaseButton;
    [SerializeField] private Text statusText;

    private void Awake()
    {
        if (purchaseButton == null)
            purchaseButton = GetComponent<Button>();

        if (purchaseButton == null)
        {
            Debug.LogError("ShopBuildingPurchaseButton requires a Button component.", this);
            enabled = false;
        }
    }

    private void OnEnable()
    {
        RefreshOwnedState();
    }

    public void OnClickPurchase()
    {
        if (GameDataManager.Instance == null)
        {
            ShowStatus("게임 데이터가 준비되지 않았습니다.");
            return;
        }

        BuildingPurchaseResult result =
            GameDataManager.Instance.TryPurchaseBuilding(buildingId, price, out string error);

        switch (result)
        {
            case BuildingPurchaseResult.Success:
                ShowStatus("구매 완료");
                purchaseButton.interactable = false;
                break;
            case BuildingPurchaseResult.AlreadyOwned:
                ShowStatus(error);
                purchaseButton.interactable = false;
                break;
            default:
                ShowStatus(error);
                break;
        }
    }

    private void RefreshOwnedState()
    {
        if (purchaseButton == null || GameDataManager.Instance == null ||
            GameDataManager.Instance.CurrentData == null)
            return;

        if (GameDataManager.Instance.CurrentData.HasBuilding(buildingId))
        {
            purchaseButton.interactable = false;
            ShowStatus("보유 중");
        }
    }

    private void ShowStatus(string message)
    {
        if (statusText != null)
            statusText.text = message;
    }
}
