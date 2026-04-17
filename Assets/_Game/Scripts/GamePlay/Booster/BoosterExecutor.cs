using Game.Penguin;
using UnityEngine;

public class BoosterExecutor : MonoBehaviour
{
    [SerializeField] private GameObject boosterVFXGameObject;
    
    private BoosterContext _context;
    private BoosterCardSO  _boosterCard;
    private bool           _isApplied;

    private int            _remainingTurns;
    
    private PenguinPlayerController _penguinPlayerController;
    
    // =============================================
    // Init / Destroy
    // =============================================

    public void Init(BoosterContext context,  PenguinPlayerController penguinPlayerController)
    {
        _context = context;
        this._penguinPlayerController = penguinPlayerController;
        GameplayUIManager.Instance.PowerUpSelectionUI.OnBoosterConfirmed += SetCurrentPowerUp;
    }

    private void OnDestroy()
    {
        if (GameplayUIManager.Instance == null) return;
        GameplayUIManager.Instance.PowerUpSelectionUI.OnBoosterConfirmed -= SetCurrentPowerUp;
    }

    // =============================================
    // Public API — gọi từ PenguinPhase
    // =============================================
    
    public bool ApplyBooster()
    {
        if (_isApplied || _boosterCard == null || _boosterCard?.effect == null) return false;
        
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfx_up);
        
        _boosterCard.effect.Apply(_context);
        boosterVFXGameObject.transform.position = _penguinPlayerController.transform.position + Vector3.up * 0.03f;
        boosterVFXGameObject.SetActive(true);
        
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
    }

    public void OnReset()
    {
        RemoveCurrentEffect(false);
    }
    
    // =============================================
    // Internal
    // =============================================

    private void SetCurrentPowerUp(BoosterCardSO card)
    {
        _isApplied   = false;
        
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
        _isApplied   = false;
        _remainingTurns = 0;
        boosterVFXGameObject.SetActive(false);
    }
}