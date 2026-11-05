using UnityEngine;

public class GameDataManager : MonoBehaviour
{
    public static GameDataManager Instance { get; private set; }
    public SaveData CurrentData { get; private set; }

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