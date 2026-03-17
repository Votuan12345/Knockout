using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

public class PenguinPhase : MonoBehaviour
{
    private readonly List<PenguinNpcController> penguinNpcs = new List<PenguinNpcController>();
    private PenguinPlayerController penguinPlayerController;

    public void Init(IReadOnlyList<PenguinNpcController> penguinNpcs, PenguinPlayerController penguinPlayerController)
    {
        this.penguinNpcs.AddRange(penguinNpcs);
        this.penguinPlayerController = penguinPlayerController;
    }
    
    public void EnablePenguins()
    {
        GameplayManager.Instance.CameraSwitcher.SwitchToCameraPenguin();

        foreach (var p in penguinNpcs)
            p.gameObject.SetActive(true);
        
        penguinPlayerController.gameObject.SetActive(true);
    }

    public async UniTask DisablePenguins()
    {
        foreach (var p in penguinNpcs)
        {
            if(p.gameObject.activeSelf) p.gameObject.SetActive(false);
            p.ResetGame();
        }

        if(penguinPlayerController.gameObject.activeSelf) 
            penguinPlayerController.gameObject.SetActive(false);
        penguinPlayerController.ResetGame();
        
        await UniTask.Yield();
    }

    public async UniTask RunTurn(int turn, CancellationToken token)
    {
        GameplayManager.Instance.CameraController.PenguinRotation = true;
        
        await PlanningPhase(turn, token);
        
        GameplayUIManager.Instance.InGameUI.ShowPlanUI(false);
        GameplayManager.Instance.CameraController.PenguinRotation = false;
        
        await ExecutePhase(token);
    }

    private async UniTask PlanningPhase(int turn, CancellationToken token)
    {
        GameLogger.Log("Planning phase");
        penguinPlayerController.ShowArrow(true);
        foreach (var p in penguinNpcs)
        {
            if(!p.IsAlive) continue;
            p.RandomDirAndForce();
            p.ShowArrow(false);
        }
        //await Countdown(5, token);
        await GameplayUIManager.Instance.InGameUI.StartCountDown(MatchState.TurnPlanning, 5f, 0f, turn);
    }

    private async UniTask ExecutePhase(CancellationToken token)
    {
        GameLogger.Log("Execute phase");

        foreach (var p in penguinNpcs)
        {
            if(!p.IsAlive) continue;
            p.ShowArrow(true); 
            p.ConfirmAndRotate();
        }
        
        await UniTask.Delay(2000, cancellationToken: token);

        foreach (var p in penguinNpcs)
        {
            p.ExecuteAction();
            p.ShowArrow(false);
        }   
        
        penguinPlayerController.ShowArrow(false);
        penguinPlayerController.ExecuteAction();
        
        await UniTask.Delay(5000, cancellationToken: token);
        
        foreach (var p in penguinNpcs)
        {
            p.StopVelocity();
        }   
        
        penguinPlayerController.StopVelocity();
    }

    private async UniTask Countdown(int seconds, CancellationToken token)
    {
        for (int i = seconds; i > 0; i--)
        {
            GameLogger.Log($"Turn countdown {i}");
            await UniTask.Delay(1000, cancellationToken: token);
        }
    }
}