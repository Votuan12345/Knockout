using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using Game.Player;
using Sirenix.OdinInspector;
using UnityEngine;

public class MatchGameController : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private CharacterPhase characterPhase;

    [SerializeField] private PenguinPhase penguinPhase;
    [SerializeField, ReadOnly] private ArenaController arena;
    [SerializeField] private MatchResultChecker resultChecker;
    [SerializeField] private ArenaShrinkSystem arenaShrinkSystem;
    [SerializeField] private GameObject playerCharacter;
    
    private CancellationTokenSource _cts;
    private MatchState currentState;
    private MatchResult _pendingResult = MatchResult.None;
    
    private int _turn = 0;
    private bool isRevive;
    
    public void Initialize(ArenaController arena, IReadOnlyList<PenguinNpcController> penguinNpcs, PenguinPlayerController penguinPlayerController)
    {
        arenaShrinkSystem.Init(arena.Grid);
        this.arena = arena;
        this.arena.Init(arenaShrinkSystem, penguinNpcs, penguinPlayerController);
        penguinPhase.Init(penguinNpcs, penguinPlayerController);
        resultChecker.Init(penguinNpcs, penguinPlayerController);
        resultChecker.OnResultChanged += OnResultChanged;
        
        foreach (var penguinNpcController in penguinNpcs)
        {
            penguinNpcController.Init();
            penguinNpcController.SetTileGrid(arena.Grid);
        }
        
        penguinPlayerController.Init();
    }

    private void OnResultChanged(MatchResult result)
    {
        if (_pendingResult != MatchResult.None) return; 
        
        if (!isRevive && result == MatchResult.PlayerLose)
        {
            
        }
        
        _pendingResult = result;
        _cts?.Cancel();
    }
    
    public void StartGame()
    {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = new CancellationTokenSource();

        RunMatchLoop(_cts.Token).Forget();
    }

    private async UniTaskVoid RunMatchLoop(CancellationToken token)
    {
        _pendingResult = MatchResult.None;
        isRevive = false;
        
        arenaShrinkSystem.Restart();
        playerCharacter.SetActive(true);
        
        await penguinPhase.DisablePenguins();
        
        await characterPhase.Run(token);
        
        playerCharacter.SetActive(false);
        penguinPhase.EnablePenguins();

        _turn = 0;

        while (true)
        {
            _turn++;

            try
            {
                await penguinPhase.RunTurn(token);
                await arena.OnTurnEnd(_turn, token);
            }
            catch (System.OperationCanceledException)
            {
                break;
            }
        }
        
        if (_pendingResult != MatchResult.None)
            await HandleGameOver(_pendingResult, CancellationToken.None);
    }

    private async UniTask HandleGameOver(MatchResult result, CancellationToken token)
    {
        //await penguinPhase.DisablePenguins();
        GameLogger.Log(result.ToString());
        //await characterPhase.ReturnToCharacter(token);
    }
    
    private void OnDestroy()
    {
        resultChecker.OnResultChanged -= OnResultChanged;
        _cts?.Cancel();
        _cts?.Dispose();
    }

    private void Revive()
    {
        
    }
}