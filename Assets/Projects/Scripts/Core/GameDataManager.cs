using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }
    public SaveData CurrentData { get; private set; }
#if UNITY_EDITOR
    [Header("에디터 단독 씬 테스트")]
    [SerializeField] private bool autoLoadSaveForDebug = false;
#endif

    private void Awake()
    {
        // 중복 생성 방지
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        // Scene이 변경되어도 유지
        DontDestroyOnLoad(gameObject);
        Debug.Log("GameDataManager 초기화");
#if UNITY_EDITOR
        if (autoLoadSaveForDebug && CurrentData == null)
        {
            if (LoadGame(out string error))
                Debug.Log("[디버그] 저장 데이터를 불러왔습니다.");
            else
                Debug.LogError("저장 데이터 불러오기 실패: " + error);
        }
#endif
    }
    
    // 저장 데이터 유효성 검사
    public bool HasValidSave(out string error)
    {
        SaveData tempData;
        return LocalSaveSystem.TryLoad(out tempData, out error);
    }
    
    // 새 게임 생성
    public bool CreateNewGame(
        string playerName,
        out string error)
    {
        CurrentData = SaveData.CreateNew(playerName);
        bool success = LocalSaveSystem.Save(CurrentData, out error);

        if (!success)
        {
            CurrentData = null;
            return false;
        }
        Debug.Log("새로운 게임 생성 완료");
        return true;
    }
    
    // 기존 게임 불러오기
    public bool LoadGame(out string error)
    {
        if (!LocalSaveSystem.TryLoad(
            out SaveData loadedData,
            out error))
        {
            return false;
        }
        CurrentData = loadedData;
        Debug.Log("기존 게임 불러오기 완료");
        return true;
    }
    
    // 현재 게임 저장
    public bool SaveGame(out string error)
    {
        if (CurrentData == null)
        {
            error = "현재 게임 데이터가 없습니다.";
            return false;
        }
        return LocalSaveSystem.Save(CurrentData, out error);
    }

    public BuildingPurchaseResult TryPurchaseBuilding(
        string buildingId,
        int price,
        out string error)
    {
        error = null;

        if (CurrentData == null)
        {
            error = "현재 게임 데이터가 없습니다.";
            return BuildingPurchaseResult.NoSaveData;
        }

        if (string.IsNullOrWhiteSpace(buildingId) || price <= 0)
        {
            error = "상품 정보가 올바르지 않습니다.";
            return BuildingPurchaseResult.InvalidProduct;
        }

        if (CurrentData.HasBuilding(buildingId))
        {
            error = "이미 보유한 건물입니다.";
            return BuildingPurchaseResult.AlreadyOwned;
        }

        if (CurrentData.Coins < price)
        {
            error = "보유 코인이 부족합니다.";
            return BuildingPurchaseResult.InsufficientCoins;
        }

        if (!CurrentData.TrySpendCoins(price))
        {
            error = "코인 차감에 실패했습니다.";
            return BuildingPurchaseResult.SaveFailed;
        }

        if (!CurrentData.AddBuilding(buildingId))
        {
            CurrentData.AddCoins(price);
            error = "건물 보유 정보 등록에 실패했습니다.";
            return BuildingPurchaseResult.InvalidProduct;
        }

        if (SaveGame(out error))
            return BuildingPurchaseResult.Success;

        string saveError = error;
        CurrentData.RemoveBuilding(buildingId);
        CurrentData.AddCoins(price);

        if (!SaveGame(out string rollbackError))
        {
            error = saveError + " 구매 취소 상태 저장에도 실패했습니다: " + rollbackError;
            Debug.LogError(error, this);
        }
        else
        {
            error = "구매 정보를 저장하지 못해 구매를 취소했습니다: " + saveError;
        }

        return BuildingPurchaseResult.SaveFailed;
    }
    
    // 모바일 앱이 백그라운드로 이동할 때 저장
    private void OnApplicationPause(bool pauseStatus)
    {
        if (pauseStatus && CurrentData != null)
        {
            SaveGame(out string error);

            if (!string.IsNullOrEmpty(error))
                Debug.LogError(error);
        }
    }
    
    // 게임 종료 시 저장
    private void OnApplicationQuit()
    {
        if (CurrentData != null)
        {
            SaveGame(out string error);
        }
    }
}