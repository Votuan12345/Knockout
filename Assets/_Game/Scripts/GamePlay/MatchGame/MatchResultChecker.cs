using System.Collections.Generic;
using Game.Penguin;
using Sirenix.OdinInspector;
using UnityEngine;
using System;

public enum MatchResult
{
    None,
    PlayerWin,
    PlayerLose
}

public class MatchResultChecker : MonoBehaviour
{
    private readonly List<PenguinNpcController> npcs = new List<PenguinNpcController>();
    private PenguinPlayerController player;

    public event Action<MatchResult> OnResultChanged;
    
    public void Init(IReadOnlyList<PenguinNpcController> penguinNpcs, PenguinPlayerController penguinPlayerController)
    {
        this.npcs.AddRange(penguinNpcs);
        this.player = penguinPlayerController;
        
        player.OnDeath += HandlePlayerDeath;
        
        foreach (var npc in npcs)
            npc.OnDeath += HandleNpcDeath;
    }
    
    private void HandlePlayerDeath()
    {
        OnResultChanged?.Invoke(MatchResult.PlayerLose);
    }
    
    [Button("Check Win/Lose")]
    private void HandleNpcDeath()
    {
        bool allDead = true;
        foreach (var npc in npcs)
            if (npc.IsAlive) { allDead = false; break; }

        if (allDead)
        {
            if (player.IsAlive)
            {
                OnResultChanged?.Invoke(MatchResult.PlayerWin);
            }
            else OnResultChanged?.Invoke(MatchResult.PlayerLose);
        }
    }
    
    public MatchResult CheckResult()
    {
        if (!player.IsAlive) return MatchResult.PlayerLose;

        bool checkNpcDead = true;
        
        foreach (var npc in npcs)
        {
            if(!npc.gameObject.activeSelf) continue;
            
            if (npc.IsAlive)
            {
                checkNpcDead = false;
            }
            else npc.gameObject.SetActive(false);
        }
        
        if(checkNpcDead)  return MatchResult.PlayerWin;
        
        return MatchResult.None;
    }

    public void OnDisable()
    {
        player.OnDeath -= HandlePlayerDeath;
        foreach (var npc in npcs)
            npc.OnDeath -= HandleNpcDeath;
    }

    [Button("Find Penguins")]
    private void FindNpcs()
    {
        npcs.Clear();
        npcs.AddRange(FindObjectsOfType<PenguinNpcController>());
        
        player = FindObjectOfType<PenguinPlayerController>();
    }
}