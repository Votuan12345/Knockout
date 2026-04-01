using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;

public interface IShrinkStrategy
{
    UniTask ExecuteNextShrink(
        PlatformGroup   group,
        IReadOnlyList<PenguinController> penguins,
        float           duration,
        CancellationToken token);

    void Warning(PlatformGroup group);
 
    bool IsFinished(PlatformGroup group);

    void TakeSnapshot(PlatformGroup group);
    void RestoreSnapshot();
    void Reset();
}