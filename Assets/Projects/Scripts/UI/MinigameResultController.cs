using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MinigameResultController : MonoBehaviour
{
    [Header("게임 정보")]
    [SerializeField] private int gameId = 1;
    [SerializeField] private int pointsPerGold = 10;

    [Header("결과 UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text bestScoreText;
    [SerializeField] private Text goldText;

    private bool resultProcessed;

    private void Start()
    {
        resultPanel.SetActive(false);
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

    public void OnClickConfirm()
    {
        if (!resultProcessed)
            return;

        SceneManager.LoadScene("Main");
    }
    
    public void OnClickOK()
    {
        SceneManager.LoadScene("Main");
    }
}