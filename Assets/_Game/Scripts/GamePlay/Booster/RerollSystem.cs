using System.Collections.Generic;
using UnityEngine;

public class RerollSystem
{
    private readonly HashSet<BoosterCardSO> _shownThisTurn = new();

    // =============================================
    // Public API
    // =============================================

    public void ResetForNewMatch()
    {
        _shownThisTurn.Clear();
    }
    
    public List<BoosterCardSO> GetDisplayCards(
        IReadOnlyList<BoosterCardSO> availableCards,
        int displayCount = 3)
    {
        if (availableCards.Count == 0) return new List<BoosterCardSO>();
        
        if (availableCards.Count <= displayCount)
        {
            var all = new List<BoosterCardSO>(availableCards);
            MarkShown(all);
            return all;
        }

        var fresh = new List<BoosterCardSO>();
        var seen  = new List<BoosterCardSO>();

        foreach (var card in availableCards)
        {
            if (_shownThisTurn.Contains(card)) seen.Add(card);
            else fresh.Add(card);
        }

        Shuffle(fresh);
        Shuffle(seen);

        var result = new List<BoosterCardSO>();
        
        foreach (var c in fresh)
        {
            if (result.Count >= displayCount) break;
            result.Add(c);
        }
        
        foreach (var c in seen)
        {
            if (result.Count >= displayCount) break;
            result.Add(c);
        }

        MarkShown(result);
        return result;
    }
    
    public BoosterCardSO GetReplacementCard(
        IReadOnlyList<BoosterCardSO> availableCards,
        List<BoosterCardSO> currentDisplay)
    {
        foreach (var card in availableCards)
        {
            if (!currentDisplay.Contains(card))
            {
                MarkShown(new List<BoosterCardSO> { card });
                return card;
            }
        }
        return null;
    }

    // =============================================
    // Internal
    // =============================================

    private void MarkShown(IEnumerable<BoosterCardSO> cards)
    {
        foreach (var c in cards) _shownThisTurn.Add(c);
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}