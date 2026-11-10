using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StoryIntro : MonoBehaviour
{
    [Header("인트로 UI")]
    [SerializeField] private GameObject introRoot;
    [SerializeField] private Image backgroundImage;
    [SerializeField] private TMP_Text dialogueText;
    [SerializeField] private Button nextButton;
    [SerializeField] private TMP_Text nextButtonText;
    [SerializeField] private Button skipButton;

    [Header("장면 순서에 맞는 이미지")]
    [SerializeField] private Sprite coldMorning;
    [SerializeField] private Sprite classroom;
    [SerializeField] private Sprite eveningDesk;
    [SerializeField] private Sprite familyPhoto;
    [SerializeField] private Sprite magicCircus;

    [Header("게임 조작 스크립트 — 선택 사항")]
    [Tooltip(
        "인트로가 진행되는 동안 비활성화할 이동 및 상호작용 스크립트를 넣어 주세요."
    )]
    [SerializeField] private MonoBehaviour[] gameplayScripts;

    private readonly string[] lines =
    {
        "아… 춥다. 조금만 더 자고 싶다.",
        "그래도 학교는 가야지… 오늘도 똑같은 하루겠지.",

        "분명 듣고 있었는데… 무슨 말인지 하나도 모르겠다.",
        "물어보고 싶은데… 괜히 다들 쳐다볼까 봐 손이 안 올라간다.",

        "뭘 한 것도 없는 것 같은데, 왜 이렇게 지치지.",
        "집에 가고 싶다… 가족들이랑 밥 먹고, 별것 아닌 얘기도 하면서.",

        "어… 이 사진. 맨날 책상 위에 있었는데, 제대로 본 건 진짜 오랜만이네.",
        "이때 서커스 갔었지. 다 같이 엄청 웃었는데… 나도 저렇게 신났었구나.",

        "그때 이런 음악이 나왔던 것 같은데…",
        "어? 잠깐… 진짜 어디서 음악이 들리잖아?"
    };

    private Sprite[] pictures;
    private bool[] previousScriptStates;
    private int currentLine;
    private bool finished;

    private void Start()
    {
        // 필수 UI 연결 여부를 확인합니다.
        if (introRoot == null ||
            backgroundImage == null ||
            dialogueText == null ||
            nextButton == null ||
            nextButtonText == null ||
            skipButton == null)
        {
            Debug.LogError(
                "StoryIntro: Inspector에서 모든 UI 항목을 연결해 주세요.",
                this
            );

            enabled = false;
            return;
        }
        
        // 이미 스토리를 읽었다면 인트로 생략
        if (GameDataManager.Instance != null &&
            GameDataManager.Instance.CurrentData != null)
        {
            if (GameDataManager.Instance.CurrentData.HasSeenStoryIntro)
            {
                introRoot.SetActive(false);
                finished = true;

                Debug.Log("이미 읽은 스토리입니다. 인트로를 생략합니다.");
                return;
            }
        }
        else
        {
            Debug.LogError("게임 데이터가 없습니다.");
            return;
        }

        // 이야기 순서대로 이미지를 저장합니다.
        pictures = new Sprite[]
        {
            coldMorning,
            classroom,
            eveningDesk,
            familyPhoto,
            magicCircus
        };

        // 이미지가 모두 연결되어 있는지 확인합니다.
        foreach (Sprite picture in pictures)
        {
            if (picture == null)
            {
                Debug.LogError(
                    "StoryIntro: 이미지 다섯 장을 모두 연결해 주세요.",
                    this
                );

                enabled = false;
                return;
            }
        }

        // 게임 스크립트의 기존 활성화 상태를 저장합니다.
        int count = gameplayScripts == null
            ? 0
            : gameplayScripts.Length;

        previousScriptStates = new bool[count];

        // 인트로가 진행되는 동안 선택한 게임 스크립트를 비활성화합니다.
        for (int i = 0; i < count; i++)
        {
            MonoBehaviour script = gameplayScripts[i];

            if (script == null || script == this)
                continue;

            previousScriptStates[i] = script.enabled;
            script.enabled = false;
        }

        // 버튼 클릭 이벤트를 연결합니다.
        nextButton.onClick.AddListener(NextLine);
        skipButton.onClick.AddListener(FinishIntro);

        // 첫 번째 대사부터 인트로를 시작합니다.
        currentLine = 0;
        introRoot.SetActive(true);
        ShowLine();
    }

    private void ShowLine()
    {
        // 하나의 이미지에 두 개의 대사를 순서대로 표시합니다.
        backgroundImage.sprite = pictures[currentLine / 2];
        dialogueText.text = lines[currentLine];

        // 마지막 대사에서는 버튼 문구를 변경합니다.
        nextButtonText.text =
            currentLine == lines.Length - 1
                ? "start"
                : "next";
    }

    private void NextLine()
    {
        if (finished)
            return;

        // 다음 대사가 있으면 표시하고,
        // 마지막 대사까지 읽었으면 인트로를 종료합니다.
        if (currentLine < lines.Length - 1)
        {
            currentLine++;
            ShowLine();
        }
        else
        {
            FinishIntro();
        }
    }

    private void FinishIntro()
    {
        if (finished)
            return;

        finished = true;
        
        // 스토리 열람 완료 정보를 저장
        GameDataManager.Instance.CurrentData.MarkStoryIntroSeen();

        if (!GameDataManager.Instance.SaveGame(out string error))
        {
            Debug.LogError("스토리 열람 정보 저장 실패: " + error);
        }

        // 게임 스크립트를 인트로 시작 전 상태로 되돌립니다.
        for (int i = 0; i < previousScriptStates.Length; i++)
        {
            MonoBehaviour script = gameplayScripts[i];

            if (script != null && script != this)
            {
                script.enabled = previousScriptStates[i];
            }
        }

        // 다른 씬으로 이동하지 않고 인트로 UI만 숨깁니다.
        // 이미 열려 있는 메인 씬이 그대로 표시됩니다.
        introRoot.SetActive(false);
    }

    private void OnDestroy()
    {
        // 오브젝트가 제거될 때 버튼 이벤트 연결을 해제합니다.
        if (nextButton != null)
            nextButton.onClick.RemoveListener(NextLine);

        if (skipButton != null)
            skipButton.onClick.RemoveListener(FinishIntro);
    }
}
