using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BuildingEntry
{
    public string buildingId;
    public GameObject buildingObject;
}
public class BuildingController : MonoBehaviour
{
    [Header("건물 목록")]
    [SerializeField] private List<BuildingEntry> buildings =
        new List<BuildingEntry>();

    private void Start()
    {
        RefreshBuildings();
    }

    // 저장된 구매 정보에 따라 건물 표시
    public void RefreshBuildings()
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.CurrentData == null)
        {
            Debug.LogError("게임 데이터가 없습니다.");
            return;
        }

        var data = GameDataManager.Instance.CurrentData;

        foreach (BuildingEntry building in buildings)
        {
            if (building.buildingObject == null)
            {
                Debug.LogError(
                    building.buildingId + " 오브젝트가 연결되지 않았습니다."
                );
                continue;
            }

            bool isPurchased = data.HasBuilding(building.buildingId);
            building.buildingObject.SetActive(isPurchased);
            Debug.Log(
                building.buildingId + " 활성화 상태: " + isPurchased
            );
        }
    }

    // 건물 구매 및 소유 상태 변경
    public void SetBuildingOwned(string buildingId, bool isOwned)
    {
        if (GameDataManager.Instance == null ||
            GameDataManager.Instance.CurrentData == null)
        {
            Debug.LogError("게임 데이터가 없습니다.");
            return;
        }

        var data = GameDataManager.Instance.CurrentData;
        bool changed = false;

        if (isOwned)
        {
            changed = data.AddBuilding(buildingId);
        }

        if (!changed)
        {
            Debug.Log("건물 상태 변경 없음: " + buildingId);
            RefreshBuildings();
            return;
        }

        // 변경된 데이터 저장
        if (!GameDataManager.Instance.SaveGame(out string error))
        {
            Debug.LogError("건물 정보 저장 실패: " + error);
            RefreshBuildings();
            return;
        }

        RefreshBuildings();

        Debug.Log(
            buildingId + " 구매 완료"
        );
    }
  
    // 디버깅용 함수
#if UNITY_EDITOR
    private void Update()
    {
        // 숫자키 1: 풍선가판대 구매
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            SetBuildingOwned("balloon", true);
        }
        // 숫자키 2: 회전목마 구매
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SetBuildingOwned("merry", true);
        }
        // 숫자키 3: 팝콘카트 구매
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SetBuildingOwned("popcorn", true);
        }
        // 숫자키 4: 사탕가게 구매
        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SetBuildingOwned("sweet", true);
        }
        // 숫자키 5: 타로가게 구매
        if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SetBuildingOwned("taro", true);
        }
        // 숫자키 6: 티켓판매소 구매
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            SetBuildingOwned("ticket", true);
        }
        // 숫자키 7: 카펫 구매
        if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            SetBuildingOwned("carpet", true);
        }
    }
}
#endif