using UnityEngine;
using UnityEngine.UI;

public class ObstacleUIFollower : MonoBehaviour
{
    private SpriteRenderer target;
    private Camera mainCamera;
    private RectTransform container;
    private RectTransform rectTransform;
    private Image image;

    public void Initialize(
        SpriteRenderer target,
        Camera mainCamera,
        RectTransform container)
    {
        this.target = target;
        this.mainCamera = mainCamera;
        this.container = container;

        rectTransform = GetComponent<RectTransform>();
        image = GetComponent<Image>();

        image.sprite = target.sprite;
        image.color = target.color;
        image.raycastTarget = false;

        rectTransform.anchorMin =
            new Vector2(0.5f, 0.5f);
        rectTransform.anchorMax =
            new Vector2(0.5f, 0.5f);
        rectTransform.pivot =
            new Vector2(0.5f, 0.5f);

        SyncUI();
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        SyncUI();
    }

    private void SyncUI()
    {
        Bounds bounds = target.bounds;

        Vector2 screenMin =
            mainCamera.WorldToScreenPoint(bounds.min);

        Vector2 screenMax =
            mainCamera.WorldToScreenPoint(bounds.max);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            container, screenMin, null, out Vector2 localMin);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            container, screenMax, null, out Vector2 localMax);

        rectTransform.anchoredPosition =
            (localMin + localMax) * 0.5f;

        rectTransform.sizeDelta = localMax - localMin;
    }
}