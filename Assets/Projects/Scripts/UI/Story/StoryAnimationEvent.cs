using UnityEngine;

public class StoryAnimationEvent : MonoBehaviour
{
    [SerializeField]
    private GameSelectController gameSelectController;

    public void OnStoryAnimationFinished()
    {
        gameSelectController.OnClickStoryStart();
    }
}