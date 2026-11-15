using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class CardGameFlowController : MonoBehaviour
{
    [Header("Game")]
    [SerializeField] private CardMatchingGame matchingGame;
    [SerializeField] private GameObject cardPrefab;
    [SerializeField] private Sprite cardBackSprite;
    [SerializeField] private Sprite[] cardFaceSprites;
    [SerializeField] private Sprite[] heartStateSprites;
    [SerializeField, Min(1)] private int initialPairCount = 4;
    [SerializeField, Min(1)] private int finalStage = 3;
    [SerializeField, Min(1f)] private float gameDuration = 90f;
    [SerializeField, Min(0)] private int pointsPerPair = 100;
    [SerializeField] private string mainMenuSceneName = "Main";

    private readonly List<CardView> cards = new List<CardView>();
    private readonly Image[] heartImages = new Image[3];
    private Canvas gameCanvas;
    private TMP_Text scoreText;
    private TMP_Text stageText;
    private TMP_Text timerText;
    private GameObject resultPanel;
    private float timeRemaining;
    private int stage;
    private int lives;
    private int score;
    private bool hasCrackedHeart;
    private bool isGameOver;

    private sealed class CardView
    {
        public Button Button;
        public Image RootImage;
        public Image FrontImage;
        public Image BackImage;
    }

    private void Awake()
    {
        if (!TryResolveSceneReferences())
        {
            enabled = false;
            return;
        }

        for (int index = 0; index < transform.childCount; index++)
        {
            if (!TryRegisterCard(transform.GetChild(index)))
            {
                enabled = false;
                return;
            }
        }
    }

    private void Start()
    {
        matchingGame.CardRevealed += OnCardRevealed;
        matchingGame.CardHidden += OnCardHidden;
        matchingGame.CardsMatched += OnCardsMatched;
        matchingGame.CardsMismatched += OnCardsMismatched;
        matchingGame.GameCompleted += OnStageCompleted;

        StartNewGame();
    }

    private void Update()
    {
        if (isGameOver)
            return;

        timeRemaining = Mathf.Max(0f, timeRemaining - Time.deltaTime);
        UpdateTimerText();

        if (timeRemaining <= 0f)
            FinishGame(false);
    }

    private void OnDestroy()
    {
        if (matchingGame == null)
            return;

        matchingGame.CardRevealed -= OnCardRevealed;
        matchingGame.CardHidden -= OnCardHidden;
        matchingGame.CardsMatched -= OnCardsMatched;
        matchingGame.CardsMismatched -= OnCardsMismatched;
        matchingGame.GameCompleted -= OnStageCompleted;
    }

    private bool TryResolveSceneReferences()
    {
        if (matchingGame == null)
            matchingGame = GetComponent<CardMatchingGame>();

        gameCanvas = GetComponentInParent<Canvas>();
        if (matchingGame == null || gameCanvas == null)
        {
            Debug.LogError("CardGameFlowController requires a CardMatchingGame and a parent Canvas.", this);
            return false;
        }

        TMP_Text[] textComponents = gameCanvas.GetComponentsInChildren<TMP_Text>(true);
        foreach (TMP_Text textComponent in textComponents)
        {
            switch (textComponent.name)
            {
                case "ScoreText":
                    scoreText = textComponent;
                    break;
                case "StageText":
                    stageText = textComponent;
                    break;
                case "TimerText":
                    timerText = textComponent;
                    break;
            }
        }

        Transform hearts = gameCanvas.transform.Find("HUD/Hearts");
        for (int index = 0; index < heartImages.Length; index++)
        {
            Transform heart = hearts != null ? hearts.Find("heart" + (index + 1)) : null;
            heartImages[index] = heart != null ? heart.GetComponent<Image>() : null;
        }

        if (scoreText == null || stageText == null || timerText == null ||
            heartImages[0] == null || heartImages[1] == null || heartImages[2] == null)
        {
            Debug.LogError("CardGameFlowController could not find the score, stage, timer, and three heart UI elements.", this);
            return false;
        }

        int requiredPairCount = initialPairCount + finalStage - 1;
        if (cardPrefab == null || cardBackSprite == null ||
            cardFaceSprites == null || cardFaceSprites.Length < requiredPairCount ||
            heartStateSprites == null || heartStateSprites.Length < 3)
        {
            Debug.LogError("CardGameFlowController is missing a card prefab or required card/heart sprites.", this);
            return false;
        }

        return true;
    }

    private bool TryRegisterCard(Transform cardTransform)
    {
        Button button = cardTransform.GetComponent<Button>();
        Image rootImage = cardTransform.GetComponent<Image>();
        Transform front = cardTransform.Find("Front");
        Transform back = cardTransform.Find("Back");

        if (button == null || rootImage == null || front == null || back == null)
        {
            Debug.LogError("Every card must have a Button, root Image, Front image, and Back image.", cardTransform);
            return false;
        }

        Image frontImage = front.GetComponent<Image>();
        Image backImage = back.GetComponent<Image>();
        if (frontImage == null || backImage == null)
        {
            Debug.LogError("Every card's Front and Back objects must have an Image component.", cardTransform);
            return false;
        }

        rootImage.enabled = true;
        rootImage.raycastTarget = true;
        rootImage.sprite = cardBackSprite;
        button.targetGraphic = rootImage;
        backImage.sprite = cardBackSprite;
        frontImage.raycastTarget = false;
        frontImage.preserveAspect = true;
        backImage.raycastTarget = false;

        int cardIndex = cards.Count;
        button.onClick.AddListener(() => SelectCard(cardIndex));
        cards.Add(new CardView
        {
            Button = button,
            RootImage = rootImage,
            FrontImage = frontImage,
            BackImage = backImage
        });

        return true;
    }

    private void StartNewGame()
    {
        if (resultPanel != null)
            Destroy(resultPanel);

        isGameOver = false;
        stage = 1;
        lives = heartImages.Length;
        score = 0;
        hasCrackedHeart = false;
        timeRemaining = gameDuration;

        UpdateScoreText();
        UpdateStageText();
        UpdateTimerText();
        UpdateHearts();
        InitializeStage();
    }

    private void InitializeStage()
    {
        int pairCount = initialPairCount + stage - 1;
        int cardCount = pairCount * 2;

        while (cards.Count < cardCount)
        {
            GameObject cardObject = Instantiate(cardPrefab, transform, false);
            if (!TryRegisterCard(cardObject.transform))
            {
                cardObject.SetActive(false);
                FinishGame(false);
                return;
            }
        }

        for (int index = 0; index < cards.Count; index++)
        {
            bool active = index < cardCount;
            CardView card = cards[index];
            card.Button.gameObject.SetActive(active);
            card.Button.interactable = active;

            if (!active)
                continue;

            int pairId = index < cardCount ? GetPairIdForCard(index, pairCount) : 0;
            card.FrontImage.sprite = cardFaceSprites[pairId];
            SetCardFace(index, false);
        }

        if (!matchingGame.InitializePairs(pairCount))
        {
            Debug.LogError("The card matching board could not be initialized.", this);
            FinishGame(false);
        }
        else
        {
            for (int index = 0; index < cardCount; index++)
                cards[index].FrontImage.sprite = cardFaceSprites[matchingGame.PairIds[index]];
        }
    }

    private static int GetPairIdForCard(int cardIndex, int pairCount)
    {
        return cardIndex % pairCount;
    }

    private void SelectCard(int cardIndex)
    {
        if (isGameOver)
            return;

        matchingGame.SelectCard(cardIndex);
    }

    private void OnCardRevealed(int cardIndex)
    {
        SetCardFace(cardIndex, true);
    }

    private void OnCardHidden(int cardIndex)
    {
        if (cardIndex < cards.Count)
            SetCardFace(cardIndex, false);

        if (!isGameOver && cardIndex < cards.Count)
            cards[cardIndex].Button.interactable = true;
    }

    private void OnCardsMatched(int firstIndex, int secondIndex)
    {
        score += pointsPerPair;
        UpdateScoreText();
        cards[firstIndex].Button.interactable = false;
        cards[secondIndex].Button.interactable = false;

        if (hasCrackedHeart)
        {
            hasCrackedHeart = false;
            UpdateHearts();
        }
    }

    private void OnCardsMismatched(int firstIndex, int secondIndex)
    {
        if (hasCrackedHeart)
        {
            lives--;
            hasCrackedHeart = false;
        }
        else
        {
            hasCrackedHeart = true;
        }

        UpdateHearts();

        if (lives <= 0)
            FinishGame(false);
    }

    private void OnStageCompleted()
    {
        if (isGameOver)
            return;

        if (stage >= finalStage)
        {
            FinishGame(true);
            return;
        }

        stage++;
        UpdateStageText();
        InitializeStage();
    }

    private void UpdateHearts()
    {
        for (int index = 0; index < heartImages.Length; index++)
        {
            int state = index >= lives
                ? 2
                : hasCrackedHeart && index == lives - 1 ? 1 : 0;
            heartImages[index].sprite = heartStateSprites[state];
        }
    }

    private void UpdateScoreText()
    {
        scoreText.text = "점수 " + score;
    }

    private void UpdateStageText()
    {
        stageText.text = "스테이지 " + stage;
    }

    private void UpdateTimerText()
    {
        int seconds = Mathf.CeilToInt(timeRemaining);
        timerText.text = "남은 시간 " + (seconds / 60).ToString("00") + ":" + (seconds % 60).ToString("00");
    }

    private void SetCardFace(int cardIndex, bool revealed)
    {
        CardView card = cards[cardIndex];
        card.FrontImage.gameObject.SetActive(revealed);
        card.BackImage.gameObject.SetActive(!revealed);
    }

    private void FinishGame(bool success)
    {
        if (isGameOver)
            return;

        isGameOver = true;
        foreach (CardView card in cards)
            card.Button.interactable = false;

        ShowResultPanel(success);
    }

    private void ShowResultPanel(bool success)
    {
        resultPanel = new GameObject("GameResultPanel", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
        resultPanel.transform.SetParent(gameCanvas.transform, false);

        RectTransform panelRect = resultPanel.GetComponent<RectTransform>();
        panelRect.anchorMin = Vector2.zero;
        panelRect.anchorMax = Vector2.one;
        panelRect.offsetMin = Vector2.zero;
        panelRect.offsetMax = Vector2.zero;

        Image panelImage = resultPanel.GetComponent<Image>();
        panelImage.color = new Color(0f, 0f, 0f, 0.78f);
        panelImage.raycastTarget = true;

        TMP_Text title = CreateResultText(
            resultPanel.transform,
            success ? "게임 성공!\n최종 점수 " + score : "게임 실패\n최종 점수 " + score,
            new Vector2(0f, 100f),
            new Vector2(900f, 220f),
            48f);

        CreateResultButton(resultPanel.transform, "다시하기", new Vector2(-175f, -100f), StartNewGame);
        CreateResultButton(resultPanel.transform, "메인 메뉴", new Vector2(175f, -100f), ReturnToMainMenu);
    }

    private TMP_Text CreateResultText(Transform parent, string value, Vector2 position, Vector2 size, float fontSize)
    {
        GameObject textObject = new GameObject("ResultText", typeof(RectTransform), typeof(CanvasRenderer), typeof(TextMeshProUGUI));
        textObject.transform.SetParent(parent, false);

        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.anchorMin = new Vector2(0.5f, 0.5f);
        rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;

        TMP_Text text = textObject.GetComponent<TMP_Text>();
        text.font = scoreText.font;
        text.fontSize = fontSize;
        text.alignment = TextAlignmentOptions.Center;
        text.color = Color.white;
        text.text = value;
        return text;
    }

    private void CreateResultButton(Transform parent, string label, Vector2 position, Action onClick)
    {
        GameObject buttonObject = new GameObject(label, typeof(RectTransform), typeof(CanvasRenderer), typeof(Image), typeof(Button));
        buttonObject.transform.SetParent(parent, false);

        RectTransform buttonRect = buttonObject.GetComponent<RectTransform>();
        buttonRect.anchorMin = new Vector2(0.5f, 0.5f);
        buttonRect.anchorMax = new Vector2(0.5f, 0.5f);
        buttonRect.anchoredPosition = position;
        buttonRect.sizeDelta = new Vector2(280f, 80f);

        Image image = buttonObject.GetComponent<Image>();
        image.color = new Color(0.35f, 0.16f, 0.55f, 1f);
        Button button = buttonObject.GetComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(() => onClick());

        TMP_Text buttonText = CreateResultText(
            buttonObject.transform,
            label,
            Vector2.zero,
            buttonRect.sizeDelta,
            30f);
        buttonText.raycastTarget = false;
    }

    private void ReturnToMainMenu()
    {
        SceneManager.LoadScene(mainMenuSceneName);
    }
}
