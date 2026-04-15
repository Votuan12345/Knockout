using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class BoosterPickup : MonoBehaviour
{
    [SerializeField] private SpriteRenderer iconRenderer;
    [SerializeField] private GameObject visualRoot;
    [SerializeField] private TextMeshPro nameTxt;
    
    private BoosterCardSO     _card;
    private BoosterSpawnPoint _spawnPoint;
    private BoosterSpawner    _spawner;
    private bool              _collected;

    public BoosterCardSO Card => _card;
    public event System.Action<BoosterPickup> OnCollected;
    
    public void Init(BoosterCardSO card, BoosterSpawnPoint point, BoosterSpawner spawner)
    {
        _card      = card;
        _spawnPoint = point;
        _spawner   = spawner;
        _collected = false;

        if (iconRenderer != null && card.icon != null)
            iconRenderer.sprite = card.icon;

        if (visualRoot != null) visualRoot.SetActive(true);
        
        if(nameTxt != null) nameTxt.text = card.cardName;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_collected || _card == null) return;

        if (other.TryGetComponent(out IBoosterCollector collector))
            collector.SetCurrentPickUp(this);
    }

    private void OnTriggerExit(Collider other)
    {
        if (_collected || _card == null) return;

        if (other.TryGetComponent(out IBoosterCollector collector))
            collector.ClearCurrentBooster(this);
    }

    public void Collect()
    {
        if (_collected) return;
        _collected = true;
        _spawnPoint.OnPickedUp();
        _spawner.UnregisterPickup(this);
        OnCollected?.Invoke(this);
        
        // Reset Action
        OnCollected = null;
    }

    private void OnDisable()
    {
        _card      = null;
        _collected = false;
    }
}