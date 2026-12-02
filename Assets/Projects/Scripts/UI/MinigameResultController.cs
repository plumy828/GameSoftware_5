
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class MinigameResultController : MonoBehaviour
{
    [Header("게임 정보")]
    [SerializeField] private int gameId = 1;
    [SerializeField] private int pointsPerGold = 10;

    [Header("음악")]
    [SerializeField] private AudioSource BackgroundMusic;
    [SerializeField] private AudioSource ResultMusic;

    [Header("설정 UI")]
    [SerializeField] private GameObject settingsPanel;

    [Header("결과 UI")]
    [SerializeField] private GameObject resultPanel;
    [SerializeField] private Text scoreText;
    [SerializeField] private Text bestScoreText;
    [SerializeField] private Text goldText;

    [Header("콤보 UI")]
    [SerializeField] private GameObject comboGroup;
    [SerializeField] private Text bestComboText;

    private static bool IsPaused { get; set; }
    private bool resultProcessed;

    private void Start()
    {
        IsPaused = false;
        resultPanel.SetActive(false);
        settingsPanel.SetActive(false);
        BindOkButton();
    }

    private void BindOkButton()
    {
        if (resultPanel == null)
            return;

        Button okButton = resultPanel
            .GetComponentsInChildren<Button>(true)
            .FirstOrDefault(button =>
                button.name == "Button_OK");

        if (okButton == null)
        {
            Debug.LogError("결과창에서 Button_OK를 찾지 못했습니다.", this);
            return;
        }

        okButton.onClick.RemoveListener(OnClickOK);
        okButton.onClick.AddListener(OnClickOK);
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
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // 결과 음악 정지
        if (ResultMusic != null)
            ResultMusic.Stop();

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

    public void ShowResult(int finalScore, int maxCombo = -1)
    {
        if (resultProcessed)
            return;

        var manager = GameDataManager.Instance;
        if (manager == null)
        {
            manager = FindAnyObjectByType<GameDataManager>();
            if (manager == null)
            {
                manager = new GameObject("GameDataManager")
                    .AddComponent<GameDataManager>();
            }
        }

        if (manager.CurrentData == null)
        {
            if (!manager.CreateNewGame("Player", out string createError))
            {
                Debug.LogError("게임 결과를 저장할 데이터를 생성하지 못했습니다: " + createError, this);
                return;
            }
        }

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

        // 리듬게임 전용 콤보 처리
        if (gameId == 2)
        {
            int previousBestCombo = data.GetBestCombo(gameId);
            bool isNewBestCombo = maxCombo > previousBestCombo;

            comboGroup.SetActive(isNewBestCombo);

            if (isNewBestCombo)
            {
                bestComboText.text = maxCombo.ToString("N0");
                data.UpdateBestCombo(gameId, maxCombo);
            }
        }

        if (!manager.SaveGame(out string error))
        {
            Debug.LogError("게임 결과 저장 실패: " + error);
            return;
        }

        resultProcessed = true;

        GoldRewardTransfer.SetReward(previousCoins, data.Coins);

        // 게임 배경 음악 정지
        if (BackgroundMusic != null)
            BackgroundMusic.Stop();

        // 결과 음악 재생
        if (ResultMusic != null)
            ResultMusic.Play();

        // 결과 화면 표시
        resultPanel.SetActive(true);
    }

    public void OnClickOK()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        AudioListener.pause = false;

        // 결과 음악 정지
        if (ResultMusic != null)
            ResultMusic.Stop();

        SceneManager.LoadScene("Main");
    }
}