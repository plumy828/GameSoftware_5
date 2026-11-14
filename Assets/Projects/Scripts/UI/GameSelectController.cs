
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSelectController : MonoBehaviour
{
    [System.Serializable]
    public class MinigameInfo
    {
        public string sceneName;
        public string gameTitle;

        [TextArea(3, 5)]
        public string gameDescription;
    }
    [Header("메인 UI")]
    [SerializeField] private CanvasGroup mainUICanvasGroup;
    
    [Header("게임 선택 UI")]
    [SerializeField] private GameObject gameSelectPanel;
    [SerializeField] private CarouselSnap carouselSnap;

    [Header("게임 설명 UI")]
    [SerializeField] private GameObject gameDescriptionPanel;
    [SerializeField] private Text gameTitleText;
    [SerializeField] private Text gameDescriptionText;

    [Header("미니게임 정보")]
    [SerializeField] private MinigameInfo[] minigames;

    private int selectedGameIndex = -1;

    private void Start()
    {
        if (gameDescriptionPanel != null)
            gameDescriptionPanel.SetActive(false);

        if (gameSelectPanel != null)
            gameSelectPanel.SetActive(false);
    }

    public void OpenGameSelect()
    {
        if (gameSelectPanel == null)
        {
            Debug.LogError("GameSelectPanel이 없습니다.");
            return;
        }
        mainUICanvasGroup.interactable = false;
        mainUICanvasGroup.blocksRaycasts = false;

        gameSelectPanel.SetActive(true);
        gameDescriptionPanel.SetActive(false);

        carouselSnap.ResetToFirst();
    }

    public void CloseGameSelect()
    {
        gameDescriptionPanel.SetActive(false);

        gameSelectPanel.SetActive(false);

        mainUICanvasGroup.interactable = true;
        mainUICanvasGroup.blocksRaycasts = true;
    }    
    public void ShowGameDescription(int gameIndex)
    {
        if (gameIndex < 0 || gameIndex >= minigames.Length)
        {
            Debug.LogError("잘못된 게임 번호입니다.");
            return;
        }

        if (gameDescriptionPanel == null ||
            gameTitleText == null ||
            gameDescriptionText == null)
        {
            Debug.LogError("게임 설명 UI가 연결되지 않았습니다.");
            return;
        }

        selectedGameIndex = gameIndex;

        gameTitleText.text = minigames[gameIndex].gameTitle;
        gameDescriptionText.text =
            minigames[gameIndex].gameDescription;

        gameDescriptionPanel.SetActive(true);
    }

    public void OnClickYes()
    {
        if (selectedGameIndex < 0 ||
            selectedGameIndex >= minigames.Length)
            return;

        string sceneName =
            minigames[selectedGameIndex].sceneName;

        Debug.Log("미니게임 시작: " + sceneName);

        SceneManager.LoadScene(sceneName);
    }

    public void OnClickNo()
    {
        gameDescriptionPanel.SetActive(false);
        selectedGameIndex = -1;
    }
}