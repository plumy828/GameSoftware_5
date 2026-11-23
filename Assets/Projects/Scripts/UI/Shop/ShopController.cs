using UnityEngine;

public class ShopController : MonoBehaviour
{
    public bool PurchaseBuilding(string buildingId, int price)
    {
        // 저장 데이터 확인
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.CurrentData == null)
        {
            Debug.LogError("게임 데이터가 없습니다.");
            return false;
        }

        var data = GameDataManager.Instance.CurrentData;

        // 이미 구매한 시설인지 확인
        if (data.HasBuilding(buildingId))
        {
            Debug.Log("이미 구매한 시설입니다.");
            return false;
        }

        // 코인 차감
        if (!data.TrySpendCoins(price))
        {
            Debug.Log("코인이 부족합니다.");
            return false;
        }

        // 구매한 시설 ID 저장
        data.AddBuilding(buildingId);

        // 로컬 저장
        if (!GameDataManager.Instance.SaveGame(out string error))
        {
            Debug.LogError("구매 정보 저장 실패: " + error);
            return false;
        }

        Debug.Log(buildingId + " 구매 완료!");

        return true;
    }
}