using System.Collections.Generic;
using UnityEngine;

public class RerollSystem
{
    private bool _usedFreeReroll;
    private int  _bonusRerolls; 
    
    private readonly HashSet<BoosterCardSO> _shownCards = new();

    public bool CanReroll => !_usedFreeReroll || _bonusRerolls > 0;

    // =============================================
    // Public API
    // =============================================
    
    public void ResetForNewTurn()
    {
        _usedFreeReroll = false;
    }
    
    public void ResetForNewMatch()
    {
        _usedFreeReroll = false;
        _bonusRerolls   = 0;
        _shownCards.Clear();
    }

    public void AddBonusReroll()
    {
        _bonusRerolls++;
    }
    
    public bool TryReroll()
    {
        if (_usedFreeReroll)
        {
            if (_bonusRerolls <= 0) return false;
            _bonusRerolls--;
        }
        else
        {
            _usedFreeReroll = true;
        }
        return true;
    }
    
    public List<BoosterCardSO> GetDisplayCards(
        IReadOnlyList<BoosterCardSO> inventory,
        int displayCount = 3)
    {
        if (inventory.Count <= displayCount)
        {
            var all = new List<BoosterCardSO>(inventory);
            MarkShown(all);
            return all;
        }
        
        var freshCards = new List<BoosterCardSO>();
        var oldCards   = new List<BoosterCardSO>();

        foreach (var card in inventory)
        {
            if (_shownCards.Contains(card)) oldCards.Add(card);
            else freshCards.Add(card);
        }

        Shuffle(freshCards);
        Shuffle(oldCards);

        var result = new List<BoosterCardSO>();
        
        if (freshCards.Count > 0)
        {
            result.Add(freshCards[0]);
            freshCards.RemoveAt(0);
        }
        
        var remaining = new List<BoosterCardSO>(freshCards);
        remaining.AddRange(oldCards);

        foreach (var card in remaining)
        {
            if (result.Count >= displayCount) break;
            result.Add(card);
        }

        MarkShown(result);
        return result;
    }

    // =============================================
    // Internal
    // =============================================

    private void MarkShown(IEnumerable<BoosterCardSO> cards)
    {
        foreach (var c in cards) _shownCards.Add(c);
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