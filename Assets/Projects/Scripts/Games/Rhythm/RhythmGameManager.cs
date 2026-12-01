
using UnityEngine;
using UnityEngine.UI;

public class RhythmGameManager : MonoBehaviour
{
    [Header("게임 관리자")]
    [SerializeField] private RhythmGameController rhythmController;
    [SerializeField] private RhythmScoreManager scoreManager;
    [SerializeField] private MinigameResultController resultController;

    [Header("체력")]
    [SerializeField] private Image[] heartImages;

    [Header("음악 및 타이머")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private Slider timerSlider;
    

    private int lives;
    private double songStartDspTime;
    private float finalSongTime;

    private bool hasStarted;
    private bool isGameFinished;

    public bool IsCleared { get; private set; }
    
    public int GetFinalScore()
    {
        if (scoreManager == null)
        {
            Debug.LogError("RhythmGameManager requires a RhythmScoreManager.", this);
            return 0;
        }

        return scoreManager.Score;
    }

    public float SongLength => audioSource.clip.length;

    public float SongTime => isGameFinished
        ? finalSongTime
        : hasStarted
            ? Mathf.Clamp(
                (float)(AudioSettings.dspTime - songStartDspTime),
                0f,
                SongLength)
            : 0f;

    public float RemainingTime =>
        Mathf.Max(0f, SongLength - SongTime);

    public bool IsGameFinished => isGameFinished;

    public bool IsGameRunning =>
        hasStarted &&
        !isGameFinished &&
        !AudioListener.pause &&
        Time.timeScale > 0f &&
        AudioSettings.dspTime >= songStartDspTime &&
        SongTime < SongLength;

    private void OnEnable()
    {
        rhythmController.JudgmentResolved += OnJudgmentResolved;
    }

    private void OnDisable()
    {
        rhythmController.JudgmentResolved -= OnJudgmentResolved;
    }

    private void Start()
    {
        StartGame();
    }

    private void Update()
    {
        if (!hasStarted || isGameFinished ||
            AudioListener.pause || Time.timeScale == 0f)
            return;

        UpdateTimer();

        if (RemainingTime <= 0f)
            FinishGame(true);
    }

    // 게임 시작
    private void StartGame()
    {
        lives = heartImages.Length;
        UpdateHearts();

        timerSlider.minValue = 0f;
        timerSlider.maxValue = 1f;
        timerSlider.value = 1f;

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.pitch = 1f;
        audioSource.ignoreListenerPause = false;

        songStartDspTime = AudioSettings.dspTime + 0.1;

        audioSource.PlayScheduled(songStartDspTime);

        hasStarted = true;
    }

    // 판정 결과 전달받기
    private void OnJudgmentResolved(
        RhythmDirection direction,
        NoteJudgement judgement)
    {
        if (!IsGameRunning)
            return;

        if (judgement == NoteJudgement.Miss)
            LoseLife();
    }

    // 체력 감소
    private void LoseLife()
    {
        lives--;

        UpdateHearts();

        if (lives <= 0)
            FinishGame(false);
    }

    // 하트 UI 갱신
    private void UpdateHearts()
    {
        for (int i = 0; i < heartImages.Length; i++)
        {
            heartImages[i].enabled = i < lives;
        }
    }

    // 음악 진행 시간에 따른 타이머 갱신
    private void UpdateTimer()
    {
        timerSlider.value = RemainingTime / SongLength;
    }

    // 게임 종료
    public void FinishGame(bool cleared)
    {
        if (isGameFinished)
            return;

        finalSongTime = SongTime;
        isGameFinished = true;
        IsCleared = cleared;

        UpdateTimer();

        // 노트 생성 및 판정 중단
        rhythmController.StopGame();
        
        // 음악 중단
        audioSource.Stop();

        int finalScore = GetFinalScore();
        
        // 결과창 호출
        resultController.ShowResult(finalScore);
    }
}
