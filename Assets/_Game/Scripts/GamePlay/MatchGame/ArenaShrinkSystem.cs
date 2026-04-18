using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using UnityEngine;

public class ArenaShrinkSystem : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float shrinkDuration    = 0.6f;
    [SerializeField] private float deactivateDuration = 0.6f;

    private PlatformGroup  _group;
    private IShrinkStrategy _strategy;

    // Snapshot
    private int _snapshotStrategyState;
    private Dictionary<Platform, PlatformSnapshot> _platformSnapshot = new();
    
    public void Init(PlatformGroup group, IShrinkStrategy strategy)
    {
        _group    = group;
        _strategy = strategy;
    }

    // =============================================
    // Warning
    // =============================================

    public void WarningNextGroup()
    {
        _strategy.Warning(_group);
    }

    // =============================================
    // Shrink
    // =============================================

    public async UniTask ShrinkNext(IReadOnlyList<PenguinController> penguins, CancellationToken token)
    {
        await _strategy.ExecuteNextShrink(_group, penguins, shrinkDuration, token);
        Debug.Log("Shrink Complete");
    }

    public bool IsFinished() => _strategy.IsFinished(_group);

    // =============================================
    // Snapshot (Revive)
    // =============================================

    public void TakeSnapshot()
    {
        _platformSnapshot.Clear();
        foreach (var p in _group.GetAll())
            _platformSnapshot[p] = p.TakeSnapshot();
        
        _strategy.TakeSnapshot(_group);
    }

    public void RestoreSnapshot()
    {
        foreach (var (platform, snapshot) in _platformSnapshot)
            platform.RestoreFromSnapshot(snapshot);
        
        _strategy.RestoreSnapshot();
    }

    // =============================================
    // Restart
    // =============================================
    
    public void Restart()
    {
        _strategy.Reset();
        foreach (var p in _group.GetAll())
            p.Restart();
    }
}