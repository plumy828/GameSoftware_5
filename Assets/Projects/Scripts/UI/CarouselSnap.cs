
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class CarouselSnap : MonoBehaviour,
    IBeginDragHandler, IEndDragHandler
{
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private float snapSpeed = 2f;

    private const int TotalCards = 5;

    private int currentIndex = 1;
    private bool isDragging;
    private bool isSnapping;

    private void Update()
    {
        if (isDragging || !isSnapping)
            return;

        float targetPosition =
            (float)currentIndex / (TotalCards - 1);

        float currentPosition =
            scrollRect.horizontalNormalizedPosition;

        float nextPosition = Mathf.MoveTowards(
            currentPosition,
            targetPosition,
            snapSpeed * Time.unscaledDeltaTime
        );

        scrollRect.horizontalNormalizedPosition =
            nextPosition;

        if (Mathf.Abs(nextPosition - targetPosition) < 0.001f)
        {
            scrollRect.horizontalNormalizedPosition =
                targetPosition;

            isSnapping = false;

            CheckLoop();
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        isDragging = true;
        isSnapping = false;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        isDragging = false;

        float position =
            scrollRect.horizontalNormalizedPosition;

        currentIndex = Mathf.RoundToInt(
            position * (TotalCards - 1)
        );

        currentIndex = Mathf.Clamp(
            currentIndex, 0, TotalCards - 1
        );

        isSnapping = true;
    }

    private void CheckLoop()
    {
        if (currentIndex == 0)
        {
            currentIndex = 3;
        }
        else if (currentIndex == 4)
        {
            currentIndex = 1;
        }
        else
        {
            return;
        }

        scrollRect.horizontalNormalizedPosition =
            (float)currentIndex / (TotalCards - 1);
    }

    public void MoveToCard(int gameIndex)
    {
        currentIndex = Mathf.Clamp(gameIndex, 0, 2) + 1;
        isDragging = false;
        isSnapping = true;
    }

    public void ResetToFirst()
    {
        Canvas.ForceUpdateCanvases();

        currentIndex = 1;
        isDragging = false;
        isSnapping = false;

        scrollRect.horizontalNormalizedPosition = 0.25f;
    }
}