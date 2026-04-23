using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BoosterRuntimeData
{
    [SerializeField] private List<string> unlockedIds = new();
    [SerializeField] private int totalWins = 0;

    private HashSet<string> _unlockSet;

    public int TotalWins => totalWins;

    public void Init()
    {
        _unlockSet = new HashSet<string>(unlockedIds);
    }

    public bool IsUnlocked(string id)
    {
        if (_unlockSet == null) Init();
        return _unlockSet.Contains(id);
    }

    public IReadOnlyList<string> UnlockedIds => unlockedIds;
    
    public bool SyncDefault(BoosterDatabaseSO database)
    {
        return SyncWithWins(database, totalWins);
    }
    
    public List<BoosterCardSO> OnWin(BoosterDatabaseSO database)
    {
        if (_unlockSet == null) Init();

        totalWins++;

        var newlyUnlocked = new List<BoosterCardSO>();

        foreach (var card in database.GetUnlockedCards(totalWins))
        {
            if (_unlockSet.Add(card.id))
            {
                unlockedIds.Add(card.id);
                newlyUnlocked.Add(card);
            }
        }

        return newlyUnlocked;
    }

    public List<BoosterCardSO> OnUnlockedAll(BoosterDatabaseSO database)
    {
        if (_unlockSet == null) Init();

        totalWins = 100;
        
        var newlyUnlocked = new List<BoosterCardSO>();

        foreach (var card in database.GetAllUnlockedCards())
        {
            if (_unlockSet.Add(card.id))
            {
                unlockedIds.Add(card.id);
                newlyUnlocked.Add(card);
            }
        }
        
        return newlyUnlocked;
    }

    // =============================================
    // Internal
    // =============================================

    private bool SyncWithWins(BoosterDatabaseSO database, int wins)
    {
        if (_unlockSet == null) Init();

        bool changed = false;
        foreach (var card in database.GetUnlockedCards(wins))
        {
            if (_unlockSet.Add(card.id))
            {
                unlockedIds.Add(card.id);
                changed = true;
            }
        }
        return changed;
    }
}