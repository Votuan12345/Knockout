using System.Collections.Generic;
using Game.Penguin;
using UnityEngine;

public class BoosterExecutor : MonoBehaviour
{
    [SerializeField] private GameObject boosterVFXGameObject;

    private const int priceIncreasePerUse = 10;
    private BoosterContext _context;
    private BoosterCardSO _boosterCard;
    private bool _isApplied;

    private int _remainingTurns;

    private PenguinPlayerController _penguinPlayerController;
    private readonly Dictionary<string, int> _usageCount = new();
    
    // =============================================
    // Init / Destroy
    // =============================================

    public void Init(BoosterContext context, PenguinPlayerController penguinPlayerController)
    {
        _context = context;
        this._penguinPlayerController = penguinPlayerController;
        GameplayUIManager.Instance.PowerUpSelectionUI.OnClickCard += SetCurrentPowerUp;
    }
    
    public int GetRuntimePrice(BoosterCardSO card)
    {
        _usageCount.TryGetValue(card.id, out int count);
        return card.price + count * priceIncreasePerUse;
    }

    private void IncrementUsage(BoosterCardSO card)
    {
        _usageCount.TryGetValue(card.id, out int count);
        _usageCount[card.id] = count + 1;
    }
    
    private void ResetUsageCount()
    {
        _usageCount.Clear();
    }

    private void OnDestroy()
    {
        if (GameplayUIManager.Instance == null) return;
        GameplayUIManager.Instance.PowerUpSelectionUI.OnClickCard -= SetCurrentPowerUp;
    }

    // =============================================
    // Public API — gọi từ PenguinPhase
    // =============================================

    public bool ApplyBooster()
    {
        if (_isApplied || _boosterCard == null || _boosterCard?.effect == null) return false;
        _boosterCard.effect.Apply(_context);
        boosterVFXGameObject.transform.position = _penguinPlayerController.transform.position + Vector3.up * 0.03f;
        boosterVFXGameObject.SetActive(true);
        IncrementUsage(_boosterCard);
        
        _isApplied = true;

        GameLogger.Log($"[BoosterExecutor] Applied: {_boosterCard.cardName}, turns: {_boosterCard.turnCount}");

        return true;
    }

    public bool OnTurnEnd()
    {
        if (!_isApplied || _boosterCard?.effect == null) return false;

        _remainingTurns--;

        if (_remainingTurns > 0)
        {
            _boosterCard.effect.OnTurnActive(_context);
            return true;
        }

        RemoveCurrentEffect(true);
        return false;
    }

    public void OnRevive()
    {
        if (!_isApplied) return;
        GameLogger.Log($"[BoosterExecutor] Revive — removing effect: {_boosterCard?.cardName}");
        if (_boosterCard != null)
        {
            DataManager.Instance.PlayerData.AddMoney(_boosterCard.price);
        }
        
        RemoveCurrentEffect(false);
        
        GameplayUIManager.Instance.PowerUpReviewUI.Hide();
    }

    public void OnReset()
    {
        RemoveCurrentEffect(false);
        //ResetUsageCount();
        
        GameplayUIManager.Instance.PowerUpReviewUI.Hide();
    }

    // =============================================
    // Internal
    // =============================================

    private void SetCurrentPowerUp(BoosterCardSO card)
    {
        _isApplied = false;

        if (card == null)
        {
            _boosterCard = null;
            _remainingTurns = 0;
        }
        else
        {
            _boosterCard = card;
            _remainingTurns = card.turnCount;
        }
    }

    private void RemoveCurrentEffect(bool animated)
    {
        _boosterCard?.effect?.OnRemove(_context, animated);
        _boosterCard = null;
        _isApplied = false;
        _remainingTurns = 0;
        boosterVFXGameObject.SetActive(false);
    }
}