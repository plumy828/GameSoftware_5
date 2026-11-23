using TMPro;
using UnityEngine;

public class RhythmScoreManager : MonoBehaviour
{
    [Header("점수 설정")]
    [SerializeField] private int perfectScore = 100;
    [SerializeField] private int goodScore = 50;
    
    [Header("콤보 배율")]
    [SerializeField] private int comboStep = 10;
    [SerializeField] private float multiplierIncrease = 0.1f;
    [SerializeField] private float maxMultiplier = 2f;

    [Header("점수 UI")]
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private TMP_Text comboText;
    [SerializeField] private TMP_Text judgementText;

    private int score;
    private int combo;
    private int maxCombo;

    public int Score => score;
    public int Combo => combo;
    public int MaxCombo => maxCombo;
    
    private float ScoreMultiplier
    {
        get
        {
            return Mathf.Min(
                1f + (combo / Mathf.Max(1, comboStep))
                * multiplierIncrease,
                Mathf.Max(1f, maxMultiplier)
            );
        }
    }
    
    private void Start()
    {
        ResetScore();
    }

    public void ApplyJudgement(NoteJudgement judgement)
    {
        switch (judgement)
        {
            case NoteJudgement.Perfect:
                score += Mathf.RoundToInt(
                    perfectScore * GetFinalScore()
                );
                combo++;
                break;

            case NoteJudgement.Good:
                score += Mathf.RoundToInt(
                    goodScore * GetFinalScore()
                );
                combo++;
                break;

            case NoteJudgement.Miss:
                combo = 0;
                break;
        }

        if (combo > maxCombo)
            maxCombo = combo;

        UpdateUI(judgement);
    }

    public void ResetScore()
    {
        score = 0;
        combo = 0;
        maxCombo = 0;

        scoreText.text = "점수: 0";
        comboText.text = "Combo: 0 (x1.0)";
        judgementText.text = "";
    }

    private void UpdateUI(NoteJudgement judgement)
    {
        scoreText.text = "점수: " + score.ToString("N0");
        comboText.text = 
            "Combo: " + combo + " (x" + ScoreMultiplier.ToString("F1") + ")";
        judgementText.text = judgement.ToString();
    }

    public float GetFinalScore()
    {
        return ScoreMultiplier;
    }
}