using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Penguin;
using UnityEngine;

public class RandomShrinkStrategy : IShrinkStrategy
{
    private readonly int _countPerTurn;
    private readonly List<Platform> _warningPlatforms = new();

    public RandomShrinkStrategy(int countPerTurn = 3)
    {
        _countPerTurn = countPerTurn;
    }

    public void Warning(PlatformGroup group)
    {
        foreach (var p in _warningPlatforms) p.ResetWarning();
        _warningPlatforms.Clear();

        var active = new List<Platform>(group.GetAllActive());
        Shuffle(active);

        int count = Mathf.Min(_countPerTurn, active.Count);
        for (int i = 0; i < count; i++)
        {
            active[i].ShowWarning();
            _warningPlatforms.Add(active[i]);
        }
    }

    public async UniTask ExecuteNextShrink(
        PlatformGroup group,
        IReadOnlyList<PenguinController> penguins,
        float duration,
        CancellationToken token)
    {
        var tasks = new UniTask[_warningPlatforms.Count];
        for (int i = 0; i < _warningPlatforms.Count; i++)
            tasks[i] = _warningPlatforms[i].DeactivateSink(duration, token);

        _warningPlatforms.Clear();
        await UniTask.WhenAll(tasks);
    }

    public bool IsFinished(PlatformGroup group)
        => group.GetAllActive().Count <= 1;

    public void Reset() { }

    private static void Shuffle(List<Platform> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int rand = Random.Range(0, i + 1);
            (list[i], list[rand]) = (list[rand], list[i]);
        }
    }
}