using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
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

    [Header("Game Result")]
    [SerializeField] private MinigameResultController resultController;

    private readonly List<CardView> cards = new List<CardView>();
    private readonly Image[] heartImages = new Image[3];
    private Canvas gameCanvas;
    private TMP_Text scoreText;
    private TMP_Text stageText;
    private TMP_Text timerText;
    private GridLayoutGroup cardGrid;
    private float timeRemaining;
    private int stage;
    private int lives;
    private int score;
    private bool hasCrackedHeart;
    private bool isGameOver;

    // 다른 스크립트에서도 게임 종료 점수를 받을 수 있도록 공개합니다.
    public event Action<int> GameFinished;
    public bool WasSuccessful { get; private set; }

    public int GetFinalScore()
    {
        return score;
    }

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
        cardGrid = GetComponent<GridLayoutGroup>();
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

        if (resultController == null)
        {
            Debug.LogError("MinigameResultController is not assigned.", this);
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
        rootImage.color = Color.clear;
        button.targetGraphic = rootImage;
        backImage.sprite = cardBackSprite;
        frontImage.raycastTarget = false;
        frontImage.preserveAspect = true;
        frontImage.rectTransform.anchorMin = Vector2.zero;
        frontImage.rectTransform.anchorMax = Vector2.one;
        frontImage.rectTransform.offsetMin = Vector2.zero;
        frontImage.rectTransform.offsetMax = Vector2.zero;
        AspectRatioFitter aspectRatioFitter =
            frontImage.GetComponent<AspectRatioFitter>() ??
            frontImage.gameObject.AddComponent<AspectRatioFitter>();
        aspectRatioFitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
        aspectRatioFitter.aspectRatio = 1f;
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
        isGameOver = false;
        WasSuccessful = false;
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

        UpdateCardGridLayout(cardCount);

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

    private void UpdateCardGridLayout(int cardCount)
    {
        if (cardGrid == null)
            return;

        const int rowCount = 2;
        int columnCount = Mathf.CeilToInt(cardCount / (float)rowCount);

        cardGrid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        cardGrid.constraintCount = columnCount;

        RectTransform gridRect = cardGrid.GetComponent<RectTransform>();
        float availableWidth = gridRect.rect.width -
            cardGrid.padding.left - cardGrid.padding.right -
            cardGrid.spacing.x * (columnCount - 1);
        float availableHeight = gridRect.rect.height -
            cardGrid.padding.top - cardGrid.padding.bottom -
            cardGrid.spacing.y * (rowCount - 1);

        if (availableWidth <= 0f || availableHeight <= 0f)
            return;

        float cardWidth = availableWidth / columnCount;
        float cardHeight = availableHeight / rowCount;
        cardWidth = Mathf.Min(cardWidth, cardHeight * (220f / 300f));
        cardHeight = cardWidth * (300f / 220f);

        cardGrid.cellSize = new Vector2(cardWidth, cardHeight);
        cardGrid.childAlignment = TextAnchor.MiddleCenter;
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
        WasSuccessful = success;

        foreach (CardView card in cards)
            card.Button.interactable = false;
        
        int finalScore = GetFinalScore();

        resultController.ShowResult(finalScore);

        GameFinished?.Invoke(finalScore);
    }
}
