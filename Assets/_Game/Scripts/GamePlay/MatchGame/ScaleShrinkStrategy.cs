using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using UnityEngine;

public class ScaleShrinkStrategy : IShrinkStrategy
{
    private readonly float _scaleReducePerTurn; // scale in turn
    private readonly float _minScale;          

    public ScaleShrinkStrategy(float scaleReducePerTurn = 0.1f, float minScale = 0.1f)
    {
        _scaleReducePerTurn = scaleReducePerTurn;
        _minScale           = minScale;
    }

    public void Warning(PlatformGroup group) { } 

    public async UniTask ExecuteNextShrink(
        PlatformGroup                    group,
        IReadOnlyList<PenguinController> penguins,
        float                            duration,
        CancellationToken                token)
    {
        var platforms = group.GetAll();
        var tasks     = new UniTask[platforms.Count];
        var pushed    = new HashSet<PenguinController>();

        for (int i = 0; i < platforms.Count; i++)
        {
            var p           = platforms[i];
            var currentScale = p.transform.localScale;

            // Scale đều cả 4 cạnh
            float newX = Mathf.Max(_minScale, currentScale.x - _scaleReducePerTurn);
            float newY = Mathf.Max(_minScale, currentScale.y - _scaleReducePerTurn);

            Vector3 targetScale = new Vector3(newX, newY, currentScale.z);
            
            tasks[i] = p.ShrinkScale(
                targetScale,
                duration,
                penguins,
                pushed,
                token
            );
        }

        await UniTask.WhenAll(tasks);
    }

    public bool IsFinished(PlatformGroup group)
    {
        foreach (var p in group.GetAll())
        {
            if (p.transform.localScale.x <= _minScale) return true;
        }
        return false;
    }

    public void TakeSnapshot(PlatformGroup group)
    {
        
    }
    public void RestoreSnapshot(){}
    public void Reset() { } 
}