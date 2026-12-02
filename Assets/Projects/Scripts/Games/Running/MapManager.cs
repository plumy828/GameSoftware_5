using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RunnerMapManager : MonoBehaviour
{
    [Header("카메라")]
    [SerializeField] private Camera mainCamera;

    [Header("맵 이동")]
    [SerializeField] private float moveSpeed = 4f;
    [SerializeField] private float groundTopY = -2.4f;

    [Header("장애물 및 발판")]
    [SerializeField] private GameObject spikePrefab;
    [SerializeField] private GameObject normalPlatformPrefab;
    [SerializeField] private GameObject springPlatformPrefab;
    [SerializeField] private Transform obstacleContainer;

    [Header("생성 설정")]
    [SerializeField, Min(0.1f)] private float spawnInterval = 5f;
    [SerializeField] private float spawnMargin = 2f;
    [SerializeField] private float despawnMargin = 1f;

    [SerializeField] private float minPlatformHeight = 0.8f;
    [SerializeField] private float maxPlatformHeight = 2f;
    [SerializeField] private float spikeOffset = 2.2f;
    
    [Header("장애물 표시 UI")]
    [SerializeField] private RectTransform obstacleUIContainer;

    private readonly List<GameObject> obstacles =
        new List<GameObject>();

    private float leftEdge;
    private float rightEdge;
    private float nextSpawnX;

    private bool isRunning;

    private void Start()
    {
        CalculateCameraBounds();

        nextSpawnX = rightEdge + spawnMargin;

        isRunning = true;
    }

    private void FixedUpdate()
    {
        if (!isRunning)
            return;

        float distance = moveSpeed * Time.fixedDeltaTime;

        MoveObstacles(distance);

        nextSpawnX -= distance;

        while (nextSpawnX <= rightEdge + spawnMargin)
        {
            SpawnPattern(nextSpawnX);
            nextSpawnX += spawnInterval;
        }
    }

    private void CalculateCameraBounds()
    {
        float halfWidth =
            mainCamera.orthographicSize * mainCamera.aspect;

        leftEdge = mainCamera.transform.position.x - halfWidth;
        rightEdge = mainCamera.transform.position.x + halfWidth;
    }

    private void SpawnPattern(float x)
    {
        int pattern = Random.Range(0, 5);

        float platformY = groundTopY + Random.Range(
            minPlatformHeight,
            maxPlatformHeight
        );

        switch (pattern)
        {
            case 0:
                SpawnObject(spikePrefab, x, groundTopY);
                break;

            case 1:
                SpawnObject(normalPlatformPrefab, x, platformY);
                break;

            case 2:
                SpawnObject(springPlatformPrefab, x, groundTopY);
                break;

            case 3:
                SpawnObject(normalPlatformPrefab, x, platformY);
                SpawnObject(spikePrefab, x + spikeOffset, groundTopY);
                break;

            case 4:
                SpawnObject(springPlatformPrefab, x, groundTopY);
                SpawnObject(spikePrefab, x + spikeOffset, groundTopY);
                break;
        }
    }

    private void SpawnObject(
        GameObject prefab, float x, float bottomY)
    {
        // 기존 월드 오브젝트 생성
        GameObject obj = Instantiate(
            prefab, obstacleContainer
        );

        Collider2D col = obj.GetComponent<Collider2D>();

        obj.transform.position += new Vector3(
            x - col.bounds.center.x,
            bottomY - col.bounds.min.y,
            0f
        );

        obstacles.Add(obj);

        // 화면에 표시할 UI 이미지 생성
        SpriteRenderer sprite =
            obj.GetComponent<SpriteRenderer>();

        GameObject uiObj = new GameObject(
            obj.name + "_UI",
            typeof(RectTransform),
            typeof(Image)
        );

        uiObj.transform.SetParent(
            obstacleUIContainer, false
        );

        ObstacleUIFollower follower =
            uiObj.AddComponent<ObstacleUIFollower>();

        follower.Initialize(
            sprite,
            mainCamera,
            obstacleUIContainer
        );
    }


    private void MoveObstacles(float distance)
    {
        for (int i = obstacles.Count - 1; i >= 0; i--)
        {
            GameObject obj = obstacles[i];

            if (obj == null)
            {
                obstacles.RemoveAt(i);
                continue;
            }

            obj.transform.position += Vector3.left * distance;

            SpriteRenderer sprite =
                obj.GetComponent<SpriteRenderer>();

            if (sprite.bounds.max.x < leftEdge - despawnMargin)
            {
                Destroy(obj);
                obstacles.RemoveAt(i);
            }
        }
    }

    public void StopMap()
    {
        isRunning = false;
    }
}