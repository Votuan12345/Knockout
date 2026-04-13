using System.Collections.Generic;
using Game.Penguin;
using Sirenix.OdinInspector;
using UnityEngine;
using System;
using System.Threading;
using Cysharp.Threading.Tasks;

public enum MatchResult
{
    None,
    PlayerWin,
    PlayerLose,
    PlayerRevive
}

public class MatchResultChecker : MonoBehaviour
{
    private readonly List<PenguinNpcController> npcs = new List<PenguinNpcController>();
    private PenguinPlayerController player;
    private MatchGameController matchGameController;
    
    private CancellationTokenSource _checkCts;
    
    public event Action<MatchResult> OnResultChanged;
    
    public void Init(MatchGameController matchGameController, IReadOnlyList<PenguinNpcController> penguinNpcs, PenguinPlayerController penguinPlayerController)
    {
        this.matchGameController = matchGameController;
        this.npcs.AddRange(penguinNpcs);
        this.player = penguinPlayerController;
        
        player.OnDeath += HandlePlayerDeath;
        
        foreach (var npc in npcs)
            npc.OnDeath += HandleNpcDeath;
    }

    private void HandlePlayerDeath()
    {
        CancelPendingChecks();
        OnResultChanged?.Invoke(MatchResult.PlayerLose);
    }
    
    [Button("Check Win/Lose")]
    private void HandleNpcDeath()
    {
        if (matchGameController.Result != MatchResult.None) return;
        CheckWinCondition().Forget();
    }
    
    private async UniTaskVoid CheckWinCondition()
    {
        var token = GetOrCreateCheckToken();

        try
        {
            await UniTask.Delay(800, ignoreTimeScale: true, cancellationToken: token);
        }
        catch (OperationCanceledException)
        {
            return;
        }

        if (matchGameController.Result != MatchResult.None) return;
        
        GameLogger.Log("Check Win/Lose");
        
        if (!player.IsAlive)
        {
            CancelPendingChecks();
            OnResultChanged?.Invoke(MatchResult.PlayerLose);
            return;
        }

        bool allDead = true;
        foreach (var npc in npcs)
            if (npc.IsAlive) { allDead = false; break; }

        if (allDead)
        {
            CancelPendingChecks();
            OnResultChanged?.Invoke(MatchResult.PlayerWin);
        }
    }

    private void CancelPendingChecks()
    {
        if (_checkCts != null)
        {
            _checkCts.Cancel();
            _checkCts.Dispose();
            _checkCts = null;
        }
    }

    private CancellationToken GetOrCreateCheckToken()
    {
        if (_checkCts == null || _checkCts.IsCancellationRequested)
        {
            _checkCts?.Dispose();
            _checkCts = new CancellationTokenSource();
        }
        return _checkCts.Token;
    }
    
    public void OnDisable()
    {
        CancelPendingChecks();
        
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