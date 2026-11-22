    
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameSelectController : MonoBehaviour
{
    [System.Serializable]
    public class MinigameInfo
    {
        public string gameId;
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
    
    [Header("게임별 스토리 창")]
    [SerializeField] private GameObject[] storyPanels;

    [Header("미니게임 정보")]
    [SerializeField] private MinigameInfo[] minigames;

    private int selectedGameIndex = -1;

    private void Start()
    {
        gameSelectPanel.SetActive(false);
        gameDescriptionPanel.SetActive(false);

        foreach (GameObject panel in storyPanels)
            panel.SetActive(false);
    }

    public void OpenGameSelect()
    {
        mainUICanvasGroup.interactable = false;
        mainUICanvasGroup.blocksRaycasts = false;

        gameSelectPanel.SetActive(true);
        gameDescriptionPanel.SetActive(false);

        carouselSnap.ResetToFirst();
    }

    public void CloseGameSelect()
    {
        gameDescriptionPanel.SetActive(false);

        foreach (GameObject panel in storyPanels)
            panel.SetActive(false);

        gameSelectPanel.SetActive(false);

        mainUICanvasGroup.interactable = true;
        mainUICanvasGroup.blocksRaycasts = true;

        selectedGameIndex = -1;
    }    
    public void ShowGameDescription(int gameIndex)
    {
        if (gameIndex < 0 || gameIndex >= minigames.Length)
            return;

        selectedGameIndex = gameIndex;

        gameTitleText.text =
            minigames[gameIndex].gameTitle;

        gameDescriptionText.text =
            minigames[gameIndex].gameDescription;

        gameDescriptionPanel.SetActive(true);
    }

    public void OnClickYes()
    {
        if (selectedGameIndex < 0 ||
            selectedGameIndex >= minigames.Length)
            return;

        var manager = GameDataManager.Instance;

        if (manager == null || manager.CurrentData == null)
        {
            Debug.LogError("게임 데이터가 없습니다.");
            return;
        }

        string gameId =
            minigames[selectedGameIndex].gameId;

        if (manager.CurrentData.HasSeenMinigameStory(gameId))
        {
            // 이미 본 스토리는 생략
            LoadSelectedGame();
        }
        else
        {
            // 최초 플레이라면 스토리 표시
            if (selectedGameIndex >= storyPanels.Length ||
                storyPanels[selectedGameIndex] == null)
                return;
            
            gameDescriptionPanel.SetActive(false);
            storyPanels[selectedGameIndex].SetActive(true);
        }
    }

    public void OnClickNo()
    {
        gameDescriptionPanel.SetActive(false);
        selectedGameIndex = -1;
    }
    
    // 스토리 마지막 버튼에서 호출
    public void OnClickStoryStart()
    {
        if (selectedGameIndex < 0 ||
            selectedGameIndex >= minigames.Length)
            return;

        var manager = GameDataManager.Instance;

        if (manager == null || manager.CurrentData == null)
        {
            Debug.LogError("게임 데이터가 없습니다.");
            return;
        }

        string gameId =
            minigames[selectedGameIndex].gameId;

        if (!manager.CurrentData.HasSeenMinigameStory(gameId))
        {
            manager.CurrentData.MarkMinigameStorySeen(gameId);
        }

        LoadSelectedGame();
    }
    
    private void LoadSelectedGame()
    {
        string sceneName =
            minigames[selectedGameIndex].sceneName;

        SceneManager.LoadScene(sceneName);
    }
}