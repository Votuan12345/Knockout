using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.Serialization;

public class PenguinPhase : MonoBehaviour
{
    [SerializeField] private PenguinPhaseTutorial tutorial;
    
    private readonly List<PenguinNpcController> penguinNpcs = new List<PenguinNpcController>();
    private PenguinPlayerController penguinPlayerController;

    private const int countDown = 7;
    
    public void Init(IReadOnlyList<PenguinNpcController> penguinNpcs, PenguinPlayerController penguinPlayerController)
    {
        this.penguinNpcs.AddRange(penguinNpcs);
        this.penguinPlayerController = penguinPlayerController;

        // Initialize the number of targets by the number of penguins in the map
        var allPenguins = new List<PenguinController>(penguinNpcs) { penguinPlayerController };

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
        penguinPlayerController.Rigidbody.isKinematic = true;
        
        await UniTask.Yield(PlayerLoopTiming.FixedUpdate, token);
        
        penguinPlayerController.Rigidbody.position = penguinPlayerController.transform.position;        
        penguinPlayerController.Rigidbody.rotation = penguinPlayerController.transform.rotation;  
    
        Physics.SyncTransforms();           
        
        GameplayManager.Instance.CameraController.PenguinRotation = true;
        await PlanningPhase(turn, token);
    
        GameplayManager.Instance.CameraController.PenguinRotation = false;
        GameplayManager.Instance.CameraController.SyncYawWithPenguin();
        
        penguinPlayerController.Rigidbody.position = penguinPlayerController.transform.position;
        penguinPlayerController.Rigidbody.rotation = penguinPlayerController.transform.rotation;
        Physics.SyncTransforms();
        
        penguinPlayerController.Rigidbody.isKinematic = false;  
        
        GameplayUIManager.Instance.InGameUI.ShowPlanUI(false);
        
        await ExecutePhase(token);
    }
    
    private async UniTask PlanningPhase(int turn, CancellationToken token)
    {
        GameLogger.Log("Planning phase");
        penguinPlayerController.ShowArrow(true);
        penguinPlayerController.ResetHit();

        // Assign behavior mỗi turn
        int        currentLevel = DataManager.Instance.PlayerData.CurrentLevel;
        var        levelData    = GameManager.Instance.LevelDatabase.GetLevel(currentLevel);
        Difficulty difficulty   = levelData?.difficulty ?? Difficulty.Normal;

        // Lọc NPC còn sống
        var aliveNpcs = new List<PenguinNpcController>();
        foreach (var p in penguinNpcs)
            if (p.IsAlive) aliveNpcs.Add(p);

        BotBehaviorAssigner.Assign(aliveNpcs, difficulty);

        // Build danh sách tất cả penguin để update target positions
        var allPenguins = new List<PenguinController>(penguinNpcs) { penguinPlayerController };

        foreach (var p in penguinNpcs)
        {
            if (!p.IsAlive) continue;
            p.UpdateTargetPositions(allPenguins);
            p.RandomDirAndForce();
            p.ShowArrow(false);
            p.ResetHit();
        }

        // Tutorial
        if (turn == 1 && !DataManager.Instance.PlayerData.IsTutorial)
            await tutorial.RunTutorial(token);

        Countdown(countDown, token).Forget();
        await GameplayUIManager.Instance.InGameUI.StartCountDown(
            MatchState.TurnPlanning, countDown, 0f, turn);
    }

    private async UniTask ExecutePhase(CancellationToken token)
    {
        GameLogger.Log("Execute phase");
        
        await UniTask.Delay(500, cancellationToken: token);
        
        var tasks = new List<UniTask>();
        
        foreach (var p in penguinNpcs)
        {
            if(!p.IsAlive) continue;
            tasks.Add(p.ConfirmAndRotate(token));
        }
        
        await UniTask.WhenAll(tasks);
        
        await UniTask.Delay(250, cancellationToken: token);
        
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
            if(i <= 3) AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_counDown);
            
            await UniTask.Delay(1000, cancellationToken: token);
        }
    }
}