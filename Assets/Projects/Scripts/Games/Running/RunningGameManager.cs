using System;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public sealed class RunningGameManager : MonoBehaviour
{
    [Header("게임 구성")]
    [SerializeField] private RunnerMapManager mapManager;
    [SerializeField] private RunningGameController runningController;
    [SerializeField] private MinigameResultController resultController;

    [Header("점수")]
    [SerializeField, Min(0f)] private float pointsPerSecond = 10f;
    [SerializeField] private TMP_Text scoreText;

    [Header("목숨")]
    [SerializeField] private Image[] heartImages;
    [SerializeField, Min(0f)] private float resultDelay = 0.75f;

    private int lives;
    private int score;
    private float scoreAccumulator;
    private bool isGameFinished;

    public event Action<int> GameFinished;
    public int GetFinalScore() => score;

    private void Awake()
    {
        if (mapManager == null)
            mapManager = FindAnyObjectByType<RunnerMapManager>();

        if (runningController == null)
            runningController = FindAnyObjectByType<RunningGameController>();

        if (resultController == null)
            resultController = FindAnyObjectByType<MinigameResultController>();

        ResolveHud();
    }

    private void OnEnable()
    {
        if (runningController != null)
            runningController.OnPlayerHit += OnPlayerHit;
    }

    private void OnDisable()
    {
        if (runningController != null)
            runningController.OnPlayerHit -= OnPlayerHit;
    }

    private void Start()
    {
        lives = heartImages != null ? heartImages.Length : 3;
        score = 0;
        scoreAccumulator = 0f;
        isGameFinished = false;
        UpdateScoreText();
        UpdateHearts();
    }

    private void Update()
    {
        if (isGameFinished)
            return;

        scoreAccumulator += pointsPerSecond * Time.deltaTime;
        int wholeScore = Mathf.FloorToInt(scoreAccumulator);
        if (wholeScore > 0)
        {
            score += wholeScore;
            scoreAccumulator -= wholeScore;
            UpdateScoreText();
        }
    }

    private void ResolveHud()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null)
            canvas = FindAnyObjectByType<Canvas>();

        if (canvas == null)
        {
            Debug.LogError("RunningGameManager could not find the game Canvas.", this);
            return;
        }

        if (scoreText == null)
        {
            foreach (TMP_Text text in canvas.GetComponentsInChildren<TMP_Text>(true))
            {
                if (text.name == "ScoreText")
                {
                    scoreText = text;
                    break;
                }
            }
        }

        if (heartImages == null || heartImages.Length == 0)
        {
            Transform hearts = canvas.transform.Find("HUD/Hearts");
            if (hearts != null)
            {
                Image[] foundHearts = new Image[3];
                for (int index = 0; index < foundHearts.Length; index++)
                {
                    Transform heart = hearts.Find("heart" + (index + 1));
                    if (heart != null)
                        foundHearts[index] = heart.GetComponent<Image>();
                }
                heartImages = foundHearts;
            }
        }

        if (scoreText == null)
            Debug.LogError("RunningGameManager could not find ScoreText.", this);

        if (heartImages == null || heartImages.Length == 0)
            Debug.LogError("RunningGameManager could not find heart UI.", this);
    }

    private void OnPlayerHit()
    {
        if (isGameFinished)
            return;

        lives--;
        UpdateHearts();

        if (lives <= 0)
            FinishGame();
    }

    private void UpdateHearts()
    {
        if (heartImages == null)
            return;

        for (int index = 0; index < heartImages.Length; index++)
        {
            if (heartImages[index] != null)
                heartImages[index].enabled = index < lives;
        }
    }

    private void UpdateScoreText()
    {
        if (scoreText != null)
            scoreText.text = "점수 " + score.ToString("N0");
    }

    private void FinishGame()
    {
        if (isGameFinished)
            return;

        isGameFinished = true;

        if (mapManager != null)
            mapManager.StopMap();

        StartCoroutine(ShowResultAfterDeathAnimation());
    }

    private IEnumerator ShowResultAfterDeathAnimation()
    {
        yield return new WaitForSeconds(resultDelay);

        if (runningController != null)
            runningController.StopGame();

        int finalScore = GetFinalScore();
        if (resultController != null)
            resultController.ShowResult(finalScore);

        GameFinished?.Invoke(finalScore);
    }
}
