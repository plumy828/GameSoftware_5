using UnityEngine;

public class RhythmMusicPlayer : MonoBehaviour
{
    [Header("음악")]
    [SerializeField] private AudioSource audioSource;

    [Header("시작 대기 시간")]
    [SerializeField] private float startDelay = 2f;

    private double songStartTime;
    private bool isPlaying;

    public double SongTime
    {
        get
        {
            if (!isPlaying)
                return 0;

            return AudioSettings.dspTime - songStartTime;
        }
    }

    private void Start()
    {
        PlayMusic();
    }

    public void PlayMusic()
    {
        audioSource.Stop();

        songStartTime = AudioSettings.dspTime + startDelay;

        audioSource.PlayScheduled(songStartTime);

        isPlaying = true;
    }

    public void StopMusic()
    {
        audioSource.Stop();
        isPlaying = false;
    }
}