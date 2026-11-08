using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string shopSceneName = "Shop";

    [Header("Game Select UI")]
    [SerializeField] private CanvasGroup mainUICanvasGroup;
    [SerializeField] private GameObject gameSelectPanel;
    [SerializeField] private GameObject settingsPanel;  

    private void Start()
    {
        // 게임 선택창은 처음에 닫힌 상태
        gameSelectPanel.SetActive(false);

        // 메인 UI 상호작용 활성화
        SetMainUIInteractable(true);
    }

    // 상점 버튼
    public void OnClickShop()
    {
        SceneManager.LoadScene(shopSceneName);
    }

    // 게임 선택 버튼
    public void OnClickGameSelect()
    {
        gameSelectPanel.SetActive(true);

        // 메인 화면 상호작용 차단
        SetMainUIInteractable(false);
    }

    // 게임 선택창 닫기 버튼
    public void OnClickCloseGameSelect()
    {
        gameSelectPanel.SetActive(false);

        // 메인 화면 상호작용 복구
        SetMainUIInteractable(true);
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
    
    // 게임 종료
    public void ExitGame()
    {
        Application.Quit();
    }
    
    // 메인 UI 상호작용 설정
    private void SetMainUIInteractable(bool value)
    {
        mainUICanvasGroup.interactable = value;
        mainUICanvasGroup.blocksRaycasts = value;
    }
}