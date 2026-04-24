using System.Collections.Generic;
using UnityEngine;

public class RerollSystem
{
    private readonly HashSet<BoosterCardSO> _shownThisTurn = new();
    private readonly HashSet<BoosterCardSO> _usedThisTurn  = new();

    private bool _usedFreeReroll;
    private int  _bonusRerolls;

    public bool CanReroll => !_usedFreeReroll || _bonusRerolls > 0;

    // =============================================
    // Reset
    // =============================================

    public void ResetForNewTurn()
    {
        _shownThisTurn.Clear();
        _usedThisTurn.Clear();
    }

    public void ResetForNewMatch()
    {
        //_usedFreeReroll = false;
        
        // luon luon ads
        _usedFreeReroll = true;
        _bonusRerolls   = 0;
        _shownThisTurn.Clear();
        _usedThisTurn.Clear();
    }

    // =============================================
    // Reroll
    // =============================================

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
        
        _shownThisTurn.Clear();
        return true;
    }

    public void AddBonusReroll() => _bonusRerolls++;

    // =============================================
    // Get Cards
    // =============================================
    
    public List<BoosterCardSO> GetDisplayCards(
        IReadOnlyList<BoosterCardSO> allUnlocked,
        int displayCount = 3)
    {
        var validPool = BuildValidPool(allUnlocked);

        if (validPool.Count == 0) return new List<BoosterCardSO>();
        
        if (validPool.Count <= displayCount)
        {
            MarkShown(validPool);
            return new List<BoosterCardSO>(validPool);
        }

        var fresh = new List<BoosterCardSO>(); 
        var seen  = new List<BoosterCardSO>(); 

        foreach (var card in validPool)
        {
            if (_shownThisTurn.Contains(card)) seen.Add(card);
            else fresh.Add(card);
        }

        Shuffle(fresh);
        Shuffle(seen);

        var result = new List<BoosterCardSO>();
        
        if (fresh.Count > 0)
        {
            result.Add(fresh[0]);
            fresh.RemoveAt(0);
        }
        
        var remaining = new List<BoosterCardSO>(fresh);
        remaining.AddRange(seen);

        foreach (var card in remaining)
        {
            if (result.Count >= displayCount) break;
            result.Add(card);
        }

        MarkShown(result);
        return result;
    }
    
    public void MarkUsed(BoosterCardSO card)
    {
        if (card != null) _usedThisTurn.Add(card);
    }

    // =============================================
    // Internal
    // =============================================

    private List<BoosterCardSO> BuildValidPool(IReadOnlyList<BoosterCardSO> allUnlocked)
    {
        var pool = new List<BoosterCardSO>();
        foreach (var card in allUnlocked)
        {
            if (!_usedThisTurn.Contains(card))
                pool.Add(card);
        }
        return pool;
    }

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