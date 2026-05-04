using System.Collections.Generic;
using Game.Penguin;
using UnityEngine;

public class MeteorSpawner : MonoBehaviour
{
    [SerializeField] private Meteor meteorPrefab;
    [SerializeField] private Transform parent;
    [SerializeField] private int poolSize = 3;
    [SerializeField] protected List<Transform> meteorSpawnPoints;

    private ObjectPool<Meteor> _pool;
    private readonly List<Meteor> _activeMeteors = new List<Meteor>();
    private PenguinController _owner;

    public IReadOnlyList<Transform> GetMeteorSpawnPoints() => meteorSpawnPoints;

    private void Awake()
    {
        _pool = new ObjectPool<Meteor>(meteorPrefab, parent, poolSize);
    }

    public void Init(PenguinController owner)
    {
        _owner = owner;
    }

    public Meteor Get()
    {
        var meteor = _pool.Get();
        meteor.OnMeteorHit += OnMeteorHit;
        meteor.OnPenguinHit += OnPenguinHit;

        _activeMeteors.Add(meteor);

        return meteor;
    }

    private void Release(Meteor m)
    {
        _pool.Release(m);
        _activeMeteors.Remove(m);
    }

    public void ReleaseAll()
    {
        foreach (var meteor in _activeMeteors)
        {
            _pool.Release(meteor);
        }

        _activeMeteors.Clear();
    }

    private void OnMeteorHit(Meteor meteor)
    {
        Release(meteor);
    }

    private void OnPenguinHit(PenguinController penguin)
    {
        if (penguin != null && penguin != _owner)
        {
            penguin.RegisterHit(_owner);
        }
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (meteorSpawnPoints == null || meteorSpawnPoints.Count <= 0) return;
        
        foreach (var spawnPoint in meteorSpawnPoints)
        {
            Gizmos.color = Color.blue;
            Gizmos.DrawWireSphere(spawnPoint.position, 1f);
        }
    }
#endif
}