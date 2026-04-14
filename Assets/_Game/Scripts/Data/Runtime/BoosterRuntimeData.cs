using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class BoosterRuntimeData
{
    [SerializeField] private List<string> unlockedIds = new();

    private HashSet<string> _unlockSet;
    
    public void Init()
    {
        _unlockSet = new HashSet<string>(unlockedIds);
    }

    public bool IsUnlocked(string id)
    {
        if (_unlockSet == null) Init();
        return _unlockSet != null && _unlockSet.Contains(id);
    }

    public void Unlock(string id)
    {
        if (_unlockSet == null) Init();
        if (_unlockSet != null && _unlockSet.Add(id))
            unlockedIds.Add(id);
    }

    public IReadOnlyList<string> UnlockedIds => unlockedIds;
    
    public bool SyncWithLevel(BoosterDatabaseSO database, int currentLevel)
    {
        if (_unlockSet == null) Init();

        bool changed = false;
        foreach (var card in database.GetUnlockedCards(currentLevel))
        {
            if (_unlockSet != null && _unlockSet.Add(card.id))
            {
                unlockedIds.Add(card.id);
                changed = true;
            }
        }
        return changed;
    }
}