using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using UnityEngine;

public class CustomShrinkStrategy : IShrinkStrategy
{
    private int _currentGroup = 0;
    private readonly List<Platform> _warningPlatforms = new();
    
    public event Action<int> OnGroupDeactivated;
    public event Action OnRestart;
    
    public void Warning(PlatformGroup group)
    {
        foreach (var p in _warningPlatforms) p.ResetWarning();
        _warningPlatforms.Clear();

        var platforms = group.GetByGroup(_currentGroup);
        foreach (var p in platforms)
        {
            p.ShowWarning();
            _warningPlatforms.Add(p);
        }
    }

    public async UniTask ExecuteNextShrink(
        PlatformGroup                    group,
        IReadOnlyList<PenguinController> penguins,
        float                            duration,
        CancellationToken                token)
    {
        foreach (var p in _warningPlatforms) p.ResetWarning();
        _warningPlatforms.Clear();

        var platforms = group.GetByGroup(_currentGroup);
        var tasks     = new UniTask[platforms.Count];

        for (int i = 0; i < platforms.Count; i++)
            tasks[i] = platforms[i].DeactivateSink(duration, token);

        int deactivatedGroup = _currentGroup;
        
        // Event Action
        OnGroupDeactivated?.Invoke(deactivatedGroup);
        
        await UniTask.WhenAll(tasks);
        
        _currentGroup++;
    }

    public bool IsFinished(PlatformGroup group)
        => _currentGroup > group.GetMaxGroup();

    public void Reset()
    {
        _currentGroup = 0;
        OnRestart?.Invoke();
    }
}