using System.Collections.Generic;
using Sirenix.OdinInspector;
using UnityEngine;
using Random = UnityEngine.Random;

public class BoosterSpawner : MonoBehaviour
{
    [SerializeField] private BoosterDatabaseSO database;
    [SerializeField] private BoosterPickup boosterPickupPrefab;
    [SerializeField] private List<BoosterSpawnPoint> spawnPoints;
    [SerializeField] private Transform parent;
    
    // Rarity weights: Common=60, Rare=30, Epic=10
    private static readonly int[] RarityWeights = { 60, 30, 10 };

    private readonly List<BoosterCardSO> _unlockedCards  = new();
    private readonly List<BoosterPickup> _activePickups  = new();
    private ObjectPool<BoosterPickup> _pool;
    
    // =============================================
    // Public API
    // =============================================

    private void Awake()
    {
        InitPool();
    }

    private void InitPool()
    {
        if (_pool == null)
        {
            _pool = new ObjectPool<BoosterPickup>(boosterPickupPrefab, parent, spawnPoints.Count);
        }
    }

    public void StartSpawning()
    {
        int currentLevel = DataManager.Instance.PlayerData.CurrentLevel;
        _unlockedCards.Clear();
        _unlockedCards.AddRange(database.GetUnlockedCards(currentLevel));

        if (_unlockedCards.Count == 0)
        {
            GameLogger.LogWarning("[BoosterSpawner] No unlocked cards for level " + currentLevel);
            return;
        }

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
            if (pickup != null)
            {
                _pool.Release(pickup);
            }
        }
        _activePickups.Clear();
    }
    
    public void SpawnAt(BoosterSpawnPoint point)
    {
        if (point.IsStopped || point.IsOccupied) return;
        if (_unlockedCards.Count == 0) return;

        var card = PickRandomCard();
        if (card == null) return;
        
        if(_pool == null) InitPool();

        if (_pool != null)
        {
            var pickup = _pool.Get();
            pickup.transform.position = point.transform.position;
            pickup.transform.rotation = Quaternion.identity;
        
            pickup.Init(card, point, this);

            point.SetOccupied(true);
            _activePickups.Add(pickup);
        }
    }
    
    public void UnregisterPickup(BoosterPickup pickup)
    {
        _activePickups.Remove(pickup);
        _pool.Release(pickup);
    }

    // =============================================
    // Internal
    // =============================================

    private BoosterCardSO PickRandomCard()
    {
        var byRarity = new List<BoosterCardSO>[3];
        for (int i = 0; i < 3; i++) byRarity[i] = new List<BoosterCardSO>();

        foreach (var card in _unlockedCards)
            byRarity[(int)card.rarity].Add(card);
        
        int rarity = WeightedRandom(RarityWeights, byRarity);
        if (rarity < 0) return null;

        var pool = byRarity[rarity];
        return pool[Random.Range(0, pool.Count)];
    }
    
    private static int WeightedRandom(int[] weights, List<BoosterCardSO>[] pools)
    {
        int total = 0;
        for (int i = 0; i < weights.Length; i++)
        {
            if (pools[i].Count > 0) total += weights[i];
        }
        if (total == 0) return -1;

        int roll = Random.Range(0, total);
        int cumulative = 0;

        for (int i = 0; i < weights.Length; i++)
        {
            if (pools[i].Count == 0) continue;
            cumulative += weights[i];
            if (roll < cumulative) return i;
        }

        return -1;
    }
    
    #if UNITY_EDITOR
    [Button("Find Spawn Points")]
    private void FindSpawnPoints()
    {
        spawnPoints.Clear();
        spawnPoints.AddRange(GetComponentsInChildren<BoosterSpawnPoint>());
    }
    #endif
}