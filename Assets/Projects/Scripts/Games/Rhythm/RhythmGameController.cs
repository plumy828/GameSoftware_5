using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public sealed class RhythmGameController : MonoBehaviour
{
    [Serializable]
    private sealed class NotePatternEntry
    {
        public float spawnTime;
        public RhythmDirection direction;
    }

    private sealed class LaneRuntime
    {
        public Transform Root;
        public Transform SpawnPoint;
        public Transform HitPoint;
        public Transform DespawnPoint;
        public Image CharacterImage;
        public Vector3 CharacterBaseScale;
        public Color CharacterBaseColor;
        public Coroutine CharacterReaction;
    }

    private sealed class ButtonBinding
    {
        public Button Button;
        public UnityAction Listener;
    }

    [Header("게임 설정")]
    [SerializeField] private GameObject notePrefab;
    [SerializeField] private RhythmScoreManager scoreManager;
    [SerializeField, Min(1f)] private float noteSpeed = 360f;
    [SerializeField, Min(0f)] private float perfectWindow = 0.12f;
    [SerializeField, Min(0f)] private float goodWindow = 0.3f;
    [SerializeField] private Vector2 noteSize = new Vector2(140f, 140f);
    [SerializeField, Min(0.01f)] private float characterReactionDuration = 0.2f;
    [SerializeField, Min(1f)] private float characterReactionScale = 1.12f;
    [SerializeField] private NotePatternEntry[] pattern;

    private readonly Dictionary<RhythmDirection, Image> directionImages =
        new Dictionary<RhythmDirection, Image>();
    private readonly List<ButtonBinding> buttonBindings = new List<ButtonBinding>();
    private readonly List<RhythmNote> activeNotes = new List<RhythmNote>();

    private LaneRuntime verticalLane;
    private LaneRuntime horizontalLane;
    private int nextPatternIndex;
    private float elapsedTime;

    public event Action<RhythmDirection, NoteJudgement> JudgmentResolved;

    // 씬 오브젝트를 찾고 레인과 방향 버튼을 연결합니다.
    private void Awake()
    {
        if (!TryConfigureScene())
            enabled = false;
    }

    // 패턴 시각에 맞춰 노트를 생성하고 PC 방향키 입력을 처리합니다.
    private void Update()
    {
        elapsedTime += Time.deltaTime;
        ReadKeyboardInput();
        SpawnScheduledNotes();
    }

    // 버튼에 등록한 입력 함수를 해제해 씬 전환 후 중복 입력을 막습니다.
    private void OnDestroy()
    {
        foreach (ButtonBinding binding in buttonBindings)
            binding.Button.onClick.RemoveListener(binding.Listener);
    }

    // 씬의 레인, 캐릭터, 점수 관리자, 방향 버튼을 찾아 연결합니다.
    private bool TryConfigureScene()
    {
        Transform tracks = transform.Find("ArrowArea/Tracks");
        if (tracks == null)
        {
            Debug.LogError("RhythmGameController could not find ArrowArea/Tracks.", this);
            return false;
        }

        if (!TryBuildLane(tracks, "LaneLeft", "SnakeLayer/SnakeLeft/SnakeImage", out verticalLane) ||
            !TryBuildLane(tracks, "LaneRight", "SnakeLayer/SnakeRight/SnakeImage", out horizontalLane))
        {
            return false;
        }

        if (notePrefab == null)
        {
            Debug.LogError("RhythmGameController requires a note prefab.", this);
            return false;
        }

        if (scoreManager == null)
            scoreManager = FindAnyObjectByType<RhythmScoreManager>();

        if (scoreManager == null)
        {
            Debug.LogError("RhythmGameController could not find a RhythmScoreManager.", this);
            return false;
        }

        Transform controllerArrows = transform.Find("ArrowArea/ControllerArrows");
        if (controllerArrows == null)
        {
            Debug.LogError("RhythmGameController could not find ArrowArea/ControllerArrows.", this);
            return false;
        }

        foreach (RhythmDirection direction in Enum.GetValues(typeof(RhythmDirection)))
        {
            if (!TryBindDirectionButton(controllerArrows, direction))
                return false;
        }

        if (pattern == null || pattern.Length == 0)
            pattern = CreateDefaultPattern();

        if (!ValidatePattern())
            return false;

        HideSampleNotes(verticalLane.Root);
        HideSampleNotes(horizontalLane.Root);
        return true;
    }

    // 레인 지점과 대응하는 캐릭터 이미지를 찾아 런타임 레인 정보를 만듭니다.
    private bool TryBuildLane(Transform tracks, string laneName, string characterPath, out LaneRuntime lane)
    {
        lane = null;
        Transform laneRoot = tracks.Find(laneName);
        Transform character = transform.Find(characterPath);
        if (laneRoot == null || character == null)
        {
            Debug.LogError("RhythmGameController could not find " + laneName + " or " + characterPath + ".", this);
            return false;
        }

        Transform spawnPoint = laneRoot.Find("SpawnPoint");
        Transform hitPoint = laneRoot.Find("HitPoint");
        Transform despawnPoint = laneRoot.Find("DespawnPoint");
        Image characterImage = character.GetComponent<Image>();
        if (spawnPoint == null || hitPoint == null || despawnPoint == null || characterImage == null)
        {
            Debug.LogError(laneName + " requires SpawnPoint, HitPoint, DespawnPoint, and a character Image.", laneRoot);
            return false;
        }

        lane = new LaneRuntime
        {
            Root = laneRoot,
            SpawnPoint = spawnPoint,
            HitPoint = hitPoint,
            DespawnPoint = despawnPoint,
            CharacterImage = characterImage,
            CharacterBaseScale = characterImage.transform.localScale,
            CharacterBaseColor = characterImage.color
        };
        return true;
    }

    // 방향 타깃 이미지에 모바일 클릭 입력과 방향별 노트 그림을 연결합니다.
    private bool TryBindDirectionButton(Transform controllerArrows, RhythmDirection direction)
    {
        Transform target = controllerArrows.Find("Target" + direction);
        Image image = target != null ? target.GetComponent<Image>() : null;
        if (image == null)
        {
            Debug.LogError("RhythmGameController could not find the Target" + direction + " image.", controllerArrows);
            return false;
        }

        Button button = target.GetComponent<Button>();
        if (button == null)
            button = target.gameObject.AddComponent<Button>();

        image.raycastTarget = true;
        button.targetGraphic = image;
        button.transition = Selectable.Transition.None;
        button.interactable = true;

        UnityAction listener = () => OnDirectionPressed(direction);
        button.onClick.AddListener(listener);
        buttonBindings.Add(new ButtonBinding { Button = button, Listener = listener });
        directionImages.Add(direction, image);
        return true;
    }

    // 패턴의 생성 시각이 유효하고 오름차순인지 검사합니다.
    private bool ValidatePattern()
    {
        float previousSpawnTime = -1f;
        for (int index = 0; index < pattern.Length; index++)
        {
            NotePatternEntry entry = pattern[index];
            if (entry == null || entry.spawnTime < 0f ||
                float.IsNaN(entry.spawnTime) || float.IsInfinity(entry.spawnTime) ||
                entry.spawnTime < previousSpawnTime ||
                !Enum.IsDefined(typeof(RhythmDirection), entry.direction))
            {
                Debug.LogError("RhythmGameController pattern entries must have valid, ascending spawn times and directions.", this);
                return false;
            }

            previousSpawnTime = entry.spawnTime;
        }

        return true;
    }

    // 씬에 배치된 미리보기 노트가 생성 노트와 겹치지 않게 숨깁니다.
    private static void HideSampleNotes(Transform laneRoot)
    {
        for (int index = 0; index < laneRoot.childCount; index++)
        {
            Transform child = laneRoot.GetChild(index);
            if (child.name.StartsWith("RhytmArrow", StringComparison.Ordinal))
                child.gameObject.SetActive(false);
        }
    }

    // 편집기에서 패턴을 지정하지 않은 경우 사용할 테스트용 패턴을 만듭니다.
    private static NotePatternEntry[] CreateDefaultPattern()
    {
        return new[]
        {
            new NotePatternEntry { spawnTime = 0f, direction = RhythmDirection.Down },
            new NotePatternEntry { spawnTime = 0.8f, direction = RhythmDirection.Right },
            new NotePatternEntry { spawnTime = 1.6f, direction = RhythmDirection.Up },
            new NotePatternEntry { spawnTime = 2.4f, direction = RhythmDirection.Left },
            new NotePatternEntry { spawnTime = 3.2f, direction = RhythmDirection.Down },
            new NotePatternEntry { spawnTime = 4f, direction = RhythmDirection.Left },
            new NotePatternEntry { spawnTime = 4.8f, direction = RhythmDirection.Up },
            new NotePatternEntry { spawnTime = 5.6f, direction = RhythmDirection.Right },
            new NotePatternEntry { spawnTime = 6.4f, direction = RhythmDirection.Down },
            new NotePatternEntry { spawnTime = 7.2f, direction = RhythmDirection.Left },
            new NotePatternEntry { spawnTime = 8f, direction = RhythmDirection.Up },
            new NotePatternEntry { spawnTime = 8.8f, direction = RhythmDirection.Right }
        };
    }

    // 키보드 방향키 입력을 모바일 버튼과 같은 판정 흐름으로 전달합니다.
    private void ReadKeyboardInput()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
            return;

        if (keyboard.upArrowKey.wasPressedThisFrame)
            OnDirectionPressed(RhythmDirection.Up);
        if (keyboard.downArrowKey.wasPressedThisFrame)
            OnDirectionPressed(RhythmDirection.Down);
        if (keyboard.leftArrowKey.wasPressedThisFrame)
            OnDirectionPressed(RhythmDirection.Left);
        if (keyboard.rightArrowKey.wasPressedThisFrame)
            OnDirectionPressed(RhythmDirection.Right);
    }

    // 생성 시각이 지난 패턴 항목을 현재 프레임에 생성합니다.
    private void SpawnScheduledNotes()
    {
        while (nextPatternIndex < pattern.Length &&
               elapsedTime >= pattern[nextPatternIndex].spawnTime)
        {
            SpawnNote(pattern[nextPatternIndex]);
            nextPatternIndex++;
        }
    }

    // 방향에 맞는 레인에서 노트를 생성하고 이동 정보를 초기화합니다.
    private void SpawnNote(NotePatternEntry entry)
    {
        LaneRuntime lane = GetLane(entry.direction);
        GameObject noteObject = Instantiate(notePrefab, lane.Root, false);
        noteObject.name = "RuntimeNote_" + entry.direction;

        RectTransform noteTransform = noteObject.GetComponent<RectTransform>();
        Image noteImage = noteObject.GetComponent<Image>();
        if (noteTransform == null || noteImage == null)
        {
            Debug.LogError("The rhythm note prefab requires a RectTransform and Image.", noteObject);
            Destroy(noteObject);
            return;
        }

        noteTransform.sizeDelta = noteSize;
        noteTransform.localScale = Vector3.one;
        noteTransform.localRotation = GetNoteRotation(entry.direction);
        noteImage.raycastTarget = false;

        RhythmNote note = noteObject.GetComponent<RhythmNote>();
        if (note == null)
            note = noteObject.AddComponent<RhythmNote>();

        if (!note.Initialize(
                entry.direction,
                lane.Root,
                lane.SpawnPoint,
                lane.HitPoint,
                lane.DespawnPoint,
                noteSpeed))
        {
            Destroy(noteObject);
            return;
        }

        note.PassedDespawn += OnNotePassedDespawn;
        activeNotes.Add(note);
    }

    // Arrow 1은 아래쪽을 기본 방향으로 하므로 방향별 회전을 적용합니다.
    private static Quaternion GetNoteRotation(RhythmDirection direction)
    {
        switch (direction)
        {
            case RhythmDirection.Down:
                return Quaternion.Euler(0f, 0f, 0f);
            case RhythmDirection.Right:
                return Quaternion.Euler(0f, 0f, 90f);
            case RhythmDirection.Up:
                return Quaternion.Euler(0f, 0f, 180f);
            case RhythmDirection.Left:
                return Quaternion.Euler(0f, 0f, -90f);
            default:
                throw new ArgumentOutOfRangeException(nameof(direction), direction, null);
        }
    }

    // 입력 방향에 맞는 레인에서 가장 판정선에 가까운 노트를 판정합니다.
    private void OnDirectionPressed(RhythmDirection direction)
    {
        LaneRuntime lane = GetLane(direction);
        RhythmNote closestNote = null;
        float closestDifference = float.PositiveInfinity;

        foreach (RhythmNote note in activeNotes)
        {
            if (note == null || note.Lane != lane.Root)
                continue;

            float difference = Mathf.Abs(note.SecondsUntilHit);
            if (difference < closestDifference)
            {
                closestDifference = difference;
                closestNote = note;
            }
        }

        if (closestNote == null)
            return;

        NoteJudgement judgement;
        if (closestNote.Direction != direction || closestDifference > goodWindow)
            judgement = NoteJudgement.Miss;
        else if (closestDifference <= perfectWindow)
            judgement = NoteJudgement.Perfect;
        else
            judgement = NoteJudgement.Good;

        RhythmDirection noteDirection = closestNote.Direction;
        RemoveNote(closestNote);
        ResolveJudgement(noteDirection, judgement);
    }

    // 레인 위치에 따라 세로 화살표와 가로 화살표 입력을 나눕니다.
    private LaneRuntime GetLane(RhythmDirection direction)
    {
        return direction == RhythmDirection.Up || direction == RhythmDirection.Down
            ? verticalLane
            : horizontalLane;
    }

    // 노트가 판정선을 지나 레인 끝에 도달하면 자동 Miss로 처리합니다.
    private void OnNotePassedDespawn(RhythmNote note)
    {
        if (note == null || !activeNotes.Remove(note))
            return;

        note.PassedDespawn -= OnNotePassedDespawn;
        RhythmDirection direction = note.Direction;
        Destroy(note.gameObject);
        ResolveJudgement(direction, NoteJudgement.Miss);
    }

    // 선택되거나 만료된 노트를 목록에서 제거합니다.
    private void RemoveNote(RhythmNote note)
    {
        if (!activeNotes.Remove(note))
            return;

        note.PassedDespawn -= OnNotePassedDespawn;
        Destroy(note.gameObject);
    }

    // 점수 UI를 갱신하고 외부 연결용 판정 이벤트와 캐릭터 반응을 실행합니다.
    private void ResolveJudgement(RhythmDirection direction, NoteJudgement judgement)
    {
        scoreManager.ApplyJudgement(judgement);
        PlayCharacterReactions(judgement);
        JudgmentResolved?.Invoke(direction, judgement);
    }

    // 판정 결과에 따라 양쪽 캐릭터의 반응 애니메이션을 실행합니다.
    private void PlayCharacterReactions(NoteJudgement judgement)
    {
        PlayCharacterReaction(verticalLane, judgement);
        PlayCharacterReaction(horizontalLane, judgement);
    }

    // 같은 캐릭터에 진행 중인 반응이 있으면 교체하고 새 반응을 시작합니다.
    private void PlayCharacterReaction(LaneRuntime lane, NoteJudgement judgement)
    {
        if (lane.CharacterReaction != null)
            StopCoroutine(lane.CharacterReaction);

        lane.CharacterReaction = StartCoroutine(AnimateCharacter(lane, judgement));
    }

    // 캐릭터를 잠깐 확대하고 판정 색상으로 표시한 뒤 원래 모습으로 되돌립니다.
    private IEnumerator AnimateCharacter(LaneRuntime lane, NoteJudgement judgement)
    {
        Color reactionColor;
        switch (judgement)
        {
            case NoteJudgement.Perfect:
                reactionColor = new Color(0.65f, 1f, 0.7f, lane.CharacterBaseColor.a);
                break;
            case NoteJudgement.Good:
                reactionColor = new Color(1f, 0.9f, 0.55f, lane.CharacterBaseColor.a);
                break;
            default:
                reactionColor = new Color(1f, 0.55f, 0.55f, lane.CharacterBaseColor.a);
                break;
        }

        float duration = Mathf.Max(0.01f, characterReactionDuration);
        float elapsed = 0f;
        while (elapsed < duration)
        {
            float progress = elapsed / duration;
            float pulse = Mathf.Sin(progress * Mathf.PI);
            lane.CharacterImage.transform.localScale =
                lane.CharacterBaseScale * (1f + (characterReactionScale - 1f) * pulse);
            lane.CharacterImage.color = Color.Lerp(lane.CharacterBaseColor, reactionColor, pulse);
            elapsed += Time.deltaTime;
            yield return null;
        }

        lane.CharacterImage.transform.localScale = lane.CharacterBaseScale;
        lane.CharacterImage.color = lane.CharacterBaseColor;
        lane.CharacterReaction = null;
    }
}
