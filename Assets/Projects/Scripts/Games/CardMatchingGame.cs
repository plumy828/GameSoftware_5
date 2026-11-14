using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using UnityEngine;

public enum CardSelectionResult
{
    NotInitialized,
    FirstCardRevealed,
    Matched,
    Mismatched,
    InvalidIndex,
    AlreadyRevealed,
    InputLocked,
    GameCompleted
}

public class CardMatchingGame : MonoBehaviour
{
    [SerializeField, Min(0f)] private float mismatchRevealDuration = 0.8f;

    private ReadOnlyCollection<int> pairIds;
    private bool[] matchedCards;
    private int firstSelectedIndex = -1;
    private int matchedPairCount;
    private bool isResolvingMismatch;

    public event Action<IReadOnlyList<int>> BoardInitialized;
    public event Action<int> CardRevealed;
    public event Action<int> CardHidden;
    public event Action<int, int> CardsMatched;
    public event Action<int, int> CardsMismatched;
    public event Action GameCompleted;

    public IReadOnlyList<int> PairIds => pairIds;
    public int TotalPairCount => pairIds == null ? 0 : pairIds.Count / 2;
    public int MatchedPairCount => matchedPairCount;
    public bool IsGameComplete => pairIds != null && matchedPairCount == TotalPairCount;
    public bool IsInputLocked => isResolvingMismatch;

    public bool Initialize(IReadOnlyList<int> cardPairIds)
    {
        if (!TryCopyAndValidatePairIds(cardPairIds, out int[] shuffledIds))
            return false;

        StopAllCoroutines();
        Shuffle(shuffledIds);

        pairIds = Array.AsReadOnly(shuffledIds);
        matchedCards = new bool[shuffledIds.Length];
        firstSelectedIndex = -1;
        matchedPairCount = 0;
        isResolvingMismatch = false;

        BoardInitialized?.Invoke(pairIds);
        return true;
    }

    public bool InitializePairs(int pairCount)
    {
        if (pairCount <= 0)
        {
            Debug.LogError("CardMatchingGame requires at least one pair.", this);
            return false;
        }

        int[] cardPairIds = new int[pairCount * 2];
        for (int pairIndex = 0; pairIndex < pairCount; pairIndex++)
        {
            cardPairIds[pairIndex * 2] = pairIndex;
            cardPairIds[pairIndex * 2 + 1] = pairIndex;
        }

        return Initialize(cardPairIds);
    }

    public CardSelectionResult SelectCard(int cardIndex)
    {
        if (pairIds == null || matchedCards == null)
            return CardSelectionResult.NotInitialized;

        if (cardIndex < 0 || cardIndex >= pairIds.Count)
            return CardSelectionResult.InvalidIndex;

        if (IsGameComplete)
            return CardSelectionResult.GameCompleted;

        if (isResolvingMismatch)
            return CardSelectionResult.InputLocked;

        if (matchedCards[cardIndex] || cardIndex == firstSelectedIndex)
            return CardSelectionResult.AlreadyRevealed;

        CardRevealed?.Invoke(cardIndex);

        if (firstSelectedIndex < 0)
        {
            firstSelectedIndex = cardIndex;
            return CardSelectionResult.FirstCardRevealed;
        }

        int firstIndex = firstSelectedIndex;
        firstSelectedIndex = -1;

        if (pairIds[firstIndex] == pairIds[cardIndex])
        {
            matchedCards[firstIndex] = true;
            matchedCards[cardIndex] = true;
            matchedPairCount++;
            CardsMatched?.Invoke(firstIndex, cardIndex);

            if (IsGameComplete)
                GameCompleted?.Invoke();

            return CardSelectionResult.Matched;
        }

        isResolvingMismatch = true;
        CardsMismatched?.Invoke(firstIndex, cardIndex);
        StartCoroutine(HideMismatchedCards(firstIndex, cardIndex));
        return CardSelectionResult.Mismatched;
    }

    private bool TryCopyAndValidatePairIds(IReadOnlyList<int> source, out int[] copiedIds)
    {
        copiedIds = null;
        if (source == null || source.Count < 2 || source.Count % 2 != 0)
        {
            Debug.LogError("CardMatchingGame requires an even number of cards and at least one pair.", this);
            return false;
        }

        copiedIds = new int[source.Count];
        Dictionary<int, int> counts = new Dictionary<int, int>();
        for (int index = 0; index < source.Count; index++)
        {
            int pairId = source[index];
            copiedIds[index] = pairId;
            counts.TryGetValue(pairId, out int count);
            counts[pairId] = count + 1;
        }

        foreach (KeyValuePair<int, int> entry in counts)
        {
            if (entry.Value != 2)
            {
                Debug.LogError($"Card pair ID {entry.Key} must occur exactly twice.", this);
                copiedIds = null;
                return false;
            }
        }

        return true;
    }

    private IEnumerator HideMismatchedCards(int firstIndex, int secondIndex)
    {
        yield return new WaitForSeconds(mismatchRevealDuration);

        CardHidden?.Invoke(firstIndex);
        CardHidden?.Invoke(secondIndex);
        isResolvingMismatch = false;
    }

    private static void Shuffle(int[] values)
    {
        for (int index = values.Length - 1; index > 0; index--)
        {
            int swapIndex = UnityEngine.Random.Range(0, index + 1);
            int value = values[index];
            values[index] = values[swapIndex];
            values[swapIndex] = value;
        }
    }
}
