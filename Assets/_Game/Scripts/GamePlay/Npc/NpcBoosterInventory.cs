using System.Collections.Generic;
using UnityEngine;

public class NpcBoosterInventory : MonoBehaviour, IBoosterCollector
{
    private const int MaxCards = 10;

    private readonly List<BoosterCardSO> _cards   = new();

    public IReadOnlyList<BoosterCardSO> Cards => _cards;
    public bool IsFull => _cards.Count >= MaxCards;

    // =============================================
    // IBoosterCollector — NPC collect ngay khi trigger
    // =============================================

    public void SetCurrentPickUp(BoosterPickup pickup)
    {
        if (pickup == null) return;
        if (TryAddBooster(pickup.Card))
            pickup.Collect();
    }
    
    public void ClearCurrentBooster(BoosterPickup pickup) { }

    public bool TryAddBooster(BoosterCardSO card)
    {
        if (card == null || IsFull) return false;

        _cards.Add(card);
        GameLogger.Log($"[NpcInventory] {gameObject.name} picked: {card.cardName}");
        return true;
    }

    // =============================================
    // Public API
    // =============================================

    public void ResetInventory()
    {
        _cards.Clear();
    }
}