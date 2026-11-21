using System;
using UnityEngine;

public enum RhythmDirection
{
    Up,
    Down,
    Left,
    Right
}

public sealed class RhythmNote : MonoBehaviour
{
    private RectTransform rectTransform;
    private Vector3 hitPosition;
    private Vector3 despawnPosition;
    private Vector3 travelDirection;
    private float movementSpeed;
    private bool isInitialized;
    private bool hasReachedDespawn;

    public RhythmDirection Direction { get; private set; }
    public Transform Lane { get; private set; }
    public event Action<RhythmNote> PassedDespawn;

    public float SecondsUntilHit
    {
        get
        {
            if (!isInitialized || movementSpeed <= 0f)
                return float.PositiveInfinity;

            return Vector3.Dot(hitPosition - rectTransform.position, travelDirection) / movementSpeed;
        }
    }

    // 노트의 방향, 소속 레인, 이동 지점을 설정합니다.
    public bool Initialize(
        RhythmDirection direction,
        Transform lane,
        Transform spawnPoint,
        Transform hitPoint,
        Transform despawnPoint,
        float speed)
    {
        if (lane == null || spawnPoint == null || hitPoint == null || despawnPoint == null || speed <= 0f)
        {
            Debug.LogError("RhythmNote requires a lane, three movement points, and a positive speed.", this);
            return false;
        }

        rectTransform = GetComponent<RectTransform>();
        if (rectTransform == null)
        {
            Debug.LogError("RhythmNote requires a RectTransform.", this);
            return false;
        }

        Vector3 path = despawnPoint.position - spawnPoint.position;
        if (path.sqrMagnitude <= Mathf.Epsilon)
        {
            Debug.LogError("RhythmNote spawn and despawn points must be different.", this);
            return false;
        }

        Direction = direction;
        Lane = lane;
        hitPosition = hitPoint.position;
        despawnPosition = despawnPoint.position;
        travelDirection = path.normalized;
        movementSpeed = speed;
        rectTransform.position = spawnPoint.position;
        isInitialized = true;
        return true;
    }

    // 노트를 일정한 속도로 이동시키고 레인 끝에 도달했는지 확인합니다.
    private void Update()
    {
        if (!isInitialized || hasReachedDespawn)
            return;

        rectTransform.position += travelDirection * movementSpeed * Time.deltaTime;

        if (Vector3.Dot(rectTransform.position - despawnPosition, travelDirection) < 0f)
            return;

        hasReachedDespawn = true;
        PassedDespawn?.Invoke(this);
    }
}
