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
    private readonly List<PenguinController> allPenguins = new List<PenguinController>();
    private readonly List<PenguinNpcController> aliveNpcs = new List<PenguinNpcController>();
    private PenguinPlayerController penguinPlayerController;
    private BoosterExecutor boosterExecutor;
    
    private const int countDown = 7;
    private Difficulty difficulty;
    private PenguinNpcController npcTutorial;
    private PenguinPhaseTutorial tutorial;
    
    public void Init(IReadOnlyList<PenguinNpcController> penguinNpcs, PenguinPlayerController penguinPlayerController, 
        PenguinPhaseTutorial tutorial, BoosterExecutor boosterExecutor)
    {
        this.penguinNpcs.AddRange(penguinNpcs);
        this.penguinPlayerController = penguinPlayerController;
        this.tutorial = tutorial;
        this.boosterExecutor = boosterExecutor;
        this.difficulty = GameManager.Instance.GetCurrentDifficulty();
        
        // Initialize the number of targets by the number of penguins in the map
        allPenguins.Clear();
        allPenguins.AddRange(penguinNpcs);
        allPenguins.Add(penguinPlayerController);
        
        foreach (var npc in penguinNpcs)
            npc.InitTargets(allPenguins);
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
        // penguinPlayerController.Rigidbody.isKinematic = true;
        // penguinPlayerController.Rigidbody.interpolation = RigidbodyInterpolation.None;
        //
        // await UniTask.Yield(PlayerLoopTiming.FixedUpdate, token);
        //
        // penguinPlayerController.Rigidbody.position = penguinPlayerController.transform.position;        
        // penguinPlayerController.Rigidbody.rotation = penguinPlayerController.transform.rotation;  
        // Physics.SyncTransforms();         
        
        penguinPlayerController.EnterTweenMode();
        GameplayManager.Instance.CameraController.PenguinRotation = true;
        
        await PlanningPhase(turn, token);
    
        GameplayManager.Instance.CameraController.PenguinRotation = false;
        GameplayManager.Instance.CameraController.SyncYawWithPenguin();
        
        // penguinPlayerController.Rigidbody.position = penguinPlayerController.transform.position;
        // penguinPlayerController.Rigidbody.rotation = penguinPlayerController.transform.rotation;
        // Physics.SyncTransforms();
        //
        // penguinPlayerController.Rigidbody.isKinematic = false;  
        // penguinPlayerController.Rigidbody.interpolation = RigidbodyInterpolation.Interpolate;
        
        penguinPlayerController.ExitTweenMode();
        
        GameplayUIManager.Instance.InGameUI.ShowPlanUI(false);
        
        await ExecutePhase(token);
    }
    
    private async UniTask PlanningPhase(int turn, CancellationToken token)
    {
        GameLogger.Log("Planning phase");
        penguinPlayerController.ShowArrow(true);
        penguinPlayerController.ResetHit();
        
        // Filter living NPCs and reassign their behavior each turn
        aliveNpcs.Clear();
        foreach (var p in penguinNpcs)
        {
            if (p.IsAlive) aliveNpcs.Add(p);
        }

        var levelData = GameManager.Instance.GetCurrentLevelData();
        BotBehaviorAssigner.Assign(aliveNpcs, levelData);

        // Tutorial set npc tutorial
        if (!DataManager.Instance.PlayerData.IsTutorial)
        {
            npcTutorial = null;
            
            var penguinNpc = GetNearestNpcToPlayer(aliveNpcs);
            if (penguinNpc != null)
            {
                npcTutorial = penguinNpc;
                npcTutorial.SetBehavior(BotBehavior.Tutorial);
                npcTutorial.SetTargerTutorial(penguinPlayerController.transform.position);

                if (turn > 1)
                {
                    tutorial.ShowTutorialObject(npcTutorial, true);
                }
            }
        }

        foreach (var p in aliveNpcs)
        {
            p.UpdateTargetPositions(allPenguins);
            p.RandomDirAndForce();
            p.ShowArrow(false);
            p.ResetHit();
        }
        
        GameplayUIManager.Instance.BoosterSelectionUI.Show();
        
        // Tutorial
        if (turn == 1 && !DataManager.Instance.PlayerData.IsTutorial)
        {
            await tutorial.RunTutorial(npcTutorial, token);
        }
        
        Countdown(countDown, token).Forget();
        await GameplayUIManager.Instance.InGameUI.StartCountDown(
            MatchState.TurnPlanning, countDown, 0f, turn);
    }

    private async UniTask ExecutePhase(CancellationToken token)
    {
        GameLogger.Log("Execute phase");
        GameplayUIManager.Instance.BoosterSelectionUI.Hide();
        
        await UniTask.Delay(550, cancellationToken: token);
        
        // Apply Booster
        bool checkBooster = boosterExecutor.ApplyBooster();
        if (checkBooster)
        {
            await UniTask.Delay(750, cancellationToken: token);
        }
        
        var tasks = new List<UniTask>();
        
        foreach (var p in penguinNpcs)
        {
            if(!p.IsAlive) continue;
            tasks.Add(p.ConfirmAndRotate(token));
        }
        
        await UniTask.WhenAll(tasks);
        
        await UniTask.Delay(550, cancellationToken: token);
        
        foreach (var p in penguinNpcs)
        {
            if(!p.IsAlive) continue;
            p.ShowArrow(true);
        }
        
        await UniTask.Delay(2000, cancellationToken: token);

        foreach (var p in penguinNpcs)
        {
            p.ExecuteAction();
            p.ShowArrow(false);
        }

        if (npcTutorial != null && !DataManager.Instance.PlayerData.IsTutorial)
        {
            tutorial.ShowTutorialObject(npcTutorial, false);
        }
        
        penguinPlayerController.ShowArrow(false);
        penguinPlayerController.ExecuteAction();
        
        await UniTask.Delay(4500, cancellationToken: token);
        
        foreach (var p in penguinNpcs)
        {
            p.StopVelocity();
        }   
        
        penguinPlayerController.StopVelocity();
        boosterExecutor.OnTurnEnd();
        
        if (checkBooster)
        {
            await UniTask.Delay(750, cancellationToken: token);
        }
        
    }

    private async UniTask Countdown(int seconds, CancellationToken token)
    {
        for (int i = seconds; i > 0; i--)
        {
            if(i <= 3) AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_counDown);
            
            await UniTask.Delay(1000, cancellationToken: token);
        }
    }

    private PenguinNpcController GetNearestNpcToPlayer(IReadOnlyList<PenguinNpcController> penguinNpcs)
    {
        if(penguinNpcs.Count == 0) return null;
        
        float minDist = float.MaxValue;
        int index = 0;

        for(int i = 0; i < penguinNpcs.Count; i++)
        {
            if (!penguinNpcs[i].IsAlive) continue;

            float dist = (penguinPlayerController.transform.position - penguinNpcs[i].transform.position).sqrMagnitude;

            if(dist < minDist)
            {
                minDist = dist;
                index = i;
            }
        }

        return penguinNpcs[index];
    }
}