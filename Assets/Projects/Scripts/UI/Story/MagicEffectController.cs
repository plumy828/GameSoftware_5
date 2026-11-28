
using UnityEngine;

public class MagicEffectController : MonoBehaviour
{
    [Header("Animators")]
    public Animator magicEffectAnimator;
    public Animator magicTransitionAnimator;

    [Header("Canvas")]
    public CanvasGroup magicCanvasGroup;

    [Header("Magic Music")]
    public AudioSource magicMelody;
    public AudioSource BackgroundMusic;

    private bool HasStarted { get; set; }

    void Awake()
    {
        HasStarted = false;

        magicCanvasGroup.alpha = 0;
        magicCanvasGroup.blocksRaycasts = false;

        magicEffectAnimator.enabled = false;
        magicTransitionAnimator.enabled = false;
    }

    public void StartMagic()
    {
        if (HasStarted)
            return;

        HasStarted = true;

        magicCanvasGroup.alpha = 1;
        magicCanvasGroup.blocksRaycasts = true;

        magicEffectAnimator.enabled = true;
        magicEffectAnimator.Play("Magiceffect", 0, 0f);

        magicTransitionAnimator.enabled = true;
        magicTransitionAnimator.Play("Storybackground", 0, 0f);

        // 마법 멜로디 재생
        if (BackgroundMusic != null)
        {
            BackgroundMusic.Stop();
        }
        if (magicMelody != null)
        {
            magicMelody.Play();
        }
    }
}