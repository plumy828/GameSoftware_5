using UnityEngine;

public class RhythmScoreDebug : MonoBehaviour
{
    [SerializeField] private RhythmScoreManager scoreManager;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.A))
            scoreManager.ApplyJudgement(NoteJudgement.Perfect);

        if (Input.GetKeyDown(KeyCode.S))
            scoreManager.ApplyJudgement(NoteJudgement.Good);

        if (Input.GetKeyDown(KeyCode.D))
            scoreManager.ApplyJudgement(NoteJudgement.Miss);
    }
}