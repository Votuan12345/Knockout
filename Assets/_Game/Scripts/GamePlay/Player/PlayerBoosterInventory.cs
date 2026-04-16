using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBoosterInventory : MonoBehaviour, IBoosterCollector
{
    private const int MaxCards = 10;

    private readonly List<BoosterCardSO> _cards  = new();
    private BoosterPickup _currentPickup;

    public IReadOnlyList<BoosterCardSO> Cards    => _cards;
    public int  Count     => _cards.Count;
    public bool IsFull    => _cards.Count >= MaxCards;
    public bool CanCollect => _currentPickup != null;

    public event Action<BoosterCardSO> OnCardAdded;
    public event Action OnInventoryFull;
    public event Action<bool> OnActivePickupChanged;
    
    // =============================================
    // IBoosterCollector
    // =============================================

    public void SetCurrentPickUp(BoosterPickup pickup)
    {
        if(pickup == null) return;
        
        if (_currentPickup != pickup)
        {
            if(_currentPickup != null)
                _currentPickup.OnCollected -= HandlePickupCollected;
            
            _currentPickup = pickup;
            OnActivePickupChanged?.Invoke(true);
            pickup.OnCollected += HandlePickupCollected;
        }
    }

    public void ClearCurrentBooster(BoosterPickup pickup)
    {
        if(pickup == null) return;
        
        pickup.OnCollected -= HandlePickupCollected;
        
        if (_currentPickup == pickup)
        {
            _currentPickup = null;
            OnActivePickupChanged?.Invoke(false);
        }
    }
    
    public void Collect()
    {
        if (_currentPickup == null) return;

        if (TryAddBooster(_currentPickup.Card))
        {
            _currentPickup.Collect();
        }
        
        OnActivePickupChanged?.Invoke(false);
        _currentPickup = null;
    }
    
    private void HandlePickupCollected(BoosterPickup pickup)
    {
        if (pickup == null) return;
        if (pickup == _currentPickup)
        {
            OnActivePickupChanged?.Invoke(false);
            _currentPickup = null;
        }
    }

    public bool TryAddBooster(BoosterCardSO card)
    {
        if (card == null) return false;

        if (IsFull)
        {
            OnInventoryFull?.Invoke();
            return false;
        }

        _cards.Add(card);
        OnCardAdded?.Invoke(card);
        GameLogger.Log($"[PlayerInventory] Picked: {card.cardName} ({card.rarity}) | Total: {_cards.Count}/{MaxCards}");
        return true;
    }

    // =============================================
    // Public API
    // =============================================

    public void ResetInventory()
    {
        _cards.Clear();
        _currentPickup = null;
    }

    public List<BoosterCardSO> GetRandomCards(int count)
    {
        var result = new List<BoosterCardSO>();
        if (_cards.Count == 0) return result;

        var pool = new List<BoosterCardSO>(_cards);
        Shuffle(pool);

        int take = Mathf.Min(count, pool.Count);
        for (int i = 0; i < take; i++)
            result.Add(pool[i]);

        return result;
    }

    public bool AddCard(BoosterCardSO card)
    {
        if (card == null || IsFull) return false;
        _cards.Add(card);
        OnCardAdded?.Invoke(card);
        return true;
    }
    
    public void RemoveCard(BoosterCardSO card)
    {
        if (card == null) return;
        _cards.Remove(card);
    }

    private static void Shuffle<T>(List<T> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = UnityEngine.Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}