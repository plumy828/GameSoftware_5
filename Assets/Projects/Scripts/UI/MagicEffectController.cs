using UnityEngine;

public class MagicEffectController : MonoBehaviour
{
    [Header("Animators")]
    public Animator magicEffectAnimator;
    public Animator magicTransitionAnimator;

    [Header("Canvas")]
    public CanvasGroup magicCanvasGroup;

    void Start()
    {
        magicCanvasGroup.alpha = 0;
        magicCanvasGroup.blocksRaycasts = false;

        magicTransitionAnimator.enabled = false;
    }

    public void StartMagic()
    {
       
        magicCanvasGroup.alpha = 1;

      
        magicEffectAnimator.Play("Magiceffect", 0, 0f);

        
        magicTransitionAnimator.enabled = true;
        magicTransitionAnimator.Play("Storybackground", 0, 0f);
    }
}