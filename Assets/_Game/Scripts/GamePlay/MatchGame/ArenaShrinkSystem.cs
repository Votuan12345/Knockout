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

    public event System.Action OnShrinkWarning;
    public event System.Action OnShrinkStart;
    public event System.Action OnShrinkEnd;
    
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
        OnShrinkWarning?.Invoke();
        _strategy.Warning(_group);
    }

    // =============================================
    // Shrink
    // =============================================

    public async UniTask ShrinkNext(IReadOnlyList<PenguinController> penguins, CancellationToken token)
    {
        OnShrinkStart?.Invoke();
        await _strategy.ExecuteNextShrink(_group, penguins, shrinkDuration, token);
        OnShrinkEnd?.Invoke();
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