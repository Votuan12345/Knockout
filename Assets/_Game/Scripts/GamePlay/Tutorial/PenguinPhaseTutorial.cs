
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Input;
using UnityEngine;

public class PenguinPhaseTutorial : MonoBehaviour
{
    [SerializeField] private PlayerInputHandler inputHandler;
    
    private const float SwipeSqrThreshold = 1.5f;

    /// <summary>
    /// Run the entire 3-step tutorial.
    /// Return when finished, the caller continues with the Planning Phase as normal.
    /// </summary>
    public async UniTask RunTutorial(CancellationToken token)
    {
        var tutorialUI = GameplayUIManager.Instance.TutorialUI;
        var penguinUI  = GameplayUIManager.Instance.InGameUI.PenguinUI;

        // ── Step 1: Swipe camera ────────────────────────────────────────
        GameplayUIManager.Instance.InGameUI.ShowPlanUI(false);
        tutorialUI.ShowSwipe(true);

        // Delay 0.7s so the player can see the tutorial before checking the input.
        await UniTask.Delay(700, cancellationToken: token);

        // Wait for the swipe to be large enough
        await UniTask.WaitUntil(
            () => inputHandler.Look.sqrMagnitude >= SwipeSqrThreshold,
            cancellationToken: token
        );

        tutorialUI.ShowSwipe(false);

        // ── Transition: Briefly play PlanUI (0.5s) then pause ──────────
        GameplayUIManager.Instance.InGameUI.ShowPlanUI(true);
        penguinUI.SetRemoveInteractable(false);
        penguinUI.SetAddInteractable(false);
        await UniTask.Delay(1000, cancellationToken: token);

        // ── Step 2: Tap Add Power ───────────────────────────────────────

        tutorialUI.ShowAddPower(true);
        penguinUI.SetAddInteractable(true);
        
        // Wait for the player to press the add button
        await UniTask.WaitUntil(
            () => penguinUI.WasAddTapped,
            cancellationToken: token
        );
        penguinUI.ResetAddTapped();

        tutorialUI.ShowAddPower(false);

        // ── Step 3: Tap Remove Power ────────────────────────────────────
        penguinUI.SetRemoveInteractable(true);
        tutorialUI.ShowRemovePower(true);

        // Wait for the player to press the remove button
        await UniTask.WaitUntil(
            () => penguinUI.WasRemoveTapped,
            cancellationToken: token
        );
        penguinUI.ResetRemoveTapped();

        tutorialUI.ShowRemovePower(false);

        // ── Tutorial Finish─────────────────────────────────────────
        DataManager.Instance.PlayerData.IsTutorial = true;
    }
}