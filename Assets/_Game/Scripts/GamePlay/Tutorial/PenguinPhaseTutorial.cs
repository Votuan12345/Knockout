
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Input;
using Game.Penguin;
using UnityEngine;

public class PenguinPhaseTutorial : MonoBehaviour
{
    [SerializeField] private PlayerInputHandler inputHandler;
    [SerializeField] private Transform arrowTutorial;
    [SerializeField] private float heightArrow = 3.1f;
    [SerializeField] private Transform textTutorial;
    [SerializeField] private float heightText = 2.3f;

    private const float SwipeSqrThreshold = 1.5f;
    private bool boosterConfirmed = false;
    
    /// <summary>
    /// Run the entire 3-step tutorial.
    /// Return when finished, the caller continues with the Planning Phase as normal.
    /// </summary>
    public async UniTask RunTutorial(PenguinNpcController npc, CancellationToken token)
    {
        var tutorialUI = GameplayUIManager.Instance.TutorialUI;
        var penguinUI  = GameplayUIManager.Instance.InGameUI.PenguinUI;
        var boosterSelectionUI = GameplayUIManager.Instance.PowerUpSelectionUI;
        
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
        
        // == Step 2: Click Booster Card
        await UniTask.Delay(500, cancellationToken: token);
            
        boosterSelectionUI.Show();
        tutorialUI.ShowBoosterObject(true);
        boosterSelectionUI.OnBoosterConfirmed += HandleBoosterConfirmed;
            
        await UniTask.WaitUntil(
            () => boosterConfirmed,
            cancellationToken: token
        );
            
        tutorialUI.ShowBoosterObject(false);
        boosterSelectionUI.OnBoosterConfirmed -= HandleBoosterConfirmed;
        
        // ── Transition: Briefly play PlanUI (0.5s) then pause ──────────
        GameplayUIManager.Instance.InGameUI.ShowPlanUI(true);
        penguinUI.SetRemoveInteractable(false);
        penguinUI.SetAddInteractable(false);
        await UniTask.Delay(1000, cancellationToken: token);
        
        // ── Step 3: Tap Add Power ───────────────────────────────────────

        tutorialUI.ShowAddPower(true);
        penguinUI.SetAddInteractable(true);
        
        // Wait for the player to press the add button
        await UniTask.WaitUntil(
            () => penguinUI.WasAddTapped,
            cancellationToken: token
        );
        penguinUI.ResetAddTapped();

        tutorialUI.ShowAddPower(false);

        // ── Step 4: Tap Remove Power ────────────────────────────────────
        penguinUI.SetRemoveInteractable(true);
        tutorialUI.ShowRemovePower(true);

        // Wait for the player to press the remove button
        await UniTask.WaitUntil(
            () => penguinUI.WasRemoveTapped,
            cancellationToken: token
        );
        penguinUI.ResetRemoveTapped();

        tutorialUI.ShowRemovePower(false);
        ShowTutorialObject(npc, true);
    }

    public void ShowTutorialObject(PenguinNpcController npc, bool show)
    {
        if (show)
        {
            npc?.ShowOutLine(true);
            Vector3 pos = npc.transform.position;
            Vector3 rot = npc.transform.eulerAngles;

            arrowTutorial.position = new Vector3(pos.x, pos.y + heightArrow, pos.z);
            arrowTutorial.rotation = Quaternion.Euler(90f, rot.y, rot.z);
            arrowTutorial.gameObject.SetActive(true);

            textTutorial.position = new Vector3(pos.x + 0.2f, pos.y + heightText, pos.z);
            textTutorial.gameObject.SetActive(true);
        }
        else
        {
            textTutorial.gameObject.SetActive(false);
            arrowTutorial.gameObject.SetActive(false);
                
            npc?.ShowOutLine(false);
        }
    }
    

    public void EndTutorial()
    {
        if(DataManager.Instance.PlayerData.IsTutorial) return;
        
        DataManager.Instance.PlayerData.IsTutorial = true;
        ShowTutorialObject(null, false);
        GameplayUIManager.Instance.TutorialUI.HideAll();
    }

    private void HandleBoosterConfirmed(BoosterCardSO boosterCard)
    {
        boosterConfirmed = true;
    }
}