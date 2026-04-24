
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
    public async UniTask RunTutorialBasic(PenguinNpcController npc, CancellationToken token)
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
        
        // ── Step 2: Tap Add Power ───────────────────────────────────────
        GameplayUIManager.Instance.InGameUI.ShowPlanUI(true);
        penguinUI.SetRemoveInteractable(false);
        penguinUI.SetAddInteractable(false);
        await UniTask.Delay(1000, cancellationToken: token);
        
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
        ShowTutorialObject(npc, true);
    }

    public void ShowTutorialObject(PenguinNpcController npc, bool show)
    {
        if (show)
        {
            if (npc != null)
            {
                npc.ShowOutLine(true);
                Vector3 pos = npc.transform.position;
                Vector3 rot = npc.transform.eulerAngles;

                arrowTutorial.position = new Vector3(pos.x, pos.y + heightArrow, pos.z);
                arrowTutorial.rotation = Quaternion.Euler(90f, rot.y, rot.z);
                arrowTutorial.gameObject.SetActive(true);

                textTutorial.position = new Vector3(pos.x + 0.2f, pos.y + heightText, pos.z);
            }
            textTutorial.gameObject.SetActive(true);
        }
        else
        {
            textTutorial.gameObject.SetActive(false);
            arrowTutorial.gameObject.SetActive(false);
                
            npc?.ShowOutLine(false);
        }
    }
    
    // =============================================
    // Match 2 — Tutorial PowerUp
    // =============================================
    public async UniTask RunTutorialPowerUp(
        PenguinNpcController npc,
        CancellationToken token)
    {
        var tutorialUI     = GameplayUIManager.Instance.TutorialUI;
        var boosterUI      = GameplayUIManager.Instance.PowerUpSelectionUI;
        var database       = GameManager.Instance.BoosterDatabase;
        
        var defaultCards = database.GetUnlockedCards(0);
        
        var powerUpGiftPopup = GameplayUIManager.Instance.PowerUpGiftPopup;
        await powerUpGiftPopup.ShowAsync(defaultCards, token);
        
        await UniTask.Delay(500, cancellationToken: token);

        boosterUI.Show();
        tutorialUI.ShowBoosterObject(true);
        boosterConfirmed = false;
        boosterUI.OnClickCard += HandleClickCard;

        await UniTask.WaitUntil(
            () => boosterConfirmed,
            cancellationToken: token);
        
        EndTutorialPowerUp();
        tutorialUI.ShowBoosterObject(false);
        boosterUI.OnClickCard -= HandleClickCard;
    }

    public void EndTutorialBasic()
    {
        if (DataManager.Instance.PlayerData.IsTutorialBasicDone) return;

        DataManager.Instance.PlayerData.IsTutorialBasicDone = true;
        ShowTutorialObject(null, false);
        GameplayUIManager.Instance.TutorialUI.HideAll();
        DataManager.Instance.SavePlayerData();
    }

    public void EndTutorialPowerUp()
    {
        if (DataManager.Instance.PlayerData.IsTutorialPowerUpDone) return;

        DataManager.Instance.PlayerData.IsTutorialPowerUpDone = true;
        GameplayUIManager.Instance.TutorialUI.HideAll();
        DataManager.Instance.SavePlayerData();
    }

    private void HandleClickCard(BoosterCardSO boosterCard)
    {
        boosterConfirmed = true;
    }
}