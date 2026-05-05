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
    private ArenaController arenaController;
    
    private const int countDown = 8;

    //private Difficulty difficulty;
    private PenguinNpcController npcTutorial;
    private PenguinPhaseTutorial tutorial;

    public void Init(IReadOnlyList<PenguinNpcController> penguinNpcs, PenguinPlayerController penguinPlayerController,
        PenguinPhaseTutorial tutorial, BoosterExecutor boosterExecutor, ArenaController arenaController)
    {
        this.penguinNpcs.AddRange(penguinNpcs);
        this.penguinPlayerController = penguinPlayerController;
        this.tutorial = tutorial;
        this.boosterExecutor = boosterExecutor;
        this.arenaController = arenaController;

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

        penguinPlayerController.SetDefaultForce();
        penguinPlayerController.gameObject.SetActive(true);
    }

    public async UniTask DisablePenguins()
    {
        foreach (var p in penguinNpcs)
        {
            if (p.gameObject.activeSelf) p.gameObject.SetActive(false);
            p.ResetGame();
        }

        if (penguinPlayerController.gameObject.activeSelf)
            penguinPlayerController.gameObject.SetActive(false);
        penguinPlayerController.ResetGame();

        await UniTask.Yield();
    }

    public async UniTask RunTurn(int turn, CancellationToken token)
    {
        penguinPlayerController.EnterTweenMode();
        GameplayManager.Instance.CameraController.PenguinRotation = true;

        await PlanningPhase(turn, token);

        GameplayManager.Instance.CameraController.PenguinRotation = false;
        GameplayManager.Instance.CameraController.SyncYawWithPenguin();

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
        
        // Update Bot Behavior
        BotBehaviorAssigner.Assign(aliveNpcs);

        // map override Bot Behaviors
        arenaController.OverrideBotBehaviors(aliveNpcs);
        
        // Tutorial set npc tutorial
        var playerData = DataManager.Instance.PlayerData;
        if (!playerData.IsTutorialBasicDone)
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

        // Tutorial
        if (turn == 1)
        {
            if (!playerData.IsTutorialBasicDone)
            {
                // Match 1 — tutorial cơ bản, KHÔNG show PowerUp
                await tutorial.RunTutorialBasic(npcTutorial, token);
            }
            else if (!playerData.IsTutorialPowerUpDone)
            {
                // Match 2 — popup tặng thẻ + tutorial PowerUp
                await tutorial.RunTutorialPowerUp(npcTutorial, token);
            }
            else
            {
                // Match 3+ — bình thường
                GameplayUIManager.Instance.PowerUpSelectionUI.Show();
            }
        }
        else
        {
            if (playerData.IsTutorialBasicDone)
                GameplayUIManager.Instance.PowerUpSelectionUI.Show();
        }

        Countdown(countDown, token).Forget();
        await GameplayUIManager.Instance.InGameUI.StartCountDown(
            MatchState.TurnPlanning, countDown, 0f, turn);
    }

    private async UniTask ExecutePhase(CancellationToken token)
    {
        GameLogger.Log("Execute phase");
        var card = GameplayUIManager.Instance.PowerUpSelectionUI.GetSelectedCard();
        await GameplayUIManager.Instance.PowerUpSelectionUI.ApplyAndHideAsync(token);

        // Review
        if (card != null)
        {
            await UniTask.Delay(200, cancellationToken: token);
            await GameplayUIManager.Instance.PowerUpReviewUI.ShowAsync(card, token);
        }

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
            if (!p.IsAlive) continue;
            tasks.Add(p.ConfirmAndRotate(token));
        }

        await UniTask.WhenAll(tasks);

        await UniTask.Delay(550, cancellationToken: token);

        foreach (var p in penguinNpcs)
        {
            if (!p.IsAlive) continue;
            p.ShowArrow(true);
        }

        await UniTask.Delay(2000, cancellationToken: token);

        foreach (var p in penguinNpcs)
        {
            p.ExecuteAction();
            p.ShowArrow(false);
        }

        if (npcTutorial != null && !DataManager.Instance.PlayerData.IsTutorialBasicDone)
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
            await GameplayUIManager.Instance.PowerUpReviewUI.HideAsync(token);
            await UniTask.Delay(350, cancellationToken: token);
        }
    }

    private async UniTask Countdown(int seconds, CancellationToken token)
    {
        for (int i = seconds; i > 0; i--)
        {
            if (i <= 3) AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_counDown);

            await UniTask.Delay(1000, cancellationToken: token);
        }
    }

    private PenguinNpcController GetNearestNpcToPlayer(
        IReadOnlyList<PenguinNpcController> penguinNpcs)
    {
        if (penguinNpcs.Count == 0) return null;

        var cam = Camera.main;

        float minDist = float.MaxValue;
        int bestIndex = -1;
        int fallbackIndex = -1;
        float fallbackMinDist = float.MaxValue;

        for (int i = 0; i < penguinNpcs.Count; i++)
        {
            if (!penguinNpcs[i].IsAlive) continue;

            float dist = (penguinPlayerController.transform.position
                          - penguinNpcs[i].transform.position).sqrMagnitude;
            
            if (dist < fallbackMinDist)
            {
                fallbackMinDist = dist;
                fallbackIndex = i;
            }
            
            if (cam != null && !IsInCameraView(cam, penguinNpcs[i].transform))
                continue;

            if (dist < minDist)
            {
                minDist = dist;
                bestIndex = i;
            }
        }

        int finalIndex = bestIndex >= 0 ? bestIndex : fallbackIndex;
        return finalIndex >= 0 ? penguinNpcs[finalIndex] : null;
    }

    private static bool IsInCameraView(Camera cam, Transform target)
    {
        Vector3 viewportPos = cam.WorldToViewportPoint(target.position);

        return viewportPos.z > 0f
               && viewportPos.x is >= 0f and <= 1f
               && viewportPos.y is >= 0f and <= 1f;
    }
}