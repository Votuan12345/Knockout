using TMPro;
using UnityEngine;

[RequireComponent(typeof(Collider))]
public class IcePickup : MonoBehaviour
{
    [SerializeField] private TextMeshPro valueTxt;
    [SerializeField] private GameObject visualRoot;

    private int           _value;
    private IceSpawnPoint _spawnPoint;
    private IceSpawner    _spawner;
    private bool          _collected;

    public int Value => _value;

    public void Init(int value, IceSpawnPoint point, IceSpawner spawner)
    {
        _value      = value;
        _spawnPoint = point;
        _spawner    = spawner;
        _collected  = false;

        if (valueTxt != null) valueTxt.text = $"+{value}";
        if (visualRoot != null) visualRoot.SetActive(true);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_collected) return;
        
        if (other.TryGetComponent(out IIceCollector collector))
        {
            collector.OnCollectIce(_value);
            Collect();
        }
    }

    private void Collect()
    {
        if (_collected) return;
        _collected = true;

        _spawnPoint.OnPickedUp();
        _spawner.UnregisterPickup(this);
    }

    private void OnDisable()
    {
        _collected = false;
    }
}