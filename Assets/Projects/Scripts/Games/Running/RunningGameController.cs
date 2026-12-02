using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public sealed class RunningGameController : MonoBehaviour
{
    [Header("플레이어 물리")]
    [SerializeField] private Rigidbody2D playerRigidbody;
    [SerializeField] private Camera worldCamera;
    [SerializeField] private RectTransform playerVisual;
    [SerializeField] private Collider2D groundCollider;
    [SerializeField, Min(0f)] private float jumpVelocity = 12f;
    [SerializeField, Min(0f)] private float springJumpVelocity = 20f;
    [SerializeField, Range(0f, 1f)] private float groundNormalThreshold = 0.5f;

    [Header("가시 피격")]
    [SerializeField] private string spikeTag = "Spike";
    [SerializeField, Range(0.25f, 1f)] private float spikeHitboxScale = 0.7f;
    [SerializeField, Min(0.05f)] private float hitInvulnerabilityDuration = 0.75f;
    [SerializeField, Min(0.05f)] private float hitAnimationDuration = 0.6f;

    [Header("애니메이션 상태 이름")]
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private string runStateName = "run";
    [SerializeField] private string jumpStateName = "jump";
    [SerializeField] private string hitStateName = "defeat";

    private readonly HashSet<Collider2D> groundContacts = new HashSet<Collider2D>();
    private readonly HashSet<Collider2D> springContacts = new HashSet<Collider2D>();
    private readonly HashSet<Collider2D> oneWayPlatforms = new HashSet<Collider2D>();
    private readonly HashSet<Collider2D> ignoredPlatforms = new HashSet<Collider2D>();
    private readonly HashSet<int> missingAnimatorStates = new HashSet<int>();

    private Collider2D playerCollider;
    private bool jumpRequested;
    private float jumpRequestExpiresAt;
    private float nextHitAllowedTime;
    private float hitAnimationEndTime;
    private int lastPlayedStateHash;
    private float nextPlatformScanTime;

    public event Action OnPlayerHit;

    private bool isGameStopped;

    public bool IsGrounded =>
        playerRigidbody != null &&
        playerRigidbody.linearVelocity.y <= 0.05f &&
        groundContacts.Count > 0;

    private void Awake()
    {
        if (playerRigidbody == null)
            playerRigidbody = GetComponent<Rigidbody2D>();

        if (playerRigidbody == null)
        {
            Debug.LogError("RunningGameController requires a Rigidbody2D.", this);
            enabled = false;
            return;
        }

        playerCollider = GetComponent<Collider2D>();
        if (playerCollider == null)
        {
            Debug.LogError("RunningGameController requires a Collider2D.", this);
            enabled = false;
            return;
        }

        playerRigidbody.constraints |=
            RigidbodyConstraints2D.FreezePositionX | RigidbodyConstraints2D.FreezeRotation;
        playerRigidbody.constraints &= ~RigidbodyConstraints2D.FreezePositionY;

        if (playerAnimator == null)
            playerAnimator = GetComponentInChildren<Animator>();

        GameObject playerObject = GameObject.Find("Player");
        if (playerObject != null)
        {
            if (playerAnimator == null)
                playerAnimator = playerObject.GetComponent<Animator>();

            if (playerVisual == null)
                playerVisual = playerObject.GetComponent<RectTransform>();
        }

        if (playerVisual == null && playerAnimator != null)
            playerVisual = playerAnimator.GetComponent<RectTransform>();

        if (worldCamera == null)
            worldCamera = Camera.main;

        if (groundCollider == null)
        {
            GameObject groundObject = GameObject.Find("Ground");
            if (groundObject != null)
                groundCollider = groundObject.GetComponent<Collider2D>();
        }

        AlignPhysicsWithPlayerVisual();
    }

    private bool AlignPhysicsWithPlayerVisual()
    {
        if (worldCamera == null || playerVisual == null || groundCollider == null)
        {
            Debug.LogError(
                "RunningGameController requires a world camera, player UI RectTransform, and Ground collider.",
                this);
            return false;
        }

        Vector2 screenPosition =
            RectTransformUtility.WorldToScreenPoint(null, playerVisual.position);
        Ray screenRay = worldCamera.ScreenPointToRay(screenPosition);
        Plane physicsPlane = new Plane(
            Vector3.forward,
            new Vector3(0f, 0f, transform.position.z));

        if (!physicsPlane.Raycast(screenRay, out float distance))
        {
            Debug.LogError("Could not align PlayerPhysics with the visible player.", this);
            return false;
        }

        Vector3 worldPosition = screenRay.GetPoint(distance);
        float colliderCenterOffsetY =
            playerCollider.bounds.center.y - transform.position.y;
        float playerBodyY =
            groundCollider.bounds.max.y -
            colliderCenterOffsetY +
            playerCollider.bounds.extents.y;

        playerRigidbody.position = new Vector2(worldPosition.x, playerBodyY);
        return true;
    }

    private void Update()
    {
        if (isGameStopped)
            return;

        ReadJumpInput();
        UpdateAnimator();
    }

    private void FixedUpdate()
    {
        if (isGameStopped)
        {
            playerRigidbody.linearVelocity = Vector2.zero;
            return;
        }

        Vector2 velocity = playerRigidbody.linearVelocity;
        velocity.x = 0f;

        if (jumpRequested && IsGrounded)
        {
            jumpRequested = false;
            velocity.y = jumpVelocity;
        }
        else if (jumpRequested && Time.time >= jumpRequestExpiresAt)
            jumpRequested = false;

        playerRigidbody.linearVelocity = velocity;
        RefreshOneWayPlatforms();
        UpdateOneWayPlatformCollisions(velocity.y);
        groundContacts.RemoveWhere(collider => collider == null);
        springContacts.RemoveWhere(collider => collider == null);
        oneWayPlatforms.RemoveWhere(collider => collider == null);
        ignoredPlatforms.RemoveWhere(collider => collider == null);
    }

    private void RefreshOneWayPlatforms()
    {
        if (Time.time < nextPlatformScanTime)
            return;

        nextPlatformScanTime = Time.time + 0.25f;
        Collider2D[] colliders = FindObjectsByType<Collider2D>();
        foreach (Collider2D collider in colliders)
        {
            if (!IsPlatform(collider) || !oneWayPlatforms.Add(collider))
                continue;

            Physics2D.IgnoreCollision(playerCollider, collider, true);
            ignoredPlatforms.Add(collider);
        }
    }

    private void UpdateOneWayPlatformCollisions(float verticalVelocity)
    {
        float landingMargin =
            Mathf.Max(0f, -verticalVelocity) * Time.fixedDeltaTime +
            Physics2D.defaultContactOffset;

        foreach (Collider2D platform in oneWayPlatforms)
        {
            if (platform == null)
                continue;

            bool canLandFromAbove =
                verticalVelocity <= 0.05f &&
                playerCollider.bounds.min.y >= platform.bounds.max.y - landingMargin;
            bool shouldIgnore = !canLandFromAbove;
            bool isIgnored = ignoredPlatforms.Contains(platform);
            if (shouldIgnore == isIgnored)
                continue;

            Physics2D.IgnoreCollision(playerCollider, platform, shouldIgnore);
            if (shouldIgnore)
                ignoredPlatforms.Add(platform);
            else
                ignoredPlatforms.Remove(platform);
        }
    }

    // UI 버튼 등에서 호출할 수 있는 점프 요청 함수입니다.
    public void RequestJump()
    {
        jumpRequested = true;
        jumpRequestExpiresAt = Time.time + 0.15f;
    }

    public void StopGame()
    {
        isGameStopped = true;
        jumpRequested = false;
        playerRigidbody.linearVelocity = Vector2.zero;
    }

    // 모바일 화면 터치와 PC 키보드 입력을 점프 요청으로 변환합니다.
    private void ReadJumpInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard != null &&
            (keyboard.spaceKey.wasPressedThisFrame || keyboard.upArrowKey.wasPressedThisFrame))
        {
            RequestJump();
        }

        Touchscreen touchscreen = Touchscreen.current;
        if (touchscreen != null && touchscreen.primaryTouch.press.wasPressedThisFrame)
            RequestJump();
    }

    // 위쪽 접촉만 착지로 판정하고 스프링 발판은 한 번만 튕깁니다.
    private void UpdateGroundContact(Collision2D collision)
    {
        bool isGroundContact = false;
        for (int index = 0; index < collision.contactCount; index++)
        {
            if (collision.GetContact(index).normal.y >= groundNormalThreshold)
            {
                isGroundContact = true;
                break;
            }
        }

        Collider2D other = collision.collider;
        if (!isGroundContact)
        {
            groundContacts.Remove(other);
            return;
        }

        groundContacts.Add(other);
        if (IsSpringPlatform(other) &&
            springContacts.Add(other) &&
            playerRigidbody.linearVelocity.y <= 0.05f)
        {
            Vector2 velocity = playerRigidbody.linearVelocity;
            velocity.y = springJumpVelocity;
            playerRigidbody.linearVelocity = velocity;
        }
    }

    // 일반 Collider와 Trigger로 설정된 가시 모두 피격 판정에 포함합니다.
    private void OnCollisionEnter2D(Collision2D collision)
    {
        UpdateGroundContact(collision);
        TryHitSpike(collision.collider);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        UpdateGroundContact(collision);
        TryHitSpike(collision.collider);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        groundContacts.Remove(collision.collider);
        springContacts.Remove(collision.collider);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        TryHitSpike(other);
    }

    private void OnTriggerStay2D(Collider2D other)
    {
        TryHitSpike(other);
    }

    private void TryHitSpike(Collider2D other)
    {
        if (IsSpike(other) && IsSpikeHitboxOverlapping(other))
            TryRegisterHit();
    }

    private bool IsSpikeHitboxOverlapping(Collider2D spikeCollider)
    {
        if (playerCollider == null || spikeCollider == null)
            return false;

        Bounds playerBounds = playerCollider.bounds;
        Bounds spikeBounds = spikeCollider.bounds;
        Vector2 spikeHalfSize = (Vector2)spikeBounds.size * (spikeHitboxScale * 0.5f);
        Vector2 spikeCenter = spikeBounds.center;
        Vector2 playerMin = playerBounds.min;
        Vector2 playerMax = playerBounds.max;

        return playerMin.x <= spikeCenter.x + spikeHalfSize.x &&
               playerMax.x >= spikeCenter.x - spikeHalfSize.x &&
               playerMin.y <= spikeCenter.y + spikeHalfSize.y &&
               playerMax.y >= spikeCenter.y - spikeHalfSize.y;
    }

    // 무적 시간 중 중복 호출을 막고 애니메이션과 공개 피격 이벤트를 실행합니다.
    private bool TryRegisterHit()
    {
        if (Time.time < nextHitAllowedTime)
            return false;

        nextHitAllowedTime = Time.time + hitInvulnerabilityDuration;
        hitAnimationEndTime = Time.time + hitAnimationDuration;
        PlayAnimatorState(hitStateName);
        OnPlayerHit?.Invoke();
        return true;
    }

    // 현재 프로젝트의 가시 태그 또는 프리팹 이름으로 가시를 식별합니다.
    private bool IsSpike(Collider2D other)
    {
        if (other == null)
            return false;

        string objectName = other.gameObject.name;
        return (!string.IsNullOrWhiteSpace(spikeTag) && other.gameObject.tag == spikeTag) ||
               objectName.IndexOf("spike", StringComparison.OrdinalIgnoreCase) >= 0 ||
               objectName.IndexOf("obstacle", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    // 현재 스프링 프리팹의 태그나 이름으로 스프링 발판을 식별합니다.
    private static bool IsSpringPlatform(Collider2D other)
    {
        if (other == null)
            return false;

        string objectName = other.gameObject.name;
        return objectName.IndexOf("jumping platform", StringComparison.OrdinalIgnoreCase) >= 0 ||
               objectName.IndexOf("spring platform", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool IsPlatform(Collider2D other)
    {
        if (other == null)
            return false;

        string objectName = other.gameObject.name;
        return objectName.IndexOf("platform1", StringComparison.OrdinalIgnoreCase) >= 0 ||
               objectName.IndexOf("jumping platform", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    // 지상 달리기, 점프, 피격 상태에 맞춰 Animator 상태를 선택합니다.
    private void UpdateAnimator()
    {
        if (playerAnimator == null)
            return;

        if (Time.time < hitAnimationEndTime)
        {
            PlayAnimatorState(hitStateName);
            return;
        }

        PlayAnimatorState(IsGrounded ? runStateName : jumpStateName);
    }

    // Animator Controller에 상태가 있을 때만 상태를 바꾸고 누락은 한 번 알립니다.
    private void PlayAnimatorState(string stateName)
    {
        if (playerAnimator == null || string.IsNullOrWhiteSpace(stateName))
            return;

        int stateHash = Animator.StringToHash("Base Layer." + stateName);
        if (stateHash == lastPlayedStateHash)
            return;

        if (!playerAnimator.HasState(0, stateHash))
        {
            if (missingAnimatorStates.Add(stateHash))
                Debug.LogError("Animator Controller is missing state: " + stateName, playerAnimator);
            return;
        }

        playerAnimator.Play(stateHash, 0, 0f);
        lastPlayedStateHash = stateHash;
    }
}
