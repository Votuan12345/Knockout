using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;

public class IceSpawner : MonoBehaviour
{
    [SerializeField] private IcePickup             pickupPrefab;
    [SerializeField] private Transform             parent;
    [SerializeField] private List<IceSpawnPoint>   spawnPoints;

    // 70%: reward 1-2 | 30%: reward 3-5
    private const float HighRewardChance = 0.30f;

    private readonly List<IcePickup> _activePickups = new();
    private ObjectPool<IcePickup>    _pool;

    // =============================================
    // Init
    // =============================================

    private void Awake()
    {
        _pool = new ObjectPool<IcePickup>(pickupPrefab, parent, spawnPoints.Count);
    }

    // =============================================
    // Public API
    // =============================================

    public void StartSpawning()
    {
        foreach (var point in spawnPoints)
        {
            point.Init(this);
            SpawnAt(point);
        }
    }

    public void StopAll()
    {
        foreach (var point in spawnPoints)
            point.StopRespawn();

        foreach (var pickup in _activePickups)
        {
            if (pickup != null) _pool.Release(pickup);
        }
        _activePickups.Clear();
    }

    public void SpawnAt(IceSpawnPoint point)
    {
        if (point.IsStopped || point.IsOccupied) return;

        var pickup = _pool.Get();
        pickup.transform.position = point.transform.position;
        pickup.transform.rotation = Quaternion.identity;

        int value = RollIceValue();
        pickup.Init(value, point, this);

        point.SetOccupied(true);
        _activePickups.Add(pickup);
    }

    public void UnregisterPickup(IcePickup pickup)
    {
        _activePickups.Remove(pickup);
        _pool.Release(pickup);
    }

    // =============================================
    // Internal
    // =============================================

    private static int RollIceValue()
    {
        // 70% → 1-2 | 30% → 3-5
        if (Random.value > HighRewardChance)
            return Random.Range(1, 3);   // 1 hoặc 2
        else
            return Random.Range(3, 6);   // 3, 4 hoặc 5
    }

#if UNITY_EDITOR
    [Button("Find Spawn Points")]
    private void FindSpawnPoints()
    {
        spawnPoints.Clear();
        spawnPoints.AddRange(GetComponentsInChildren<IceSpawnPoint>());
    }
#endif
}