using UnityEngine;

public class BoosterExecutor : MonoBehaviour
{
    private BoosterContext _context;
    private int turnCountBoostersApplied;
    private BoosterCardSO boosterCard;
    private bool isApplied = false;
    
    public void Init(BoosterContext context)
    {
        _context = context;
        GameplayUIManager.Instance.BoosterSelectionUI.OnBoosterConfirmed += SetCurrentBooster;
    }

    private void SetCurrentBooster(BoosterCardSO card)
    {
        if (card == null || card.effect == null)
        {
            boosterCard = null;
            isApplied = false;
            return;
        }
        
        boosterCard = card;
        turnCountBoostersApplied = card.turnCount;
        isApplied = false;
    }

    public void ApplyBooster()
    {
        if (isApplied || boosterCard == null) return;
        
        GameplayManager.Instance.PlayerBoosterInventory.RemoveCard(boosterCard);
        boosterCard.effect.Apply(_context);
        isApplied = true;
    }

    public void TurnCountBoostersApplied()
    {
        turnCountBoostersApplied--;

        if (turnCountBoostersApplied <= 0)
        {
            boosterCard = null;
            isApplied = false;
            GameplayUIManager.Instance.BoosterSelectionUI.ResetHasUsedBoosterThisMatch();
        }
    }

    private void OnDestroy()
    {
        if (GameplayUIManager.Instance == null) return;
        GameplayUIManager.Instance.BoosterSelectionUI.OnBoosterConfirmed -= SetCurrentBooster;
    }
}