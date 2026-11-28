using UnityEngine;

public class PlayerUIFollower : MonoBehaviour
{
    [SerializeField] private Transform playerPhysics;
    [SerializeField] private Camera mainCamera;

    private RectTransform rectTransform;
    private RectTransform parentRect;

    private Vector2 initialUIPosition;
    private Vector2 initialPlayerPosition;

    private void Start()
    {
        rectTransform = GetComponent<RectTransform>();
        parentRect = rectTransform.parent as RectTransform;

        initialUIPosition = rectTransform.anchoredPosition;
        initialPlayerPosition = GetPlayerUIPosition();
    }

    private void LateUpdate()
    {
        Vector2 movement =
            GetPlayerUIPosition() - initialPlayerPosition;

        rectTransform.anchoredPosition =
            initialUIPosition + movement;
    }

    private Vector2 GetPlayerUIPosition()
    {
        Vector2 screenPosition =
            mainCamera.WorldToScreenPoint(playerPhysics.position);

        RectTransformUtility.ScreenPointToLocalPointInRectangle(
            parentRect,
            screenPosition,
            null,
            out Vector2 localPosition
        );

        return localPosition;
    }
}