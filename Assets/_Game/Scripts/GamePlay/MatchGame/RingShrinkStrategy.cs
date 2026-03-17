using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;

public class RingShrinkStrategy : IShrinkStrategy
{
    private int _currentGroup = 0;
    private readonly List<Platform> _warningPlatforms = new();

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
        PlatformGroup group,
        float duration,
        CancellationToken token)
    {
        foreach (var p in _warningPlatforms) p.ResetWarning();
        _warningPlatforms.Clear();

        var platforms = group.GetByGroup(_currentGroup);
        var center    = group.Center;
        var tasks     = new UniTask[platforms.Count];

        for (int i = 0; i < platforms.Count; i++)
        {
            var p = platforms[i];
            
            Vector3 targetScale = Vector3.zero;
            Vector3 targetPos   = center;

            tasks[i] = p.DeactivateScaleMove(targetScale, targetPos, duration, token);
        }

        await UniTask.WhenAll(tasks);
        _currentGroup++;
    }

    public bool IsFinished(PlatformGroup group)
        => _currentGroup > group.GetMaxGroup();

    public void Reset() => _currentGroup = 0;
}