using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using Game.Player;
using UnityEngine;

public class MatchGameController : MonoBehaviour
{
    [Header("References")] [SerializeField]
    private CharacterPhase characterPhase;

    [SerializeField] private PenguinPhase penguinPhase;
    [SerializeField] private ArenaController arena;
    [SerializeField] private MatchResultChecker resultChecker;
    [SerializeField] private GameObject player;
    
    private CancellationTokenSource _cts;
    private MatchState currentState;

    private int _turn = 0;

    private void Start()
    {
        _cts = new CancellationTokenSource();
        RunMatchLoop(_cts.Token).Forget();
    }

    private async UniTaskVoid RunMatchLoop(CancellationToken token)
    {
        player.SetActive(true);
        await penguinPhase.DisablePenguins();
        
        await characterPhase.Run(token);
        
        player.SetActive(false);
        penguinPhase.EnablePenguins();

        _turn = 0;

        while (true)
        {
            _turn++;

            await penguinPhase.RunTurn(token);

            var result = resultChecker.CheckResult();

            if (result != MatchResult.None)
            {
                await HandleGameOver(result, token);
                break;
            }

            await arena.OnTurnEnd(_turn, token);
        }
    }

    private async UniTask HandleGameOver(MatchResult result, CancellationToken token)
    {
        //await penguinPhase.DisablePenguins();
        GameLogger.Log(result.ToString());
        //await characterPhase.ReturnToCharacter(token);
    }
}