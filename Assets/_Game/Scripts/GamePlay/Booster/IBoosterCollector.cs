public interface IBoosterCollector
{
    bool TryAddBooster(BoosterCardSO card);
    void SetCurrentPickUp(BoosterPickup pickup);
    void ClearCurrentBooster(BoosterPickup pickup);
}