
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class StartMenuController : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Button loadGameButton;
    [SerializeField] private GameObject newGameConfirmPanel;
    [SerializeField] private GameObject settingsPanel;

    [Header("Scene")]
    [SerializeField] private string mainSceneName = "Main";

    [Header("Loading Delay")]
    [SerializeField] private float loadingDelay = 1.5f;

    private void Start()
    {
        // 저장 데이터 존재 여부 확인
        bool hasSave =
            GameDataManager.Instance.HasValidSave(out string error);

        // 저장 데이터가 없으면 Load 버튼 비활성화
        if (loadGameButton != null)
        {
            loadGameButton.interactable = hasSave;
        }

        if (newGameConfirmPanel != null)
        {
            newGameConfirmPanel.SetActive(false);
        }

        Debug.Log(hasSave
            ? "저장된 게임 데이터가 있습니다."
            : "새로운 게임을 시작할 수 있습니다.");
    }

    // New Game 버튼
    public void OnClickNewGame()
    {
        // 기존 데이터가 있다면 덮어쓰기 확인
        if (LocalSaveSystem.HasSaveFile)
        {
            newGameConfirmPanel.SetActive(true);
            return;
        }

        StartNewGame();
    }

    // 새 게임 생성 및 이동
    public void StartNewGame()
    {
        if (!GameDataManager.Instance.CreateNewGame(
            "Player", out string error))
        {
            Debug.LogError(error);
            return;
        }

        StartCoroutine(LoadMainSceneWithDelay());
    }

    // 기존 데이터 불러오기
    public void OnClickLoadGame()
    {
        if (!GameDataManager.Instance.LoadGame(out string error))
        {
            Debug.LogError(error);
            loadGameButton.interactable = false;
            return;
        }

        StartCoroutine(LoadMainSceneWithDelay());
    }

    // 1.5초 대기 후 Main 씬 로드
    private IEnumerator LoadMainSceneWithDelay()
    {
        yield return new WaitForSeconds(loadingDelay);

        SceneManager.LoadScene(mainSceneName);
    }

    // 새 게임 덮어쓰기 확인
    public void OnConfirmNewGame()
    {
        newGameConfirmPanel.SetActive(false);
        StartNewGame();
    }

    // 설정창 열기
    public void OnClickSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(true);
        }
    }

    // 설정창 닫기
    public void OnClickCloseSettings()
    {
        if (settingsPanel != null)
        {
            settingsPanel.SetActive(false);
        }
    }

    // 취소
    public void OnCancelNewGame()
    {
        newGameConfirmPanel.SetActive(false);
    }

    // 게임 종료
    public void ExitGame()
    {
        Application.Quit();
    }
}