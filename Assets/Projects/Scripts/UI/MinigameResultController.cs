using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MinigameResultController : MonoBehaviour
{
    [Header("게임 정보")]
    [SerializeField] private int gameId = 1;
    [SerializeField] private int pointsPerGold = 10;
    
    [Header("설정 UI")]
    [SerializeField] private GameObject settingsPanel;

    [Header("결과 UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text bestScoreText;
    [SerializeField] private Text goldText;

    private static bool IsPaused { get; set; }
    private bool resultProcessed;

    private void Start()
    {
        IsPaused = false;
        resultPanel.SetActive(false);
        settingsPanel.SetActive(false);
    }
    
    // 설정창 열기
    public void OnClickSettings()
    {
        if (IsPaused || resultProcessed)
            return;

        settingsPanel.SetActive(true);

        IsPaused = true;
        Time.timeScale = 0f;
        AudioListener.pause = true;
    }

    // 설정창 닫기
    public void OnClickCloseSettings()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        settingsPanel.SetActive(false);
    }
    
    // 메인화면 돌아가기
    public void OnClickExit()
    {
        // 게임 시간 및 음악 복구
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // 결과 저장 없이 씬 이동
        SceneManager.LoadScene("Main");
    }
    
    private void OnDestroy()
    {
        if (IsPaused)
        {
            IsPaused = false;
            Time.timeScale = 1f;
            AudioListener.pause = false;
        }
    }

    public void ShowResult(int finalScore)
    {
        if (resultProcessed)
            return;

        var manager = GameDataManager.Instance;
        var data = manager.CurrentData;

        finalScore = Mathf.Max(0, finalScore);

        int previousCoins = data.Coins;
        int previousBest = data.GetBestScore(gameId);

        int earnedGold = finalScore / Mathf.Max(1, pointsPerGold);

        int newBest = Mathf.Max(previousBest, finalScore);

        scoreText.text = finalScore.ToString("N0");
        bestScoreText.text = newBest.ToString("N0");
        goldText.text = "+" + earnedGold.ToString("N0");

        data.UpdateBestScore(gameId, finalScore);
        data.AddCoins(earnedGold);

        if (!manager.SaveGame(out string error))
        {
            Debug.LogError("게임 결과 저장 실패: " + error);
            return;
        }

        resultProcessed = true;

        GoldRewardTransfer.SetReward(previousCoins, data.Coins);

        resultPanel.SetActive(true);
    }
    
    public void OnClickOK()
    {
        SceneManager.LoadScene("Main");
    }
}